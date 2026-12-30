using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToTabular;

public static partial class TabularReport
{
    private static string WindowReading(OrderedWindowReading reading,
        Func<string, string> column, Func<string, string> measure, Func<MemberExpression, string> operand)
    {
        var key = column(reading.KeyId);
        // Override just the display key on context transition. The partition
        // stays in force for both sorting and reading the candidate's value.
        string AtPeer(string expression) =>
            $"VAR __ByPeer = {key} RETURN CALCULATE({expression}, {key} = __ByPeer)";

        var fields = new List<string>();
        var order = new List<string>();
        var anchors = new List<string>();
        string? value = null;
        string? earlier = null;
        for (int i = reading.Sorts.Count - 1; i >= 0; i--)
        {
            var sort = reading.Sorts[i];
            var expression = sort.IsMeasure ? measure(sort.Id) : $"SELECTEDVALUE({column(sort.Id)})";
            var peer = $"[@BySort{i}]";
            fields.Add($"\"@BySort{i}\", {AtPeer(expression)}");
            if (sort.IsMeasure && sort.Id == reading.MeasureId) value = peer;
            order.Insert(0, $"IF(ISBLANK({peer}), 1, 0), ASC, {peer}, {(sort.Descending ? "DESC" : "ASC")}");

            if (!reading.Relative) continue;
            var at = $"__ByAt{i}";
            anchors.Add($"VAR {at} = CALCULATE({expression})");
            var better = $"NOT ISBLANK({peer}) && (ISBLANK({at}) || {peer} {(sort.Descending ? ">" : "<")} {at})";
            earlier = earlier == null ? better : $"({better}) || ({peer} == {at} && ({earlier}))";
        }
        if (reading.Operand is { } cell && value == null)
        {
            fields.Add($"\"@ByValue\", {AtPeer(operand(cell))}");
            value = "[@ByValue]";
        }
        var rows = $"VAR __ByRows = ADDCOLUMNS(ALL({key}), {string.Join(", ", fields)})";
        if (reading.Relative)
            rows += $" {string.Join(" ", anchors)} VAR __ByPosition = 1 + COUNTROWS(FILTER(__ByRows, {earlier}))";

        string Prefix(long n)
        {
            var count = reading.Relative ? FormattableString.Invariant($"MAX(0, __ByPosition + ({n}))")
                : Math.Max(0, n).ToString(System.Globalization.CultureInfo.InvariantCulture);
            return $"TOPN({count}, __ByRows, {string.Join(", ", order)})";
        }
        var window = Prefix(reading.End);
        if (reading.Relative || reading.Start > 1)
            window = $"EXCEPT({window}, {Prefix(reading.Start - 1L)})";
        var result = reading.Reduction switch
        {
            WindowReduction.Member => $"IF(CONTAINS(__ByWindow, {key}, {key}), 1, 0)",
            WindowReduction.Count => "COUNTROWS(__ByWindow) + 0",
            WindowReduction.Sum when value != null => $"SUMX(__ByWindow, {value})",
            WindowReduction.Mean when value != null => $"AVERAGEX(FILTER(__ByWindow, NOT ISBLANK({value})), {value})",
            _ => throw new InvalidOperationException("Unsupported ordered window reading.")
        };
        return $"({rows} VAR __ByWindow = {window} RETURN {result})";
    }
}
