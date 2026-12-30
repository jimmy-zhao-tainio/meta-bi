using System.Globalization;
using static MetaAnalytics.Script.Analysis.Query.Expr;

namespace MetaAnalytics.Script.Analysis.Query;

internal sealed partial class QueryBinder
{
    private sealed record Normal(Expr Mean, Expr Spread) : V;

    private V Statistical(Call c, Frame f)
    {
        var (op, args) = c;
        V Value(int i) => Eval(args[i].Value, f);
        Expr ScalarAt(int i) => Cell(Value(i));
        switch (op)
        {
            case "median": return S(Statistics.Percentile(Values(Many(Value(0))), 0.5));
            case "percentile": return S(Statistics.Percentile(Values(Many(Value(0))), ScalarAt(1)));
            case "deviation" when args.Count == 1: return S(Statistics.Deviation(Values(Many(Value(0)))));
            case "confidence":
                if (Value(0) is not Scalar { MeanOf: { } sample } centre)
                    throw Fail("A normal confidence interval requires a sample mean.");
                var half = Statistics.Confidence(Values(sample), ScalarAt(1));
                return new Fields(new() { ["lower"] = S(centre.E - half), ["upper"] = S(centre.E + half) });
            case "normal": return new Normal(ScalarAt(0), ScalarAt(1));
            case "probability":
                if (args[0].Value is Call { Operation: ">" or ">=" or "<" or "<=", Arguments: [var a, var b] } test)
                {
                    var left = Eval(a.Value, f);
                    var right = Eval(b.Value, f);
                    if (test.Operation is "<" or "<=") (left, right) = (right, left);
                    if (left is Normal high) return S(Statistics.ProbabilityAbove(high.Mean, high.Spread, Cell(right)));
                    if (right is Normal low) return S(Statistics.ProbabilityAbove(-low.Mean, low.Spread, -Cell(left)));
                }
                throw Fail("Expected a comparison between a normal distribution and a threshold.");
            case "regress":
                var rows = Many(Value(2)).Rows;
                Expr[] Column(Term name) => rows.Select(r => If(r.Keep, Observation(r.Value, name), Null)).ToArray();
                var line = Statistics.Regress(Column(args[1].Value), Column(args[0].Value));
                return new Fields(new()
                {
                    ["slope"] = S(line.Slope), ["intercept"] = S(line.Intercept), ["r2"] = S(line.R2)
                });
            case "presentValue":
                return S(Statistics.PresentValue(Payments(Value(0)), ScalarAt(1), DayBasis(c)));
            case "solve": return SolveRate(c, f);
            case "one":
                var bag = Many(Value(0));
                var single = bag.Rows.Reverse().Aggregate(Null, (x, row) => If(row.Keep, Cell(row.Value), x));
                return S(If(Count(bag).Eq(1), single, Null));
            default:
                if (defs.TryGetValue(op, out var fit) && fit.Body is Call { Operation: "regress" } regression &&
                    args.Count == 1 && (args[0].Name == null || regression.Arguments[1].Value == new Symbol(args[0].Name!)))
                {
                    var model = Name(op, f);
                    return S(Cell(Field(model, "intercept")) + Cell(Field(model, "slope")) * ScalarAt(0));
                }
                throw Fail($"Unsupported statistical operation or arguments for '{op}'.");
        }
    }

    // The predictor and response are chosen by their authored labels. Their
    // positions in the tuple need not match their positions in the regression.
    private static Expr Observation(V row, Term name)
    {
        if (row is Fields { Labels: { } labels } tuple)
        {
            int i = Array.IndexOf(labels, name);
            if (i < 0 || i != Array.LastIndexOf(labels, name))
                throw Fail("The predictor and response must each identify one observation column.");
            return Cell(tuple.Members.Values.ElementAt(i));
        }
        if (name is Symbol s) return Cell(Field(row, s.Name));
        throw Fail("Expected a named observation column.");
    }

    private static (Expr Date, Expr Amount, Expr Keep)[] Payments(V value) =>
        Many(value).Rows.Select(r => r.Value is Fields { Members.Count: 2 } pair
            ? (Cell(Field(pair, "1")), Cell(Field(pair, "2")), r.Keep)
            : throw Fail("Expected (date, amount) pairs.")).ToArray();

    private static bool IsNumber(Term term, decimal expected) =>
        term is Number number && decimal.TryParse(number.Value, NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out var value) && value == expected;

    internal static Expr DayBasis(Call pv)
    {
        if (pv.Arguments.Count == 2 || pv.Arguments is [_, _, { Value: Call
            { Operation: "/", Arguments: [{ Value: Symbol("actual") }, var days] } }] && IsNumber(days.Value, 365))
            return 365;
        throw Fail("Present value supports the actual/365 day basis.");
    }

    private V SolveRate(Call c, Frame f)
    {
        if (c.Arguments is not [{ Value: Symbol variable }, { Value: Call
            { Operation: "=", Arguments: [var lhs, var rhs] } }])
            throw Fail("Expected an equation for the unknown rate.");
        if (IsNumber(lhs.Value, 0)) (lhs, rhs) = (rhs, lhs);
        if (!IsNumber(rhs.Value, 0) || lhs.Value is not Call { Operation: "presentValue" } pv ||
            pv.Arguments.Count < 2 || pv.Arguments[1].Value != variable)
            throw Fail("Expected the rate that makes present value zero.");
        var independent = f.Let(variable.Name, _ => throw Fail("Payments cannot depend on the unknown rate."));
        var flows = Payments(Eval(pv.Arguments[0].Value, independent));
        var rates = Statistics.Rates(flows, DayBasis(pv));
        return new Bag(rates.Select(rate => new Item(
            new Fields(new() { [variable.Name] = S(rate) }, rate), rate.Missing().Not())).ToArray());
    }
}
