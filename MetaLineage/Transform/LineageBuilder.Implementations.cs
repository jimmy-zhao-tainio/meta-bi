using Meta.Operations.Domain;
using MetaAnalytics;
using MetaConvert.AnalyticsToMultiDimensional;
using MetaConvert.AnalyticsToTabular;
using MetaMultiDimensional;
using MetaTabular;
using MetaTransform.Binding;

namespace MetaLineage.Transform;

public sealed partial class LineageBuilder
{
    private readonly Dictionary<string, SchemaIndex> partitionSources = new(StringComparer.Ordinal);
    private AnalyticalObjects? specification;
    private Lazy<MetaTabularModel?>? projectedTabular;
    private Lazy<MetaMultiDimensionalModel?>? projectedCube;

    public void AddPartitionSource(string connection, string path, InMemoryWorkspace state)
    {
        if (partitionSources.ContainsKey(connection))
            throw new InvalidDataException($"Partition connection '{connection}' was mapped more than once.");
        partitionSources.Add(connection, AddSchema(path, state, BindingInputSnapshot.Fingerprint(state)));
    }

    private SchemaIndex? PartitionSchema(string? connection) =>
        connection == null ? null : partitionSources.GetValueOrDefault(connection);

    public void AddSpecification(string path, InMemoryWorkspace state)
    {
        if (specification != null)
            throw new InvalidDataException("Select one MetaAnalytics specification per snapshot.");
        var source = new MetaAnalyticsWorkspaceBinding().Read(state);
        var revision = AnalyticalRevision(path, state, source.AnalyticsModelList.Select(m => m.Name), "Analytics");
        specification = AddAnalytics(revision, source);

        // Compare native records against the sanctioned forward conversion once per selected kind.
        // A deployment may add partitions or change calculations after conversion.
        projectedTabular = new(() => Project("Tabular", () => AnalyticsToTabularConverter.Convert(source)));
        projectedCube = new(() => Project("MultiDimensional", () => AnalyticsToMultiDimensionalConverter.Convert(source)));
    }

    private T? Project<T>(string kind, Func<T> convert) where T : class
    {
        try { return convert(); }
        catch (InvalidOperationException ex)
        {
            limitations.Add($"Cannot establish {kind} realizations. {ex.Message}");
            return null;
        }
    }

    public void AddTabular(string path, InMemoryWorkspace state)
    {
        var source = new MetaTabularWorkspaceBinding().Read(state);
        var revision = AnalyticalRevision(path, state, source.TabularModelList.Select(m => m.Name), "Tabular");
        var expected = projectedTabular?.Value;
        AddTabular(revision, source, expected == null ? null : specification, expected);
    }

    public void AddMultiDimensional(string path, InMemoryWorkspace state)
    {
        var source = new MetaMultiDimensionalWorkspaceBinding().Read(state);
        var revision = AnalyticalRevision(path, state, source.MultiDimensionalDatabaseList.Select(m => m.Name), "MultiDimensional");
        var expected = projectedCube?.Value;
        AddMultiDimensional(revision, source, expected == null ? null : specification, expected);
    }

    private WorkspaceRevision AnalyticalRevision(string path, InMemoryWorkspace state, IEnumerable<string> names, string kind)
    {
        if (revisions.ContainsKey(PathKey(path)))
            throw new InvalidDataException($"Workspace '{path}' was selected more than once.");
        var name = names.ToArray() is [var single] ? $"{single} ({kind})" : Path.GetFileName(PathKey(path));
        return Register(path, state, name, BindingInputSnapshot.Fingerprint(state));
    }

    private sealed class AnalyticalObjects(WorkspaceRevision revision, MetaAnalyticsModel? source = null)
    {
        public WorkspaceRevision Revision { get; } = revision;
        public MetaAnalyticsModel? Source { get; } = source;
        public Dictionary<string, Rowset> Rows { get; } = new(StringComparer.Ordinal);
        public Dictionary<string, AnalyticalAttribute> Attributes { get; } = new(StringComparer.Ordinal);
        public Dictionary<string, Measure> Measures { get; } = new(StringComparer.Ordinal);
    }

    private Rowset AddAnalyticalRowset(AnalyticalObjects objects, string entity, string id, string name)
    {
        var reference = Reference(objects.Revision, entity, id);
        var rows = new Rowset { Id = reference.Id, Workspace = objects.Revision.Workspace, Name = name };
        objects.Rows.Add(id, rows);
        Model.Rowsets.Add(rows);
        Model.RowsetDefinitions.Add(new() { Id = rows.Id, Rowset = rows, DefinitionReference = reference });
        if (entity is nameof(MetaAnalytics.Table) or nameof(TabularTable))
            Model.AnalyticalTables.Add(new() { Id = rows.Id, Rowset = rows });
        return rows;
    }

    private Value AddAnalyticalValue(DefinitionReference reference, string role, string name)
    {
        var value = new Value { Id = $"{role}/{reference.Id}", Name = name };
        Model.Values.Add(value);
        Model.ValueDefinitions.Add(new() { Id = value.Id, Value = value, DefinitionReference = reference });
        return value;
    }

    private AnalyticalAttribute AddAttribute(AnalyticalObjects objects, string entity, string id, string name, Rowset rows)
    {
        var value = AddAnalyticalValue(Reference(objects.Revision, entity, id), "attribute", name);
        var attribute = new AnalyticalAttribute { Id = value.Id, Value = value, Rowset = rows };
        objects.Attributes.Add(id, attribute);
        Model.AnalyticalAttributes.Add(attribute);
        return attribute;
    }

    private Measure AddMeasure(AnalyticalObjects objects, string entity, string id, string name)
    {
        var value = AddAnalyticalValue(Reference(objects.Revision, entity, id), "measure", name);
        var measure = new Measure { Id = value.Id, Value = value, Workspace = objects.Revision.Workspace };
        objects.Measures.Add(id, measure);
        Model.Measures.Add(measure);
        return measure;
    }

    private ValueDerivation AddMeasureDerivation(Measure measure, string name, DefinitionReference evidence)
    {
        var writer = new Derivation { Id = measure.Id, Name = name, Workspace = measure.Workspace };
        var output = new ValueDerivation { Id = measure.Id, Derivation = writer, Value = measure.Value };
        Model.Derivations.Add(writer);
        Model.ValueDerivations.Add(output);
        Model.ValueDerivationEvidences.Add(new() { Id = output.Id, ValueDerivation = output, DefinitionReference = evidence });
        return output;
    }

    private void AddLimitation(Derivation writer, string description)
    {
        Model.DerivationLimitations.Add(new()
        {
            Id = $"l{Model.DerivationLimitationList.Count + 1}", Derivation = writer, Explanation = description
        });
        limitations.Add($"{writer.Workspace.Name} / {writer.Name} — {description}");
    }

    private AnalyticalImplementation AddImplementation(AnalyticalObjects spec, AnalyticalObjects native)
    {
        var pair = new AnalyticalImplementation
        {
            Id = native.Revision.Id, Specification = spec.Revision.Workspace, Implementation = native.Revision.Workspace
        };
        Model.AnalyticalImplementations.Add(pair);
        return pair;
    }

    private void Realize(AnalyticalImplementation pair, Rowset spec, Rowset native) =>
        Model.RowsetRealizations.Add(new()
            { Id = native.Id, AnalyticalImplementation = pair, Specification = spec, Implementation = native });

    private void Realize(AnalyticalImplementation pair, AnalyticalAttribute spec, AnalyticalAttribute native) =>
        Model.AttributeRealizations.Add(new()
            { Id = native.Id, AnalyticalImplementation = pair, Specification = spec, Implementation = native });

    private void Realize(AnalyticalImplementation pair, Measure spec, Measure native) =>
        Model.MeasureRealizations.Add(new()
            { Id = native.Id, AnalyticalImplementation = pair, Specification = spec, Implementation = native });
}
