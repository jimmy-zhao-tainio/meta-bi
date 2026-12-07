using System.Diagnostics;
using Meta.Integration;
using MetaBi.Tests.Common;

namespace MetaDataQuality.Tests;

public sealed class DataQualityMeshTests
{
    private static string Toolkit => Path.Combine(CliTestRunner.FindRepositoryRoot(), "scripts", "DataQuality");
    private static string Starter => Path.Combine(Toolkit, "DataQuality.MetaMesh");

    [Fact, Trait("Category", "Integration")]
    public async Task SetupShowsEachPromptBeforeWaitingForItsAnswer()
    {
        var root = Directory.CreateTempSubdirectory("meta-dq-prompts-");
        var site = Path.Combine(root.FullName, "Team DQ application");
        var start = new ProcessStartInfo("meta-mesh")
        {
            WorkingDirectory = Toolkit,
            UseShellExecute = false,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
        };
        start.Environment["PATH"] = Toolkit + Path.PathSeparator + start.Environment["PATH"];
        foreach (var argument in new[] { "run", "--workspace", Starter, "--operation", "setup", "--verbose" })
            start.ArgumentList.Add(argument);
        using var process = Process.Start(start)!;
        var errors = process.StandardError.ReadToEndAsync();
        try
        {
            async Task Answer(string prompt, string value)
            {
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
                while (await process.StandardOutput.ReadLineAsync(timeout.Token) is { } line)
                {
                    if (!line.StartsWith(prompt, StringComparison.Ordinal)) continue;
                    await process.StandardInput.WriteLineAsync(value);
                    return;
                }
                Assert.Fail($"Setup exited before displaying '{prompt}'.");
            }

            await Answer("New data-quality application folder (full path)", site);
            await Answer("Existing data-quality-settings.ps1 to reuse", Path.Combine(Toolkit, "data-quality-settings.example.ps1"));
            process.StandardInput.Close();
            await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(30));
            Assert.True(process.ExitCode == 0, await errors);
            Assert.True(File.Exists(Path.Combine(site, "data-quality-settings.ps1")));
            Assert.False(File.Exists(Path.Combine(site, "0-data-quality-common.ps1")));
            Assert.False(File.Exists(Path.Combine(site, "DataQuality.MetaMesh", "setup.ps1")));
        }
        finally
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
                await process.WaitForExitAsync();
            }
            root.Delete(recursive: true);
        }
    }

    [Fact]
    public void DataQualityCliExposesOnlyDataQualityCommands()
    {
        var help = CliTestRunner.RunStandardCli("meta-data-quality", "help");
        Assert.Equal(0, help.ExitCode);
        Assert.DoesNotContain("setup-mesh", help.Output);
        Assert.DoesNotContain("import-snapshot", help.Output);
        Assert.Contains("from-transform-workspace", help.Output);
    }

    [Fact, Trait("Category", "Integration")]
    public async Task MeshRunsTheExistingProbePhasesInOrderAndKeepsWritesSeparate()
    {
        var mesh = await TypedWorkspaceModelMapper.LoadStateAsync(Starter);
        var steps = mesh.Instance.RecordsByEntity["OperationStep"].Where(s => s.RelationshipIds["OperationId"] == "operation:import").ToList();
        string? previous = null;
        var names = new List<string>();
        while (steps.Count != 0)
        {
            var next = Assert.Single(steps, s => s.RelationshipIds.GetValueOrDefault("PreviousStepId") == previous);
            var name = next.Values["Name"];
            names.Add(name);
            Assert.Equal("meta-mesh", next.Values["Executable"]);
            Assert.Contains($"--operation {name} --verbose", next.Values["Arguments"]);
            previous = next.Id;
            steps.Remove(next);
        }
        Assert.Equal(new[] { "sync", "split", "import-transforms", "extract-schemas", "bind", "generate" }, names);
        var operations = mesh.Instance.RecordsByEntity["Operation"].Select(r => r.Values["Name"]).ToArray();
        Assert.All(names.Concat(["setup", "inspect", "deploy", "run", "status"]), name => Assert.Contains(name, operations));
    }

    [Fact, Trait("Category", "Integration")]
    public void GuidedSetupCreatesAPortableSiteWithTheSelectedSourcesAndMappingRules()
    {
        var root = Directory.CreateTempSubdirectory("meta-dq-site-").FullName;
        try
        {
            var site = Path.Combine(root, "Team DQ application");
            var setup = Setup(Starter, [site, "", "Sales Månad's", "Sales", "TEST_SALES", "Reference", "", "TEST_REFERENCE", "reference",
                "", "warehouse", "Reference", "custom", @"^(dbo\.Summary.+)_LoadView$", "$1", @"^(.+)_LoadView$", "1_Live", ""]);
            Assert.True(setup.ExitCode == 0, setup.Output);
            var settingsPath = Path.Combine(site, "data-quality-settings.ps1");
            var settings = File.ReadAllText(settingsPath);
            Assert.Contains("SystemName = 'Sales Månad''s'", settings);
            Assert.Contains("ConnectionEnv = 'TEST_SALES'", settings);
            Assert.Contains("ExpectedDatabase = 'Sales Månad''s'", settings);
            Assert.Contains("SourceSystems = @('Reference')", settings);
            Assert.Contains(@"Pattern = '^(dbo\.Summary.+)_LoadView$'; Replacement = '$1'", settings);
            Assert.Contains("Replacement = '1_Live'", settings);
            Assert.Contains("ImportTransforms = $false", settings);
            var mesh = Path.Combine(site, "DataQuality.MetaMesh");
            var status = RunMesh(mesh, "status");
            Assert.True(status.ExitCode == 0, status.Output);
            Assert.Contains("sources: Sales, Reference", status.Output);
            Assert.Contains("No phase reports yet.", status.Output);
            var copy = Path.Combine(root, "Second site");
            var second = Setup(mesh, [copy, settingsPath]);
            Assert.True(second.ExitCode == 0, second.Output);
            Assert.Equal(File.ReadAllBytes(settingsPath), File.ReadAllBytes(Path.Combine(copy, "data-quality-settings.ps1")));
            var duplicate = Setup(mesh, [copy]);
            Assert.NotEqual(0, duplicate.ExitCode);
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact, Trait("Category", "Integration")]
    public void ResumesAtSplitWithAManualExportAndStopsImportIfSyncFails()
    {
        var root = Directory.CreateTempSubdirectory("meta-dq-phases-").FullName;
        try
        {
            var site = Path.Combine(root, "Application");
            var setup = Setup(Starter, [site, "", "Sales", "", "MESH_DQ_TEST_" + Guid.NewGuid().ToString("N"), "", "", "none"]);
            Assert.True(setup.ExitCode == 0, setup.Output);
            var mesh = Path.Combine(site, "DataQuality.MetaMesh");
            var failed = RunMesh(mesh, "import");
            Assert.NotEqual(0, failed.ExitCode);
            Assert.False(Directory.Exists(Path.Combine(site, "TestRuns")));
            File.Copy(Path.Combine(Toolkit, "Tests", "sample-objects.sql"), Path.Combine(site, "Sales-Views.txt"));
            var split = RunMesh(mesh, "split");
            Assert.True(split.ExitCode == 0, split.Output);
            Assert.Single(Directory.GetFiles(Path.Combine(site, "Sales", "Views"), "*.sql"));
            Assert.Single(Directory.GetFiles(Path.Combine(site, "Sales", "Tvf"), "*.sql", SearchOption.AllDirectories),
                f => File.ReadAllText(f).Contains("fnInlineOrders"));
            Assert.True(File.Exists(Path.Combine(site, "Sales", "split-manifest.tsv")));
            Assert.NotEqual(0, RunMesh(mesh, "generate").ExitCode);
            Assert.False(File.Exists(Path.Combine(site, "DataQualityViews-Sales.sql")));
        }
        finally { Directory.Delete(root, true); }
    }

    private static (int ExitCode, string Output) RunMesh(string mesh, string operation, string? input = null) =>
        CliTestRunner.RunMeshOperation(mesh, operation, input, pathPrefix: Toolkit);

    private static (int ExitCode, string Output) Setup(string mesh, string[] answers) =>
        RunMesh(mesh, "setup", string.Join(Environment.NewLine, answers) + Environment.NewLine);
}
