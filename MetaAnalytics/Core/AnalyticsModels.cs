using Meta.Integration;
using Meta.Operations.Domain;
using System.Text;

namespace MetaAnalytics.Core;

public static class AnalyticsModels
{
    private static readonly (string Owner, string Property, string Type)[] PreviousTypeFields =
    [
        (nameof(Attribute), "DataCategory", nameof(DataCategory)),
        (nameof(Attribute), "Kind", nameof(AttributeKind)),
        (nameof(Attribute), "SummarizeBy", nameof(AttributeSummarization)),
        (nameof(AttributePermission), "MetadataPermission", nameof(MetadataPermission)),
        (nameof(AttributeRelationship), "RelationshipType", nameof(AttributeRelationshipType)),
        (nameof(DataSource), "Provider", nameof(DataProvider)),
        (nameof(DataSource), "SourceKind", nameof(DataSourceKind)),
        (nameof(Hierarchy), "Kind", nameof(HierarchyKind)),
        (nameof(Relationship), "Cardinality", nameof(RelationshipCardinality)),
        (nameof(Relationship), "CrossFilterDirection", nameof(CrossFilterDirection)),
        (nameof(Relationship), "RelationshipKind", nameof(RelationshipKind)),
        (nameof(RoleMember), "MemberKind", nameof(RoleMemberKind)),
        (nameof(SecurityRole), "Permission", nameof(ModelPermission)),
        (nameof(Table), "DataCategory", nameof(DataCategory)),
        (nameof(Table), "Kind", nameof(TableKind)),
        (nameof(TablePermission), "MetadataPermission", nameof(MetadataPermission)),
    ];

    private static readonly Lazy<PublishedContract> Previous = new(CreatePublishedContract);

    private sealed record PublishedContract(
        GenericModel Current,
        GenericInstance Types,
        string Signature);

    public static GenericModel LoadContract() => TypedWorkspaceModelMapper.LoadStateAsync(
        Path.Combine(AppContext.BaseDirectory, "Workspaces", "MetaAnalytics"))
        .GetAwaiter().GetResult().Model;

    public static InMemoryWorkspace WithCurrentContract(InMemoryWorkspace source)
    {
        if (source.Model.FindEntity(nameof(ComparisonOperator)) is not null)
            return source;

        var contract = Previous.Value;
        if (source.Model.ComputeContractSignature() != contract.Signature)
            return source;

        var instance = source.Instance.Clone();
        foreach (var (entity, records) in contract.Types.Clone().RecordsByEntity)
            instance.GetOrCreateEntityRecords(entity).AddRange(records);

        foreach (var (owner, property, type) in PreviousTypeFields)
        {
            if (!instance.RecordsByEntity.TryGetValue(owner, out var rows))
                continue;

            var choices = instance.GetOrCreateEntityRecords(type);
            var hasName = contract.Current.FindEntity(type)!.Properties.Any(field => field.Name == "Name");
            foreach (var row in rows)
            {
                if (!row.Values.Remove(property, out var previous))
                    continue;

                var choice = choices.FirstOrDefault(candidate => hasName
                    ? string.Equals(candidate.Values["Name"], previous, StringComparison.Ordinal)
                    : MetaIdentity.Comparer.Equals(candidate.Id, previous));
                if (choice is null)
                {
                    if (!hasName)
                        throw new InvalidOperationException($"{owner} '{row.Id}' has an unknown {property} value '{previous}'.");

                    choice = new GenericRecord { Id = "name:" + Convert.ToHexString(Encoding.UTF8.GetBytes(previous)) };
                    choice.Values.Add("Name", previous);
                    choices.Add(choice);
                }
                row.RelationshipIds.Add(type + "Id", choice.Id);
            }
        }
        if (instance.RecordsByEntity.TryGetValue(nameof(Relationship), out var relationships))
        {
            foreach (var row in relationships)
            {
                if (!ReadPreviousFlag(row, "IsActive", defaultValue: true))
                    row.RelationshipIds.Add("ExplicitFilterPathId", "explicit");
                if (ReadPreviousFlag(row, "IsRequired", defaultValue: false))
                    row.RelationshipIds.Add("ReferentialIntegrityGuaranteeId", "guaranteed");
                row.Values.Remove("RoleName");
                row.Values.Remove("Name");
                row.Values.Remove("Description");
            }
        }

        return new InMemoryWorkspace(contract.Current.Clone(), instance);
    }

    private static bool ReadPreviousFlag(GenericRecord row, string property, bool defaultValue)
    {
        if (!row.Values.Remove(property, out var value))
            return defaultValue;
        if (bool.TryParse(value, out var flag))
            return flag;
        throw new InvalidOperationException($"Relationship '{row.Id}' has an invalid {property} value '{value}'.");
    }

    private static PublishedContract CreatePublishedContract()
    {
        var current = LoadContract();
        var types = new MetaAnalyticsWorkspaceBinding().Write(MetaAnalyticsInstance.Create(), current).Instance;
        var previous = current.Clone();
        foreach (var (owner, property, type) in PreviousTypeFields)
        {
            var entity = previous.FindEntity(owner)!;
            var relationship = entity.FindRelationshipByRole(type)!;
            entity.Properties.Add(new GenericProperty { Name = property, IsNullable = relationship.IsNullable });
            entity.Relationships.Remove(relationship);
        }
        var relationshipOwner = previous.FindEntity(nameof(Relationship))!;
        relationshipOwner.Relationships.RemoveAll(link => link.Entity is
            nameof(ExplicitFilterPath) or nameof(ReferentialIntegrityGuarantee));
        relationshipOwner.Properties.Add(new GenericProperty { Name = "Name" });
        foreach (var property in new[] { "Description", "IsActive", "IsRequired", "RoleName" })
            relationshipOwner.Properties.Add(new GenericProperty { Name = property, IsNullable = true });

        previous.Entities.RemoveAll(entity => types.RecordsByEntity.TryGetValue(entity.Name, out var rows) && rows.Count != 0);
        previous.Entities.RemoveAll(entity => entity.Name is
            nameof(CalendarMeasure) or nameof(CalendarPeriod) or nameof(CalendarToDate) or
            nameof(CalendarTrailingWindow) or nameof(CalendarWindow) or nameof(ConditionalMeasure) or
            nameof(KeyedMeasure) or nameof(KeyedMeasureAverage) or nameof(KeyedMeasureRank) or
            nameof(MeasureArithmetic) or nameof(MeasureComparison) or nameof(MeasureConstant) or
            nameof(MeasureCondition) or nameof(MeasureConditionComparison) or nameof(MeasureConditionPresence) or
            nameof(RatioMeasure));
        var measure = previous.FindEntity(nameof(Measure))!;
        measure.FindRelationshipByRole(nameof(AggregateFunction))!.IsNullable = false;
        measure.FindRelationshipByRole(nameof(Measure.SourceAttribute))!.IsNullable = false;
        return new PublishedContract(current, types, previous.ComputeContractSignature());
    }
}
