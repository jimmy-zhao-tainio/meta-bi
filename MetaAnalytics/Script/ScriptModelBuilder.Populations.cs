namespace MetaAnalytics.Script;

internal sealed partial class ScriptModelBuilder
{
    private readonly Dictionary<string, Population> populations = new(StringComparer.Ordinal);
    private readonly Dictionary<string, PopulationDeclaration> populationDeclarations = new(StringComparer.Ordinal);

    private void IndexPopulations()
    {
        foreach (var p in model.PopulationList.Where(p => p.Occurrences.Table.AnalyticsModel == owner))
            if (!populations.TryAdd(p.Name, p))
                throw schema.Name.Error($"Ambiguous population '{p.Name}'.");
        foreach (var d in schema.Populations)
            if (populations.ContainsKey(d.Name.Text) || !populationDeclarations.TryAdd(d.Name.Text, d))
                throw d.Name.Error($"Population '{d.Name.Text}' is already defined.");
    }

    private Population ResolvePopulation(Token name, int depth)
    {
        if (populations.TryGetValue(name.Text, out var existing))
        {
            if (!populationDeclarations.ContainsKey(name.Text))
            {
                var table = existing.Occurrences.Table;
                var bindings = model.PopulationRoleList.Where(r => r.Population == existing).Select(r => r.Relationship).ToArray();
                if (bindings.Length == 0 || bindings.Distinct().Count() != bindings.Length ||
                    bindings.Any(r => ActiveLink(table, r.ToTable, r.ToAttribute, name) != r))
                    throw name.Error($"Population '{name.Text}' needs distinct active roles on its fact table.");
            }
            return existing;
        }
        if (!populationDeclarations.TryGetValue(name.Text, out var d))
            throw name.Error($"Unknown population '{name.Text}'.");

        // Resolve the count before publishing the population. A count that uses
        // its own population is then an ordinary measure dependency cycle.
        var occurrences = Resolve(d.Occurrences, depth + 1);
        var population = Add(model.PopulationList, new Population
        {
            Id = owner.Id + ":population:" + Escape(name.Text), Name = name.Text, Occurrences = occurrences
        }, x => x.Id);
        var seen = new HashSet<Relationship>();
        foreach (var role in d.Roles)
        {
            var domain = DomainFor(role);
            var link = ActiveLink(occurrences.Table, domain, domainKeys[domain], role);
            if (!seen.Add(link)) throw role.Error($"Duplicate role '{role.Text}' in population '{name.Text}'.");
            Add(model.PopulationRoleList, new PopulationRole
            {
                Id = population.Id + ":role:" + Escape(domain.Name), Population = population, Relationship = link
            }, x => x.Id);
        }
        return populations[name.Text] = population;
    }

    private void AddPopulationReading(Measure measure, PopulationReading reading, Measure source, Population population, Table? home)
    {
        if (source.Table != population.Occurrences.Table || home != null && home != source.Table)
            throw reading.Source.Error("The population, source measure and result must belong to the same fact table.");
        measure.Table = source.Table;
        if (reading.Selected)
            Add(model.SelectedPopulationReadingList, new SelectedPopulationReading
                { Id = measure.Id + ":selected", Measure = measure }, x => x.Id);
        if (reading.PerOccurrence)
            Add(model.PopulationSumList, new PopulationSum
            {
                Id = measure.Id + ":sum", Measure = measure, SourceMeasure = source, Population = population
            }, x => x.Id);
        else
            Add(model.PopulationTotalList, new PopulationTotal
            {
                Id = measure.Id + ":total", Measure = measure, SourceMeasure = source, Population = population
            }, x => x.Id);
    }
}
