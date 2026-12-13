using System.Data;
using System.Text.Json;
using System.Text.RegularExpressions;
using MetaBi.Tests.Common;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Tests;

[Trait("Category", "Integration")]
public sealed partial class CurrentReportingSqlServerIntegrationTests : IAsyncLifetime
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
            Assert.Equal(pending.Select(r => (string)r["Check SQL"]).Order(),
                panel.Where(r => Equals(r["Outcome"], "Not run")).Select(r => (string)r["CheckSql"]).Order());
            return pending;
        }

        var rows = await ReadWorklist(0, 3, 0);
        var first = Assert.Single(rows, r => Equals(r["Check"], "shared") && Equals(r["Transform"], "Orders"));
        await Execute((string)first["Check SQL"]);
        Assert.Equal(1L, (await Query("SELECT COUNT_BIG(*) FROM dbo.RunCheck WHERE RunId=1")).Tables[0].Rows[0][0]);
        rows = await ReadWorklist(1, 2, 1);
        Assert.Contains(rows, r => Equals(r["Check"], "shared") && Equals(r["Transform"], "Invoices"));
        await Execute((string)Assert.Single(rows, r => Equals(r["Check"], "clean"))["Check SQL"]);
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
        Assert.Equal($"EXEC [{database}].dbo.[Check] @CheckNo = 1, @RunId = 1, @TransformScriptId = N't1';", ssmsFinding["Check SQL"]);
        Assert.Equal(ssmsFinding["Check SQL"], grafanaFinding["CheckSql"]);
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
    public async Task TimeoutPausesTheCheckButOnlyCurrentPlacementEvidenceContributesToFindings()
    {
        await Register("shared", "t1", "Orders", 5);
        await Register("clean", "t3", "Invoices", 0);
        await Execute($"INSERT dbo.CheckTransform VALUES (N'{database}',N'shared',N't2',N'Other orders');");
        await Measure();
        await Register("pending", "t4", "Payments", 0);
        await Execute($"""
            UPDATE dbo.CheckCatalog SET ReviewDefinitionHash=HASHBYTES('SHA2_256',CandidateId);
            INSERT dbo.RunLog(SourceDatabaseName,AssessmentId,Status,StartedAtUtc,CompletedAtUtc)
            VALUES (N'{database}',1,'CompletedWithErrors',DATEADD(minute,-30,SYSUTCDATETIME()),SYSUTCDATETIME());
            INSERT dbo.RunCheck(RunId,CandidateId,SummaryView,ReviewDefinitionHash,StartedAtUtc,CompletedAtUtc,TimeoutSeconds,ErrorMessage)
            SELECT 2,CandidateId,SummaryView,ReviewDefinitionHash,DATEADD(minute,-30,SYSUTCDATETIME()),SYSUTCDATETIME(),1800,N'Timed out.'
            FROM dbo.CheckCatalog;
            """);

        async Task<Dictionary<string, DataRow>> ReadWorklist(long open, long measured)
        {
            var dashboard = await Query("EXEC dbo.Dashboard");
            var summary = dashboard.Tables[0].Rows[0];
            var panel = (await Query(GrafanaPanel(0).Sql)).Tables[0].Rows[0];
            Assert.Equal(3L, summary["Timed out checks"]);
            Assert.Equal(summary["Timed out checks"], panel["TimedOutChecks"]);
            Assert.Equal(0L, summary["Checks with execution errors"]);
            Assert.Equal(0L, panel["ExecutionErrors"]);
            Assert.Equal(open, summary["Open findings"]);
            Assert.Equal(open, panel["TotalOpenFindings"]);
            Assert.Equal(measured, summary["Checks with results"]);
            Assert.Equal(measured, panel["MeasuredChecks"]);
            var rows = dashboard.Tables[2].AsEnumerable().ToDictionary(row => (string)row["Transform"]);
            var details = (await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable().ToDictionary(row => (string)row["Transform"]);
            Assert.Equal(4, rows.Count);
            Assert.Equal(4, details.Count);
            foreach (var (transform, row) in rows)
            {
                var location = details[transform];
                Assert.Equal(1, location["IsTimedOut"]);
                Assert.Equal(row["Outcome"], location["Outcome"]);
                Assert.Equal(row["Check SQL"], location["CheckSql"]);
                Assert.Contains("Automatic runs skip", (string)row["Latest attempt note"]);
                Assert.Equal(row["Latest attempt note"], location["AttemptNote"]);
            }
            return rows;
        }

        var current = await ReadWorklist(1, 2);
        Assert.Equal("5 rows had no match.", current["Orders"]["Evidence"]);
        Assert.Equal("Suspect rows found", current["Other orders"]["Outcome"]);
        Assert.Equal("No suspect rows", current["Invoices"]["Outcome"]);
        Assert.Equal("Timed out", current["Payments"]["Outcome"]);
        Assert.Contains("Latest attempt: Timed out (run 2)", (string)current["Orders"]["Latest attempt note"]);
        var saved = await CheckNotes((string)current["Orders"]["Check SQL"]);
        Assert.Equal("Suspect rows found", saved["Outcome"]);
        Assert.Equal("Timed out", saved["Latest attempt"]);
        Assert.Contains("@Run = 1", saved["Run again"]);

        await Execute($"""
            INSERT dbo.Assessment(SourceDatabaseName,PackHash,BindingAnalysisId) VALUES (N'{database}',0x02,N'new');
            UPDATE dbo.CheckSource SET AssessmentId=2;
            """);
        var redeployed = await ReadWorklist(0, 0);
        Assert.All(redeployed.Values, row =>
        {
            Assert.Equal("Not run", row["Outcome"]);
            Assert.True(row.IsNull("Evidence"));
            Assert.DoesNotContain("Latest attempt:", (string)row["Latest attempt note"]);
        });
        await Execute((string)redeployed["Orders"]["Check SQL"]);
        Assert.Equal(2L, (await Query("SELECT COUNT_BIG(*) FROM dbo.RunLog")).Tables[0].Rows[0][0]);
    }

    [Fact]
    public async Task NightlyRefreshKeepsTimeoutOnTheSameDefinitionWhenCandidateIdsShift()
    {
        await Register("first", "t1", "Orders", 5);
        await Execute($"""
            UPDATE dbo.CheckCatalog SET ReviewDefinitionHash=0x42;
            INSERT dbo.AssessmentTransform(AssessmentId,TransformNo,TransformScriptId,[Transform]) VALUES (1,1,N't1',N'Orders');
            INSERT dbo.AssessmentCandidate(AssessmentId,CandidateNo,CandidateId,CheckName,GenerationOutcome,ReviewDefinitionHash)
            VALUES (1,1,N'first',N'Orders',N'Generated measurement',0x42);
            INSERT dbo.AssessmentPlacement VALUES (1,1,1);
            DECLARE @run bigint;
            EXEC dbo.StartCheckRun @SourceDatabaseName=N'{database}', @RunId=@run OUTPUT, @EmitPlan=0;
            EXEC dbo.RecordCheckTimeout @RunId=@run,@CandidateId=N'first',@TimeoutSeconds=1800;
            EXEC dbo.FinishCheckRun @RunId=@run;

            INSERT dbo.Assessment(SourceDatabaseName,PackHash) VALUES (N'{database}',0x02);
            UPDATE dbo.CheckSource SET AssessmentId=2;
            UPDATE dbo.CheckCatalog SET ReviewDefinitionHash=0x43;
            UPDATE dbo.CheckTransform SET [Transform]=N'Invoices';
            """);
        await Register("second", "t2", "Orders", 5);
        await Execute("UPDATE dbo.CheckCatalog SET ReviewDefinitionHash=0x42 WHERE CandidateId=N'second';");
        await Measure();
        var plan = (await Query("SELECT CandidateId FROM dbo.RunCheck WHERE RunId=2")).Tables[0];
        Assert.Equal("first", Assert.Single(plan.AsEnumerable())["CandidateId"]);
        var held = await CheckNotes($"EXEC dbo.[Check] @SourceDatabaseName=N'{database}', @CandidateId=N'second', @Transform=N't2';");
        Assert.Equal("Not run", held["Outcome"]);
        var original = await CheckNotes("EXEC dbo.[Check] @RunId=1, @CheckNo=1, @TransformScriptId=N't1';");
        Assert.Equal(held["Run again"], original["Run again"]);
        await Execute(held["Run again"]);
        await Measure();
        Assert.Equal(2, (await Query("SELECT COUNT(*) FROM dbo.RunCheck WHERE RunId=4")).Tables[0].Rows[0][0]);
    }

    [Fact]
    public async Task SkippingEveryCheckDoesNotEstablishACleanResultOrReleaseAFailedRetry()
    {
        await Register("slow", "t1", "Orders", 5);
        await Execute($"""
            DECLARE @run bigint;
            EXEC dbo.StartCheckRun @SourceDatabaseName=N'{database}', @RunId=@run OUTPUT, @EmitPlan=0;
            EXEC dbo.RecordCheckTimeout @RunId=@run,@CandidateId=N'slow',@TimeoutSeconds=1800;
            EXEC dbo.FinishCheckRun @RunId=@run;
            """);
        await Measure();
        await AssertDashboardTotals(null, 0, 1);
        Assert.Equal(1, (await Query("SELECT SkippedChecks FROM dbo.RunLog WHERE RunId=2")).Tables[0].Rows[0][0]);
        await Execute($"""
            UPDATE dbo.CheckCatalog SET SummaryBody=N'SELECT * FROM dbo.AbsentTable';
            EXEC dbo.[Check] @SourceDatabaseName=N'{database}',@Transform=N't1',@CandidateId=N'slow',@Run=1;
            """);
        await Measure();
        Assert.Equal("Execution error", (await Query("SELECT Outcome FROM dbo.CheckReview WHERE RunId=3")).Tables[0].Rows[0][0]);
        Assert.Equal(1, (await Query("SELECT SkippedChecks FROM dbo.RunLog WHERE RunId=4")).Tables[0].Rows[0][0]);
        await AssertDashboardTotals(null, 1, 1);
        await Execute("UPDATE dbo.CheckCatalog SET DetailSql=N'SELECT TotalSuspectCount FROM dbo.TestMeasurement WHERE TotalSuspectCount>1',SummaryBody=N'SELECT * FROM dbo.TestMeasurement';");
        await Measure();
        await AssertDashboardTotals(1, 0, 0);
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
        var notes = (await Query((string)ssms["Orders"]["Check SQL"])).Tables[0].AsEnumerable()
            .ToDictionary(row => (string)row["Topic"], row => row["WhatToKnow"]);
        Assert.Equal(grafana["Orders"]["ReviewReason"], notes["Review reason"]);
        Assert.Equal($"EXEC [{database}].dbo.[Check] @CheckNo = 1, @RunId = 1;", notes["Original review evidence"]);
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
    public async Task RemovingRegistrationHidesCurrentPlacementsAndKeepsReviewedHistory()
    {
        await Register("shared", "t1", "Transform A", 5);
        await Execute($"INSERT dbo.CheckTransform VALUES (N'{database}',N'shared',N't2',N'Transform B');");
        await Measure("t1");
        await Execute("EXEC dbo.MarkNoIssue @RunId=1,@CheckNo=1,@Reason=N'Expected in A';");
        await Execute("UPDATE dbo.TestMeasurement SET FindingGroupCount=0,TotalSuspectCount=0;");
        await Measure("t2");

        var placements = (await Query("EXEC dbo.Dashboard")).Tables[2].AsEnumerable().ToDictionary(row => (string)row["Transform"]);
        Assert.Equal("Dismissed by reviewer", placements["Transform A"]["Review decision"]);
        Assert.Equal("No suspect rows", placements["Transform B"]["Outcome"]);
        string savedCheck = (string)placements["Transform A"]["Check SQL"];

        await Execute("DELETE dbo.CheckTransform; DELETE dbo.CheckCatalog; DELETE dbo.CheckSource;");
        Assert.Empty((await Query("EXEC dbo.Dashboard")).Tables[2].Rows);
        Assert.Empty((await Query(GrafanaPanel(1).Sql)).Tables[0].Rows);
        var summary = Assert.Single((await Query(GrafanaPanel(0).Sql)).Tables[0].AsEnumerable());
        Assert.Equal(0L, summary["SourceCount"]);
        Assert.True(summary.IsNull("TotalOpenFindings"));
        foreach (var filter in new[] { "", ", @Transform=N't1'" })
        {
            var dashboard = await Query($"EXEC dbo.Dashboard @SourceDatabaseName=N'{database}'{filter};");
            Assert.All(dashboard.Tables.Cast<DataTable>(), table => Assert.Empty(table.Rows));
        }

        var history = (await Query("SELECT * FROM dbo.MeasurementEvidence ORDER BY RunId")).Tables[0].AsEnumerable().ToArray();
        Assert.Equal(new[] { "Suspect rows found", "No suspect rows" }, history.Select(row => (string)row["Outcome"]));
        Assert.Equal("Dismissed by reviewer", history[0]["ReviewDisposition"]);
        Assert.Equal("Expected in A", history[0]["ReviewReason"]);
        Assert.Equal(new[] { "t1", "t2" }, (await Query("SELECT TransformScriptId FROM dbo.MeasurementRuns ORDER BY RunId"))
            .Tables[0].AsEnumerable().Select(row => (string)row["TransformScriptId"]));
        Assert.Equal(database, Assert.Single((await Query("SELECT * FROM dbo.AssessmentHistory")).Tables[0].AsEnumerable())["SourceDatabaseName"]);
        var notes = (await Query(savedCheck)).Tables[0].AsEnumerable().ToDictionary(row => (string)row["Topic"], row => row["WhatToKnow"]);
        Assert.Equal("Expected in A", notes["Review reason"]);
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
