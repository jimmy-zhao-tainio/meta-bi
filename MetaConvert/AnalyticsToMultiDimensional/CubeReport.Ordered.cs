using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToMultiDimensional;

public static partial class CubeReport
{
    private static string WindowReading(OrderedWindowReading reading,
        Func<string, string> hierarchy, Func<string, string> measure, Func<MemberExpression, string> operand)
    {
        var key = hierarchy(reading.KeyId);
        // Iterate the key level only, keeping the partition at its axis member.
        var rows = $"{key}.Levels(1).Members";
        foreach (var sort in reading.Sorts.Reverse())
        {
            var value = sort.IsMeasure ? measure(sort.Id)
                : $"{hierarchy(sort.Id)}.CurrentMember.Properties(\"KEY0\", TYPED)";
            rows = $"Order({rows}, {value}, {(sort.Descending ? "BDESC" : "BASC")})";
            rows = $"Order({rows}, IIF(IsEmpty({value}), 1, 0), BASC)";
        }

        var current = $"{key}.CurrentMember";
        var position = $"Rank({current}, {rows})";
        string Prefix(long n)
        {
            var count = !reading.Relative ? Math.Max(0, n).ToString(System.Globalization.CultureInfo.InvariantCulture)
                : n < 0 ? FormattableString.Invariant($"IIF({position} <= {-n}, 0, {position} - {-n})")
                : FormattableString.Invariant($"{position} + {n}");
            return $"Head({rows}, {count})";
        }
        var window = Prefix(reading.End);
        if (reading.Relative || reading.Start > 1)
            window = $"Except({window}, {Prefix(reading.Start - 1L)})";
        return reading.Reduction switch
        {
            WindowReduction.Member => $"Count(Intersect({{{current}}}, {window}))",
            WindowReduction.Count => $"Count({window})",
            WindowReduction.Sum when reading.Operand is { } value => $"Sum({window}, {operand(value)})",
            WindowReduction.Mean when reading.Operand is { } value => $"Avg({window}, {operand(value)})",
            _ => throw new InvalidOperationException("Unsupported ordered window reading.")
        };
    }
}
