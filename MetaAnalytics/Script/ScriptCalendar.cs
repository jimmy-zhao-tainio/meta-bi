using System.Globalization;

namespace MetaAnalytics.Script;

// Equal windows share the actual levels, independently of the sales measure,
// the author's spelling of the role or the observation taken on those days.
internal readonly record struct Window(HierarchyLevel Day, HierarchyLevel Level, string Kind, int Argument)
{
    internal void Validate()
    {
        if (Kind == "trailing")
        {
            if (Level != Day || Argument <= 0)
                throw new InvalidOperationException("Trailing windows require a day level and a positive day count.");
        }
        else if (Level.Hierarchy != Day.Hierarchy || Level == Day || Argument == int.MinValue)
            throw new InvalidOperationException("Expected a period level above the day in this calendar and a valid offset.");
    }

    internal static Window Read(MetaAnalyticsModel model, CalendarWindow window)
    {
        var day = window.DayLevel;
        var toDate = model.CalendarToDateList.Where(t => t.CalendarWindow == window).ToArray();
        var trailing = model.CalendarTrailingWindowList.Where(t => t.CalendarWindow == window).ToArray();
        var period = model.CalendarPeriodList.Where(t => t.CalendarWindow == window).ToArray();
        if (toDate.Length + trailing.Length + period.Length != 1)
            throw new InvalidOperationException($"Expected one selection for calendar window '{window.Id}'.");
        Window spec;
        if (toDate.Length == 1) spec = new(day, toDate[0].PeriodLevel, "toDate", 0);
        else if (trailing.Length == 1) spec = new(day, day, "trailing", Number(trailing[0].DayCount));
        else
        {
            var p = period[0];
            var whole = model.WholeCalendarPeriodList.Count(s => s.CalendarDaySelection == p.CalendarDaySelection);
            var same = model.CorrespondingCalendarDayList.Count(s => s.CalendarDaySelection == p.CalendarDaySelection);
            if (whole + same != 1)
                throw new InvalidOperationException($"Expected one day selection for calendar period '{p.Id}'.");
            spec = new(day, p.PeriodLevel, whole == 1 ? "period" : "corresponding", Number(p.Offset));
        }
        spec.Validate();
        return spec;

        static int Number(string text) => int.TryParse(text, NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture, out int n) ? n : throw new InvalidOperationException($"Invalid window value '{text}'.");
    }
}

internal static class ScriptCalendar
{
    internal static HierarchyLevel[] Levels(MetaAnalyticsModel model, Hierarchy h)
    {
        if (h.HierarchyKind == null || !model.NaturalHierarchyList.Any(n => n.HierarchyKind == h.HierarchyKind) ||
            model.UnnaturalHierarchyList.Any(n => n.HierarchyKind == h.HierarchyKind) ||
            model.UnspecifiedHierarchyStructureList.Any(n => n.HierarchyKind == h.HierarchyKind))
            throw new InvalidOperationException($"Expected a natural hierarchy for calendar '{h.Name}'.");
        var levels = model.HierarchyLevelList.Where(l => l.Hierarchy == h).ToArray();
        var order = new SortedDictionary<int, HierarchyLevel>();
        foreach (var level in levels)
            if (!int.TryParse(level.Ordinal, NumberStyles.Integer, CultureInfo.InvariantCulture, out int ordinal) ||
                !order.TryAdd(ordinal, level))
                throw new InvalidOperationException($"Invalid or duplicate level order in calendar '{h.Name}'.");
        var ordered = order.Values.ToArray();
        Validate(h, ordered);
        return ordered;
    }

    internal static void Validate(Hierarchy h, HierarchyLevel[] levels)
    {
        if (levels.Length == 0 || levels.DistinctBy(l => l.Name).Count() != levels.Length ||
            levels.DistinctBy(l => l.Attribute).Count() != levels.Length ||
            levels.Any(l => l.Attribute.Table != h.Table))
            throw new InvalidOperationException($"Calendar '{h.Name}' requires distinct levels on '{h.Table.Name}'.");
        var day = levels[^1].Attribute;
        if (day.IsKey != "true" || day.IsNullable == "true" || day.DataTypeId is not ("meta:type:Date" or "meta:type:DateTime"))
            throw new InvalidOperationException($"Calendar '{h.Name}' must end at the date key.");
        foreach (var level in levels[..^1])
            if (level.Attribute.IsNullable == "true" ||
                level.Attribute.DataTypeId is not ("meta:type:Int32" or "meta:type:Int64" or "meta:type:Date" or "meta:type:DateTime"))
                throw new InvalidOperationException($"Period '{level.Name}' requires a non-null ordered integer or date key.");
    }

    internal static Observation Result(MetaAnalyticsModel model, CalendarResult result)
    {
        var kinds = model.CalendarTotalList.Where(x => x.CalendarResult == result).Select(_ => Observation.Total)
            .Concat(model.FirstCalendarDayList.Where(x => x.CalendarResult == result).Select(_ => Observation.FirstDay))
            .Concat(model.LastCalendarDayList.Where(x => x.CalendarResult == result).Select(_ => Observation.LastDay))
            .Concat(model.FirstPresentCalendarObservationList.Where(x => x.CalendarResult == result).Select(_ => Observation.FirstPresent))
            .Concat(model.LastPresentCalendarObservationList.Where(x => x.CalendarResult == result).Select(_ => Observation.LastPresent))
            .Take(2).ToArray();
        return kinds.Length == 1 ? kinds[0] :
            throw new InvalidOperationException($"Expected one observation for calendar result '{result.Id}'.");
    }
}
