namespace MetaLineage.Core;

/// <summary>A rowset, one of its values, or a measure in a represented workspace.</summary>
public sealed record LineageItem(Workspace Workspace, Rowset? Rowset, Value? Value)
{
    public string Name => Value?.Name ?? Rowset!.Name;
    public string Id => Value?.Id ?? Rowset!.Id;
}

public sealed record LineageInput(LineageItem Declared, LineageItem? Resolved, RowsetInput? Occurrence);

public sealed record LineageBranch(
    LineageItem Target, Derivation Writer, ValueDerivation? Output,
    AnalyticalImplementation? Deployment, IReadOnlyList<LineageInput> Inputs);

public enum LineageDirection { Sources, Targets }

public sealed record LineageVisit(LineageItem Item, int Depth, IReadOnlyList<LineageBranch> Branches);

/// <summary>Queries one validated snapshot. Both directions use the same writer-scoped dependencies.</summary>
public sealed class LineageIndex
{
    private readonly MetaLineageModel model;
    private readonly Dictionary<Value, LineageItem> values;
    private readonly Dictionary<(AnalyticalImplementation, Value), Value> nativeValues;

    public LineageIndex(MetaLineageModel model)
    {
        this.model = model;
        values = model.Columns.Select(c => new LineageItem(c.Rowset.Workspace, c.Rowset, c.Value))
            .Concat(model.AnalyticalAttributes.Select(a => new LineageItem(a.Rowset.Workspace, a.Rowset, a.Value)))
            .Concat(model.Measures.Select(m => new LineageItem(m.Workspace, null, m.Value)))
            .ToDictionary(item => item.Value!);
        nativeValues = model.AttributeRealizations.Select(r =>
                (r.AnalyticalImplementation, r.Specification.Value, Native: r.Implementation.Value))
            .Concat(model.MeasureRealizations.Select(r =>
                (r.AnalyticalImplementation, r.Specification.Value, Native: r.Implementation.Value)))
            .ToDictionary(r => (r.AnalyticalImplementation, r.Value), r => r.Native);
    }

    public Workspace SelectWorkspace(string selector) =>
        Select(model.Workspaces, selector, "workspace", w => w.Id, w => w.Name);

    public IEnumerable<LineageItem> Members(Workspace workspace) =>
        model.Rowsets.Where(r => r.Workspace == workspace).Select(Rows)
            .Concat(values.Values.Where(v => v.Workspace == workspace && v.Rowset == null));

    public IEnumerable<LineageItem> Fields(Rowset rowset) => values.Values.Where(v => v.Rowset == rowset);

    public IEnumerable<LineageItem> GroupMeasures(Rowset rowset) =>
        model.CubeMeasures.Where(m => m.MeasureGroup.Rowset == rowset).Select(m => values[m.Measure.Value]);

    // Available roles belong to the group. A particular evaluation may use only one of them.
    public IEnumerable<(DimensionUsage Usage, AnalyticalAttribute? Grain)> GroupDimensions(Rowset rowset) =>
        model.DimensionUsages.Where(u => u.MeasureGroup.Rowset == rowset)
            .Select(u => (u, model.DimensionGranularityList.SingleOrDefault(g => g.DimensionUsage == u)?.AnalyticalAttribute));

    public IEnumerable<DefinitionReference> Definitions(LineageItem item) => item.Value == null
        ? model.RowsetDefinitions.Where(d => d.Rowset == item.Rowset).Select(d => d.DefinitionReference)
        : model.ValueDefinitions.Where(d => d.Value == item.Value).Select(d => d.DefinitionReference);

    public IEnumerable<DerivationLimitation> Limitations(Derivation writer) =>
        model.DerivationLimitations.Where(l => l.Derivation == writer);

    public LineageExplanation Explain(LineageBranch branch) => new(model, this, branch);

    public LineageItem SelectItem(string? workspace, string? rowset, string? value)
    {
        var scope = workspace == null ? null : SelectWorkspace(workspace);
        var rows = rowset == null ? null : Select(model.Rowsets.Where(r => scope == null || r.Workspace == scope),
            rowset, "rowset", r => r.Id, r => r.Name);
        if (value != null)
            return Select(values.Values.Where(v => (scope == null || v.Workspace == scope) &&
                (rows == null || v.Rowset == rows)), value, "value", v => v.Id, v => v.Name);
        return rows == null ? throw new ArgumentException("Select a rowset or value.") : Rows(rows);
    }

    private static T Select<T>(IEnumerable<T> choices, string selector, string kind,
        Func<T, string> id, Func<T, string> name)
    {
        var matches = choices.Where(c => id(c) == selector || name(c) == selector).ToArray();
        foreach (var match in matches)
            if (id(match) == selector) return match;
        return matches.Length switch
        {
            1 => matches[0],
            0 => throw new ArgumentException($"No {kind} matches '{selector}' in the selected scope."),
            _ => throw new ArgumentException($"Ambiguous {kind} '{selector}'. Select an ID from {string.Join(", ", matches.Select(id))}.")
        };
    }

    public IEnumerable<LineageVisit> Trace(LineageItem start, LineageDirection direction,
        int depth = 1, string? derivation = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(depth, 1);
        var sources = direction == LineageDirection.Sources;
        var index = sources
            ? Branches().ToLookup(b => b.Target)
            : Targets().ToLookup(t => t.Source, t => t.Branch);
        var first = derivation == null ? null : Select(index[start].Select(b => b.Writer).Distinct(),
            derivation, "derivation", d => d.Id, d => d.Name);

        // Expand each item at its shortest distance, retaining every writer and input occurrence.
        var pending = new Queue<(LineageItem Item, int Depth)>();
        var visited = new HashSet<LineageItem> { start };
        pending.Enqueue((start, 1));
        while (pending.TryDequeue(out var current))
        {
            var branches = index[current.Item]
                .Where(b => current.Depth > 1 || first == null || b.Writer == first).ToArray();
            yield return new LineageVisit(current.Item, current.Depth, branches);
            if (current.Depth == depth) continue;
            var next = sources
                ? branches.SelectMany(b => b.Inputs).Select(i => i.Resolved).OfType<LineageItem>()
                : branches.Select(b => b.Target);
            foreach (var item in next)
                if (visited.Add(item)) pending.Enqueue((item, current.Depth + 1));
        }
    }

    private IEnumerable<(LineageItem Source, LineageBranch Branch)> Targets()
    {
        foreach (var branch in Branches())
            foreach (var source in branch.Inputs.Where(i => i.Resolved != null).GroupBy(i => i.Resolved!))
                yield return (source.Key, branch with { Inputs = source.ToArray() });
    }

    private IEnumerable<LineageBranch> Branches()
    {
        var occurrences = model.RowsetInputs.ToLookup(i => i.Derivation);
        var usingMeasures = model.ValueInputs.Where(i => i.RowsetInput == null).Select(i => i.Derivation).ToHashSet();
        foreach (var write in model.RowsetDerivations)
        {
            var inputs = occurrences[write.Derivation].Select(i => Resolve(i, null)).ToList();
            if (usingMeasures.Contains(write.Derivation))
            {
                var direct = inputs.Select(i => i.Declared.Rowset).ToHashSet();
                foreach (var source in model.SourceRowsets(write.Derivation).Where(r => !direct.Contains(r)))
                    inputs.Add(new LineageInput(Rows(source), Rows(source), null));
            }
            yield return new LineageBranch(Rows(write.Rowset), write.Derivation, null, null, inputs);
        }

        var contributions = model.ValueContributions.ToLookup(c => c.ValueDerivation, c => c.ValueInput);
        var counts = model.RowCounts.ToDictionary(c => c.Aggregation.ValueDerivation, c => c.Aggregation.RowsetInput);
        var implementations = model.MeasureRealizations.ToLookup(r => r.Specification.Value);
        foreach (var output in model.ValueDerivations)
        {
            yield return Branch(output.Value, null);
            foreach (var realization in implementations[output.Value])
                yield return Branch(realization.Implementation.Value, realization.AnalyticalImplementation);

            LineageBranch Branch(Value target, AnalyticalImplementation? deployment)
            {
                var inputs = contributions[output].Select(i => Resolve(i, deployment)).ToList();
                if (counts.TryGetValue(output, out var population))
                    inputs.Add(Resolve(population, deployment));
                return new LineageBranch(values[target], output.Derivation, output, deployment, inputs);
            }
        }
    }

    private static LineageItem Rows(Rowset rowset) => new(rowset.Workspace, rowset, null);

    internal LineageInput Resolve(RowsetInput input, AnalyticalImplementation? deployment)
    {
        var native = deployment == null ? input.Rowset : model.ResolveRowset(deployment, input.Rowset);
        return new LineageInput(Rows(input.Rowset), native == null ? null : Rows(native), input);
    }

    internal LineageInput Resolve(ValueInput input, AnalyticalImplementation? deployment)
    {
        var native = deployment == null ? input.Value : nativeValues.GetValueOrDefault((deployment, input.Value));
        return new LineageInput(values[input.Value], native == null ? null : values[native], input.RowsetInput);
    }
}
