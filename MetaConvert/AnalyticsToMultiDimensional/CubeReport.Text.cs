using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToMultiDimensional;

public static partial class CubeReport
{
    private static string TextExpression(MemberFunction f, Func<MemberExpression, string> read)
    {
        var a = read(f.Operand);
        var b = f.Other == null ? null : read(f.Other);
        var missing = $"IsEmpty({a})";
        if (b != null && f.Function != ScalarFunction.ParseInteger) missing += $" OR IsEmpty({b})";
        var value = f.Function switch
        {
            // StrComp honors binary comparison. InStr always folds case and ignores compare.
            ScalarFunction.ExactText when b != null => $"IIF(VBA!StrComp({a}, {b}, 0) = 0, 1, 0)",
            ScalarFunction.FindText when b != null => FindText(a, b),
            // AscW prevents an out-of-alphabet letter from folding to its ASCII approximation.
            ScalarFunction.CharacterCode when b == null =>
                $"IIF(VBA!Len({a}) > 0, IIF(VBA!AscW({a}) >= 32 AND VBA!AscW({a}) <= 126, " +
                $"VBA!AscW({a}), NULL) HINT STRICT, NULL)",
            ScalarFunction.Character when b == null =>
                $"IIF({a} >= 32 AND {a} <= 126, VBA!Chr({a}) HINT STRICT, NULL)",
            ScalarFunction.ParseInteger => ParseInteger(a, b ?? "NULL"),
            _ => throw new InvalidOperationException("Invalid text operation.")
        };
        return $"IIF({missing}, NULL, ({value}) HINT STRICT)";
    }

    private static string FindText(string needle, string text)
    {
        var index = $"VBA!InStr(1, VBA!UCase({text}), VBA!UCase({needle}))";
        return $"IIF(VBA!Len({needle}) > 0 AND {index} > 0, {index}, NULL)";
    }

    // Val accepts numeric prefixes, so check the entire spelling first.
    // Pad unused positions with zeros only for the fixed-width digit checks.
    private static string ParseInteger(string input, string invalid)
    {
        var digits = $"VBA!Len({input}) - IIF(VBA!InStr(1, \"+-\", VBA!Left({input}, 1)) > 0, 1, 0)";
        var checks = Enumerable.Range(1, 16).Select(i =>
        {
            var alphabet = i == 1 ? "+-0123456789" : "0123456789";
            return FormattableString.Invariant(
                $"VBA!InStr(1, \"{alphabet}\", VBA!Mid({input} + \"0000000000000000\", {i}, 1)) > 0");
        });
        return $"IIF({digits} >= 1 AND {digits} <= 15 AND {string.Join(" AND ", checks)}, " +
            $"VBA!Val({input}) HINT STRICT, {invalid})";
    }
}
