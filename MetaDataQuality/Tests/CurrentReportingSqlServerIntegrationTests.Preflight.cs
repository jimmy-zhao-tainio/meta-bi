using MetaDataQuality.Cli.Application;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Tests;

public sealed partial class CurrentReportingSqlServerIntegrationTests
{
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
