namespace MetaLineage.Core;

public static class LineageQueries
{
    public static IEnumerable<ValueInput> Contributors(this MetaLineageModel model, ValueDerivation output) =>
        model.ValueContributions.Where(c => c.ValueDerivation == output).Select(c => c.ValueInput);

    public static AnalyticalAttribute? ResolveAttribute(this MetaLineageModel model,
        AnalyticalImplementation deployment, AnalyticalAttribute specification) =>
        model.AttributeRealizations.SingleOrDefault(a =>
            a.AnalyticalImplementation == deployment && a.Specification == specification)?.Implementation;

    public static Rowset? ResolveRowset(this MetaLineageModel model,
        AnalyticalImplementation deployment, Rowset specification) =>
        model.RowsetRealizations.SingleOrDefault(r =>
            r.AnalyticalImplementation == deployment && r.Specification == specification)?.Implementation;

    /// <summary>One hop from a chosen writer. RowsetInput retains the individual occurrences and aliases.</summary>
    public static IEnumerable<Rowset> SourceRowsets(this MetaLineageModel model, Derivation writer) =>
        model.RowsetInputs.Where(i => i.Derivation == writer).Select(i => i.Rowset)
            .Concat(MeasureSources(model, writer, populationsOnly: false)).Distinct();

    /// <summary>Only populations declared by aggregations and cube measures contributing to the result.</summary>
    public static IEnumerable<Rowset> MeasuredRowsets(this MetaLineageModel model, Derivation writer) =>
        MeasureSources(model, writer, populationsOnly: true).Distinct();

    private static IEnumerable<Rowset> MeasureSources(MetaLineageModel model, Derivation writer, bool populationsOnly)
    {
        var valueInputs = model.ValueContributions.Select(c => (c.ValueDerivation, c.ValueInput));
        var rowInputs = Enumerable.Empty<ValueInput>();
        if (!populationsOnly)
        {
            valueInputs = valueInputs.Concat(model.SelectionConditions.Select(c => (c.ConditionalSelection.ValueDerivation, c.ValueInput)));
            rowInputs = model.FilterInputs.Select(f => f.ValueInput).Concat(model.GroupingKeys.Select(g => g.ValueInput));
        }

        var pending = new Stack<(Value Measure, AnalyticalImplementation? Deployment)>();
        foreach (var input in valueInputs.Select(v => v.ValueInput).Concat(rowInputs))
            if (input.Derivation == writer && input.RowsetInput is null)
                pending.Push((input.Value, null));
        if (pending.Count == 0) yield break;

        var definitions = model.ValueDerivations.ToLookup(d => d.Value);
        var realizations = model.MeasureRealizations.ToDictionary(r => r.Implementation.Value);
        var groups = model.CubeMeasures.ToDictionary(c => c.Measure.Value, c => c.MeasureGroup);
        var populations = model.Aggregations.ToDictionary(a => a.ValueDerivation, a => a.RowsetInput.Rowset);
        var dependencies = valueInputs.ToLookup(c => c.ValueDerivation, c => c.ValueInput);
        var controls = rowInputs.ToLookup(i => i.Derivation);
        var tables = model.RowsetRealizations.ToDictionary(r => (r.AnalyticalImplementation, r.Specification), r => r.Implementation);
        var visited = new HashSet<(Value, AnalyticalImplementation?)>();
        while (pending.TryPop(out var current))
        {
            if (!visited.Add(current)) continue;
            var (measure, deployment) = current;
            if (deployment == null && realizations.TryGetValue(measure, out var realization))
                pending.Push((realization.Specification.Value, realization.AnalyticalImplementation));

            if (groups.TryGetValue(measure, out var group) && Resolve(group.Rowset) is { } native)
                yield return native;

            foreach (var definition in definitions[measure])
            {
                if (populations.TryGetValue(definition, out var rows) && Resolve(rows) is { } population)
                    yield return population;
                foreach (var input in dependencies[definition].Concat(controls[definition.Derivation]))
                {
                    if (input.RowsetInput == null)
                        pending.Push((input.Value, deployment));
                    else if (!populationsOnly && Resolve(input.RowsetInput.Rowset) is { } source)
                        yield return source;
                }
            }

            // A missing realization is a gap. Never use another deployment or substitute the specification.
            Rowset? Resolve(Rowset rowset) => deployment == null ? rowset : tables.GetValueOrDefault((deployment, rowset));
        }
    }
}
