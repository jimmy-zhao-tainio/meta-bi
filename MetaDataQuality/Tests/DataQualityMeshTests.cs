using System.Diagnostics;
using Meta.Integration;
using MetaBi.Tests.Common;
using MetaDataQuality.Cli.Application;
using MetaDataQuality.Core.Application;
using MetaDataQuality.Core.Rules;
using MetaDataQuality.SqlServer;

namespace MetaDataQuality.Tests;

public sealed class DataQualityMeshTests : IDisposable
{
    private static string Starter => Path.Combine(AppContext.BaseDirectory, "DataQuality", DataQualityApplication.Mesh);
    private static string Template => Path.Combine(AppContext.BaseDirectory, "DataQuality", "MetaDataQualityApplication");
    private readonly string root = Directory.CreateTempSubdirectory("DataQuality-").FullName;

    public void Dispose() => Directory.Delete(root, recursive: true);

    [Fact, Trait("Category", "Integration")]
    public async Task NestedToolUpdatesStayOutOfLogsAndDoNotHideDiagnostics()
    {
        var output = new List<string>();
        var tools = new ApplicationTools(root, root, output.Add);
        const string command = "echo %META_CLI_PROGRESS_TOKEN%\tImporting\t1\t2\t1 failed& echo error details& exit /b 4";
        var code = await tools.DoAsync("cmd", ["/d", "/c", command], default,
            diagnosticsOnly: true, activity: "Loading");
        Assert.Equal(4, code);
        Assert.Equal("error details", Assert.Single(File.ReadAllLines(tools.LastLogFile!)));
        Assert.Collection(output,
            line => Assert.Contains("Importing  1/2  1 failed", line),
            line => Assert.Equal("error details", line));
    }

    [Theory, Trait("Category", "Integration")]
    [InlineData(false, 0)]
    [InlineData(true, 0)]
    [InlineData(false, 4)]
    [InlineData(true, 4)]
    public async Task InternalToolDetailsAreLoggedAndShownOnceOnFailureOrInVerboseMode(bool verbose, int exitCode)
    {
        var output = new List<string>();
        var tools = new ApplicationTools(root, root, output.Add, verbose);
        var code = await tools.DoAsync("cmd", ["/d", "/c", $"echo diagnostic& exit /b {exitCode}"], default, diagnosticsOnly: true);
        Assert.Equal(exitCode, code);
        Assert.Equal("diagnostic", Assert.Single(File.ReadAllLines(tools.LastLogFile!)));
        if (verbose || code != 0)
            Assert.Equal("diagnostic", Assert.Single(output));
        else
            Assert.Empty(output);
    }

    [Fact]
    public void DeploymentRequiresACurrentPackForTheSelectedSource()
    {
        var path = Path.Combine(root, "pack.sql");
        const string declaration = "DECLARE @source sysname = DB_NAME(DB_ID(N'Sales''2026'));";
        File.WriteAllLines(path, ["/* MetaDQ central deployment v2 */", declaration]);
        SqlCheckStore.ValidateDeploymentSql(path, "Sales'2026");
        Assert.Throws<InvalidOperationException>(() => SqlCheckStore.ValidateDeploymentSql(path, "AnotherSource"));
        foreach (var header in new[] { "CREATE SCHEMA [dq];", "/* MetaDQ central deployment v1 */" })
        {
            File.WriteAllLines(path, [header, declaration]);
            Assert.Throws<InvalidOperationException>(() => SqlCheckStore.ValidateDeploymentSql(path, "Sales'2026"));
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GenerationDoesNotReuseAnOlderCleanImportAfterFailureOrInterruption(bool interrupted)
    {
        var settings = ApplicationSettings.Load(Template);
        var earlier = Directory.CreateDirectory(Path.Combine(root, "TestRuns", "20260101_import-transforms"));
        File.WriteAllText(Path.Combine(earlier.FullName, "import-summary.txt"), "Final status: import-transforms PASSED");
        File.WriteAllLines(Path.Combine(earlier.FullName, "import-failures.tsv"), ["Timestamp"]);
        var latest = Directory.CreateDirectory(Path.Combine(root, "TestRuns", "20260102_import-transforms"));
        if (!interrupted)
            File.WriteAllText(Path.Combine(latest.FullName, "import-summary.txt"), "Final status: import-transforms FAILED");
        var runner = new ApplicationPhase(root, settings, _ => { });
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => runner.ExecuteAsync("generate", CancellationToken.None));
        Assert.Contains(latest.FullName, error.Message);
        Assert.False(Directory.Exists(Path.Combine(root, "DataQualityWS")));
    }

    private (int ExitCode, string Output) Run(string arguments, string? site = null) =>
        CliTestRunner.RunStandardCli("meta-data-quality", arguments, workingDirectory: site ?? root, timeout: TimeSpan.FromSeconds(45));

    [Fact, Trait("Category", "Integration")]
    public void RulesUseTheConnectionCatalogWhenTheBindingSystemIsAnAlias()
    {
        var variable = "DQ_TEST_" + Guid.NewGuid().ToString("N");
        var source = new QualitySystem("Orders", "Sales", null, variable, "dbo", true, true, true, ["Orders"], [], []);
        new ApplicationSettings(4, 1800, 120, [source]).Save(Template, Path.Combine(root, "Settings"));
        var setup = Run("setup --configuration Settings --application Site");
        Assert.True(setup.ExitCode == 0, setup.Output);
        var site = Path.Combine(root, "Site");
        Environment.SetEnvironmentVariable(variable, "Server=unused;Database=Sales_QA;Integrated Security=true");
        try
        {
            var saved = Run("rule add row-count --name Volume --table Events", site);
            Assert.True(saved.ExitCode == 0, saved.Output);
            Assert.Equal("Sales_QA", RuleSet.Load(Path.Combine(site, "Rules", "Orders")).DatabaseName);
            var listed = Run("rule list --database Sales_QA", site);
            Assert.True(listed.ExitCode == 0, listed.Output);
            Assert.Contains("Volume", listed.Output);
            Assert.DoesNotContain("Server=unused", saved.Output + listed.Output);
        }
        finally
        {
            Environment.SetEnvironmentVariable(variable, null);
        }
    }

    [Fact, Trait("Category", "Integration")]
    public void ApplicationRulesRoundTripAndInvalidEditsLeaveTheSavedRuleIntact()
    {
        var site = Path.Combine(root, "Team's DQ");
        var setup = Run($"setup --application \"{site}\" --database Sales");
        Assert.True(setup.ExitCode == 0, setup.Output);
        const string rule = "rule add duplicate-key --name \"Order key\" --table Orders --column Region --column Number --when State --equals \"O'Brien\"";
        var saved = Run(rule + " --warn-at 0.125% --critical-at 2%", site);
        Assert.True(saved.ExitCode == 0, saved.Output);
        var path = Assert.Single(Directory.GetDirectories(Path.Combine(site, "Rules")));
        var first = Assert.IsType<TableRule>(Assert.Single(RuleSet.Load(path).Rules));
        Assert.Equal(new[] { "Region", "Number" }, Assert.IsType<UniqueKey>(first.Expectation).Columns);
        Assert.Equal(new EqualityFilter("State", "O'Brien"), first.Population.Filter);
        Assert.NotEqual(0, Run(rule + " --warn-at 1 --critical-at 2%", site).ExitCode);
        Assert.Equal(new Percentage(0.125m), Assert.Single(RuleSet.Load(path).Rules).Warning);
        Assert.NotEqual(0, Run(rule + " --critical-at 2", site).ExitCode);
        Assert.Equal(0, Run(rule + " --warn-at off --critical-at 2", site).ExitCode);
        var updated = Assert.Single(RuleSet.Load(path).Rules);
        Assert.Equal(first.Id, updated.Id);
        Assert.Null(updated.Warning);
        Assert.Equal(new RowCount(2), updated.Critical);
        Assert.Contains("unique (Region, Number)", Run($"rule list --application \"{site}\"").Output);
        Assert.Equal(0, Run("rule remove --name \"Order key\"", site).ExitCode);
        Assert.Empty(RuleSet.Load(path).Rules);
    }

    [Fact, Trait("Category", "Integration")]
    public void RuleCommandsDescribeTheirOptionsAndWorkWithoutAPrompt()
    {
        var help = Run("rule add");
        Assert.True(help.ExitCode == 0, help.Output);
        foreach (var command in new[] { "row-count", "fixed-table", "missing-value", "duplicate-key",
                                       "ordered-pair", "range", "permitted-values", "query" })
            Assert.Contains(command, help.Output);
        var usage = Run("help rule add missing-value");
        Assert.Contains("--column", usage.Output);
        Assert.DoesNotContain("--direction", usage.Output);
        Assert.DoesNotContain("--allow", usage.Output);

        var site = Path.Combine(root, "Team");
        Assert.Equal(0, Run("setup --application Team --database Sales").ExitCode);
        var saved = Run("rule add row-count --name Volume --schema ref --table Events --compare-to baseline " +
            "--direction shrinkage --warn-at 5% --critical-at 25%", site);
        Assert.True(saved.ExitCode == 0, saved.Output);
        Assert.Contains("Rule: row-count", saved.Output);
        Assert.Contains("Warning: -5%", saved.Output);
        Assert.Contains("Critical: -25%", saved.Output);
        Assert.DoesNotContain(" | ", saved.Output);
        Assert.DoesNotContain("nightly", saved.Output);
        var count = Assert.IsType<TableRule>(Assert.Single(RuleSet.Load(Path.Combine(site, "Rules", "Sales")).Rules));
        Assert.Equal(new Population("ref", "Events"), count.Population);
        Assert.Equal(new RowCountChange(CountReference.InitialCount, false, true), count.Expectation);
        Assert.Equal(new Percentage(5), count.Warning);
        Assert.Equal(new Percentage(25), count.Critical);
    }

    [Fact, Trait("Category", "Integration")]
    public void ScriptedColumnRulesKeepTheirColumnsValuesAndFilters()
    {
        var site = Path.Combine(root, "DataQuality");
        Assert.Equal(0, Run("setup --database Sales").ExitCode);
        foreach (var command in new[]
        {
            "missing-value --name Amount --column Amount --when State --equals Posted",
            "ordered-pair --name Dates --start StartDate --end EndDate",
            "range --name Net --column Net --min -25 --max 40",
            "permitted-values --name State --column State --allow Posted --allow Pending"
        })
        {
            var result = Run($"rule add {command} --table Payments", site);
            Assert.True(result.ExitCode == 0, result.Output);
        }
        var path = Path.Combine(site, "Rules", "Sales");
        var rules = RuleSet.Load(path).Rules.Cast<TableRule>().ToDictionary(r => r.Name);
        Assert.Equal(new RequiredValue("Amount"), rules["Amount"].Expectation);
        Assert.Equal(new EqualityFilter("State", "Posted"), rules["Amount"].Population.Filter);
        Assert.Equal(new OrderedPair("StartDate", "EndDate"), rules["Dates"].Expectation);
        Assert.Equal(new ValueRange("Net", "-25", "40"), rules["Net"].Expectation);
        var allowed = Assert.IsType<PermittedValues>(rules["State"].Expectation);
        Assert.Equal("State", allowed.Column);
        Assert.Equal(new[] { "Pending", "Posted" }, allowed.Values);
        Assert.Equal(0, Run("rule update --name Amount --clear-filter", site).ExitCode);
        var amount = RuleSet.Load(path).Rules.Cast<TableRule>().Single(r => r.Name == "Amount");
        Assert.Null(amount.Population.Filter);
        Assert.Equal(rules["Amount"].Id, amount.Id);
    }

    [Fact, Trait("Category", "Integration")]
    public void StatusShowsTheDatabaseAndNextCommandWhileConfigurationShowsExecutionSettings()
    {
        Assert.Equal(0, Run("setup --database Sales").ExitCode);
        var site = Path.Combine(root, "DataQuality");
        var status = Run("status", site);
        Assert.True(status.ExitCode == 0, status.Output);
        Assert.Equal(new[]
        {
            "MetaDataQuality", site, "", "Local SQL Server (.) with Windows authentication", "",
            "Databases:", "  Sales", "",
            "Source binding: not run", "Destination mapping: none configured", "Destination validation: inactive", "",
            "No checks have been generated.", "", "Next: meta-data-quality import"
        }, status.Output.TrimEnd().Split(Environment.NewLine));
        var configuration = Run("configuration --application DataQuality");
        Assert.True(configuration.ExitCode == 0, configuration.Output);
        Assert.Contains("Concurrency: 4", configuration.Output);
        Assert.Contains("Check timeout: 30 min", configuration.Output);
        Assert.Contains("Deployment timeout: 2 min", configuration.Output);
        Assert.False(Directory.Exists(Path.Combine(site, "TestRuns")));
        var latest = Directory.CreateDirectory(Path.Combine(site, "TestRuns", "20261201-120000-0000000_deploy"));
        File.WriteAllText(Path.Combine(latest.FullName, "import-summary.txt"), "Final status: deploy FAILED");
        var failed = Run("status", site);
        Assert.Contains("Deployment failed", failed.Output);
        Assert.Contains(latest.FullName, failed.Output);
        Assert.DoesNotContain("Next: meta-data-quality run", failed.Output);
    }

    [Fact, Trait("Category", "Integration")]
    public void EditingOneAlarmPreservesOtherSettingsAndExplicitlyDisablesOnlyTheSelectedLimit()
    {
        var site = Path.Combine(root, "Team rules");
        Assert.Equal(0, Run($"setup --application \"{site}\" --database Sales").ExitCode);
        const string rule = "rule add row-count --name Volume --table Events";
        var saved = Run(rule + " --warn-at 10% --critical-at 50%", site);
        Assert.True(saved.ExitCode == 0, saved.Output);
        Assert.Contains("Warning: +/- 10%", saved.Output);
        Assert.Contains("Critical: +/- 50%", saved.Output);
        BusinessRule Reload() => Assert.Single(RuleSet.Load(Path.Combine(site, "Rules", "Sales")).Rules);
        var id = Reload().Id;
        Assert.Equal(0, Run(rule + " --warn-at 15%", site).ExitCode);
        Assert.Equal(new Percentage(50), Reload().Critical);
        Assert.Equal(0, Run("rule update --name Volume --critical-at off", site).ExitCode);
        Assert.Equal(new Percentage(15), Reload().Warning);
        Assert.Null(Reload().Critical);
        Assert.Equal(id, Reload().Id);
        Assert.NotEqual(0, Run("rule update --name Volume --warn-at off", site).ExitCode);
        Assert.Equal(new Percentage(15), Reload().Warning);
        Assert.Equal(0, Run("rule update --name Volume --direction growth --compare-to baseline", site).ExitCode);
        Assert.Equal(new RowCountChange(CountReference.InitialCount, true, false), Assert.IsType<TableRule>(Reload()).Expectation);
        Assert.Equal(0, Run("rule reset-baseline --name Volume", site).ExitCode);
        Assert.NotEqual(id, Reload().Id);
    }

    [Fact, Trait("Category", "Integration")]
    public void FixedTableExclusionsAreSavedAsASetAndPreserveRuleIdentity()
    {
        var site = Path.Combine(root, "Change monitoring");
        Assert.Equal(0, Run($"setup --application \"{site}\" --database Sales").ExitCode);
        Assert.Contains("--ignore-column", Run("help rule add fixed-table", site).Output);
        Assert.DoesNotContain("--ignore-column", Run("help rule add row-count", site).Output);
        const string rule = "rule add fixed-table --name Laws --table Laws";
        Assert.Equal(0, Run(rule, site).ExitCode);
        BusinessRule Reload() => Assert.Single(RuleSet.Load(Path.Combine(site, "Rules", "Sales")).Rules);
        var first = Reload();
        Assert.IsType<FixedTable>(Assert.IsType<TableRule>(first).Expectation);
        Assert.NotEqual(0, Run(rule + " --warn-at 5", site).ExitCode);
        Assert.NotEqual(0, Run("rule add row-count --name Laws --table Laws", site).ExitCode);
        Assert.Equal(0, Run(rule, site).ExitCode);
        Assert.Equal(first.Id, Reload().Id);
        const string update = "rule update --name Laws";
        var saved = Run(rule + " --ignore-column LoadedAt --ignore-column AuditId", site);
        Assert.True(saved.ExitCode == 0, saved.Output);
        Assert.Contains("Ignored columns: AuditId, LoadedAt", saved.Output);
        Assert.Contains("Ignored columns: AuditId, LoadedAt", Run("rule list", site).Output);
        Assert.Contains("next successful check sets the baseline", saved.Output);
        var reordered = Run(update + " --ignore-column AuditId --ignore-column LoadedAt", site);
        Assert.Equal(0, reordered.ExitCode);
        Assert.DoesNotContain("sets the baseline", reordered.Output);
        Assert.Equal(0, Run(rule, site).ExitCode);
        Assert.Equal(first.Id, Reload().Id);
        Assert.NotEqual(0, Run(update + " --ignore-column A --ignore-column A", site).ExitCode);
        Assert.NotEqual(0, Run(update + " --ignore-column A --clear-ignored-columns", site).ExitCode);
        Assert.NotEqual(0, Run(update + " --ignore-column A --warn-at 1", site).ExitCode);
        Assert.Contains("Ignored columns: AuditId, LoadedAt", Run("rule list", site).Output);
        Assert.Equal(0, Run(update + " --clear-ignored-columns", site).ExitCode);
        var cleared = Reload();
        Assert.Equal(first.Id, cleared.Id);
        Assert.DoesNotContain("Ignored columns", Run("rule list", site).Output);
        Assert.Equal(0, Run("rule reset-baseline --name Laws", site).ExitCode);
        Assert.NotEqual(cleared.Id, Reload().Id);
        Assert.Equal(0, Run("rule add row-count --name Size --table Laws", site).ExitCode);
        Assert.NotEqual(0, Run("rule update --name Size --ignore-column LoadedAt", site).ExitCode);
    }

    [Fact, Trait("Category", "Integration")]
    public void QueryRulesRequireOneSelectAndReloadTheAuthoredFileAtGeneration()
    {
        var site = Path.Combine(root, "Team");
        Assert.Equal(0, Run($"setup --application \"{site}\" --database Sales").ExitCode);
        var sql = Path.Combine(site, "Rules", "invalid totals.sql");
        const string rule = "rule add query --name Balance --file \"Rules/invalid totals.sql\"";
        File.WriteAllText(sql, ";WITH totals AS (SELECT 1 AS Missing) SELECT * FROM totals;");
        Assert.NotEqual(0, Run(rule + " --warn-at 1%", site).ExitCode);
        Assert.NotEqual(0, Run(rule + " --table Sales", site).ExitCode);
        var result = Run(rule, site);
        Assert.True(result.ExitCode == 0, result.Output);
        var workspace = Path.Combine(site, "Rules", "Sales");
        var query = Assert.IsType<ViolationQuery>(Assert.Single(RuleSet.Load(workspace).Rules));
        Assert.Equal("invalid totals.sql", query.RelativePath);
        foreach (var invalid in new[] { "DELETE FROM dbo.Orders;", "SELECT 1; SELECT 2;", "SELECT * INTO dbo.Copy FROM dbo.Orders;" })
        {
            File.WriteAllText(sql, invalid);
            var failure = Assert.Throws<InvalidOperationException>(() => new MetaConvert.DataQualityToSql.DataQualityToSqlConverter()
                .Convert(null, Path.Combine(root, "pack.sql"), null, "Sales", workspace));
            Assert.Contains(sql, failure.Message);
        }
        Assert.False(File.Exists(Path.Combine(root, "pack.sql")));
    }

    [Fact, Trait("Category", "Integration")]
    public async Task UnattendedSetupNeedsNoInputOrPowerShellAndRefusesToOverwrite()
    {
        var site = Path.Combine(root, "Team's DQ application");
        var variable = "DQ_TEST_" + Guid.NewGuid().ToString("N");
        var args = $"setup --application \"{site}\" --database \"Sales Månad's\" --key Sales --connection-env {variable} --target-view-suffix _Load";
        // A host can keep stdin open forever without providing console input.
        // Leave the pipe open until setup exits, so a prompt cannot pass on EOF.
        var start = CliTestRunner.CreateManagedCliStartInfo("meta-data-quality", args, workingDirectory: root);
        start.RedirectStandardInput = true;
        using (var process = Process.Start(start)!)
        {
            var output = process.StandardOutput.ReadToEndAsync();
            var errors = process.StandardError.ReadToEndAsync();
            try
            {
                await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(20));
                Assert.True(process.ExitCode == 0, await output + await errors);
            }
            finally
            {
                if (!process.HasExited)
                {
                    process.Kill(entireProcessTree: true);
                    await process.WaitForExitAsync();
                }
            }
        }
        var config = Path.Combine(site, DataQualityApplication.Configuration);
        var loaded = ApplicationSettings.Load(config);
        var system = Assert.Single(loaded.Systems);
        Assert.Equal("Sales Månad's", system.SystemName);
        Assert.Equal(system.SystemName, system.ExpectedDatabase);
        Assert.Equal(variable, system.ConnectionEnv);
        Assert.True(system.AllowEmptyTransforms);
        Assert.Equal(new TargetMapping("^(.+)_Load$", "$1"), Assert.Single(system.TargetMappings));
        Assert.Equal(new[] { ".gitignore", DataQualityApplication.Configuration, DataQualityApplication.Mesh, "Rules" },
            Directory.GetFileSystemEntries(site).Select(Path.GetFileName).Order(StringComparer.Ordinal));
        Assert.Empty(Directory.GetFileSystemEntries(Path.Combine(site, "Rules")));
        Assert.DoesNotContain(Directory.GetFiles(site, "*", SearchOption.AllDirectories),
            file => Path.GetExtension(file) is ".ps1" or ".cmd" or ".exe" or ".dll");
        Assert.Empty(Directory.GetFiles(Path.GetDirectoryName(Starter)!, "*.ps1", SearchOption.AllDirectories));

        var copy = Path.Combine(root, "Second site");
        var second = Run($"setup --application \"{copy}\" --configuration \"{config}\"");
        Assert.True(second.ExitCode == 0, second.Output);
        var source = Path.Combine(config, "instances", "DatabaseSystem.xml");
        var original = File.ReadAllBytes(source);
        Assert.Equal(original, File.ReadAllBytes(Path.Combine(copy, DataQualityApplication.Configuration, "instances", "DatabaseSystem.xml")));
        Assert.NotEqual(0, Run(args).ExitCode);
        Assert.Equal(original, File.ReadAllBytes(source));
        Assert.NotEqual(0, Run("setup --interactive").ExitCode); // No terminal in this host.
    }

    [Fact]
    public async Task StatusKeepsDestinationCoverageSeparateAndRetiresItOnMappingChanges()
    {
        var source = new QualitySystem("Sales", "Sales", "Sales", null, "dbo", true, false, true,
            ["Sales"], [TargetMapping.ForSuffix("_Load")], [], LocalWindowsAuthentication: true);
        var output = new List<string>();
        var site = DataQualityApplication.Create(Path.Combine(AppContext.BaseDirectory, "DataQuality"),
            Path.Combine(root, "Site"), new ApplicationSettings(4, 1800, 120, [source]));
        Task Status() => new ApplicationPhase(site, DataQualityApplication.LoadSettings(site), output.Add).ExecuteAsync("status", default);
        var report = Directory.CreateDirectory(Path.Combine(site, "TestRuns", "20260101_bind")).FullName;
        File.WriteAllText(Path.Combine(report, "import-summary.txt"), "Final status: bind PASSED");
        File.WriteAllLines(Path.Combine(report, "binding-Sales-partial.summary.tsv"),
            ["Transforms\tSourceBound\tViews\tMappedViews\tValidatedViews\tAccepted", "6\t6\t5\t4\t2\t4"]);
        var status = ApplicationStatus.Read(site);
        Assert.Equal(BindingReportState.Available, status.BindingState);
        Assert.Equal(OperationOutcome.Passed, status.LatestOperation!.Outcome);
        Assert.Equal(new MetaTransform.Binding.TransformBindingSummary(6, 6, 5, 4, 2, 4), status.BindingBySystem["Sales"]);
        Assert.Contains("Sales", status.MissingCheckFiles);
        await Status();
        Assert.Contains("Source binding: 6 of 6 transforms bound", output);
        Assert.Contains("Destination mapping: 4 of 5 views mapped", output);
        Assert.Contains("Destination validation: 2 of 4 mapped views passed", output);

        output.Clear();
        Assert.Equal(MappingUpdate.Saved, DataQualityApplication.UpdateMappings(site,
            settings => settings.WithMappings("Sales", [TargetMapping.ForSuffix("_Import")], [])));
        var changed = ApplicationStatus.Read(site);
        Assert.Equal(BindingReportState.ReimportRequired, changed.BindingState);
        Assert.Empty(changed.BindingBySystem);
        await Status();
        Assert.Contains("Destination validation: pending import", output);
        Assert.DoesNotContain(output, line => line.Contains("mapped views passed"));
        Assert.Contains("Next: meta-data-quality import", output);
    }

    [Fact, Trait("Category", "Integration")]
    public void MappingCommandsPreserveOrderedExceptionsAndIgnoredColumnsThroughImport()
    {
        var site = Path.Combine(root, "DataQuality");
        var setup = Run("setup --database Extract --database Archive --database Staging --database Warehouse --reference Lookup " +
            "--target-view-suffix _TargetView --ignore-column UpdateAudit_ID --ignore-column Audit_ID");
        Assert.True(setup.ExitCode == 0, setup.Output);
        foreach (var command in new[]
        {
            "Archive --none",
            "Archive --copy-from Extract",
            "Staging --suffix _TargetView --replace-with _Current",
            @"Warehouse --pattern ^(dbo\.Dim.+)_TargetView$ --replacement $1 --pattern ^(.+)_TargetView$ --replacement ${1}_Current"
        })
        {
            var edit = Run($"mapping set --database {command}", site);
            Assert.True(edit.ExitCode == 0, edit.Output);
            Assert.Contains("meta-data-quality import", edit.Output);
        }

        var invalid = Run("mapping set --database Warehouse --pattern ^(.+)$", site);
        Assert.NotEqual(0, invalid.ExitCode);
        Assert.NotEqual(0, Run("mapping set --database Lookup --suffix _View", site).ExitCode);
        var settings = DataQualityApplication.LoadSettings(site);
        var systems = settings.Systems.ToDictionary(system => system.Key);
        var remove = new TargetMapping("^(.+)_TargetView$", "$1");
        var replace = new TargetMapping("^(.+)_TargetView$", "${1}_Current");
        Assert.Equal(remove, Assert.Single(systems["Extract"].TargetMappings));
        Assert.Equal(remove, Assert.Single(systems["Archive"].TargetMappings));
        Assert.Equal(replace, Assert.Single(systems["Staging"].TargetMappings));
        Assert.Empty(systems["Lookup"].TargetMappings);
        var warehouse = systems["Warehouse"];
        Assert.Equal(new[] { new TargetMapping(@"^(dbo\.Dim.+)_TargetView$", "$1"), replace }, warehouse.TargetMappings);
        foreach (var system in systems.Values.Where(s => s.ImportTransforms))
        {
            Assert.Equal(new[] { "UpdateAudit_ID", "Audit_ID" }, system.IgnoreTargetColumnsIfPresent);
            Assert.Contains("UpdateAudit_ID,Audit_ID", WorkspacePhases.BindingArguments(site, root, system));
        }
        var inputs = SqlModules.PrepareTransforms(warehouse, [
            new("View", "dbo.DimCustomer_TargetView", "a"), new("View", "dbo.FactSales_TargetView", "b"),
            new("View", "other.DimCustomer_TargetView", "c"), new("InlineTvf", "dbo.Fn_TargetView", "d")]);
        Assert.Equal(new[] { "dbo.DimCustomer", "dbo.FactSales_Current", "other.DimCustomer_Current", "" },
            inputs.Select(i => i.TargetName(false)));
        Assert.Equal("Warehouse.dbo.DimCustomer", inputs[0].TargetName(true));
        var list = Run("mapping list --database Warehouse", site);
        Assert.Contains(@"^(dbo\.Dim.+)_TargetView$", list.Output);
        Assert.Contains("UpdateAudit_ID, Audit_ID", list.Output);
        Assert.Contains("reimport required", Run("status", site).Output);
        Assert.Equal(0, Run("mapping set --database Warehouse --none", site).ExitCode);
        var cleared = DataQualityApplication.LoadSettings(site).Systems.Single(s => s.Key == "Warehouse");
        Assert.Empty(cleared.TargetMappings);
        Assert.Empty(cleared.IgnoreTargetColumnsIfPresent);
    }

    [Fact]
    public void GuidedSetupPreviewsEachConventionAndPersistsOnlyConfirmedMappings()
    {
        const string audit = "UpdateAudit_ID, Audit_ID";
        var answers = new Queue<string>([
            "1,2,3,4",
            "1", audit, "y",
            "1", "", "y",
            "s", "_TargetView", "_Current", audit, "y",
            "a", @"^(dbo\.Dim.+)_TargetView$", "$1", "^(.+)_TargetView$", "${1}_Current", "", audit, "y",
            "yes"]);
        var output = new List<string>();
        static DestinationCatalog Catalog(QualitySystem system) => system.Key switch
        {
            "Extract" => new(["dbo.Orders_TargetView", "dbo.Items_TargetView"], ["dbo.Orders", "dbo.Items"]),
            "Warehouse" => new(["dbo.DimCustomer_TargetView", "dbo.Sales_TargetView", "dbo.Absent_TargetView", "dbo.Helper"],
                ["dbo.DimCustomer", "dbo.Sales_Current"]),
            _ => new(["dbo.Orders_TargetView"], ["dbo.Orders"])
        };
        var plan = ApplicationSetup.Guided(["Extract", "Archive", "Staging", "Warehouse"], root,
            ApplicationSettings.Load(Template), Catalog, output.Add, answers.Dequeue);
        Assert.True(plan.HasValue);
        Assert.Empty(answers);
        Assert.Contains(output, line => line.Contains("Remove _TargetView (2 tables found)"));
        Assert.Contains(output, line => line.Contains("Same as Extract"));
        Assert.Contains("Views discovered: 4", output);
        Assert.Contains("Mapped views: 3", output);
        Assert.Contains("Destination tables found: 2", output);
        Assert.Contains("Destination tables missing: 1", output);
        Assert.Contains("Unmapped views: 1", output);
        Assert.Contains("  dbo.DimCustomer_TargetView -> dbo.DimCustomer", output);
        Assert.Contains("  dbo.Sales_TargetView -> dbo.Sales_Current", output);
        Assert.Contains("  dbo.Absent_TargetView -> dbo.Absent_Current (missing)", output);
        Assert.True(output.IndexOf("Unmapped views: 1") < output.IndexOf("Create this application? [Y/n]"));

        var workspace = Path.Combine(root, DataQualityApplication.Configuration);
        plan.Value.Settings.Save(Template, workspace);
        var saved = ApplicationSettings.Load(workspace);
        Assert.All(saved.Systems, system => Assert.Equal(new[] { "UpdateAudit_ID", "Audit_ID" }, system.IgnoreTargetColumnsIfPresent));
        Assert.Equal(new[]
        {
            new TargetMapping("^(.+)_TargetView$", "$1"), new TargetMapping("^(.+)_TargetView$", "$1"),
            new TargetMapping("^(.+)_TargetView$", "${1}_Current"),
            new TargetMapping(@"^(dbo\.Dim.+)_TargetView$", "$1"), new TargetMapping("^(.+)_TargetView$", "${1}_Current")
        }, saved.Systems.SelectMany(system => system.TargetMappings));
    }

    [Fact]
    public void GuidedSetupSelectsFromLocalNamesAndConfirmsWithoutTechnicalQuestions()
    {
        var site = Path.Combine(root, "Team's DQ");
        var answers = new Queue<string>(["", "0", "3,3", "1, 3", "n", "", root, site, "yes"]);
        var output = new List<string>();
        var plan = ApplicationSetup.Guided(["Sales Månad's", "Lookup, Inc.", "Warehouse"], null,
            ApplicationSettings.Load(Template), _ => new([], []), output.Add, answers.Dequeue);
        Assert.True(plan.HasValue);
        Assert.Empty(answers);
        Assert.Equal(site, plan.Value.Folder);
        Assert.Equal(new[] { "Sales Månad's", "Warehouse" }, plan.Value.Settings.Systems.Select(s => s.SystemName));
        Assert.All(plan.Value.Settings.Systems, system => Assert.Empty(system.TargetMappings));
        Assert.Contains(output, line => line.Contains("already selected"));
        Assert.Contains(output, line => line.Contains("already exists"));
        Assert.Contains(output, line => line.Contains("Sales Månad's, Warehouse"));
        Assert.DoesNotContain(output, line => line.Contains("variable") || line.Contains("key") || line.Contains("regex"));
        Assert.False(Directory.Exists(site));
    }

    [Theory]
    [InlineData("q")]
    [InlineData("n")]
    [InlineData(null)]
    public void GuidedSetupCanBeCancelledBeforeCreatingTheFolder(string? answer)
    {
        var site = Path.Combine(root, "Application");
        var answers = new Queue<string?>(["1", "", answer]);
        Assert.Null(ApplicationSetup.Guided(["Sales"], site, ApplicationSettings.Load(Template), _ => new([], []),
            _ => { }, answers.Dequeue));
        Assert.Empty(answers);
        Assert.False(Directory.Exists(site));
    }

    [Fact]
    public void GuidedSetupAsksOnceForTheEntireChain()
    {
        var answers = new Queue<string>(["1, 3, 4", "", "", "", "yes"]);
        var plan = ApplicationSetup.Guided(["Source", "Other", "Warehouse", "Reporting"], Path.Combine(root, "Site"),
            ApplicationSettings.Load(Template), _ => new([], []), _ => { }, answers.Dequeue);
        Assert.True(plan.HasValue);
        Assert.Equal(new[] { "Source", "Warehouse", "Reporting" }, plan.Value.Settings.Systems.Select(s => s.SystemName));
        Assert.Empty(answers);
    }

    [Theory, Trait("Category", "Integration")]
    [InlineData("--database Sales --reference sales")]
    [InlineData("--database Sales --database Warehouse --connection-env EXTERNAL")]
    [InlineData("--database MetaDQ")]
    [InlineData("--reference Sales")]
    public void InvalidSelectionsCreateNothing(string arguments)
    {
        var result = Run($"setup {arguments}");
        Assert.NotEqual(0, result.ExitCode);
        Assert.Empty(Directory.GetFileSystemEntries(root));
    }

    [Fact]
    public void DataQualityCliExposesOnlyDataQualityCommands()
    {
        var help = CliTestRunner.RunStandardCli("meta-data-quality", "help");
        Assert.Equal(0, help.ExitCode);
        Assert.DoesNotContain("setup-mesh", help.Output);
        Assert.DoesNotContain("import-snapshot", help.Output);
        Assert.Contains("from-transform-workspace", help.Output);
        foreach (var command in new[] { "setup", "setup-schedule", "mapping", "import", "generate", "deploy", "run", "nightly", "status", "configuration" })
            Assert.Contains(command, help.Output);
        Assert.DoesNotContain("MetaMesh", help.Output);
        Assert.DoesNotContain("phase", help.Output);
    }

    [Fact]
    public void DirectExecutionRequiresAnExplicitConnectionVariable()
    {
        var noStore = CliTestRunner.RunStandardCli("meta-data-quality", "run --parallelism 4");
        Assert.NotEqual(0, noStore.ExitCode);
        Assert.Contains("--connection-env", noStore.Output);
        var missing = "DQ_MISSING_" + Guid.NewGuid().ToString("N");
        var noValue = CliTestRunner.RunStandardCli("meta-data-quality", $"run --connection-env {missing}");
        Assert.NotEqual(0, noValue.ExitCode);
        Assert.Contains(missing, noValue.Output);
        var literal = CliTestRunner.RunStandardCli("meta-data-quality", "run --connection-env Server=example;Password=secret");
        Assert.NotEqual(0, literal.ExitCode);
        Assert.DoesNotContain("secret", literal.Output);
    }

    [Fact, Trait("Category", "Integration")]
    public async Task GenerateUsesEditedRulesWithoutReimportingDeployingOrRunning()
    {
        var site = Path.Combine(root, "Team checks");
        var setup = Run($"setup --application \"{site}\" --database Sales");
        Assert.True(setup.ExitCode == 0, setup.Output);

        // A saved schema and an empty transform import are sufficient for rule-only checks.
        var settings = DataQualityApplication.LoadSettings(site);
        File.WriteAllText(Path.Combine(site, "Sales-Views.txt"), "");
        SqlModules.Split(site, settings);
        await new ApplicationPhase(site, settings, _ => { }).ExecuteAsync("import-transforms", default);
        var schema = new MetaSchema.MetaSchemaModel { SystemList = [new() { Id = "db", Name = "Sales" }] };
        TypedWorkspaceModelMapper.Create(schema, MetaSchema.Core.MetaSchemaModels.CreateMetaSchemaModel(),
            new MetaSchema.MetaSchemaWorkspaceBinding(), Path.Combine(site, "SchemaWS", "Sales"), "xml");

        const string rule = "rule add missing-value --name Date --table Orders --column ";
        var pack = Path.Combine(site, "DataQualityViews-Sales.sql");
        Assert.Equal(0, Run(rule + "BookedAt", site).ExitCode);
        var first = Run("generate", site);
        Assert.True(first.ExitCode == 0, first.Output);
        Assert.Contains("[BookedAt]", File.ReadAllText(pack));

        Assert.Equal(0, Run(rule + "ShippedAt", site).ExitCode);
        var second = Run($"generate --application \"{site}\"");
        Assert.True(second.ExitCode == 0, second.Output);
        Assert.Contains($"meta-data-quality deploy --application '{site}'", second.Output);
        var sql = File.ReadAllText(pack);
        Assert.Contains("[ShippedAt]", sql);
        Assert.DoesNotContain("[BookedAt]", sql);
        var reports = Directory.GetDirectories(Path.Combine(site, "TestRuns")).Order(StringComparer.Ordinal);
        Assert.Equal(["import-transforms", "generate", "generate"], reports.Select(path => Path.GetFileName(path).Split('_', 2)[1]));
    }

    [Fact, Trait("Category", "Integration")]
    public async Task MeshKeepsImportReadOnlyAndDeploysBeforeTheNightlyRun()
    {
        var mesh = await TypedWorkspaceModelMapper.LoadStateAsync(Starter);
        foreach (var step in mesh.Instance.RecordsByEntity["OperationStep"])
        {
            var executable = step.Values["Executable"];
            Assert.True(executable is "meta-data-quality" or "meta-mesh");
            if (executable == "meta-data-quality")
                Assert.Equal(step.Values["Name"] switch
                {
                    "setup" => "setup --interactive",
                    "setup-schedule" => "help setup-schedule",
                    var name => $"phase --name {name}"
                }, step.Values["Arguments"]);
        }
        var operations = mesh.Instance.RecordsByEntity["Operation"].Select(r => r.Values["Name"]).ToArray();
        Assert.All(new[] { "setup", "setup-schedule", "inspect", "status" }, name => Assert.Contains(name, operations));
        CheckSteps("import", ["sync", "split", "import-transforms", "extract-schemas", "bind", "generate"]);
        CheckSteps("nightly", ["import", "deploy", "run"]);

        void CheckSteps(string operation, string[] expected)
        {
            Assert.Contains(operation, operations);
            var steps = mesh.Instance.RecordsByEntity["OperationStep"].Where(s => s.RelationshipIds["OperationId"] == $"operation:{operation}").ToList();
            string? previous = null;
            foreach (var name in expected)
            {
                var next = Assert.Single(steps, s => s.RelationshipIds.GetValueOrDefault("PreviousStepId") == previous);
                Assert.Contains(name, operations);
                Assert.Equal(name, next.Values["Name"]);
                Assert.Equal("meta-mesh", next.Values["Executable"]);
                Assert.Equal($"run --workspace \"{{mesh.workspace}}\" --operation {name}", next.Values["Arguments"]);
                previous = next.Id;
                steps.Remove(next);
            }
            Assert.Empty(steps);
        }
    }

    [Fact, Trait("Category", "Integration")]
    public void ScheduleSetupSupportsPreviewAndNeverPromptsInRedirectedHosts()
    {
        var site = Path.Combine(root, "Team's DQ & checks");
        var setup = Run($"setup --application \"{site}\" --database Sales");
        Assert.True(setup.ExitCode == 0, setup.Output);
        var guidance = CliTestRunner.RunMeshOperation(Path.Combine(site, DataQualityApplication.Mesh), "setup-schedule",
            pathPrefix: AppContext.BaseDirectory);
        Assert.True(guidance.ExitCode == 0, guidance.Output);
        Assert.Contains("meta-data-quality setup-schedule --at <HH:mm>", guidance.Output);
        var redirected = Run("setup-schedule", site);
        Assert.NotEqual(0, redirected.ExitCode);
        Assert.Contains("Next: meta-data-quality setup-schedule --at 02:00 --preview", redirected.Output);
        var preview = Run($"setup-schedule --application \"{site}\" --at 23:07 --preview");
        Assert.True(preview.ExitCode == 0, preview.Output);
        Assert.Equal(new[]
        {
            "Preview only. Would run daily at 23:07 local time.",
            "To turn it off, disable \"MetaDataQuality - Team's DQ & checks\" in Task Scheduler Library."
        }, preview.Output.TrimEnd().Split(Environment.NewLine));
        Assert.False(Directory.Exists(Path.Combine(site, "TestRuns")));
        var invalid = Run("setup-schedule --at 24:00 --preview", site);
        Assert.Equal(4, invalid.ExitCode);
        Assert.Contains("Use 24-hour local time in HH:mm format, for example 02:00.", invalid.Output);
        Assert.Contains("Next: meta-data-quality help setup-schedule", invalid.Output);
    }

    [Fact]
    public void DailyTaskUsesTheNextLocalTimeAndRunsTheInstalledCliDirectly()
    {
        var task = new ApplicationSchedule(@"C:\Team's DQ & checks", @"C:\Program Files\Meta\meta-data-quality.exe", new TimeOnly(1, 30));
        var file = Path.Combine(root, "schedule.xml");
        task.WriteDefinition(file, "S-1-5-21-1-2-3-1000", new DateTime(2026, 12, 31, 23, 0, 0));
        var definition = System.Xml.Linq.XDocument.Load(file);
        Assert.Equal("utf-16", definition.Declaration?.Encoding);
        System.Xml.Linq.XNamespace ns = "http://schemas.microsoft.com/windows/2004/02/mit/task";
        string Value(string name) => Assert.Single(definition.Descendants(ns + name)).Value;
        Assert.Equal("2027-01-01T01:30:00", Value("StartBoundary"));
        Assert.Equal("1", Value("DaysInterval"));
        Assert.Equal("IgnoreNew", Value("MultipleInstancesPolicy"));
        Assert.Equal("S4U", Value("LogonType"));
        Assert.Equal("S-1-5-21-1-2-3-1000", Value("UserId"));
        Assert.Equal("LeastPrivilege", Value("RunLevel"));
        Assert.Equal(task.Executable, Value("Command"));
        Assert.Equal("nightly --application \"C:\\Team's DQ & checks\"", Value("Arguments"));
    }

    [Fact, Trait("Category", "Integration")]
    public void SetupWithoutATerminalSuggestsTheUnattendedCommandAndCreatesNothing()
    {
        var result = Run("setup");
        Assert.NotEqual(0, result.ExitCode);
        Assert.Contains("setup --database", result.Output);
        Assert.Empty(Directory.GetFileSystemEntries(root));
    }

    [Fact, Trait("Category", "Integration")]
    public void EachSelectedDatabaseSuppliesItsSchemaAndCanGainTransformsWithoutNewSetup()
    {
        var setup = Run("setup --database Source --database Warehouse --database Reporting");
        Assert.True(setup.ExitCode == 0, setup.Output);
        var site = Path.Combine(root, "DataQuality");
        var settings = DataQualityApplication.LoadSettings(site);
        string[] names = ["Source", "Warehouse", "Reporting"];
        Assert.Equal(names, settings.Systems.Select(s => s.Key));
        foreach (var system in settings.Systems)
        {
            Assert.True(system.ImportTransforms && system.AllowEmptyTransforms && system.GenerateDataQuality);
            Assert.True(system.LocalWindowsAuthentication);
            Assert.Equal(names.Prepend(system.Key).Distinct(), system.SourceSystems);
        }
    }

    [Fact, Trait("Category", "Integration")]
    public void NamedDatabasesUseWindowsAuthenticationAndKeepReferenceDataOutOfCheckGeneration()
    {
        var setup = Run("setup --database \"Sales Månad's\" --database System1 --reference Tests");
        Assert.True(setup.ExitCode == 0, setup.Output);
        var site = Path.Combine(root, "DataQuality");
        var saved = DataQualityApplication.LoadSettings(site);
        Assert.Equal(new[] { "Sales Månad's", "System1", "Tests" }, saved.Systems.Select(s => s.ExpectedDatabase));
        Assert.All(saved.Systems, system =>
        {
            Assert.True(system.LocalWindowsAuthentication);
            Assert.Null(system.ConnectionEnv);
            Assert.Equal(system.ExpectedDatabase, system.SystemName);
        });
        var keys = saved.Systems.Select(s => s.Key).ToArray();
        Assert.Equal("System1", keys[1]);
        Assert.All(saved.Systems.Take(2), system =>
        {
            Assert.True(system.ImportTransforms && system.GenerateDataQuality);
            Assert.Equal(system.Key, system.SourceSystems[0]);
            Assert.Equal(keys.Order(), system.SourceSystems.Order());
        });
        Assert.False(saved.Systems[2].ImportTransforms);
        Assert.False(saved.Systems[2].GenerateDataQuality);
        var status = Run("status", site);
        Assert.True(status.ExitCode == 0, status.Output);
        var lines = status.Output.Split(Environment.NewLine);
        Assert.Single(lines, line => line.Contains("Windows authentication"));
        Assert.Contains("  Sales Månad's", lines);
        Assert.Contains("  System1", lines);
        Assert.Contains("  Tests (reference only)", lines);
    }

    [Theory]
    [InlineData("")]
    [InlineData("CREATE VIEW dbo.v AS SELECT 1 AS Id;")]
    public async Task StoreOperationsRequireAMonitoringPackEvenWithoutTransforms(string export)
    {
        var source = new QualitySystem("Source", "Source", "Source", null, "dbo", true, true, true, ["Source"], [], []);
        var settings = new ApplicationSettings(4, 1800, 120, [source]);
        var output = new List<string>();
        var phase = new ApplicationPhase(root, settings, output.Add);
        var raw = Path.Combine(root, "Source-Views.txt");
        File.WriteAllText(raw, export);
        SqlModules.Split(root, settings);
        foreach (var name in new[] { "verify-targets", "deploy", "run" })
        {
            var failure = await Assert.ThrowsAsync<InvalidOperationException>(() => phase.ExecuteAsync(name, default));
            Assert.Contains("Checks have not been generated for Source", failure.Message);
        }
    }

    [Fact, Trait("Category", "Integration")]
    public void SampleSetupAndBareRunUseLocalConfigurationThroughMesh()
    {
        var sample = Run($"setup --configuration \"{Template}\"");
        Assert.True(sample.ExitCode == 0, sample.Output);
        var defaults = ApplicationSettings.Load(Path.Combine(root, "DataQuality", DataQualityApplication.Configuration));
        var settings = defaults with { Systems = defaults.Systems.Select(s => s with { GenerateDataQuality = false }).ToList() };
        settings.Save(Template, Path.Combine(root, "Settings"));
        var site = Path.Combine(root, "Site");
        var setup = Run("setup --application Site --configuration Settings");
        Assert.True(setup.ExitCode == 0, setup.Output);
        var status = Run("status", site);
        Assert.True(status.ExitCode == 0, status.Output);
        Assert.Contains("SalesDb (import only)", status.Output);
        Assert.DoesNotContain("Windows authentication", status.Output);
        var configuration = Run("configuration", site);
        Assert.True(configuration.ExitCode == 0, configuration.Output);
        Assert.Contains("Sales (SalesDb)", configuration.Output);
        Assert.Contains("Sources: Sales, Reference", configuration.Output);
        Assert.Contains("No databases selected for checks.", status.Output);
        Assert.DoesNotContain("exit-code", status.Output);
        var run = Run("run", site);
        Assert.True(run.ExitCode == 0, run.Output);
        Assert.Contains("No databases selected for checks.", run.Output);
    }

    [Theory, Trait("Category", "Integration")]
    [InlineData("import")]
    [InlineData("nightly")]
    public void StopsAtFailedSyncAndAllowsManualSplit(string operation)
    {
        var site = Path.Combine(root, "Test application");
        var setup = Run($"setup --application \"{site}\" --database Sales --connection-env MESH_DQ_TEST_{Guid.NewGuid():N}");
        Assert.True(setup.ExitCode == 0, setup.Output);
        var mesh = Path.Combine(site, DataQualityApplication.Mesh);
        var failed = Run($"{operation} --application \"{site}\"");
        Assert.Equal(4, failed.ExitCode);
        Assert.Contains("[1/6]  Read SQL definitions", failed.Output);
        Assert.Single(failed.Output.Split('\n'), line => line.Trim() == "Failed step: sync");
        Assert.Contains("Report:", failed.Output);
        Assert.DoesNotContain("exit-code", failed.Output);
        Assert.EndsWith("_sync", Assert.Single(Directory.GetDirectories(Path.Combine(site, "TestRuns"))));
        var fixture = Path.Combine(CliTestRunner.FindRepositoryRoot(), "scripts", "DataQuality", "Tests", "sample-objects.sql");
        File.Copy(fixture, Path.Combine(site, "Sales-Views.txt"));
        var split = CliTestRunner.RunMeshOperation(mesh, "split", pathPrefix: AppContext.BaseDirectory);
        Assert.True(split.ExitCode == 0, split.Output);
        Assert.Single(Directory.GetFiles(Path.Combine(site, "Sales", "Views"), "*.sql"));
        Assert.Single(Directory.GetFiles(Path.Combine(site, "Sales", "Tvf"), "*.sql", SearchOption.AllDirectories),
            f => File.ReadAllText(f).Contains("fnInlineOrders"));
        Assert.True(File.Exists(Path.Combine(site, "Sales", "split-manifest.tsv")));
        var generated = Run("generate", site);
        Assert.NotEqual(0, generated.ExitCode);
        Assert.Contains("Run meta-data-quality import", generated.Output);
        Assert.False(File.Exists(Path.Combine(site, "DataQualityViews-Sales.sql")));
    }
}
