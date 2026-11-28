#nullable enable
using System;
using System.Collections.Generic;

namespace MetaTabular;

public sealed partial class TabularCalculationGroup
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public string Precedence { get; set; } = null!;
    public TabularModel TabularModel { get; set; } = null!;
}

public sealed partial class TabularCalculationItem
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Expression { get; set; } = null!;
    public string? FormatStringExpression { get; set; }
    public string Name { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public TabularCalculationGroup TabularCalculationGroup { get; set; } = null!;
}

public sealed partial class TabularColumn
{
    public string Id { get; set; } = null!;
    public string? DataCategory { get; set; }
    public string DataTypeId { get; set; } = null!;
    public string? Description { get; set; }
    public string? Expression { get; set; }
    public string? FormatString { get; set; }
    public string? IsHidden { get; set; }
    public string? IsKey { get; set; }
    public string? IsNullable { get; set; }
    public string Name { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public string? SourceName { get; set; }
    public string? SummarizeBy { get; set; }
    public TabularTable TabularTable { get; set; } = null!;
}

public sealed partial class TabularColumnPermission
{
    public string Id { get; set; } = null!;
    public string MetadataPermission { get; set; } = null!;
    public TabularColumn TabularColumn { get; set; } = null!;
    public TabularSecurityRole TabularSecurityRole { get; set; } = null!;
}

public sealed partial class TabularColumnTranslation
{
    public string Id { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public TabularColumn TabularColumn { get; set; } = null!;
    public TabularCulture TabularCulture { get; set; } = null!;
}

public sealed partial class TabularCulture
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public TabularModel TabularModel { get; set; } = null!;
}

public sealed partial class TabularDataSource
{
    public string Id { get; set; } = null!;
    public string? ConnectionReference { get; set; }
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public string? Provider { get; set; }
    public TabularModel TabularModel { get; set; } = null!;
}

public sealed partial class TabularHierarchy
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string? DisplayFolder { get; set; }
    public string? IsHidden { get; set; }
    public string Name { get; set; } = null!;
    public TabularTable TabularTable { get; set; } = null!;
}

public sealed partial class TabularHierarchyLevel
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public TabularColumn TabularColumn { get; set; } = null!;
    public TabularHierarchy TabularHierarchy { get; set; } = null!;
}

public sealed partial class TabularHierarchyTranslation
{
    public string Id { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public TabularCulture TabularCulture { get; set; } = null!;
    public TabularHierarchy TabularHierarchy { get; set; } = null!;
}

public sealed partial class TabularKpi
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string? StatusExpression { get; set; }
    public string? StatusGraphic { get; set; }
    public string? TargetExpression { get; set; }
    public string? TrendExpression { get; set; }
    public string? TrendGraphic { get; set; }
    public TabularMeasure BaseMeasure { get; set; } = null!;
    public TabularMeasure? TargetMeasure { get; set; }
}

public sealed partial class TabularKpiTranslation
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public TabularCulture TabularCulture { get; set; } = null!;
    public TabularKpi TabularKpi { get; set; } = null!;
}

public sealed partial class TabularMeasure
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string? DisplayFolder { get; set; }
    public string? Expression { get; set; }
    public string? FormatString { get; set; }
    public string? IsHidden { get; set; }
    public string Name { get; set; } = null!;
    public TabularTable TabularTable { get; set; } = null!;
}

public sealed partial class TabularMeasureTranslation
{
    public string Id { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public TabularCulture TabularCulture { get; set; } = null!;
    public TabularMeasure TabularMeasure { get; set; } = null!;
}

public sealed partial class TabularModel
{
    public string Id { get; set; } = null!;
    public string? Collation { get; set; }
    public string? CompatibilityLevel { get; set; }
    public string? DefaultCulture { get; set; }
    public string? DefaultDataView { get; set; }
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class TabularPartition
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string? Expression { get; set; }
    public string? Mode { get; set; }
    public string Name { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public TabularDataSource? TabularDataSource { get; set; }
    public TabularTable TabularTable { get; set; } = null!;
}

public sealed partial class TabularPerspective
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public TabularModel TabularModel { get; set; } = null!;
}

public sealed partial class TabularPerspectiveCalculationGroup
{
    public string Id { get; set; } = null!;
    public TabularCalculationGroup TabularCalculationGroup { get; set; } = null!;
    public TabularPerspective TabularPerspective { get; set; } = null!;
}

public sealed partial class TabularPerspectiveColumn
{
    public string Id { get; set; } = null!;
    public TabularColumn TabularColumn { get; set; } = null!;
    public TabularPerspective TabularPerspective { get; set; } = null!;
}

public sealed partial class TabularPerspectiveHierarchy
{
    public string Id { get; set; } = null!;
    public TabularHierarchy TabularHierarchy { get; set; } = null!;
    public TabularPerspective TabularPerspective { get; set; } = null!;
}

public sealed partial class TabularPerspectiveKpi
{
    public string Id { get; set; } = null!;
    public TabularKpi TabularKpi { get; set; } = null!;
    public TabularPerspective TabularPerspective { get; set; } = null!;
}

public sealed partial class TabularPerspectiveMeasure
{
    public string Id { get; set; } = null!;
    public TabularMeasure TabularMeasure { get; set; } = null!;
    public TabularPerspective TabularPerspective { get; set; } = null!;
}

public sealed partial class TabularPerspectiveTable
{
    public string Id { get; set; } = null!;
    public TabularPerspective TabularPerspective { get; set; } = null!;
    public TabularTable TabularTable { get; set; } = null!;
}

public sealed partial class TabularPerspectiveTranslation
{
    public string Id { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public TabularCulture TabularCulture { get; set; } = null!;
    public TabularPerspective TabularPerspective { get; set; } = null!;
}

public sealed partial class TabularRelationship
{
    public string Id { get; set; } = null!;
    public string Cardinality { get; set; } = null!;
    public string? CrossFilterDirection { get; set; }
    public string? IsActive { get; set; }
    public string? IsRequired { get; set; }
    public string Name { get; set; } = null!;
    public TabularColumn FromColumn { get; set; } = null!;
    public TabularTable FromTable { get; set; } = null!;
    public TabularColumn ToColumn { get; set; } = null!;
    public TabularTable ToTable { get; set; } = null!;
}

public sealed partial class TabularRoleFilter
{
    public string Id { get; set; } = null!;
    public string Expression { get; set; } = null!;
    public TabularSecurityRole TabularSecurityRole { get; set; } = null!;
    public TabularTable TabularTable { get; set; } = null!;
}

public sealed partial class TabularRoleMember
{
    public string Id { get; set; } = null!;
    public string? MemberId { get; set; }
    public string MemberName { get; set; } = null!;
    public TabularSecurityRole TabularSecurityRole { get; set; } = null!;
}

public sealed partial class TabularSecurityRole
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public string Permission { get; set; } = null!;
    public TabularModel TabularModel { get; set; } = null!;
}

public sealed partial class TabularSortByColumn
{
    public string Id { get; set; } = null!;
    public TabularColumn SortColumn { get; set; } = null!;
    public TabularColumn SourceColumn { get; set; } = null!;
}

public sealed partial class TabularTable
{
    public string Id { get; set; } = null!;
    public string? DataCategory { get; set; }
    public string? Description { get; set; }
    public string? IsHidden { get; set; }
    public string Name { get; set; } = null!;
    public TabularModel TabularModel { get; set; } = null!;
}

public sealed partial class TabularTablePermission
{
    public string Id { get; set; } = null!;
    public string MetadataPermission { get; set; } = null!;
    public TabularSecurityRole TabularSecurityRole { get; set; } = null!;
    public TabularTable TabularTable { get; set; } = null!;
}

public sealed partial class TabularTableTranslation
{
    public string Id { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public TabularCulture TabularCulture { get; set; } = null!;
    public TabularTable TabularTable { get; set; } = null!;
}

public sealed partial class MetaTabularModel
{
    public static MetaTabularModel CreateEmpty() => new();

    public List<TabularCalculationGroup> TabularCalculationGroupList { get; set; } = new();
    public RecordCollection<TabularCalculationGroup> TabularCalculationGroups => new(this, static model => model.TabularCalculationGroupList, static record => record.Id);

    public List<TabularCalculationItem> TabularCalculationItemList { get; set; } = new();
    public RecordCollection<TabularCalculationItem> TabularCalculationItems => new(this, static model => model.TabularCalculationItemList, static record => record.Id);

    public List<TabularColumn> TabularColumnList { get; set; } = new();
    public RecordCollection<TabularColumn> TabularColumns => new(this, static model => model.TabularColumnList, static record => record.Id);

    public List<TabularColumnPermission> TabularColumnPermissionList { get; set; } = new();
    public RecordCollection<TabularColumnPermission> TabularColumnPermissions => new(this, static model => model.TabularColumnPermissionList, static record => record.Id);

    public List<TabularColumnTranslation> TabularColumnTranslationList { get; set; } = new();
    public RecordCollection<TabularColumnTranslation> TabularColumnTranslations => new(this, static model => model.TabularColumnTranslationList, static record => record.Id);

    public List<TabularCulture> TabularCultureList { get; set; } = new();
    public RecordCollection<TabularCulture> TabularCultures => new(this, static model => model.TabularCultureList, static record => record.Id);

    public List<TabularDataSource> TabularDataSourceList { get; set; } = new();
    public RecordCollection<TabularDataSource> TabularDataSources => new(this, static model => model.TabularDataSourceList, static record => record.Id);

    public List<TabularHierarchy> TabularHierarchyList { get; set; } = new();
    public RecordCollection<TabularHierarchy> TabularHierarchys => new(this, static model => model.TabularHierarchyList, static record => record.Id);

    public List<TabularHierarchyLevel> TabularHierarchyLevelList { get; set; } = new();
    public RecordCollection<TabularHierarchyLevel> TabularHierarchyLevels => new(this, static model => model.TabularHierarchyLevelList, static record => record.Id);

    public List<TabularHierarchyTranslation> TabularHierarchyTranslationList { get; set; } = new();
    public RecordCollection<TabularHierarchyTranslation> TabularHierarchyTranslations => new(this, static model => model.TabularHierarchyTranslationList, static record => record.Id);

    public List<TabularKpi> TabularKpiList { get; set; } = new();
    public RecordCollection<TabularKpi> TabularKpis => new(this, static model => model.TabularKpiList, static record => record.Id);

    public List<TabularKpiTranslation> TabularKpiTranslationList { get; set; } = new();
    public RecordCollection<TabularKpiTranslation> TabularKpiTranslations => new(this, static model => model.TabularKpiTranslationList, static record => record.Id);

    public List<TabularMeasure> TabularMeasureList { get; set; } = new();
    public RecordCollection<TabularMeasure> TabularMeasures => new(this, static model => model.TabularMeasureList, static record => record.Id);

    public List<TabularMeasureTranslation> TabularMeasureTranslationList { get; set; } = new();
    public RecordCollection<TabularMeasureTranslation> TabularMeasureTranslations => new(this, static model => model.TabularMeasureTranslationList, static record => record.Id);

    public List<TabularModel> TabularModelList { get; set; } = new();
    public RecordCollection<TabularModel> TabularModels => new(this, static model => model.TabularModelList, static record => record.Id);

    public List<TabularPartition> TabularPartitionList { get; set; } = new();
    public RecordCollection<TabularPartition> TabularPartitions => new(this, static model => model.TabularPartitionList, static record => record.Id);

    public List<TabularPerspective> TabularPerspectiveList { get; set; } = new();
    public RecordCollection<TabularPerspective> TabularPerspectives => new(this, static model => model.TabularPerspectiveList, static record => record.Id);

    public List<TabularPerspectiveCalculationGroup> TabularPerspectiveCalculationGroupList { get; set; } = new();
    public RecordCollection<TabularPerspectiveCalculationGroup> TabularPerspectiveCalculationGroups => new(this, static model => model.TabularPerspectiveCalculationGroupList, static record => record.Id);

    public List<TabularPerspectiveColumn> TabularPerspectiveColumnList { get; set; } = new();
    public RecordCollection<TabularPerspectiveColumn> TabularPerspectiveColumns => new(this, static model => model.TabularPerspectiveColumnList, static record => record.Id);

    public List<TabularPerspectiveHierarchy> TabularPerspectiveHierarchyList { get; set; } = new();
    public RecordCollection<TabularPerspectiveHierarchy> TabularPerspectiveHierarchys => new(this, static model => model.TabularPerspectiveHierarchyList, static record => record.Id);

    public List<TabularPerspectiveKpi> TabularPerspectiveKpiList { get; set; } = new();
    public RecordCollection<TabularPerspectiveKpi> TabularPerspectiveKpis => new(this, static model => model.TabularPerspectiveKpiList, static record => record.Id);

    public List<TabularPerspectiveMeasure> TabularPerspectiveMeasureList { get; set; } = new();
    public RecordCollection<TabularPerspectiveMeasure> TabularPerspectiveMeasures => new(this, static model => model.TabularPerspectiveMeasureList, static record => record.Id);

    public List<TabularPerspectiveTable> TabularPerspectiveTableList { get; set; } = new();
    public RecordCollection<TabularPerspectiveTable> TabularPerspectiveTables => new(this, static model => model.TabularPerspectiveTableList, static record => record.Id);

    public List<TabularPerspectiveTranslation> TabularPerspectiveTranslationList { get; set; } = new();
    public RecordCollection<TabularPerspectiveTranslation> TabularPerspectiveTranslations => new(this, static model => model.TabularPerspectiveTranslationList, static record => record.Id);

    public List<TabularRelationship> TabularRelationshipList { get; set; } = new();
    public RecordCollection<TabularRelationship> TabularRelationships => new(this, static model => model.TabularRelationshipList, static record => record.Id);

    public List<TabularRoleFilter> TabularRoleFilterList { get; set; } = new();
    public RecordCollection<TabularRoleFilter> TabularRoleFilters => new(this, static model => model.TabularRoleFilterList, static record => record.Id);

    public List<TabularRoleMember> TabularRoleMemberList { get; set; } = new();
    public RecordCollection<TabularRoleMember> TabularRoleMembers => new(this, static model => model.TabularRoleMemberList, static record => record.Id);

    public List<TabularSecurityRole> TabularSecurityRoleList { get; set; } = new();
    public RecordCollection<TabularSecurityRole> TabularSecurityRoles => new(this, static model => model.TabularSecurityRoleList, static record => record.Id);

    public List<TabularSortByColumn> TabularSortByColumnList { get; set; } = new();
    public RecordCollection<TabularSortByColumn> TabularSortByColumns => new(this, static model => model.TabularSortByColumnList, static record => record.Id);

    public List<TabularTable> TabularTableList { get; set; } = new();
    public RecordCollection<TabularTable> TabularTables => new(this, static model => model.TabularTableList, static record => record.Id);

    public List<TabularTablePermission> TabularTablePermissionList { get; set; } = new();
    public RecordCollection<TabularTablePermission> TabularTablePermissions => new(this, static model => model.TabularTablePermissionList, static record => record.Id);

    public List<TabularTableTranslation> TabularTableTranslationList { get; set; } = new();
    public RecordCollection<TabularTableTranslation> TabularTableTranslations => new(this, static model => model.TabularTableTranslationList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaTabularModel model,
        global::System.Func<MetaTabularModel, List<T>> getRecords,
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

public static partial class MetaTabularInstance
{
    public static MetaTabularModel Create()
    {
        var model = MetaTabularModel.CreateEmpty();

        return model;
    }
}
