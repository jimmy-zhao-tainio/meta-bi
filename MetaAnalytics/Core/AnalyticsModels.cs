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

    private static readonly Lazy<string> ContractSignature = new(() => LoadContract().ComputeContractSignature());

    public static void RequireCurrentContract(GenericModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        if (model.ComputeContractSignature() != ContractSignature.Value)
            throw new InvalidOperationException("Conversion requires the current MetaAnalytics model contract.");
    }
}
