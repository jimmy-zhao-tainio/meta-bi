using System.Globalization;
using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToTabular;

public static partial class TabularReport
{
    private static string AttributeReading(string column, string type)
    {
        var value = $"CALCULATE(SELECTEDVALUE({column}))";
        return type == "meta:type:Boolean" ? $"IF({value}, 1, 0)" : value;
    }

    private static string InKeys(MemberInKeys selection, string key)
    {
        if (selection.Keys.Count == 0) return "0";
        var values = selection.Keys.Distinct().Select(k => k.ToString(CultureInfo.InvariantCulture));
        return $"IF({key} IN {{{string.Join(", ", values)}}}, 1, 0)";
    }

    private static string ScalarExpression(MemberFunction call, Func<MemberExpression, string> expression)
    {
        if (call.Function is ScalarFunction.Sin or ScalarFunction.BitAnd or ScalarFunction.Shift
            or ScalarFunction.Choose or ScalarFunction.Radix)
            return NumberExpression(call, expression);
        if (call.Function is ScalarFunction.ParseInteger or ScalarFunction.ExactText or ScalarFunction.FindText
            or ScalarFunction.CharacterCode or ScalarFunction.Character)
            return TextExpression(call, expression);
        if (call is { Function: ScalarFunction.Missing, Other: null })
            return $"IF(ISBLANK({expression(call.Operand)}), 1, 0)";
        bool unary = call.Function is ScalarFunction.Trim or ScalarFunction.Upper or ScalarFunction.Text or ScalarFunction.Not
            or ScalarFunction.Floor or ScalarFunction.Log or ScalarFunction.Exp;
        if (unary != (call.Other == null)) throw new InvalidOperationException("Wrong number of scalar operands.");
        var vars = $"VAR __ByArg = {expression(call.Operand)} ";
        var missing = "ISBLANK(__ByArg)";
        if (call.Other != null)
        {
            vars += $"VAR __ByOther = {expression(call.Other)} ";
            missing += " || ISBLANK(__ByOther)";
        }
        var value = call.Function switch
        {
            // TRIM collapses interior spaces. Slice only the outer ASCII spaces.
            ScalarFunction.Trim =>
                "(VAR __ByChars = FILTER(GENERATESERIES(1, LEN(__ByArg)), NOT EXACT(MID(__ByArg, [Value], 1), \" \")) " +
                "VAR __ByFirst = MINX(__ByChars, [Value]) " +
                "RETURN IF(ISEMPTY(__ByChars), \"\", MID(__ByArg, __ByFirst, MAXX(__ByChars, [Value]) - __ByFirst + 1)))",
            ScalarFunction.Upper => "UPPER(__ByArg)",
            ScalarFunction.Text => "FORMAT(__ByArg, \"0\", \"en-US\")",
            // Compare month and day directly so 29 February follows 28 February in every year.
            ScalarFunction.CompletedYears =>
                "YEAR(__ByOther) - YEAR(__ByArg) - IF(MONTH(__ByOther) * 100 + DAY(__ByOther) " +
                "< MONTH(__ByArg) * 100 + DAY(__ByArg), 1, 0)",
            ScalarFunction.Round => "ROUND(__ByArg, __ByOther)",
            ScalarFunction.Floor => "INT(__ByArg)",
            ScalarFunction.Log => "IF(__ByArg > 0, LN(__ByArg))",
            ScalarFunction.Exp => "EXP(__ByArg)",
            ScalarFunction.Power => "IF((__ByArg < 0 && __ByOther <> INT(__ByOther)) || " +
                "(__ByArg = 0 && __ByOther <= 0), BLANK(), POWER(__ByArg, __ByOther))",
            ScalarFunction.Concat => "__ByArg & __ByOther",
            ScalarFunction.Equal => "IF(__ByArg == __ByOther, 1, 0)",
            ScalarFunction.NotEqual => "IF(__ByArg <> __ByOther, 1, 0)",
            ScalarFunction.Greater => "IF(__ByArg > __ByOther, 1, 0)",
            ScalarFunction.GreaterOrEqual => "IF(__ByArg >= __ByOther, 1, 0)",
            ScalarFunction.Less => "IF(__ByArg < __ByOther, 1, 0)",
            ScalarFunction.LessOrEqual => "IF(__ByArg <= __ByOther, 1, 0)",
            ScalarFunction.And => "IF(__ByArg <> 0 && __ByOther <> 0, 1, 0)",
            ScalarFunction.Or => "IF(__ByArg <> 0 || __ByOther <> 0, 1, 0)",
            ScalarFunction.Not => "IF(__ByArg = 0, 1, 0)",
            _ => throw new InvalidOperationException("Unsupported scalar operation.")
        };
        return $"({vars}RETURN IF({missing}, BLANK(), {value}))";
    }
}
