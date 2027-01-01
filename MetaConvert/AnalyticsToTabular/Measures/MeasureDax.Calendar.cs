using MetaAnalytics;

namespace MetaConvert.AnalyticsToTabular;

public sealed partial class MeasureDax
{
    private enum Observation { Total, FirstDay, LastDay, FirstPresent, LastPresent }

    private Term Calendar(CalendarMeasure calculation)
    {
        var window = calculation.CalendarWindow;
        var dayLevel = window.DayLevel;
        var calendar = dayLevel.Hierarchy.Table.Name;
        var table = Name(calendar, quoted: true);
        var day = Field(dayLevel.Attribute.Name, calendar);
        var clear = Call("REMOVEFILTERS", table);
        var value = Read(calculation.SourceMeasure);
        var anchor = Name("__Anchor");
        var days = Name("__Days");
        var bindings = new List<(string, Term)> { ("__Anchor", Call("MAX", day)) };

        var trailing = source.CalendarTrailingWindowList.SingleOrDefault(x => x.CalendarWindow.Id == window.Id);
        var toDate = source.CalendarToDateList.SingleOrDefault(x => x.CalendarWindow.Id == window.Id);
        var shifted = source.CalendarPeriodList.SingleOrDefault(x => x.CalendarWindow.Id == window.Id);
        if ((trailing == null ? 0 : 1) + (toDate == null ? 0 : 1) + (shifted == null ? 0 : 1) != 1)
            throw new InvalidOperationException($"Expected one calendar selection for window '{window.Id}'.");
        if (trailing != null)
        {
            bindings.Add(("__Days", Call("CALCULATETABLE", Call("VALUES", day), clear)));
            bindings.Add(("__Window", Call("TOPN", Number(Integer(trailing.DayCount)),
                Call("FILTER", days, AtMost(day, anchor)), day, Direction(true))));
        }
        else
        {
            var level = toDate?.PeriodLevel ?? shifted!.PeriodLevel;
            var period = Field(level.Attribute.Name, calendar);
            bindings.Add(("__Days", Call("CALCULATETABLE", Call("SUMMARIZE", table, day, period), clear)));
            bindings.Add(("__CurrentPeriod", Call("MAXX", Call("FILTER", days, Equal(day, anchor)), period)));
            if (shifted == null)
                bindings.Add(("__Window", Call("FILTER", days,
                    And(Equal(period, Name("__CurrentPeriod")), AtMost(day, anchor)))));
            else
                ShiftedWindow(bindings, shifted, period, day, clear);
        }

        var observation = observations[calculation.CalendarResult.Id].Single();
        var candidates = Name("__Window");
        if (observation is Observation.FirstPresent or Observation.LastPresent)
        {
            var sample = Call("CALCULATE", value, clear, Equal(day, Name("__Candidate")));
            bindings.Add(("__Eligible", Call("FILTER", candidates, Let([("__Candidate", day)], Present(sample)))));
            candidates = Name("__Eligible");
        }
        var descending = observation is Observation.LastDay or Observation.LastPresent;
        bindings.Add(("__ResultDays", observation == Observation.Total
            ? candidates
            : Call("TOPN", Number(1), candidates, day, Direction(descending))));
        var selected = Name("__ResultDays");
        var dates = Call("TREATAS", Call("SELECTCOLUMNS", selected, Text("CalendarDate"), day), day);
        return Let(bindings, Call("IF", And(Present(anchor), Not(Call("ISEMPTY", selected))),
            Call("CALCULATE", value, clear, dates)));
    }

    private void ShiftedWindow(List<(string, Term)> bindings, CalendarPeriod selection, Term period, Term day, Term clear)
    {
        var offset = Integer(selection.Offset);
        var count = Group(Plus(Call("ABS", Number(offset)), Number(1)));
        var current = Name("__CurrentPeriod");
        var included = offset < 0 ? AtMost(period, current) : AtLeast(period, current);
        var periods = Name("__Periods");
        var days = Name("__Days");
        bindings.Add(("__PeriodKeys", Call("CALCULATETABLE", Call("VALUES", period), clear)));
        bindings.Add(("__Periods", Call("TOPN", count, Call("FILTER", Name("__PeriodKeys"), included),
            period, Direction(offset < 0))));
        bindings.Add(("__TargetPeriod", Call(offset < 0 ? "MINX" : "MAXX", periods, period)));
        bindings.Add(("__PeriodDays", Call("FILTER", days,
            And(Equal(Call("COUNTROWS", periods), count), Equal(period, Name("__TargetPeriod"))))));
        var periodDays = Name("__PeriodDays");
        if (!correspondingDay[selection.CalendarDaySelection.Id].Single())
        {
            bindings.Add(("__Window", periodDays));
            return;
        }

        // Correspondence is ordinal within the period. Short periods must
        // yield no date instead of repeating their last available day.
        var elapsed = Call("FILTER", days, And(Equal(period, current), AtMost(day, Name("__Anchor"))));
        bindings.Add(("__Position", Call("COUNTROWS", elapsed)));
        var position = Name("__Position");
        var prefix = Call("TOPN", position, periodDays, day, Direction(false));
        var candidate = Call("TOPN", Number(1), prefix, day, Direction(true));
        bindings.Add(("__Window", Call("FILTER", candidate, AtLeast(Call("COUNTROWS", periodDays), position))));
    }
}
