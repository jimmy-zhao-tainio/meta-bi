using System.Data;
using System.Text.Json;
using System.Text.RegularExpressions;
using MetaBi.Tests.Common;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Tests;

public sealed class GrafanaReportingTests
{
    [Fact, Trait("Category", "Integration")]
    public async Task MonitoringReconcilesActiveAssessmentFindingsAndCurrentCheckReviewsWithOnlyAggregateViewAccess()
    {
        var db = "DqGrafana_" + Guid.NewGuid().ToString("N");
        await using var connection = new SqlConnection("Server=.;Database=master;Integrated Security=true;TrustServerCertificate=true;Encrypt=false;Pooling=false");
        await connection.OpenAsync();
        async Task Exec(string sql)
        {
            await using var command = new SqlCommand(sql, connection);
            await command.ExecuteNonQueryAsync();
        }
        await Exec($"CREATE DATABASE [{db}]");
        try
        {
            connection.ChangeDatabase(db);
            foreach (var file in new[] { "MetaDQ.Operational.sql", "MetaDQ.Explain.sql", "MetaDQ.Reporting.sql" })
            {
                var sql = (await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, file)))
                    .Replace("[MetaDQ]", $"[{db}]", StringComparison.Ordinal).Replace("N'MetaDQ'", $"N'{db}'", StringComparison.Ordinal);
                foreach (var batch in Regex.Split(sql, @"(?m)^GO\s*$").Where(b => !string.IsNullOrWhiteSpace(b))) await Exec(batch);
            }
            async Task<DataTable> Query(string sql)
            {
                await using var command = new SqlCommand(sql, connection);
                await using var reader = await command.ExecuteReaderAsync();
                var table = new DataTable();
                table.Load(reader);
                return table;
            }

            DataSet ReadDashboard(string? source = null)
            {
                using var command = new SqlCommand(source is null ? "EXEC dbo.Dashboard @Details=1;" : "EXEC dbo.Dashboard @SourceDatabaseName=@source,@Details=1;", connection);
                if (source is not null) command.Parameters.Add("@source", SqlDbType.NVarChar, 128).Value = source;
                using var adapter = new SqlDataAdapter(command);
                var result = new DataSet();
                adapter.Fill(result);
                Assert.Equal(3, result.Tables.Count);
                var expectedOrder = new[] { "Scope", "Source", "Source" };
                Assert.Equal(expectedOrder, result.Tables.Cast<DataTable>().Select(t => t.Columns[0].ColumnName));
                Assert.Equal(new[] { "Source", "Latest attempt", "Alarm", "Object", "Check", "Outcome", "Review decision",
                    "Review reason", "Evidence", "Check SQL", "Latest attempt note" },
                    result.Tables[2].Columns.Cast<DataColumn>().Select(c => c.ColumnName));
                return result;
            }

            var dashboards = Path.Combine(CliTestRunner.FindRepositoryRoot(), "MetaDataQuality", "Grafana");
            using var doc = JsonDocument.Parse(await File.ReadAllBytesAsync(Path.Combine(dashboards, "overview.json")));
            var board = doc.RootElement;
            Assert.Empty(board.GetProperty("templating").GetProperty("list").EnumerateArray());
            Assert.Empty(board.GetProperty("links").EnumerateArray());
            Assert.Equal("MetaDataQuality", board.GetProperty("title").GetString());
            var panels = board.GetProperty("panels").EnumerateArray().ToArray();
            Assert.Equal(2, panels.Length);
            var panel = panels[0];
            var locationsSql = panels[1].GetProperty("targets")[0].GetProperty("rawSql").GetString()!;
            Assert.Equal("text", panel.GetProperty("type").GetString());
            var summaryTemplate = panel.GetProperty("options").GetProperty("content").GetString()!;
            Assert.Contains("{{TotalOpenFindings}}", summaryTemplate);
            Assert.Contains("{{OpenFindingCount}}", summaryTemplate);
            Assert.Contains("{{OpenChecks}}", summaryTemplate);
            Assert.Contains("{{CriticalAlarms}}", summaryTemplate);
            Assert.Contains("{{WarningAlarms}}", summaryTemplate);
            Assert.Contains("{{#if PublicationStatus}}", summaryTemplate);
            Assert.Contains("Measurements pending", summaryTemplate);
            Assert.Contains("{{FinishedChecks}} of {{PlannedChecks}} complete", summaryTemplate);
            Assert.Contains("Refresh failed", summaryTemplate);
            Assert.Contains("Showing previous results", summaryTemplate);
            Assert.Contains("Refresh incomplete", summaryTemplate);
            Assert.Contains("Some measurements are missing or out of date", summaryTemplate);
            Assert.Contains("Findings by check", summaryTemplate);
            Assert.Contains("{{DismissedChecks}}", summaryTemplate);
            Assert.Contains("Target contract violations", summaryTemplate);
            var worklistTemplate = panels[1].GetProperty("options").GetProperty("content").GetString()!;
            foreach (var hidden in new[] { "Coverage", "Binding", "Limitation", "Join comparison unavailable",
                "TotalAssessedTransforms", "Measured", "registered checks", "Execution error", "TimedOut", "Timed out",
                "LatestAttempt", "AttemptNote", "Not run", "Awaiting results", "Unavailable", "Baseline recorded" })
                Assert.DoesNotContain(hidden, summaryTemplate + worklistTemplate, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("{{ReviewStatus}}", worklistTemplate);
            Assert.Contains("{{ReviewReason}}", worklistTemplate);
            Assert.Contains("{{AlarmLevel}}", worklistTemplate);
            Assert.Contains("{{CheckSql}}", worklistTemplate);
            var monitorSql = Assert.Single(panel.GetProperty("targets").EnumerateArray()).GetProperty("rawSql").GetString()!;
            Assert.DoesNotContain("viewPanel=", board.GetRawText());
            var empty = Assert.Single((await Query("SELECT * FROM dbo.MonitoringOverview")).AsEnumerable());
            Assert.True(empty.IsNull("Assessed"));
            Assert.True(empty.IsNull("Executed"));
            var emptyDisplay = Assert.Single((await Query(monitorSql)).AsEnumerable());
            Assert.True(emptyDisplay.IsNull("TotalOpenFindings"));
            Assert.Equal(0L, emptyDisplay["SourceCount"]);
            foreach (var hidden in new[] { "TotalAssessedTransforms", "MeasuredChecks", "TotalChecks", "CoverageCount",
                "BindingFindings", "OtherLimits", "TimedOutChecks", "ExecutionErrors", "UnavailableChecks" })
                Assert.False(emptyDisplay.Table.Columns.Contains(hidden));
            Assert.True(emptyDisplay.IsNull("Label"));

            var emptyDashboard = ReadDashboard();
            Assert.Empty(emptyDashboard.Tables[2].Rows);
            Assert.True(emptyDashboard.Tables[2].Columns.Contains("Check SQL"));
            Assert.True(emptyDashboard.Tables[0].Rows[0].IsNull("Open findings"));
            Assert.Empty(emptyDashboard.Tables[1].Rows);

            await Exec("""
                INSERT dbo.Assessment(SourceDatabaseName, PackHash, BindingAnalysisId, RegisteredAtUtc)
                VALUES ('Example',0x01,'original','20260101'),('Example',0x02,NULL,'20260202'),('Other',0x03,'other','20260203');
                INSERT dbo.CheckSource(SourceDatabaseName,AssessmentId) VALUES('Example',1),('Other',3);
                INSERT dbo.AssessmentTransform VALUES
                    (1,1,'t1','Transform one','Validation failed'),(1,2,'t2','Transform two','Validated'),
                    (1,3,'t3','Unresolved transform','Binding failed'),
                    (3,1,'t1','Transform one','Validated');
                INSERT dbo.AssessmentFinding(AssessmentId,FindingNo,TransformNo,ObservationId,FindingClass,Category,
                    SiteId,FieldId,Explanation,ObservedValue,ExpectedValue)
                VALUES (1,1,1,'f1','Target contract violation','Data type mismatch','site1',N'Fält 1','first','text','int'),
                    (1,2,1,'f2','Target contract violation','Data type mismatch','site2',N'Fält 2','second','date','int'),
                    (1,3,1,'f3','Join comparison limitation','Join comparison unavailable','site3',NULL,'third',NULL,NULL),
                    (1,4,1,'f4','Validation limitation','Write type unresolved','site4',NULL,'fourth',NULL,NULL),
                    (1,5,3,'f5','Binding limitation','ColumnQualifierAmbiguous','site5',NULL,'fifth',NULL,NULL),
                    (1,6,3,'f6','Binding limitation','UnsupportedColumnReferenceShape','site6',NULL,'sixth',NULL,NULL);
                INSERT dbo.AssessmentCandidate(AssessmentId,CandidateNo,CandidateId,CheckName,GenerationOutcome,Reason)
                VALUES (1,1,'check','Check','Generated measurement',NULL),(1,2,'skip','Skipped','Cannot generate',N'Row key <Månad> is unspecified.'),
                    (1,3,'error','Error','Generated measurement',NULL),(1,4,'pattern','Pattern','Generated pattern review',NULL),
                    (1,5,'skip2','Also skipped','Cannot generate',N'Row key <Månad> is unspecified.'),
                    (1,6,'unknown','Unknown','Cannot generate',' '),(1,7,'noquery','Missing definition','No SQL produced',NULL),
                    (1,8,'excluded','Excluded','Outside generation scope',NULL);
                INSERT dbo.AssessmentPlacement VALUES(1,1,1),(1,1,2),(1,2,1),(1,2,2),(1,4,1);
                INSERT dbo.RunLog(SourceDatabaseName,AssessmentId,Status,StartedAtUtc,CompletedAtUtc,TransformScriptId) VALUES
                    ('Example',1,'Completed','20260101','20260101',NULL),
                    ('Example',1,'CompletedWithErrors','20260103','20260103',NULL),
                    ('Example',1,'Completed','20260104','20260104','t1'),
                    ('Example',1,'Running','20260105',NULL,NULL);
                UPDATE dbo.CheckSource SET PublishedRunId=1 WHERE SourceDatabaseName='Example';
                INSERT dbo.RunCheck(RunId,CandidateId,SummaryView,StartedAtUtc,CompletedAtUtc,MeasurementSql,ErrorMessage)
                VALUES (1,'check','r','20260101','20260101',N'  SELECT N''Månad'';  ',NULL),
                       (2,'check','r','20260103','20260103',N'SELECT 99;',NULL),
                       (2,'error','r','20260103','20260103',NULL,'test error'),
                       (2,'pattern','r','20260103','20260103',NULL,NULL);
                INSERT dbo.FindingLog(RunId,CandidateId,FindingGroupCount,TotalSuspectCount,OutputMode,
                    DQView,Issue,Relationship,TransformViews,GeneratedView,RecommendedAction,FindingTitle)
                VALUES (1,'check',0,0,'RuntimeCheck','r','issue','join','t1','r','review','Missing references'),
                       (2,'check',1,5,'RuntimeCheck','r','issue','join','t1','r','review','Missing references'),
                       (2,'pattern',1,1,'SemanticReviewFinding','r','issue','join','t1','r','review','Pattern');
                INSERT dbo.CheckCatalog(SourceDatabaseName,CandidateId,CheckName,SummaryView,WithClause,SummaryBody,DetailSql,PerInputRow)
                    SELECT 'Example',CandidateId,CheckName,'r','','','',0 FROM dbo.AssessmentCandidate
                    WHERE GenerationOutcome IN ('Generated measurement','Generated pattern review');
                INSERT dbo.CheckTransform VALUES ('Example','check','t1','Transform one'),('Example','check','t2','Transform two'),
                    ('Example','pattern','t1','Transform one');
                UPDATE dbo.RunLog SET TransformName='Transform one' WHERE RunId=3;
                INSERT dbo.RunCheck(RunId,CandidateId,SummaryView,CompletedAtUtc) VALUES (3,'check','r','20260104'),(4,'check','r',NULL);
                INSERT dbo.FindingLog(RunId,CandidateId,FindingGroupCount,TotalSuspectCount,OutputMode,
                    DQView,Issue,Relationship,TransformViews,GeneratedView,RecommendedAction,FindingTitle)
                    SELECT 3,CandidateId,FindingGroupCount,TotalSuspectCount,OutputMode,DQView,Issue,Relationship,
                        TransformViews,GeneratedView,RecommendedAction,FindingTitle FROM dbo.FindingLog WHERE RunId=2 AND CandidateId='check';
                EXEC dbo.MarkNoIssue @RunId=3,@CheckNo=1,@Reason=N'Expected in transform one';
                CREATE USER DashboardReader WITHOUT LOGIN;
                """);
            var scopedAssessment = ReadDashboard("Example");
            var scopedTotals = Assert.Single(scopedAssessment.Tables[0].AsEnumerable());
            Assert.Equal(3L, scopedTotals["Transformations assessed"]);
            Assert.Equal(0L, scopedTotals["Sources with unknown transform total"]);
            var worklist = scopedAssessment.Tables[2].AsEnumerable().ToArray();
            Assert.Equal(6, worklist.Length); // Two contract violations, two shared placements, one pattern, one execution error.
            Assert.Equal("Execution error", worklist[0]["Outcome"]);
            var transforms = worklist[1..].Select(row => (string)row["Object"]).ToArray();
            Assert.Equal(transforms.Order(StringComparer.Ordinal), transforms);
            var shared = worklist.Where(row => Equals(row["Check"], "Missing references")).ToArray();
            Assert.Equal(new[] { "Transform one", "Transform two" }, shared.Select(row => (string)row["Object"]));
            Assert.Equal(new[] { "Dismissed by reviewer", "Awaiting review" }, shared.Select(row => (string)row["Review decision"]));
            Assert.Equal($"EXEC [{db}].dbo.[Check] @CheckNo = 1, @RunId = 3;", shared[0]["Check SQL"]);
            Assert.Equal($"EXEC [{db}].dbo.[Check] @CheckNo = 1, @RunId = 2, @TransformScriptId = N't2';", shared[1]["Check SQL"]);
            var historicalSql = await Query("SELECT MeasurementSql FROM dbo.MeasurementEvidence WHERE RunId=1");
            Assert.Equal("  SELECT N'Månad';  ", historicalSql.Rows[0][0]);
            var categories = (await Query("SELECT Population, Category, Findings FROM dbo.MonitoringDistribution")).AsEnumerable();
            Assert.Equal(2L, Assert.Single(categories, r => (string)r["Category"] == "Data type mismatch")["Findings"]);
            Assert.Equal(2L, Assert.Single(categories, r => (string)r["Category"] == "Missing references" && (string)r["Population"] == "Suspect")["Findings"]);
            Assert.Equal(4, categories.Count(r => (string)r["Population"] == "Limitations"));
            var excluded = Assert.Single(categories, r => (string)r["Population"] == "Excluded");
            Assert.Equal("Outside generation scope", excluded["Category"]);
            Assert.Equal(1L, excluded["Findings"]);
            var historicalAssessments = (await Query("SELECT * FROM dbo.MonitoringAssessment")).AsEnumerable();
            Assert.Contains(historicalAssessments, r => (long)r["AssessmentId"] == 2 && r.IsNull("Assessed"));
            var historicalRuns = (await Query("SELECT * FROM dbo.MonitoringRun ORDER BY RunId")).AsEnumerable();
            Assert.Equal(new long[] { 0, 2 }, historicalRuns.Select(r => (long)r["Suspect"]));
            foreach (var view in new[] { "MonitoringOverview", "MonitoringDistribution" })
                await Exec($"GRANT SELECT ON dbo.{view} TO DashboardReader");
            await Exec("GRANT SELECT ON dbo.DashboardSummary TO DashboardReader; GRANT SELECT ON dbo.MonitoringFindingLocations TO DashboardReader");
            await Exec("EXECUTE AS USER = 'DashboardReader';");
            var denied = await Assert.ThrowsAsync<SqlException>(() => Query("SELECT * FROM dbo.MeasurementEvidence"));
            Assert.Equal(229, denied.Number);

            var overview = Assert.Single((await Query("SELECT * FROM dbo.MonitoringOverview")).AsEnumerable());
            Assert.Equal(4L, overview["Assessed"]);
            Assert.Equal(50m, overview["ValidatedPercent"]);
            Assert.Equal(1L, overview["Affected"]);
            Assert.Equal(2L, overview["Violations"]);
            Assert.Equal(2L, overview["Sources"]);
            Assert.Equal(1L, overview["MeasuredSources"]);
            Assert.Equal(new DateTime(2026,1,3), overview["LatestMeasurementUtc"]);
            Assert.Equal(2L, overview["Generated"]);
            Assert.Equal(4L, overview["CannotGenerate"]);
            Assert.Equal(2L, overview["Executed"]);
            Assert.Equal(1L, overview["Errors"]);
            Assert.Equal(0L, overview["ClearResults"]);
            Assert.Equal(2L, overview["Suspect"]);
            Assert.Equal(1L, overview["Dismissed"]);
            Assert.Equal(1L, overview["AwaitingReview"]);
            var locations = await Query(locationsSql);
            Assert.Equal(5, locations.Rows.Count);
            Assert.Equal(2, locations.AsEnumerable().Count(r => Equals(r["Outcome"], "Target contract violation")));
            Assert.Equal(2, locations.AsEnumerable().Count(r => Equals(r["ReviewStatus"], "Awaiting review")));
            Assert.Equal("Marked no issue", locations.Rows[^1]["ReviewStatus"]);
            Assert.Equal("Expected in transform one", locations.Rows[^1]["ReviewReason"]);
            Assert.Equal(shared[0]["Check SQL"], locations.Rows[^1]["CheckSql"]);
            Assert.Equal(new[] { "Source", "Transform", "Finding", "Meaning", "Evidence", "ReviewStatus", "ReviewReason", "CheckSql", "Outcome", "ReviewDecision", "RuleObject", "AlarmLevel" },
                locations.Columns.Cast<DataColumn>().Select(c => c.ColumnName));
            var display = (await Query(monitorSql)).AsEnumerable().ToArray();
            var metrics = display[0];
            Assert.Equal(1L, metrics["SourceCount"]);
            Assert.All(display, row => Assert.Equal("Example", row["SourceDatabaseName"]));
            var sourceRow = Assert.Single(display, row => Equals(row["Population"], "Sources"));
            Assert.Equal("Example", sourceRow["Label"]);
            Assert.Equal("Running", sourceRow["PublicationStatus"]);
            Assert.True((bool)sourceRow["HasPublishedResults"]);
            Assert.Equal(0, Convert.ToInt32(sourceRow["FinishedChecks"]));
            Assert.Equal(1, Convert.ToInt32(sourceRow["PlannedChecks"]));
            Assert.All(display.Where(row => row != sourceRow), row => Assert.True(row.IsNull("PublicationStatus")));
            Assert.Equal(4L, metrics["TotalOpenFindings"]);
            Assert.Equal(2L, metrics["ContractFindings"]);
            var diagnostics = (await Query("SELECT * FROM dbo.DashboardSummary(NULL)")).Rows[0];
            Assert.Equal(4L, diagnostics["TotalAssessedTransforms"]);
            Assert.Equal(0L, diagnostics["SourcesWithoutTransformCount"]);
            Assert.Equal(2L, diagnostics["BindingFindings"]);
            Assert.Equal(2L, diagnostics["OtherLimits"]);
            Assert.Equal(4L, diagnostics["Limitations"]);
            Assert.Equal(2L, metrics["OpenChecks"]);
            Assert.Equal(1L, sourceRow["DismissedCount"]);
            Assert.Equal(1L, metrics["DismissedChecks"]);
            Assert.Equal(new (string, string, long, decimal)[] {
                ("Check findings", "Missing references", 2, 100m),
                ("Check findings", "Pattern", 1, 50m),
                ("Structural", "Data type", 2, 100m)
            }, display.Where(r => (string)r["Population"] != "Sources").Select(r => ((string)r["Population"], (string)r["Label"],
                (long)r["FindingCount"], (decimal)r["CategoryPercent"])));

            await Exec("""
                REVERT;
                EXEC dbo.FinishCheckRun @RunId=4, @Interrupted=1, @EmitResults=0;
                INSERT dbo.RunLog(SourceDatabaseName,AssessmentId,Status,StartedAtUtc,CompletedAtUtc,TransformScriptId,TransformName)
                    VALUES ('Example',1,'Completed','20260106','20260106','t2','Transform two');
                INSERT dbo.RunCheck(RunId,CandidateId,SummaryView,CompletedAtUtc) VALUES (5,'check','r','20260106');
                INSERT dbo.FindingLog(RunId,CandidateId,FindingGroupCount,TotalSuspectCount,OutputMode,
                    DQView,Issue,Relationship,TransformViews,GeneratedView,RecommendedAction,FindingTitle)
                    SELECT 5,CandidateId,FindingGroupCount,TotalSuspectCount,OutputMode,DQView,Issue,Relationship,
                        TransformViews,GeneratedView,RecommendedAction,FindingTitle FROM dbo.FindingLog WHERE RunId=2 AND CandidateId='check';
                EXEC dbo.MarkNoIssue @RunId=5,@CheckNo=1,@Reason=N'Expected in transform two';
                """);
            var reviewed = Assert.Single((await Query(monitorSql)).AsEnumerable(), row => Equals(row["Population"], "Sources"));
            Assert.Equal("Failed", reviewed["PublicationStatus"]);
            Assert.Equal(3L, reviewed["TotalOpenFindings"]); // Two contract violations and one pattern awaiting review.
            Assert.Equal(5L, (await Query("SELECT TOP (1) TotalFindings FROM dbo.DashboardSummary(NULL)")).Rows[0][0]);
            Assert.Equal(3L, ReadDashboard("Example").Tables[0].Rows[0]["Open findings"]);
            Assert.Equal(1L, reviewed["OpenChecks"]);
            Assert.Equal(2L, reviewed["DismissedCount"]);
            await Exec("""
                DELETE dbo.CheckTransform WHERE SourceDatabaseName='Example';
                DELETE dbo.CheckCatalog WHERE SourceDatabaseName='Example';
                UPDATE dbo.CheckSource SET AssessmentId=2 WHERE SourceDatabaseName='Example';
                """);
            var pending = Assert.Single((await Query(monitorSql)).AsEnumerable(), row => Equals(row["Population"], "Sources"));
            Assert.Equal("Pending", pending["PublicationStatus"]);
            Assert.Equal(3L, pending["TotalOpenFindings"]);
            Assert.Equal(2L, pending["DismissedCount"]);
            Assert.Equal(5, (await Query(locationsSql)).Rows.Count);
            await Exec("""
                INSERT dbo.RunLog(SourceDatabaseName,AssessmentId,Status,StartedAtUtc,CompletedAtUtc)
                    VALUES ('Example',2,'Completed','20260107','20260107');
                UPDATE dbo.CheckSource SET PublishedRunId=SCOPE_IDENTITY() WHERE SourceDatabaseName='Example';
                """);
            var refreshed = Assert.Single((await Query("SELECT * FROM dbo.MonitoringOverview")).AsEnumerable());
            Assert.Equal(1L, refreshed["AssessedSources"]);
            Assert.Equal(1L, refreshed["MeasuredSources"]);
            Assert.Equal(0L, refreshed["Executed"]);
            Assert.Equal(new DateTime(2026,1,7), refreshed["LatestMeasurementUtc"]);
            Assert.Equal(0L, refreshed["Affected"]);
            async Task AssertNoVisibleSources()
            {
                var row = Assert.Single((await Query(monitorSql)).AsEnumerable());
                Assert.Equal(0L, row["TotalOpenFindings"]);
                Assert.Equal(0L, row["SourceCount"]);
                Assert.True(row.IsNull("SourceDatabaseName"));
                Assert.True(row.IsNull("Label"));
                Assert.True(row.IsNull("PublicationStatus"));
                Assert.Empty((await Query(locationsSql)).Rows);
            }
            await AssertNoVisibleSources();
            var scopedWithoutCount = Assert.Single(ReadDashboard("Example").Tables[0].AsEnumerable());
            Assert.True(scopedWithoutCount.IsNull("Transformations assessed"));
            Assert.Equal(1L, scopedWithoutCount["Sources with unknown transform total"]);
            var unmeasured = (await Query("SELECT * FROM dbo.DashboardSummary(NULL)")).Rows[0];
            Assert.Equal(1L, unmeasured["TotalAssessedTransforms"]);
            Assert.Equal(1L, unmeasured["SourcesWithoutTransformCount"]);
            Assert.Equal(1L, unmeasured["SourcesWithoutMeasurement"]);
            await Exec("INSERT dbo.AssessmentCandidate(AssessmentId,CandidateNo,CandidateId,CheckName,GenerationOutcome) VALUES (3,1,'c','C','Generated measurement')");
            await AssertNoVisibleSources();
            await Exec("""
                INSERT dbo.CheckCatalog(SourceDatabaseName,CandidateId,CheckName,SummaryView,WithClause,SummaryBody,DetailSql,PerInputRow)
                    VALUES ('Other','c','C','r','','','',0);
                """);
            var firstRefresh = Assert.Single((await Query(monitorSql)).AsEnumerable());
            Assert.Equal("Other", firstRefresh["SourceDatabaseName"]);
            Assert.Equal("Pending", firstRefresh["PublicationStatus"]);
            Assert.False((bool)firstRefresh["HasPublishedResults"]);
            Assert.Equal(0L, firstRefresh["SourceCount"]);
            Assert.Equal(0L, firstRefresh["TotalOpenFindings"]);
            Assert.Empty((await Query(locationsSql)).Rows);
            await Exec("DELETE dbo.CheckCatalog WHERE SourceDatabaseName='Other';");
            await Exec("""
                INSERT dbo.AssessmentFinding(AssessmentId,FindingNo,TransformNo,ObservationId,FindingClass,Category,SiteId,Explanation)
                    VALUES (3,1,1,'binding','Binding limitation','ColumnQualifierAmbiguous','site','Unresolved qualifier');
                """);
            await AssertNoVisibleSources();
            var bindingOnly = Assert.Single((await Query("SELECT * FROM dbo.DashboardSummary(NULL) WHERE Population='Limitations'")).AsEnumerable());
            Assert.True(bindingOnly.IsNull("FindingCount"));
            Assert.Equal(0L, bindingOnly["TotalOpenFindings"]);
            Assert.Equal(1L, bindingOnly["CoverageCount"]);
            Assert.Equal(1L, bindingOnly["BindingFindings"]);
            Assert.Equal(0L, bindingOnly["FlaggedChecks"]);
            Assert.Equal(1L, bindingOnly["SourcesWithoutMeasurement"]);

            await Exec("""
                INSERT dbo.CheckSource(SourceDatabaseName,AssessmentId) VALUES ('Earlier pack',NULL);
                INSERT dbo.CheckCatalog(SourceDatabaseName,CandidateId,CheckName,SummaryView,WithClause,SummaryBody,DetailSql,PerInputRow)
                    VALUES ('Earlier pack','check','Earlier check','r','','','',0);
                INSERT dbo.RunLog(SourceDatabaseName,AssessmentId,StartedAtUtc,CompletedAtUtc,Status)
                    VALUES ('Earlier pack',NULL,'20260108','20260108','Completed'),('Saved only',NULL,'20260108','20260108','Completed');
                INSERT dbo.RunCheck(RunId,CandidateId,SummaryView,CompletedAtUtc)
                    SELECT RunId,'check','r',CompletedAtUtc FROM dbo.RunLog WHERE SourceDatabaseName IN ('Earlier pack','Saved only');
                INSERT dbo.FindingLog(RunId,CandidateId,FindingGroupCount,TotalSuspectCount,OutputMode,
                    DQView,Issue,Relationship,TransformViews,GeneratedView,RecommendedAction,FindingTitle)
                    SELECT RunId,'check',1,12,'RuntimeCheck','r','issue','join','t','v','review','Missing references'
                    FROM dbo.RunLog WHERE SourceDatabaseName IN ('Earlier pack','Saved only');
                """);
            var totals = ReadDashboard();
            var finding = Assert.Single(totals.Tables[2].AsEnumerable());
            Assert.Equal("Earlier pack", finding["Source"]);
            Assert.Equal("Suspect rows found", finding["Outcome"]);
            Assert.StartsWith($"EXEC [{db}].dbo.[Check] @CheckNo = 1, @RunId = ", (string)finding["Check SQL"]);
            var headline = totals.Tables[0].Rows[0];
            Assert.Equal("All sources", headline["Scope"]);
            Assert.True(headline.IsNull("Source"));
            Assert.Equal(1L, headline["Open findings"]);
            Assert.Equal(1L, headline["Awaiting review"]);
            Assert.Equal(1L, headline["Binding diagnostics"]);
            var chart = (await Query(monitorSql)).AsEnumerable().ToArray();
            Assert.All(chart, row => Assert.Equal(headline["Open findings"], row["TotalOpenFindings"]));
            var categoryCounts = totals.Tables[1].AsEnumerable().ToDictionary(r => ((string)r["Source"], (string)r["Category"]), r => (long)r["Count"]);
            Assert.Equal(2, categoryCounts.Count);
            Assert.Equal(1L, categoryCounts[("Other", "Ambiguous column qualifier")]);
            Assert.Equal(1L, categoryCounts[("Earlier pack", "Missing references")]);
            Assert.All(chart, row => Assert.Equal("Earlier pack", row["SourceDatabaseName"]));
            foreach (var row in chart.Where(r => (string)r["Population"] != "Sources"))
                Assert.Equal(categoryCounts[((string)row["SourceDatabaseName"], (string)row["Label"])],
                    row["FindingCount"]);
            var statuses = totals.Tables[0].AsEnumerable().Skip(1).ToDictionary(r => (string)r["Source"]);
            Assert.Equal(3, statuses.Count);
            Assert.Equal(0L, statuses["Example"]["Open findings"]);
            Assert.Equal(1L, statuses["Other"]["Binding diagnostics"]);
            Assert.Equal(0L, statuses["Other"]["Awaiting review"]);
            var sharedTransform = await Query("EXEC dbo.Dashboard @Transform=N't';");
            var identified = Assert.Single(sharedTransform.AsEnumerable());
            Assert.Equal("Earlier pack", identified["Source"]);
            Assert.Equal(1L, identified["Findings"]);
            var bySource = (await Query("EXEC dbo.Dashboard;")).AsEnumerable().Skip(1).ToDictionary(r => (string)r["Source"]);
            Assert.Equal(3, bySource.Count);
            Assert.Equal(0L, bySource["Example"]["Open findings"]);
            foreach (var row in chart.Where(r => (string)r["Population"] == "Sources"))
                Assert.Equal(row["OpenFindingCount"], bySource[(string)row["Label"]]["Open findings"]);
            var scoped = Assert.Single(ReadDashboard("Earlier pack").Tables[0].AsEnumerable());
            Assert.Equal("Earlier pack", scoped["Source"]);
            Assert.Equal(1L, scoped["Awaiting review"]);
            Assert.Equal(1L, scoped["Open findings"]);
            Assert.Equal(1L, scoped["Checks with results"]);
            Assert.All(ReadDashboard("Saved only").Tables.Cast<DataTable>(), table => Assert.Empty(table.Rows));
            var saved = Assert.Single((await Query("SELECT * FROM dbo.MeasurementEvidence WHERE SourceDatabaseName=N'Saved only'")).AsEnumerable());
            Assert.Equal("Suspect rows found", saved["Outcome"]);
        }
        finally
        {
            await connection.CloseAsync();
            await connection.OpenAsync();
            await Exec($"DROP DATABASE [{db}]");
        }
    }
}
