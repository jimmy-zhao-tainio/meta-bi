using System.Globalization;

namespace MetaAnalytics.Script;

// Prove the range from the modeled result, independent of which module supplied
// each operand. During import the new definitions have not been published yet.
internal sealed class OccurrenceCounts
{
    private readonly HashSet<Measure> counts;
    private readonly Dictionary<Measure, Measure[]> operands = [];

    internal OccurrenceCounts(MetaAnalyticsModel model, IEnumerable<object> pending)
    {
        IEnumerable<T> Rows<T>(List<T> saved) => saved.Concat(pending.OfType<T>());
        var functions = Rows(model.CountAggregateFunctionList).Select(f => f.AggregateFunction)
            .Concat(Rows(model.DistinctCountAggregateFunctionList).Select(f => f.AggregateFunction)).ToHashSet();
        counts = Rows(model.MeasureList).Where(m => m.AggregateFunction != null && functions.Contains(m.AggregateFunction)).ToHashSet();
        foreach (var k in Rows(model.MeasureConstantList))
            if (int.TryParse(k.IntegerValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) && n >= 0)
                counts.Add(k.Measure);

        var closed = Rows(model.AdditionList).Select(a => a.ArithmeticOperation)
            .Concat(Rows(model.MultiplicationList).Select(a => a.ArithmeticOperation)).ToHashSet();
        foreach (var a in Rows(model.MeasureArithmeticList))
            if (closed.Contains(a.ArithmeticOperation))
                operands[a.Measure] = [a.LeftMeasure, a.RightMeasure];
        // A comparison can read any measure. Only its possible answers count.
        foreach (var c in Rows(model.ConditionalMeasureList))
            operands[c.Measure] = new[] { c.WhenTrue, c.WhenFalse, c.WhenMissing }.OfType<Measure>().ToArray();
    }

    internal bool Accepts(Measure root)
    {
        var pending = new Stack<Measure>();
        var seen = new HashSet<Measure>();
        pending.Push(root);
        while (pending.TryPop(out var m))
        {
            if (counts.Contains(m) || !seen.Add(m)) continue;
            if (!operands.TryGetValue(m, out var children)) return false;
            foreach (var child in children) pending.Push(child);
        }
        return true;
    }
}
