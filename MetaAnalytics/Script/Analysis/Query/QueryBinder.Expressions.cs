using static MetaAnalytics.Script.Analysis.Query.Expr;

namespace MetaAnalytics.Script.Analysis.Query;

internal sealed partial class QueryBinder
{
    private V Invoke(Declaration fn, List<Argument> args, Frame caller)
    {
        if (args.Count != fn.Parameters.Count)
            throw Fail($"'{fn.Name}' expects {fn.Parameters.Count} argument(s).");
        var locals = new Dictionary<string,Func<Frame,V>>();
        for (int i = 0; i < args.Count; i++)
        {
            var arg = args[i];
            var formal = arg.Name == null ? fn.Parameters[i] : fn.Parameters.Find(p => p.Name == arg.Name);
            if (formal == null || locals.ContainsKey(formal.Name))
                throw Fail($"Invalid argument '{arg.Name ?? fn.Parameters[i].Name}' for '{fn.Name}'.");

            // Both forms use the caller's lexical names. A value also keeps
            // its caller's coordinates, including each member's admission test.
            if (formal.Type is "value" or "Value")
            {
                var captured = Eval(arg.Value, caller);
                if (captured is not (Scalar { E.MayBeText: false } or Bag { Domain: not null }))
                    throw Fail($"'{formal.Name}' requires a number or a set of role members.");
                locals.Add(formal.Name, _ => captured);
            }
            else locals.Add(formal.Name, at => Eval(arg.Value, at with { Locals = caller.Locals }));
        }
        return Eval(fn.Body,caller with { Locals = locals });
    }

    private V Apply(Call call, Frame f)
    {
        var (op,args) = call;
        Term T(int i) => args[i].Value;
        V A(int i) => Eval(T(i),f);
        Expr X(int i) => Cell(A(i));
        if (defs.TryGetValue(op,out var fn) && fn.Parameters.Count != 0) return Invoke(fn,args,f);
        switch (op)
        {
            case "+": return args.Count == 1 ? A(0) : S(X(0) + X(1));
            case "-": return args.Count == 1 ? S(-X(0)) : S(X(0) - X(1));
            case "*": return S(X(0) * X(1));
            case "/": return S(X(0) / X(1));
            case "^": return S(X(0).Pow(X(1)));
            case "percent": return S(X(0) / 100);
            case "and": return S(X(0).And(X(1)));
            case "or": return S(X(0).Or(X(1)));
            case "not": return S(X(0).Not());
            case "&": return S(new Expr(Op.Concat,X(0),X(1)));
            case "=": return S(Matches(A(0),A(1)));
            case "!=": return S(Matches(A(0),A(1)).Not());
            case "<": return S(X(0).Lt(X(1)));
            case ">": return S(X(0).Gt(X(1)));
            case "<=": return S(X(0).Gt(X(1)).Not());
            case ">=": return S(X(0).Lt(X(1)).Not());
            case "if": return S(If(X(0),X(1),X(2)));
            case "tuple": case "record":
                var fields = new Dictionary<string,V>();
                var local = f;
                for (int i=0; i<args.Count; i++)
                {
                    var expression = T(i);
                    var captured = local;
                    var item = Eval(expression, captured);
                    var name = args[i].Name ?? (op == "record" && expression is Symbol id ? id.Name :
                        (i+1).ToString(System.Globalization.CultureInfo.InvariantCulture));
                    fields.Add(name,item);
                    // Reuse a computed field at the same coordinate. A scoped
                    // sibling reference must retain its lexical environment,
                    // but read the field under the caller's coordinates.
                    if (op == "record") local = local.Let(name, at =>
                    {
                        var next = at with { Locals = captured.Locals };
                        return next == captured ? item : Eval(expression, next);
                    });
                }
                return new Fields(fields, Labels: op == "tuple" ? args.Select(a => a.Value).ToArray() : null);
            case "for":
                var variable = ((Symbol)T(0)).Name;
                var source = Many(A(1));
                // Identity preserves the complete view, including ties and the
                // type of an empty population. Other projections produce values.
                if (T(2) is Symbol iterator && iterator.Name == variable) return source;
                return new Bag(source.Rows.Select(row => row with
                {
                    Value = Eval(T(2), f.VisitItem(source,row,variable))
                }).ToArray());
            case "scope": return Scope(call,f);
            case "grouped":
                if (args is not [{ Name: null, Value: Symbol axis }] || f.Locals.ContainsKey(axis.Name))
                    throw Fail("Grouped requires a role.");
                if (!data.Roles.TryGetValue(axis.Name, out var binding)) throw Fail($"Missing role '{axis.Name}'.");
                if (!data.Relations.ContainsKey(binding.Table)) throw Fail($"Missing table '{binding.Table}'.");
                return S(f.Grouped.Contains(axis.Name) ? True : False);
            case "previous":
                return T(0) is Symbol role ? Previous(role.Name,f) : throw Fail("Previous requires a role.");
            case "by":
                var group = Population(T(1),f);
                return new Bag(group.Rows.Select(r => new Item(Eval(T(0), f.Enter(group,r)),r.Keep)).ToArray());
            case "selected": return Domain(((Symbol)T(0)).Name,f);
            case "current" when defs.GetValueOrDefault(op)?.IsCallable != true:
                if (args is not [{ Name: null, Value: Symbol coordinate }] || f.Locals.ContainsKey(coordinate.Name))
                    throw Fail("Current requires a role.");
                return CurrentMembers(coordinate.Name,f);
            case "filtered" when defs.GetValueOrDefault(op)?.IsCallable != true:
                if (args is not [{ Name: null, Value: Symbol subjectName }] || f.Locals.ContainsKey(subjectName.Name))
                    throw Fail("Filtered requires a role or fact table input.");
                return S(Filtered(subjectName.Name,f) ? True : False);
            case "where":
                var subject = A(0);
                if (subject is Bag set)
                    return Where(set.RequireCoordinate(),r => Cell(Eval(T(1),f.Enter(set,r))));
                return S(If(X(1),Cell(subject),Null));
            case "of":
                var target = Many(A(0));
                var origins = Many(A(1));
                var key = data.Relations[((Symbol)T(0)).Name].Columns[0];
                return Where(target,t => Any(origins.Rows.Select(o => o.Keep.And(Matches(t.Value,Field(o.Value,key))))));
            case "intersect": case "except": case "union":
                var left = Many(A(0));
                var right = Many(A(1));
                Compatible(left, right);
                var axisName = left.Axis == right.Axis ? left.Axis : null;
                var members = op == "union" ? new Bag([..left.Rows,..right.Rows]) :
                    Where(left,r => op == "except" ? Contains(right,r.Value).Not() : Contains(right,r.Value));
                return Distinct(members with { Axis = axisName, Domain = left.Domain ?? right.Domain });
            case "distinct": return Distinct(Many(A(0)));
            case "in": return In(T(0),T(1),f);
            case "cross":
                var a = Population(T(0),f);
                var b = Population(T(1),f);
                if (a.Axis == null || b.Axis == null || a.Axis == b.Axis)
                    throw Fail("A cross product requires two distinct roles.");
                return new Bag((from l in a.Rows from r in b.Rows select new Item(
                    new Fields(new() { [a.Axis!] = l.Value, [b.Axis!] = r.Value }),l.Keep.And(r.Keep))).ToArray());
            case "count": return S(Count(Many(A(0))));
            case "mean":
                var sample = Many(A(0));
                return new Scalar(Reduce(op,sample),sample);
            case "sum": case "min": case "max": return S(Reduce(op,Many(A(0))));
            case "empty": return S(Count(Many(A(0))).Eq(0));
            case "any":
                var terms = Many(A(0));
                return S(Any(terms.Rows.Select(r => r.Keep.And(Cell(r.Value)))));
            case "known": return Where(Many(A(0)),r => Cell(r.Value).Missing().Not());
            case "missing":
                var itemValue = A(0);
                return itemValue is Bag values ? new Bag(values.Rows.Select(r => r with { Value = S(Cell(r.Value).Missing()) }).ToArray())
                    : S(Cell(itemValue).Missing());
            case "top": case "bottom": case "ordered": return Order(call,f);
            case "place": case "position": case "occurrence": case "first": case "last": case "over":
                return Navigate(call,f);
            case "original": return Eval(T(0),f with { Overrides = new() });
            default: return Extension(call,f);
        }
    }

    private static void Compatible(Bag first, Bag second) => Compatible(first.Domain,second.Domain);

    private static void Compatible(string? first, string? second)
    {
        if (first != null && second != null && first != second)
            throw Fail($"Incompatible member domains '{first}' and '{second}'.");
    }

    private Bag Population(Term term, Frame f)
    {
        if (term is Symbol name && !f.Locals.ContainsKey(name.Name) && data.Roles.ContainsKey(name.Name))
            return Domain(name.Name,f);
        if (term is Call {Operation:"in",Arguments:[{Value: Symbol axis},var selected]})
        {
            var all = Domain(axis.Name,f);
            var allowed = Many(Eval(selected.Value,f));
            Compatible(all, allowed);
            return Where(all,r => Contains(allowed,r.Value));
        }
        return Many(Eval(term,f)).RequireCoordinate();
    }

    private static Bag Distinct(Bag b) => b with { Rows = b.Rows.Select((r,i) =>
        r with { Keep = r.Keep.And(Any(b.Rows.Take(i).Select(p => p.Keep.And(Matches(p.Value,r.Value)))).Not()) }).ToArray() };

    private V In(Term lhs, Term rhs, Frame f)
    {
        if (rhs is Call { Operation: "..", Arguments: [var low,var high] })
        {
            var value = Cell(Eval(lhs,f));
            return S(value.Lt(Cell(Eval(low.Value,f))).Or(value.Gt(Cell(Eval(high.Value,f)))).Not());
        }
        var source = Many(Eval(rhs,f));
        if (lhs is Call {Operation:"distinct",Arguments:[{Value:Call {Operation:"tuple"} tuple}]})
        {
            var fields = tuple.Arguments.Select(x => ((Symbol)x.Value).Name).ToArray();
            return Distinct(new Bag(source.Rows.Select(r => new Item(
                new Fields(fields.ToDictionary(n=>n,n=>Field(r.Value,n))),r.Keep)).ToArray()));
        }
        var candidate = Eval(lhs,f);
        if (candidate is Fields member) Compatible(source.Domain,member.Domain);
        return S(Contains(source,candidate));
    }

    // A predecessor follows the integer identities of the whole domain.
    // Keep this index separate from occurrence order and report ranking.
    private readonly Dictionary<string, (Fields Missing, Dictionary<double,V> ByKey)> predecessors = new();

    private V Previous(string role, Frame f)
    {
        if (!predecessors.TryGetValue(role, out var index))
        {
            var domain = Domain(role,f,false);
            var table = data.Relations[data.Roles[role].Table];
            // Dates and booleans also lower to numbers. Check the original identities.
            if (table.Rows.Any(row => row[0] is not (byte or short or int or long)))
                throw Fail($"Previous requires an ordered integer key for '{role}'.");
            index = (new Fields(table.Columns.ToDictionary(name => name, _ => S(Null)), Null, Domain: domain.Domain), new());
            V prior = index.Missing;
            foreach (var row in domain.Rows.OrderBy(r => (double)Cell(r.Value).Literal!))
            {
                index.ByKey.Add((double)Cell(row.Value).Literal!, prior);
                prior = row.Value;
            }
            predecessors.Add(role,index);
        }

        var current = Name(role,f);
        if (current is Bag) throw Fail("Previous requires one current member on its role.");
        if (index.ByKey.Count == 0) return index.Missing;
        var anchor = Cell(current);
        if (anchor.Op == Op.Literal)
            return anchor.Literal is double key && index.ByKey.TryGetValue(key,out var member) ? member : index.Missing;

        // A report ordered by a measure chooses its current member on the server.
        // Project the whole predecessor there, including its member attributes.
        return Pick(new Bag(index.ByKey.Select(p => new Item(p.Value,True,p.Key)).ToArray()),anchor);
    }

    private static V GuardReading(V value, Expr present)
    {
        Expr Read(Expr e) => If(present,e,Null);
        Bag Rows(Bag b) => b with { Rows = b.Rows.Select(r => r with { Keep = present.And(r.Keep) }).ToArray() };
        return value switch
        {
            Scalar s => new Scalar(Read(s.E), s.MeanOf == null ? null : Rows(s.MeanOf)),
            Fields fields => fields with
            {
                Members = fields.Members.ToDictionary(p => p.Key, p => GuardReading(p.Value,present)),
                Key = fields.Key == null ? null : Read(fields.Key)
            },
            Bag bag => Rows(bag),
            Tree t => t with { Nodes = Rows(t.Nodes) },
            Normal n => new Normal(Read(n.Mean),Read(n.Spread)),
            _ => throw Fail("Unknown reading.")
        };
    }

    private V Scope(Call call, Frame f)
    {
        var body = call.Arguments[0].Value;
        var next = f;
        var present = True;
        foreach (var arg in call.Arguments.Skip(1))
        {
            if (arg.Name is string axis)
            {
                var members = new Dictionary<string,V>(next.Members);
                var filters = new Dictionary<string,Filter>(next.Filters);
                members.Remove(axis);
                filters.Remove(axis);
                if (plan.Reset(arg) is { } reset)
                {
                    if (reset == MemberScope.EntireDomain && data.Selections.ContainsKey(axis))
                        filters.Add(axis,new(Domain(axis,f,false), Cleared: true));
                }
                else
                {
                    var value = Eval(arg.Value, f);
                    Compatible(MemberDomain(axis), value switch { Bag b => b.Domain, Fields row => row.Domain, _ => null });
                    if (value is Bag group) filters.Add(axis, new(group));
                    else
                    {
                        members.Add(axis, value);
                        if (value is Fields { Key: { } key })
                            present = present.And(key == Null ? False : key.Op == Op.Literal ? True : key.Missing().Not());
                    }
                }
                next = next with {Members = members, Filters = filters};
            }
            else if (arg.Value is Call { Operation:"via",Arguments:[{Value: Symbol path},{Value: Property column}] })
            {
                if (column.Subject is not Symbol table) throw Fail("Unknown relationship key.");
                ValidatePath(table.Name, path.Name, column.Name);
                next = next with {Paths = new(next.Paths) { [(table.Name,path.Name)] = column.Name }};
            }
            else if (arg.Value is Symbol scenario && defs.TryGetValue(scenario.Name,out var d) && d.Kind==Kind.Scenario)
                next = next with { Overrides = ((Call)d.Body).Arguments.ToDictionary(a=>a.Name!,a=>a.Value) };
            else return ReadSequence(body,arg.Value,f);
        }
        // An absent coordinate blanks the complete reading, including terms
        // that clear the role internally. Retain the report's field shape.
        var reading = Eval(body,next);
        return present == True ? reading : GuardReading(reading,present);
    }
}
