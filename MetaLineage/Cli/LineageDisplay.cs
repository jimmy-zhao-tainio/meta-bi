using Meta.Core.Presentation;
using MetaLineage.Core;

namespace MetaLineage.Cli;

internal sealed class LineageDisplay(ConsolePresenter presenter, bool ids)
{
    private string Label(string name, string id) => ids ? $"{name} [{id}]" : name;
    private string Scope(Workspace workspace) => Label(workspace.Name, workspace.Id);
    private string Writer(Derivation writer) => Label(writer.Name, writer.Id);
    private static string Name(LineageItem item) =>
        item.Value != null && item.Rowset != null ? $"{item.Rowset.Name}.{item.Name}" : item.Name;

    private string Item(LineageItem item) => $"{Scope(item.Workspace)} / {Label(Name(item), item.Id)}";

    private string Input(LineageInput input)
    {
        var name = input.Resolved == null
            ? $"Missing realization for {Item(input.Declared)}"
            : Item(input.Resolved);
        return input.Occurrence?.Alias is { } alias ? $"{name} as {alias}" : name;
    }

    public void Workspaces(IEnumerable<Workspace> workspaces)
    {
        presenter.WriteInfo("MetaLineage");
        Children(workspaces.OrderBy(w => w.Name, StringComparer.Ordinal).Select(w => $"{Scope(w)} ({w.ModelName})"));
    }

    public void Workspace(Workspace workspace, IEnumerable<LineageItem> members, IEnumerable<Derivation> writers)
    {
        presenter.WriteInfo($"{Scope(workspace)} ({workspace.ModelName})");
        Children(members.OrderBy(i => i.Name, StringComparer.Ordinal)
            .Select(i => $"{(i.Value == null ? "Rowset" : "Measure")}  {Label(i.Name, i.Id)}")
            .Concat(writers.OrderBy(d => d.Name, StringComparer.Ordinal).Select(d => $"Derivation  {Writer(d)}")));
    }

    public void Rowset(LineageItem item, LineageIndex index)
    {
        presenter.WriteInfo(Item(item));
        var rows = item.Rowset!;
        Children(index.Fields(rows).OrderBy(i => i.Name, StringComparer.Ordinal).Select(i => Label(i.Name, i.Id))
            .Concat(index.GroupMeasures(rows).Select(m => $"Measure  {Label(m.Name, m.Id)}"))
            .Concat(index.GroupDimensions(rows).Select(d => $"Available dimension  {DimensionLabel(d.Usage, d.Grain)}")));
    }

    private void Children(IEnumerable<string> children)
    {
        var lines = children.DefaultIfEmpty("(none)").ToArray();
        for (var i = 0; i < lines.Length; i++)
            presenter.WriteInfo((i == lines.Length - 1 ? "`-- " : "+-- ") + lines[i]);
    }

    private sealed record Step(LineageItem? Item, string Text, string? Alias = null, string Writer = "",
        bool IsSelection = false);

    private Dictionary<LineageItem, string> TraceNames(IEnumerable<LineageItem> items)
    {
        var names = items.Distinct().ToDictionary(item => item, item => ids ? Item(item) : Name(item));
        if (ids) return names;

        // Qualify only collisions in this trace, including leaves at the depth limit.
        foreach (var group in names.Keys.GroupBy(Name).Where(g => g.Count() > 1))
        {
            foreach (var scope in group.GroupBy(Item))
                foreach (var item in scope)
                    names[item] = scope.Count() == 1 ? scope.Key : $"{scope.Key} [{item.Id}]";
        }
        return names;
    }

    public void Trace(IEnumerable<LineageVisit> visits, LineageDirection direction, LineageIndex index)
    {
        var sources = direction == LineageDirection.Sources;
        var graph = visits.ToDictionary(v => v.Item);
        var start = graph.Values.Single(v => v.Depth == 1);
        var links = graph.Values.ToDictionary(v => v.Item, v => v.Branches.SelectMany(Links).Distinct().ToArray());
        var items = links.Values.SelectMany(steps => steps).Select(s => s.Item).OfType<LineageItem>();
        var names = TraceNames(items.Prepend(start.Item));
        presenter.WriteInfo(names[start.Item]);
        if (start.Branches.Count == 0)
        {
            presenter.WriteInfo(sources ? "  No derivation recorded." : "  No downstream contributions recorded.");
            return;
        }

        // The index chooses the shortest path to each item. Expand it once, even in a cycle.
        var expanded = new HashSet<LineageItem> { start.Item };
        var pending = new Stack<(LineageItem? Item, string Text, string Prefix, int Depth, bool Last)>();
        Push(start, "");
        while (pending.TryPop(out var next))
        {
            presenter.WriteInfo(next.Prefix + (next.Last ? "└── " : "├── ") + next.Text);
            if (next.Item is { } item && graph.TryGetValue(item, out var visit) &&
                visit.Depth == next.Depth && expanded.Add(item))
                Push(visit, next.Prefix + (next.Last ? "    " : "│   "));
        }

        void Push(LineageVisit visit, string prefix)
        {
            var children = links[visit.Item];
            var roles = children.ToLookup(child => child.Item);
            for (var i = children.Length - 1; i >= 0; i--)
            {
                var child = children[i];
                var text = child.Text;
                if (child.Item is { } item)
                {
                    text += names[item];
                    if (child.Alias is { } alias && (ids || item == visit.Item || roles[item].Count() > 1))
                        text += sources ? $" as {alias}" : $" (input as {alias})";
                }
                pending.Push((child.IsSelection ? null : child.Item, text + child.Writer, prefix, visit.Depth + 1,
                    i == children.Length - 1));
            }
        }

        IEnumerable<Step> Links(LineageBranch branch)
        {
            var writer = ids ? $" via {Writer(branch.Writer)}" : "";
            foreach (var input in branch.Inputs)
            {
                var item = sources ? input.Resolved : branch.Target;
                yield return item == null
                    ? new(null, Input(input) + writer)
                    : new(item, "", input.Occurrence?.Alias, writer);
            }
            var details = index.Explain(branch);
            foreach (var gap in details.ValueLimitations)
                yield return new(null, $"Limitation  {gap.Explanation}{writer}");
            foreach (var gap in index.Limitations(branch.Writer))
                yield return new(null, $"Limitation  {gap.Explanation}{writer}");
            if (!sources) yield break;
            foreach (var session in details.SessionInputs)
                yield return new(null, $"Session context  [{session.Key}]{writer}");
            if (branch.Inputs.Count != 0 || details.SessionInputs.Any() || details.ValueLimitations.Any()) yield break;
            if (details.Method == LineageMethod.ConditionalSelection)
            {
                foreach (var condition in details.Conditions)
                    yield return condition.Resolved == null
                        ? new(null, $"Selected by  {Input(condition)}{writer}")
                        : new(condition.Resolved, "Selected by  ", condition.Occurrence?.Alias, writer, IsSelection: true);
            }
            else if (details.Method == LineageMethod.GeneratedValue)
                yield return new(null, $"Generated value{writer}");
            else if (!index.Limitations(branch.Writer).Any())
                yield return new(null, $"No contributing inputs recorded.{writer}");
        }
    }

    public void Explain(LineageVisit visit, LineageIndex index, bool evidence)
    {
        presenter.WriteInfo(Item(visit.Item));
        if (evidence)
            foreach (var definition in index.Definitions(visit.Item)) Reference("  Definition", definition);
        if (visit.Branches.Count == 0) presenter.WriteInfo("  No derivation recorded.");
        foreach (var branch in visit.Branches)
        {
            var details = index.Explain(branch);
            presenter.WriteInfo($"  {Scope(branch.Writer.Workspace)} / {Writer(branch.Writer)}");
            if (branch.Deployment is { } deployment)
                presenter.WriteInfo($"    Implements  {Scope(deployment.Specification)} / {Label(branch.Output!.Value.Name, branch.Output.Value.Id)}");
            if (branch.Output != null) presenter.WriteInfo($"    Method  {Method(details.Method)}");
            if (details.Population is { } population) presenter.WriteInfo($"    Population  {Input(population)}");
            foreach (var session in details.SessionInputs)
                presenter.WriteInfo($"    Session key  [{session.Key}]");
            foreach (var input in branch.Inputs)
            {
                if (branch.Output != null && input.Declared.Value == null) continue;
                var role = branch.Output == null ? "Reads" : "From";
                presenter.WriteInfo($"    {role}  {Input(input)}");
            }
            var matches = details.Matches.ToArray();
            foreach (var (left, right) in matches) presenter.WriteInfo($"    Match  {Input(left)} = {Input(right)}");
            var rowConditions = details.RowConditions.ToArray();
            var groupedFilters = rowConditions.Where(c => c.Role == ConditionRole.Filter).SelectMany(c => c.Inputs);
            foreach (var filter in details.Filters.Except(groupedFilters))
                presenter.WriteInfo($"    Filter  {Input(filter)}");
            foreach (var key in details.Grouping) presenter.WriteInfo($"    Group by  {Input(key)}");
            foreach (var condition in details.Conditions) presenter.WriteInfo($"    Selection condition  {Input(condition)}");
            foreach (var condition in rowConditions)
            {
                // Direct matches have already been shown above.
                if (condition.Role == ConditionRole.Join && condition.TargetColumns.Count == 0 && condition.Inputs.Count == 2 &&
                    matches.Any(m => condition.Inputs.Contains(m.Left) && condition.Inputs.Contains(m.Right))) continue;
                var name = condition.Role switch
                {
                    ConditionRole.Join => "Join inputs",
                    ConditionRole.TargetMatch => "Target match",
                    ConditionRole.Action => "Action condition",
                    ConditionRole.Filter => "Filter",
                    ConditionRole.Distinct => "Distinct rows",
                    _ => throw new ArgumentOutOfRangeException()
                };
                var fields = condition.TargetColumns.Select(c => $"target.{c.Value.Name}")
                    .Concat(condition.Inputs.Select(Input));
                if (condition.Role == ConditionRole.Action && condition.Inputs.Count + condition.TargetColumns.Count == 0) continue;
                var prefix = $"    {name}  ";
                var indent = new string(' ', prefix.Length);
                foreach (var field in fields.DefaultIfEmpty(condition.Evidence.RecordId))
                {
                    presenter.WriteInfo(prefix + field);
                    prefix = indent;
                }
            }
            foreach (var gap in details.ValueLimitations) presenter.WriteInfo($"    Limitation  {gap.Explanation}");
            foreach (var (usage, grain) in details.Dimensions)
                presenter.WriteInfo($"    Dimension  {DimensionLabel(usage, grain)}");
            Limitations(index, branch.Writer);
            if (evidence)
                foreach (var reference in details.Evidence) Reference("    Evidence", reference);
        }
    }

    private static string DimensionLabel(DimensionUsage usage, AnalyticalAttribute? grain)
    {
        var role = usage.RoleName == null ? "" : $" as {usage.RoleName}";
        var level = grain == null ? "" : $" at {grain.Value.Name}";
        return $"{usage.Dimension.Rowset.Name}{role}{level}";
    }

    private static string Method(LineageMethod method) => method switch
    {
        LineageMethod.DirectCopy => "Direct copy",
        LineageMethod.ConditionalSelection => "Conditional selection",
        LineageMethod.GeneratedValue => "Generated value",
        LineageMethod.SessionContext => "Session context",
        LineageMethod.MeasureEvaluation => "Measure evaluation",
        LineageMethod.RowCount => "Row count",
        LineageMethod.Unspecified => "Not recorded",
        _ => method.ToString()
    };

    private void Limitations(LineageIndex index, Derivation writer)
    {
        foreach (var gap in index.Limitations(writer))
            presenter.WriteInfo($"    Limitation  {gap.Explanation}");
    }

    private void Reference(string role, DefinitionReference reference)
    {
        var revision = reference.WorkspaceRevision;
        presenter.WriteInfo($"{role}  {reference.EntityName} [{reference.RecordId}]");
        presenter.WriteInfo($"      {revision.Location} @ {revision.Revision}");
    }
}
