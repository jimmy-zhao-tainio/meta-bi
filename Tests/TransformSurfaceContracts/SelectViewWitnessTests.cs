using MetaDataQuality.Core;
using MetaOrchestration.Core;
using MetaTransform.Binding;
using MetaTransformScript;
using MetaTransformScript.Sql;

namespace MetaBi.TransformSurfaceContracts.Tests;

public sealed class SelectViewWitnessTests
{
    [Theory]
    [InlineData("SELECT CAST({0} AS bigint) AS n")]
    [InlineData("SELECT TRY_CAST({0} AS bigint) AS n")]
    [InlineData("SELECT CONVERT(bigint, {0}) AS n")]
    [InlineData("SELECT TRY_CONVERT(bigint, {0}) AS n")]
    [InlineData("SELECT NULLIF(0, {0}) AS n")]
    [InlineData("SELECT LEFT('text', {0}) AS n")]
    [InlineData("SELECT 1 AS n WHERE 3 BETWEEN 0 AND {0}")]
    [InlineData("SELECT 1 AS n WHERE 'ab' LIKE CONVERT(varchar(20), {0})")]
    [InlineData("SELECT COUNT(*) AS n FROM dbo.C HAVING {0} > 0")]
    public void JoinInExpression_IsVisibleToBindingAndDiscovery(string query)
    {
        const string count = "(SELECT COUNT(*) FROM dbo.A a JOIN dbo.B b ON a.Id = b.Id)";
        var scripts = new MetaTransformScriptSqlService().ImportFromSqlCode(
            "CREATE VIEW dbo.v AS " + string.Format(query, count));
        var bound = new TransformBindingService().BindSingleTransform(scripts);
        Assert.Empty(bound.Issues);
        Assert.Contains(bound.TableSources, table => table.SqlIdentifier == "dbo.A");
        Assert.Contains(bound.TableSources, table => table.SqlIdentifier == "dbo.B");

        var quality = new MetaDataQualityCandidateDiscoveryService().Discover(scripts);
        Assert.Equal(Assert.Single(scripts.QualifiedJoinList).Id, Assert.Single(quality.JoinPatternOccurrenceList).QualifiedJoinId);
        Assert.Single(quality.JoinOrphanList);
        Assert.Single(quality.JoinMultiplicityExplosionList);
    }

    [Fact]
    public async Task SelectView_WithQualifiedJoin_IsVisibleToDataQualityPipelineAndOrchestration()
    {
        using var workspace = new ContractWorkspace();
        await workspace.ImportTransformScriptsAsync(new TransformScriptSeed(
            "dbo.v_LoadCustomer",
            """
CREATE VIEW dbo.v_LoadCustomer AS
SELECT
    c.CustomerId,
    s.SegmentName
FROM dbo.Customer AS c
INNER JOIN dbo.CustomerSegment AS s
    ON c.SegmentId = s.SegmentId
""",
            "dbo.DimCustomer"));

        ContractAssertions.AssertBoundWithoutErrors(workspace.Bind());
        ContractAssertions.AssertStatementKind(workspace, "dbo.v_LoadCustomer", TransformScriptStatementKind.Select);
        ContractAssertions.AssertDataQualitySawJoin(workspace.DiscoverDataQuality(), "dbo.v_LoadCustomer");

        var script = workspace.ResolveScript("dbo.v_LoadCustomer");
        var execution = workspace.ResolvePipelineExecution(script);
        Assert.True(execution.IsSelect);
        Assert.Equal("dbo.DimCustomer", execution.TargetSqlIdentifier);
        Assert.NotNull(execution.RowStreamShape);

        workspace.BuildPipeline(new PipelineSeed("LoadCustomer", script, "dbo.DimCustomer"));
        var orchestration = workspace.AnalyzeOrchestration();

        Assert.True(orchestration.IsCompleteDag);
        Assert.Empty(orchestration.Issues);
        ContractAssertions.AssertAccess(orchestration, "dbo.Customer", OrchestrationObjectAccessKind.Read, "Source");
        ContractAssertions.AssertAccess(orchestration, "dbo.CustomerSegment", OrchestrationObjectAccessKind.Read, "Source");
        ContractAssertions.AssertAccess(orchestration, "dbo.DimCustomer", OrchestrationObjectAccessKind.Write, "InsertRowsTarget");
    }
}
