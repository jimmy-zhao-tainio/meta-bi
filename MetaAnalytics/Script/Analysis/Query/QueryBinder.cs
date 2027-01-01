using System.Globalization;
using static MetaAnalytics.Script.Analysis.Query.Expr;

namespace MetaAnalytics.Script.Analysis.Query;

internal sealed partial class QueryBinder
{
    private readonly AnalysisData data;
    private readonly Plan plan;
    private readonly Dictionary<(string Table, string Column), string> references = [];
    private readonly Dictionary<string, Declaration> defs;
    private readonly Dictionary<string, Term> formulas = new();
    private readonly Frame root = new();

    // A row retains both its coordinates and the expression that admits it.
    // Order can change independently of occurrence identity.
    private abstract record V;
    private sealed record Scalar(Expr E, Bag? MeanOf = null) : V;
    private sealed record Fields(Dictionary<string,V> Members, Expr? Key = null, Term[]? Labels = null,
        bool Parameter = false, string? Domain = null) : V;
    private enum SequenceOrder { Supplied, Ranked, Combined }
    private sealed record Bag(Item[] Rows, ItemShape? Element = null, SequenceOrder Order = SequenceOrder.Supplied) : V
    {
        internal string? Axis => Element?.Axis;
        internal string? Domain => Element?.Domain;
        internal Bag Project(Func<Item,V> read, ItemShape? element = null) => this with
        {
            Rows = Rows.Select(r => r with { Value = read(r) }).ToArray(),
            Element = element
        };
        internal Bag RequireCoordinate()
        {
            if (Domain != null && Axis == null)
                throw Fail($"Choose a role for members of '{Domain}' before evaluating a reading. Use 'by role in members'.");
            return this;
        }
    }
    // Resetting to all and supplying a set containing every member can admit
    // the same rows. Only the latter is an explicit restriction.
    private readonly record struct Filter(Bag Population, bool Cleared = false);
    private sealed record Item(V Value, Expr Keep, Expr? Address = null, Expr? Rank = null, Ordinal? Slot = null)
    {
        internal Expr? Position => Slot?.Value ?? Address;
    }
    private sealed record Frame
    {
        // A cell retains its report grain through coordinate changes and iteration.
        internal string[] Grouped { get; init; } = [];
        internal Dictionary<string, V> Members { get; init; } = new();
        internal Dictionary<string, Filter> Filters { get; init; } = new();
        internal Dictionary<string, Func<Frame,V>> Locals { get; init; } = new();
        internal Dictionary<(string Table, string Role),string> Paths { get; init; } = new();
        internal Dictionary<string,Term> Overrides { get; init; } = new();
        internal List<Bag> Tuples { get; init; } = new();
        internal Fields? Row { get; init; }
        internal Bag? Sequence { get; init; }
        internal Item? Current { get; init; }
        internal string? Iterator { get; init; }
        internal Frame At(string name, V value)
        {
            // The candidate occupies this role while being scored. Retaining
            // the older filter here would score the same group for every row.
            var next = this with { Members = new(Members) { [name] = value } };
            if (!Filters.ContainsKey(name)) return next;
            var filters = new Dictionary<string, Filter>(Filters);
            filters.Remove(name);
            return next with { Filters = filters };
        }
        internal Frame Let(string name, Func<Frame,V> value) => this with { Locals = new(Locals) { [name] = value } };
        // A lexical visit leaves all enclosing coordinates and field names alone.
        // Retain the occurrence separately so a sequence can revisit earlier items.
        internal Frame VisitItem(Bag bag, Item item, string variable) =>
            Let(variable, _ => item.Value) with { Sequence = bag, Current = item, Iterator = variable };
        internal Frame Enter(Bag bag, Item item)
        {
            var f = bag.Axis == null ? this : At(bag.Axis, item.Value);
            return f with { Row = item.Value as Fields, Sequence = bag, Current = item, Iterator = null };
        }
    }

    internal QueryBinder(MetaAnalyticsModel model, AnalysisData input)
    {
        plan = AnalysisReader.Read(model);
        data = ApplyBindings(model, input, plan.Choices);
        ValidateAssociations();
        defs = plan.Declarations.Where(d => d.Kind is Kind.Definition or Kind.Scenario or Kind.Ordering)
            .ToDictionary(d => d.Name);
        if (model.InputTableList.Count > 0)
        {
            references = TableModel.References(plan);
            var declared = model.TableList.Select(t => t.Name).ToHashSet(StringComparer.Ordinal);
            declared.UnionWith(model.AttributeList.Select(a => a.Table.Name + "." + a.Name));
            declared.UnionWith(references.Values);
            declared.UnionWith(defs.Keys);
            foreach (var name in data.Sums.Keys.Concat(data.Expressions.Keys).Concat(data.Constants.Keys).Concat(data.Properties.Keys))
                if (declared.Contains(name)) throw Fail($"The model already defines '{name}'.");
        }
        foreach (var (name, value) in data.Expressions) formulas.Add(name, Parse(value));
        foreach (var (axis, key) in data.Coordinates)
        {
            var dom = Domain(axis, root, false);
            var member = dom.Rows.SingleOrDefault(r => Equals(Cell(r.Value).Literal, AnalysisData.Cell(key).Literal));
            if (member == null) throw Fail($"Unknown {axis} member '{key}'.");
            root = root.At(axis, ((Fields)member.Value) with { Parameter = true });
        }
    }

    private Term Parse(string text)
    {
        var p = PlanParser.ParseDocument("model Query\nresult = " + text).Body;
        if (p.Declarations.Count != 1) throw Fail("Expected a single expression.");
        var term = p.Declarations.Single().Body;
        return references.Count == 0 ? term : Resolve(term, []);

        // Ad hoc expressions have no persisted symbol links. Resolve references
        // before any operator (selected, grouped, by, etc.) examines its arguments.
        Term Resolve(Term node, HashSet<string> outer)
        {
            if (node is Property field)
            {
                if (field.Subject is Symbol table && !outer.Contains(table.Name) &&
                    references.TryGetValue((table.Name, field.Name), out var role)) return new Symbol(role);
                return field with { Subject = Resolve(field.Subject, outer) };
            }
            if (node is not Call call) return node;
            var (op, args) = call;
            var locals = outer;
            if (op == "record") locals = new(outer);
            if ((op is "for" or "solve" || op is "first" or "last" && args.Count == 2) &&
                args.FirstOrDefault()?.Value is Symbol variable) locals = new(outer) { variable.Name };
            var bound = new List<Argument>(args.Count);
            foreach (var arg in args)
            {
                var scope = op == "for" && bound.Count == 1 ? outer : locals;
                bound.Add(arg with { Value = Resolve(arg.Value, scope) });
                if (op == "record" && arg.Name != null) locals.Add(arg.Name);
            }
            return call with { Arguments = bound };
        }
    }

    private static InvalidOperationException Fail(string reason) => new(reason);
    private static V S(Expr e) => new Scalar(e);
    private static Expr Cell(V value) => value switch
    {
        Scalar s => s.E, Fields { Key: { } key } => key,
        _ => throw Fail("Expected one scalar or a keyed member.")
    };
    private static Bag Many(V value) => value as Bag ?? throw Fail("Expected a population.");
    private static V Field(V value, string name) => value switch
    {
        Fields f when f.Members.TryGetValue(name, out var item) => item,
        Bag b => b.Project(r => Field(r.Value,name), b.Element?.Fields?.GetValueOrDefault(name)),
        _ => throw Fail($"Unknown field '{name}'.")
    };

    private static void Flatten(List<KeyValuePair<string,Expr>> dest, string name, V value)
    {
        if (value is Fields { Key: null } f)
            foreach (var (key, member) in f.Members) Flatten(dest, name + "." + key, member);
        else dest.Add(new(name, Cell(value)));
    }

    internal AnalysisQuery Select(string[] expressions)
    {
        List<KeyValuePair<string,Expr>> result = [];
        foreach (var text in expressions) Flatten(result, text, Eval(Parse(text), root));
        return new(result);
    }

    private static Expr Any(IEnumerable<Expr> predicates) => predicates.Aggregate(False, (a,b) => a.Or(b));
    private static Expr Plus(IEnumerable<Expr> terms) => terms.Aggregate(False, (a,b) => a + b);
    private static Expr Count(Bag b) => Plus(b.Rows.Select(r => If(r.Keep, True, False)));
    private static Expr Matches(V a, V b)
    {
        if (a is Fields { Key: null } f && b is Fields { Key: null } g && f.Members.Count == g.Members.Count)
            return f.Members.Values.Zip(g.Members.Values, Matches).Aggregate(True,(x,y) => x.And(y));
        return Cell(a).Eq(Cell(b));
    }
    private static Expr Contains(Bag b, V value)
    {
        // A literal member address in a numeric domain needs just its own
        // admission test. The result still depends on the native predicate.
        if (b.Axis != null && value is Scalar { E: {Op:Op.Literal,Literal: double id} } &&
            b.Rows.All(r => r.Value is Fields {Key: {Op:Op.Literal,Literal: double}}))
            return Any(b.Rows.Where(r => Equals(Cell(r.Value).Literal,id)).Select(r => r.Keep));
        return Any(b.Rows.Select(r => r.Keep.And(Matches(r.Value, value))));
    }
    private static Bag Where(Bag bag, Func<Item,Expr> test) => Restrict(bag, (r,_) =>
    {
        // Only a known true predicate admits an occurrence. In particular
        // an absent candidate must not poison the count of other matches.
        var predicate = test(r);
        return If(r.Keep, If(predicate.Missing(), False, predicate), False);
    });

    private static Bag Restrict(Bag bag, Func<Item,int,Expr> keep)
    {
        var rows = new Item[bag.Rows.Length];
        for (int i = 0; i < rows.Length; i++)
        {
            var r = bag.Rows[i];
            rows[i] = r with { Keep = keep(r,i), Slot = r.Slot?.Within(rows) };
        }
        return bag with { Rows = rows };
    }
    private static Expr[] Values(Bag b) => b.Rows.Select(r => If(r.Keep, Cell(r.Value), Null)).ToArray();
    private static Expr Reduce(string op, Bag b)
    {
        var values = Values(b);
        var present = values.Select(x => x.Missing().Not()).ToArray();
        if (op is "min" or "max")
            return values.Aggregate(Null, (a,x) => If(x.Missing(),a,If(a.Missing(),x,If(op == "min" ? x.Lt(a) : x.Gt(a),x,a))));
        var sum = Plus(values.Select(x => If(x.Missing(),False,x)));
        var number = Plus(present);
        return If(number.Gt(0), op == "mean" ? sum / number : sum, Null);
    }

    private string? RoleColumn(string table, string role, Frame f) =>
        f.Paths.GetValueOrDefault((table,role)) ?? data.Paths.GetValueOrDefault((table,role));

    private bool Filtered(string name, Frame f)
    {
        bool Restricted(string role) => f.Filters.TryGetValue(role, out var filter)
            ? !filter.Cleared : f.Members.ContainsKey(role) || data.Selections.ContainsKey(role);

        if (data.Roles.TryGetValue(name, out var role))
        {
            if (!data.Relations.ContainsKey(role.Table)) throw Fail($"Missing table '{role.Table}'.");
            return Restricted(name);
        }
        if (!plan.Declarations.Any(d => d.Kind == Kind.Input && d.Name == name && d.Body is not Symbol("Number")) ||
            !data.Relations.ContainsKey(name))
            throw Fail($"Expected a bound role or fact table input for '{name}'.");

        // Use the same routes as Table, even for an empty fact table.
        return data.Roles.Keys.Any(axis => Restricted(axis) && RoleColumn(name,axis,f) != null);
    }

    private Bag Table(string name, Frame f, string? axis = null, bool unfiltered = false)
    {
        if (!data.Relations.TryGetValue(name, out var table)) throw Fail($"Missing table '{name}'.");
        var domain = axis == null ? table.Domain : MemberDomain(axis);
        Compatible(domain, table.Domain);
        bool applyFilters = axis == null && !unfiltered && table.Domain == null;
        // Index constant joins introduced by enumerating the domain. Keep
        // caller parameters as native predicates, even for a detail request
        // where checking the coordinate is the entire operation.
        var restrictions = applyFilters
            ? f.Tuples.Select(t => (t.Rows, Read: TupleReader(name,t.Element,f))).ToArray() : [];
        var records = table.Rows.AsEnumerable();
        if (applyFilters)
            foreach (var (role,member) in f.Members)
            {
                if (!data.Roles.ContainsKey(role) || f.Filters.ContainsKey(role) ||
                    member is not Fields {Parameter: false, Key: {Op:Op.Literal,Literal: { } key}}) continue;
                var path = RoleColumn(name,role,f);
                if (path == null) continue;
                int slot = Array.IndexOf(table.Columns,path);
                if (slot >= 0) records = records.Where(r =>
                    Equals(ReferenceKey(name, role, path, AnalysisData.Cell(r[slot])).Literal, key));
            }
        return new(records.Select(row =>
        {
            var fields = table.Columns.Zip(row).ToDictionary(p => p.First, p => S(AnalysisData.Cell(p.Second)));
            var id = Cell(fields[table.Columns[0]]);
            var observation = new Fields(fields, id, Domain: domain);
            var keep = True;
            if (applyFilters)
            {
                foreach (var (tuples,read) in restrictions)
                    keep = keep.And(Any(tuples.Select(tuple => ((Fields)tuple.Value).Members.Aggregate(
                        tuple.Keep, (answer,p) => answer.And(Matches(p.Value,read(p.Key,observation)))))));
                foreach (var role in data.Roles.Keys)
                {
                    var path = RoleColumn(name,role,f);
                    if (path == null || !fields.TryGetValue(path, out var raw)) continue;
                    var foreign = S(ReferenceKey(name, role, path, Cell(raw)));
                    if (f.Filters.TryGetValue(role, out var filter)) keep = keep.And(Contains(filter.Population,foreign));
                    else if (f.Members.TryGetValue(role, out var member))
                    {
                        if (member is not Fields {Parameter: false, Key: {Op:Op.Literal,Literal:not null}})
                            keep = keep.And(Matches(member,foreign));
                    }
                    else if (selections.TryGetValue(role, out var selected))
                        keep = keep.And(Any(selected.Select(k => Cell(foreign).Eq(AnalysisData.Cell(k)))));
                }
            }
            return new Item(observation,keep);
        }).ToArray(), domain == null ? new ItemShape(SourceTable: name) : new ItemShape(axis,domain));
    }

    private string? MemberDomain(string role) =>
        data.Roles.TryGetValue(role, out var axis)
            ? (plan.Declarations.FirstOrDefault(d => d.Kind == Kind.Role && d.Name == role)?.Body as Symbol)?.Name ?? axis.Table
            : null;

    private Bag Domain(string name, Frame f, bool selected = true)
    {
        if (!data.Roles.TryGetValue(name, out var role)) throw Fail($"Missing role '{name}'.");
        var bag = Table(role.Table,f,name);
        return selected && selections.TryGetValue(name,out var keys)
            ? Where(bag, r => Any(keys.Select(k => Cell(r.Value).Eq(AnalysisData.Cell(k))))) : bag;
    }

    private Bag CurrentMembers(string name, Frame f)
    {
        // A replacement may reach outside the selection. Read identities from
        // the role's own domain, including members without any matching facts.
        if (f.Filters.TryGetValue(name, out var filter))
            return Where(Domain(name,f,false), r => Contains(filter.Population,S(Cell(r.Value))));
        if (f.Members.TryGetValue(name, out var member))
            return Where(Domain(name,f,false), r => Matches(r.Value,member));
        return Domain(name,f);
    }

    private readonly Dictionary<string,int> expanding = new();
    private V Name(string name, Frame f)
    {
        if (f.Locals.TryGetValue(name, out var local)) return local(f);
        if (f.Members.TryGetValue(name, out var member)) return member;
        if (f.Overrides.TryGetValue(name,out var replacement))
            return Eval(replacement, f with { Overrides = new() });
        if (defs.TryGetValue(name, out var definition))
        {
            if (definition.Parameters.Count != 0)
                throw Fail($"'{name}' requires {definition.Parameters.Count} argument(s).");
            return Eval(definition.Body,f with { Locals = new() });
        }
        if (formulas.TryGetValue(name, out var body))
        {
            if (!expanding.TryAdd(name,1)) throw Fail($"Circular host formula '{name}'.");
            try { return Eval(body,f); } finally { expanding.Remove(name); }
        }
        if (data.Constants.TryGetValue(name, out var constant)) return S(AnalysisData.Cell(constant));
        if (data.Sums.TryGetValue(name, out var sum))
            return AggregateColumn(sum.Table,sum.Column,f);
        if (data.Properties.TryGetValue(name, out var property))
            return Field(Name(property.Role,f),property.Column);
        // A candidate's fields are available in predicates after declared
        // bindings. A same-named attribute cannot replace a measure.
        if (f.Row != null && f.Row.Members.TryGetValue(name, out var field)) return field;
        if (data.Roles.ContainsKey(name)) return Domain(name,f);
        if (data.Relations.ContainsKey(name)) return Table(name,f);
        if (name == "dependencies" && data.Graph != null && f.Row != null) return DirectDependencies(f.Row);
        return name switch
        {
            "missing" => S(Null), "true" => S(True), "false" => S(False),
            _ => throw Fail($"Supply a binding for '{name}'.")
        };
    }

    private V AggregateColumn(string table, string column, Frame f) =>
        S(Reduce("sum",Many(Field(Table(table,f),column))));

    private int depth;
    private V Eval(Term term, Frame f)
    {
        if (++depth > 256) throw Fail("Cyclic or excessively deep query.");
        try
        {
            return term switch
            {
                Number n => S(double.Parse(n.Value, CultureInfo.InvariantCulture)),
                TextValue t => S(t.Value),
                Symbol s => Name(s.Name, f),
                Property p => Property(p,f),
                Call c => Apply(c,f),
                _ => throw Fail("Unknown query expression.")
            };
        }
        finally { depth--; }
    }

    private V Property(Property p, Frame f)
    {
        string? PathOf(Term t) => t switch
        {
            Symbol s when !f.Locals.ContainsKey(s.Name) => s.Name,
            Property q when PathOf(q.Subject) is { } path => path + "." + q.Name, _ => null
        };
        if (PathOf(p) is { } path && (data.Sums.ContainsKey(path) || data.Constants.ContainsKey(path) ||
            data.Relations.ContainsKey(path) || formulas.ContainsKey(path))) return Name(path,f);
        return Field(Eval(p.Subject,f),p.Name);
    }
}
