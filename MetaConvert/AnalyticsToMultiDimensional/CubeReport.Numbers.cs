using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToMultiDimensional;

public static partial class CubeReport
{
    private static string NumberExpression(MemberFunction f, Func<MemberExpression,string> read)
    {
        var a = $"({read(f.Operand)})";
        if (f is { Function: ScalarFunction.Sin, Other: null })
            return $"IIF(IsEmpty({a}), NULL, VBA!Sin({a}) HINT STRICT)";
        if (f.Other == null) throw new InvalidOperationException("Expected two numeric operands.");
        var b = $"({read(f.Other)})";
        var (domain, value) = f.Function switch
        {
            ScalarFunction.BitAnd => ($"{a} <= 255 AND {b} >= 0 AND {b} <= 255", ByteIntersection()),
            ScalarFunction.Shift => ($"{a} <= 255 AND {b} >= -8 AND {b} <= 8",
                $"VBA!Int({a} * (2 ^ {b})) - 256 * VBA!Int({a} * (2 ^ {b}) / 256)"),
            ScalarFunction.Choose => ($"{a} <= 32 AND {b} >= 0 AND {b} <= {a}", Combinations()),
            ScalarFunction.Radix => ($"{a} <= 255 AND {b} >= 2 AND {b} <= 16", ByteDigits()),
            _ => throw new InvalidOperationException("Unexpected numeric operation.")
        };
        return $"IIF(IsEmpty({a}) OR IsEmpty({b}), NULL, IIF({a} >= 0 AND {a} = VBA!Int({a}) AND " +
            $"{b} = VBA!Int({b}) AND {domain}, ({value}) HINT STRICT, NULL) HINT STRICT)";

        string ByteIntersection()
        {
            static string Bit(string x, int w) =>
                FormattableString.Invariant($"(VBA!Int({x} / {w}) - 2 * VBA!Int({x} / {2 * w}))");
            return string.Join(" + ", Enumerable.Range(0, 8).Select(i =>
                FormattableString.Invariant($"{1 << i} * {Bit(a, 1 << i)} * {Bit(b, 1 << i)}")));
        }

        string Combinations()
        {
            // C(n,k) = C(n,n-k). For n <= 32 at most 16 factors contribute
            // and the largest result, C(32,16), fits in a signed 32-bit integer.
            var factors = Enumerable.Range(1, 16).Select(i => FormattableString.Invariant(
                $"IIF({b} >= {i} AND {a} - {b} >= {i}, ({a} - {i - 1}) / {i}, 1)"));
            return $"VBA!Int(0.5 + {string.Join(" * ", factors)})";
        }

        string ByteDigits() => string.Join(" + ", Enumerable.Range(0, 8).Reverse().Select(i =>
        {
            string q = FormattableString.Invariant($"VBA!Int({a} / ({b} ^ {i}))");
            string digit = $"VBA!Mid(\"0123456789ABCDEF\", 1 + {q} - {b} * VBA!Int({q} / {b}), 1)";
            return i == 0 ? digit : $"IIF({q} > 0, {digit}, \"\")";
        }));
    }
}
