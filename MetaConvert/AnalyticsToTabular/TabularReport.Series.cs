using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToTabular;

public static partial class TabularReport
{
    private static string ReadSeries(SeriesReading reading, Func<string, string> column, Func<string, string> define)
    {
        var overflow = new HashSet<string>(StringComparer.Ordinal);
        string Input(SeriesCell cell)
        {
            var key = column(cell.KeyId);
            var position = column(cell.PositionId);
            var rows = define(cell.KeyId == cell.PositionId ? $"ALL({key})" : $"ALL({key}, {position})");
            var count = define($"COUNTROWS({rows}) + 0");
            overflow.Add(FormattableString.Invariant($"{count} > {cell.Capacity}"));
            var present = FormattableString.Invariant($"{count} >= {cell.Index}");
            if (cell.AttributeId == null) return define($"IF({present}, 1, BLANK())");

            // Share the selected row across all fields of this observation.
            var prefix = FormattableString.Invariant($"TOPN({cell.Index}, {rows}, {position}, ASC)");
            var one = define($"TOPN(1, {prefix}, {position}, DESC)");
            var value = $"CALCULATE(SELECTEDVALUE({column(cell.AttributeId)}), {one})";
            if (cell.IsDate) value = $"DATEDIFF(DATE(2000, 1, 1), {value}, DAY)";
            return define($"IF({present}, {value}, BLANK())");
        }

        var result = reading.Render(false, Input, define);
        return overflow.Count == 0 ? result :
            $"IF({string.Join(" || ", overflow)}, ERROR(\"Series capacity exceeded\"), {result})";
    }
}
