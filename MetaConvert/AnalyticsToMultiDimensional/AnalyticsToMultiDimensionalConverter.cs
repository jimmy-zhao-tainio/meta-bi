using Meta.Integration;
using Meta.Operations.Domain;
using MetaAnalytics;
using MetaAnalytics.Core;
using MetaMultiDimensional;
using MetaMultiDimensional.Core;
using MetaWeave.Core;
using MetaWeaveScript.Execution;

namespace MetaConvert.AnalyticsToMultiDimensional;

public static class AnalyticsToMultiDimensionalConverter
{
    private static readonly Lazy<MetaWeaveScriptDirection> ForwardDirection = new(
        static () => new MetaWeaveScriptDirectionLoader().Load(
            ResolveWeaveWorkspacePath(),
            "forward"));

    public static MetaMultiDimensionalModel Convert(MetaAnalyticsModel source)
        => Convert(source, progress: null);

    public static MetaMultiDimensionalModel Convert(
        MetaAnalyticsModel source,
        Action<MetaWeaveScriptExecutionProgress>? progress)
        => new MetaMultiDimensionalWorkspaceBinding().Read(Convert(
            new MetaAnalyticsWorkspaceBinding().Write(source, AnalyticsModels.LoadContract()), progress));

    public static InMemoryWorkspace Convert(
        InMemoryWorkspace source,
        Action<MetaWeaveScriptExecutionProgress>? progress = null)
    {
        ArgumentNullException.ThrowIfNull(source);

        var measures = MetaAnalytics.Script.AnalysisConversion.ForConversion(source);
        var result = new MetaWeaveScriptExecutionService().ExecuteDirection(
            ForwardDirection.Value,
            measures,
            new InMemoryWorkspace(MultiDimensionalModels.LoadContract(), new GenericInstance { ModelName = "MetaMultiDimensional" }),
            progress);

        if (!result.IsSuccess)
        {
            throw new InvalidOperationException(
                "The sanctioned Analytics-to-MultiDimensional weave rejected the source workspace:" +
                Environment.NewLine +
                string.Join(
                    Environment.NewLine,
                    result.Issues.Select(static issue =>
                        $"{issue.Code}: {issue.Message}")));
        }

        return BindFactGrain(measures, result.OutputWorkspace!);
    }

    // SSAS requires a granularity relationship even when no dimension filters
    // a measure group. Only the fact's declared key establishes its row grain.
    // The Weave carries the source measure identities through unchanged.
    private static InMemoryWorkspace BindFactGrain(InMemoryWorkspace measures, InMemoryWorkspace result)
    {
        var binding = new MetaMultiDimensionalWorkspaceBinding();
        var cube = binding.Read(result);
        var disconnected = cube.MeasureGroupList.Where(g => !cube.DimensionUsageList.Any(u => u.MeasureGroup == g)).ToArray();
        if (disconnected.Length == 0) return result;
        var model = new MetaAnalyticsWorkspaceBinding().Read(measures);
        var tables = model.MeasureList.ToDictionary(m => m.Id, m => m.Table, StringComparer.Ordinal);
        bool changed = false;
        foreach (var group in disconnected)
        {
            var table = cube.MeasureList.Where(m => m.MeasureGroup == group)
                .Select(m => tables[m.Id]).Distinct().SingleOrDefault();
            if (table == null) continue;
            var keys = model.AttributeList.Where(a => a.Table == table && a.IsKey == "true").ToArray();
            if (keys.Length != 1 || keys[0].IsNullable != "false") continue;
            var key = keys[0];
            var name = group.Name + " rows";
            while (cube.DimensionList.Any(d => string.Equals(d.Name, name, StringComparison.OrdinalIgnoreCase)))
                name += "_";
            var dimension = new Dimension
            {
                Id = group.Id + ":rows", Name = name, SourceName = group.SourceName ?? group.Name,
                MultiDimensionalDatabase = group.Cube.MultiDimensionalDatabase
            };
            var attribute = new DimensionAttribute
            {
                Id = dimension.Id + ":key", Name = key.Name, SourceName = key.SourceName ?? key.Name,
                Dimension = dimension, DataTypeId = key.DataTypeId, IsKey = "true", Usage = "Key",
                Ordinal = "10", AttributeHierarchyVisible = "false", AttributeHierarchyEnabled = "true"
            };
            var axis = new CubeDimension
            {
                Id = dimension.Id + ":axis", Name = name, Dimension = dimension, Cube = group.Cube
            };
            cube.DimensionList.Add(dimension);
            cube.DimensionAttributeList.Add(attribute);
            cube.CubeDimensionList.Add(axis);
            cube.DimensionUsageList.Add(new()
            {
                Id = dimension.Id + ":grain", UsageKind = "Fact", CubeDimension = axis, MeasureGroup = group,
                FactKeySourceName = attribute.SourceName, GranularityAttribute = attribute, IsRequired = "true"
            });
            changed = true;
        }
        return changed ? binding.Write(cube, result.Model) : result;
    }

    private static string ResolveWeaveWorkspacePath()
    {
        var path = Path.Combine(
            AppContext.BaseDirectory,
            "Weaves",
            "AnalyticsToMultiDimensional");
        if (!File.Exists(Path.Combine(path, "workspace.meta")))
        {
            throw new InvalidOperationException(
                $"The sanctioned Analytics-to-MultiDimensional weave was not found at '{path}'.");
        }

        return path;
    }
}
