using MetaCli.Core;
using MetaDataQuality.Cli.Application;
using MetaDataQuality.Core.Application;
using MetaDataQuality.SqlServer;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Tests;

public sealed partial class CurrentReportingSqlServerIntegrationTests
{
    [Fact]
    public async Task ApplicationRunReportsEachSourceAndContinuesAfterPlanningFails()
    {
        await Register("orders", "t1", "Orders", 5);
        var reports = Directory.CreateTempSubdirectory("DqRun-");
        try
        {
            var output = new List<string>();
            var tools = new ApplicationTools(reports.FullName, reports.FullName, output.Add);
            var store = new SqlConnectionStringBuilder(connection.ConnectionString) { InitialCatalog = database };
            var error = await Assert.ThrowsAsync<MetaCliExitException>(() => CheckRunCommand.ExecuteAsync(
                new SqlCheckRunner(store.ConnectionString), ["Unregistered", database], 2, 10, output.Add, default, tools));
            Assert.Equal(4, error.ExitCode);
            Assert.Contains("No checks have been registered", File.ReadAllText(Path.Combine(reports.FullName, "001-meta-data-quality.log")));
            var second = File.ReadAllLines(Path.Combine(reports.FullName, "002-meta-data-quality.log"));
            Assert.Equal(new[] { $"{database}:", "  Run 1: 1 succeeded" }, second);
            Assert.Contains("  Run 1: 1 succeeded", output);
            Assert.Equal(1L, (await Query("SELECT PublishedRunId FROM dbo.CheckSource")).Tables[0].Rows[0][0]);
        }
        finally { reports.Delete(recursive: true); }
    }

    [Fact]
    public async Task PreflightResolvesSourcesInOrderAndUsesTheFirstConnectionForTheStore()
    {
        var other = database + "_Other";
        await Execute($"CREATE DATABASE [{other}]");
        try
        {
            string For(string catalog) => new SqlConnectionStringBuilder(connection.ConnectionString)
            {
                InitialCatalog = catalog, ApplicationName = "client_" + catalog, Pooling = false
            }.ConnectionString;

            var first = new SqlCheckSource("Warehouse", For(other));
            var second = new SqlCheckSource("Extract", For(database), database);
            var store = await SqlCheckStore.ResolveAsync([first, second]);
            Assert.Equal(new[] { other, database }, store.Sources.Select(s => s.Database));
            var resolved = new SqlConnectionStringBuilder(store.GetConnectionString());
            Assert.Equal("MetaDQ", resolved.InitialCatalog);
            Assert.Equal("client_" + other, resolved.ApplicationName);
            Assert.DoesNotContain(resolved.ApplicationName, first.ToString()!);
            Assert.DoesNotContain(resolved.ApplicationName, store.ToString()!);

            var mismatch = new SqlCheckSource("Extract", For(database), other);
            var error = await Assert.ThrowsAsync<InvalidOperationException>(() => SqlCheckStore.ResolveAsync([mismatch]));
            Assert.Equal("Check the configured source database for Extract.", error.Message);
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
                SqlCheckStore.ResolveAsync([first], new CancellationToken(canceled: true)));
        }
        finally { await Execute($"DROP DATABASE IF EXISTS [{other}]"); }
    }

    [Fact]
    public async Task PreflightRejectsTwoSystemsTargetingTheSameDatabase()
    {
        var root = Directory.CreateTempSubdirectory("DqPreflight-");
        var variable = "DQ_TEST_" + Guid.NewGuid().ToString("N");
        try
        {
            var builder = new SqlConnectionStringBuilder(connection.ConnectionString) { InitialCatalog = database, Pooling = false };
            Environment.SetEnvironmentVariable(variable, builder.ConnectionString);
            var first = new QualitySystem("Orders", "Sales", database, variable, "dbo", true, true, true, ["Orders"], [], []);
            var second = new QualitySystem("Totals", "Finance", null, variable, "dbo", true, true, true, ["Totals"], [], []);
            var settings = new ApplicationSettings(4, 1800, 120, [first, second]);
            settings.Validate();
            foreach (var system in settings.Systems)
                File.WriteAllText(Path.Combine(root.FullName, $"DataQualityViews-{system.Key}.sql"), "");

            var phase = new ApplicationPhase(root.FullName, settings, _ => { });
            var error = await Assert.ThrowsAsync<InvalidOperationException>(() => phase.ExecuteAsync("verify-targets", default));
            Assert.Contains(database, error.Message);
            Assert.Contains(first.Key, error.Message);
            Assert.Contains(second.Key, error.Message);
        }
        finally
        {
            Environment.SetEnvironmentVariable(variable, null);
            root.Delete(true);
        }
    }
}
