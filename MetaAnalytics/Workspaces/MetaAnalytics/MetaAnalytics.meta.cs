#nullable enable
using System;
using System.Collections.Generic;

namespace MetaAnalytics;

public sealed partial class AggregateFunction
{
    public string Id { get; set; } = null!;
}

public sealed partial class AnalyticsModel
{
    public string Id { get; set; } = null!;
    public string? DefaultCulture { get; set; }
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class Attribute
{
    public string Id { get; set; } = null!;
    public string? DataCategory { get; set; }
    public string DataTypeId { get; set; } = null!;
    public string? Description { get; set; }
    public string? FormatString { get; set; }
    public string? IsHidden { get; set; }
    public string? IsKey { get; set; }
    public string? IsNullable { get; set; }
    public string? Kind { get; set; }
    public string Name { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public string? SourceName { get; set; }
    public string? SummarizeBy { get; set; }
    public Table Table { get; set; } = null!;
}

public sealed partial class AttributePermission
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string MetadataPermission { get; set; } = null!;
    public Attribute Attribute { get; set; } = null!;
    public SecurityRole SecurityRole { get; set; } = null!;
}

public sealed partial class AttributeRelationship
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string? RelationshipType { get; set; }
    public Attribute ChildAttribute { get; set; } = null!;
    public Attribute ParentAttribute { get; set; } = null!;
}

public sealed partial class AttributeTranslation
{
    public string Id { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public Attribute Attribute { get; set; } = null!;
    public Culture Culture { get; set; } = null!;
}

public sealed partial class AverageAggregateFunction
{
    public string Id { get; set; } = null!;
    public AggregateFunction AggregateFunction { get; set; } = null!;
}

public sealed partial class CountAggregateFunction
{
    public string Id { get; set; } = null!;
    public AggregateFunction AggregateFunction { get; set; } = null!;
}

public sealed partial class Culture
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public AnalyticsModel AnalyticsModel { get; set; } = null!;
}

public sealed partial class DataSource
{
    public string Id { get; set; } = null!;
    public string? ConnectionReference { get; set; }
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public string? Provider { get; set; }
    public string? SourceKind { get; set; }
    public AnalyticsModel AnalyticsModel { get; set; } = null!;
}

public sealed partial class DistinctCountAggregateFunction
{
    public string Id { get; set; } = null!;
    public AggregateFunction AggregateFunction { get; set; } = null!;
}

public sealed partial class Hierarchy
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string? DisplayFolder { get; set; }
    public string? IsHidden { get; set; }
    public string? Kind { get; set; }
    public string Name { get; set; } = null!;
    public Table Table { get; set; } = null!;
}

public sealed partial class HierarchyLevel
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public Attribute Attribute { get; set; } = null!;
    public Hierarchy Hierarchy { get; set; } = null!;
}

public sealed partial class HierarchyTranslation
{
    public string Id { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public Culture Culture { get; set; } = null!;
    public Hierarchy Hierarchy { get; set; } = null!;
}

public sealed partial class MaximumAggregateFunction
{
    public string Id { get; set; } = null!;
    public AggregateFunction AggregateFunction { get; set; } = null!;
}

public sealed partial class Measure
{
    public string Id { get; set; } = null!;
    public string? DataTypeId { get; set; }
    public string? Description { get; set; }
    public string? DisplayFolder { get; set; }
    public string? FormatString { get; set; }
    public string? IsHidden { get; set; }
    public string Name { get; set; } = null!;
    public AggregateFunction AggregateFunction { get; set; } = null!;
    public Attribute SourceAttribute { get; set; } = null!;
    public Table Table { get; set; } = null!;
}

public sealed partial class MeasureTranslation
{
    public string Id { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public Culture Culture { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
}

public sealed partial class MinimumAggregateFunction
{
    public string Id { get; set; } = null!;
    public AggregateFunction AggregateFunction { get; set; } = null!;
}

public sealed partial class Perspective
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public AnalyticsModel AnalyticsModel { get; set; } = null!;
}

public sealed partial class PerspectiveAttribute
{
    public string Id { get; set; } = null!;
    public Attribute Attribute { get; set; } = null!;
    public Perspective Perspective { get; set; } = null!;
}

public sealed partial class PerspectiveHierarchy
{
    public string Id { get; set; } = null!;
    public Hierarchy Hierarchy { get; set; } = null!;
    public Perspective Perspective { get; set; } = null!;
}

public sealed partial class PerspectiveMeasure
{
    public string Id { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
    public Perspective Perspective { get; set; } = null!;
}

public sealed partial class PerspectiveTable
{
    public string Id { get; set; } = null!;
    public Perspective Perspective { get; set; } = null!;
    public Table Table { get; set; } = null!;
}

public sealed partial class PerspectiveTranslation
{
    public string Id { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public Culture Culture { get; set; } = null!;
    public Perspective Perspective { get; set; } = null!;
}

public sealed partial class Relationship
{
    public string Id { get; set; } = null!;
    public string Cardinality { get; set; } = null!;
    public string? CrossFilterDirection { get; set; }
    public string? Description { get; set; }
    public string? IsActive { get; set; }
    public string? IsRequired { get; set; }
    public string Name { get; set; } = null!;
    public string RelationshipKind { get; set; } = null!;
    public string? RoleName { get; set; }
    public Attribute FromAttribute { get; set; } = null!;
    public Table FromTable { get; set; } = null!;
    public Attribute? GranularityAttribute { get; set; }
    public Table? IntermediateTable { get; set; }
    public Attribute ToAttribute { get; set; } = null!;
    public Table ToTable { get; set; } = null!;
}

public sealed partial class RoleMember
{
    public string Id { get; set; } = null!;
    public string? MemberKind { get; set; }
    public string MemberName { get; set; } = null!;
    public SecurityRole SecurityRole { get; set; } = null!;
}

public sealed partial class SecurityRole
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public string Permission { get; set; } = null!;
    public AnalyticsModel AnalyticsModel { get; set; } = null!;
}

public sealed partial class SortByAttribute
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public Attribute SortAttribute { get; set; } = null!;
    public Attribute SourceAttribute { get; set; } = null!;
}

public sealed partial class SumAggregateFunction
{
    public string Id { get; set; } = null!;
    public AggregateFunction AggregateFunction { get; set; } = null!;
}

public sealed partial class Table
{
    public string Id { get; set; } = null!;
    public string? DataCategory { get; set; }
    public string? Description { get; set; }
    public string? DisplayFolder { get; set; }
    public string? IsHidden { get; set; }
    public string Kind { get; set; } = null!;
    public string Name { get; set; } = null!;
    public AnalyticsModel AnalyticsModel { get; set; } = null!;
}

public sealed partial class TablePermission
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string MetadataPermission { get; set; } = null!;
    public SecurityRole SecurityRole { get; set; } = null!;
    public Table Table { get; set; } = null!;
}

public sealed partial class TableTranslation
{
    public string Id { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public Culture Culture { get; set; } = null!;
    public Table Table { get; set; } = null!;
}

public sealed partial class MetaAnalyticsModel
{
    public static MetaAnalyticsModel CreateEmpty() => new();

    public List<AggregateFunction> AggregateFunctionList { get; set; } = new();
    public RecordCollection<AggregateFunction> AggregateFunctions => new(this, static model => model.AggregateFunctionList, static record => record.Id);

    public List<AnalyticsModel> AnalyticsModelList { get; set; } = new();
    public RecordCollection<AnalyticsModel> AnalyticsModels => new(this, static model => model.AnalyticsModelList, static record => record.Id);

    public List<Attribute> AttributeList { get; set; } = new();
    public RecordCollection<Attribute> Attributes => new(this, static model => model.AttributeList, static record => record.Id);

    public List<AttributePermission> AttributePermissionList { get; set; } = new();
    public RecordCollection<AttributePermission> AttributePermissions => new(this, static model => model.AttributePermissionList, static record => record.Id);

    public List<AttributeRelationship> AttributeRelationshipList { get; set; } = new();
    public RecordCollection<AttributeRelationship> AttributeRelationships => new(this, static model => model.AttributeRelationshipList, static record => record.Id);

    public List<AttributeTranslation> AttributeTranslationList { get; set; } = new();
    public RecordCollection<AttributeTranslation> AttributeTranslations => new(this, static model => model.AttributeTranslationList, static record => record.Id);

    public List<AverageAggregateFunction> AverageAggregateFunctionList { get; set; } = new();
    public RecordCollection<AverageAggregateFunction> AverageAggregateFunctions => new(this, static model => model.AverageAggregateFunctionList, static record => record.Id);

    public List<CountAggregateFunction> CountAggregateFunctionList { get; set; } = new();
    public RecordCollection<CountAggregateFunction> CountAggregateFunctions => new(this, static model => model.CountAggregateFunctionList, static record => record.Id);

    public List<Culture> CultureList { get; set; } = new();
    public RecordCollection<Culture> Cultures => new(this, static model => model.CultureList, static record => record.Id);

    public List<DataSource> DataSourceList { get; set; } = new();
    public RecordCollection<DataSource> DataSources => new(this, static model => model.DataSourceList, static record => record.Id);

    public List<DistinctCountAggregateFunction> DistinctCountAggregateFunctionList { get; set; } = new();
    public RecordCollection<DistinctCountAggregateFunction> DistinctCountAggregateFunctions => new(this, static model => model.DistinctCountAggregateFunctionList, static record => record.Id);

    public List<Hierarchy> HierarchyList { get; set; } = new();
    public RecordCollection<Hierarchy> Hierarchys => new(this, static model => model.HierarchyList, static record => record.Id);

    public List<HierarchyLevel> HierarchyLevelList { get; set; } = new();
    public RecordCollection<HierarchyLevel> HierarchyLevels => new(this, static model => model.HierarchyLevelList, static record => record.Id);

    public List<HierarchyTranslation> HierarchyTranslationList { get; set; } = new();
    public RecordCollection<HierarchyTranslation> HierarchyTranslations => new(this, static model => model.HierarchyTranslationList, static record => record.Id);

    public List<MaximumAggregateFunction> MaximumAggregateFunctionList { get; set; } = new();
    public RecordCollection<MaximumAggregateFunction> MaximumAggregateFunctions => new(this, static model => model.MaximumAggregateFunctionList, static record => record.Id);

    public List<Measure> MeasureList { get; set; } = new();
    public RecordCollection<Measure> Measures => new(this, static model => model.MeasureList, static record => record.Id);

    public List<MeasureTranslation> MeasureTranslationList { get; set; } = new();
    public RecordCollection<MeasureTranslation> MeasureTranslations => new(this, static model => model.MeasureTranslationList, static record => record.Id);

    public List<MinimumAggregateFunction> MinimumAggregateFunctionList { get; set; } = new();
    public RecordCollection<MinimumAggregateFunction> MinimumAggregateFunctions => new(this, static model => model.MinimumAggregateFunctionList, static record => record.Id);

    public List<Perspective> PerspectiveList { get; set; } = new();
    public RecordCollection<Perspective> Perspectives => new(this, static model => model.PerspectiveList, static record => record.Id);

    public List<PerspectiveAttribute> PerspectiveAttributeList { get; set; } = new();
    public RecordCollection<PerspectiveAttribute> PerspectiveAttributes => new(this, static model => model.PerspectiveAttributeList, static record => record.Id);

    public List<PerspectiveHierarchy> PerspectiveHierarchyList { get; set; } = new();
    public RecordCollection<PerspectiveHierarchy> PerspectiveHierarchys => new(this, static model => model.PerspectiveHierarchyList, static record => record.Id);

    public List<PerspectiveMeasure> PerspectiveMeasureList { get; set; } = new();
    public RecordCollection<PerspectiveMeasure> PerspectiveMeasures => new(this, static model => model.PerspectiveMeasureList, static record => record.Id);

    public List<PerspectiveTable> PerspectiveTableList { get; set; } = new();
    public RecordCollection<PerspectiveTable> PerspectiveTables => new(this, static model => model.PerspectiveTableList, static record => record.Id);

    public List<PerspectiveTranslation> PerspectiveTranslationList { get; set; } = new();
    public RecordCollection<PerspectiveTranslation> PerspectiveTranslations => new(this, static model => model.PerspectiveTranslationList, static record => record.Id);

    public List<Relationship> RelationshipList { get; set; } = new();
    public RecordCollection<Relationship> Relationships => new(this, static model => model.RelationshipList, static record => record.Id);

    public List<RoleMember> RoleMemberList { get; set; } = new();
    public RecordCollection<RoleMember> RoleMembers => new(this, static model => model.RoleMemberList, static record => record.Id);

    public List<SecurityRole> SecurityRoleList { get; set; } = new();
    public RecordCollection<SecurityRole> SecurityRoles => new(this, static model => model.SecurityRoleList, static record => record.Id);

    public List<SortByAttribute> SortByAttributeList { get; set; } = new();
    public RecordCollection<SortByAttribute> SortByAttributes => new(this, static model => model.SortByAttributeList, static record => record.Id);

    public List<SumAggregateFunction> SumAggregateFunctionList { get; set; } = new();
    public RecordCollection<SumAggregateFunction> SumAggregateFunctions => new(this, static model => model.SumAggregateFunctionList, static record => record.Id);

    public List<Table> TableList { get; set; } = new();
    public RecordCollection<Table> Tables => new(this, static model => model.TableList, static record => record.Id);

    public List<TablePermission> TablePermissionList { get; set; } = new();
    public RecordCollection<TablePermission> TablePermissions => new(this, static model => model.TablePermissionList, static record => record.Id);

    public List<TableTranslation> TableTranslationList { get; set; } = new();
    public RecordCollection<TableTranslation> TableTranslations => new(this, static model => model.TableTranslationList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaAnalyticsModel model,
        global::System.Func<MetaAnalyticsModel, List<T>> getRecords,
        global::System.Func<T, string> getId) : IReadOnlyList<T>
    {
        private List<T> Records => getRecords(model);

        public int Count => Records.Count;
        public T this[int index] => Records[index];
        public T this[string id]
        {
            get
            {
                foreach (var record in Records)
                {
                    if (global::System.StringComparer.OrdinalIgnoreCase.Equals(getId(record), id))
                        return record;
                }

                throw new KeyNotFoundException($"Record '{id}' was not found.");
            }
        }

        public void Add(T record) => Records.Add(record);
        public IEnumerator<T> GetEnumerator() => Records.GetEnumerator();
        global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() =>
            GetEnumerator();
    }
}

public static partial class MetaAnalyticsInstance
{
    public static MetaAnalyticsModel Create()
    {
        var model = MetaAnalyticsModel.CreateEmpty();

        return model;
    }
}
