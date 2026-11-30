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

    private static readonly (string Family, string Code, string Variant)[] PreviousChoices =
    [
        (nameof(AttributeKind), "Key", nameof(KeyAttribute)),
        (nameof(AttributeKind), "Parent", nameof(ParentAttribute)),
        (nameof(AttributeKind), "Regular", nameof(RegularAttribute)),
        (nameof(AttributeRelationshipType), "Flexible", nameof(FlexibleAttributeRelationship)),
        (nameof(AttributeRelationshipType), "Rigid", nameof(RigidAttributeRelationship)),
        (nameof(AttributeSummarization), "Average", nameof(AverageAttributeValues)),
        (nameof(AttributeSummarization), "Count", nameof(CountAttributeValues)),
        (nameof(AttributeSummarization), "Default", nameof(DefaultAttributeSummary)),
        (nameof(AttributeSummarization), "DistinctCount", nameof(CountDistinctAttributeValues)),
        (nameof(AttributeSummarization), "Max", nameof(MaximumAttributeValue)),
        (nameof(AttributeSummarization), "Min", nameof(MinimumAttributeValue)),
        (nameof(AttributeSummarization), "None", nameof(DoNotSummarizeAttribute)),
        (nameof(AttributeSummarization), "Sum", nameof(SumAttributeValues)),
        (nameof(CrossFilterDirection), "Automatic", nameof(AutomaticCrossFiltering)),
        (nameof(CrossFilterDirection), "Both", nameof(BidirectionalCrossFiltering)),
        (nameof(CrossFilterDirection), "Single", nameof(UnidirectionalCrossFiltering)),
        (nameof(CrossFilterDirection), "BothDirections", nameof(BidirectionalCrossFiltering)),
        (nameof(CrossFilterDirection), "OneDirection", nameof(UnidirectionalCrossFiltering)),
        (nameof(DataSourceKind), "Relational", nameof(RelationalSource)),
        (nameof(HierarchyKind), "Natural", nameof(NaturalHierarchy)),
        (nameof(HierarchyKind), "Unnatural", nameof(UnnaturalHierarchy)),
        (nameof(HierarchyKind), "Unknown", nameof(UnspecifiedHierarchyStructure)),
        (nameof(MetadataPermission), "Default", nameof(InheritMetadataAccess)),
        (nameof(MetadataPermission), "None", nameof(DenyMetadataAccess)),
        (nameof(MetadataPermission), "Read", nameof(ReadMetadata)),
        (nameof(ModelPermission), "Admin", nameof(AdministerModel)),
        (nameof(ModelPermission), "Allowed", nameof(AllowCubeRead)),
        (nameof(ModelPermission), "None", nameof(DenyModelAccess)),
        (nameof(ModelPermission), "Read", nameof(ReadModel)),
        (nameof(ModelPermission), "ReadRefresh", nameof(ReadAndRefreshModel)),
        (nameof(ModelPermission), "Refresh", nameof(RefreshModel)),
        (nameof(RelationshipCardinality), "ManyToMany", nameof(ManyToManyCardinality)),
        (nameof(RelationshipCardinality), "ManyToOne", nameof(ManyToOneCardinality)),
        (nameof(RelationshipCardinality), "OneToMany", nameof(OneToManyCardinality)),
        (nameof(RelationshipCardinality), "OneToOne", nameof(OneToOneCardinality)),
        (nameof(RelationshipKind), "DataMining", nameof(DataMiningRelationship)),
        (nameof(RelationshipKind), "Fact", nameof(FactRelationship)),
        (nameof(RelationshipKind), "ManyToMany", nameof(ManyToManyRelationship)),
        (nameof(RelationshipKind), "Referenced", nameof(ReferencedRelationship)),
        (nameof(RelationshipKind), "Regular", nameof(RegularRelationship)),
        (nameof(RoleMemberKind), "User", nameof(UserRoleMember)),
        (nameof(RoleMemberKind), "Group", nameof(GroupRoleMember)),
        (nameof(RoleMemberKind), "WindowsUser", nameof(WindowsUserRoleMember)),
        (nameof(RoleMemberKind), "WindowsGroup", nameof(WindowsGroupRoleMember)),
        (nameof(TableKind), "Dimension", nameof(DimensionTable)),
        (nameof(TableKind), "Fact", nameof(FactTable)),
    ];

    private static readonly HashSet<string> PreviousEntities =
    [
        nameof(AggregateFunction), nameof(AnalyticsModel), nameof(Attribute), nameof(AttributePermission),
        nameof(AttributeRelationship), nameof(AttributeTranslation), nameof(AverageAggregateFunction), nameof(CountAggregateFunction),
        nameof(Culture), nameof(DataSource), nameof(DistinctCountAggregateFunction), nameof(Hierarchy),
        nameof(HierarchyLevel), nameof(HierarchyTranslation), nameof(MaximumAggregateFunction), nameof(Measure),
        nameof(MeasureTranslation), nameof(MinimumAggregateFunction), nameof(Perspective), nameof(PerspectiveAttribute),
        nameof(PerspectiveHierarchy), nameof(PerspectiveMeasure), nameof(PerspectiveTable), nameof(PerspectiveTranslation),
        nameof(Relationship), nameof(RoleMember), nameof(SecurityRole), nameof(SortByAttribute),
        nameof(SumAggregateFunction), nameof(Table), nameof(TablePermission), nameof(TableTranslation),
    ];

    private static readonly Lazy<PublishedContract> Previous = new(CreatePublishedContract);

    private sealed record PublishedContract(
        GenericModel Current,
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

        foreach (var (owner, property, type) in PreviousTypeFields)
        {
            if (!instance.RecordsByEntity.TryGetValue(owner, out var rows))
                continue;

            foreach (var row in rows)
            {
                if (row.Values.Remove(property, out var previous))
                    row.RelationshipIds.Add(type + "Id", AddPreviousChoice(instance, row.Id, owner, property, type, previous));
            }
        }
        if (instance.RecordsByEntity.TryGetValue(nameof(Relationship), out var relationships))
        {
            foreach (var row in relationships)
            {
                if (!ReadPreviousFlag(row, "IsActive", defaultValue: true))
                    AddPreviousMarker(instance, row, nameof(ExplicitFilterPath), "explicit");
                if (ReadPreviousFlag(row, "IsRequired", defaultValue: false))
                    AddPreviousMarker(instance, row, nameof(ReferentialIntegrityGuarantee), "guaranteed");
                row.Values.Remove("RoleName");
                row.Values.Remove("Name");
                row.Values.Remove("Description");
            }
        }

        return new InMemoryWorkspace(contract.Current.Clone(), instance);
    }

    private static string AddPreviousChoice(
        GenericInstance instance, string rowId, string owner, string property, string type, string value)
    {
        if (type is nameof(DataProvider) or nameof(DataCategory))
        {
            var id = "name:" + Convert.ToHexString(Encoding.UTF8.GetBytes(value));
            EnsureRecord(instance, type, id).Values["Name"] = value;
            return id;
        }

        var choice = PreviousChoices.FirstOrDefault(candidate =>
            candidate.Family == type && MetaIdentity.Comparer.Equals(candidate.Code, value));
        if (choice.Variant is null)
            throw new InvalidOperationException($"{owner} '{rowId}' has an unknown {property} value '{value}'.");

        EnsureRecord(instance, type, choice.Code);
        EnsureRecord(instance, choice.Variant, choice.Code).RelationshipIds[type + "Id"] = choice.Code;
        return choice.Code;
    }

    private static void AddPreviousMarker(GenericInstance instance, GenericRecord row, string type, string id)
    {
        EnsureRecord(instance, type, id);
        row.RelationshipIds.Add(type + "Id", id);
    }

    private static GenericRecord EnsureRecord(GenericInstance instance, string entity, string id)
    {
        var records = instance.GetOrCreateEntityRecords(entity);
        var existing = records.FirstOrDefault(record => MetaIdentity.Comparer.Equals(record.Id, id));
        if (existing is not null)
            return existing;

        var record = new GenericRecord { Id = id };
        records.Add(record);
        return record;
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

        previous.Entities.RemoveAll(entity => !PreviousEntities.Contains(entity.Name));
        var measure = previous.FindEntity(nameof(Measure))!;
        measure.FindRelationshipByRole(nameof(AggregateFunction))!.IsNullable = false;
        measure.FindRelationshipByRole(nameof(Measure.SourceAttribute))!.IsNullable = false;
        return new PublishedContract(current, previous.ComputeContractSignature());
    }
}
