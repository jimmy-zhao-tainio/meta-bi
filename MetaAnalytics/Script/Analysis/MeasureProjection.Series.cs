using System.Globalization;
using MetaAnalytics.Script.Analysis.Query;
using static MetaAnalytics.Script.Analysis.Query.Expr;

namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private sealed record CashSeries((Expr Date, Expr Amount, Expr Keep)[] Flows) : Value;
    private sealed record Roots(string Variable, Expr[] Candidates) : Value
    {
        public Expr Count => Candidates.Select(r => If(r.Missing(), 0, 1)).Aggregate((a,b) => a + b);
        public Expr Single => If(Count.Eq(1),
            Candidates.Aggregate((a,b) => If(a.Missing(), b, a)), Null);
    }

    private sealed partial class Projection
    {
        // The schedule's capacity fixes the size of the native expression,
        // never the number of payments included. Positions are read at query time.
        private Value? SeriesOperation(Call call, Frame frame, int depth)
        {
            if (bindings?.Series.Count is not > 0) return null;
            Value? Read(Term v) => Bind(v, frame, depth + 1);
            if (call is { Operation: "for", Arguments: [{ Value: Symbol row }, var input,
                { Value: Call { Operation: "tuple", Arguments: [{ Value: Property date }, { Value: Property amount }] } }] }
                && date.Subject == row && amount.Subject == row && Read(input.Value) is EntitySet set &&
                bindings.Series.SingleOrDefault(b => b.Input == set.Input) is { } sequence)
            {
                if (set.Fact != null || input.Value != new Symbol(set.Input) || sequence.Capacity < 1)
                    throw new InvalidOperationException("Bind a positive capacity and the unfiltered series dimension.");
                var position = InputOrder(set.Input, set.Key.Table, "Series");
                var day = RowAttribute(set.Key, date.Name);
                var quantity = RowAttribute(set.Key, amount.Name);
                if (day.DataTypeId != "meta:type:Date" || !ScriptModelBuilder.SupportsAggregate("sum", quantity))
                    throw new InvalidOperationException("Expected (date, amount) pairs.");
                return new CashSeries(Enumerable.Range(1, sequence.Capacity).Select(i =>
                {
                    Expr Cell(Attribute? attribute) => Expr.Input(new(set.Key.Id, position.Id,
                        sequence.Capacity, i, attribute?.Id, attribute == day));
                    return (Cell(day), Cell(quantity), Cell(null).Missing().Not());
                }).ToArray());
            }
            static bool Literal(Term term, out double result)
            {
                result = 0;
                if (term is Call { Operation: "percent", Arguments: [var amount] } &&
                    amount.Value is Number percent && double.TryParse(percent.Value, NumberStyles.AllowDecimalPoint,
                        CultureInfo.InvariantCulture, out result))
                {
                    result /= 100;
                    return true;
                }
                return term is Number n && double.TryParse(n.Value, NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out result);
            }
            static AxisCalculation Reading(Expr e) => new(_ => new SeriesReading(e));
            if (call is { Operation: "presentValue", Arguments: [var schedule, { Name: null or "rate" } rate, ..] } &&
                Read(schedule.Value) is CashSeries present && Literal(rate.Value, out double discount))
                return Reading(Statistics.PresentValue(present.Flows, discount, QueryBinder.DiscountBasis(call), packed: true));

            if (call is { Operation: "solve", Arguments: [{ Value: Symbol variable }, { Value: Call
                    { Operation: "=", Arguments: [var x, var y] } }] })
            {
                if (Literal(x.Value, out double lhs) && lhs == 0) (x,y) = (y,x);
                if (Literal(y.Value, out double rhs) && rhs == 0 &&
                    x.Value is Call { Operation: "presentValue", Arguments: [{ Value: Symbol source }, { Name: null or "rate" } unknown, ..] } pv &&
                    unknown.Value == variable && source != variable && Read(source) is CashSeries series)
                    return new Roots(variable.Name, Statistics.Rates(series.Flows, QueryBinder.DiscountBasis(pv), packed: true));
            }
            if (call is { Operation: "where", Arguments: [var subject, { Value: Call
                    { Operation: ">" or "<", Arguments: [{ Value: Symbol candidate }, var boundary] } test }] } &&
                Read(subject.Value) is Roots rates && rates.Variable == candidate.Name &&
                Literal(boundary.Value, out double threshold))
                return rates with { Candidates = rates.Candidates.Select(r =>
                    If(test.Operation == ">" ? r.Gt(threshold) : r.Lt(threshold), r, Null)).ToArray() };
            if (call is { Operation: "one" or "count", Arguments: [var collection] } &&
                Read(collection.Value) is Roots solutions)
                return Reading(call.Operation == "one" ? solutions.Single : solutions.Count);
            return null;
        }
    }
}
