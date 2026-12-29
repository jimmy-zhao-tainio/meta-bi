using System.Globalization;

namespace MetaAnalytics.Script;

internal sealed partial class ScriptModelBuilder
{
    private readonly Dictionary<string, HierarchyLevel[]> calendars = new(StringComparer.Ordinal);
    private readonly Dictionary<Window, CalendarWindow> windows = [];
    private readonly Dictionary<Observation, CalendarResult> observations = [];

    private void BindCalendars()
    {
        HierarchyKind? kind = null;
        foreach (var declaration in module.Calendars)
        {
            var name = declaration.Name;
            var domain = DomainFor(declaration.Role);
            if (calendars.ContainsKey(name.Text) || model.HierarchyList.Any(h => h.Table.AnalyticsModel == owner && h.Name == name.Text))
                throw name.Error($"Calendar '{name.Text}' is already defined.");
            if (kind == null)
            {
                var id = owner.Id + ":by:natural";
                kind = model.NaturalHierarchyList.SingleOrDefault(n => n.HierarchyKind.Id == id)?.HierarchyKind;
                if (kind == null)
                {
                    kind = Add(model.HierarchyKindList, new HierarchyKind { Id = id }, x => x.Id);
                    Add(model.NaturalHierarchyList, new NaturalHierarchy { Id = id + ":type", HierarchyKind = kind }, x => x.Id);
                }
            }
            var hierarchy = Add(model.HierarchyList, new Hierarchy
            {
                Id = domain.Id + ":hierarchy:" + Escape(name.Text), Name = name.Text, Table = domain, HierarchyKind = kind
            }, x => x.Id);
            var levels = new HierarchyLevel[declaration.Levels.Count];
            for (int i = 0; i < levels.Length; i++)
            {
                var (level, field) = declaration.Levels[i];
                var column = columns.GetValueOrDefault((domain, field.Text)) ??
                    model.AttributeList.SingleOrDefault(a => a.Table == domain && a.Name == field.Text)
                    ?? throw field.Error($"Unknown column '{field.Text}' on '{domain.Name}'.");
                levels[i] = Add(model.HierarchyLevelList, new HierarchyLevel
                {
                    Id = hierarchy.Id + ":level:" + Escape(level.Text), Name = level.Text,
                    Hierarchy = hierarchy, Attribute = column, Ordinal = ((i + 1) * 10).ToString(CultureInfo.InvariantCulture)
                }, x => x.Id);
            }
            try { ScriptCalendar.Validate(hierarchy, levels); }
            catch (InvalidOperationException ex) { throw name.Error(ex.Message); }
            calendars.Add(name.Text, levels);
        }
    }

    private void AddCalendarReading(Measure measure, CalendarReading reading, Measure source, Table? home)
    {
        if (home != null && home != source.Table)
            throw reading.Source.Error("A calendar reading and its source measure must belong to the same fact table.");

        var name = reading.Calendar;
        if (!calendars.TryGetValue(name.Text, out var levels))
        {
            var matches = model.HierarchyList.Where(h => h.Table.AnalyticsModel == owner && h.Name == name.Text).ToArray();
            if (matches.Length != 1) throw name.Error($"Expected one calendar named '{name.Text}'.");
            try { levels = ScriptCalendar.Levels(model, matches[0]); }
            catch (InvalidOperationException ex) { throw name.Error(ex.Message); }
            calendars.Add(name.Text, levels);
        }
        var level = levels.SingleOrDefault(l => l.Name == reading.Level.Text)
            ?? throw reading.Level.Error($"Unknown level '{reading.Level.Text}' in calendar '{name.Text}'.");
        var day = levels[^1];
        var link = ActiveLink(source.Table, day.Hierarchy.Table, day.Attribute, name);
        var spec = new Window(day, level, reading.Window, reading.Argument);
        try { spec.Validate(); }
        catch (InvalidOperationException ex) { throw reading.Level.Error(ex.Message); }
        measure.Table = source.Table;
        Add(model.CalendarMeasureList, new CalendarMeasure
        {
            Id = measure.Id + ":calendar", Measure = measure, SourceMeasure = source,
            Relationship = link, CalendarWindow = BindWindow(spec), CalendarResult = BindResult(reading.Result)
        }, x => x.Id);
    }

    private CalendarWindow BindWindow(Window spec)
    {
        if (windows.TryGetValue(spec, out var found)) return found;
        foreach (var saved in model.CalendarWindowList.Where(w => w.DayLevel == spec.Day))
            if (Window.Read(model, saved) == spec) return windows[spec] = saved;

        var number = spec.Argument.ToString(CultureInfo.InvariantCulture);
        var id = spec.Level.Id + ":window:" + spec.Kind + ":" + number;
        var window = Add(model.CalendarWindowList, new CalendarWindow { Id = id, DayLevel = spec.Day }, x => x.Id);
        if (spec.Kind == "toDate")
            Add(model.CalendarToDateList, new CalendarToDate
                { Id = id + ":start", CalendarWindow = window, PeriodLevel = spec.Level }, x => x.Id);
        else if (spec.Kind == "trailing")
            Add(model.CalendarTrailingWindowList, new CalendarTrailingWindow
                { Id = id + ":days", CalendarWindow = window, DayCount = number }, x => x.Id);
        else
        {
            var selection = Add(model.CalendarDaySelectionList, new CalendarDaySelection { Id = id + ":selection" }, x => x.Id);
            if (spec.Kind == "period")
                Add(model.WholeCalendarPeriodList, new WholeCalendarPeriod
                    { Id = selection.Id + ":type", CalendarDaySelection = selection }, x => x.Id);
            else
                Add(model.CorrespondingCalendarDayList, new CorrespondingCalendarDay
                    { Id = selection.Id + ":type", CalendarDaySelection = selection }, x => x.Id);
            Add(model.CalendarPeriodList, new CalendarPeriod
            {
                Id = id + ":period", CalendarWindow = window, PeriodLevel = spec.Level,
                Offset = number, CalendarDaySelection = selection
            }, x => x.Id);
        }
        return windows[spec] = window;
    }

    private CalendarResult BindResult(Observation kind)
    {
        if (observations.TryGetValue(kind, out var found)) return found;
        foreach (var saved in model.CalendarResultList)
            if (ScriptCalendar.Result(model, saved) == kind) return observations[kind] = saved;
        var result = Add(model.CalendarResultList, new CalendarResult { Id = owner.Id + ":by:" + kind }, x => x.Id);
        var id = result.Id + ":type";
        switch (kind)
        {
            case Observation.Total: Add(model.CalendarTotalList, new CalendarTotal { Id = id, CalendarResult = result }, x => x.Id); break;
            case Observation.FirstDay: Add(model.FirstCalendarDayList, new FirstCalendarDay { Id = id, CalendarResult = result }, x => x.Id); break;
            case Observation.LastDay: Add(model.LastCalendarDayList, new LastCalendarDay { Id = id, CalendarResult = result }, x => x.Id); break;
            case Observation.FirstPresent: Add(model.FirstPresentCalendarObservationList, new FirstPresentCalendarObservation { Id = id, CalendarResult = result }, x => x.Id); break;
            case Observation.LastPresent: Add(model.LastPresentCalendarObservationList, new LastPresentCalendarObservation { Id = id, CalendarResult = result }, x => x.Id); break;
        }
        return observations[kind] = result;
    }
}
