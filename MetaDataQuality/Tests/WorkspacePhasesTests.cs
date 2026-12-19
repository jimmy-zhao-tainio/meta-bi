using Meta.Integration;
using MetaBi.Tests.Common;
using MetaDataQuality.Cli.Application;
using MetaDataQuality.Core.Application;
using MetaDataQuality.Core.Rules;
using MetaSchema;
using MetaSchema.Core;
using MetaTransform.Binding;
using MetaTransformScript.Sql;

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
        var files = SqlModules.PrepareTransforms(Sales,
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
        Assert.Throws<InvalidOperationException>(() => SqlModules.PrepareTransforms(invalid, [files[0].Module]));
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

            var binding = Directory.CreateDirectory(Path.Combine(root.FullName, "BindingWS", "Sales"));
            var previous = Path.Combine(binding.FullName, "workspace.meta");
            File.WriteAllText(previous, "prior");
            var failure = await Assert.ThrowsAsync<InvalidOperationException>(() => phases.ExecuteAsync("bind", default));
            Assert.Contains(Path.Combine("SchemaWS", "Sales"), failure.Message);
            Assert.Equal("prior", File.ReadAllText(previous));
            Assert.Null(tools.LastLogFile);
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }

    [Fact, Trait("Category", "Integration")]
    public async Task GenerateAndInspectKeepTheBoundChecksAndReportStaleInputs()
    {
        var root = Directory.CreateTempSubdirectory("quality-join-");
        try
        {
            string Workspace(string folder) => Path.Combine(root.FullName, folder, Sales.Key);
            var schemaPath = Workspace("SchemaWS");
            var scripts = Workspace("TransformWS");
            var binding = Workspace("BindingWS");
            var quality = Workspace("DataQualityWS");
            var source = new MetaSchema.System { Id = "db", Name = Sales.SystemName };
            var dw = new Schema { Id = "schema", System = source, Name = "dw" };
            var schema = new MetaSchemaModel { SystemList = [source], SchemaList = [dw] };
            foreach (var name in new[] { "Orders", "Accounts", "Destination" })
            {
                var table = new SchemaObject { Id = name, Name = name, Schema = dw };
                schema.SchemaObjectList.Add(table);
                schema.TableList.Add(new Table { Id = name, SchemaObject = table });
                schema.FieldList.Add(new Field { Id = name + ".AccountId", SchemaObject = table,
                    Name = "AccountId", Ordinal = "1", MetaDataTypeId = "sqlserver:type:int", IsNullable = "false" });
            }
            TypedWorkspaceModelMapper.Create(schema, MetaSchemaModels.CreateMetaSchemaModel(),
                new MetaSchemaWorkspaceBinding(), schemaPath, "xml");
            var importer = new MetaTransformScriptSqlService();
            await importer.ImportFromSqlCodeToXmlWorkspaceAsync(
                "SELECT o.AccountId FROM dw.Orders o LEFT JOIN dw.Accounts a ON o.AccountId = a.AccountId",
                "dw.Destination", scripts, "dw.OrderAccounts");
            var bound = new TransformBindingWorkspaceService().BindValidatedToXmlWorkspace(
                scripts, [schemaPath], schemaPath, Sales.SystemName, Sales.DefaultSchema, binding);

            var messages = new List<string>();
            var tools = new ApplicationTools(root.FullName, root.FullName, messages.Add);
            var settings = new ApplicationSettings(4, 1800, 120, [Sales with { SourceSystems = ["Sales"] }]);
            var phases = new WorkspacePhases(root.FullName, settings, tools);
            await phases.ExecuteAsync("generate", default);
            Assert.Contains("3 discovered checks", messages);
            Assert.DoesNotContain("Checks ready for SQL: 3", messages);
            Assert.Contains("Checks ready for SQL: 3", File.ReadAllLines(Path.Combine(root.FullName, "002-meta-data-quality.log")));
            var saved = TypedWorkspaceModelMapper.Load(quality, new MetaDataQualityWorkspaceBinding());
            var evidence = Assert.Single(saved.BindingAssessmentSourceList);
            Assert.Equal(Path.GetRelativePath(quality, binding), evidence.Workspace);
            Assert.Equal(Assert.Single(bound.Model.BindingAnalysisList).Id, evidence.BindingAnalysisId);
            var pack = Path.Combine(root.FullName, "DataQualityViews-Sales.sql");
            var sql = File.ReadAllText(pack);
            Assert.Equal(3, saved.DataQualityCandidateList.Count);
            Assert.All(saved.DataQualityCandidateList, check => Assert.Contains(check.Id, sql));

            var other = Workspace("Direct");
            var created = CliTestRunner.RunStandardCli("meta-data-quality",
                $"from-transform-workspace --transform-workspace \"{scripts}\" --binding-workspace \"{binding}\" --output-xml \"{other}\"");
            Assert.True(created.ExitCode == 0, created.Output);
            static string[] Files(string path) => Directory.GetFiles(path, "*", SearchOption.AllDirectories)
                .Select(file => Path.GetRelativePath(path, file)).Order(StringComparer.Ordinal).ToArray();
            Assert.Equal(Files(other), Files(quality));
            foreach (var file in Files(other))
                Assert.Equal(File.ReadAllBytes(Path.Combine(other, file)), File.ReadAllBytes(Path.Combine(quality, file)));

            var direct = CliTestRunner.RunStandardCli("meta-data-quality", $"inspect --workspace \"{quality}\" --show-cases");
            Assert.True(direct.ExitCode == 0, direct.Output);
            messages.Clear();
            await phases.ExecuteAsync("inspect", default);
            Assert.Contains("Transforms assessed: 1 (validated: 1)", messages);
            Assert.Contains("Relationship Cases:", messages);
            Assert.Equal(direct.Output, File.ReadAllText(tools.LastLogFile!));

            await importer.AddSqlCodeToWorkspaceAsync("SELECT 1 AS AccountId", "dw.Destination", scripts, "dw.Later");
            messages.Clear();
            var failure = await Assert.ThrowsAsync<InvalidOperationException>(() => phases.ExecuteAsync("generate", default));
            Assert.Contains(Sales.Key, failure.Message);
            const string diagnostic = "different transform workspace or revision";
            Assert.Contains(messages, line => line.Contains(diagnostic));
            Assert.Contains(diagnostic, File.ReadAllText(tools.LastLogFile!));
            Assert.False(File.Exists(pack));
        }
        finally { root.Delete(recursive: true); }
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

    [Theory, Trait("Category", "Integration")]
    [InlineData("")]
    [InlineData("CREATE FUNCTION dw.f() RETURNS INT AS BEGIN RETURN 1; END")]
    public async Task EmptyOptionalImportsClearTransformsAndBindingsButKeepChecksUntilSchemaIsAvailable(string export)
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
            Assert.False(Directory.Exists(Path.Combine(root.FullName, "TransformWS")));
            Assert.False(Directory.Exists(Path.Combine(root.FullName, "BindingWS")));
            Assert.Equal("prior", File.ReadAllText(Path.Combine(root.FullName, "DataQualityWS", "Sales", "workspace.meta")));
            Assert.Equal("prior", File.ReadAllText(pack));

            var schema = new MetaSchemaModel { SystemList = [new() { Id = "db", Name = Sales.SystemName }] };
            TypedWorkspaceModelMapper.Create(schema, MetaSchemaModels.CreateMetaSchemaModel(),
                new MetaSchemaWorkspaceBinding(), Path.Combine(root.FullName, "SchemaWS", Sales.Key), "xml");
            await phases.ExecuteAsync("generate", default);
            await phases.ExecuteAsync("inspect", default);
            Assert.False(Directory.Exists(Path.Combine(root.FullName, "DataQualityWS")));
            Assert.Contains("Reporting", File.ReadAllText(pack));
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }

    [Theory]
    [InlineData("missing.sql")]
    [InlineData("Rules")]
    public async Task InvalidRulesInSecondDatabaseKeepAllPriorChecksAndPacks(string invalidInput)
    {
        var root = Directory.CreateTempSubdirectory("quality-validate-");
        try
        {
            QualitySystem Source(string key) => Sales with
            {
                Key = key, SystemName = key, ExpectedDatabase = key, SourceSystems = [key], AllowEmptyTransforms = true
            };
            var settings = new ApplicationSettings(4, 1800, 120, [Source("Sales"), Source("Orders")]);
            var targets = settings.Systems.Select(s => new ApplicationWorkspaces(root.FullName, s)).ToArray();
            foreach (var target in targets)
            {
                var name = target.Database.Key;
                File.WriteAllText(Path.Combine(root.FullName, $"{name}-Views.txt"), "");
                var schema = new MetaSchemaModel { SystemList = [new() { Id = "db", Name = name }] };
                TypedWorkspaceModelMapper.Create(schema, MetaSchemaModels.CreateMetaSchemaModel(),
                    new MetaSchemaWorkspaceBinding(), target.Schema, "xml");
                Directory.CreateDirectory(target.Checks);
                File.WriteAllText(Path.Combine(target.Checks, "workspace.meta"), name);
                File.WriteAllText(target.DeploymentSql, $"prior {name}");
            }
            SqlModules.Split(root.FullName, settings);
            if (invalidInput == "Rules")
            {
                Directory.CreateDirectory(Path.Combine(root.FullName, "Rules"));
                File.WriteAllText(targets[1].Rules, "not a workspace");
            }
            else
            {
                new RuleSet("Orders", [new ViolationQuery("bad", "Missing query", invalidInput)])
                    .Save(targets[1].Rules, Path.Combine(AppContext.BaseDirectory, "DataQuality", "MetaDataQualityRule"));
            }
            var tools = new ApplicationTools(root.FullName, root.FullName, _ => { });
            var phases = new WorkspacePhases(root.FullName, settings, tools);

            var failure = await Assert.ThrowsAsync<InvalidOperationException>(() => phases.ExecuteAsync("generate", default));
            Assert.Contains(invalidInput, failure.Message);
            Assert.Null(tools.LastLogFile);
            foreach (var target in targets)
            {
                Assert.Equal(target.Database.Key, File.ReadAllText(Path.Combine(target.Checks, "workspace.meta")));
                Assert.Equal($"prior {target.Database.Key}", File.ReadAllText(target.DeploymentSql));
            }
        }
        finally { root.Delete(recursive: true); }
    }

    [Fact]
    public void ImportReportKeepsRejectedFilesAndRequiresOneOutcomeForEveryInput()
    {
        var inputs = SqlModules.PrepareTransforms(Sales,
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
