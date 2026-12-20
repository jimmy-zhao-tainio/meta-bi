using System.Globalization;
using Meta.Operations.Domain;
using Meta.TypedModels;

namespace MetaDataQuality.Core.Application;

internal sealed class ApplicationSettingsBinding : ITypedWorkspaceBinding<ApplicationSettings>
{
    public ApplicationSettings Read(InMemoryWorkspace state)
    {
        RequireContract(state.Model);
        IReadOnlyList<GenericRecord> Rows(string entity) =>
            state.Instance.RecordsByEntity.GetValueOrDefault(entity) ?? [];

        if (Rows("Application") is not [var application])
            throw new InvalidOperationException("The configuration must contain exactly one application.");

        int Limit(string property) => int.TryParse(application.Values[property], NumberStyles.Integer,
            CultureInfo.InvariantCulture, out var value)
                ? value
                : throw new InvalidOperationException($"{property} must be an integer.");

        Dictionary<string, string> ByOwner(string entity, string relationship)
        {
            var result = new Dictionary<string, string>(MetaIdentity.Comparer);
            foreach (var row in Rows(entity))
            {
                var owner = row.RelationshipIds[relationship];
                if (!result.TryAdd(owner, row.Id))
                    throw new InvalidOperationException($"Multiple {entity} records for '{owner}'.");
            }
            return result;
        }

        var local = ByOwner("LocalWindowsAuthentication", "DatabaseSystemId");
        var imports = ByOwner("TransformImport", "DatabaseSystemId");
        var optional = ByOwner("OptionalImport", "TransformImportId");
        var generate = ByOwner("CheckGeneration", "TransformImportId");
        var systems = new List<QualitySystem>();
        foreach (var system in Ordered(Rows("DatabaseSystem"), "PreviousSystemId"))
        {
            var import = imports.GetValueOrDefault(system.Id);
            IEnumerable<GenericRecord> Members(string entity, string previous) =>
                Ordered(Rows(entity).Where(row => row.RelationshipIds["TransformImportId"] == import), previous);

            systems.Add(new QualitySystem(
                system.Id,
                system.Values["SystemName"],
                system.Values.GetValueOrDefault("ExpectedDatabase"),
                system.Values.GetValueOrDefault("ConnectionEnvironmentVariable"),
                system.Values["DefaultSchema"],
                import is not null,
                import is not null && optional.ContainsKey(import),
                import is not null && generate.ContainsKey(import),
                [system.Id, .. Members("SourceSystem", "PreviousSourceId").Select(row => row.RelationshipIds["DatabaseSystemId"])],
                Members("TargetMapping", "PreviousMappingId").Select(row =>
                    new TargetMapping(row.Values["Pattern"], row.Values["Replacement"])).ToArray(),
                Members("IgnoredTargetColumn", "PreviousColumnId").Select(row => row.Values["Name"]).ToArray(),
                local.ContainsKey(system.Id)));
        }

        var settings = new ApplicationSettings(Limit("Parallelism"), Limit("CheckTimeoutSeconds"), Limit("DeployTimeoutSeconds"), systems);
        settings.Validate();
        return settings;
    }

    public InMemoryWorkspace Write(ApplicationSettings model, GenericModel contract)
    {
        RequireContract(contract);
        model.Validate();
        var instance = new GenericInstance { ModelName = contract.Name };
        GenericRecord Add(string entity, string id, string? owner = null, string? ownerId = null)
        {
            var row = new GenericRecord { Id = id };
            if (owner is not null)
                row.RelationshipIds.Add(owner, ownerId!);
            instance.GetOrCreateEntityRecords(entity).Add(row);
            return row;
        }

        var application = Add("Application", "default");
        application.Values.Add("Parallelism", model.DqParallelism.ToString(CultureInfo.InvariantCulture));
        application.Values.Add("CheckTimeoutSeconds", model.DqCheckTimeoutSeconds.ToString(CultureInfo.InvariantCulture));
        application.Values.Add("DeployTimeoutSeconds", model.DqDeployTimeoutSeconds.ToString(CultureInfo.InvariantCulture));

        var keys = model.Systems.ToDictionary(system => system.Key, StringComparer.OrdinalIgnoreCase);
        string? previousSystem = null;
        foreach (var system in model.Systems)
        {
            var row = Add("DatabaseSystem", system.Key, "ApplicationId", application.Id);
            row.Values.Add("SystemName", system.SystemName);
            row.Values.Add("DefaultSchema", system.DefaultSchema);
            if (system.ExpectedDatabase is not null)
                row.Values.Add("ExpectedDatabase", system.ExpectedDatabase);
            if (system.ConnectionEnv is not null)
                row.Values.Add("ConnectionEnvironmentVariable", system.ConnectionEnv);
            if (system.LocalWindowsAuthentication)
                Add("LocalWindowsAuthentication", system.Key, "DatabaseSystemId", row.Id);
            if (previousSystem is not null)
                row.RelationshipIds.Add("PreviousSystemId", previousSystem);
            previousSystem = row.Id;

            if (!system.ImportTransforms)
                continue;
            var import = Add("TransformImport", system.Key, "DatabaseSystemId", system.Key);
            if (system.AllowEmptyTransforms)
                Add("OptionalImport", system.Key, "TransformImportId", import.Id);
            if (system.GenerateDataQuality)
                Add("CheckGeneration", system.Key, "TransformImportId", import.Id);

            // Binding always includes the executing system first. Only the additional dependencies need links.
            SetMembers(instance, "SourceSystem", "PreviousSourceId", import.Id,
                system.SourceSystems.Where(key => !keys.Comparer.Equals(key, system.Key)).ToArray(),
                (member, key) => member.RelationshipIds.Add("DatabaseSystemId", keys[key].Key));
        }
        WriteMappings(model, instance);
        return new InMemoryWorkspace(contract, instance);
    }

    internal static void WriteMappings(ApplicationSettings settings, GenericInstance instance)
    {
        var imports = instance.RecordsByEntity["TransformImport"]
            .ToDictionary(row => row.RelationshipIds["DatabaseSystemId"], row => row.Id, MetaIdentity.Comparer);
        foreach (var system in settings.Systems.Where(s => s.ImportTransforms))
        {
            var import = imports[system.Key];
            SetMembers(instance, "TargetMapping", "PreviousMappingId", import, system.TargetMappings, (member, mapping) =>
            {
                member.Values["Pattern"] = mapping.Pattern;
                member.Values["Replacement"] = mapping.Replacement;
            });
            SetMembers(instance, "IgnoredTargetColumn", "PreviousColumnId", import, system.IgnoreTargetColumnsIfPresent,
                (member, column) => member.Values["Name"] = column);
        }
    }

    private static void SetMembers<T>(GenericInstance instance, string entity, string previous, string import,
        IReadOnlyList<T> items, Action<GenericRecord, T> write)
    {
        var rows = instance.GetOrCreateEntityRecords(entity);
        var members = Ordered(rows.Where(row => row.RelationshipIds["TransformImportId"] == import), previous).ToList();
        foreach (var extra in members.Skip(items.Count))
            rows.Remove(extra);

        // The previous links define order. Authored IDs need not follow the setup naming convention.
        if (members.Count < items.Count)
        {
            var ids = rows.Select(row => row.Id).ToHashSet(MetaIdentity.Comparer);
            for (var next = 1; members.Count < items.Count; next++)
            {
                var id = $"{import}:{next}";
                if (!ids.Add(id))
                    continue;
                var member = new GenericRecord { Id = id };
                member.RelationshipIds.Add("TransformImportId", import);
                if (members.Count > 0)
                    member.RelationshipIds.Add(previous, members[^1].Id);
                rows.Add(member);
                members.Add(member);
            }
        }

        for (var i = 0; i < items.Count; i++)
            write(members[i], items[i]);
    }

    private static void RequireContract(GenericModel contract)
    {
        if (contract.Name != "MetaDataQualityApplication")
            throw new InvalidOperationException("Select a MetaDataQualityApplication workspace.");
    }

    private static IEnumerable<GenericRecord> Ordered(IEnumerable<GenericRecord> members, string previous)
    {
        var successors = new Dictionary<string, GenericRecord>(MetaIdentity.Comparer);
        foreach (var row in members)
        {
            var predecessor = row.RelationshipIds.GetValueOrDefault(previous, "");
            if (!successors.TryAdd(predecessor, row))
                throw new InvalidOperationException($"Ambiguous {previous} chain at '{row.Id}'.");
        }
        var key = "";
        while (successors.Remove(key, out var next))
        {
            yield return next;
            key = next.Id;
        }
        if (successors.Count != 0)
            throw new InvalidOperationException($"Cyclic or disconnected {previous} chain at '{successors.Values.First().Id}'.");
    }
}
