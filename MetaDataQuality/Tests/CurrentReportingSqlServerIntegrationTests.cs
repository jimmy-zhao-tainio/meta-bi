using System.Data;
using System.Text.Json;
using System.Text.RegularExpressions;
using MetaBi.Tests.Common;
using MetaConvert.DataQualityToSql;
using MetaDataQuality.Core.Rules;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Tests;

[Trait("Category", "Integration")]
public sealed partial class CurrentReportingSqlServerIntegrationTests : IAsyncLifetime
{
    private readonly string database = "DqCurrent_" + Guid.NewGuid().ToString("N");
    private readonly SqlConnection connection = new("Server=.;Database=master;Integrated Security=true;TrustServerCertificate=true;Encrypt=false;Pooling=false");

    private Task Deploy(params BusinessRule[] rules) => DeployRules(null, rules);

    private async Task DeployRules(string? query, params BusinessRule[] rules)
    {
        var temp = Directory.CreateTempSubdirectory("DqRules-");
        try
        {
            var workspace = Path.Combine(temp.FullName, "Checks");
            if (query is not null) await File.WriteAllTextAsync(Path.Combine(temp.FullName, "balance.sql"), query);
            var pack = Path.Combine(temp.FullName, "checks.sql");
            new RuleSet(database, rules).Save(workspace, Path.Combine(AppContext.BaseDirectory, "DataQuality", "MetaDataQualityRule"));
            new DataQualityToSqlConverter().Convert(null, pack, null, database, workspace);
            var sql = await File.ReadAllTextAsync(pack);
            var registration = sql[sql.IndexOf("DECLARE @source sysname", StringComparison.Ordinal)..];
            await Execute(Regex.Split(registration, @"(?m)^GO\s*$")[0].Replace("[MetaDQ]", $"[{database}]", StringComparison.Ordinal));
        }
        finally { temp.Delete(true); }
    }

    [Fact]
    public async Task FixedTableDetectsSameSizeEditsAndKeepsTheOriginalBaselineAcrossDeployments()
    {
        await Execute("""
            CREATE TABLE dbo.Laws (SectionNo int, [Text] nvarchar(80), Note nvarchar(80));
            INSERT dbo.Laws VALUES (1,N'Årlig avgift',NULL),(1,N'Årlig avgift',NULL),(2,N'Övrigt',N'');
            """);
        var laws = new TableRule("laws", "Law changes", new Population("dbo", "Laws"), new FixedTable());
        await Deploy(laws);
        await Measure();
        async Task<DataRow> LawCheck() => Assert.Single((await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable(),
            r => Equals(r["Finding"], "Law changes"));
        async Task AssertQuiet(string outcome)
        {
            Assert.Equal(outcome, (await Query("SELECT Outcome FROM dbo.MonitoringFindingLocations WHERE Finding=N'Law changes'")).Tables[0].Rows[0][0]);
            Assert.Empty((await Query(GrafanaPanel(1).Sql)).Tables[0].Rows);
        }
        await AssertQuiet("Baseline recorded");
        await Execute("""
            DELETE dbo.Laws;
            INSERT dbo.Laws VALUES (2,N'Övrigt',N''),(1,N'Årlig avgift',NULL),(1,N'Årlig avgift',NULL);
            """);
        await Measure();
        await AssertQuiet("Unchanged");
        await Execute("UPDATE TOP (1) dbo.Laws SET [Text]=N'Årlig avgift ' WHERE SectionNo=1;");
        await Measure();
        var change = await LawCheck();
        Assert.Equal("Critical", change["AlarmLevel"]);
        Assert.Equal("Table changed", change["Outcome"]);
        Assert.Equal("Table differs from baseline run 1. Row count unchanged at 3.", change["Evidence"]);
        var notes = await CheckNotes((string)change["CheckSql"]);
        Assert.Equal(change["Evidence"], notes["Saved result"]);
        var history = (await Query(notes["Investigate"])).Tables[1];
        Assert.Equal(3, history.Rows.Count);
        Assert.Equal(true, history.Rows[0]["ContentChanged"]);
        Assert.Equal(0L, history.Rows[0]["RowDelta"]);
        await Deploy(laws, new TableRule("size", "Law count", laws.Population, new RowCountChange()));
        await Measure();
        Assert.Equal(change["Evidence"], (await LawCheck())["Evidence"]);
        Assert.Equal(1L, (await Query("EXEC dbo.Dashboard")).Tables[0].Rows[0]["Open findings"]);
        await Execute(notes["Dismiss finding"]);
        await Measure();
        var dismissed = await LawCheck();
        Assert.Equal("Marked no issue", dismissed["ReviewStatus"]);
        Assert.True(dismissed.IsNull("AlarmLevel"));
        Assert.Equal(0, (await Query("EXEC dbo.FinishCheckRun @RunId=5")).Tables[0].Rows[0]["CriticalAlarms"]);
        await Execute("UPDATE dbo.Laws SET [Text]=N'Årlig avgift', Note=N'' WHERE SectionNo=1;");
        await Measure();
        var next = await LawCheck();
        Assert.Equal("Critical", next["AlarmLevel"]);
        Assert.Equal("Awaiting review", next["ReviewStatus"]);
        await Execute("UPDATE dbo.Laws SET Note=NULL WHERE SectionNo=1;");
        await Measure();
        await AssertQuiet("Unchanged");
        await Execute("UPDATE TOP (1) dbo.Laws SET [Text]=N'Årlig avgift ' WHERE SectionNo=1;");
        await Measure();
        Assert.Equal("Awaiting review", (await LawCheck())["ReviewStatus"]);
    }

    [Fact]
    public async Task RowCountChangeComparesMetadataInBothDirectionsAndSkipsFailedObservations()
    {
        await Execute("""
            CREATE TABLE dbo.Events (Id int);
            CREATE INDEX IX_Events ON dbo.Events (Id);
            INSERT dbo.Events VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9),(10);
            """);
        await Deploy(new TableRule("growth", "Event count", new Population("dbo", "Events"),
            new RowCountChange(), new Percentage(10), new Percentage(20)));
        await Measure();
        await Execute("INSERT dbo.Events VALUES (11);");
        await Measure();
        Assert.Equal(1L, (await Query(GrafanaPanel(0).Sql)).Tables[0].Rows[0]["WarningAlarms"]);
        await Execute("DROP TABLE dbo.Events;");
        await Measure();
        var failed = Assert.Single((await Query("SELECT * FROM dbo.DashboardChecks")).Tables[0].AsEnumerable());
        Assert.Equal("Execution error", failed["LatestAttemptOutcome"]);
        Assert.Equal(2L, failed["RunId"]);
        await Execute("CREATE TABLE dbo.Events (Id int PRIMARY KEY); INSERT dbo.Events VALUES (1),(2),(3),(4),(5),(6),(7),(8);");
        await Measure();
        await Measure();
        await Execute("TRUNCATE TABLE dbo.Events;");
        await Measure();
        await Execute("INSERT dbo.Events VALUES (1);");
        await Measure();
        var rows = (await Query("SELECT * FROM dbo.RuleMeasurements ORDER BY RunId")).Tables[0];
        Assert.Equal(6, rows.Rows.Count);
        Assert.Equal(true, rows.Rows[0]["IsEstimate"]);
        Assert.Equal(10L, rows.Rows[0]["ObservedRows"]);
        Assert.True(rows.Rows[0].IsNull("AlarmLevel"));
        Assert.Equal(10m, rows.Rows[1]["ChangePercent"]);
        Assert.Equal("Warning", rows.Rows[1]["AlarmLevel"]);
        Assert.Equal(2L, rows.Rows[2]["ReferenceRunId"]);
        Assert.Equal(-3L, rows.Rows[2]["RowDelta"]);
        Assert.Equal(-27.272727m, rows.Rows[2]["ChangePercent"]);
        Assert.Equal("Critical", rows.Rows[2]["AlarmLevel"]);
        Assert.True(rows.Rows[3].IsNull("AlarmLevel"));
        Assert.Equal(-100m, rows.Rows[4]["ChangePercent"]);
        Assert.True(rows.Rows[5].IsNull("ChangePercent"));
        Assert.Equal("Critical", rows.Rows[5]["AlarmLevel"]);
    }

    [Fact]
    public async Task SingleReconciliationDifferenceIsCriticalAndKeepsItsExactValueForInvestigation()
    {
        await Execute("""
            CREATE TABLE dbo.Budgets (AccountId int, Budget decimal(18,2));
            CREATE TABLE dbo.Postings (AccountId int, Amount decimal(18,2), Score int, State nvarchar(10));
            INSERT dbo.Budgets VALUES (1,1000000000.00),(2,8);
            INSERT dbo.Postings VALUES (1,800000000.00,0,N'Öppen'),(1,199999994.00,100,N'Closed'),
                (2,8,101,N'Bad'),(2,0,NULL,NULL);
            """);
        var postings = new Population("dbo", "Postings");
        await DeployRules("""
            WITH Totals AS (
                SELECT AccountId, SUM(Amount) AS Posted
                FROM dbo.Postings
                GROUP BY AccountId
            )
            SELECT b.AccountId, b.Budget, t.Posted, b.Budget - COALESCE(t.Posted, 0) AS Difference
            FROM dbo.Budgets AS b
            LEFT JOIN Totals AS t ON t.AccountId = b.AccountId
            WHERE b.Budget <> COALESCE(t.Posted, 0)
            ORDER BY b.AccountId;
            """,
            new ViolationQuery("balance", "Balance", "balance.sql"),
            new TableRule("score", "Score", postings, new ValueRange("Score", "0", "100")),
            new TableRule("states", "Status", postings, new PermittedValues("State", ["Closed", "Öppen"])));
        await Measure();
        var rows = (await Query("SELECT * FROM dbo.RuleMeasurements")).Tables[0].AsEnumerable().ToDictionary(r => (string)r["RuleName"]);
        Assert.Equal(3, rows.Count);
        Assert.All(rows.Values, row =>
        {
            Assert.Equal(1L, row["ViolatingRows"]);
            Assert.Equal("Critical", row["AlarmLevel"]);
        });
        Assert.Equal(3L, rows["Score"]["CheckedRows"]);
        Assert.Equal(3L, rows["Status"]["CheckedRows"]);
        Assert.True(rows["Balance"].IsNull("CheckedRows"));
        Assert.True(rows["Balance"].IsNull("ViolationPercent"));
        var summary = (await Query(GrafanaPanel(0).Sql)).Tables[0].Rows[0];
        Assert.Equal(3L, summary["CriticalAlarms"]);
        Assert.Equal(3L, summary["TotalOpenFindings"]);
        var balance = Assert.Single((await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable(), r => Equals(r["Finding"], "Balance"));
        Assert.Equal("The query returned 1 violating row.", balance["Evidence"]);
        var notes = await CheckNotes((string)balance["CheckSql"]);
        var evidence = Assert.Single((await Query(notes["Investigate"])).Tables[1].AsEnumerable());
        Assert.Equal(1, evidence["AccountId"]);
        Assert.Equal(6.00m, evidence["Difference"]);
        await Execute("INSERT dbo.Postings VALUES (1,6,50,N'Closed');");
        await Measure();
        Assert.DoesNotContain((await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable(), r => Equals(r["Finding"], "Balance"));
        var clean = Assert.Single((await Query("SELECT * FROM dbo.MonitoringFindingLocations WHERE Finding=N'Balance'")).Tables[0].AsEnumerable());
        Assert.Equal("No suspect rows", clean["Outcome"]);
        Assert.True(clean.IsNull("AlarmLevel"));
    }

    [Fact]
    public async Task AuthoredRulesUseTheirOwnPopulationAndSaveThresholdsSeparatelyFromReview()
    {
        await Execute("""
            CREATE TABLE dbo.Orders (Region int, Number int, State nvarchar(10), Opened int, Closed int);
            INSERT dbo.Orders VALUES (1,1,N'O''Brien',1,NULL),(1,1,N'O''Brien',4,3),
                (2,1,N'O''Brien',1,1),(1,2,N'O''Brien',1,3),(1,3,N'Other',1,NULL);
            """);
        var all = new Population("dbo", "Orders");
        var selected = all with { Filter = new EqualityFilter("State", "O'Brien") };
        var unique = new TableRule("key", "Order key", all, new UniqueKey(["Region", "Number"]), new Percentage(40));

        await Deploy(unique,
            new TableRule("dates", "Date order", all, new OrderedPair("Opened", "Closed"), new Percentage(33.333334m)),
            new TableRule("end", "End required", selected, new RequiredValue("Closed"), new RowCount(1), new RowCount(2)),
            new TableRule("empty", "No orders", all with { Filter = new EqualityFilter("State", "New") },
                new RequiredValue("Closed"), Critical: new Percentage(1)));
        await Measure();
        var rows = (await Query("SELECT * FROM dbo.RuleMeasurements")).Tables[0].AsEnumerable().ToDictionary(r => (string)r["RuleName"]);
        Assert.Equal(5L, rows["Order key"]["CheckedRows"]);
        Assert.Equal(2L, rows["Order key"]["ViolatingRows"]);
        Assert.Equal(1L, rows["Order key"]["RepeatedKeys"]);
        Assert.Equal(1L, rows["Order key"]["ExcessRows"]);
        Assert.Equal(3L, rows["Date order"]["CheckedRows"]);
        Assert.True(rows["Date order"].IsNull("AlarmLevel"));
        Assert.Equal(25m, rows["End required"]["ViolationPercent"]);
        Assert.True(rows["No orders"].IsNull("ViolationPercent"));
        Assert.True(rows["No orders"].IsNull("AlarmLevel"));
        var dashboard = await Query("EXEC dbo.Dashboard @Details=1");
        Assert.Equal(2L, dashboard.Tables[0].Rows[0]["Warnings"]);
        Assert.Equal(3L, dashboard.Tables[0].Rows[0]["Open findings"]);
        Assert.Equal("Business rules", Assert.Single(dashboard.Tables[1].AsEnumerable())["Category"]);
        var panel = (await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable().ToDictionary(r => (string)r["Finding"]);
        Assert.Equal(3, panel.Count);
        Assert.DoesNotContain("No orders", panel.Keys);
        Assert.Equal("No rows to check", (await Query("SELECT Outcome FROM dbo.MonitoringFindingLocations WHERE Finding=N'No orders'")).Tables[0].Rows[0][0]);
        Assert.Equal("[dbo].[Orders]", panel["Order key"]["RuleObject"]);
        var notes = await CheckNotes((string)panel["Order key"]["CheckSql"]);
        Assert.Equal("Warning", notes["Alarm"]);
        await Execute(notes["Dismiss finding"]);

        await Deploy(unique with { Critical = new Percentage(40), Warning = new Percentage(20) });
        await Measure();
        var summary = (await Query(GrafanaPanel(0).Sql)).Tables[0].Rows[0];
        Assert.Equal(0L, summary["TotalOpenFindings"]);
        Assert.Equal(0L, summary["CriticalAlarms"]);
        Assert.Equal(0L, summary["WarningAlarms"]);
        var history = (await Query("SELECT WarningPercent, AlarmLevel FROM dbo.RuleMeasurements WHERE RuleName=N'Order key' ORDER BY RunId")).Tables[0];
        Assert.Equal(new[] { 40m, 20m }, history.AsEnumerable().Select(r => (decimal)r[0]));
        Assert.Equal(new[] { "Warning", "Critical" }, history.AsEnumerable().Select(r => (string)r["AlarmLevel"]));
        await Execute("UPDATE dbo.Orders SET Number=4 WHERE Opened=4;");
        await Measure();
        Assert.Empty((await Query(GrafanaPanel(1).Sql)).Tables[0].Rows);
        var clean = Assert.Single((await Query("SELECT * FROM dbo.MonitoringFindingLocations")).Tables[0].AsEnumerable());
        Assert.Equal("No suspect rows", clean["Outcome"]);
        Assert.True(clean.IsNull("AlarmLevel"));
        await Deploy(unique with { Expectation = new UniqueKey(["Number"]) });
        await Measure();
        var changed = Assert.Single((await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable());
        Assert.Equal("Awaiting review", changed["ReviewStatus"]);
        Assert.Equal("Warning", changed["AlarmLevel"]);
        await Deploy();
        Assert.Equal("Warning", Assert.Single((await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable())["AlarmLevel"]);
        await Measure();
        Assert.Empty((await Query(GrafanaPanel(1).Sql)).Tables[0].Rows.Cast<DataRow>());
        Assert.Equal(7L, (await Query("SELECT COUNT_BIG(*) FROM dbo.RuleMeasurements")).Tables[0].Rows[0][0]);
    }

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
            Assert.Equal(2L, ssms["Checks"]);
            Assert.Equal(findingCount, ssms["Open findings"]);
            Assert.Equal(ssms["Open findings"], grafana["TotalOpenFindings"]);
            var pending = dashboard.Tables[1].AsEnumerable().Where(r => Equals(r["Outcome"], "Not run")).ToArray();
            var panel = (await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable().ToArray();
            Assert.Equal(findingCount, panel.LongLength);
            Assert.All(panel, row => Assert.Equal("Suspect rows found", row["Outcome"]));
            Assert.Equal(pendingCount, pending.Length);
            Assert.Equal(pending.Select(r => (string)r["Check SQL"]).Order(),
                (await Query("SELECT [Check SQL] FROM dbo.MonitoringFindingLocations WHERE Outcome=N'Not run'"))
                    .Tables[0].AsEnumerable().Select(r => (string)r[0]).Order());
            return pending;
        }

        var rows = await ReadWorklist(0, 3, 0);
        var first = Assert.Single(rows, r => Equals(r["Check"], "shared") && Equals(r["Object"], "Orders"));
        await Execute((string)first["Check SQL"]);
        Assert.Equal(1L, (await Query("SELECT COUNT_BIG(*) FROM dbo.RunCheck WHERE RunId=1")).Tables[0].Rows[0][0]);
        rows = await ReadWorklist(1, 2, 1);
        Assert.Contains(rows, r => Equals(r["Check"], "shared") && Equals(r["Object"], "Invoices"));
        await Execute((string)Assert.Single(rows, r => Equals(r["Check"], "clean"))["Check SQL"]);
        await ReadWorklist(1, 1, 2);
        var transform = Assert.Single((await Query("EXEC dbo.Dashboard @Transform=N't1'")).Tables[0].AsEnumerable());
        Assert.Equal(2L, transform["Checks"]);
        Assert.Equal(1L, transform["Findings"]);
        Assert.Equal(0L, transform["Not run"]);
        Assert.Equal(0L, (await Query("SELECT COUNT_BIG(*) FROM dbo.MonitoringRun")).Tables[0].Rows[0][0]);
    }

    [Fact]
    public async Task EachTransformationContributesItsOwnFindingAndReviewDecision()
    {
        await Register("shared", "t1", "Orders", 5);
        await Execute($"INSERT dbo.CheckTransform VALUES (N'{database}',N'shared',N't2',N'Invoices');");
        await Measure("t1");
        await Measure("t2");

        async Task AssertReport(long open, string ordersDecision, string invoicesDecision)
        {
            var dashboard = await Query("EXEC dbo.Dashboard");
            var summary = dashboard.Tables[0].Rows[0];
            var panel = (await Query(GrafanaPanel(0).Sql)).Tables[0].AsEnumerable().ToArray();
            Assert.Equal(open, summary["Open findings"]);
            Assert.Equal(open, summary["Awaiting review"]);
            Assert.Equal(2 - open, summary["Marked no issue"]);
            Assert.Equal(2, panel.Length);
            Assert.All(panel, row =>
            {
                Assert.Equal(open, row["TotalOpenFindings"]);
                Assert.Equal(2L, row["FlaggedChecks"]);
                Assert.Equal(2L, row["FindingCount"]);
                Assert.Equal(open, row["OpenCount"]);
                Assert.Equal(2 - open, row["DismissedCount"]);
            });
            var locations = (await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable().ToDictionary(row => (string)row["Transform"]);
            Assert.Equal(ordersDecision, locations["Orders"]["ReviewDecision"]);
            Assert.Equal(invoicesDecision, locations["Invoices"]["ReviewDecision"]);
            var breakdown = await Query("EXEC dbo.Dashboard @Details=1");
            Assert.Equal(open, breakdown.Tables[0].Rows[0]["Awaiting review"]);
            var category = Assert.Single(breakdown.Tables[1].AsEnumerable());
            Assert.Equal(2L, category["Count"]);
            Assert.Equal(open, category["Awaiting review"]);
            Assert.Equal(2 - open, category["Marked no issue"]);
            Assert.Equal(1L, summary["Checks with results"]);
            var rows = dashboard.Tables[1].AsEnumerable().ToDictionary(row => (string)row["Object"]);
            Assert.Equal(2, rows.Count);
            Assert.Equal(ordersDecision, rows["Orders"]["Review decision"]);
            Assert.Equal(invoicesDecision, rows["Invoices"]["Review decision"]);
            Assert.All(rows.Values, row =>
            {
                Assert.Equal("Suspect rows found", row["Outcome"]);
                Assert.Equal("5 rows had no match.", row["Evidence"]);
            });
        }

        await AssertReport(2, "Awaiting review", "Awaiting review");
        await Execute("EXEC dbo.MarkNoIssue @RunId=1,@CheckNo=1,@Reason=N'Expected in Orders';");
        await AssertReport(1, "Dismissed by reviewer", "Awaiting review");
        var orders = await Query("EXEC dbo.Dashboard @Transform=N't1'");
        Assert.Equal(0L, orders.Tables[0].Rows[0]["Open findings"]);
        Assert.Equal(1L, orders.Tables[0].Rows[0]["Marked no issue"]);
        Assert.Equal("Expected in Orders", orders.Tables[1].Rows[0]["Review reason"]);
        await Execute("EXEC dbo.MarkNoIssue @RunId=2,@CheckNo=1,@Reason=N'Expected in Invoices';");
        await AssertReport(0, "Dismissed by reviewer", "Dismissed by reviewer");
    }

    [Fact]
    public async Task CleanCheckWithAFailedRetryKeepsDiagnosticsInSqlAndStaysOffTheOverview()
    {
        await Register("orders", "t1", "Orders", 0);
        await Measure();
        await Execute("UPDATE dbo.CheckCatalog SET SummaryBody=N'SELECT * FROM dbo.MissingOrders';");
        await Measure();
        Assert.Empty((await Query(GrafanaPanel(1).Sql)).Tables[0].Rows);
        var location = Assert.Single((await Query("SELECT * FROM dbo.MonitoringFindingLocations")).Tables[0].AsEnumerable());
        var dashboard = await Query("EXEC dbo.Dashboard @Transform=N't1'");
        Assert.Equal(2, dashboard.Tables.Count);
        Assert.Equal(1L, dashboard.Tables[0].Rows[0]["Errors"]);
        Assert.Equal(1L, dashboard.Tables[0].Rows[0]["Checks with results"]);
        var row = Assert.Single(dashboard.Tables[1].AsEnumerable());
        Assert.Equal("No suspect rows", row["Outcome"]);
        Assert.Equal("Execution error", row["Latest attempt"]);
        Assert.Equal(row["Outcome"], location["Outcome"]);
        Assert.Equal(row["Check SQL"], location["Check SQL"]);
        Assert.Equal(row["Latest attempt"], location["LatestAttemptOutcome"]);
        var notes = await CheckNotes((string)row["Check SQL"]);
        Assert.DoesNotContain("Saved check query", notes.Keys);
        var saved = await CheckNotes(notes["Show SQL"]);
        Assert.Contains("dbo.TestMeasurement", saved["Saved check query"]);
        Assert.Contains("MissingOrders", notes["SQL error"]);
        Assert.Contains("@RunId = 2", notes["Failed attempt"]);
        var failed = await CheckNotes(notes["Failed attempt"]);
        Assert.Equal(notes["SQL error"], failed["SQL error"]);
        await AssertDashboardTotals(0, 1, 0);
    }

    [Fact]
    public async Task CountsCanWatchOneDirectionAgainstAnInitialCountOrThePreviousRun()
    {
        await Execute("CREATE TABLE dbo.Events (Id int); INSERT dbo.Events VALUES (1),(2);");
        var table = new Population("dbo", "Events");
        await Deploy(
            new TableRule("down", "Loss", table, new RowCountChange(CountReference.InitialCount, CheckGrowth: false)),
            new TableRule("up", "Increase", table, new RowCountChange(CountReference.PreviousRun, CheckShrinkage: false)));
        await Measure();
        await Execute("INSERT dbo.Events VALUES (3);");
        await Measure();
        var changes = (await Query("SELECT * FROM dbo.TableChanges WHERE RunId=2")).Tables[0];
        Assert.Equal("Critical", changes.Select("RuleName='Increase'")[0]["AlarmLevel"]);
        Assert.True(changes.Select("RuleName='Loss'")[0].IsNull("AlarmLevel"));
        await Execute("DELETE dbo.Events WHERE Id>1;");
        await Measure();
        var latest = (await Query("SELECT * FROM dbo.TableChanges WHERE RunId=3")).Tables[0];
        Assert.Equal(1L, latest.Select("RuleName='Loss'")[0]["ReferenceRunId"]);
        Assert.Equal("Critical", latest.Select("RuleName='Loss'")[0]["AlarmLevel"]);
        Assert.Equal(2L, latest.Select("RuleName='Increase'")[0]["ReferenceRunId"]);
        Assert.True(latest.Select("RuleName='Increase'")[0].IsNull("AlarmLevel"));
    }

    [Fact]
    public async Task ManualCountRetryDoesNotConsumeTheWholeSourceComparison()
    {
        await Execute("CREATE TABLE dbo.Events (Id int); INSERT dbo.Events VALUES (1),(2),(3);");
        await Deploy(new TableRule("growth", "Growth", new Population("dbo", "Events"),
            new RowCountChange(), new Percentage(10), new Percentage(50)));
        await Measure();
        await Execute("INSERT dbo.Events VALUES (4);");
        await Measure();
        var row = Assert.Single((await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable());
        var notes = await CheckNotes((string)row["CheckSql"]);
        var retry = await CheckNotes(notes["Run again"]);
        Assert.Equal("Warning", retry["Alarm"]);
        Assert.Equal(notes["Saved result"], retry["Saved result"]);
        await Measure();
        var refs = (await Query("SELECT ReferenceRunId FROM dbo.TableChanges ORDER BY RunId")).Tables[0];
        Assert.Equal(new object[] { DBNull.Value, 1L, 1L, 2L }, refs.AsEnumerable().Select(r => r[0]));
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
        var ssmsFinding = Assert.Single((await Query("EXEC dbo.Dashboard")).Tables[1].AsEnumerable());
        var grafanaFinding = Assert.Single((await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable());
        Assert.Equal($"EXEC [{database}].dbo.[Check] @CheckNo = 1, @RunId = 1, @TransformScriptId = N't1';", ssmsFinding["Check SQL"]);
        Assert.Equal(ssmsFinding["Check SQL"], grafanaFinding["CheckSql"]);
        Assert.Equal("5 rows had no match.", ssmsFinding["Evidence"]);
        Assert.Equal(ssmsFinding["Evidence"], grafanaFinding["Evidence"]);
        Assert.Equal(ssmsFinding["Outcome"], grafanaFinding["Outcome"]);
        Assert.Equal(ssmsFinding["Review decision"], grafanaFinding["ReviewDecision"]);
        Assert.Equal("Latest attempt: Execution error (run 2). Showing the saved result from run 1.", ssmsFinding["Latest attempt note"]);
        Assert.False(grafanaFinding.Table.Columns.Contains("AttemptNote"));

        await Register("invoices", "t2", "Invoices", 17);
        await Register("payments", "t3", "Payments", 0);
        await Execute("UPDATE dbo.CheckCatalog SET SummaryBody=N'SELECT * FROM dbo.MissingPayments' WHERE CandidateId=N'payments';");
        await Measure();
        await AssertDashboardTotals(2L, 2L, 1L);
        var mixed = (await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable().ToDictionary(row => (string)row["Transform"]);
        Assert.Equal("17 rows had no match.", mixed["Invoices"]["Evidence"]);
        Assert.DoesNotContain("Payments", mixed.Keys);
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
        var failure = Assert.Single((await Query("SELECT * FROM dbo.MonitoringFindingLocations")).Tables[0].AsEnumerable());
        Assert.Equal("Execution error", failure["Outcome"]);
        Assert.Equal("Payments", failure["Transform"]);
        var outcomes = (await Query("EXEC dbo.Dashboard")).Tables[1].AsEnumerable().Select(r => (string)r["Outcome"]);
        Assert.Equal(new[] { "Execution error", "No suspect rows", "No suspect rows" }, outcomes);

        await Execute("UPDATE dbo.CheckCatalog SET SummaryBody=N'SELECT * FROM dbo.TestMeasurement' WHERE CandidateId=N'payments';");
        await Measure();
        await AssertDashboardTotals(0L, 0L, 0L);

        await SaveAssessmentPlacements();
        await Execute($"""
            INSERT dbo.Assessment(SourceDatabaseName,PackHash) VALUES (N'{database}',0x02);
            UPDATE dbo.CheckSource SET AssessmentId=2;
            UPDATE dbo.CheckCatalog SET SummaryBody=N'SELECT * FROM dbo.MissingMeasurement';
            """);
        await Measure();
        var refresh = (await Query("EXEC dbo.Dashboard")).Tables[0].Rows[0];
        Assert.Equal("Incomplete", refresh["Refresh"]);
        Assert.Equal(3L, refresh["Checks with results"]);
        await AssertDashboardTotals(0L, 0L, 0L);
        var registered = (await Query("SELECT * FROM dbo.DashboardChecks")).Tables[0];
        Assert.Equal(3, registered.Rows.Count);
        Assert.All(registered.AsEnumerable(), check =>
        {
            Assert.Equal("Execution error", check["LatestAttemptOutcome"]);
            Assert.Equal("Unknown", check["Outcome"]);
            Assert.True(check.IsNull("RunId"));
        });
    }

    [Fact]
    public async Task TimeoutPausesTheRegisteredCheckAndKeepsPublishedEvidenceSeparate()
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
            Assert.Equal(3L, summary["Timed out"]);
            var operational = (await Query("SELECT TOP (1) * FROM dbo.DashboardSummary(NULL)")).Tables[0].Rows[0];
            Assert.Equal(summary["Timed out"], operational["TimedOutChecks"]);
            Assert.Equal(0L, summary["Errors"]);
            Assert.Equal(0L, operational["ExecutionErrors"]);
            Assert.Equal(open, summary["Open findings"]);
            Assert.Equal(open, panel["TotalOpenFindings"]);
            Assert.Equal(measured, summary["Checks with results"]);
            Assert.Equal(measured, operational["MeasuredChecks"]);
            var rows = dashboard.Tables[1].AsEnumerable().ToDictionary(row => (string)row["Object"]);
            var details = (await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable().ToDictionary(row => (string)row["Transform"]);
            Assert.Equal(4, rows.Count);
            Assert.Equal(open == 0 ? 0 : 2, details.Count);
            foreach (var (transform, finding) in details)
            {
                Assert.Equal("Suspect rows found", finding["Outcome"]);
                Assert.Equal(rows[transform]["Evidence"], finding["Evidence"]);
                Assert.Equal(rows[transform]["Check SQL"], finding["CheckSql"]);
            }
            var diagnostics = (await Query("SELECT * FROM dbo.MonitoringFindingLocations"))
                .Tables[0].AsEnumerable().ToDictionary(row => (string)row["Transform"]);
            Assert.Equal(4, diagnostics.Count);
            foreach (var (transform, row) in rows)
            {
                var location = diagnostics[transform];
                Assert.Equal(1, location["IsTimedOut"]);
                Assert.Equal(row["Outcome"], location["Outcome"]);
                Assert.Equal(row["Check SQL"], location["Check SQL"]);
                Assert.Contains("Automatic runs skip", (string)row["Latest attempt note"]);
                Assert.Equal(row["Latest attempt note"], location["AttemptNote"]);
            }
            return rows;
        }

        var current = await ReadWorklist(2, 2);
        Assert.Equal("5 rows had no match.", current["Orders"]["Evidence"]);
        Assert.Equal("Suspect rows found", current["Other orders"]["Outcome"]);
        Assert.Equal("No suspect rows", current["Invoices"]["Outcome"]);
        Assert.Equal("Timed out", current["Payments"]["Outcome"]);
        Assert.Contains("Latest attempt: Timed out (run 2)", (string)current["Orders"]["Latest attempt note"]);
        var saved = await CheckNotes((string)current["Orders"]["Check SQL"]);
        Assert.Equal("Suspect rows found", saved["Outcome"]);
        Assert.Equal("Timed out", saved["Latest attempt"]);
        Assert.Contains("@Run = 1", saved["Run again"]);

        await SaveAssessmentPlacements();
        await Execute($"""
            INSERT dbo.Assessment(SourceDatabaseName,PackHash,BindingAnalysisId) VALUES (N'{database}',0x02,N'new');
            UPDATE dbo.CheckSource SET AssessmentId=2;
            """);
        var published = (await Query("EXEC dbo.Dashboard")).Tables[0].Rows[0];
        Assert.Equal(2L, published["Open findings"]);
        Assert.Equal(2L, published["Checks with results"]);
        var redeployed = (await Query("SELECT * FROM dbo.DashboardChecks")).Tables[0].AsEnumerable()
            .ToDictionary(row => (string)row["Transform"]);
        Assert.Equal(4, redeployed.Count);
        Assert.All(redeployed.Values, row =>
        {
            Assert.Equal("Not run", row["Outcome"]);
            Assert.True(row.IsNull("Evidence"));
            Assert.Equal(1, row["IsTimedOut"]);
            Assert.Contains("Automatic runs skip", (string)row["AttemptNote"]);
            Assert.DoesNotContain("Latest attempt:", (string)row["AttemptNote"]);
        });
        await Execute((string)redeployed["Orders"]["Next step"]);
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
        var ssms = (await Query("EXEC dbo.Dashboard")).Tables[1].AsEnumerable().ToDictionary(row => (string)row["Object"]);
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

        var placements = (await Query("EXEC dbo.Dashboard")).Tables[1].AsEnumerable().ToDictionary(row => (string)row["Object"]);
        Assert.Equal("Dismissed by reviewer", placements["Transform A"]["Review decision"]);
        Assert.Equal("No suspect rows", placements["Transform B"]["Outcome"]);
        string savedCheck = (string)placements["Transform A"]["Check SQL"];

        await Execute("DELETE dbo.CheckTransform; DELETE dbo.CheckCatalog; DELETE dbo.CheckSource;");
        Assert.Empty((await Query("EXEC dbo.Dashboard")).Tables[1].Rows);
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
        Assert.Matches(@"(?s)<details>.*\{\{Evidence\}\}.*\{\{Meaning\}\}.*</details>", panel.Content);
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
            INSERT dbo.CheckSource(SourceDatabaseName,AssessmentId) VALUES (N'{database}',1);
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

    // The synthetic catalog above bypasses the pack's normal assessment registration.
    private Task SaveAssessmentPlacements() => Execute("""
        INSERT dbo.AssessmentCandidate(AssessmentId,CandidateNo,CandidateId,CheckName,GenerationOutcome)
        SELECT 1,ROW_NUMBER() OVER (ORDER BY CandidateId),CandidateId,CheckName,N'Generated measurement' FROM dbo.CheckCatalog;
        INSERT dbo.AssessmentTransform(AssessmentId,TransformNo,TransformScriptId,[Transform])
        SELECT 1,ROW_NUMBER() OVER (ORDER BY TransformScriptId),TransformScriptId,[Transform] FROM dbo.CheckTransform;
        INSERT dbo.AssessmentPlacement
        SELECT 1,c.CandidateNo,t.TransformNo FROM dbo.CheckTransform x
        JOIN dbo.AssessmentCandidate c ON c.CandidateId=x.CandidateId
        JOIN dbo.AssessmentTransform t ON t.TransformScriptId=x.TransformScriptId;
        """);

    private async Task AssertDashboardTotals(long? findings, long errors, long unknown)
    {
        var grafana = (await Query(GrafanaPanel(0).Sql)).Tables[0].Rows[0];
        var ssms = (await Query("EXEC dbo.Dashboard")).Tables[0].Rows[0];
        Assert.Equal((object?)findings ?? DBNull.Value, grafana["TotalOpenFindings"]);
        Assert.Equal(grafana["TotalOpenFindings"], ssms["Open findings"]);
        var operational = (await Query("SELECT TOP (1) * FROM dbo.DashboardSummary(NULL)")).Tables[0].Rows[0];
        Assert.Equal(errors, operational["ExecutionErrors"]);
        Assert.Equal(errors, ssms["Errors"]);
        Assert.Equal(unknown, operational["UnknownChecks"]);
        Assert.Equal(operational["MeasuredChecks"], ssms["Checks with results"]);
        if (findings is null or 0) Assert.Equal(0L, grafana["SourceCount"]);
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
