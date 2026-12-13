using System.Diagnostics;
using Meta.Integration;
using MetaBi.Tests.Common;
using MetaDataQuality.Cli.Application;

namespace MetaDataQuality.Tests;

public sealed class DataQualityMeshTests : IDisposable
{
    private static string Starter => Path.Combine(AppContext.BaseDirectory, "DataQuality", ApplicationSetup.Mesh);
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
        ApplicationPhase.ValidatePack(path, "Sales'2026");
        Assert.Throws<InvalidOperationException>(() => ApplicationPhase.ValidatePack(path, "AnotherSource"));
        foreach (var header in new[] { "CREATE SCHEMA [dq];", "/* MetaDQ central deployment v1 */" })
        {
            File.WriteAllLines(path, [header, declaration]);
            Assert.Throws<InvalidOperationException>(() => ApplicationPhase.ValidatePack(path, "Sales'2026"));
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
        var config = Path.Combine(site, ApplicationSetup.Configuration);
        var loaded = ApplicationSettings.Load(config);
        var system = Assert.Single(loaded.Systems);
        Assert.Equal("Sales Månad's", system.SystemName);
        Assert.Equal(system.SystemName, system.ExpectedDatabase);
        Assert.Equal(variable, system.ConnectionEnv);
        Assert.Equal(new TargetMapping("^(.+)_Load$", "$1"), Assert.Single(system.TargetMappings));
        Assert.Equal(new[] { ".gitignore", ApplicationSetup.Configuration, ApplicationSetup.Mesh },
            Directory.GetFileSystemEntries(site).Select(Path.GetFileName).Order(StringComparer.Ordinal));
        Assert.DoesNotContain(Directory.GetFiles(site, "*", SearchOption.AllDirectories),
            file => Path.GetExtension(file) is ".ps1" or ".cmd" or ".exe" or ".dll");
        Assert.Empty(Directory.GetFiles(Path.GetDirectoryName(Starter)!, "*.ps1", SearchOption.AllDirectories));

        var copy = Path.Combine(root, "Second site");
        var second = Run($"setup --application \"{copy}\" --configuration \"{config}\"");
        Assert.True(second.ExitCode == 0, second.Output);
        var source = Path.Combine(config, "instances", "DatabaseSystem.xml");
        var original = File.ReadAllBytes(source);
        Assert.Equal(original, File.ReadAllBytes(Path.Combine(copy, ApplicationSetup.Configuration, "instances", "DatabaseSystem.xml")));
        Assert.NotEqual(0, Run(args).ExitCode);
        Assert.Equal(original, File.ReadAllBytes(source));
        Assert.NotEqual(0, Run("setup --interactive").ExitCode); // No terminal in this host.
    }

    [Fact]
    public void GuidedSetupSelectsFromLocalNamesAndConfirmsWithoutTechnicalQuestions()
    {
        var site = Path.Combine(root, "Team's DQ");
        var answers = new Queue<string>(["", "0", "3,3", "1, 3", root, site, "yes"]);
        var output = new List<string>();
        var plan = ApplicationSetup.Guided(["Sales Månad's", "Lookup, Inc.", "Warehouse"], null, output.Add, answers.Dequeue);
        Assert.True(plan.HasValue);
        Assert.Empty(answers);
        Assert.Equal(site, plan.Value.Folder);
        Assert.Equal(new[] { "Sales Månad's", "Warehouse" }, plan.Value.Databases);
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
        var answers = new Queue<string?>(["1", answer]);
        Assert.Null(ApplicationSetup.Guided(["Sales"], site, _ => { }, answers.Dequeue));
        Assert.Empty(answers);
        Assert.False(Directory.Exists(site));
    }

    [Fact]
    public void GuidedSetupAsksOnceForTheEntireChain()
    {
        var answers = new Queue<string>(["1, 3, 4", "yes"]);
        var plan = ApplicationSetup.Guided(["Source", "Other", "Warehouse", "Reporting"], Path.Combine(root, "Site"),
            _ => { }, answers.Dequeue);
        Assert.True(plan.HasValue);
        Assert.Equal(new[] { "Source", "Warehouse", "Reporting" }, plan.Value.Databases);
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
        foreach (var command in new[] { "setup", "import", "deploy", "run", "status", "phase" })
            Assert.Contains(command, help.Output);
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
    public async Task MeshRunsTheCompiledPhasesInOrderAndKeepsWritesSeparate()
    {
        var mesh = await TypedWorkspaceModelMapper.LoadStateAsync(Starter);
        foreach (var step in mesh.Instance.RecordsByEntity["OperationStep"])
        {
            var executable = step.Values["Executable"];
            Assert.True(executable is "meta-data-quality" or "meta-mesh");
            if (executable == "meta-data-quality")
                Assert.Equal(step.Values["Name"] == "setup" ? "setup --interactive" : $"phase --name {step.Values["Name"]}", step.Values["Arguments"]);
        }
        var steps = mesh.Instance.RecordsByEntity["OperationStep"].Where(s => s.RelationshipIds["OperationId"] == "operation:import").ToList();
        string? previous = null;
        var names = new List<string>();
        while (steps.Count != 0)
        {
            var next = Assert.Single(steps, s => s.RelationshipIds.GetValueOrDefault("PreviousStepId") == previous);
            var name = next.Values["Name"];
            names.Add(name);
            Assert.Equal("meta-mesh", next.Values["Executable"]);
            Assert.Equal($"run --workspace \"{{mesh.workspace}}\" --operation {name}", next.Values["Arguments"]);
            previous = next.Id;
            steps.Remove(next);
        }
        Assert.Equal(new[] { "sync", "split", "import-transforms", "extract-schemas", "bind", "generate" }, names);
        var operations = mesh.Instance.RecordsByEntity["Operation"].Select(r => r.Values["Name"]).ToArray();
        Assert.All(names.Concat(["setup", "inspect", "deploy", "run", "status"]), name => Assert.Contains(name, operations));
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
        var settings = ApplicationSettings.Load(Path.Combine(site, ApplicationSetup.Configuration));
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
        var saved = ApplicationSettings.Load(Path.Combine(site, ApplicationSetup.Configuration));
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
        Assert.Contains("Windows authentication", status.Output);
    }

    [Fact]
    public async Task StoreOperationsSkipOnlyConfirmedSchemaOnlyDatabases()
    {
        var source = new QualitySystem("Source", "Source", "Source", null, "dbo", true, true, true, ["Source"], [], []);
        var settings = new ApplicationSettings(4, 1800, 120, [source]);
        var output = new List<string>();
        var phase = new ApplicationPhase(root, settings, output.Add);
        var raw = Path.Combine(root, "Source-Views.txt");
        File.WriteAllText(raw, "");
        SqlModules.Split(root, settings);
        foreach (var name in new[] { "verify-targets", "deploy", "run" })
            await phase.ExecuteAsync(name, default);
        Assert.Contains(output, line => line.Contains("Source contributes its schema only"));

        File.WriteAllText(raw, "CREATE VIEW dbo.v AS SELECT 1 AS Id;");
        SqlModules.Split(root, settings);
        foreach (var name in new[] { "verify-targets", "deploy", "run" })
        {
            var failure = await Assert.ThrowsAsync<InvalidOperationException>(() => phase.ExecuteAsync(name, default));
            Assert.Contains("Missing check pack for Source", failure.Message);
        }
    }

    [Fact, Trait("Category", "Integration")]
    public void SampleSetupAndBareRunUseLocalConfigurationThroughMesh()
    {
        var sample = Run($"setup --configuration \"{Template}\"");
        Assert.True(sample.ExitCode == 0, sample.Output);
        var defaults = ApplicationSettings.Load(Path.Combine(root, "DataQuality", ApplicationSetup.Configuration));
        var settings = defaults with { Systems = defaults.Systems.Select(s => s with { GenerateDataQuality = false }).ToList() };
        settings.Save(Template, Path.Combine(root, "Settings"));
        var site = Path.Combine(root, "Site");
        var setup = Run("setup --application Site --configuration Settings");
        Assert.True(setup.ExitCode == 0, setup.Output);
        var status = Run("status", site);
        Assert.True(status.ExitCode == 0, status.Output);
        Assert.Contains("Sales (SalesDb)", status.Output);
        Assert.Contains("sources: Sales, Reference", status.Output);
        Assert.Contains("No phase reports yet.", status.Output);
        Assert.DoesNotContain("exit-code", status.Output);
        var run = Run("run", site);
        Assert.True(run.ExitCode == 0, run.Output);
        Assert.Contains("No systems have GenerateDataQuality enabled.", run.Output);
    }

    [Fact, Trait("Category", "Integration")]
    public void ResumesAtSplitWithAManualExportAndStopsImportIfSyncFails()
    {
        var site = Path.Combine(root, "Application");
        var setup = Run($"setup --application Application --database Sales --connection-env MESH_DQ_TEST_{Guid.NewGuid():N}");
        Assert.True(setup.ExitCode == 0, setup.Output);
        var mesh = Path.Combine(site, ApplicationSetup.Mesh);
        var failed = Run("import", site);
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
        var generated = Run("phase --name generate", site);
        Assert.NotEqual(0, generated.ExitCode);
        Assert.Contains("Run import-transforms", generated.Output);
        Assert.False(File.Exists(Path.Combine(site, "DataQualityViews-Sales.sql")));
    }
}
