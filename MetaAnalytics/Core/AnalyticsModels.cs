using Meta.Integration;
using Meta.Operations.Domain;

namespace MetaAnalytics.Core;

public static class AnalyticsModels
{
    public static GenericModel LoadContract() => TypedWorkspaceModelMapper.LoadStateAsync(
        Path.Combine(AppContext.BaseDirectory, "Workspaces", "MetaAnalytics"))
        .GetAwaiter().GetResult().Model;

    // Both Weaves read these relations even when the author supplied no rows.
    // Population contracts grew in three steps. Preserve complete earlier
    // versions only, with each subsequent group of relations empty.
    public static InMemoryWorkspace ForConversion(InMemoryWorkspace source)
    {
        ArgumentNullException.ThrowIfNull(source);
        var needsSum = source.Model.FindEntity(nameof(KeyedMeasureSum)) == null;
        var needsPopulations = source.Model.FindEntity(nameof(Population)) == null;
        var needsSelection = needsPopulations || source.Model.FindEntity(nameof(SelectedPopulationReading)) == null;
        var needsOrder = needsSelection || source.Model.FindEntity(nameof(PopulationOrder)) == null;
        if (!needsSum && !needsOrder)
            return source;

        var added = new HashSet<string>(StringComparer.Ordinal);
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
        if (added.Any(source.Instance.RecordsByEntity.ContainsKey))
            return source;

        var current = LoadContract();
        var previous = current.Clone();
        previous.Entities.RemoveAll(entity => added.Contains(entity.Name));
        return source.Model.ComputeContractSignature() == previous.ComputeContractSignature()
            ? new InMemoryWorkspace(current, source.Instance)
            : source;
    }
}
