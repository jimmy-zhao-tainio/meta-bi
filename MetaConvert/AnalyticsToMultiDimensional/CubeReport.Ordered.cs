using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToMultiDimensional;

public static partial class CubeReport
{
    private static string DisplayRows(string domain, string current, IReadOnlyList<int> keys)
    {
        if (keys.Count == 0) return $"Head({domain}, 0)";
        var choices = keys.Select((k, i) => FormattableString.Invariant($"WHEN {current} = {k} THEN {i + 1}"));
        var slot = $"CASE {string.Join(" ", choices)} ELSE NULL END";
        return $"Order(Filter({domain}, NOT IsEmpty({slot})), {slot}, BASC)";
    }

    private static string WindowReading(OrderedWindowReading reading,
        Func<string, string> hierarchy, Func<MemberExpression, string> operand, IReadOnlyList<int>? display)
    {
        var key = hierarchy(reading.KeyId);
        // Iterate the key level only, keeping the partition at its axis member.
        var rows = $"{key}.Levels(1).Members";
        var current = $"{key}.CurrentMember";
        if (reading.Displayed)
            rows = DisplayRows(rows, $"{current}.Properties(\"KEY0\", TYPED)",
                display ?? throw new InvalidOperationException("Bind the display order."));
        // Give the current member priority before stable sorting. Its ordinal
        // then counts strictly better members plus one, even for compound keys.
        if (reading.Reduction == WindowReduction.Place && !reading.Displayed)
            rows = $"Union({{{current}}}, {rows})";
        foreach (var sort in reading.Sorts.Reverse())
        {
            var value = sort.Value is MemberAttribute a
                ? $"{hierarchy(a.AttributeId)}.CurrentMember.Properties(\"KEY0\", TYPED)" : operand(sort.Value);
            rows = $"Order({rows}, {value}, {(sort.Descending ? "BDESC" : "BASC")})";
            rows = $"Order({rows}, IIF(IsEmpty({value}), 1, 0), BASC)";
        }

        var position = $"Rank({current}, {rows})";
        // Rank returns zero for an off-screen peer supplied by an enclosing
        // iterator. No relative reading is defined at that coordinate.
        string AtOrigin(string value) => reading.Displayed && reading.Relative
            ? $"IIF({position} > 0, {value}, NULL)" : value;
        if (reading.Reduction is WindowReduction.Place or WindowReduction.Position) return AtOrigin(position);
        string Prefix(long n)
        {
            var count = !reading.Relative ? Math.Max(0, n).ToString(System.Globalization.CultureInfo.InvariantCulture)
                : n < 0 ? FormattableString.Invariant($"IIF({position} <= {-n}, 0, {position} - {-n})")
                : FormattableString.Invariant($"{position} + {n}");
            return $"Head({rows}, {count})";
        }
        var window = !reading.Relative && reading.End == int.MaxValue ? rows : Prefix(reading.End);
        if (reading.Relative || reading.Start > 1)
            window = $"Except({window}, {Prefix(reading.Start - 1L)})";
        return AtOrigin(reading.Reduction switch
        {
            WindowReduction.Member => $"Count(Intersect({{{current}}}, {window}))",
            WindowReduction.Count => $"Count({window})",
            WindowReduction.Join when reading.Operand is { } text && reading.Separator is { } delimiter =>
                $"Generate({window}, {operand(text)}, \"{delimiter.Replace("\"", "\"\"")}\")",
            WindowReduction.Sum when reading.Operand is { } value => $"Sum({window}, {operand(value)})",
            WindowReduction.Mean when reading.Operand is { } value => $"Avg({window}, {operand(value)})",
            _ => throw new InvalidOperationException("Unsupported ordered window reading.")
        });
    }
}
