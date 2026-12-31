using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToMultiDimensional;

public static partial class CubeReport
{
    private static string AttributeReading(string value, string type) =>
        type == "meta:type:Boolean" ? $"IIF({value}, 1, 0)" : value;

    private static string InKeys(MemberInKeys selection, string key)
    {
        if (selection.Keys.Count == 0) return "0";
        var tests = selection.Keys.Distinct().Select(k => FormattableString.Invariant($"{key} = {k}"));
        return $"IIF({string.Join(" OR ", tests)}, 1, 0)";
    }

    private static string ScalarExpression(MemberFunction call, Func<MemberExpression, string> expression,
        Func<string, string, string> define)
    {
        if (call.Function is ScalarFunction.Sin or ScalarFunction.BitAnd or ScalarFunction.Shift
            or ScalarFunction.Choose or ScalarFunction.Radix)
            return NumberExpression(call, v => define("__ByNum", expression(v)));
        if (call.Function is ScalarFunction.ParseInteger or ScalarFunction.ExactText or ScalarFunction.FindText
            or ScalarFunction.CharacterCode or ScalarFunction.Character)
            return TextExpression(call, v => define("__ByText", expression(v)));
        if (call is { Function: ScalarFunction.Missing, Other: null })
            return $"IIF(IsEmpty({expression(call.Operand)}), 1, 0)";
        bool unary = call.Function is ScalarFunction.Trim or ScalarFunction.Upper or ScalarFunction.Text or ScalarFunction.Not
            or ScalarFunction.Floor or ScalarFunction.Log or ScalarFunction.Exp;
        if (unary != (call.Other == null)) throw new InvalidOperationException("Wrong number of scalar operands.");
        var a = define("__ByArg", expression(call.Operand));
        var b = call.Other == null ? null : define("__ByOther", expression(call.Other));
        var missing = b == null ? $"IsEmpty({a})" : $"IsEmpty({a}) OR IsEmpty({b})";
        var value = call.Function switch
        {
            ScalarFunction.Trim => $"VBA!Trim({a})",
            ScalarFunction.Upper => $"VBA!UCase({a})",
            ScalarFunction.Text => $"VBA!CStr({a})",
            ScalarFunction.CompletedYears =>
                $"VBA!Year({b}) - VBA!Year({a}) - IIF(VBA!Month({b}) * 100 + VBA!Day({b}) " +
                $"< VBA!Month({a}) * 100 + VBA!Day({a}), 1, 0)",
            // VBA Round ties to even. Scale the magnitude in decimal before restoring the sign.
            ScalarFunction.Round => $"IIF({a} < 0, -1, 1) * Int(CDec(Abs({a})) * CDec(10 ^ {b}) + CDec(0.5)) / CDec(10 ^ {b})",
            ScalarFunction.Floor => $"VBA!Int({a})",
            ScalarFunction.Log => $"IIF({a} > 0, VBA![Log]({a}) HINT STRICT, NULL)",
            ScalarFunction.Exp => $"VBA!Exp({a})",
            ScalarFunction.Power => $"IIF(({a} < 0 AND {b} <> VBA!Int({b})) OR ({a} = 0 AND {b} <= 0), " +
                $"NULL, (({a}) ^ ({b})) HINT STRICT)",
            ScalarFunction.Concat => $"CStr({a}) + CStr({b})",
            ScalarFunction.Equal => $"IIF({a} = {b}, 1, 0)",
            ScalarFunction.NotEqual => $"IIF({a} <> {b}, 1, 0)",
            ScalarFunction.Greater => $"IIF({a} > {b}, 1, 0)",
            ScalarFunction.GreaterOrEqual => $"IIF({a} >= {b}, 1, 0)",
            ScalarFunction.Less => $"IIF({a} < {b}, 1, 0)",
            ScalarFunction.LessOrEqual => $"IIF({a} <= {b}, 1, 0)",
            ScalarFunction.And => $"IIF(({a} <> 0) AND ({b} <> 0), 1, 0)",
            ScalarFunction.Or => $"IIF(({a} <> 0) OR ({b} <> 0), 1, 0)",
            ScalarFunction.Not => $"IIF({a} = 0, 1, 0)",
            _ => throw new InvalidOperationException("Unsupported scalar operation.")
        };
        return $"IIF({missing}, NULL, ({value}) HINT STRICT)";
    }
}
