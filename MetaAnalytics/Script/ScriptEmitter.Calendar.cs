using System.Globalization;

namespace MetaAnalytics.Script;

internal sealed partial class ScriptEmitter
{
    private readonly Dictionary<Hierarchy, HierarchyLevel[]> calendars = [];
    private readonly HashSet<string> calendarNames = new(StringComparer.Ordinal);

    // A natural hierarchy on the domain's day key exists independently of
    // the first measure that consumes it.
    private void WriteCalendars(Table domain, string role, Attribute key)
    {
        if (key.DataTypeId is not ("meta:type:Date" or "meta:type:DateTime")) return;
        var candidates = model.HierarchyLevelList.Where(l => l.Attribute == key).Select(l => l.Hierarchy).ToHashSet();
        foreach (var hierarchy in model.HierarchyList.Where(h => h.Table == domain && candidates.Contains(h) &&
                     model.NaturalHierarchyList.Any(n => n.HierarchyKind == h.HierarchyKind)).OrderBy(h => h.Name, StringComparer.Ordinal))
        {
            var levels = ScriptCalendar.Levels(model, hierarchy);
            if (!calendarNames.Add(hierarchy.Name))
                throw new InvalidOperationException($"Duplicate calendar name '{hierarchy.Name}'.");
            calendars.Add(hierarchy, levels);
            text.Append("calendar ").Append(Name(hierarchy.Name)).Append(" on ").Append(role).Append(" (")
                .Append(string.Join(", ", levels.Select(l => l.Name == l.Attribute.Name ? Name(l.Name) :
                    $"{Name(l.Name)} = {Name(l.Attribute.Name)}"))).AppendLine(")");
        }
    }

    private void DefineCalendars()
    {
        foreach (var c in model.CalendarMeasureList)
        {
            var source = c.SourceMeasure;
            var link = c.Relationship;
            var window = Window.Read(model, c.CalendarWindow);
            var hierarchy = window.Day.Hierarchy;
            if (!calendars.TryGetValue(hierarchy, out var levels) || !roles.ContainsKey(link) ||
                link.FromTable != source.Table || link.ToAttribute != window.Day.Attribute ||
                levels[^1] != window.Day || !levels.Contains(window.Level) || c.Measure.Table != source.Table)
                throw Unsupported(c.Measure, "expected a measure on the same fact table and the active relationship to the calendar day key");
            var argument = window.Kind == "toDate" ? "" : ", " + window.Argument.ToString(CultureInfo.InvariantCulture);
            var reading = $"{Name(source.Name)}[{window.Kind}({Name(hierarchy.Name)}.{Name(window.Level.Name)}{argument})]";
            var body = ScriptCalendar.Result(model, c.CalendarResult) switch
            {
                Observation.Total => reading,
                Observation.FirstDay => $"first({reading})",
                Observation.LastDay => $"last({reading})",
                Observation.FirstPresent => $"first(known({reading}))",
                Observation.LastPresent => $"last(known({reading}))",
                _ => throw Unsupported(c.Measure, "unknown calendar result")
            };
            Define(c.Measure, body, source);
        }
    }
}
