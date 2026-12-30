using System.Globalization;
using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToMultiDimensional;

public static partial class CubeReport
{
    // Build row tuples at their own coordinates. A subtotal replaces the
    // dropped axes with their All members, so even ratios are recalculated.
    private static string MatrixRows(ReportAxis[] rows, MatrixLayout matrix, Func<string,string> hierarchy,
        Func<string,string> members, Func<string,string> current, IReadOnlyDictionary<string,string> measures)
    {
        static string Product(IEnumerable<string> sets) => sets.Aggregate((a,b) => $"CrossJoin({a}, {b})");
        string Ordered(ReportAxis axis)
        {
            var id = axis.KeyAttributeId;
            var set = members(id);
            if (matrix.Range is { } range && range.KeyId == id)
                set = FormattableString.Invariant($"Filter({set}, {current(id)} >= {range.Low} AND {current(id)} <= {range.High})");
            return $"Order({set}, {current(id)}, BASC)";
        }
        string At(ReportAxis axis) => "{" + hierarchy(axis.KeyAttributeId) + ".CurrentMember}";
        string All(ReportAxis axis) => "{" + hierarchy(axis.KeyAttributeId) + ".DefaultMember}";
        string Detail()
        {
            var byColumn = matrix.Order != null && matrix.Columns.Count > 0;
            var axes = rows.SkipLast(1).Select(At).Append(Ordered(rows[^1]));
            var set = Product(axes.Concat(matrix.Columns.Select(c => byColumn ? At(c) : Ordered(c))));
            if (matrix.Keep is { } test)
            {
                var cell = measures[test.MeasureId];
                var op = test.Operator switch
                {
                    "!=" => "<>", "=" or ">" or ">=" or "<" or "<=" => test.Operator,
                    _ => throw new InvalidOperationException("Unsupported detail comparison.")
                };
                set = $"Filter({set}, NOT IsEmpty({cell}) AND {cell} {op} {test.Value.ToString(CultureInfo.InvariantCulture)})";
            }
            if (matrix.Order is { } order)
            {
                var score = measures[order.MeasureId];
                var direction = order.Descending ? "BDESC" : "BASC";
                var sorted = $"Order(Order({set}, {current(order.InputOrderId)}, BASC), {score}, {direction})";
                set = $"Order({sorted}, IIF(IsEmpty({score}), 1, 0), BASC)";
            }
            return byColumn ? $"Generate({Product(matrix.Columns.Select(Ordered))}, {set})" : set;
        }

        string Walk(int depth)
        {
            var cells = depth == rows.Length - 1 ? Detail() : $"Generate({Ordered(rows[depth])}, {Walk(depth + 1)})";
            if (!matrix.TotalDepths.Contains(depth)) return cells;
            var subtotal = Product(rows.Select((axis,i) => i < depth ? At(axis) : All(axis))
                .Concat(matrix.Columns.Select(Ordered)));
            return $"Union({cells}, {subtotal})";
        }
        return Walk(0);
    }
}
