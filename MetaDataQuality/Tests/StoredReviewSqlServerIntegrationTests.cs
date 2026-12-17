using System.Text.RegularExpressions;
using Meta.Integration;
using MetaConvert.DataQualityToSql;
using MetaDataQuality.Core;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Tests;

[Trait("Category", "Integration")]
public sealed class StoredReviewSqlServerIntegrationTests
{
    [Fact]
    public async Task DeployedReviewReadsSavedOutcomesAndIsolatesACheckFailure()
    {
        const string runtimeCheck = "JoinOrphan.JoinPattern.CustomerOrder.1";
        const string analysisCheck = "MinorityJoinPattern.CustomerOrder";
        const string matchCheck = "JoinMultiplicityExplosion.JoinPattern.ProductOrderLine.1";
        const string outerCheck = "OuterJoinNullExpansion.JoinPattern.OrderShipment.1";
        var suffix = Guid.NewGuid().ToString("N");
        var root = Path.Combine(Path.GetTempPath(), "MetaDataQuality.Tests", suffix);
        var sourceDatabase = "DqSource_" + suffix;
        var logDatabase = "DqLog_" + suffix;
        const string server = "Server=.;Integrated Security=true;TrustServerCertificate=true;Encrypt=false;Pooling=false";
        await using var master = new SqlConnection($"{server};Database=master");
        await master.OpenAsync();
        await Execute(master, $"CREATE DATABASE [{sourceDatabase}];");
        try
        {
            await using var source = new SqlConnection($"{server};Database={sourceDatabase}");
            await source.OpenAsync();
            await Execute(source, """
                CREATE TABLE dbo.Customer (CustomerId int NOT NULL, RegionId int NOT NULL);
                CREATE TABLE dbo.[Order] (CustomerId int NOT NULL, OrderId binary(4) NOT NULL);
                CREATE TABLE dbo.Shipment (OrderId binary(4) NOT NULL);
                CREATE TABLE dbo.CustomerRegion (RegionId int NOT NULL);
                CREATE TABLE dbo.Product (ProductId int NOT NULL);
                CREATE TABLE dbo.OrderLine (ProductId int NOT NULL);
                INSERT dbo.Customer VALUES (1, 1), (2, 2);
                INSERT dbo.[Order] VALUES (1, 0xA1B2C3D4), (3, 0x0102FDFE);
                INSERT dbo.Shipment VALUES (0xA1B2C3D4);
                INSERT dbo.CustomerRegion VALUES (1), (3);
                INSERT dbo.Product VALUES (1), (2), (2);
                INSERT dbo.OrderLine VALUES (1), (1), (2);
                """);

            var model = DataQualityToSqlWeaveWitnessTests.CreateWitnessModel();
            CheckScope.Only(model, model.DataQualityCandidates[runtimeCheck], model.DataQualityCandidates[analysisCheck],
                model.DataQualityCandidates[matchCheck], model.DataQualityCandidates[outerCheck]);
            var workspace = Path.Combine(root, "Source");
            TypedWorkspaceModelMapper.Create(model, MetaDataQualityModels.LoadContract(), new MetaDataQualityWorkspaceBinding(), workspace, "xml");
            var deploymentPath = Path.Combine(root, "Deploy.sql");
            var artifact = new DataQualityToSqlConverter().Convert(workspace, deploymentPath);
            Assert.Equal(4, artifact.CandidateViewCount);
            var deployment = (await File.ReadAllTextAsync(deploymentPath))
                .Replace("[MetaDQ]", $"[{logDatabase}]", StringComparison.Ordinal)
                .Replace("N'MetaDQ'", $"N'{logDatabase}'", StringComparison.Ordinal);
            async Task SetSourceReadOnly(bool readOnly)
            {
                source.ChangeDatabase("master");
                await Execute(master, $"ALTER DATABASE [{sourceDatabase}] SET {(readOnly ? "READ_ONLY" : "READ_WRITE")};");
                source.ChangeDatabase(sourceDatabase);
            }
            await SetSourceReadOnly(true);
            foreach (var batch in Regex.Split(deployment, @"(?m)^GO\s*$"))
                if (!string.IsNullOrWhiteSpace(batch)) await Execute(source, batch);
            await using (var fanout = new SqlCommand($"DECLARE @query nvarchar(max)=(SELECT DetailSql FROM [{logDatabase}].dbo.CheckCatalog WHERE CandidateId=N'{matchCheck}'); EXEC sys.sp_executesql @query;", source))
            await using (var detail = await fanout.ExecuteReaderAsync())
            {
                var rows = new List<(string Key, long Count)>();
                while (await detail.ReadAsync())
                    rows.Add((detail.GetString(detail.GetOrdinal("KeyValues")), detail.GetInt64(detail.GetOrdinal("SuspectCount"))));
                Assert.Equal(new[] { ("ProductId=1", 2L) }, rows);
            }

            // Use a connection to a different database to exercise qualified
            // dashboard queries as well as queries from the deployment database.
            var dashboard = $"[{logDatabase}].dbo.DashboardChecks";
            var openDashboard = $"EXEC [{logDatabase}].dbo.Dashboard";
            var diagnosticDashboard = $"EXEC [{logDatabase}].dbo.Diagnostics";
            var measure = $"EXEC [{logDatabase}].dbo.[Check] @SourceDatabaseName=N'{sourceDatabase}'";
            var before = await Read(master, dashboard);
            Assert.Equal(4, before.Select(row => row.Check).Distinct().Count());
            Assert.All(before, row =>
            {
                Assert.Equal("Not run", row.Detail);
                Assert.StartsWith($"EXEC [{logDatabase}].dbo.[Check]", row.Investigate, StringComparison.Ordinal);
            });

            var scheduled = await RunReview(master, diagnosticDashboard, hasSummary: true);
            Assert.Equal(before.Count, scheduled.Count);
            Assert.All(scheduled, row => Assert.StartsWith("Not yet checked.", row.Detail, StringComparison.Ordinal));
            var customerCommand = Assert.Single(scheduled, row => row.Transform == "dbo.v_customer_orders").Investigate;
            Assert.NotNull(customerCommand);
            Assert.Contains("Should each Order row have a match in Shipment?",
                Assert.Single(scheduled, row => row.Transform == "dbo.v_order_shipments").Detail, StringComparison.Ordinal);
            await using (var help = new SqlCommand(openDashboard + " @Help = 1;", master))
            await using (var reader = await help.ExecuteReaderAsync())
            {
                Assert.Equal(new[] { "SQL", "What it does" }, Enumerable.Range(0, reader.FieldCount).Select(reader.GetName));
                var commands = new List<string>();
                while (await reader.ReadAsync())
                {
                    if (!reader.IsDBNull(0)) commands.Add(reader.GetString(0));
                }
                Assert.Contains(openDashboard + ";", commands);
                Assert.Contains(commands, command => command.Contains(".dbo.[Check] @SourceDatabaseName", StringComparison.Ordinal));
                Assert.False(await reader.NextResultAsync());
            }
            await using (var runs = new SqlCommand($"SELECT COUNT(*) FROM [{logDatabase}].dbo.RunLog", master))
                Assert.Equal(0, await runs.ExecuteScalarAsync());
            await Assert.ThrowsAsync<SqlException>(() => Execute(source, measure + ", @Transform = N'unknown test transform';"));

            var firstRun = await RunReview(source, measure);
            var first = await Read(master, dashboard);
            Assert.Equal(firstRun.Select(x => x.Investigate).Order(), first.Select(x => x.Investigate).Order());
            var finding = Assert.Single(firstRun, x => x.Check == "Missing referenced rows" && x.Transform == "dbo.v_customer_orders");
            var regions = Assert.Single(firstRun, x => x.Check == finding.Check && x.Transform == "dbo.v_customer_regions");
            Assert.NotEqual(finding.Investigate, regions.Investigate);
            var pattern = Assert.Single(firstRun, x => x.Detail.StartsWith("The transform differs", StringComparison.Ordinal));
            var matchFinding = Assert.Single(firstRun, x => x.Check == "Join may repeat rows");
            var outerFinding = Assert.Single(firstRun, x => x.Check == "Missing matches in outer joins");
            Assert.Equal("1 row had no match. Should each Order row have a match in Shipment?", outerFinding.Detail);
            Assert.Contains("1 input row matched more than once.", matchFinding.Detail, StringComparison.Ordinal);
            var catalog = await RunReview(master, diagnosticDashboard, hasSummary: true);
            var listedOuter = Assert.Single(catalog, row => row.Transform == "dbo.v_order_shipments");
            Assert.Equal("Suspect rows found", outerFinding.Outcome);
            Assert.Equal(outerFinding.Outcome, listedOuter.Outcome);
            Assert.Equal(outerFinding.Detail, listedOuter.Detail);
            Assert.Equal(outerFinding.Investigate, listedOuter.Investigate);

            var explanation = await Explain(master, finding);
            Assert.Contains("@TransformScriptId", explanation.Notes["Dismiss finding"], StringComparison.Ordinal);
            Assert.Equal("dbo.v_customer_orders", explanation.Notes["Transform"]);
            Assert.Equal("2 unmatched row occurrences across 2 join comparisons.", explanation.Notes["Saved result"]);
            Assert.Equal(2, explanation.Notes.Keys.Count(k => k.StartsWith("Left input keys (", StringComparison.Ordinal)));
            Assert.Equal(2, explanation.Notes.Keys.Count(k => k.StartsWith("Right input keys (", StringComparison.Ordinal)));
            var measured = await Replay(master, explanation.Notes["Saved check query"]);
            Assert.Equal(2L, measured.Rows.Sum(r => Convert.ToInt64(r[Array.IndexOf(measured.Columns, "TotalSuspectCount")])));
            Assert.Equal(2, explanation.Grids.Count);
            var orders = Assert.Single(explanation.Grids, grid => grid.Columns.Contains("Order.CustomerId"));
            Assert.Equal(new[] { "Customer.CustomerId", "Order.CustomerId" }, orders.Columns);
            Assert.Equal(new object[] { DBNull.Value, 3 }, Assert.Single(orders.Rows));

            var outer = await Explain(master, outerFinding);
            Assert.Equal("1 row in [dbo].[Order] has no matching row in [dbo].[Shipment].", outer.Notes["Saved result"]);
            Assert.Equal("[dbo].[Order] (left)", outer.Notes["Checked input"]);
            Assert.Equal("[dbo].[Shipment] (right)", outer.Notes["Compared input"]);
            Assert.Equal("[dbo].[Order].[OrderId] = [dbo].[Shipment].[OrderId]", outer.Notes["Join condition"]);
            var shipmentKeys = await Replay(master, outer.Notes["Right input keys"]);
            Assert.Equal(new byte[] { 0xA1, 0xB2, 0xC3, 0xD4 }, Assert.IsType<byte[]>(Assert.Single(shipmentKeys.Rows)[0]));
            var shipments = Assert.Single(outer.Grids);
            Assert.Equal(new[] { "Order.OrderId", "Shipment.OrderId" }, shipments.Columns);
            var gap = Assert.Single(shipments.Rows);
            Assert.Equal(new byte[] { 0x01, 0x02, 0xFD, 0xFE }, Assert.IsType<byte[]>(gap[0]));
            Assert.Equal(DBNull.Value, gap[1]);

            // Opening the old pending command now reads the saved result. Request
            // an explicit transform run to exercise the scoped review path too.
            var opened = await Explain(master, finding with { Investigate = customerCommand });
            Assert.Equal(explanation.Notes["Saved result"], opened.Notes["Saved result"]);
            Assert.Contains("@Run = 1", opened.Notes["Run again"]);
            var scoped = Assert.Single(await RunReview(master, measure + ", @Transform=N'dbo.v_customer_orders';"));
            Assert.Equal("dbo.v_customer_orders", scoped.Transform);
            Assert.Equal(finding.Check, scoped.Check);
            var scopedExplanation = await Explain(master, scoped);
            var mark = scopedExplanation.Notes["Dismiss finding"].TrimEnd(';');
            await Execute(master, mark + ", @Reason = N'Kopplingen saknas avsiktligt.';");
            await Execute(master, mark + ", @Reason = N'Retry should preserve the first reason';");
            var reviewed = await Explain(master, scoped);
            Assert.StartsWith("Dismissed by reviewer (", reviewed.Notes["Review"], StringComparison.Ordinal);
            Assert.Equal("Kopplingen saknas avsiktligt.", reviewed.Notes["Review reason"]);
            Assert.Equal(scopedExplanation.Notes["Saved result"], reviewed.Notes["Saved result"]);
            var saved = await Read(master, dashboard);
            Assert.Equal("Suspect rows found", Assert.Single(saved, row => row.Investigate == scoped.Investigate).Detail);
            Assert.Equal("Suspect rows found", Assert.Single(saved, row =>
                row.Transform == "dbo.v_customer_regions" && row.Investigate == regions.Investigate).Detail);
            Assert.Contains(saved, row => row.Investigate == matchFinding.Investigate);
            var listedReview = Assert.Single(await RunReview(master, diagnosticDashboard, hasSummary: true),
                row => row.Investigate == scoped.Investigate);
            Assert.Equal("Dismissed by reviewer. Kopplingen saknas avsiktligt.", listedReview.Detail);
            Assert.Equal("Dismissed by reviewer", listedReview.Decision);
            Assert.Equal("Suspect rows found", listedReview.Outcome);
            await using (var count = new SqlCommand($"""
                SELECT COUNT(*) FROM [{logDatabase}].dbo.RunCheck c
                JOIN [{logDatabase}].dbo.RunLog r ON r.RunId=c.RunId
                WHERE r.RunId=(SELECT MAX(RunId) FROM [{logDatabase}].dbo.RunLog);
                """, master))
                Assert.Equal(1, await count.ExecuteScalarAsync());
            var rerun = Assert.Single(await RunReview(source, measure + ", @Transform = N'dbo.v_customer_orders';"));
            Assert.Equal(finding.Detail, rerun.Detail);
            Assert.NotEqual(scoped.Investigate, rerun.Investigate);
            var rerunExplanation = await Explain(master, rerun);
            Assert.False(rerunExplanation.Notes.ContainsKey("Dismiss finding"));
            Assert.Equal(reviewed.Notes["Review"], rerunExplanation.Notes["Review"]);
            Assert.Equal(reviewed.Notes["Review reason"], rerunExplanation.Notes["Review reason"]);
            Assert.Equal(scoped.Investigate, rerunExplanation.Notes["Original review evidence"]);
            Assert.Equal(reviewed.Notes["Review"], (await Explain(master, scoped)).Notes["Review"]);

            // Regenerate the pack with the same check definition and placement but
            // the identifiers a fresh discovery/import can assign.
            var rebuiltWorkspace = Path.Combine(root, "Rebuilt");
            var rebuiltPack = Path.Combine(root, "Rebuilt.sql");
            const string rebuiltCheck = "JoinOrphan.JoinPattern.CustomerOrder.42";
            const string rebuiltPattern = "MinorityJoinPattern.CustomerOrder.42";
            async Task<byte[]> DefinitionHash(string candidate)
            {
                await using var command = new SqlCommand($"""
                    SELECT ReviewDefinitionHash FROM [{logDatabase}].dbo.CheckCatalog
                    WHERE SourceDatabaseName=N'{sourceDatabase}' AND CandidateId=N'{candidate}';
                    """, master);
                return Assert.IsType<byte[]>(await command.ExecuteScalarAsync());
            }
            var patternHash = await DefinitionHash(analysisCheck);
            var rebuiltModel = new MetaDataQualityWorkspaceBinding().Read(await TypedWorkspaceModelMapper.LoadStateAsync(workspace));
            rebuiltModel.DataQualityCandidates[runtimeCheck].Id = rebuiltCheck;
            rebuiltModel.DataQualityCandidates[analysisCheck].Id = rebuiltPattern;
            rebuiltModel.MinorityJoinPatternList.Single().OutlierPattern.OccurrenceCount = "2";
            foreach (var occurrence in rebuiltModel.JoinPatternOccurrenceList.Where(o => o.TransformScriptName == "dbo.v_customer_orders"))
                occurrence.TransformScriptId = "TransformScript:42";
            TypedWorkspaceModelMapper.Create(rebuiltModel, MetaDataQualityModels.LoadContract(), new MetaDataQualityWorkspaceBinding(), rebuiltWorkspace, "xml");
            new DataQualityToSqlConverter().Convert(rebuiltWorkspace, rebuiltPack);
            var rebuilt = (await File.ReadAllTextAsync(rebuiltPack))
                .Replace("[MetaDQ]", $"[{logDatabase}]", StringComparison.Ordinal)
                .Replace("N'MetaDQ'", $"N'{logDatabase}'", StringComparison.Ordinal);
            foreach (var batch in Regex.Split(rebuilt, @"(?m)^GO\s*$").Where(b => !string.IsNullOrWhiteSpace(b)))
                await Execute(source, batch);
            Assert.Equal(patternHash, await DefinitionHash(rebuiltPattern));
            Assert.All(await Read(master, dashboard), row => Assert.Equal("Not run", row.Detail));
            await RunReview(source, measure);
            var reassessed = await RunReview(master, diagnosticDashboard, hasSummary: true);
            var samePlacement = Assert.Single(reassessed, row => row.Transform == "dbo.v_customer_orders" && row.Check == finding.Check);
            Assert.Equal("Dismissed by reviewer", samePlacement.Decision);
            var reassessedDetails = await Explain(master, samePlacement);
            Assert.Equal("Kopplingen saknas avsiktligt.", reassessedDetails.Notes["Review reason"]);
            Assert.Equal(scoped.Investigate, reassessedDetails.Notes["Original review evidence"]);
            Assert.Equal("Awaiting review", Assert.Single(reassessed, row => row.Transform == "dbo.v_customer_regions" && row.Check == finding.Check).Decision);
            // A pre-upgrade review can follow its recorded placement when the exact
            // saved check definition agrees with the rebuilt check.
            await Execute(master, $"""
                UPDATE c SET ReviewDefinitionHash=NULL
                FROM [{logDatabase}].dbo.RunCheck c
                JOIN [{logDatabase}].dbo.FindingReview r ON r.RunId=c.RunId AND r.CandidateId=c.CandidateId;
                """);
            var legacyPlacement = Assert.Single(await RunReview(master, diagnosticDashboard, hasSummary: true),
                row => row.Transform == "dbo.v_customer_orders" && row.Check == finding.Check);
            Assert.Equal("Dismissed by reviewer", legacyPlacement.Decision);
            Assert.Equal(scoped.Investigate, (await Explain(master, legacyPlacement)).Notes["Original review evidence"]);
            await Execute(master, $"""
                INSERT [{logDatabase}].dbo.AssessmentTransform(AssessmentId,TransformNo,TransformScriptId,[Transform])
                SELECT AssessmentId,1000,N'ambiguous',N'dbo.v_customer_orders'
                FROM [{logDatabase}].dbo.CheckSource WHERE SourceDatabaseName=N'{sourceDatabase}';
                """);
            var ambiguous = Assert.Single(await RunReview(master, diagnosticDashboard, hasSummary: true),
                row => row.Transform == "dbo.v_customer_orders" && row.Check == finding.Check);
            Assert.Equal("Awaiting review", ambiguous.Decision);
            rebuiltModel.GenerationExclusionList.Add(new()
            {
                Id = rebuiltCheck, DataQualityCandidate = rebuiltModel.DataQualityCandidates[rebuiltCheck]
            });
            var reducedWorkspace = Path.Combine(root, "Reduced");
            var reducedPack = Path.Combine(root, "Reduced.sql");
            TypedWorkspaceModelMapper.Create(rebuiltModel, MetaDataQualityModels.LoadContract(), new MetaDataQualityWorkspaceBinding(), reducedWorkspace, "xml");
            Assert.Equal(3, new DataQualityToSqlConverter().Convert(reducedWorkspace, reducedPack).CandidateViewCount);
            var reduced = (await File.ReadAllTextAsync(reducedPack))
                .Replace("[MetaDQ]", $"[{logDatabase}]", StringComparison.Ordinal)
                .Replace("N'MetaDQ'", $"N'{logDatabase}'", StringComparison.Ordinal);
            foreach (var batch in Regex.Split(reduced, @"(?m)^GO\s*$").Where(b => !string.IsNullOrWhiteSpace(b)))
                await Execute(source, batch);

            async Task AssertRetiredReviewAbsent()
            {
                await using var command = new SqlCommand($"""
                    SELECT COUNT_BIG(*) FROM [{logDatabase}].dbo.MonitoringFindingLocations
                    WHERE Finding=N'Missing references' OR ReviewStatus=N'Marked no issue';
                    SELECT TOP (1) DismissedChecks FROM [{logDatabase}].dbo.DashboardSummary(NULL);
                    {openDashboard} @Details=1;
                    """, master);
                await using var reader = await command.ExecuteReaderAsync();
                Assert.True(await reader.ReadAsync());
                Assert.Equal(0L, reader.GetInt64(0));
                Assert.True(await reader.NextResultAsync());
                Assert.True(await reader.ReadAsync());
                Assert.Equal(0L, reader.GetInt64(0));
                Assert.True(await reader.NextResultAsync());
                Assert.True(await reader.ReadAsync());
                Assert.Equal(0L, reader.GetInt64(reader.GetOrdinal("Marked no issue")));
                Assert.True(await reader.NextResultAsync()); // Categories requested with @Details.
                Assert.True(await reader.NextResultAsync()); // Findings.
                var findings = await ReadEvidenceGrid(reader);
                Assert.DoesNotContain(findings.Rows, row => Equals(row[Array.IndexOf(findings.Columns, "Check")], finding.Check));
            }

            // Registration removes the check from execution immediately. Its
            // published observations retire together with the old assessment.
            await using (var pending = new SqlCommand($"""
                SELECT COUNT_BIG(*) FROM [{logDatabase}].dbo.MonitoringFindingLocations
                WHERE Finding=N'Missing references';
                """, master))
                Assert.Equal(2L, await pending.ExecuteScalarAsync());
            Assert.Equal(3, (await RunReview(source, measure)).Count);
            await AssertRetiredReviewAbsent();
            var retiredReview = await Explain(master, scoped);
            Assert.Equal(reviewed.Notes["Review reason"], retiredReview.Notes["Review reason"]);
            Assert.Equal(reviewed.Notes["Saved result"], retiredReview.Notes["Saved result"]);
            foreach (var topic in reviewed.Notes.Keys.Where(k => k.StartsWith("Left input keys") || k.StartsWith("Right input keys") || k.StartsWith("Join condition")))
                Assert.Equal(reviewed.Notes[topic], retiredReview.Notes[topic]);

            foreach (var batch in Regex.Split(deployment, @"(?m)^GO\s*$").Where(b => !string.IsNullOrWhiteSpace(b)))
                await Execute(source, batch);

            var patternExplanation = await Explain(master, pattern);
            var patternMeasurement = await Replay(master, patternExplanation.Notes["Saved check query"]);
            Assert.NotEmpty(patternMeasurement.Rows);
            Assert.All(patternMeasurement.Rows, r => Assert.Equal(analysisCheck, r[Array.IndexOf(patternMeasurement.Columns, "CandidateId")]));
            var conditions = Assert.Single(patternExplanation.Grids);
            Assert.Equal(new[] { "Relationship", "Transforms", "Common condition", "Different condition" }, conditions.Columns);
            Assert.NotEmpty(conditions.Rows);
            Assert.All(conditions.Rows, row => Assert.NotEqual(row[2], row[3]));

            await SetSourceReadOnly(false);
            await Execute(source, "DELETE TOP (1) FROM dbo.OrderLine WHERE ProductId = 1;");
            await SetSourceReadOnly(true);
            var reused = await Explain(master, matchFinding);
            Assert.Equal("1 row in [dbo].[Product] matched more than one row in [dbo].[OrderLine], producing 2 joined rows.", reused.Notes["Saved result"]);
            Assert.Contains("3 input rows matched; each had exactly one match", reused.Notes["What the data shows now"], StringComparison.Ordinal);
            Assert.Empty(reused.Grids);
            Assert.Contains("Evidence query", reused.Notes.Keys);
            var probe = await Replay(master, reused.Notes["Match probe query"]);
            Assert.Equal(0L, Assert.Single(probe.Rows)[Array.IndexOf(probe.Columns, "Repeated")]);
            await SetSourceReadOnly(false);
            await Execute(source, "INSERT dbo.OrderLine VALUES (1);");
            await SetSourceReadOnly(true);
            var multiplied = await Explain(master, matchFinding);
            Assert.Equal(reused.Notes["Saved result"], multiplied.Notes["Saved result"]);
            Assert.Contains("1 input rows matched more than one row", multiplied.Notes["What the data shows now"], StringComparison.Ordinal);
            var repeated = Assert.Single(multiplied.Grids);
            Assert.Equal(new[] { "Product.ProductId", "OrderLine.ProductId", "MatchesPerInputRow" }, repeated.Columns);
            Assert.Equal(new object[] { 1, 1, 2L }, Assert.Single(repeated.Rows));

            await SetSourceReadOnly(false);
            await Execute(source, "INSERT dbo.Customer VALUES (3, 3); INSERT dbo.[Order] VALUES (2, 0xA1B2C3D4); INSERT dbo.CustomerRegion VALUES (2); INSERT dbo.Shipment VALUES (0x0102FDFE); DELETE dbo.OrderLine;");
            await SetSourceReadOnly(true);
            var beforeRefresh = await Read(master, dashboard);
            Assert.Contains(beforeRefresh, row => row.Investigate == regions.Investigate);
            Assert.Contains(beforeRefresh, row => row.Investigate == rerun.Investigate);
            var secondRun = await RunReview(source, measure);
            var latestPattern = Assert.Single(secondRun);
            Assert.Equal(pattern.Check, latestPattern.Check);
            Assert.Equal(pattern.Detail, latestPattern.Detail);
            Assert.NotEqual(pattern.Investigate, latestPattern.Investigate);
            var second = await Read(master, dashboard);
            var clean = Assert.Single(second, x => x.Check == finding.Check && x.Transform == "dbo.v_customer_orders");
            Assert.Equal("No suspect rows", clean.Detail);
            var cleanExplanation = await Explain(master, clean);
            var savedMeasurement = cleanExplanation.Notes["Saved check query"];
            Assert.NotEqual(savedMeasurement, cleanExplanation.Notes["Check detail query"]);
            Assert.NotEqual(savedMeasurement, cleanExplanation.Notes["Evidence query"]);
            Assert.StartsWith($"USE [{sourceDatabase}];", savedMeasurement, StringComparison.Ordinal);
            Assert.Contains("Evidence query", cleanExplanation.Notes.Keys);
            var cleanMeasurement = await Replay(master, savedMeasurement);
            Assert.NotEmpty(cleanMeasurement.Rows);
            Assert.All(cleanMeasurement.Rows, row =>
            {
                Assert.Equal(runtimeCheck, row[Array.IndexOf(cleanMeasurement.Columns, "CandidateId")]);
                Assert.Equal(0L, Convert.ToInt64(row[Array.IndexOf(cleanMeasurement.Columns, "FindingGroupCount")]));
            });
            var historical = await Explain(master, finding);
            Assert.Equal(explanation.Notes["Saved result"], historical.Notes["Saved result"]);
            Assert.Contains("empty grid", historical.Notes["What the data shows now"], StringComparison.Ordinal);
            Assert.All(historical.Grids, grid => Assert.Empty(grid.Rows));

            var includeClean = $"""
                DECLARE @RunId bigint;
                {measure}, @IncludeClean = 1, @RunId = @RunId OUTPUT;
                SELECT @RunId;
                """;
            var allResults = await RunReview(master, includeClean, verifyOutputId: true);
            Assert.Equal(4, allResults.Count);
            Assert.Contains(allResults, row => row.Check == clean.Check && row.Detail == "The last run found no rows for this check.");

            var savedClean = (await Read(master, dashboard)).Single(x => x.Check == finding.Check && x.Transform == "dbo.v_customer_orders");
            await Execute(master, $"UPDATE [{logDatabase}].dbo.CheckCatalog SET SummaryBody=N'SELECT * FROM dbo.AbsentTestTable' WHERE CandidateId=N'{runtimeCheck}';");
            Assert.Contains(savedClean, await Read(master, dashboard));
            var failureRun = await RunReview(source, measure);
            var third = await Read(master, dashboard);
            var failure = Assert.Single(failureRun, x => x.Detail.StartsWith("The SQL check failed", StringComparison.Ordinal));
            Assert.Contains(third, row => row.Investigate == savedClean.Investigate && row.Detail == "No suspect rows");
            Assert.Contains(third, row => row.Check == pattern.Check && row.Detail == "Transform pattern identified");
            var failureExplanation = await Explain(master, failure);
            Assert.Contains("AbsentTestTable", failureExplanation.Notes["SQL error"], StringComparison.Ordinal);
            var failedSql = failureExplanation.Notes["Saved check query"];
            Assert.Contains("dbo.AbsentTestTable", failedSql, StringComparison.Ordinal);
            var replayError = await Assert.ThrowsAsync<SqlException>(() => Replay(master, failedSql));
            Assert.Contains("AbsentTestTable", replayError.Message, StringComparison.Ordinal);
            Assert.Equal(savedMeasurement, (await Explain(master, clean)).Notes["Saved check query"]);
            Assert.Equal("Unknown", failureExplanation.Notes["Saved result"]);
            Assert.Empty(failureExplanation.Grids);
            await RunReview(master, diagnosticDashboard, hasSummary: true);
            // A second source can deploy the very same candidate IDs. Its missing tables
            // produce errors there only. Neither source permits any deployment writes.
            var otherDatabase = "DqOther_" + suffix;
            await Execute(master, $"CREATE DATABASE [{otherDatabase}];");
            try
            {
                await Execute(master, $"ALTER DATABASE [{otherDatabase}] SET READ_ONLY;");
                new DataQualityToSqlConverter().Convert(workspace, deploymentPath, null, otherDatabase);
                var otherPack = (await File.ReadAllTextAsync(deploymentPath))
                    .Replace("[MetaDQ]", $"[{logDatabase}]", StringComparison.Ordinal)
                    .Replace("N'MetaDQ'", $"N'{logDatabase}'", StringComparison.Ordinal);
                foreach (var batch in Regex.Split(otherPack, @"(?m)^GO\s*$"))
                    if (!string.IsNullOrWhiteSpace(batch)) await Execute(master, batch);
                await Execute(master, $"EXEC [{logDatabase}].dbo.Run @SourceDatabaseName=N'{otherDatabase}', @EmitResults=0;");
                await using (var command = new SqlCommand(diagnosticDashboard, master))
                await using (var reader = await command.ExecuteReaderAsync())
                {
                    var errors = new Dictionary<string, long>();
                    while (await reader.ReadAsync())
                        errors.Add(reader.GetString(reader.GetOrdinal("Source")), reader.GetInt32(reader.GetOrdinal("Checks with execution errors")));
                    Assert.Equal(2, errors.Count);
                    Assert.True(errors[otherDatabase] > errors[sourceDatabase]);
                }
                foreach (var db in new[] { sourceDatabase, otherDatabase })
                {
                    await using var schemas = new SqlCommand($"SELECT COUNT(*) FROM [{db}].sys.schemas WHERE name=N'dq';", master);
                    Assert.Equal(0, await schemas.ExecuteScalarAsync());
                }
                // Restore the original registration. Saved results still describe the
                // measured run, even though its registered SQL has since been replaced.
                model.DataQualityCandidates[runtimeCheck].Name += " revised";
                var revised = Path.Combine(root, "Revised");
                TypedWorkspaceModelMapper.Create(model, MetaDataQualityModels.LoadContract(), new MetaDataQualityWorkspaceBinding(), revised, "xml");
                new DataQualityToSqlConverter().Convert(revised, deploymentPath, null, sourceDatabase);
                var revisedPack = (await File.ReadAllTextAsync(deploymentPath))
                    .Replace("[MetaDQ]", $"[{logDatabase}]", StringComparison.Ordinal)
                    .Replace("N'MetaDQ'", $"N'{logDatabase}'", StringComparison.Ordinal);
                foreach (var batch in Regex.Split(revisedPack, @"(?m)^GO\s*$"))
                    if (!string.IsNullOrWhiteSpace(batch)) await Execute(master, batch);
                await using (var stale = new SqlCommand($"SELECT COUNT(*) FROM {dashboard} WHERE SourceDatabaseName=N'{sourceDatabase}' AND (Outcome<>N'Not run' OR RunId IS NOT NULL);", master))
                    Assert.Equal(0, await stale.ExecuteScalarAsync());
                Assert.Equal(failureExplanation.Notes["SQL error"], (await Explain(master, failure)).Notes["SQL error"]);
                foreach (var batch in Regex.Split(deployment, @"(?m)^GO\s*$"))
                    if (!string.IsNullOrWhiteSpace(batch)) await Execute(source, batch);
                Assert.Equal(failureExplanation.Notes["SQL error"], (await Explain(master, failure)).Notes["SQL error"]);
                Assert.Equal(failedSql, (await Explain(master, failure)).Notes["Saved check query"]);
                // Older runs have a saved detail query at most. A current catalog entry cannot establish their measurement.
                await Execute(master, $"UPDATE [{logDatabase}].dbo.RunCheck SET MeasurementSql=NULL WHERE CandidateId=N'{runtimeCheck}' AND ErrorMessage IS NOT NULL;");
                var legacy = await Explain(master, failure);
                Assert.False(legacy.Notes.ContainsKey("Saved check query"));
                Assert.Contains("not captured", legacy.Notes["Saved check definition"], StringComparison.Ordinal);
                Assert.Contains("Check detail query", legacy.Notes.Keys);
                // Pre-snapshot packs sometimes saved only a reference to a view in the source.
                await Execute(master, $"""
                    UPDATE [{logDatabase}].dbo.RunCheck SET MeasurementSql=NULL, DetailSql=NULL, EvidenceQuery=NULL
                    WHERE RunId=1 AND CandidateId=N'{runtimeCheck}';
                    UPDATE [{logDatabase}].dbo.FindingLog SET DetailQuery=N'SELECT * FROM dq.OriginalDetail;', ReviewQuery=NULL
                    WHERE RunId=1 AND CandidateId=N'{runtimeCheck}';
                    """);
                var early = await Explain(master, finding);
                Assert.Contains("not captured", early.Notes["Saved check definition"], StringComparison.Ordinal);
                var references = Assert.Single(early.Grids);
                Assert.Equal(new[] { "Historical detail reference", "Historical review reference" }, references.Columns);
                Assert.Equal(new object[] { $"USE [{sourceDatabase}];\nSELECT * FROM dq.OriginalDetail;", DBNull.Value },
                    Assert.Single(references.Rows));
                // A registered source disappearing must leave an auditable execution attempt.
                await Execute(master, $"DROP DATABASE [{otherDatabase}];");
                await Execute(master, $"EXEC [{logDatabase}].dbo.Run @SourceDatabaseName=N'{otherDatabase}', @EmitResults=0;");
                await using (var missing = new SqlCommand($"""
                    SELECT COUNT(*) FROM [{logDatabase}].dbo.CheckReview WHERE RunId=(
                        SELECT MAX(RunId) FROM [{logDatabase}].dbo.RunLog WHERE SourceDatabaseName=N'{otherDatabase}')
                        AND Outcome=N'Execution error' AND Explanation LIKE N'%{otherDatabase}%';
                    """, master))
                    Assert.Equal(4, await missing.ExecuteScalarAsync());
                await Execute(master, $"""
                    DELETE FROM [{logDatabase}].dbo.CheckTransform WHERE SourceDatabaseName=N'{otherDatabase}';
                    DELETE FROM [{logDatabase}].dbo.CheckCatalog WHERE SourceDatabaseName=N'{otherDatabase}';
                    DELETE FROM [{logDatabase}].dbo.CheckSource WHERE SourceDatabaseName=N'{otherDatabase}';
                    """);
                await using (var diagnostics = new SqlCommand(diagnosticDashboard + $" @SourceDatabaseName=N'{otherDatabase}'", master))
                await using (var current = await diagnostics.ExecuteReaderAsync())
                {
                    do { Assert.False(await current.ReadAsync()); } while (await current.NextResultAsync());
                }
                await using var history = new SqlCommand($"""
                    SELECT COUNT(*) FROM [{logDatabase}].dbo.MeasurementEvidence
                    WHERE SourceDatabaseName=N'{otherDatabase}' AND Outcome=N'Execution error'
                    AND RunId=(SELECT MAX(RunId) FROM [{logDatabase}].dbo.MeasurementRuns WHERE SourceDatabaseName=N'{otherDatabase}');
                    """, master);
                Assert.Equal(4, await history.ExecuteScalarAsync());
            }
            finally
            {
                await Execute(master, $"DROP DATABASE IF EXISTS [{otherDatabase}];");
            }

        }
        finally
        {
            await Execute(master, $"ALTER DATABASE [{sourceDatabase}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{sourceDatabase}];");
            await Execute(master, $"IF DB_ID(N'{logDatabase}') IS NOT NULL BEGIN ALTER DATABASE [{logDatabase}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{logDatabase}]; END;");
            if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
        }
    }

    private static async Task Execute(SqlConnection connection, string sql)
    {
        await using var command = new SqlCommand(sql, connection) { CommandTimeout = 60 };
        await command.ExecuteNonQueryAsync();
    }

    private static async Task<List<ReviewRow>> RunReview(
        SqlConnection connection, string sql, bool verifyOutputId = false, bool hasSummary = false)
    {
        await using var command = new SqlCommand(sql, connection) { CommandTimeout = 60 };
        await using var reader = await command.ExecuteReaderAsync();
        var expectedPlacements = 0L;
        var findingsNeedingReview = 0L;
        var checksWithErrors = 0;
        var measurementCounts = new Dictionary<(string Outcome,string Decision), long>();
        if (hasSummary)
        {
            Assert.True(await reader.ReadAsync());
            expectedPlacements = reader.GetInt64(reader.GetOrdinal("Check placements"));
            findingsNeedingReview = reader.GetInt64(reader.GetOrdinal("Awaiting review"));
            checksWithErrors = reader.GetInt32(reader.GetOrdinal("Checks with execution errors"));
            Assert.Equal(4, reader.GetInt32(reader.GetOrdinal("Checks")));
            Assert.Equal("Unavailable", reader.GetString(reader.GetOrdinal("Binding evidence")));
            Assert.True(reader.IsDBNull(reader.GetOrdinal("Assessed")));
            Assert.False(await reader.ReadAsync());
            Assert.True(await reader.NextResultAsync()); // No binding assessments in this fixture.
            Assert.False(await reader.ReadAsync());
            Assert.True(await reader.NextResultAsync()); // No observations.
            Assert.False(await reader.ReadAsync());
            Assert.True(await reader.NextResultAsync());
            var generated = new Dictionary<string, int>();
            while (await reader.ReadAsync())
                generated.Add(reader.GetString(1), reader.GetInt32(2));
            Assert.Equal(3, generated["Generated measurement"]);
            Assert.Equal(1, generated["Generated pattern review"]);
            Assert.True(await reader.NextResultAsync());
            while (await reader.ReadAsync())
            {
                measurementCounts.Add((reader.GetString(1), reader.GetString(2)), reader.GetInt64(4));
                Assert.Equal(0L, reader.GetInt64(5)); // Every witness check has a placement.
            }
            Assert.True(await reader.NextResultAsync());
        }
        var review = await ReadRows(reader, showHints: true, dashboard: hasSummary);
        if (hasSummary)
        {
            Assert.Equal(expectedPlacements, review.Count);
            Assert.Equal(expectedPlacements, measurementCounts.Values.Sum());
            Assert.Equal(findingsNeedingReview, review.LongCount(r => r.Decision == "Awaiting review"));
            Assert.Equal(checksWithErrors, review.Where(r => r.LatestAttempt is "Execution error" or "Run interrupted").Select(r => r.Check).Distinct().Count());
            foreach (var group in review.GroupBy(r => (r.Outcome!,r.Decision!)))
                Assert.Equal(group.LongCount(), measurementCounts[group.Key]);
        }
        if (hasSummary)
        {
            foreach (var column in new[] { "TransformScriptId", "ObservationId", "CandidateId", "RunId" })
            {
                Assert.True(await reader.NextResultAsync());
                Assert.True(reader.GetOrdinal(column) >= 0);
            }
        }
        if (verifyOutputId)
        {
            Assert.True(await reader.NextResultAsync());
            Assert.True(await reader.ReadAsync());
            var runId = reader.GetInt64(0);
            Assert.True(runId > 0);
            Assert.All(review, row => Assert.Matches($"@RunId = {runId}(?:, @TransformScriptId = N'(?:[^']|'')+')?;$", row.Investigate));
            Assert.False(await reader.ReadAsync());
        }
        Assert.False(await reader.NextResultAsync());
        return review;
    }

    private static async Task<List<ReviewRow>> Read(SqlConnection connection, string qualifiedView)
    {
        await using var command = new SqlCommand(
            $"SELECT [Transform],[Check],Outcome,[Next step] AS Investigate FROM {qualifiedView};",
            connection) { CommandTimeout = 30 };
        await using var reader = await command.ExecuteReaderAsync();
        return await ReadRows(reader);
    }

    private static async Task<List<ReviewRow>> ReadRows(SqlDataReader reader, bool showHints = false, bool dashboard = false)
    {
        string[] columns = dashboard ? ["Source", "Transform", "Check", "Outcome", "Review decision", "Why look", "Last result UTC", "RunId", "Next step",
            "Latest attempt", "Latest attempt run", "Latest attempt SQL", "Placement note", "Latest attempt note"] : showHints ? ["Transform", "Check", "Why look", "Next step", "Outcome", "Review decision", "Review reason"]
            : ["Transform", "Check", "Outcome", "Investigate"];
        Assert.Equal(columns, Enumerable.Range(0, reader.FieldCount).Select(reader.GetName));
        var results = new List<ReviewRow>();
        while (await reader.ReadAsync())
            results.Add(new ReviewRow(
                reader.IsDBNull(reader.GetOrdinal("Transform")) ? null : reader.GetString(reader.GetOrdinal("Transform")),
                reader.GetString(reader.GetOrdinal("Check")),
                reader.GetString(reader.GetOrdinal(showHints ? "Why look" : "Outcome")),
                reader.GetString(reader.GetOrdinal(showHints ? "Next step" : "Investigate")))
            { Outcome = reader.GetString(reader.GetOrdinal("Outcome")),
              Decision = dashboard ? reader.GetString(reader.GetOrdinal("Review decision")) : null,
              LatestAttempt = dashboard && reader["Latest attempt"] is string attempt ? attempt : null });
        return results;
    }

    private static async Task<(Dictionary<string, string> Notes, List<EvidenceGrid> Grids)> Explain(
        SqlConnection connection, ReviewRow row)
    {
        Assert.NotNull(row.Investigate);
        await using var command = new SqlCommand(row.Investigate.TrimEnd(';') + ", @Investigate=1;", connection);
        await using var reader = await command.ExecuteReaderAsync();
        var notes = new Dictionary<string, string>(StringComparer.Ordinal);
        while (await reader.ReadAsync()) notes.Add(reader.GetString(0), reader.GetString(1));
        Assert.Equal(row.Check, notes["Check"]);
        var evidence = new List<EvidenceGrid>();
        while (await reader.NextResultAsync())
            evidence.Add(await ReadEvidenceGrid(reader));

        if (evidence.Count > 0 && notes.TryGetValue("Evidence query", out var query))
        {
            // The query shown in the first grid can be copied and run as-is from master.
            await using var replay = new SqlConnection(connection.ConnectionString);
            await replay.OpenAsync();
            await using var replayCommand = new SqlCommand(query, replay);
            await using var replayReader = await replayCommand.ExecuteReaderAsync();
            foreach (var grid in evidence)
            {
                var reproduced = await ReadEvidenceGrid(replayReader);
                Assert.Equal(grid.Columns, reproduced.Columns);
                Assert.Equal(grid.Rows, reproduced.Rows);
                if (grid != evidence[^1]) Assert.True(await replayReader.NextResultAsync());
            }
            Assert.False(await replayReader.NextResultAsync());
        }
        return (notes, evidence);
    }

    private static async Task<EvidenceGrid> Replay(SqlConnection origin, string sql)
    {
        await using var connection = new SqlConnection(origin.ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();
        return await ReadEvidenceGrid(reader);
    }

    private static async Task<EvidenceGrid> ReadEvidenceGrid(SqlDataReader reader)
    {
        var columns = Enumerable.Range(0, reader.FieldCount).Select(reader.GetName).ToArray();
        var rows = new List<object[]>();
        while (await reader.ReadAsync())
        {
            var values = new object[reader.FieldCount];
            reader.GetValues(values);
            rows.Add(values);
        }
        return new EvidenceGrid(columns, rows);
    }

    private sealed record EvidenceGrid(string[] Columns, List<object[]> Rows);
    private sealed record ReviewRow(string? Transform, string Check, string Detail, string? Investigate)
    {
        public string? Outcome { get; init; }
        public string? Decision { get; init; }
        public string? LatestAttempt { get; init; }
    }
}
