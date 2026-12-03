using Meta.Integration;
using MetaBi.Tests.Common;

namespace MetaDataQuality.Tests;

public sealed class ProbeMeshTests
{
    [Fact]
    public async Task SetupSavesDatabaseScopesAndOrderedRulesAsRunnableMeshSteps()
    {
        var root = Directory.CreateTempSubdirectory("meta-dq-setup-").FullName;
        try
        {
            var site = Path.Combine(root, "Team probe");
            string[] answers = [site, "Sales Månad", "SALES_CONNECTION", "load", "warehouse",
                "Reference", "REFERENCE_CONNECTION", "", "custom",
                "load.Summary{name}", "warehouse.{name}", "load.{name}", "warehouse.{name}_Live", ""];
            var result = Setup(answers);
            Assert.True(result.ExitCode == 0, result.Output);
            var siteState = await TypedWorkspaceModelMapper.LoadStateAsync(site);
            Assert.Equal(new[] { "import", "run", "setup" }, siteState.Instance.RecordsByEntity["Operation"]
                .Select(r => r.Values["Name"]).Order(StringComparer.Ordinal));
            var recipe = await TypedWorkspaceModelMapper.LoadStateAsync(Path.Combine(site, "ViewProbe.Run.MetaMesh"));
            var steps = recipe.Instance.RecordsByEntity["OperationStep"].ToDictionary(r => r.Id);
            var collect = steps.Values.Where(r => r.RelationshipIds["OperationId"] == "operation:collect").ToArray();
            var sequence = new List<string>();
            string? previous = null;
            while (sequence.Count < collect.Length)
            {
                var next = Assert.Single(collect, r => r.RelationshipIds.GetValueOrDefault("PreviousStepId") == previous);
                sequence.Add(next.Values["Name"]);
                previous = next.Id;
            }
            Assert.Equal(new[] { "verify-database-1", "extract-schema-1", "verify-database-2", "extract-schema-2", "extract-views",
                "convert-views", "map-targets-1", "map-targets-2", "bind", "discover", "promote", "generate-sql" }, sequence);
            string Args(string name) => steps["operation:collect:" + name].Values["Arguments"];
            Assert.Contains("--system \"Sales Månad\" --connection-env {env:SALES_CONNECTION}", Args("extract-schema-1"));
            Assert.Contains("--system \"Reference\" --connection-env {env:REFERENCE_CONNECTION}", Args("extract-schema-2"));
            Assert.Contains("--include-views --schema \"load\"", Args("extract-views"));
            Assert.Contains("--source-pattern \"load.Summary{name}\" --target-pattern \"warehouse.{name}\"", Args("map-targets-1"));
            Assert.Contains("--source-pattern \"load.{name}\" --target-pattern \"warehouse.{name}_Live\"", Args("map-targets-2"));
            Assert.Contains("--only-missing", Args("map-targets-2"));
            Assert.Contains("--source-schema Schema-1 --source-schema Schema-2 --target-schema Schema-1", Args("bind"));
            Assert.Contains("--execute-system-default-schema-name \"warehouse\"", Args("bind"));
            Assert.NotEqual(0, Setup([site]).ExitCode);
            Assert.True(File.Exists(Path.Combine(site, "workspace.meta")));
        }
        finally { Directory.Delete(root, true); }
    }

    [Theory]
    [InlineData("bad{env:NAME}", "dbo.{name}", "reserved Mesh")]
    [InlineData("Sales", "dbo.{typo}", "did not capture")]
    public void InvalidSetupNeverLeavesAConfiguredDirectory(string database, string target, string expectedMessage)
    {
        var root = Directory.CreateTempSubdirectory("meta-dq-invalid-").FullName;
        try
        {
            var destination = Path.Combine(root, "Probe");
            var result = Setup([destination, database, "", "", "", "", "custom", "dbo.{name}", target, ""]);
            Assert.NotEqual(0, result.ExitCode);
            Assert.Contains(expectedMessage, result.Output);
            Assert.Empty(Directory.GetFileSystemEntries(root));
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact, Trait("Category", "Integration")]
    public async Task ReopeningASnapshotResolvesRecordedAbsoluteInputsEvenAfterAFailedImport()
    {
        var root = Directory.CreateTempSubdirectory("meta-dq-capture-").FullName;
        try
        {
            var site = Path.Combine(root, "View probe");
            var setup = Setup([site, "Sales", "", "", "", "", "none"]);
            Assert.True(setup.ExitCode == 0, setup.Output);
            var path = Path.Combine(site, "ViewProbe.Run.MetaMesh");
            var recipe = await TypedWorkspaceModelMapper.LoadStateAsync(path);
            var steps = recipe.Instance.RecordsByEntity["OperationStep"];
            // Write a real Meta workspace whose saved path has the same lifetime requirement as BindingAnalysis.
            var first = steps.Single(s => s.RelationshipIds["OperationId"] == "operation:collect" && !s.RelationshipIds.ContainsKey("PreviousStepId"));
            steps.RemoveAll(s => s.RelationshipIds["OperationId"] == "operation:collect" && s != first);
            first.Values["Executable"] = "meta-mesh";
            first.Values["Arguments"] = "create --xml Evidence --name Evidence --root \"{mesh.root}\"";
            await WorkspaceSurface.CreateAsync(recipe, path, "xml");

            var captured = CliTestRunner.RunStandardCli("meta-data-quality", "import-snapshot", workingDirectory: site);
            Assert.True(captured.ExitCode == 0, captured.Output);
            var snapshots = Path.Combine(site, "Snapshots");
            var saved = Assert.Single(Directory.GetDirectories(snapshots));
            var evidence = await TypedWorkspaceModelMapper.LoadStateAsync(Path.Combine(saved, "Evidence"));
            var recordedRoot = Assert.Single(evidence.Instance.RecordsByEntity["Mesh"]).Values["RootPath"];
            Assert.Equal(saved, Path.TrimEndingDirectorySeparator(Path.GetFullPath(recordedRoot)));
            var completedMesh = Path.Combine(saved, "Probe.MetaMesh");
            Assert.True(File.Exists(Path.Combine(completedMesh, "workspace.meta")));

            first.Values["Arguments"] = "invalid-probe-operation";
            await WorkspaceSurface.CreateAsync(recipe, path, "xml");
            var failed = CliTestRunner.RunStandardCli("meta-data-quality", "import-snapshot", workingDirectory: site);
            Assert.NotEqual(0, failed.ExitCode);
            Assert.Contains("Partial evidence", failed.Output);
            Assert.Single(Directory.GetDirectories(snapshots, "Collecting.MetaMesh", SearchOption.AllDirectories));
            Assert.Equal(completedMesh, Assert.Single(Directory.GetDirectories(snapshots, "Probe.MetaMesh", SearchOption.AllDirectories)));
            Assert.True(File.Exists(Path.Combine(recordedRoot, "Evidence", "workspace.meta")));
        }
        finally { Directory.Delete(root, true); }
    }

    private static (int ExitCode, string Output) Setup(string[] lines) =>
        CliTestRunner.RunStandardCli("meta-data-quality", "setup-mesh",
            standardInput: string.Join(Environment.NewLine, lines) + Environment.NewLine);
}
