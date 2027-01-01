using static MetaAnalytics.Script.Analysis.Query.Expr;

namespace MetaAnalytics.Script.Analysis.Query;

internal sealed partial class QueryBinder
{
    private Bag Order(Call call,Frame f, Bag? candidates = null)
    {
        var (op,args) = call;
        bool limit = op is "top" or "bottom";
        var bag = candidates ?? Population(args[limit ? 1 : 0].Value,f);
        var keys = limit ? new[] { (args[2].Value, Desc: op == "top") } :
            args.Skip(1).Where(a=>a.Name==null).Select(a=>(Call)a.Value)
                .Select(x=>(x.Arguments[0].Value, Desc: x.Operation == "desc")).ToArray();
        if (args.Last().Name == "within" && args.Last().Value is Symbol group &&
            !f.Members.ContainsKey(group.Name)) throw Fail($"Select a '{group.Name}' partition.");
        var ordered = Rank(bag,keys.Select(k => k.Desc).ToArray(),
            item => keys.Select(k=>Cell(Eval(k.Value,f.Enter(bag,item)))).ToArray());
        if (!limit) return ordered;
        var n = Cell(Eval(args[0].Value,f));
        return Where(ordered,r => (args.Count == 4 ? r.Rank! : r.Position!).Gt(n).Not());
    }

    // Keep the original ranking, including tied places. A position instead
    // counts surviving predecessors. Retain the comparisons so a projection
    // can discard its sort keys and a filter need not sort, or even count,
    // unless a later operation actually asks for the new position.
    private sealed class Ordinal(Func<Item[],Expr> count, Item[] rows)
    {
        private readonly Lazy<Expr> value = new(() => count(rows));
        internal Expr Value => value.Value;
        internal Ordinal Within(Item[] subset) => new(count, subset);
    }

    // Two separately ranked populations have no shared ordinal, even when
    // one happens to be empty. A new ordering can still rank their union.
    private static Bag Union(Bag left, Bag right) =>
        new([..left.Rows,..right.Rows], Order:
            left.Order == SequenceOrder.Supplied && right.Order == SequenceOrder.Supplied
                ? SequenceOrder.Supplied : SequenceOrder.Combined);

    private static void CheckOrder(Bag bag, bool allowInputOrder = false)
    {
        if (bag.Order == SequenceOrder.Combined || !allowInputOrder && bag.Order == SequenceOrder.Supplied)
            throw Fail("Choose one order for the population before reading positions.");
    }

    private static Bag Rank(Bag bag,bool[] descending, Func<Item,Expr[]> compute)
    {
        var keys = bag.Rows.Select(compute).ToArray();
        var rows = bag.Rows.Select((r,i) =>
        {
            var precedes = new List<(int Row, Expr Better, Expr? Earlier)>();
            Expr better = False;
            for (int j=0; j<bag.Rows.Length; j++)
            {
                if (i==j) continue;
                Expr before = False, tie = True;
                for(int k=0;k<descending.Length;k++)
                {
                    var x = keys[j][k];
                    var y = keys[i][k];
                    var first = If(x.Missing(),False,If(y.Missing(),True,descending[k] ? x.Gt(y) : x.Lt(y)));
                    before = before.Or(tie.And(first));
                    tie = tie.And(If(x.Missing(),y.Missing(),If(y.Missing(),False,x.Eq(y))));
                }
                better += If(bag.Rows[j].Keep.And(before),True,False);
                precedes.Add((j, before, j < i ? tie : null));
            }
            Expr PositionIn(Item[] members)
            {
                Expr ahead = False, earlier = False;
                foreach (var (index, before, tie) in precedes)
                {
                    ahead += If(members[index].Keep.And(before),True,False);
                    if (tie != null) earlier += If(members[index].Keep.And(tie),True,False);
                }
                return ahead+earlier+1;
            }
            return r with { Rank = better+1, Slot = new Ordinal(PositionIn, bag.Rows) };
        }).ToArray();
        return bag with { Rows = rows, Order = SequenceOrder.Ranked };
    }

    private static V Pick(Bag bag, Expr position)
    {
        CheckOrder(bag, allowInputOrder: true);
        // In supplied order a filtered-out row does not consume an index.
        // Explicit addresses (for example predecessor keys) are absolute.
        Expr admitted = False;
        var slots = bag.Rows.Select(r => r.Position ?? (admitted += If(r.Keep,True,False))).ToArray();
        V Choose(Func<V,V> field)
        {
            if (bag.Rows.FirstOrDefault() is { } first && field(first.Value) is Fields fields)
                return new Fields(fields.Members.Keys.ToDictionary(n=>n,n=>Choose(v=>Field(field(v),n))),
                    fields.Key == null ? null : Select(v=>Cell(field(v))), Domain: fields.Domain);
            return S(Select(v=>Cell(field(v))));
        }
        Expr Select(Func<V,Expr> cell) => bag.Rows.Select((r,i) => (r,i)).Reverse().Aggregate(Null,
            (answer,p) => If(p.r.Keep.And(slots[p.i].Eq(position)),cell(p.r.Value),answer));
        return Choose(x=>x);
    }

    private Expr Position(Bag bag,Frame f,bool rank = false)
    {
        CheckOrder(bag);
        if (bag.Axis == null || !f.Members.TryGetValue(bag.Axis,out var member)) throw Fail("No current member of this sequence.");
        return bag.Rows.Aggregate(Null,(answer,r)=>If(r.Keep.And(Matches(member,r.Value)),rank?r.Rank!:r.Position!,answer));
    }

    private V ReadSequence(Term body,Term at,Frame f)
    {
        if (at is Call { Operation: "at", Arguments: [var ordered, var slot] })
            return ReadAt(body, Many(Eval(ordered.Value, f)), slot.Value.AbsolutePosition(), f);
        if (at is Call {Operation:"+" or "-",Arguments:[var sequence,var offset]} delta)
        {
            var bag = Many(Eval(sequence.Value,f));
            var pos = Position(bag,f);
            var amount = Cell(Eval(offset.Value,f));
            return ReadAt(body,bag,delta.Operation=="+"?pos+amount:pos-amount,f);
        }
        if (at is Symbol && Eval(at,f) is Bag restriction)
        {
            restriction.RequireCoordinate();
            if (restriction.Axis != null)
                return Eval(body,f with {Filters = new(f.Filters) { [restriction.Axis] = new(restriction) }});
            return Eval(body,f with { Tuples = [..f.Tuples,restriction] });
        }
        var values = Many(Eval(body,f));
        var range = at is Call {Operation:"relative",Arguments:[var inner]} ? inner.Value : at;
        if (range is Call {Operation:"..", Arguments:[var low,var high]})
        {
            CheckOrder(values);
            var basis = at == range ? False : Position(values,f);
            var start = Cell(Eval(low.Value,f)) + basis;
            var end = Cell(Eval(high.Value,f)) + basis;
            return Where(values,r => r.Position!.Lt(start).Or(r.Position.Gt(end)).Not());
        }
        return Pick(values,Cell(Eval(at,f)));
    }

    private V ReadAt(Term body,Bag bag,Expr position,Frame f)
    {
        if (bag.Axis == null) throw Fail("A reading needs a role.");
        return Pick(bag with { Rows = bag.Rows.Select(r=>r with {Value = Eval(body,f.Enter(bag,r))}).ToArray() },position);
    }

    private V Navigate(Call c, Frame f)
    {
        var (op,args) = c;
        var subject = args[0].Value;
        if (op=="occurrence")
        {
            var rows = f.Sequence ?? throw Fail("An occurrence needs a sequence.");
            CheckOrder(rows);
            var current = f.Current?.Position ?? throw Fail("An occurrence needs an order.");
            // Count earlier occurrences of the projected key. Rebind the local
            // for each candidate without moving the surrounding analytical role.
            V Key(Item item) => Eval(subject, f.Iterator is { } variable
                ? f.VisitItem(rows,item,variable) with { Row = item.Value as Fields }
                : f.Enter(rows,item));
            var value = Key(f.Current);
            return S(Count(Where(rows,r => r.Position!.Gt(current).Not().And(Matches(value,Key(r))))));
        }
        if (op is "place" or "position") return S(Position(Many(Eval(subject,f)),f,op=="place"));
        if (op=="over")
        {
            string axis = ((Symbol)args[1].Value).Name;
            string method = ((Symbol)args[2].Value).Name;
            var domain = Domain(axis,f);
            var cells = domain.Rows.Select(row =>
            {
                var cell = Eval(subject,f.Enter(domain,row));
                if (cell is Bag series) cell = S(Reduce(method,series));
                return row with { Value=cell };
            }).ToArray();
            if (method is "sum" or "mean" or "min" or "max") return S(Reduce(method,new Bag(cells)));
            if (method is "lastKnown" or "firstKnown")
            {
                if (method=="firstKnown") Array.Reverse(cells);
                return S(cells.Aggregate(Null,(answer,r) => If(r.Keep.And(Cell(r.Value).Missing().Not()),Cell(r.Value),answer)));
            }
            var observations = new Bag(cells);
            return Pick(observations,method=="first" ? True : Count(observations));
        }
        Bag source;
        if (args.Count == 2)
        {
            string variable = ((Symbol)subject).Name;
            source = Many(Eval(args[1].Value,f.Let(variable,at=>at.Row ?? throw Fail("No current row."))));
        }
        else source = Many(Eval(subject,f));
        return Pick(source,op=="first" ? True : Count(source));
    }
}
