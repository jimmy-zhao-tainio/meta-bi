using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToTabular;

public static partial class TabularReport
{
    private static string CalendarExpression(CalendarScalar d, Func<MemberExpression, string> read)
    {
        var binary = d.Function is CalendarFunction.ShiftMonths or CalendarFunction.DaysBetween or CalendarFunction.AddDays;
        if (binary != (d.Other != null)) throw new InvalidOperationException("Wrong number of calendar operands.");

        var vars = $"VAR __ByDate = {read(d.Operand)} ";
        var missing = "ISBLANK(__ByDate)";
        if (d.Other != null)
        {
            vars += $"VAR __ByDateArg = {read(d.Other)} ";
            missing += " || ISBLANK(__ByDateArg)";
        }
        var result = d.Function switch
        {
            CalendarFunction.Year => "YEAR(__ByDate)",
            CalendarFunction.Month => "MONTH(__ByDate)",
            CalendarFunction.Day => "DAY(__ByDate)",
            CalendarFunction.MonthStart => "DATE(YEAR(__ByDate), MONTH(__ByDate), 1)",
            CalendarFunction.MonthEnd => "EOMONTH(__ByDate, 0)",
            // EDATE clamps to the last valid day instead of rolling into the next month.
            CalendarFunction.ShiftMonths => "EDATE(__ByDate, __ByDateArg)",
            CalendarFunction.AddDays => "DATE(YEAR(__ByDate), MONTH(__ByDate), DAY(__ByDate) + __ByDateArg)",
            CalendarFunction.DaysBetween => "DATEDIFF(__ByDate, __ByDateArg, DAY)",
            _ => throw new InvalidOperationException("Unsupported calendar operation.")
        };
        return $"({vars}RETURN IF({missing}, BLANK(), {result}))";
    }
}
