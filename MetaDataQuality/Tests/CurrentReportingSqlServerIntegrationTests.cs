using System.Data;
using System.Text.Json;
using System.Text.RegularExpressions;
using MetaBi.Tests.Common;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Tests;

[Trait("Category", "Integration")]
public sealed class CurrentReportingSqlServerIntegrationTests : IAsyncLifetime
{
    private readonly string database = "DqCurrent_" + Guid.NewGuid().ToString("N");
    private readonly SqlConnection connection = new("Server=.;Database=master;Integrated Security=true;TrustServerCertificate=true;Encrypt=false;Pooling=false");

    [Fact]
    public async Task PendingChecksAreDiscoverableAndCanBeMeasuredOnePlacementAtATime()
    {
        await Register("shared", "t1", "Orders", 5);
        await Register("clean", "t1", "Orders", 0);
        await Execute($"""
            UPDATE dbo.Assessment SET BindingAnalysisId=N'analysis';
            INSERT dbo.CheckTransform VALUES (N'{database}',N'shared',N't2',N'Invoices');
            """);

        async Task<DataRow[]> ReadWorklist(long findingCount, int pendingCount, long measured)
        {
            var dashboard = await Query("EXEC dbo.Dashboard");
            var ssms = dashboard.Tables[0].Rows[0];
            var grafana = (await Query(GrafanaPanel(0).Sql)).Tables[0].Rows[0];
            Assert.Equal(measured, ssms["Checks with results"]);
            Assert.Equal(measured, grafana["MeasuredChecks"]);
            Assert.Equal(2L, ssms["Checks"]);
            Assert.Equal(ssms["Checks"], grafana["TotalChecks"]);
            Assert.Equal(findingCount, ssms["Open findings"]);
            Assert.Equal(ssms["Open findings"], grafana["TotalOpenFindings"]);
            var pending = dashboard.Tables[2].AsEnumerable().Where(r => Equals(r["Outcome"], "Not run")).ToArray();
            var panel = (await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable().ToArray();
            Assert.Equal(findingCount + pendingCount, panel.LongLength);
            Assert.Equal(pendingCount, pending.Length);
            Assert.Equal(pending.Select(r => (string)r["Run check"]).Order(),
                panel.Where(r => Equals(r["Outcome"], "Not run")).Select(r => (string)r["MeasureSql"]).Order());
            return pending;
        }

        var rows = await ReadWorklist(0, 3, 0);
        var first = Assert.Single(rows, r => Equals(r["Check"], "shared") && Equals(r["Transform"], "Orders"));
        await Execute((string)first["Run check"]);
        Assert.Equal(1L, (await Query("SELECT COUNT_BIG(*) FROM dbo.RunCheck WHERE RunId=1")).Tables[0].Rows[0][0]);
        rows = await ReadWorklist(1, 2, 1);
        Assert.Contains(rows, r => Equals(r["Check"], "shared") && Equals(r["Transform"], "Invoices"));
        await Execute((string)Assert.Single(rows, r => Equals(r["Check"], "clean"))["Run check"]);
        await ReadWorklist(1, 1, 2);
        var transform = Assert.Single((await Query("EXEC dbo.Dashboard @Transform=N't1'")).Tables[0].AsEnumerable());
        Assert.Equal(2L, transform["Checks"]);
        Assert.Equal(1L, transform["Finding placements"]);
        Assert.Equal(0L, transform["Check placements not run"]);
        Assert.Equal(0L, (await Query("SELECT COUNT_BIG(*) FROM dbo.MonitoringRun")).Tables[0].Rows[0][0]);
    }

    [Fact]
    public async Task SharedCheckStaysOpenUntilItsLastFlaggedPlacementIsReviewed()
    {
        await Register("shared", "t1", "Orders", 5);
        await Execute($"INSERT dbo.CheckTransform VALUES (N'{database}',N'shared',N't2',N'Invoices');");
        await Measure("t1");
        await Measure("t2");

        async Task AssertReport(long open, string ordersDecision, string invoicesDecision)
        {
            var dashboard = await Query("EXEC dbo.Dashboard");
            var summary = dashboard.Tables[0].Rows[0];
            var panel = (await Query(GrafanaPanel(0).Sql)).Tables[0].Rows[0];
            Assert.Equal(open, summary["Open findings"]);
            Assert.Equal(open, panel["TotalOpenFindings"]);
            Assert.Equal(open, summary["Checks awaiting review"]);
            Assert.Equal(1L, summary["Checks with results"]);
            var rows = dashboard.Tables[2].AsEnumerable().ToDictionary(row => (string)row["Transform"]);
            Assert.Equal(2, rows.Count);
            Assert.Equal(ordersDecision, rows["Orders"]["Review decision"]);
            Assert.Equal(invoicesDecision, rows["Invoices"]["Review decision"]);
            Assert.All(rows.Values, row =>
            {
                Assert.Equal("Suspect rows found", row["Outcome"]);
                Assert.Equal("5 rows had no match.", row["Evidence"]);
            });
        }

        await AssertReport(1, "Awaiting review", "Awaiting review");
        await Execute("EXEC dbo.MarkNoIssue @RunId=1,@CheckNo=1,@Reason=N'Expected in Orders';");
        await AssertReport(1, "Dismissed by reviewer", "Awaiting review");
        var orders = await Query("EXEC dbo.Dashboard @Transform=N't1'");
        Assert.Equal(0L, orders.Tables[0].Rows[0]["Open findings"]);
        await Execute("EXEC dbo.MarkNoIssue @RunId=2,@CheckNo=1,@Reason=N'Expected in Invoices';");
        await AssertReport(0, "Dismissed by reviewer", "Dismissed by reviewer");
    }

    [Fact]
    public async Task FailedWholeSourceRunKeepsLastSuccessfulFinding()
    {
        await Register("orders", "t1", "Orders", 5);
        await Measure();
        await AssertDashboardTotals(1L, 0L, 0L);

        await Execute("UPDATE dbo.CheckCatalog SET SummaryBody=N'SELECT * FROM dbo.MissingOrders' WHERE CandidateId=N'orders';");
        await Measure();
        await AssertDashboardTotals(1L, 1L, 0L);
        var ssmsFinding = Assert.Single((await Query("EXEC dbo.Dashboard")).Tables[2].AsEnumerable());
        var grafanaFinding = Assert.Single((await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable());
        Assert.Equal($"EXEC [{database}].dbo.Explain @CheckNo = 1, @RunId = 1;", ssmsFinding["Explain SQL"]);
        Assert.Equal("5 rows had no match.", ssmsFinding["Evidence"]);
        Assert.Equal(ssmsFinding["Evidence"], grafanaFinding["Evidence"]);
        Assert.Equal(ssmsFinding["Outcome"], grafanaFinding["Outcome"]);
        Assert.Equal(ssmsFinding["Review decision"], grafanaFinding["ReviewDecision"]);
        Assert.Equal("Latest attempt: Execution error (run 2). Showing the saved result from run 1.", ssmsFinding["Latest attempt note"]);
        Assert.Equal(ssmsFinding["Latest attempt note"], grafanaFinding["AttemptNote"]);

        await Register("invoices", "t2", "Invoices", 17);
        await Register("payments", "t3", "Payments", 0);
        await Execute("UPDATE dbo.CheckCatalog SET SummaryBody=N'SELECT * FROM dbo.MissingPayments' WHERE CandidateId=N'payments';");
        await Measure();
        await AssertDashboardTotals(2L, 2L, 1L);
        var mixed = (await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable().ToDictionary(row => (string)row["Transform"]);
        Assert.Equal("17 rows had no match.", mixed["Invoices"]["Evidence"]);
        Assert.True(mixed["Invoices"].IsNull("AttemptNote"));
        Assert.Equal("5 rows had no match.", mixed["Orders"]["Evidence"]);
        var unknown = Assert.Single((await Query("SELECT * FROM dbo.DashboardChecks WHERE CandidateId=N'payments'")).Tables[0].AsEnumerable());
        Assert.Equal("Unknown", unknown["Outcome"]);
        Assert.Equal("Execution error", unknown["LatestAttemptOutcome"]);
        Assert.True(unknown.IsNull("RunId"));

        await Execute("""
            UPDATE dbo.CheckCatalog SET SummaryBody=N'SELECT * FROM dbo.TestMeasurement' WHERE CandidateId=N'orders';
            UPDATE dbo.TestMeasurement SET FindingGroupCount=0,TotalSuspectCount=0;
            """);
        await Measure();
        await AssertDashboardTotals(0L, 1L, 1L);
        Assert.Empty((await Query(GrafanaPanel(1).Sql)).Tables[0].Rows);
        var outcomes = (await Query("EXEC dbo.Dashboard")).Tables[2].AsEnumerable().Select(r => (string)r["Outcome"]);
        Assert.Equal(new[] { "Execution error", "No suspect rows", "No suspect rows" }, outcomes);

        await Execute("UPDATE dbo.CheckCatalog SET SummaryBody=N'SELECT * FROM dbo.TestMeasurement' WHERE CandidateId=N'payments';");
        await Measure();
        await AssertDashboardTotals(0L, 0L, 0L);

        await Execute($"""
            INSERT dbo.Assessment(SourceDatabaseName,PackHash) VALUES (N'{database}',0x02);
            UPDATE dbo.CheckSource SET AssessmentId=2;
            UPDATE dbo.CheckCatalog SET SummaryBody=N'SELECT * FROM dbo.MissingMeasurement';
            """);
        await Measure();
        await AssertDashboardTotals(null, 3L, 3L);
    }

    [Fact]
    public async Task NightlyMeasurementKeepsPlacementReviewAndUsesNewEvidence()
    {
        await Register("orders", "t1", "Orders", 5);
        await Execute($"""
            INSERT dbo.CheckTransform VALUES (N'{database}',N'orders',N't2',N'Other orders');
            """);
        await Measure("t1");
        await Execute("EXEC dbo.MarkNoIssue @RunId=1,@CheckNo=1,@Reason=N'Expected in Orders';");

        await Execute("UPDATE dbo.TestMeasurement SET TotalSuspectCount=17;");
        await Measure();
        var ssms = (await Query("EXEC dbo.Dashboard")).Tables[2].AsEnumerable().ToDictionary(row => (string)row["Transform"]);
        Assert.Equal("Dismissed by reviewer", ssms["Orders"]["Review decision"]);
        Assert.Equal("Awaiting review", ssms["Other orders"]["Review decision"]);
        Assert.Equal("17 rows had no match.", ssms["Orders"]["Evidence"]);
        var grafana = (await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable().ToDictionary(row => (string)row["Transform"]);
        Assert.Equal(ssms["Orders"]["Evidence"], grafana["Orders"]["Evidence"]);
        Assert.Equal("Marked no issue", grafana["Orders"]["ReviewStatus"]);
        Assert.Equal("Awaiting review", grafana["Other orders"]["ReviewStatus"]);
        Assert.Equal("Expected in Orders", grafana["Orders"]["ReviewReason"]);
        var notes = (await Query((string)ssms["Orders"]["Explain SQL"])).Tables[0].AsEnumerable()
            .ToDictionary(row => (string)row["Topic"], row => row["WhatToKnow"]);
        Assert.Equal(grafana["Orders"]["ReviewReason"], notes["Review reason"]);
        Assert.Equal($"EXEC [{database}].dbo.Explain @CheckNo = 1, @RunId = 1;", notes["Original review evidence"]);
        var history = Assert.Single((await Query("SELECT * FROM dbo.MeasurementEvidence WHERE RunId=1")).Tables[0].AsEnumerable());
        Assert.Equal("Expected in Orders", history["ReviewReason"]);
        Assert.Equal(1L, (await Query("SELECT COUNT_BIG(*) FROM dbo.FindingReview")).Tables[0].Rows[0][0]);
        await Execute("UPDATE dbo.TestMeasurement SET FindingGroupCount=0,TotalSuspectCount=0;");
        await Measure();
        Assert.Empty((await Query(GrafanaPanel(1).Sql)).Tables[0].Rows);

        await Execute("UPDATE dbo.TestMeasurement SET FindingGroupCount=1,TotalSuspectCount=7;");
        await Measure();
        var returned = Assert.Single((await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable(),
            row => (string)row["Transform"] == "Orders");
        Assert.Equal("7 rows had no match.", returned["Evidence"]);
        Assert.Equal("Marked no issue", returned["ReviewStatus"]);

        await Execute("UPDATE dbo.CheckCatalog SET DetailSql=N'SELECT TotalSuspectCount FROM dbo.TestMeasurement WHERE TotalSuspectCount>1';");
        await Measure();
        var revised = (await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable();
        Assert.All(revised, row => Assert.Equal("Awaiting review", row["ReviewStatus"]));
        Assert.Equal(1L, (await Query("SELECT COUNT_BIG(*) FROM dbo.FindingReview")).Tables[0].Rows[0][0]);
    }

    [Fact]
    public async Task SavedHistoryUsesRecordedScopeAndReportsUnidentifiedPlacements()
    {
        await Register("shared", "t1", "Transform A", 5);
        await Execute($"""
            INSERT dbo.CheckTransform VALUES (N'{database}',N'shared',N't2',N'Transform B');
            INSERT dbo.AssessmentTransform VALUES (1,1,N't1',N'Transform A',NULL),(1,2,N't2',N'Transform B',NULL);
            INSERT dbo.AssessmentCandidate(AssessmentId,CandidateNo,CandidateId,CheckName,GenerationOutcome)
                VALUES (1,1,N'shared',N'Shared',N'Generated measurement');
            INSERT dbo.AssessmentPlacement VALUES (1,1,1),(1,1,2);
            """);
        await Measure();
        await Measure("t1");
        await Execute("UPDATE dbo.TestMeasurement SET FindingGroupCount=0,TotalSuspectCount=0;");
        await Measure("t2");
        await Execute("DELETE dbo.CheckTransform; DELETE dbo.CheckCatalog; DELETE dbo.CheckSource;");
        var ssms = Assert.Single((await Query("EXEC dbo.Dashboard")).Tables[2].AsEnumerable());
        var grafana = Assert.Single((await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable());
        Assert.Equal("Transform A", ssms["Transform"]);
        Assert.Equal(ssms["Transform"], grafana["Transform"]);
        Assert.Equal($"EXEC [{database}].dbo.Explain @CheckNo = 1, @RunId = 2;", ssms["Explain SQL"]);
        Assert.True(grafana.IsNull("PlacementNote"));
        var filtered = (await Query("EXEC dbo.Dashboard @Transform=N't1'")).Tables[0];
        Assert.Equal(1L, Assert.Single(filtered.AsEnumerable())["Finding placements"]);

        await Execute($"""
            INSERT dbo.RunLog(SourceDatabaseName,StartedAtUtc,CompletedAtUtc,Status,TransformName)
            VALUES (N'{database}','20260101','20260101',N'Completed',N'Old transform'),
                   (N'{database}','20260102','20260102',N'Completed',N'Old transform');
            INSERT dbo.RunCheck(RunId,CandidateId,SummaryView,CompletedAtUtc)
            VALUES (4,N'shared',N'r','20260101'),(5,N'shared',N'r','20260102');
            INSERT dbo.FindingLog(RunId,CandidateId,CandidateKind,FindingGroupCount,TotalSuspectCount,OutputMode,
                DQView,Issue,Relationship,TransformViews,GeneratedView,RecommendedAction,FindingTitle)
            VALUES (4,N'shared',N'JoinOrphan',1,17,N'RuntimeCheck',N'r',N'issue',N'join',N'Old transform',N'r',N'review',N'Missing references'),
                   (5,N'shared',N'JoinOrphan',0,0,N'RuntimeCheck',N'r',N'issue',N'join',N'Old transform',N'r',N'review',N'Missing references');
            """);
        await AssertDashboardTotals(2L, 0L, 0L);
        var ambiguous = Assert.Single((await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable(), row => !row.IsNull("PlacementNote"));
        var ambiguousSsms = Assert.Single((await Query("EXEC dbo.Dashboard")).Tables[2].AsEnumerable(), row => !row.IsNull("Placement note"));
        Assert.Equal("Old transform", ambiguous["Transform"]);
        Assert.Equal("17 rows had no match.", ambiguous["Evidence"]);
        Assert.Equal(ambiguousSsms["Placement note"], ambiguous["PlacementNote"]);
        Assert.Equal($"EXEC [{database}].dbo.Explain @CheckNo = 1, @RunId = 4;", ambiguousSsms["Explain SQL"]);
        var unresolved = await Query("EXEC dbo.Dashboard @Transform=N'Old transform'");
        Assert.Empty(unresolved.Tables[1].Rows);
    }

    [Fact]
    public async Task GrafanaFindingDetailsCarryTheSavedObservationForEachRow()
    {
        await Register("orders", "t1", "Orders", 5);
        await Register("invoices", "t2", "Invoices", 17);
        await Measure();
        var panel = GrafanaPanel(1);
        var findings = (await Query(panel.Sql)).Tables[0].AsEnumerable().ToDictionary(row => (string)row["Transform"]);
        Assert.Equal(2, findings.Count);
        Assert.Equal("5 rows had no match.", findings["Orders"]["Evidence"]);
        Assert.Equal("17 rows had no match.", findings["Invoices"]["Evidence"]);
        Assert.Equal(findings["Orders"]["Meaning"], findings["Invoices"]["Meaning"]);
        Assert.StartsWith("A row on the checked side", (string)findings["Orders"]["Meaning"], StringComparison.Ordinal);
        Assert.Matches(@"(?s)<details>.*\{\{Meaning\}\}.*\{\{Evidence\}\}.*</details>", panel.Content);
    }

    public async Task InitializeAsync()
    {
        await connection.OpenAsync();
        await Execute($"CREATE DATABASE [{database}]");
        connection.ChangeDatabase(database);
        foreach (var file in new[] { "MetaDQ.Operational.sql", "MetaDQ.Explain.sql", "MetaDQ.Reporting.sql" })
        {
            var sql = (await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, file)))
                .Replace("[MetaDQ]", $"[{database}]", StringComparison.Ordinal)
                .Replace("N'MetaDQ'", $"N'{database}'", StringComparison.Ordinal);
            foreach (var batch in Regex.Split(sql, @"(?m)^GO\s*$").Where(b => !string.IsNullOrWhiteSpace(b)))
                await Execute(batch);
        }
        await Execute($"""
            INSERT dbo.Assessment(SourceDatabaseName,PackHash) VALUES (N'{database}',0x01);
            INSERT dbo.CheckSource VALUES (N'{database}',1);
            SELECT TOP (0) * INTO dbo.TestMeasurement FROM dbo.FindingLog;
            """);
    }

    public async Task DisposeAsync()
    {
        if (connection.State == ConnectionState.Open)
        {
            connection.ChangeDatabase("master");
            await Execute($"DROP DATABASE IF EXISTS [{database}]");
        }
        await connection.DisposeAsync();
    }

    private Task Register(string candidate, string transformId, string transform, int rows) => Execute($"""
        INSERT dbo.CheckCatalog(SourceDatabaseName,CandidateId,CheckName,SummaryView,WithClause,SummaryBody,DetailSql,PerInputRow)
        VALUES (N'{database}',N'{candidate}',N'{candidate}',N'r',N'',N'SELECT * FROM dbo.TestMeasurement',N'SELECT TotalSuspectCount FROM dbo.TestMeasurement',0);
        INSERT dbo.CheckTransform VALUES (N'{database}',N'{candidate}',N'{transformId}',N'{transform}');
        INSERT dbo.TestMeasurement(RunId,CandidateId,CandidateKind,FindingGroupCount,TotalSuspectCount,OutputMode,
            DQView,Issue,Relationship,TransformViews,GeneratedView,RecommendedAction,FindingTitle,CapturedAtUtc)
        VALUES (1,N'{candidate}',N'JoinOrphan',SIGN({rows}),{rows},N'RuntimeCheck',N'r',N'issue',N'join',N'{transform}',N'r',N'review',N'Missing references',SYSUTCDATETIME());
        """);

    private Task Measure(string? transform = null) => Execute($"EXEC dbo.Run @SourceDatabaseName=N'{database}', @EmitResults=0" +
        (transform is null ? ";" : $", @Transform=N'{transform}';"));

    private async Task AssertDashboardTotals(long? findings, long errors, long unknown)
    {
        var grafana = (await Query(GrafanaPanel(0).Sql)).Tables[0].Rows[0];
        var ssms = (await Query("EXEC dbo.Dashboard")).Tables[0].Rows[0];
        Assert.Equal((object?)findings ?? DBNull.Value, grafana["TotalOpenFindings"]);
        Assert.Equal(grafana["TotalOpenFindings"], ssms["Open findings"]);
        Assert.Equal(errors, grafana["ExecutionErrors"]);
        Assert.Equal(errors, ssms["Checks with execution errors"]);
        Assert.Equal(unknown, grafana["UnknownChecks"]);
        Assert.Equal(grafana["MeasuredChecks"], ssms["Checks with results"]);
    }

    private async Task Execute(string sql)
    {
        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private async Task<DataSet> Query(string sql)
    {
        await using var command = new SqlCommand(sql, connection);
        using var adapter = new SqlDataAdapter(command);
        var result = new DataSet();
        adapter.Fill(result);
        return result;
    }

    private static (string Sql, string Content) GrafanaPanel(int index)
    {
        var path = Path.Combine(CliTestRunner.FindRepositoryRoot(), "MetaDataQuality", "Grafana", "overview.json");
        using var document = JsonDocument.Parse(File.ReadAllBytes(path));
        var panel = document.RootElement.GetProperty("panels")[index];
        return (panel.GetProperty("targets")[0].GetProperty("rawSql").GetString()!,
            panel.GetProperty("options").GetProperty("content").GetString()!);
    }
}
