using MetaTabular;

namespace MetaLineage.Transform;

public sealed partial class LineageBuilder
{
    private void AddTabular(WorkspaceRevision revision, MetaTabularModel source,
        AnalyticalObjects? specification, MetaTabularModel? expected)
    {
        var native = new AnalyticalObjects(revision);
        var tables = expected?.TabularTableList.ToDictionary(t => t.Id);
        var columns = expected?.TabularColumnList.ToDictionary(c => c.Id);
        var measures = expected?.TabularMeasureList.ToDictionary(m => m.Id);
        var mapped = new HashSet<TabularTable>();
        AnalyticalImplementation? pair = null;
        foreach (var table in source.TabularTableList)
        {
            var rows = AddAnalyticalRowset(native, nameof(TabularTable), table.Id, table.Name);
            if (specification == null) continue;
            if (tables?.GetValueOrDefault(table.Id) is { } projected &&
                projected.TabularModel.Id == table.TabularModel.Id && projected.Name == table.Name)
            {
                pair ??= AddImplementation(specification, native);
                Realize(pair, specification.Rows[table.Id], rows);
                mapped.Add(table);
            }
            else limitations.Add($"Tabular table '{table.Id}' differs from the selected Analytics projection.");
        }

        foreach (var column in source.TabularColumnList)
        {
            var attribute = AddAttribute(native, nameof(TabularColumn), column.Id, column.Name,
                native.Rows[column.TabularTable.Id]);
            if (!string.IsNullOrWhiteSpace(column.Expression))
            {
                var writer = new Derivation { Id = attribute.Id, Name = column.Name, Workspace = revision.Workspace };
                Model.Derivations.Add(writer);
                Model.RowsetDerivations.Add(new() { Id = writer.Id, Derivation = writer, Rowset = attribute.Rowset });
                Model.ValueDerivations.Add(new() { Id = writer.Id, Derivation = writer, Value = attribute.Value });
                AddLimitation(writer, "The calculated column uses DAX without modeled inputs.");
                continue;
            }
            if (pair == null || !mapped.Contains(column.TabularTable)) continue;
            if (columns?.GetValueOrDefault(column.Id) is { } projected &&
                projected.TabularTable.Id == column.TabularTable.Id && projected.Name == column.Name &&
                projected.DataTypeId == column.DataTypeId && SourceColumn(projected) == SourceColumn(column) &&
                string.IsNullOrWhiteSpace(projected.Expression))
                Realize(pair, specification!.Attributes[column.Id], attribute);
            else limitations.Add($"Tabular column '{column.Id}' differs from the selected Analytics projection.");
        }

        foreach (var measure in source.TabularMeasureList)
        {
            var result = AddMeasure(native, nameof(TabularMeasure), measure.Id, measure.Name);
            if (pair != null && mapped.Contains(measure.TabularTable) &&
                measures?.GetValueOrDefault(measure.Id) is { } projected &&
                projected.TabularTable.Id == measure.TabularTable.Id && projected.Name == measure.Name &&
                projected.Expression == measure.Expression && !string.IsNullOrWhiteSpace(measure.Expression))
            {
                Realize(pair, specification!.Measures[measure.Id], result);
                continue;
            }
            var output = AddMeasureDerivation(result, measure.Name, Reference(revision, nameof(TabularMeasure), measure.Id));
            AddLimitation(output.Derivation, expected == null
                ? "No Analytics definition is available to establish the inputs of this Tabular measure."
                : "This Tabular measure does not match the selected Analytics projection.");
        }

        var dataColumns = source.TabularColumnList.Where(c => string.IsNullOrWhiteSpace(c.Expression))
            .ToLookup(c => c.TabularTable, c => (native.Attributes[c.Id], (string?)SourceColumn(c)));
        var partitions = source.TabularPartitionList.ToLookup(p => p.TabularTable);
        foreach (var table in source.TabularTableList)
        {
            if (!partitions.Contains(table))
                limitations.Add($"Tabular table '{table.Name}' has no modeled source partition.");
            foreach (var partition in partitions[table])
            {
                var connection = partition.TabularDataSource;
                if (connection != null && connection.TabularModel != table.TabularModel)
                    throw new InvalidDataException($"Partition '{partition.Id}' uses a data source from a different model.");
                AddPartition(native.Rows[table.Id], Reference(revision, nameof(TabularPartition), partition.Id),
                    partition.Name, partition.Expression, connection?.ConnectionReference, dataColumns[table]);
            }
        }
    }

    // Data columns use their display name as the source column when no source name was specified.
    private static string SourceColumn(TabularColumn column) =>
        string.IsNullOrWhiteSpace(column.SourceName) ? column.Name : column.SourceName;
}
