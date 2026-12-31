using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToMultiDimensional;

public static partial class CubeReport
{
    private static string CalendarExpression(CalendarScalar d, Func<MemberExpression, string> read)
    {
        var binary = d.Function is CalendarFunction.ShiftMonths or CalendarFunction.DaysBetween or CalendarFunction.AddDays;
        if (binary != (d.Other != null)) throw new InvalidOperationException("Wrong number of calendar operands.");

        var a = read(d.Operand);
        var b = d.Other == null ? null : read(d.Other);
        var missing = b == null ? $"IsEmpty({a})" : $"IsEmpty({a}) OR IsEmpty({b})";
        var result = d.Function switch
        {
            CalendarFunction.Year => $"VBA!Year({a})",
            CalendarFunction.Month => $"VBA!Month({a})",
            CalendarFunction.Day => $"VBA!Day({a})",
            CalendarFunction.MonthStart => $"VBA!DateSerial(VBA!Year({a}), VBA!Month({a}), 1)",
            CalendarFunction.MonthEnd => $"VBA!DateSerial(VBA!Year({a}), VBA!Month({a}) + 1, 0)",
            CalendarFunction.ShiftMonths => $"VBA!DateAdd(\"m\", {b}, {a})",
            CalendarFunction.AddDays => $"VBA!DateAdd(\"d\", {b}, {a})",
            CalendarFunction.DaysBetween => $"VBA!DateDiff(\"d\", {a}, {b})",
            _ => throw new InvalidOperationException("Unsupported calendar operation.")
        };
        return $"IIF({missing}, NULL, ({result}) HINT STRICT)";
    }
}
