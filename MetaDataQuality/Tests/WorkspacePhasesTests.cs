using MetaDataQuality.Cli.Application;

namespace MetaDataQuality.Tests;

public sealed class WorkspacePhasesTests
{
    private static readonly QualitySystem Sales = new(
        "Sales", "Sales Warehouse", "Reporting", "SALES_SQL", "dw", true, false, true,
        ["Sales", "Reference", "Orders"],
        [new TargetMapping(@"^(dw\.Summary.+)_LoadView$", "$1"), new TargetMapping(@"^(.+)_LoadView$", "$1_Live")],
        ["LoadTime", "UpdatedBy"]);

    [Fact]
    public void ImportMapsViewsWithTheFirstMatchingRuleBeforeAddingTheCorpusPrefix()
    {
        var files = WorkspaceImport.Prepare(Sales,
        [
            new SqlModule("View", "dw.SummaryÅr_LoadView", "summary.sql"),
            new SqlModule("View", "dw.Customer_loadview", "customer.sql"),
            new SqlModule("View", "dw.Source", "source.sql"),
            new SqlModule("InlineTvf", "dw.Fn_LoadView", "fn.sql"),
            new SqlModule("ScalarFunction", "dw.Other_LoadView", "other.sql")
        ]);
        Assert.Equal(new[] { "dw.SummaryÅr", "dw.Customer_Live", "", "" }, files.Select(f => f.TargetName(false)));
        Assert.Equal(new[] { "Sales Warehouse.dw.SummaryÅr", "Sales Warehouse.dw.Customer_Live", "", "" },
            files.Select(f => f.TargetName(true)));

        var invalid = Sales with { TargetMappings = [new TargetMapping("^.*$", "")] };
        Assert.Throws<InvalidOperationException>(() => WorkspaceImport.Prepare(invalid, [files[0].Module]));
    }

    [Fact]
    public void BindingUsesAllConfiguredSchemasAndOnlyTheLocalTarget()
    {
        var root = Path.Combine(Path.GetTempPath(), "Team application");
        var reports = Path.Combine(root, "TestRuns", "bind");
        Assert.Equal(new[]
        {
            "bind", "--transform-workspace", Path.Combine(root, "TransformWS", "Sales"),
            "--source-schema", Path.Combine(root, "SchemaWS", "Sales"),
            "--source-schema", Path.Combine(root, "SchemaWS", "Reference"),
            "--source-schema", Path.Combine(root, "SchemaWS", "Orders"),
            "--target-schema", Path.Combine(root, "SchemaWS", "Sales"),
            "--execute-system", "Sales Warehouse", "--output-xml", Path.Combine(root, "BindingWS", "Sales"),
            "--ignore-target-columns-if-present", "LoadTime,UpdatedBy", "--allow-partial",
            "--partial-report", Path.Combine(reports, "binding-Sales-partial.tsv"), "--execute-system-default-schema-name", "dw"
        }, WorkspacePhases.BindingArguments(root, reports, Sales));
    }

    [Fact]
    public async Task MissingWorkspacesDoNotCountAsAnEmptyImport()
    {
        var root = Directory.CreateTempSubdirectory("quality-outputs-");
        try
        {
            var log = new List<string>();
            var settings = new ApplicationSettings(4, 1800, 120, [Sales with { SourceSystems = ["Sales"] }]);
            var tools = new ApplicationTools(root.FullName, root.FullName, log.Add);
            var prior = Path.Combine(root.FullName, "DataQualityViews-Sales.sql");
            File.WriteAllText(prior, "prior");
            var required = new WorkspacePhases(root.FullName, settings, tools);
            await Assert.ThrowsAsync<InvalidOperationException>(() => required.ExecuteAsync("generate", CancellationToken.None));
            Assert.Equal("prior", File.ReadAllText(prior));

            var optional = settings with { Systems = [settings.Systems[0] with { AllowEmptyTransforms = true }] };
            var phases = new WorkspacePhases(root.FullName, optional, tools);
            await Assert.ThrowsAsync<InvalidOperationException>(() => phases.ExecuteAsync("generate", default));
            Assert.Equal("prior", File.ReadAllText(prior));

            File.WriteAllText(Path.Combine(root.FullName, "Sales-Views.txt"), "CREATE VIEW dw.v AS SELECT 1 AS Id;");
            SqlModules.Split(root.FullName, optional);
            await Assert.ThrowsAsync<InvalidOperationException>(() => phases.ExecuteAsync("bind", default));
            var transform = Directory.CreateDirectory(Path.Combine(root.FullName, "TransformWS", "Sales"));
            File.WriteAllText(Path.Combine(transform.FullName, "workspace.meta"), "");
            var missing = await Assert.ThrowsAsync<InvalidOperationException>(() => phases.ExecuteAsync("generate", default));
            Assert.Contains("BindingWS", missing.Message);
            Assert.Equal("prior", File.ReadAllText(prior));
            await Assert.ThrowsAsync<InvalidOperationException>(() => phases.ExecuteAsync("inspect", default));
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }

    [Theory]
    [InlineData(null)]
    [InlineData("CREATE VIE dbo.broken AS SELECT 1;")]
    public async Task MissingOrUnrecognizedExportsCannotBeClassifiedAsSchemaOnly(string? export)
    {
        var root = Directory.CreateTempSubdirectory("quality-exports-");
        try
        {
            var system = Sales with { AllowEmptyTransforms = true, SourceSystems = ["Sales"] };
            if (export is not null)
                File.WriteAllText(Path.Combine(root.FullName, "Sales-Views.txt"), export);
            SqlModules.Split(root.FullName, new ApplicationSettings(4, 1800, 120, [system]));
            var importer = new WorkspaceImport(root.FullName, new ApplicationTools(root.FullName, root.FullName, _ => { }));
            await Assert.ThrowsAsync<InvalidOperationException>(() => importer.ImportAsync([system], default));
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("CREATE FUNCTION dw.f() RETURNS INT AS BEGIN RETURN 1; END")]
    public async Task EmptyOptionalImportsClearObsoleteOutputsAndStillRequireAMonitoringSchema(string export)
    {
        var root = Directory.CreateTempSubdirectory("quality-schema-only-");
        try
        {
            var settings = new ApplicationSettings(4, 1800, 120,
                [Sales with { AllowEmptyTransforms = true, SourceSystems = ["Sales"] }]);
            File.WriteAllText(Path.Combine(root.FullName, "Sales-Views.txt"), export);
            SqlModules.Split(root.FullName, settings);
            var folders = new[] { "TransformWS", "BindingWS", "DataQualityWS" };
            foreach (var folder in folders)
            {
                var previous = Directory.CreateDirectory(Path.Combine(root.FullName, folder, "Sales"));
                File.WriteAllText(Path.Combine(previous.FullName, "workspace.meta"), "prior");
            }
            var pack = Path.Combine(root.FullName, "DataQualityViews-Sales.sql");
            File.WriteAllText(pack, "prior");

            var messages = new List<string>();
            var phases = new WorkspacePhases(root.FullName, settings, new ApplicationTools(root.FullName, root.FullName, messages.Add));
            foreach (var phase in new[] { "import-transforms", "bind" })
                await phases.ExecuteAsync(phase, default);
            var failure = await Assert.ThrowsAsync<InvalidOperationException>(() => phases.ExecuteAsync("generate", default));
            Assert.Contains(Path.Combine("SchemaWS", "Sales"), failure.Message);
            Assert.Contains(messages, line => line.Contains("Sales Warehouse") && line.Contains("no views or inline table-valued functions"));
            await phases.ExecuteAsync("inspect", default);
            Assert.All(folders, folder => Assert.False(Directory.Exists(Path.Combine(root.FullName, folder))));
            Assert.False(File.Exists(pack));
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }

    [Fact]
    public void ImportReportKeepsRejectedFilesAndRequiresOneOutcomeForEveryInput()
    {
        var inputs = WorkspaceImport.Prepare(Sales,
        [
            new SqlModule("View", "dw.Missing", "missing.sql"),
            new SqlModule("InlineTvf", "dw.Valid", "valid.sql")
        ]);
        const string header = "Status\tIndex\tTotal\tPath\tTarget\tScriptName\tFailureKind\tErrorSummary\tLine\tColumn\tMessage";
        const string accepted = "Success\t2\t2\tvalid.sql\t\tdw.Valid\t\t\t\t\t";
        const string rejected = "Failure\t1\t2\tmissing.sql\t\t\tParseFailed\tUnexpected ö\t3\t5\tSee line 3";
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllLines(path, [header, accepted, rejected]);
            var result = WorkspaceImport.ReadReport(path, inputs).ToList();
            Assert.Same(inputs[1], Assert.Single(result, r => r.Success).File);
            Assert.Equal(new WorkspaceImport.ReportRow(inputs[0], false, "ParseFailed", "Unexpected ö", "3", "5"),
                Assert.Single(result, r => !r.Success));

            File.WriteAllLines(path, [header, accepted]);
            Assert.Throws<InvalidOperationException>(() => WorkspaceImport.ReadReport(path, inputs).ToList());
            File.WriteAllLines(path, [header, accepted, accepted]);
            Assert.Throws<InvalidOperationException>(() => WorkspaceImport.ReadReport(path, inputs).ToList());
        }
        finally
        {
            File.Delete(path);
        }
    }
}
