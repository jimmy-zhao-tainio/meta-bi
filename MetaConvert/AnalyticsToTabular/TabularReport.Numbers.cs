using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToTabular;

public static partial class TabularReport
{
    private static string NumberExpression(MemberFunction f, Func<MemberExpression,string> read)
    {
        var a = read(f.Operand);
        if (f is { Function: ScalarFunction.Sin, Other: null })
            return $"(VAR __ByAngle = {a} RETURN IF(NOT ISBLANK(__ByAngle), SIN(__ByAngle)))";
        if (f.Other == null) throw new InvalidOperationException("Expected two numeric operands.");
        var b = read(f.Other);
        // The integer operations reject fractions before any native coercion.
        // A byte shift discards bits outside the word in either direction.
        var (domain, value) = f.Function switch
        {
            ScalarFunction.BitAnd => ("__ByN <= 255 && __ByK >= 0 && __ByK <= 255", ByteIntersection()),
            ScalarFunction.Shift => ("__ByN <= 255 && __ByK >= -8 && __ByK <= 8",
                "MOD(INT(__ByN * POWER(2, __ByK)), 256)"),
            ScalarFunction.Choose => ("__ByN <= 32 && __ByK >= 0 && __ByK <= __ByN",
                "IF(__ByK = 0 || __ByN = __ByK, 1, COMBIN(__ByN, __ByK))"),
            ScalarFunction.Radix => ("__ByN <= 255 && __ByK >= 2 && __ByK <= 16", ByteDigits()),
            _ => throw new InvalidOperationException("Unexpected numeric operation.")
        };
        return $"(VAR __ByN = {a} VAR __ByK = {b} RETURN IF(NOT ISBLANK(__ByN) && NOT ISBLANK(__ByK) && " +
            $"__ByN >= 0 && __ByN = INT(__ByN) && __ByK = INT(__ByK) && {domain}, {value}))";

        static string ByteIntersection() => string.Join(" + ", Enumerable.Range(0, 8).Select(i =>
            FormattableString.Invariant($"{1 << i} * MOD(INT(__ByN / {1 << i}), 2) * MOD(INT(__ByK / {1 << i}), 2)")));

        static string ByteDigits() => string.Join(" & ", Enumerable.Range(0, 8).Reverse().Select(i =>
        {
            string q = FormattableString.Invariant($"INT(__ByN / POWER(__ByK, {i}))");
            string digit = $"MID(\"0123456789ABCDEF\", 1 + MOD({q}, __ByK), 1)";
            return i == 0 ? digit : $"IF({q} > 0, {digit}, \"\")";
        }));
    }
}
