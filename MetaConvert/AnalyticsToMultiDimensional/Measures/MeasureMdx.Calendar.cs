using A = MetaAnalytics;

namespace MetaConvert.AnalyticsToMultiDimensional;

public sealed partial class MeasureMdx
{
    private void DefineCalendars()
    {
        foreach (var row in source.CalendarMeasureList)
        {
            var days = Dates(row.CalendarWindow);
            var result = row.CalendarResult;
            if (source.CalendarTotalList.Any(x => x.CalendarResult == result))
            {
                Total(row.Measure, row.SourceMeasure, days, guardEmpty: true);
                continue;
            }

            var operand = Read(row.SourceMeasure);
            bool first = source.FirstCalendarDayList.Any(x => x.CalendarResult == result) ||
                source.FirstPresentCalendarObservationList.Any(x => x.CalendarResult == result);
            if (source.FirstPresentCalendarObservationList.Any(x => x.CalendarResult == result) ||
                source.LastPresentCalendarObservationList.Any(x => x.CalendarResult == result))
                days = NonEmpty(days, operand);
            Publish(row.Measure, Call("Sum", Call(first ? "Head" : "Tail", days, Number(1)), operand));
        }
    }

    private Expr Dates(A.CalendarWindow window)
    {
        var day = window.DayLevel;
        var hierarchy = Column(day.Hierarchy.Table.Name, day.Hierarchy.Name);
        var level = Property(hierarchy, day.Name, true);
        var anchor = Call("ClosingPeriod", level, Property(hierarchy, "CurrentMember"));

        var toDate = source.CalendarToDateList.SingleOrDefault(x => x.CalendarWindow == window);
        if (toDate != null)
            return Call("PeriodsToDate", Property(hierarchy, toDate.PeriodLevel.Name, true), anchor);
        var trailing = source.CalendarTrailingWindowList.SingleOrDefault(x => x.CalendarWindow == window);
        if (trailing != null)
            return Call("LastPeriods", Integer(trailing.DayCount), anchor);

        var period = source.CalendarPeriodList.Single(x => x.CalendarWindow == window);
        var periodLevel = Property(hierarchy, period.PeriodLevel.Name, true);
        var shifted = Method(Call("Ancestor", anchor, periodLevel), "Lead", Integer(period.Offset));
        var days = Call("Descendants", shifted, level);
        if (!source.CorrespondingCalendarDayList.Any(x => x.CalendarDaySelection == period.CalendarDaySelection))
            return days;
        var index = Minus(Count(Call("PeriodsToDate", periodLevel, anchor)), Number(1));
        return Call("Subset", days, index, Number(1));
    }

    // MdxTotalScope: aggregate physical operands first, then evaluate the
    // calculation once. Intermediate scalars are shared hidden cube members.
    private void Total(A.Measure output, A.Measure value, Expr tuples, bool guardEmpty)
    {
        var pending = new Queue<A.Measure>();
        var helpers = new Dictionary<A.Measure, string>();
        Expr formula = scalars.TryGetValue(value, out var scalar) ? scalar(Scoped) : Scoped(value);
        Publish(output, guardEmpty ? If(Equal(Count(tuples), Number(0)), Empty, formula) : formula);
        while (pending.TryDequeue(out var helper))
        {
            string id = FormattableString.Invariant($"meta:window:{Length(output.Id)}:{output.Id}:{helper.Id}");
            calculations.Add(id, new(helpers[helper], scalars[helper](Scoped), null, true));
        }

        Expr Scoped(A.Measure operand)
        {
            if (operand.SourceAttribute != null)
            {
                bool sum = source.SumAggregateFunctionList.Any(x => x.AggregateFunction == operand.AggregateFunction);
                return Call(sum ? "Sum" : "Aggregate", tuples, Read(operand));
            }
            if (constants.Contains(operand)) return Read(operand);
            if (!scalars.ContainsKey(operand))
                throw new InvalidOperationException($"Measure '{operand.Id}' cannot participate in a scoped total.");
            if (!helpers.TryGetValue(operand, out var name))
            {
                name = FormattableString.Invariant($"__MetaWindow_{Length(output.Name)}_{output.Name}_{operand.Name}");
                helpers.Add(operand, name);
                pending.Enqueue(operand);
            }
            return Member(name);
        }

        // Match WeaveScript LEN when forming the shared identity and name.
        static int Length(string text) => text.TrimEnd(' ').Length;
    }
}
