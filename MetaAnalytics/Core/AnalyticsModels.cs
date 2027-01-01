using Meta.Integration;
using Meta.Operations.Domain;

namespace MetaAnalytics.Core;

public static class AnalyticsModels
{
    private static readonly string[] RoleMapEntities =
    [
        nameof(AnalysisRoleMap), nameof(AnalysisRoleRoute), nameof(AnalysisIndependentRole),
        nameof(AnalysisUnresolvedRole), nameof(AnalysisStrictReference),
        nameof(AnalysisUnknownIntegerKey), nameof(AnalysisUnknownTextKey)
    ];

    public static IReadOnlyList<string> AnalysisEntities { get; } = Array.AsReadOnly<string>(
    [
        nameof(AnalysisProgram), nameof(AnalysisStatement), nameof(AnalysisSymbol), nameof(AnalysisType),
        nameof(AnalysisInput), nameof(AnalysisRole), nameof(AnalysisRoleDomain), nameof(AnalysisDefinition), nameof(AnalysisParameter),
        nameof(AnalysisOrdering), nameof(AnalysisScenario), nameof(AnalysisReport), nameof(AnalysisDetail),
        nameof(AnalysisPublication), nameof(AnalysisIntrinsic), nameof(AnalysisMeasure),
        nameof(AnalysisSource), nameof(AnalysisCalendar), nameof(AnalysisPopulation), nameof(AnalysisSequence),
        nameof(AnalysisExpression), nameof(AnalysisNumber), nameof(AnalysisText), nameof(AnalysisReference),
        nameof(AnalysisProperty), nameof(AnalysisApplication), nameof(AnalysisArgument),
        nameof(AnalysisVariable), nameof(AnalysisField), nameof(AnalysisAssignment), nameof(AnalysisColumn),
        nameof(AnalysisSelection), nameof(AnalysisParameterBinding), .. RoleMapEntities
    ]);

    public static GenericModel LoadContract() => TypedWorkspaceModelMapper.LoadStateAsync(
        Path.Combine(AppContext.BaseDirectory, "Workspaces", "MetaAnalytics"))
        .GetAwaiter().GetResult().Model;

    // Conversion can supply empty relations only for complete earlier contracts.
    // An absent role map leaves the original analytical bindings in force.
    public static InMemoryWorkspace ForConversion(InMemoryWorkspace source)
    {
        ArgumentNullException.ThrowIfNull(source);
        var needsSum = source.Model.FindEntity(nameof(KeyedMeasureSum)) == null;
        var needsPopulations = source.Model.FindEntity(nameof(Population)) == null;
        var needsSelection = needsPopulations || source.Model.FindEntity(nameof(SelectedPopulationReading)) == null;
        var needsOrder = needsSelection || source.Model.FindEntity(nameof(PopulationOrder)) == null;
        var needsAnalysis = source.Model.FindEntity(nameof(AnalysisProgram)) == null;
        var needsRoleReadings = source.Model.FindEntity(nameof(RoleReading)) == null;
        var needsRoleMaps = needsRoleReadings || source.Model.FindEntity(nameof(AnalysisRoleMap)) == null;
        var needsInputTables = source.Model.FindEntity(nameof(InputTable)) == null;
        if (!needsSum && !needsOrder && !needsAnalysis && !needsRoleMaps && !needsInputTables)
            return source;

        var added = new HashSet<string>(StringComparer.Ordinal);
        if (needsInputTables)
            added.Add(nameof(InputTable));
        if (needsSum)
            added.Add(nameof(KeyedMeasureSum));
        if (needsPopulations)
            added.UnionWith([nameof(Population), nameof(PopulationRole), nameof(PopulationSum), nameof(PopulationTotal)]);
        if (needsSelection)
            added.Add(nameof(SelectedPopulationReading));
        if (needsOrder)
            added.UnionWith([
                nameof(PopulationOrder), nameof(DescendingPopulationOrder), nameof(SelectedPopulationOrder),
                nameof(PopulationPosition), nameof(PopulationRank), nameof(PopulationOffset), nameof(PopulationItem)
            ]);
        var current = LoadContract();
        if (needsAnalysis)
            added.UnionWith(AnalysisEntities);
        if (needsRoleReadings)
            added.UnionWith([nameof(AnalysisRoleDomain), nameof(RoleReading), nameof(SelectedRoleMeasure),
                nameof(PreviousRoleMeasure), nameof(RoleReduction), nameof(TopRoleMembers)]);
        if (needsRoleMaps)
            added.UnionWith(RoleMapEntities);
        if (added.Any(source.Instance.RecordsByEntity.ContainsKey))
            return source;

        var previous = current.Clone();
        previous.Entities.RemoveAll(entity => added.Contains(entity.Name));
        return source.Model.ComputeContractSignature() == previous.ComputeContractSignature()
            ? new InMemoryWorkspace(current, source.Instance)
            : source;
    }
}
