using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToTabular;

public static partial class TabularReport
{
    private static string DisplaySlot(string key, IReadOnlyList<int> keys)
    {
        if (keys.Count == 0) return "BLANK()";
        var choices = keys.Select((k, i) => FormattableString.Invariant($"{key} == {k}, {i + 1}"));
        return $"SWITCH(TRUE(), {string.Join(", ", choices)}, BLANK())";
    }

    private static string WindowReading(OrderedWindowReading reading,
        Func<string, string> column, Func<MemberExpression, string> operand, IReadOnlyList<int>? display)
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
        if (reading.Displayed)
        {
            if (display == null) throw new InvalidOperationException("Bind the display order.");
            var slot = DisplaySlot(key, display);
            fields.Add($"\"@BySlot\", {slot}");
            order.Add("[@BySlot], ASC");
            anchors.Add($"VAR __ByHere = {DisplaySlot($"CALCULATE(SELECTEDVALUE({key}))", display)}");
            earlier = "[@BySlot] < __ByHere";
        }
        for (int i = reading.Sorts.Count - 1; i >= 0; i--)
        {
            var sort = reading.Sorts[i];
            var expression = sort.Value is MemberAttribute a ? $"SELECTEDVALUE({column(a.AttributeId)})" : operand(sort.Value);
            var peer = $"[@BySort{i}]";
            fields.Add($"\"@BySort{i}\", {AtPeer(expression)}");
            if (sort.Value is MemberReading && sort.Value == reading.Operand) value = peer;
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
        var entries = $"ADDCOLUMNS(ALL({key}), {string.Join(", ", fields)})";
        if (reading.Displayed) entries = $"FILTER({entries}, NOT ISBLANK([@BySlot]))";
        var rows = $"VAR __ByRows = {entries}";
        if (reading.Relative)
            rows += $" {string.Join(" ", anchors)} VAR __ByPosition = 1 + COUNTROWS(FILTER(__ByRows, {earlier}))";

        // A surrounding iterator can supply a peer absent from the screen.
        // Its absolute windows still exist, but it has no relative origin.
        string AtOrigin(string value) => reading.Displayed && reading.Relative
            ? $"IF(ISBLANK(__ByHere), BLANK(), {value})" : value;
        if (reading.Reduction is WindowReduction.Place or WindowReduction.Position)
            return $"({rows} RETURN {AtOrigin("__ByPosition")})";

        string Prefix(long n)
        {
            var count = reading.Relative ? FormattableString.Invariant($"MAX(0, __ByPosition + ({n}))")
                : Math.Max(0, n).ToString(System.Globalization.CultureInfo.InvariantCulture);
            return $"TOPN({count}, __ByRows, {string.Join(", ", order)})";
        }
        var window = !reading.Relative && reading.End == int.MaxValue ? "__ByRows" : Prefix(reading.End);
        if (reading.Relative || reading.Start > 1)
            window = $"EXCEPT({window}, {Prefix(reading.Start - 1L)})";
        var result = reading.Reduction switch
        {
            WindowReduction.Member => $"IF(CONTAINS(__ByWindow, {key}, {key}), 1, 0)",
            WindowReduction.Count => "COUNTROWS(__ByWindow) + 0",
            WindowReduction.Join when value != null && reading.Separator is { } delimiter =>
                $"CONCATENATEX(__ByWindow, {value}, \"{delimiter.Replace("\"", "\"\"")}\", {string.Join(", ", order)})",
            WindowReduction.Sum when value != null => $"SUMX(__ByWindow, {value})",
            WindowReduction.Mean when value != null => $"AVERAGEX(FILTER(__ByWindow, NOT ISBLANK({value})), {value})",
            _ => throw new InvalidOperationException("Unsupported ordered window reading.")
        };
        return $"({rows} VAR __ByWindow = {window} RETURN {AtOrigin(result)})";
    }
}
