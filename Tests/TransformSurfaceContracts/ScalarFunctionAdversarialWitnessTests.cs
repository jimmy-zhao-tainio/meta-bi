using MetaOrchestration.Core;
using MetaTransform.Binding;
using MetaTransformScript;

namespace MetaBi.TransformSurfaceContracts.Tests;

public sealed class ScalarFunctionAdversarialWitnessTests
{
    [Fact]
    public async Task Iif_PreservesJoinsInThePredicateAndBothResults()
    {
        using var workspace = new ContractWorkspace();
        await workspace.ImportTransformScriptsAsync(new TransformScriptSeed(
            "dbo.v_PeerCount",
            """
            CREATE VIEW dbo.v_PeerCount AS
            SELECT IIF(
                (SELECT COUNT(*) FROM dbo.A a JOIN dbo.B b ON a.Id = b.Id) > 0,
                (SELECT COUNT(*) FROM dbo.C c JOIN dbo.D d ON c.Id = d.Id),
                (SELECT COUNT(*) FROM dbo.E e JOIN dbo.F f ON e.Id = f.Id)
            ) AS PeerCount
            """));

        ContractAssertions.AssertBoundWithoutErrors(workspace.Bind());
        var quality = workspace.DiscoverDataQuality();
        Assert.Equal(
            [
                "MainQuery > Select > IIF > Else > ScalarSubquery > From",
                "MainQuery > Select > IIF > Predicate > ComparisonLeft > ScalarSubquery > From",
                "MainQuery > Select > IIF > Then > ScalarSubquery > From"
            ],
            quality.JoinPatternOccurrenceList.Select(item => item.ScopePath).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task QualifiedScalarFunctionCall_UsesTheDeclaredSchemaAndLiteralObjectName()
    {
        using var workspace = new ContractWorkspace();
        await workspace.ImportTransformScriptsAsync(
            new TransformScriptSeed("[risk].[fn.with.dot]", """
                CREATE FUNCTION [risk].[fn.with.dot](@id int) RETURNS int AS BEGIN
                    RETURN (SELECT COUNT(*) FROM dbo.A a JOIN dbo.B b ON a.Id = b.Id WHERE b.Id = @id);
                END
                """),
            new TransformScriptSeed("dbo.v_Risk", """
                CREATE VIEW dbo.v_Risk AS SELECT risk.[fn.with.dot](a.Id) AS Score FROM dbo.A a
                """),
            new TransformScriptSeed("dbo.v_Audit", """
                CREATE VIEW dbo.v_Audit AS SELECT audit.[fn.with.dot](a.Id) AS Score FROM dbo.A a
                """));

        var model = workspace.TransformModel;
        var syntax = new TransformScriptNavigator(model);
        var calls = model.FunctionCallList.Where(syntax.HasFunctionCallCallTarget)
            .ToDictionary(call => Assert.Single(syntax.GetFunctionCallCallTargetParts(call)));
        Assert.Same(Assert.Single(model.ScriptObjectScalarFunctionList).TransformScript,
            syntax.TryResolveScalarFunctionTransformScript(calls["risk"]));
        Assert.Null(syntax.TryResolveScalarFunctionTransformScript(calls["audit"]));
        Assert.Equal("dbo.v_Risk", Assert.Single(workspace.DiscoverDataQuality().JoinPatternOccurrenceList).TransformScriptName);
    }

    [Fact]
    public async Task ScalarFunctionBody_CannotReadTheCallersCte()
    {
        using var workspace = new ContractWorkspace();
        await workspace.ImportTransformScriptsAsync(
            new TransformScriptSeed("[risk].[fn.with.dot]", """
                CREATE FUNCTION [risk].[fn.with.dot]() RETURNS int AS BEGIN
                    RETURN (SELECT COUNT(*) FROM Rates r JOIN dbo.B b ON b.Id = r.Id);
                END
                """),
            new TransformScriptSeed("dbo.v_Risk", """
                CREATE VIEW dbo.v_Risk AS
                WITH Rates AS (SELECT c.Id FROM dbo.C c)
                SELECT risk.[fn.with.dot]() AS Score FROM Rates
                """));

        ContractAssertions.AssertBoundWithoutErrors(workspace.Bind());
        var caller = workspace.ResolveBinding(workspace.ResolveScript("dbo.v_Risk"));
        var sources = workspace.BindingModel.TableSourceList.Where(s => s.TransformBinding == caller);
        Assert.Equal("CommonTableExpression", Assert.Single(sources, s => s.ExposedName == "Rates").Rowset.DerivationKind);
        Assert.Equal("Rates", Assert.Single(sources, s => s.ExposedName == "r").Rowset.SqlIdentifier);

        var quality = workspace.DiscoverDataQuality();
        Assert.Equal(["Rates", "dbo.B"], quality.JoinPatternOccurrenceBaseTableList
            .Select(t => t.BaseObjectName).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task BuiltInFunction_DoesNotInheritTheJoinOfAnEquallyNamedScalarFunction()
    {
        using var workspace = new ContractWorkspace();
        await workspace.ImportTransformScriptsAsync(
            new TransformScriptSeed("dbo.[ABS]", """
                CREATE FUNCTION dbo.[ABS](@id int) RETURNS int AS BEGIN
                    RETURN (SELECT COUNT(*) FROM dbo.A a JOIN dbo.B b ON b.Id = a.Id WHERE a.Id = @id);
                END
                """),
            new TransformScriptSeed("dbo.v_Builtin", "CREATE VIEW dbo.v_Builtin AS SELECT ABS(c.Id) AS x FROM dbo.C c"),
            new TransformScriptSeed("dbo.v_User", "CREATE VIEW dbo.v_User AS SELECT dbo.[ABS](c.Id) AS x FROM dbo.C c"));

        ContractAssertions.AssertBoundWithoutErrors(workspace.Bind());
        var builtin = workspace.ResolveBinding(workspace.ResolveScript("dbo.v_Builtin"));
        Assert.Equal("dbo.C", Assert.Single(workspace.BindingModel.TableSourceList,
            s => s.TransformBinding == builtin).Rowset.SqlIdentifier);
        Assert.Equal("dbo.v_User", Assert.Single(workspace.DiscoverDataQuality().JoinPatternOccurrenceList).TransformScriptName);
    }

    [Fact]
    public async Task QualifiedScalarFunction_IsNotAnAggregateWhenNamedSum()
    {
        using var workspace = new ContractWorkspace();
        await workspace.ImportTransformScriptsAsync(
            new TransformScriptSeed("dbo.[SUM]", "CREATE FUNCTION dbo.[SUM](@x int) RETURNS int AS BEGIN RETURN @x; END"),
            new TransformScriptSeed("dbo.v_Totals", """
                CREATE VIEW dbo.v_Totals AS SELECT a.GroupId, dbo.[SUM](a.Id) AS x FROM dbo.A a GROUP BY a.GroupId
                """));

        var result = new TransformBindingService().BindTransform(workspace.TransformModel, workspace.ResolveScript("dbo.v_Totals"));
        Assert.Contains(result.Issues, issue => issue.Code == "UngroupedColumnReference");
    }

    [Fact]
    public async Task AmbiguousUnqualifiedScalarFunctionCall_DoesNotInventHelperBodyEvidence()
    {
        using var workspace = new ContractWorkspace();
        await workspace.ImportTransformScriptsAsync(
            new TransformScriptSeed(
                "dbo.fnAmbiguousRisk",
                """
CREATE FUNCTION dbo.fnAmbiguousRisk
(
    @SegmentId INT
)
RETURNS BIGINT
AS
BEGIN
    RETURN
    (
        SELECT COUNT_BIG(*)
        FROM dbo.Customer AS c
        INNER JOIN dbo.CustomerSegment AS s
            ON c.SegmentId = s.SegmentId
        WHERE s.SegmentId = @SegmentId
    );
END
"""),
            new TransformScriptSeed(
                "audit.fnAmbiguousRisk",
                """
CREATE FUNCTION audit.fnAmbiguousRisk
(
    @SegmentId INT
)
RETURNS BIGINT
AS
BEGIN
    RETURN
    (
        SELECT COUNT_BIG(*)
        FROM dbo.Customer AS c
        INNER JOIN audit.CustomerSegment AS s
            ON c.SegmentId = s.SegmentId
        WHERE s.SegmentId = @SegmentId
    );
END
"""),
            new TransformScriptSeed(
                "dbo.v_AmbiguousRisk",
                """
CREATE VIEW dbo.v_AmbiguousRisk AS
SELECT
    c.CustomerId,
    fnAmbiguousRisk(c.SegmentId) AS RiskScore
FROM dbo.Customer AS c
""",
                "dbo.AmbiguousRisk"));

        ContractAssertions.AssertBoundWithoutErrors(workspace.Bind());

        var dataQuality = workspace.DiscoverDataQuality();
        ContractAssertions.AssertNoDataQualityCandidates(dataQuality);

        var script = workspace.ResolveScript("dbo.v_AmbiguousRisk");
        workspace.BuildPipeline(new PipelineSeed("AmbiguousRisk", script, "dbo.AmbiguousRisk"));
        var orchestration = workspace.AnalyzeOrchestration();

        Assert.True(orchestration.IsCompleteDag);
        Assert.Empty(orchestration.Issues);
        ContractAssertions.AssertAccess(orchestration, "dbo.Customer", OrchestrationObjectAccessKind.Read, "Source");
        Assert.DoesNotContain(
            orchestration.Pipelines.SelectMany(pipeline => pipeline.Tasks).SelectMany(task => task.ObjectAccesses),
            item => string.Equals(item.SqlIdentifier, "dbo.CustomerSegment", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(item.SqlIdentifier, "audit.CustomerSegment", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task RecursiveScalarFunctionBodies_TerminateAndDeduplicateBodyEvidence()
    {
        using var workspace = new ContractWorkspace();
        await workspace.ImportTransformScriptsAsync(
            new TransformScriptSeed(
                "dbo.fnCycleA",
                """
CREATE FUNCTION dbo.fnCycleA
(
    @SegmentId INT
)
RETURNS BIGINT
AS
BEGIN
    RETURN
    (
        SELECT COUNT_BIG(*)
        FROM dbo.Customer AS c
        INNER JOIN dbo.CustomerSegment AS s
            ON c.SegmentId = s.SegmentId
        WHERE dbo.fnCycleB(@SegmentId) >= 0
    );
END
"""),
            new TransformScriptSeed(
                "dbo.fnCycleB",
                """
CREATE FUNCTION dbo.fnCycleB
(
    @SegmentId INT
)
RETURNS BIGINT
AS
BEGIN
    RETURN dbo.fnCycleA(@SegmentId);
END
"""),
            new TransformScriptSeed(
                "dbo.v_CycleRisk",
                """
CREATE VIEW dbo.v_CycleRisk AS
SELECT
    c.CustomerId,
    dbo.fnCycleA(c.SegmentId) AS RiskScore
FROM dbo.Customer AS c
""",
                "dbo.CycleRisk"));

        ContractAssertions.AssertBoundWithoutErrors(workspace.Bind());

        var dataQuality = workspace.DiscoverDataQuality();
        ContractAssertions.AssertDataQualitySawJoin(dataQuality, "dbo.v_CycleRisk");
        Assert.Single(
            dataQuality.JoinPatternOccurrenceList,
            item => string.Equals(item.TransformScriptName, "dbo.v_CycleRisk", StringComparison.OrdinalIgnoreCase));

        var script = workspace.ResolveScript("dbo.v_CycleRisk");
        workspace.BuildPipeline(new PipelineSeed("CycleRisk", script, "dbo.CycleRisk"));
        var orchestration = workspace.AnalyzeOrchestration();

        Assert.True(orchestration.IsCompleteDag);
        Assert.Empty(orchestration.Issues);
        ContractAssertions.AssertAccess(orchestration, "dbo.CustomerSegment", OrchestrationObjectAccessKind.Read, "Source");
        ContractAssertions.AssertAccess(orchestration, "dbo.CycleRisk", OrchestrationObjectAccessKind.Write, "InsertRowsTarget");
    }

    [Fact]
    public async Task ScalarFunctionCallBuriedInCaseExpression_StillPropagatesFunctionBodySources()
    {
        using var workspace = new ContractWorkspace();
        await workspace.ImportTransformScriptsAsync(
            new TransformScriptSeed(
                "dbo.fnCaseRisk",
                """
CREATE FUNCTION dbo.fnCaseRisk
(
    @SegmentId INT
)
RETURNS BIGINT
AS
BEGIN
    RETURN
    (
        SELECT COUNT_BIG(*)
        FROM dbo.Customer AS c
        INNER JOIN dbo.CustomerSegment AS s
            ON c.SegmentId = s.SegmentId
        WHERE s.SegmentId = @SegmentId
    );
END
"""),
            new TransformScriptSeed(
                "dbo.v_CaseRisk",
                """
CREATE VIEW dbo.v_CaseRisk AS
SELECT
    c.CustomerId,
    CASE
        WHEN c.SegmentId IS NULL THEN 0
        ELSE dbo.fnCaseRisk(c.SegmentId)
    END AS RiskScore
FROM dbo.Customer AS c
""",
                "dbo.CaseRisk"));

        ContractAssertions.AssertBoundWithoutErrors(workspace.Bind());
        ContractAssertions.AssertStatementKind(workspace, "dbo.v_CaseRisk", TransformScriptStatementKind.Select);
        var quality = workspace.DiscoverDataQuality();
        ContractAssertions.AssertDataQualitySawJoin(quality, "dbo.v_CaseRisk");
        Assert.Equal("MainQuery > Select > CaseExpression > Else > ScalarFunction:dbo.fnCaseRisk > ScalarSubquery > From",
            Assert.Single(quality.JoinPatternOccurrenceList, item => item.TransformScriptName == "dbo.v_CaseRisk").ScopePath);

        var script = workspace.ResolveScript("dbo.v_CaseRisk");
        workspace.BuildPipeline(new PipelineSeed("CaseRisk", script, "dbo.CaseRisk"));
        var orchestration = workspace.AnalyzeOrchestration();

        Assert.True(orchestration.IsCompleteDag);
        Assert.Empty(orchestration.Issues);
        ContractAssertions.AssertAccess(orchestration, "dbo.CustomerSegment", OrchestrationObjectAccessKind.Read, "Source");
        ContractAssertions.AssertAccess(orchestration, "dbo.CaseRisk", OrchestrationObjectAccessKind.Write, "InsertRowsTarget");
    }

    [Fact]
    public async Task ScalarFunctionCallBuriedInCoalesceExpression_StillPropagatesFunctionBodySources()
    {
        using var workspace = new ContractWorkspace();
        await workspace.ImportTransformScriptsAsync(
            new TransformScriptSeed(
                "dbo.fnCoalesceRisk",
                """
CREATE FUNCTION dbo.fnCoalesceRisk
(
    @SegmentId INT
)
RETURNS BIGINT
AS
BEGIN
    RETURN
    (
        SELECT COUNT_BIG(*)
        FROM dbo.Customer AS c
        INNER JOIN dbo.CustomerSegment AS s
            ON c.SegmentId = s.SegmentId
        WHERE s.SegmentId = @SegmentId
    );
END
"""),
            new TransformScriptSeed(
                "dbo.v_CoalesceRisk",
                """
CREATE VIEW dbo.v_CoalesceRisk AS
SELECT
    c.CustomerId,
    COALESCE(dbo.fnCoalesceRisk(c.SegmentId), 0) AS RiskScore
FROM dbo.Customer AS c
""",
                "dbo.CoalesceRisk"));

        ContractAssertions.AssertBoundWithoutErrors(workspace.Bind());
        ContractAssertions.AssertStatementKind(workspace, "dbo.v_CoalesceRisk", TransformScriptStatementKind.Select);
        ContractAssertions.AssertDataQualitySawJoin(workspace.DiscoverDataQuality(), "dbo.v_CoalesceRisk");

        var script = workspace.ResolveScript("dbo.v_CoalesceRisk");
        workspace.BuildPipeline(new PipelineSeed("CoalesceRisk", script, "dbo.CoalesceRisk"));
        var orchestration = workspace.AnalyzeOrchestration();

        Assert.True(orchestration.IsCompleteDag);
        Assert.Empty(orchestration.Issues);
        ContractAssertions.AssertAccess(orchestration, "dbo.CustomerSegment", OrchestrationObjectAccessKind.Read, "Source");
        ContractAssertions.AssertAccess(orchestration, "dbo.CoalesceRisk", OrchestrationObjectAccessKind.Write, "InsertRowsTarget");
    }
}
