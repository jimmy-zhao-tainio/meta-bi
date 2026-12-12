using M = MetaMultiDimensional;

namespace MetaLineage.Transform;

public sealed partial class LineageBuilder
{
    private void AddMultiDimensional(WorkspaceRevision revision, M.MetaMultiDimensionalModel source,
        AnalyticalObjects? specification, M.MetaMultiDimensionalModel? expected)
    {
        var objects = new AnalyticalObjects(revision);
        AnalyticalImplementation? pair = null;
        var dimensions = new Dictionary<M.Dimension, Dimension>();
        var matchedDimensions = new HashSet<M.Dimension>();
        var projectedDimensions = expected?.DimensionList.ToDictionary(d => d.Id);
        var projectedAttributes = expected?.DimensionAttributeList.ToDictionary(a => a.Id);
        foreach (var item in source.DimensionList)
        {
            var rows = AddAnalyticalRowset(objects, nameof(M.Dimension), item.Id, item.Name);
            var dimension = new Dimension { Id = rows.Id, Rowset = rows };
            dimensions.Add(item, dimension);
            Model.Dimensions.Add(dimension);
            if (specification != null)
            {
                if (projectedDimensions?.GetValueOrDefault(item.Id) is { } projected &&
                    projected.MultiDimensionalDatabase.Id == item.MultiDimensionalDatabase.Id &&
                    projected.Name == item.Name && projected.SourceName == item.SourceName)
                {
                    pair ??= AddImplementation(specification, objects);
                    Realize(pair, specification.Rows[item.Id], rows);
                    matchedDimensions.Add(item);
                }
                else
                    limitations.Add($"Dimension '{item.Id}' differs from the selected Analytics projection.");
            }
            limitations.Add($"Dimension '{item.Name}' has no modeled source partition.");
        }
        foreach (var item in source.DimensionAttributeList)
        {
            var attribute = AddAttribute(objects, nameof(M.DimensionAttribute), item.Id, item.Name, dimensions[item.Dimension].Rowset);
            if (pair == null || !matchedDimensions.Contains(item.Dimension)) continue;
            if (projectedAttributes?.GetValueOrDefault(item.Id) is { } projected &&
                projected.Dimension.Id == item.Dimension.Id && projected.Name == item.Name &&
                projected.SourceName == item.SourceName && projected.DataTypeId == item.DataTypeId &&
                projected.IsKey == item.IsKey && projected.Usage == item.Usage)
                Realize(pair, specification!.Attributes[item.Id], attribute);
            else
                limitations.Add($"Dimension attribute '{item.Id}' differs from the selected Analytics projection.");
        }

        // The sanctioned weave preserves dimension IDs and projects each fact table to a measure group.
        var facts = new AnalyticalObjects(revision);
        var keys = new AnalyticalObjects(revision);
        var groups = new Dictionary<M.MeasureGroup, MeasureGroup>();
        var projectedGroups = expected?.MeasureGroupList.ToDictionary(g => g.Id);
        var projectedMeasures = expected?.MeasureList.ToDictionary(m => m.Id);
        var projectedUsages = expected?.DimensionUsageList.ToDictionary(u => u.Id);
        var factTables = specification?.Source!.TableList.ToDictionary(t => $"{t.Id}:measure-group");
        var measures = source.MeasureList.ToLookup(m => m.MeasureGroup);
        var usages = source.DimensionUsageList.ToLookup(u => u.MeasureGroup);
        var partitions = source.PartitionList.ToLookup(p => p.MeasureGroup);
        foreach (var item in source.MeasureGroupList)
        {
            var rows = AddAnalyticalRowset(facts, nameof(M.MeasureGroup), item.Id, item.Name);
            var group = new MeasureGroup { Id = rows.Id, Rowset = rows };
            groups.Add(item, group);
            Model.MeasureGroups.Add(group);
            var table = factTables?.GetValueOrDefault(item.Id);
            var matched = table != null && projectedGroups?.GetValueOrDefault(item.Id) is { } projected &&
                SameCube(projected.Cube, item.Cube) && projected.Name == item.Name && projected.SourceName == item.SourceName;
            if (specification != null && matched)
            {
                pair ??= AddImplementation(specification, objects);
                Realize(pair, specification.Rows[table!.Id], rows);
            }
            else if (specification != null)
                limitations.Add($"Measure group '{item.Id}' differs from the selected Analytics projection.");

            var columns = AddCubeMeasures(facts, group, measures[item], matched ? pair : null, specification, projectedMeasures);
            AddFactKeys(keys, group, columns, usages[item], matched ? pair : null, specification, projectedUsages);
            if (!partitions.Contains(item))
                limitations.Add($"Measure group '{item.Name}' has no modeled source partition.");
            foreach (var partition in partitions[item])
            {
                var connection = partition.MultiDimensionalDataSource;
                if (connection != null && connection.MultiDimensionalDatabase != item.Cube.MultiDimensionalDatabase)
                    throw new InvalidDataException($"Partition '{partition.Id}' uses a data source from a different database.");
                AddPartition(rows, Reference(revision, nameof(M.Partition), partition.Id), partition.Name,
                    partition.SourceExpression, connection?.ConnectionReference, columns);
            }
        }

        foreach (var item in source.DimensionUsageList)
        {
            var role = item.CubeDimension;
            if (item.MeasureGroup.Cube != role.Cube || role.Dimension.MultiDimensionalDatabase != role.Cube.MultiDimensionalDatabase ||
                item.GranularityAttribute is { } grain && grain.Dimension != role.Dimension)
                throw new InvalidDataException($"Dimension usage '{item.Id}' is outside its cube or dimension.");
            var usage = new DimensionUsage
            {
                Id = $"{revision.Id}/{item.Id}", Dimension = dimensions[role.Dimension],
                MeasureGroup = groups[item.MeasureGroup], RoleName = item.RoleName ?? role.RoleName ?? role.Name,
                DefinitionReference = Reference(revision, nameof(M.DimensionUsage), item.Id)
            };
            Model.DimensionUsages.Add(usage);
            if (item.GranularityAttribute is { } attribute)
                Model.DimensionGranularityList.Add(new()
                {
                    Id = usage.Id, DimensionUsage = usage, AnalyticalAttribute = objects.Attributes[attribute.Id]
                });
            if (item.IntermediateMeasureGroup != null)
                limitations.Add($"Dimension usage '{item.Id}' uses an intermediate measure group that lineage does not represent.");
        }

        // A generic MDX member can belong to any hierarchy. Only the exact projection identifies a neutral measure.
        var projectedCalculations = expected?.MdxCalculationList.ToDictionary(c => c.Id);
        var sets = source.NamedSetList.ToDictionary(s => s.Id);
        foreach (var item in source.MdxCalculationList)
        {
            if (pair != null && projectedCalculations?.GetValueOrDefault(item.Id) is { } projected &&
                SameCube(projected.Cube, item.Cube) && projected.Name == item.Name &&
                projected.CalculationKind == item.CalculationKind && projected.Expression == item.Expression &&
                projected.SolveOrder == item.SolveOrder && expected!.NamedSetList.Where(s => s.Cube == projected.Cube)
                    .All(s => sets.TryGetValue(s.Id, out var set) && set.Cube == item.Cube &&
                        set.Name == s.Name && set.Expression == s.Expression && set.IsDynamic == s.IsDynamic))
            {
                var measure = AddMeasure(objects, nameof(M.MdxCalculation), item.Id, item.Name);
                Realize(pair, specification!.Measures[item.Id], measure);
            }
            else
                limitations.Add($"MDX calculation '{item.Id}' has no verified Analytics measure definition.");
        }
    }

    private static bool SameCube(M.Cube projected, M.Cube actual) =>
        projected.Id == actual.Id && projected.MultiDimensionalDatabase.Id == actual.MultiDimensionalDatabase.Id &&
        projected.Name == actual.Name;

    private void AddFactKeys(AnalyticalObjects keys, MeasureGroup group,
        List<(AnalyticalAttribute Attribute, string? SourceName)> columns, IEnumerable<M.DimensionUsage> usages,
        AnalyticalImplementation? pair, AnalyticalObjects? specification,
        IReadOnlyDictionary<string, M.DimensionUsage>? projectedUsages)
    {
        foreach (var binding in usages.Where(u => !string.IsNullOrWhiteSpace(u.FactKeySourceName))
                     .OrderBy(u => u.Id, StringComparer.Ordinal).GroupBy(u => u.FactKeySourceName!))
        {
            var field = columns.SingleOrDefault(c => c.SourceName == binding.Key).Attribute;
            var matches = new HashSet<AnalyticalAttribute>();
            foreach (var usage in binding)
            {
                var evidence = Reference(keys.Revision, nameof(M.DimensionUsage), usage.Id);
                if (field == null)
                {
                    field = AddAttribute(keys, nameof(M.DimensionUsage), usage.Id, binding.Key, group.Rowset);
                    columns.Add((field, binding.Key));
                }
                else
                    Model.ValueDefinitions.Add(new() { Id = $"key/{evidence.Id}", Value = field.Value, DefinitionReference = evidence });

                if (pair == null) continue;
                var projected = projectedUsages!.GetValueOrDefault(usage.Id);
                if (projected == null || projected.MeasureGroup.Id != usage.MeasureGroup.Id ||
                    projected.CubeDimension.Id != usage.CubeDimension.Id ||
                    projected.CubeDimension.Dimension.Id != usage.CubeDimension.Dimension.Id ||
                    projected.GranularityAttribute?.Id != usage.GranularityAttribute?.Id ||
                    projected.FactKeySourceName != binding.Key || projected.UsageKind != usage.UsageKind)
                {
                    limitations.Add($"Dimension usage '{usage.Id}' differs from the selected Analytics projection.");
                    continue;
                }
                var key = specification!.Source!.Relationships[usage.Id].FromAttribute;
                matches.Add(specification.Attributes[key.Id]);
            }
            if (pair == null || matches.Count == 0) continue;
            var existing = Model.AttributeRealizationList.SingleOrDefault(a => a.Implementation == field);
            if (matches.Count > 1 || existing != null && !matches.Contains(existing.Specification))
                limitations.Add($"Fact key '{binding.Key}' in '{group.Rowset.Name}' has ambiguous Analytics bindings.");
            else if (existing == null)
                Realize(pair, matches.Single(), field!);
        }
    }

    private List<(AnalyticalAttribute Attribute, string? SourceName)> AddCubeMeasures(
        AnalyticalObjects facts, MeasureGroup group, IEnumerable<M.Measure> measures, AnalyticalImplementation? pair,
        AnalyticalObjects? specification, IReadOnlyDictionary<string, M.Measure>? projectedMeasures)
    {
        var columns = new List<(AnalyticalAttribute, string?)>();
        // The native data item uses the measure name when no source column was supplied.
        foreach (var binding in measures.OrderBy(m => m.Id, StringComparer.Ordinal)
                     .GroupBy(m => string.IsNullOrWhiteSpace(m.SourceName) ? m.Name.Trim() : m.SourceName.Trim()))
        {
            // A native measure explicitly binds a field within its own group. Several aggregates can use that field.
            AnalyticalAttribute? field = null;
            if (!string.IsNullOrWhiteSpace(binding.Key))
            {
                field = AddAttribute(facts, nameof(M.Measure), binding.First().Id, binding.Key, group.Rowset);
                columns.Add((field, binding.Key));
                foreach (var other in binding.Skip(1))
                    Model.ValueDefinitions.Add(new()
                    {
                        Id = $"{field.Id}/binding/{other.Id}", Value = field.Value,
                        DefinitionReference = Reference(facts.Revision, nameof(M.Measure), other.Id)
                    });
            }

            var matches = new Dictionary<M.Measure, AnalyticalAttribute>();
            if (pair != null && field != null)
            {
                foreach (var item in binding)
                {
                    var projected = projectedMeasures!.GetValueOrDefault(item.Id);
                    if (projected == null || projected.MeasureGroup.Id != item.MeasureGroup.Id ||
                        projected.Name != item.Name || projected.SourceName != item.SourceName ||
                        projected.AggregateFunction != item.AggregateFunction || projected.DataTypeId != item.DataTypeId ||
                        projected.NullProcessing != item.NullProcessing) continue;
                    var measure = specification!.Source!.Measures[item.Id];
                    if (measure.SourceAttribute is { } attribute && attribute.Table == measure.Table)
                        matches.Add(item, specification.Attributes[attribute.Id]);
                }
                if (matches.Values.Distinct().ToArray() is [var matchedAttribute])
                    Realize(pair, matchedAttribute, field);
                else
                    matches.Clear();
            }

            foreach (var item in binding)
            {
                var measure = AddMeasure(facts, nameof(M.Measure), item.Id, item.Name);
                Model.CubeMeasures.Add(new() { Id = measure.Id, MeasureGroup = group, Measure = measure });
                if (matches.ContainsKey(item))
                {
                    Realize(pair!, specification!.Measures[item.Id], measure);
                    continue;
                }

                var result = AddMeasureDerivation(measure, item.Name, Reference(facts.Revision, nameof(M.Measure), item.Id));
                if (pair != null)
                    AddLimitation(result.Derivation, $"Measure '{item.Id}' has no unique matching Analytics binding.");
                if (field == null)
                {
                    AddLimitation(result.Derivation, $"Measure '{item.Id}' has no identifiable source column.");
                    continue;
                }
                var rows = new RowsetInput { Id = result.Id, Derivation = result.Derivation, Rowset = group.Rowset };
                var input = new ValueInput { Id = result.Id, Derivation = result.Derivation, RowsetInput = rows, Value = field.Value };
                Model.RowsetInputs.Add(rows);
                Model.ValueInputs.Add(input);
                Model.ValueContributions.Add(new() { Id = result.Id, ValueDerivation = result, ValueInput = input });
                // Native deployment defaults an omitted function to Sum. Count is still column-backed.
                if (string.IsNullOrWhiteSpace(item.AggregateFunction) || item.AggregateFunction.ToUpperInvariant()
                    is "SUM" or "AVERAGE" or "MIN" or "MAX" or "COUNT" or "DISTINCTCOUNT" or "DISTINCT_COUNT")
                    Model.Aggregations.Add(new() { Id = result.Id, ValueDerivation = result, RowsetInput = rows });
                else
                    AddLimitation(result.Derivation, $"Measure '{item.Id}' uses an unsupported aggregate function.");
            }
        }
        return columns;
    }
}
