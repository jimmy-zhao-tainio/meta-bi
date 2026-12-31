using static MetaAnalytics.Script.Analysis.Query.Expr;

namespace MetaAnalytics.Script.Analysis.Query;

internal sealed partial class QueryBinder
{
    private V Extension(Call c, Frame f) => c.Operation switch
    {
        "hierarchy" or "ancestors" or "descendants" or "siblings" or "toDate" or "shifted" or
        "upper" or "trim" or "years" or "today" or "round" or "text" or "date" or "convert" => Contextual(c,f),
        "sample" or "approximate" => Sampling(c,f),
        "dependencies" => Dependencies(Many(Eval(c.Arguments.Single().Value,f))),
        _ => Statistical(c,f)
    };

    private sealed record Visit(Frame Scope, Expr Keep, List<Expr> Keys, string[] Axes);
    private sealed record Result(Expr Keep, List<KeyValuePair<string,Expr>> Cells);

    private IEnumerable<Visit> Visits(Term[] axes,Visit start)
    {
        IEnumerable<Visit> rows = [start];
        foreach (var axis in axes)
        {
            rows = rows.SelectMany(parent =>
            {
                var subjects = Population(axis,parent.Scope);
                if (subjects.Axis is { } name && parent.Axes.Contains(name))
                    throw Fail($"Report axes require distinct roles. '{name}' is already in use.");
                string[] grouped = subjects.Axis is { } role ? [..parent.Axes, role] : parent.Axes;
                return subjects.Rows.Select(r => new Visit(parent.Scope.Enter(subjects,r),parent.Keep.And(r.Keep),
                    [..parent.Keys,Cell(r.Value)],grouped));
            });
        }
        return rows;
    }

    private static AnalysisQuery Results(IEnumerable<Result> rows)
    {
        List<KeyValuePair<string,Expr>> cells = [];
        int width=0;
        foreach (var row in rows)
        {
            if (width!=0 && width!=row.Cells.Count+1) throw Fail("Report shape changed between coordinates.");
            width=row.Cells.Count+1;
            // A missing predicate cannot admit detail. Always transmit a
            // definite flag so the client never decides how to treat null.
            var admitted = If(row.Keep.Missing(), False, If(row.Keep, True, False));
            cells.Add(new("included",admitted));
            cells.AddRange(row.Cells.Select(c=>new KeyValuePair<string,Expr>(c.Key,If(admitted,c.Value,Null))));
        }
        if (cells.Count==0) return new AnalysisQuery([new("included",False)],1);
        return new AnalysisQuery(cells,width);
    }

    private static string AxisName(Term t) => t switch
    {
        Symbol s => s.Name,
        Call {Operation:"in",Arguments:[{Value: Symbol s},_]} => s.Name,
        _ => throw Fail("Expected a role, optionally restricted to a population.")
    };

    internal AnalysisQuery Report(int index)
    {
        var report = (Call)plan.Declarations.Where(d=>d.Kind == Kind.Report).ElementAt(index).Body;
        var values = (Call)report.Arguments[0].Value;
        var clauses = report.Arguments.Skip(1).ToDictionary(a=>a.Name!,a=>a.Value);
        Term[] Axes(string key) => !clauses.TryGetValue(key,out var t) ? [] :
            t is Call {Operation:"tuple"} tuple ? tuple.Arguments.Select(p=>p.Value).ToArray() : [t];
        var rows=Axes("by");
        var columns=Axes("across");
        var subtotals = Axes("subtotal").Select(AxisName).ToHashSet();
        if (subtotals.Except(rows.Select(AxisName)).Any()) throw Fail("Subtotal must identify a row role.");
        var order = clauses.GetValueOrDefault("order") as Call;
        if (order != null && (rows.Length == 0 || AxisName(rows[^1]) != AxisName(order.Arguments[0].Value)))
            throw Fail("Ordering needs the innermost row role.");

        Result Read(Visit row,bool detail)
        {
            var scope = row.Scope with { Grouped = row.Axes };
            var keep = row.Keep;
            if (clauses.TryGetValue("where",out var before)) keep=keep.And(Cell(Eval(before,scope)));
            // KEEP suppresses displayed detail only. Totals re-evaluate the
            // measure in the parent coordinate, including hidden losses.
            if (detail && clauses.TryGetValue("keep",out var after)) keep=keep.And(Cell(Eval(after,scope)));
            List<KeyValuePair<string,Expr>> cells = [];
            foreach (var key in row.Keys) cells.Add(new("axis",key));
            foreach (var value in values.Arguments)
                Flatten(cells,value.Value is Symbol s ? s.Name : "value",Eval(value.Value,scope));
            return new(keep,cells);
        }

        IEnumerable<Result> Walk(int depth, Visit parent)
        {
            if (depth == rows.Length)
            {
                foreach (var cell in Visits(columns,parent)) yield return Read(cell,true);
                yield break;
            }
            if (order != null && depth == rows.Length-1)
            {
                // A column is one sorting context. Rank and lookup are native,
                // even when different columns order the same group differently.
                foreach (var column in Visits(columns,parent))
                {
                    var sorted=Order(order,column.Scope,Population(rows[depth],column.Scope));
                    var axis = sorted.Axis ?? AxisName(rows[depth]);
                    if (column.Axes.Contains(axis))
                        throw Fail($"Report axes require distinct roles. '{axis}' is already in use.");
                    for (int i=1;i<=sorted.Rows.Length;i++)
                    {
                        var member=Pick(sorted,i);
                        var keys=new List<Expr>(column.Keys);
                        keys.Insert(depth,Cell(member));
                        var keep=column.Keep.And(Cell(member).Missing().Not());
                        yield return Read(new(column.Scope.At(axis,member),keep,keys,[..column.Axes,axis]),true);
                    }
                }
            }
            else
                foreach (var child in Visits([rows[depth]],parent))
                    foreach (var result in Walk(depth+1,child)) yield return result;

            if (depth==0 ? clauses.ContainsKey("total") : subtotals.Contains(AxisName(rows[depth-1])))
            {
                var total=parent with {Keys=[..parent.Keys,..Enumerable.Repeat(Null,rows.Length-depth)]};
                foreach (var column in Visits(columns,total)) yield return Read(column,false);
            }
        }
        return Results(Walk(0,new(root,True,[],[])));
    }
}
