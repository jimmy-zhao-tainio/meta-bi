using System.Globalization;

namespace MetaAnalytics.Script;

internal sealed partial class ScriptModelBuilder(MetaAnalyticsModel model, Module module)
{
    private readonly Dictionary<string, Table> tables = new(StringComparer.Ordinal);
    private readonly HashSet<TableKind> facts = model.FactTableList.Select(f => f.TableKind).ToHashSet();
    private readonly Dictionary<Table, int> ordinals = [];
    private readonly Dictionary<(Table Table, string Column), Attribute> columns = [];
    private readonly Dictionary<string, Definition> declarations = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Measure> measures = new(StringComparer.Ordinal);
    private readonly HashSet<string> generated = new(StringComparer.Ordinal);
    private readonly HashSet<string> visiting = new(StringComparer.Ordinal);
    private readonly List<(object Row, Action Insert, Action Undo)> additions = [];
    private readonly Dictionary<object, HashSet<string>> ids = [];
    private AnalyticsModel owner = null!;
    private TableKind? fact;

    // Keep references to existing workspace objects canonical. A failure at any point in
    // parsing, name resolution or graph construction leaves the supplied model untouched.
    private T Add<T>(List<T> rows, T row, Func<T, string> key) where T : class
    {
        if (!ids.TryGetValue(rows, out var keys))
            ids[rows] = keys = new HashSet<string>(rows.Select(key), StringComparer.Ordinal);
        if (!keys.Add(key(row)))
            throw module.Name.Error($"Workspace identity '{key(row)}' already exists.");
        additions.Add((row, () => rows.Add(row), () => rows.RemoveAt(rows.Count - 1)));
        return row;
    }

    internal void Apply(Action? bindAnalysis = null, IReadOnlySet<string>? applicationDomains = null)
    {
        bool fresh = model.AnalyticsModelList.Count == 0;
        var name = module.Name.Text;
        if (fresh)
            owner = Add(model.AnalyticsModelList, new AnalyticsModel
                { Id = "model:" + Escape(name), Name = name }, x => x.Id);
        else
        {
            var matches = model.AnalyticsModelList.Where(m => m.Name == name).ToArray();
            if (matches.Length != 1)
                throw module.Name.Error($"Expected exactly one analytics model named '{name}' in this workspace.");
            owner = matches[0];
        }

        foreach (var table in model.TableList.Where(t => t.AnalyticsModel == owner && facts.Contains(t.TableKind)))
            if (!tables.TryAdd(table.Name, table))
                throw module.Name.Error($"Ambiguous source '{table.Name}'.");
        foreach (var column in model.AttributeList.Where(a => a.Table.AnalyticsModel == owner && facts.Contains(a.Table.TableKind)))
            if (!columns.TryAdd((column.Table, column.Name), column))
                throw module.Name.Error($"Ambiguous column '{column.Table.Name}.{column.Name}'.");
        foreach (var measure in model.MeasureList.Where(m => m.Table.AnalyticsModel == owner))
            if (!measures.TryAdd(measure.Name, measure))
                throw module.Name.Error($"Ambiguous measure '{measure.Name}'.");

        foreach (var d in module.Definitions)
            if (measures.ContainsKey(d.Name.Text) || !declarations.TryAdd(d.Name.Text, d))
                throw d.Name.Error($"Measure '{d.Name.Text}' is already defined.");

        IndexPopulations();
        IndexOrders();
        BindDomains();
        BindCalendars();
        foreach (var source in module.Sources)
        {
            if (tables.ContainsKey(source.Name.Text) || domains.ContainsKey(source.Name.Text)
                || model.TableList.Any(t => t.AnalyticsModel == owner && t.Name == source.Name.Text))
                throw source.Name.Error($"Source '{source.Name.Text}' is already defined.");
            BindSource(source, CreateTable(source.Name));
        }
        foreach (var domain in module.Domains)
            if (!links.Keys.Any(pair => pair.Domain == domains[domain.Name.Text]) &&
                applicationDomains?.Contains(domain.Name.Text) != true)
                throw domain.Name.Error("A new domain must have a role bound to a source.");

        // A shorthand module declares its decimal inputs by first occurrence.
        // Never create a field from a misspelling against an explicit or existing schema.
        foreach (var d in module.Definitions)
        {
            if (d.Role is Token role && d.Body is not (Choice { Left: RowCount } or Reference))
                throw role.Error("A role on a measure declaration requires a keyed score.");
            BindInputs(d.Body, fresh && module.Sources.Count == 0);
        }

        foreach (var d in module.Definitions) Resolve(d.Name);
        foreach (var p in module.Populations) ResolvePopulation(p.Name, 0);
        foreach (var order in module.Orders) ResolveOrder(order.Name, 0);
        if (module.Populations.Count != 0)
        {
            var counts = new OccurrenceCounts(model, additions.Select(a => a.Row));
            foreach (var p in module.Populations)
                if (!counts.Accepts(populations[p.Name.Text].Occurrences))
                    throw p.Occurrences.Error("An occurrence measure must supply non-negative integer counts or missing values.");
        }
        foreach (var addition in additions) addition.Insert();
        if (bindAnalysis == null) return;
        try { bindAnalysis(); }
        catch
        {
            for (int i = additions.Count - 1; i >= 0; --i) additions[i].Undo();
            throw;
        }
    }

    private static string Escape(string name) => Uri.EscapeDataString(name);

    private Table CreateTable(Token name)
    {
        var kindId = owner.Id + ":by:fact";
        fact ??= facts.Count == 1 ? facts.Single() : facts.SingleOrDefault(f => f.Id == kindId);
        if (fact == null)
        {
            fact = Add(model.TableKindList, new TableKind { Id = kindId }, x => x.Id);
            Add(model.FactTableList, new FactTable { Id = fact.Id + ":type", TableKind = fact }, x => x.Id);
        }
        var table = new Table
        {
            Id = owner.Id + ":table:" + Escape(name.Text),
            Name = name.Text, AnalyticsModel = owner, TableKind = fact
        };
        tables.Add(table.Name, table);
        return Add(model.TableList, table, x => x.Id);
    }

    private Attribute AddColumn(Table table, Token name, string dataType, bool key, bool nullable)
    {
        if (key && nullable) throw name.Error("A key cannot be nullable.");
        var ordinal = ordinals[table] = ordinals.GetValueOrDefault(table) + 10;
        var column = new Attribute
        {
            Id = table.Id + ":attribute:" + Escape(name.Text), Name = name.Text, Table = table,
            DataTypeId = dataType, IsNullable = nullable ? "true" : "false", IsKey = key ? "true" : null,
            Ordinal = ordinal.ToString(CultureInfo.InvariantCulture)
        };
        if (!columns.TryAdd((table, name.Text), column))
            throw name.Error($"Column '{table.Name}.{name.Text}' is already defined.");
        return Add(model.AttributeList, column, x => x.Id);
    }

    private static bool IsScalar(string name) =>
        name is "Decimal" or "Int32" or "Int64" or "String" or "Date" or "Boolean" or "Double" or "Int" or "Text";

    private static string TypeId(Token type) => type.Text switch
    {
        "Int" => "meta:type:Int64",
        "Text" => "meta:type:String",
        _ when IsScalar(type.Text) => "meta:type:" + type.Text,
        _ => throw type.Error($"Unsupported column type '{type.Text}'.")
    };

    private void BindInputs(Expression e, bool shorthand, int depth = 0)
    {
        if (depth > Expression.MaxDepth) throw e.At.Error("Expression nested too deeply.");
        switch (e)
        {
            case Aggregate a:
                if (!tables.TryGetValue(a.Table.Text, out var table))
                {
                    if (!shorthand) throw a.Table.Error($"Unknown source '{a.Table.Text}'.");
                    table = CreateTable(a.Table);
                }
                if (!columns.ContainsKey((table, a.Column.Text)))
                {
                    if (!shorthand) throw a.Column.Error($"Unknown column '{table.Name}.{a.Column.Text}'.");
                    AddColumn(table, a.Column, "meta:type:Decimal", false, false);
                }
                break;
            case Arithmetic op:
                BindInputs(op.Left, shorthand, depth + 1);
                BindInputs(op.Right, shorthand, depth + 1);
                break;
            case Choice c:
                BindInputs(c.Left, shorthand, depth + 1);
                BindInputs(c.Right, shorthand, depth + 1);
                BindInputs(c.Yes, shorthand, depth + 1);
                if (c.No != null) BindInputs(c.No, shorthand, depth + 1);
                break;
        }
    }

    private Measure Resolve(Token name, int depth = 0)
    {
        if (measures.TryGetValue(name.Text, out var found)) return found;
        if (!declarations.TryGetValue(name.Text, out var d))
            throw name.Error($"Unknown measure '{name.Text}'.");
        if (!visiting.Add(name.Text)) throw name.Error($"Measure dependency cycle at '{name.Text}'.");
        if (depth > 256) throw name.Error("Measure dependency chain too deep.");
        var home = d.Table is Token t ? tables.GetValueOrDefault(t.Text)
            ?? throw t.Error($"Unknown fact source '{t.Text}'.") : null;
        if (d.Body is Reference && d.Role == null)
            throw d.Body.At.Error("A measure alias has no independent analytical definition.");
        int sequence = 0;
        Measure Bind(Expression e, int level)
        {
            bool root = level == 0;
            if (e is Reference r && !(root && d.Role != null))
            {
                if (!r.ById) return Resolve(r.Name, depth + level);
                return model.MeasureList.SingleOrDefault(m => m.Id == r.Name.Text && m.Table.AnalyticsModel == owner)
                    ?? throw r.Name.Error($"Unknown measure identity '{r.Name.Text}' in '{owner.Name}'.");
            }

            var label = root ? d.Name.Text : GeneratedName(d.Name.Text, ref sequence);
            var m = new Measure { Id = owner.Id + ":measure:" + Escape(label), Name = label,
                IsHidden = !root || d.Hidden ? "true" : null };
            var target = root ? home : null;
            switch (e)
            {
                case Aggregate a:
                    var source = tables[a.Table.Text];
                    if (target != null && target != source)
                        throw a.At.Error("An aggregate must belong to its source table.");
                    var field = columns[(source, a.Column.Text)];
                    if (a.Function.Text is "count" or "distinct") AddCount(m, a, field);
                    else AddAggregate(m, a, field);
                    break;
                case Integer i:
                    m.Table = home ?? (tables.Count == 1 ? tables.Values.Single()
                        : throw i.At.Error("Specify a home table with 'name on table = ...' for this constant."));
                    Add(model.MeasureConstantList, new MeasureConstant
                        { Id = m.Id + ":constant", Measure = m, IntegerValue = i.Value.Text }, x => x.Id);
                    break;
                case Arithmetic op:
                    var left = Bind(op.Left, level + 1);
                    var right = Bind(op.Right, level + 1);
                    m.Table = target ?? left.Table;
                    AddArithmetic(m, op.Op.Text, left, right);
                    break;
                case PeerReading peer:
                    AddPeer(m, peer, Resolve(peer.Score, depth + level + 1), target);
                    break;
                case DomainReading reading:
                    AddDomainReading(m, reading, Resolve(reading.Source, depth + level + 1), target,
                        reading.Score is Token score ? Resolve(score, depth + level + 1) : null);
                    break;
                case CalendarReading reading:
                    AddCalendarReading(m, reading, Resolve(reading.Source, depth + level + 1), target);
                    break;
                case PopulationReading selection:
                    var operand = Resolve(selection.Source, depth + level + 1);
                    var population = ResolvePopulation(selection.Population, depth + level + 1);
                    AddPopulationReading(m, selection, operand, population, target);
                    break;
                case OrderLocation location:
                    AddLocation(m, location, ResolveOrder(location.Order, depth + level + 1), target);
                    break;
                case OrderValue item:
                    AddOrderValue(m, item, ResolveOrder(item.Order, depth + level + 1),
                        Resolve(item.Source, depth + level + 1), target);
                    break;
                case Reference count when d.Role is Token key:
                    var publicCount = Bind(count, level + 1);
                    var raw = distinctCounts.GetValueOrDefault(publicCount) ?? ScriptRelationships.DistinctSource(model, publicCount);
                    if (raw == null)
                        throw count.At.Error("A keyed reference requires a distinct count. For a sum, specify the score on empty input.");
                    AddScore(m, key, raw, target);
                    break;
                case Choice { Left: RowCount rows, Op.Text: "=", Right: Integer { Value.Text: "0" },
                        Yes: Integer { Value.Text: "0" }, No: Reference reference } when root:
                    if (d.Role is not Token role)
                        throw d.Name.Error($"Specify the subject explicitly with '{m.Name} by role = ...'.");
                    var sum = Bind(reference, level + 1);
                    if (!tables.TryGetValue(rows.Table.Text, out var table) || sum.Table != table ||
                        sum.SourceAttribute?.Table != table || sum.AggregateFunction == null || !sums.Contains(sum.AggregateFunction))
                        throw rows.Table.Error($"A keyed score needs a sum on the fact source '{rows.Table.Text}'.");
                    AddScore(m, role, sum, target);
                    break;
                case RowCount:
                    throw e.At.Error("Counting source rows is supported in 'if count(source) = 0 then 0 else measure'.");
                case Choice c:
                    var lhs = Bind(c.Left, level + 1);
                    var rhs = Bind(c.Right, level + 1);
                    var yes = Bind(c.Yes, level + 1);
                    m.Table = target ?? yes.Table;
                    AddChoice(m, c.Op.Text, lhs, rhs, yes, c.No == null ? null : Bind(c.No, level + 1));
                    break;
                default: throw e.At.Error("Expected an analytical definition.");
            }
            // Generated operands belong to the graph, outside this module's lexical scope.
            if (root) measures.Add(label, m);
            return Add(model.MeasureList, m, x => x.Id);
        }
        var result = Bind(d.Body, 0);
        visiting.Remove(name.Text);
        return result;
    }

    internal static string OperandName(string stem, int sequence) => $"{stem} ({sequence})";

    private string GeneratedName(string stem, ref int sequence)
    {
        string label;
        do { label = OperandName(stem, ++sequence); }
        while (declarations.ContainsKey(label) || measures.ContainsKey(label) || !generated.Add(label));
        return label;
    }
}
