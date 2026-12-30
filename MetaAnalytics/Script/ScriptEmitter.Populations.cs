namespace MetaAnalytics.Script;

internal sealed partial class ScriptEmitter
{
    private void DefinePopulations(HashSet<Measure> countOperands)
    {
        if (model.PopulationList.Count == 0 && model.PopulationTotalList.Count == 0 &&
            model.PopulationSumList.Count == 0 && model.SelectedPopulationReadingList.Count == 0)
            return;
        var selected = new HashSet<Measure>();
        foreach (var mark in model.SelectedPopulationReadingList)
            if (!selected.Add(mark.Measure) || !model.MeasureList.Contains(mark.Measure))
                throw Unsupported(mark.Measure, "expected a single selection per population reading");
        var counts = new OccurrenceCounts(model, []);
        var names = new HashSet<string>(StringComparer.Ordinal);
        var bindings = model.PopulationRoleList.ToLookup(r => r.Population, r => r.Relationship);
        foreach (var population in model.PopulationList.OrderBy(p => p.Name, StringComparer.Ordinal))
        {
            var count = population.Occurrences;
            if (!names.Add(population.Name) || !model.MeasureList.Contains(count) || countOperands.Contains(count) ||
                !counts.Accepts(count))
                throw Unsupported(count, $"expected a unique population '{population.Name}' with a named occurrence measure");
            var aliases = new SortedSet<string>(StringComparer.Ordinal);
            foreach (var link in bindings[population])
                if (link.FromTable != count.Table || !roles.TryGetValue(link, out var role) || !aliases.Add(role))
                    throw Unsupported(count, $"population '{population.Name}' needs distinct active roles on its fact table");
            if (aliases.Count == 0) throw Unsupported(count, $"population '{population.Name}' has no roles");
            text.Append("population ").Append(Name(population.Name)).Append(" by ")
                .Append(string.Join(", ", aliases)).Append(" = ").AppendLine(Name(count.Name));
        }
        if (names.Count != 0) text.AppendLine();

        foreach (var t in model.PopulationTotalList) Reading(t.Measure, t.SourceMeasure, t.Population, perOccurrence: false);
        foreach (var s in model.PopulationSumList) Reading(s.Measure, s.SourceMeasure, s.Population, perOccurrence: true);
        if (selected.Count != 0) throw Unsupported(selected.First(), "selection requires a population reading");

        void Reading(Measure measure, Measure source, Population population, bool perOccurrence)
        {
            if (!model.PopulationList.Contains(population) || population.Occurrences.Table != source.Table || measure.Table != source.Table)
                throw Unsupported(measure, "expected a population and source measure on the same fact table");
            var name = Name(population.Name);
            if (selected.Remove(measure)) name = $"selected({name})";
            var body = perOccurrence ? $"sum(known({Name(source.Name)} by {name}))" : $"{Name(source.Name)}[{name}]";
            Define(measure, body, source, population.Occurrences);
        }
    }
}
