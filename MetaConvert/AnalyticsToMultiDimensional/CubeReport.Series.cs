using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToMultiDimensional;

public static partial class CubeReport
{
    private static string ReadSeries(SeriesReading reading, Func<string, string> members,
        Func<string, string> current, Func<string, string, string> intermediate)
    {
        // Keep shared scalar dependencies from expanding in the block evaluator.
        string Define(string body) => intermediate("__ByCalc", $"({body}) HINT LAZY");
        var overflow = new HashSet<string>(StringComparer.Ordinal);
        string Input(SeriesCell cell)
        {
            var rows = members(cell.KeyId);
            var count = Define($"Count({rows})");
            overflow.Add(FormattableString.Invariant($"{count} > {cell.Capacity}"));
            var present = FormattableString.Invariant($"{count} >= {cell.Index}");
            if (cell.AttributeId == null) return Define($"IIF({present}, 1, NULL)");

            var ordered = $"Order({rows}, {current(cell.PositionId)}, BASC)";
            var one = FormattableString.Invariant($"Subset({ordered}, {cell.Index - 1}, 1)");
            var value = $"Exists({members(cell.AttributeId)}, {one}).Item(0).Item(0).Properties(\"KEY0\", TYPED)";
            if (cell.IsDate) value = $"VBA!DateDiff(\"d\", VBA!DateSerial(2000, 1, 1), {value})";
            return Define($"IIF({present}, {value} HINT STRICT, NULL)");
        }

        var result = reading.Render(true, Input, Define);
        return overflow.Count == 0 ? result :
            $"IIF({string.Join(" OR ", overflow)}, Error(\"Series capacity exceeded\"), {result} HINT STRICT)";
    }
}
