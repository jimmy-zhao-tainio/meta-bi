using Meta.Integration;
using MetaDataQuality.Core;
using MetaLineage.Transform;
using MetaOrchestration.Core;
using MetaSchema;
using MetaSchema.Core;
using MetaTransform.Binding;
using MetaTransformScript;

namespace MetaBi.TransformSurfaceContracts.Tests;

public sealed class InsertSelectWitnessTests
{
    [Fact]
    public async Task ParenthesizedJoin_PreservesBoundOccurrencesAcrossDiscoveryAndLineage()
    {
        using var workspace = new ContractWorkspace();
        await workspace.ImportTransformScriptsAsync(new TransformScriptSeed("load-keys", """
            INSERT INTO dbo.KeysFound (Id)
            SELECT a.Id FROM (dbo.Accounts a INNER JOIN dbo.Orders o ON (a.Id = o.Id))
            WHERE a.Id > 0;
            """));
        var schema = MetaSchemaModel.CreateEmpty();
        var system = new MetaSchema.System { Id = "db", Name = "Sales" };
        var dbo = new Schema { Id = "dbo", Name = "dbo", System = system };
        schema.SystemList.Add(system);
        schema.SchemaList.Add(dbo);
        foreach (var name in new[] { "Accounts", "Orders", "KeysFound" })
        {
            var table = new SchemaObject { Id = name, Name = name, Schema = dbo };
            schema.SchemaObjectList.Add(table);
            schema.TableList.Add(new Table { Id = name, SchemaObject = table });
            schema.FieldList.Add(new Field { Id = name + ".Id", Name = "Id", SchemaObject = table,
                Ordinal = "1", MetaDataTypeId = "sqlserver:type:int", IsNullable = "false" });
        }
        TypedWorkspaceModelMapper.Create(schema, MetaSchemaModels.CreateMetaSchemaModel(),
            new MetaSchemaWorkspaceBinding(), workspace.SchemaWorkspacePath, "xml");
        var binding = new TransformBindingWorkspaceService().BindValidatedToXmlWorkspace(
            workspace.TransformWorkspacePath, [workspace.SchemaWorkspacePath], workspace.SchemaWorkspacePath,
            system.Name, dbo.Name, workspace.BindingWorkspacePath);
        ContractAssertions.AssertBoundWithoutErrors(binding);

        var sources = binding.Model.TableSourceList.ToDictionary(s => s.MetaTransformScriptTableReferenceId);
        var quality = new MetaDataQualityCandidateDiscoveryService().DiscoverFromTransformWorkspace(
            workspace.TransformWorkspacePath, workspace.BindingWorkspacePath).Model;
        var join = Assert.Single(quality.JoinPatternOccurrenceList);
        Assert.NotNull(join.FirstTableReferenceId);
        Assert.NotNull(join.SecondTableReferenceId);
        Assert.Equal("a", sources[join.FirstTableReferenceId].ExposedName);
        Assert.Equal("o", sources[join.SecondTableReferenceId].ExposedName);
        Assert.Equal("a.Id > 0", Assert.Single(quality.FilterPredicateObservationList).PredicateDisplay);

        var lineage = await LineageDerivationService.DeriveAsync(new LineageInputs { Bindings = [workspace.BindingWorkspacePath] });
        var match = Assert.Single(lineage.Model.KeyMatchList);
        Assert.Equal("a", match.Left.RowsetInput?.Alias);
        Assert.Equal("o", match.Right.RowsetInput?.Alias);
        Assert.Same(match.Left, Assert.Single(lineage.Model.FilterInputList).ValueInput);
    }

    [Fact]
    public async Task InsertSelect_WithQualifiedJoin_IsVisibleToDataQualityPipelineAndOrchestration()
    {
        using var workspace = new ContractWorkspace();
        await workspace.ImportTransformScriptsAsync(new TransformScriptSeed(
            "load-stage-customer",
            """
INSERT INTO dbo.StageCustomer (CustomerId, SegmentName)
SELECT
    c.CustomerId,
    s.SegmentName
FROM dbo.Customer AS c
INNER JOIN dbo.CustomerSegment AS s
    ON c.SegmentId = s.SegmentId
"""));

        ContractAssertions.AssertBoundWithoutErrors(workspace.Bind());
        ContractAssertions.AssertStatementKind(workspace, "load-stage-customer", TransformScriptStatementKind.Insert);
        ContractAssertions.AssertDataQualitySawJoin(workspace.DiscoverDataQuality(), "load-stage-customer");

        var script = workspace.ResolveScript("load-stage-customer");
        var execution = workspace.ResolvePipelineExecution(script);
        Assert.False(execution.IsSelect);
        Assert.Null(execution.TargetSqlIdentifier);
        Assert.Null(execution.RowStreamShape);

        workspace.BuildPipeline(new PipelineSeed("LoadStageCustomer", script, null));
        var orchestration = workspace.AnalyzeOrchestration();

        Assert.True(orchestration.IsCompleteDag);
        Assert.Empty(orchestration.Issues);
        ContractAssertions.AssertAccess(orchestration, "dbo.Customer", OrchestrationObjectAccessKind.Read, "Source");
        ContractAssertions.AssertAccess(orchestration, "dbo.CustomerSegment", OrchestrationObjectAccessKind.Read, "Source");
        ContractAssertions.AssertAccess(orchestration, "dbo.StageCustomer", OrchestrationObjectAccessKind.Write, "Target");
    }
}
