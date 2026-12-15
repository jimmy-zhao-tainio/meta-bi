using Meta.Integration;
using Meta.Operations.Domain;
using MetaTransform.Binding;
using MetaTransformScript;
using B = MetaTransformBinding;

namespace MetaLineage.Transform;

/// <summary>Combines selected workspace revisions into one lineage snapshot.</summary>
public sealed partial class LineageBuilder
{
    private static readonly StringComparer Paths = OperatingSystem.IsWindows()
        ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
    private readonly Dictionary<string, WorkspaceRevision> revisions = new(Paths);
    private readonly Dictionary<string, SchemaIndex> schemas = new(Paths);
    private readonly Dictionary<string, DefinitionReference> references = new(StringComparer.Ordinal);
    private readonly List<string> limitations = [];

    public MetaLineageModel Model { get; } = MetaLineageModel.CreateEmpty();
    public IReadOnlyList<string> Limitations => limitations;

    public Task AddBindingAsync(string bindingPath, InMemoryWorkspace bindingState) =>
        AddBindingAsync(bindingPath, bindingState, CancellationToken.None);

    internal async Task AddBindingAsync(string bindingPath, InMemoryWorkspace bindingState, CancellationToken cancellationToken)
    {
        var binding = new B.MetaTransformBindingWorkspaceBinding().Read(bindingState);
        if (binding.BindingAnalysisList.Count != 1)
            throw new InvalidDataException($"'{bindingPath}' requires one binding analysis. Bind the transforms again.");
        TransformBindingModels.ResolveInputPaths(binding, bindingPath);
        var analysis = binding.BindingAnalysisList.Single();
        if (revisions.ContainsKey(PathKey(bindingPath)))
            throw new InvalidDataException($"Binding workspace '{bindingPath}' was selected more than once.");

        var target = await SchemaAsync(analysis.TargetSchemaWorkspace, analysis.TargetSchemaFingerprint, cancellationToken).ConfigureAwait(false);
        var sources = new SchemaIndex();
        foreach (var source in binding.AnalysisSourceSchemaList)
            sources.IncludeSource(await SchemaAsync(source.Workspace, source.Fingerprint, cancellationToken).ConfigureAwait(false));

        var scriptState = await LoadInputAsync(analysis.TransformWorkspace, analysis.TransformFingerprint, "transform", cancellationToken).ConfigureAwait(false);
        var scripts = new MetaTransformScriptWorkspaceBinding().Read(scriptState);
        var scriptRevision = Register(analysis.TransformWorkspace, scriptState, target.System + " transforms",
            analysis.TransformFingerprint);
        var bindingRevision = Register(bindingPath, bindingState, target.System + " binding",
            BindingInputSnapshot.Fingerprint(bindingState));

        var expressions = new TransformValueLineage(binding, scripts);
        var writes = TransformRowsets.Extract(binding, scripts, expressions.Navigator);
        foreach (var gap in writes.Limitations) limitations.Add($"{bindingPath} — {gap}");
        foreach (var write in writes.Writers)
        {
            cancellationToken.ThrowIfCancellationRequested();
            AddWriter(write, sources, target, expressions, scriptRevision, bindingRevision);
        }
    }

    private static string PathKey(string path) => Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));

    private static async Task<InMemoryWorkspace> LoadInputAsync(string path, string expected, string role, CancellationToken cancellationToken)
    {
        var state = await TypedWorkspaceModelMapper.LoadStateAsync(path, cancellationToken).ConfigureAwait(false);
        if (BindingInputSnapshot.Fingerprint(state) != expected)
            throw new InvalidDataException($"The {role} workspace '{path}' changed after binding. Bind the transforms again.");
        return state;
    }

    private WorkspaceRevision Register(string path, InMemoryWorkspace state, string name, string revision)
    {
        var location = PathKey(path);
        if (revisions.TryGetValue(location, out var previous))
        {
            if (previous.Revision != revision)
                throw new InvalidDataException($"The selected bindings use different revisions of '{path}'.");
            return previous;
        }

        var id = $"w{revisions.Count + 1}";
        var workspace = new Workspace { Id = id, Name = name, ModelName = state.Model.Name };
        var version = new WorkspaceRevision { Id = id, Workspace = workspace, Location = location, Revision = revision };
        Model.Workspaces.Add(workspace);
        Model.WorkspaceRevisions.Add(version);
        revisions.Add(location, version);
        return version;
    }

    private DefinitionReference Reference(WorkspaceRevision revision, string entity, string record)
    {
        var id = $"{revision.Id}/{entity}/{record}";
        if (references.TryGetValue(id, out var reference)) return reference;
        reference = new DefinitionReference
        {
            Id = id, EntityName = entity, RecordId = record, WorkspaceRevision = revision
        };
        references.Add(id, reference);
        Model.DefinitionReferences.Add(reference);
        return reference;
    }

    private async Task<SchemaIndex> SchemaAsync(string path, string fingerprint, CancellationToken cancellationToken)
    {
        var key = PathKey(path);
        if (schemas.TryGetValue(key, out var cached))
        {
            if (revisions[key].Revision != fingerprint)
                throw new InvalidDataException($"The selected bindings use different revisions of schema '{path}'.");
            return cached;
        }
        return AddSchema(path, await LoadInputAsync(path, fingerprint, "schema", cancellationToken).ConfigureAwait(false), fingerprint);
    }

    private SchemaIndex AddSchema(string path, InMemoryWorkspace state, string fingerprint)
    {
        var key = PathKey(path);
        var schema = new MetaSchema.MetaSchemaWorkspaceBinding().Read(state);
        var system = schema.SystemList.Single().Name.Trim();
        var revision = Register(path, state, system, fingerprint);
        if (schemas.TryGetValue(key, out var existing)) return existing;
        var index = new SchemaIndex(system) { Schema = schema };
        var tables = schema.TableList.Select(t => t.SchemaObject).ToHashSet();
        foreach (var obj in tables.Concat(schema.ViewList.Select(v => v.SchemaObject)))
        {
            var id = $"{revision.Id}/{obj.Id}";
            var rows = new Rowset
            {
                Id = id, Name = $"{obj.Schema.Name}.{obj.Name}", Workspace = revision.Workspace
            };
            index.Rows.Add(obj.Id, rows);
            Model.Rowsets.Add(rows);
            if (tables.Contains(obj)) Model.RelationalTables.Add(new() { Id = id, Rowset = rows });
            Model.RowsetDefinitions.Add(new()
            {
                Id = id, Rowset = rows, DefinitionReference = Reference(revision, nameof(MetaSchema.SchemaObject), obj.Id)
            });
        }
        foreach (var field in schema.FieldList)
        {
            if (!index.Rows.TryGetValue(field.SchemaObject.Id, out var rows)) continue;
            var id = $"{revision.Id}/{field.Id}";
            var value = new Value { Id = id, Name = field.Name };
            var column = new Column { Id = id, Rowset = rows, Value = value };
            index.Columns.Add(field.Id, column);
            Model.Values.Add(value);
            Model.Columns.Add(column);
            Model.ValueDefinitions.Add(new()
            {
                Id = id, Value = value, DefinitionReference = Reference(revision, nameof(MetaSchema.Field), field.Id)
            });
        }
        schemas.Add(key, index);
        return index;
    }

    private sealed class SchemaIndex(string system = "")
    {
        public MetaSchema.MetaSchemaModel? Schema { get; init; }
        public string System { get; } = system;
        public Dictionary<string, Rowset> Rows { get; } = new(StringComparer.Ordinal);
        public Dictionary<string, Column> Columns { get; } = new(StringComparer.Ordinal);

        public void IncludeSource(SchemaIndex source)
        {
            foreach (var (id, rows) in source.Rows)
                Rows.Add(BindingSourceIdentity.SchemaObject(source.System, id), rows);
            foreach (var (id, column) in source.Columns)
                Columns.Add(BindingSourceIdentity.Field(source.System, id), column);
        }
    }
}
