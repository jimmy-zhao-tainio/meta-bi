using Meta.Operations.Domain;
using MetaAnalytics.Core;
using MetaAnalytics.Script.Analysis;

namespace MetaAnalytics.Script;

public static class AnalysisConversion
{
    // Only the derived copy goes to a measure Weave. No projection is inserted
    // into the authored graph, and no unsupported report silently disappears.
    public static InMemoryWorkspace ForConversion(InMemoryWorkspace source)
    {
        var input = AnalyticsModels.ForConversion(source);
        if (!input.Instance.RecordsByEntity.TryGetValue(nameof(AnalysisProgram), out var programs) || programs.Count == 0)
        {
            if (AnalyticsModels.AnalysisEntities.Any(name =>
                input.Instance.RecordsByEntity.TryGetValue(name, out var rows) && rows.Count > 0))
                throw new InvalidOperationException("Analytical rows have no owning program.");
            return input;
        }
        var binding = new MetaAnalyticsWorkspaceBinding();
        var copy = binding.Read(input);
        var plan = AnalysisReader.Read(copy);
        var measures = MeasureProjection.Project(plan, copy, out var emitted, out var intermediates);
        var unsupported = plan.Declarations.Where(d => d.Kind switch
        {
            Kind.Definition when d.Parameters.Count > 0 => false,
            Kind.Definition or Kind.Ordering => !emitted.Contains(d.Name) && !intermediates.Contains(d.Name),
            _ => true
        }).Select(d => $"{d.Kind} '{d.Name}'").ToArray();
        if (unsupported.Length > 0)
            throw new InvalidOperationException($"Analysis '{plan.Name}' requires bindings or operations outside the measure Weave: "
                + string.Join(", ", unsupported) + ".");
        if (emitted.Count == 0)
            throw new InvalidOperationException($"Analysis '{plan.Name}' supplies no concrete measures to the measure Weave.");
        new ScriptModelBuilder(copy, measures).Apply();
        var projected = binding.Write(copy, input.Model);
        foreach (var name in AnalyticsModels.AnalysisEntities)
            projected.Instance.RecordsByEntity.Remove(name);
        return projected;
    }
}
