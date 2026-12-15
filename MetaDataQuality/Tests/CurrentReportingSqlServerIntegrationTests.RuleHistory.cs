using System.Data;
using MetaBi.Tests.Common;
using MetaDataQuality.Core.Rules;

namespace MetaDataQuality.Tests;

public sealed partial class CurrentReportingSqlServerIntegrationTests
{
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
