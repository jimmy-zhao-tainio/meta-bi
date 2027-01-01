namespace MetaAnalytics.Script.Analysis.Query;

internal sealed partial class QueryBinder
{
    private readonly Dictionary<string, HashSet<object>> catalogueKeys = new();
    private readonly Dictionary<string, object[]> selections = new();
    private readonly HashSet<(string Table, string Role, string Column)> checkedPaths = [];
    private readonly Dictionary<(string Table, string Role, string Column), Expr> fallbackKeys = new();

    private static AnalysisData ApplyBindings(MetaAnalyticsModel model, AnalysisData input, IReadOnlyList<RoleChoice> choices)
    {
        if (choices.Count == 0) return input;
        var data = new AnalysisData(input);
        foreach (var choice in choices)
        {
            var role = choice.Role;
            if (choice.Unresolved) throw Fail($"The application of role '{role}' is unresolved.");
            if (data.Roles.ContainsKey(role) || data.Paths.Keys.Any(p => p.Role == role))
                throw Fail($"The application already binds '{role}'. Supply observations without a host role or link.");
            // AnalysisData uses column zero as occurrence identity. In a saved
            // catalogue that identity must be the actual modeled key.
            var domain = model.AnalysisRoleDomainList.Single(d => d.AnalysisRole.AnalysisSymbol.Name == role).Table;
            var key = model.AttributeList.Single(a => a.Table == domain && a.IsKey == "true");
            if (data.Relations.TryGetValue(choice.Domain, out var catalogue) && catalogue.Columns[0] != key.Name)
                throw Fail($"Catalogue '{choice.Domain}' must start with its declared key '{key.Name}'.");
            data.Roles.Add(role, new(choice.Domain, choice.Independent));
            foreach (var route in choice.Routes)
            {
                if (route.UnknownMember is { } member)
                    data.Link(route.Table, role, route.Column, member);
                else data.Link(route.Table, role, route.Column);
            }
        }

        // An input can share the measure's symbol, or the analysis can use
        // the measure directly. In both cases the model supplies its source.
        var sums = model.SumAggregateFunctionList.Select(a => a.AggregateFunction).ToHashSet();
        foreach (var link in model.AnalysisMeasureList)
        {
            var measure = link.Measure;
            var name = link.AnalysisSymbol.Name;
            if (measure.AggregateFunction is not { } fn || !sums.Contains(fn) ||
                measure.SourceAttribute is not { } column) continue;
            var binding = (column.Table.Name, column.Name);
            if (data.Constants.ContainsKey(name) || data.Expressions.ContainsKey(name) || data.Properties.ContainsKey(name)
                || data.Sums.TryGetValue(name, out var supplied) && supplied != binding)
                throw Fail($"The application reads '{name}' from sum({column.Table.Name}.{column.Name}).");
            data.Sums[name] = binding;
        }
        return data;
    }

    private Expr ReferenceKey(string table, string role, string column, Expr raw) =>
        fallbackKeys.TryGetValue((table, role, column), out var fallback) &&
            !Catalogue(role).Contains(raw.Literal!) ? fallback : raw;

    // Both observing a pair and reading a measure at that pair require the
    // roles' paths on the particular source. Resolve them before visiting any
    // rows, including when a filter leaves no observations.
    private Func<string,V,V> TupleReader(string? table, ItemShape? item, Frame f)
    {
        var routes = new Dictionary<string,(string Role,string Column)>();
        if (item?.Fields is { } fields)
            foreach (var (name, field) in fields)
            {
                if (field?.Axis is not { } role)
                {
                    if (field?.Domain != null) throw Fail($"Choose a role for tuple field '{name}'.");
                    continue;
                }
                if (table == null || RoleColumn(table,role,f) is not { } column)
                    throw Fail($"Reading a tuple requires a route from '{table ?? "the source"}' to role '{role}'.");
                routes.Add(name,(role,column));
            }
        return (name, row) => routes.TryGetValue(name, out var route)
            ? S(ReferenceKey(table!,route.Role,route.Column,Cell(Field(row,route.Column))))
            : Field(row,name);
    }

    private HashSet<object> Catalogue(string role)
    {
        if (!data.Roles.TryGetValue(role, out var axis)) throw Fail($"Missing role '{role}'.");
        if (!catalogueKeys.TryGetValue(axis.Table, out var keys))
        {
            if (!data.Relations.TryGetValue(axis.Table, out var table)) throw Fail($"Missing table '{axis.Table}'.");
            keys = table.Rows.Select(row => AnalysisData.Cell(row[0]).Literal!).ToHashSet();
            catalogueKeys.Add(axis.Table, keys);
        }
        return keys;
    }

    private void ValidateAssociations()
    {
        // Check the whole supplied relation, before any report or selection can
        // hide an unmatched observation from a member-by-member calculation.
        foreach (var ((table, role), column) in data.Paths)
            ValidatePath(table, role, column);
        foreach (var (role, supplied) in data.Selections)
        {
            var keys = Catalogue(role);
            selections.Add(role, supplied.Where(k => keys.Contains(AnalysisData.Cell(k).Literal!)).ToArray());
        }
        foreach (var role in data.Roles.Keys) Catalogue(role);
    }

    private void ValidatePath(string table, string role, string column)
    {
        if (!checkedPaths.Add((table, role, column))) return;
        var keys = Catalogue(role);
        var axis = data.Roles[role];
        if (axis.Independent) throw Fail($"Independent role '{role}' cannot use '{table}.{column}'.");
        if (!data.Relations.TryGetValue(table, out var source))
            throw Fail($"Missing table '{table}' for role '{role}'.");
        int slot = Array.IndexOf(source.Columns, column);
        if (slot < 0) throw Fail($"Missing relationship key '{table}.{column}' for role '{role}'.");
        if (data.UnknownMembers.TryGetValue((table, role, column), out var member))
        {
            var fallback = AnalysisData.Cell(member);
            if (!keys.Contains(fallback.Literal!))
                throw Fail($"The unknown member '{member}' for '{table}.{column}' must exist in '{axis.Table}'.");
            fallbackKeys.Add((table, role, column), fallback);
            return;
        }
        foreach (var row in source.Rows)
            if (!keys.Contains(AnalysisData.Cell(row[slot]).Literal!))
                throw Fail($"'{table}.{column}' at occurrence '{row[0]}' references '{row[slot] ?? "null"}' " +
                    $"outside catalogue '{axis.Table}' for role '{role}'.");
    }
}
