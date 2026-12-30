using static MetaAnalytics.Script.Analysis.Query.Expr;

namespace MetaAnalytics.Script.Analysis.Query;

internal sealed partial class QueryBinder
{
    private V Apply(Call call, Frame f)
    {
        var (op,args) = call;
        Term T(int i) => args[i].Value;
        V A(int i) => Eval(T(i),f);
        Expr X(int i) => Cell(A(i));
        if (defs.TryGetValue(op,out var fn) && fn.Parameters.Count != 0)
        {
            var locals = new Dictionary<string,Func<Frame,V>>();
            for (int i = 0; i < args.Count; i++)
            {
                var body = T(i);
                locals.Add(args[i].Name ?? fn.Parameters[i].Name,
                    at => Eval(body,at with { Locals = f.Locals }));
            }
            return Eval(fn.Body,f with { Locals = locals });
        }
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
                    var item = Eval(T(i),local);
                    var name = args[i].Name ?? (op == "record" && T(i) is Symbol id ? id.Name :
                        (i+1).ToString(System.Globalization.CultureInfo.InvariantCulture));
                    fields.Add(name,item);
                    if (op == "record") local = local.Let(name,_ => item);
                }
                return new Fields(fields, Labels: op == "tuple" ? args.Select(a => a.Value).ToArray() : null);
            case "for":
                var variable = ((Symbol)T(0)).Name;
                var source = Many(A(1));
                return new Bag(source.Rows.Select(row => new Item(
                    Eval(T(2), f.Enter(source,row).Let(variable,_ => row.Value)),row.Keep)).ToArray());
            case "scope": return Scope(call,f);
            case "previous":
                var role = ((Symbol)T(0)).Name;
                var domain = Domain(role,f,false);
                var index = Array.FindIndex(domain.Rows,r => Equals(Cell(r.Value).Literal,X(0).Literal));
                return index <= 0 ? S(Null) : domain.Rows[index-1].Value;
            case "by":
                var group = Population(T(1),f);
                return new Bag(group.Rows.Select(r => new Item(Eval(T(0), f.Enter(group,r)),r.Keep)).ToArray());
            case "selected": return Domain(((Symbol)T(0)).Name,f);
            case "where":
                var subject = A(0);
                if (subject is Bag set)
                    return Where(set,r => Cell(Eval(T(1),f.Enter(set,r))));
                return S(If(X(1),Cell(subject),Null));
            case "of":
                var target = Many(A(0));
                var origins = Many(A(1));
                var key = data.Relations[((Symbol)T(0)).Name].Columns[0];
                return Where(target,t => Any(origins.Rows.Select(o => o.Keep.And(Matches(t.Value,Field(o.Value,key))))));
            case "intersect": case "except": case "union":
                var left = Many(A(0));
                var right = Many(A(1));
                return Distinct(op == "union" ? new Bag([..left.Rows,..right.Rows],left.Axis) :
                    Where(left,r => op == "except" ? Contains(right,r.Value).Not() : Contains(right,r.Value)));
            case "distinct": return Distinct(Many(A(0)));
            case "in": return In(T(0),T(1),f);
            case "cross":
                var a = Population(T(0),f);
                var b = Population(T(1),f);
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

    private Bag Population(Term term, Frame f)
    {
        if (term is Symbol name && data.Roles.ContainsKey(name.Name)) return Domain(name.Name,f);
        if (term is Call {Operation:"in",Arguments:[{Value: Symbol axis},var selected]})
        {
            var all = Domain(axis.Name,f);
            var allowed = Many(Eval(selected.Value,f));
            return Where(all,r => Contains(allowed,r.Value));
        }
        return Many(Eval(term,f));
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
        return S(Contains(source,Eval(lhs,f)));
    }

    private V Scope(Call call, Frame f)
    {
        var body = call.Arguments[0].Value;
        var next = f;
        foreach (var arg in call.Arguments.Skip(1))
        {
            if (arg.Name is string axis)
            {
                var members = new Dictionary<string,V>(next.Members);
                var filters = new Dictionary<string,Bag>(next.Filters);
                members.Remove(axis);
                filters.Remove(axis);
                if (arg.Value is Symbol {Name:"all" or "selected"} reset)
                {
                    if (reset.Name == "all" && data.Selections.ContainsKey(axis))
                        filters.Add(axis,Domain(axis,f,false));
                }
                else if (Eval(arg.Value,f) is Bag group) filters.Add(axis,group);
                else members.Add(axis, Eval(arg.Value,f));
                next = next with {Members = members, Filters = filters};
            }
            else if (arg.Value is Call { Operation:"via",Arguments:[{Value: Symbol path},{Value: Property column}] })
            {
                if (column.Subject is not Symbol table || !data.Relations.TryGetValue(table.Name,out var relation)
                    || !relation.Columns.Contains(column.Name)) throw Fail("Unknown relationship key.");
                next = next with {Paths = new(next.Paths) { [(table.Name,path.Name)] = column.Name }};
            }
            else if (arg.Value is Symbol scenario && defs.TryGetValue(scenario.Name,out var d) && d.Kind==Kind.Scenario)
                next = next with { Overrides = ((Call)d.Body).Arguments.ToDictionary(a=>a.Name!,a=>a.Value) };
            else return ReadSequence(body,arg.Value,f);
        }
        return Eval(body,next);
    }
}
