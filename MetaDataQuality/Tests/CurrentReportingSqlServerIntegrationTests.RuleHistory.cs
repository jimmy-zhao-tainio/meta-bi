using System.Data;
using MetaBi.Tests.Common;
using MetaDataQuality.Core.Rules;

namespace MetaDataQuality.Tests;

public sealed partial class CurrentReportingSqlServerIntegrationTests
{
    [Fact]
    public async Task FixedTableComparesBusinessValuesAndKeepsHistoryWithTheMeasuredColumns()
    {
        await Execute("""
            CREATE TABLE dbo.Terms (Amount int, AuditId int, [Läst's date] datetime2);
            INSERT dbo.Terms VALUES (10,1,NULL),(10,2,NULL);
            """);
        var all = new TableRule("terms", "Terms", new Population("dbo", "Terms"), new FixedTable());
        await Deploy(all);
        await Measure();
        await Execute("UPDATE dbo.Terms SET AuditId=7;");
        await Measure();
        Assert.Equal("Critical", (await Query("SELECT AlarmLevel FROM dbo.TableChanges WHERE RunId=2")).Tables[0].Rows[0][0]);

        await Deploy(all with { Expectation = new FixedTable(["Läst's date", "AuditId"]) });
        await Measure();
        Assert.Equal("Baseline recorded", (await Query("SELECT Outcome FROM dbo.CheckReview WHERE RunId=3")).Tables[0].Rows[0][0]);
        await Execute("UPDATE dbo.Terms SET AuditId=8, [Läst's date]=SYSUTCDATETIME();");
        await Deploy(all with { Expectation = new FixedTable(["AuditId", "Läst's date"]) });
        await Measure();
        await Execute("UPDATE TOP (1) dbo.Terms SET Amount=11;");
        await Measure();
        await Execute("INSERT dbo.Terms (Amount) VALUES (10);");
        await Measure();
        var notes = await CheckNotes("EXEC dbo.[Check] @RunId=6, @CheckNo=1;");
        var history = (await Query(notes["Investigate"])).Tables[1];
        Assert.Equal(new long[] { 6, 5, 4, 3 }, history.AsEnumerable().Select(r => (long)r["RunId"]));
        Assert.True(history.Rows[3].IsNull("ReferenceRunId"));
        Assert.All(history.AsEnumerable().Take(3), row => Assert.Equal(3L, row["ReferenceRunId"]));
        Assert.Equal(false, history.Rows[2]["ContentChanged"]);
        Assert.True(history.Rows[2].IsNull("AlarmLevel"));
        Assert.Equal(0L, history.Rows[1]["RowDelta"]);
        Assert.Equal("Critical", history.Rows[1]["AlarmLevel"]);
        Assert.Equal(1L, history.Rows[0]["RowDelta"]);
        Assert.Equal("Critical", history.Rows[0]["AlarmLevel"]);

        // Restoring an earlier column set must not revive its original baseline.
        await Deploy(all);
        await Measure();
        await Measure();
        var restored = (await Query("SELECT ReferenceRunId FROM dbo.TableChanges WHERE RunId>=7 ORDER BY RunId")).Tables[0];
        Assert.True(restored.Rows[0].IsNull("ReferenceRunId"));
        Assert.Equal(7L, restored.Rows[1][0]);
    }

    [Fact]
    public async Task FixedTableValidatesOnlyComparedTypesAndRejectsInvalidColumnSelections()
    {
        await Execute("CREATE TABLE dbo.Codes (Code int, Payload xml); INSERT dbo.Codes VALUES (1, N'<a/>');");
        async Task<string> Check(params string[] ignored)
        {
            await Deploy(new TableRule("codes", "Codes", new Population("dbo", "Codes"), new FixedTable(ignored)));
            await Measure();
            return (string)(await Query("SELECT TOP (1) Outcome FROM dbo.CheckReview ORDER BY RunId DESC")).Tables[0].Rows[0][0];
        }
        Assert.Equal("Execution error", await Check());
        Assert.Equal("Execution error", await Check("Payload", "Typo"));
        Assert.Equal("Execution error", await Check("Payload", "Code"));
        Assert.Equal("Baseline recorded", await Check("Payload"));
        await Execute("ALTER TABLE dbo.Codes DROP COLUMN Payload; ALTER TABLE dbo.Codes ADD Payload nvarchar(80);");
        Assert.Equal("Unchanged", await Check("Payload"));
        Assert.Equal(2, (await Query("SELECT * FROM dbo.TableChanges")).Tables[0].Rows.Count);
    }

    [Fact]
    public async Task RuleHistoryDismissalClearsCurrentAlarmsUntilTheCountChangesAgain()
    {
        var alert = await File.ReadAllTextAsync(Path.Combine(CliTestRunner.FindRepositoryRoot(),
            "MetaDataQuality", "Grafana", "rule-alarms.sql"));
        async Task<int> Severity() => (int)Assert.Single((await Query(alert)).Tables[0].AsEnumerable())["severity"];
        await Execute("CREATE TABLE dbo.Events (Id int); INSERT dbo.Events VALUES (1),(2),(3);");
        await Deploy(new TableRule("volume", "Volume", new Population("dbo", "Events"),
            new RowCountChange(), new Percentage(10), new Percentage(50)));
        await Measure();
        await Execute("INSERT dbo.Events VALUES (4);");
        await Measure();
        Assert.Equal(1, await Severity());
        var check = (string)Assert.Single((await Query("EXEC dbo.Dashboard")).Tables[1].AsEnumerable())["Check SQL"];
        var notes = await CheckNotes(check);
        await Execute(notes["Dismiss finding"]);

        var dashboard = await Query("EXEC dbo.Dashboard");
        Assert.Equal(0L, dashboard.Tables[0].Rows[0]["Warnings"]);
        var dismissed = Assert.Single(dashboard.Tables[1].AsEnumerable());
        Assert.True(dismissed.IsNull("Alarm"));
        Assert.Equal("Table changed", dismissed["Outcome"]);
        Assert.Equal(0, await Severity());
        var retry = await CheckNotes(notes["Run again"]);
        Assert.Equal("Warning", retry["Saved alarm"]);
        Assert.False(retry.ContainsKey("Alarm"));
        Assert.Equal(0, await Severity());
        Assert.Equal("Warning", (await Query("SELECT AlarmLevel FROM dbo.TableChanges WHERE RunId=3")).Tables[0].Rows[0][0]);

        await Execute("INSERT dbo.Events VALUES (5),(6),(7);");
        await Measure();
        Assert.Equal(2, await Severity());
        Assert.Equal("Awaiting review", Assert.Single((await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable())["ReviewStatus"]);
    }

    [Fact]
    public async Task RuleAlarmIsPublishedOnceUntilACompletedRefreshClearsIt()
    {
        var alert = await File.ReadAllTextAsync(Path.Combine(CliTestRunner.FindRepositoryRoot(),
            "MetaDataQuality", "Grafana", "rule-alarms.sql"));
        await Execute("CREATE TABLE dbo.Events (Code int); INSERT dbo.Events VALUES (NULL);");
        var rule = new TableRule("code", "Missing code", new Population("dbo", "Events"),
            new RequiredValue("Code"), Critical: new RowCount(1));
        await Deploy(rule);
        await Measure();
        await Execute("UPDATE dbo.Events SET Code=1;");
        Task StartCleanRefresh() => Execute($"""
            DECLARE @run bigint;
            EXEC dbo.StartCheckRun @SourceDatabaseName=N'{database}',@RunId=@run OUTPUT,@EmitPlan=0;
            EXEC dbo.ExecuteCheck @RunId=@run,@CandidateId=N'BusinessRule.code';
            """);
        await StartCleanRefresh();
        await AssertAlarm(2);
        await Execute("EXEC dbo.FinishCheckRun @RunId=2,@Interrupted=1,@EmitResults=0;");
        await AssertAlarm(2);
        await StartCleanRefresh();
        await Deploy(rule with { Critical = new RowCount(2) });
        // A worker finishing the old plan late must not change the retained alarm.
        await Execute("EXEC dbo.FinishCheckRun @RunId=3,@EmitResults=0;");
        await AssertAlarm(2);
        await Execute($"EXEC dbo.[Check] @SourceDatabaseName=N'{database}',@CandidateId=N'BusinessRule.code';");
        Assert.Equal("No suspect rows", (await Query("SELECT Outcome FROM dbo.DashboardChecks")).Tables[0].Rows[0][0]);
        await AssertAlarm(2);
        await Measure();
        await AssertAlarm(0);

        async Task AssertAlarm(int severity)
        {
            Assert.Equal(severity, Assert.Single((await Query(alert)).Tables[0].AsEnumerable())["severity"]);
            long alarms = severity == 0 ? 0 : 1;
            Assert.Equal(alarms, (await Query(GrafanaPanel(0).Sql)).Tables[0].Rows[0]["CriticalAlarms"]);
            Assert.Equal(alarms, (await Query("EXEC dbo.Dashboard")).Tables[0].Rows[0]["Critical alarms"]);
        }
    }

    [Fact]
    public async Task RuleHistoryManualRetryAfterFailedRefreshUsesLastSuccessfulCount()
    {
        await Execute("CREATE TABLE dbo.Events (Id int); INSERT dbo.Events VALUES (1),(2),(3);");
        await Deploy(new TableRule("volume", "Volume", new Population("dbo", "Events"),
            new RowCountChange(), new Percentage(10), new Percentage(50)));
        await Measure();
        await Execute("INSERT dbo.Events VALUES (4);");
        await Measure();
        await Execute("DROP TABLE dbo.Events;");
        await Measure();

        var row = Assert.Single((await Query("EXEC dbo.Dashboard")).Tables[1].AsEnumerable());
        Assert.Equal("Execution error", row["Latest attempt"]);
        Assert.Equal("Warning", row["Alarm"]);
        var notes = await CheckNotes((string)row["Check SQL"]);
        Assert.Equal("Warning", notes["Saved alarm"]);
        await Execute("CREATE TABLE dbo.Events (Id int); INSERT dbo.Events VALUES (1),(2),(3),(4);");
        var retry = await CheckNotes(notes["Run again"]);
        Assert.Equal("Within limits", retry["Outcome"]);
        Assert.False(retry.ContainsKey("Alarm"));
        var measurement = Assert.Single((await Query("SELECT * FROM dbo.TableChanges WHERE RunId=4")).Tables[0].AsEnumerable());
        Assert.Equal(2L, measurement["ReferenceRunId"]);
        Assert.Equal(0L, measurement["RowDelta"]);
    }

    [Fact]
    public async Task RuleHistoryInvestigationSeparatesTablesAndMeasurementKindsWhenRuleIdIsReused()
    {
        await Execute("""
            CREATE TABLE dbo.Events (Id int);
            INSERT dbo.Events VALUES (1),(2),(3);
            CREATE TABLE dbo.[Équipe's events] (Id int);
            INSERT dbo.[Équipe's events] VALUES (1);
            """);
        var events = new TableRule("volume", "Volume", new Population("dbo", "Events"), new RowCountChange());
        var other = events with { Population = new Population("dbo", "Équipe's events") };
        await Deploy(events);
        await Measure();
        await Deploy(other);
        await Measure();
        await Deploy(other with { Warning = new RowCount(5) });
        await Measure();
        await Deploy(other with { Expectation = new FixedTable() });
        await Measure();

        async Task<long[]> History(int runId)
        {
            var notes = await CheckNotes($"EXEC dbo.[Check] @RunId={runId}, @CheckNo=1;");
            var observations = (await Query(notes["Investigate"])).Tables[1];
            return observations.AsEnumerable().Select(r => (long)r["RunId"]).ToArray();
        }

        Assert.Equal(new[] { 1L }, await History(1));
        Assert.Equal(new[] { 3L, 2L }, await History(3));
        Assert.Equal(new[] { 4L }, await History(4));
        Assert.Equal(2L, (await Query("SELECT ReferenceRunId FROM dbo.TableChanges WHERE RunId=3")).Tables[0].Rows[0][0]);
    }
}
