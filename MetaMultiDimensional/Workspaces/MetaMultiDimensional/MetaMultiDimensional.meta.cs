#nullable enable
using System;
using System.Collections.Generic;

namespace MetaMultiDimensional;

public sealed partial class ActionTranslation
{
    public string Id { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public CubeAction CubeAction { get; set; } = null!;
    public Culture Culture { get; set; } = null!;
}

public sealed partial class AttributeRelationship
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string? RelationshipType { get; set; }
    public DimensionAttribute ChildAttribute { get; set; } = null!;
    public DimensionAttribute ParentAttribute { get; set; } = null!;
}

public sealed partial class AttributeTranslation
{
    public string Id { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public Culture Culture { get; set; } = null!;
    public DimensionAttribute DimensionAttribute { get; set; } = null!;
}

public sealed partial class CellPermission
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Expression { get; set; } = null!;
    public Cube Cube { get; set; } = null!;
    public SecurityRole SecurityRole { get; set; } = null!;
}

public sealed partial class Cube
{
    public string Id { get; set; } = null!;
    public string? DefaultMeasureName { get; set; }
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public string? ProcessingMode { get; set; }
    public string? StorageMode { get; set; }
    public MultiDimensionalDatabase MultiDimensionalDatabase { get; set; } = null!;
}

public sealed partial class CubeAction
{
    public string Id { get; set; } = null!;
    public string ActionType { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public string Expression { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Target { get; set; }
    public string TargetKind { get; set; } = null!;
    public Cube Cube { get; set; } = null!;
}

public sealed partial class CubeDimension
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public string? RoleName { get; set; }
    public Cube Cube { get; set; } = null!;
    public Dimension Dimension { get; set; } = null!;
}

public sealed partial class CubeTranslation
{
    public string Id { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public Cube Cube { get; set; } = null!;
    public Culture Culture { get; set; } = null!;
}

public sealed partial class Culture
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string? LanguageId { get; set; }
    public string Name { get; set; } = null!;
    public MultiDimensionalDatabase MultiDimensionalDatabase { get; set; } = null!;
}

public sealed partial class Dimension
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string? DimensionType { get; set; }
    public string Name { get; set; } = null!;
    public string? ProcessingGroup { get; set; }
    public string? ProcessingMode { get; set; }
    public string? SourceName { get; set; }
    public string? StorageMode { get; set; }
    public MultiDimensionalDatabase MultiDimensionalDatabase { get; set; } = null!;
}

public sealed partial class DimensionAttribute
{
    public string Id { get; set; } = null!;
    public string? AttributeHierarchyEnabled { get; set; }
    public string? AttributeHierarchyVisible { get; set; }
    public string DataTypeId { get; set; } = null!;
    public string? Description { get; set; }
    public string? IsKey { get; set; }
    public string Name { get; set; } = null!;
    public string? OrderBy { get; set; }
    public string Ordinal { get; set; } = null!;
    public string? SourceName { get; set; }
    public string? Usage { get; set; }
    public Dimension Dimension { get; set; } = null!;
}

public sealed partial class DimensionHierarchy
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string? HierarchyType { get; set; }
    public string Name { get; set; } = null!;
    public Dimension Dimension { get; set; } = null!;
}

public sealed partial class DimensionHierarchyLevel
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public DimensionAttribute DimensionAttribute { get; set; } = null!;
    public DimensionHierarchy DimensionHierarchy { get; set; } = null!;
}

public sealed partial class DimensionPermission
{
    public string Id { get; set; } = null!;
    public string? AllowedSetExpression { get; set; }
    public string? DefaultMemberExpression { get; set; }
    public string? DeniedSetExpression { get; set; }
    public string? Description { get; set; }
    public string? VisualTotals { get; set; }
    public DimensionAttribute DimensionAttribute { get; set; } = null!;
    public Dimension Dimension { get; set; } = null!;
    public SecurityRole SecurityRole { get; set; } = null!;
}

public sealed partial class DimensionTranslation
{
    public string Id { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public Culture Culture { get; set; } = null!;
    public Dimension Dimension { get; set; } = null!;
}

public sealed partial class DimensionUsage
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string? FactKeySourceName { get; set; }
    public string? IsRequired { get; set; }
    public string? RoleName { get; set; }
    public string UsageKind { get; set; } = null!;
    public CubeDimension CubeDimension { get; set; } = null!;
    public DimensionAttribute? GranularityAttribute { get; set; }
    public MeasureGroup? IntermediateMeasureGroup { get; set; }
    public MeasureGroup MeasureGroup { get; set; } = null!;
}

public sealed partial class Kpi
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string? GoalExpression { get; set; }
    public string Name { get; set; } = null!;
    public string? StatusExpression { get; set; }
    public string? StatusGraphic { get; set; }
    public string? TrendExpression { get; set; }
    public string? TrendGraphic { get; set; }
    public string? ValueExpression { get; set; }
    public Measure? AssociatedMeasure { get; set; }
    public Cube Cube { get; set; } = null!;
}

public sealed partial class KpiTranslation
{
    public string Id { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public Culture Culture { get; set; } = null!;
    public Kpi Kpi { get; set; } = null!;
}

public sealed partial class MdxCalculation
{
    public string Id { get; set; } = null!;
    public string CalculationKind { get; set; } = null!;
    public string? Description { get; set; }
    public string? DisplayFolder { get; set; }
    public string Expression { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? SolveOrder { get; set; }
    public Cube Cube { get; set; } = null!;
}

public sealed partial class Measure
{
    public string Id { get; set; } = null!;
    public string? AggregateFunction { get; set; }
    public string? DataTypeId { get; set; }
    public string? Description { get; set; }
    public string? DisplayFolder { get; set; }
    public string? FormatString { get; set; }
    public string Name { get; set; } = null!;
    public string? NullProcessing { get; set; }
    public string? SourceName { get; set; }
    public MeasureGroup MeasureGroup { get; set; } = null!;
}

public sealed partial class MeasureGroup
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public string? ProcessingMode { get; set; }
    public string? SourceName { get; set; }
    public string? StorageMode { get; set; }
    public Cube Cube { get; set; } = null!;
}

public sealed partial class MeasureTranslation
{
    public string Id { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public Culture Culture { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
}

public sealed partial class MultiDimensionalDatabase
{
    public string Id { get; set; } = null!;
    public string? Collation { get; set; }
    public string? DefaultLanguage { get; set; }
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class MultiDimensionalDataSource
{
    public string Id { get; set; } = null!;
    public string? ConnectionReference { get; set; }
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public string? Provider { get; set; }
    public string? SourceKind { get; set; }
    public MultiDimensionalDatabase MultiDimensionalDatabase { get; set; } = null!;
}

public sealed partial class NamedSet
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string? DisplayFolder { get; set; }
    public string Expression { get; set; } = null!;
    public string? IsDynamic { get; set; }
    public string Name { get; set; } = null!;
    public Cube Cube { get; set; } = null!;
}

public sealed partial class NamedSetTranslation
{
    public string Id { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public Culture Culture { get; set; } = null!;
    public NamedSet NamedSet { get; set; } = null!;
}

public sealed partial class Partition
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public string? ProcessingMode { get; set; }
    public string? SliceExpression { get; set; }
    public string? SourceExpression { get; set; }
    public string? StorageMode { get; set; }
    public MeasureGroup MeasureGroup { get; set; } = null!;
    public MultiDimensionalDataSource? MultiDimensionalDataSource { get; set; }
}

public sealed partial class Perspective
{
    public string Id { get; set; } = null!;
    public string? DefaultMeasureName { get; set; }
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public Cube Cube { get; set; } = null!;
}

public sealed partial class PerspectiveAction
{
    public string Id { get; set; } = null!;
    public CubeAction CubeAction { get; set; } = null!;
    public Perspective Perspective { get; set; } = null!;
}

public sealed partial class PerspectiveCalculation
{
    public string Id { get; set; } = null!;
    public MdxCalculation MdxCalculation { get; set; } = null!;
    public Perspective Perspective { get; set; } = null!;
}

public sealed partial class PerspectiveDimension
{
    public string Id { get; set; } = null!;
    public CubeDimension CubeDimension { get; set; } = null!;
    public Perspective Perspective { get; set; } = null!;
}

public sealed partial class PerspectiveKpi
{
    public string Id { get; set; } = null!;
    public Kpi Kpi { get; set; } = null!;
    public Perspective Perspective { get; set; } = null!;
}

public sealed partial class PerspectiveMeasure
{
    public string Id { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
    public Perspective Perspective { get; set; } = null!;
}

public sealed partial class PerspectiveMeasureGroup
{
    public string Id { get; set; } = null!;
    public MeasureGroup MeasureGroup { get; set; } = null!;
    public Perspective Perspective { get; set; } = null!;
}

public sealed partial class PerspectiveNamedSet
{
    public string Id { get; set; } = null!;
    public NamedSet NamedSet { get; set; } = null!;
    public Perspective Perspective { get; set; } = null!;
}

public sealed partial class PerspectiveTranslation
{
    public string Id { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public Culture Culture { get; set; } = null!;
    public Perspective Perspective { get; set; } = null!;
}

public sealed partial class RoleMember
{
    public string Id { get; set; } = null!;
    public string MemberName { get; set; } = null!;
    public string? MemberSid { get; set; }
    public SecurityRole SecurityRole { get; set; } = null!;
}

public sealed partial class SecurityRole
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public string Permission { get; set; } = null!;
    public MultiDimensionalDatabase MultiDimensionalDatabase { get; set; } = null!;
}

public sealed partial class MetaMultiDimensionalModel
{
    public static MetaMultiDimensionalModel CreateEmpty() => new();

    public List<ActionTranslation> ActionTranslationList { get; set; } = new();
    public RecordCollection<ActionTranslation> ActionTranslations => new(this, static model => model.ActionTranslationList, static record => record.Id);

    public List<AttributeRelationship> AttributeRelationshipList { get; set; } = new();
    public RecordCollection<AttributeRelationship> AttributeRelationships => new(this, static model => model.AttributeRelationshipList, static record => record.Id);

    public List<AttributeTranslation> AttributeTranslationList { get; set; } = new();
    public RecordCollection<AttributeTranslation> AttributeTranslations => new(this, static model => model.AttributeTranslationList, static record => record.Id);

    public List<CellPermission> CellPermissionList { get; set; } = new();
    public RecordCollection<CellPermission> CellPermissions => new(this, static model => model.CellPermissionList, static record => record.Id);

    public List<Cube> CubeList { get; set; } = new();
    public RecordCollection<Cube> Cubes => new(this, static model => model.CubeList, static record => record.Id);

    public List<CubeAction> CubeActionList { get; set; } = new();
    public RecordCollection<CubeAction> CubeActions => new(this, static model => model.CubeActionList, static record => record.Id);

    public List<CubeDimension> CubeDimensionList { get; set; } = new();
    public RecordCollection<CubeDimension> CubeDimensions => new(this, static model => model.CubeDimensionList, static record => record.Id);

    public List<CubeTranslation> CubeTranslationList { get; set; } = new();
    public RecordCollection<CubeTranslation> CubeTranslations => new(this, static model => model.CubeTranslationList, static record => record.Id);

    public List<Culture> CultureList { get; set; } = new();
    public RecordCollection<Culture> Cultures => new(this, static model => model.CultureList, static record => record.Id);

    public List<Dimension> DimensionList { get; set; } = new();
    public RecordCollection<Dimension> Dimensions => new(this, static model => model.DimensionList, static record => record.Id);

    public List<DimensionAttribute> DimensionAttributeList { get; set; } = new();
    public RecordCollection<DimensionAttribute> DimensionAttributes => new(this, static model => model.DimensionAttributeList, static record => record.Id);

    public List<DimensionHierarchy> DimensionHierarchyList { get; set; } = new();
    public RecordCollection<DimensionHierarchy> DimensionHierarchys => new(this, static model => model.DimensionHierarchyList, static record => record.Id);

    public List<DimensionHierarchyLevel> DimensionHierarchyLevelList { get; set; } = new();
    public RecordCollection<DimensionHierarchyLevel> DimensionHierarchyLevels => new(this, static model => model.DimensionHierarchyLevelList, static record => record.Id);

    public List<DimensionPermission> DimensionPermissionList { get; set; } = new();
    public RecordCollection<DimensionPermission> DimensionPermissions => new(this, static model => model.DimensionPermissionList, static record => record.Id);

    public List<DimensionTranslation> DimensionTranslationList { get; set; } = new();
    public RecordCollection<DimensionTranslation> DimensionTranslations => new(this, static model => model.DimensionTranslationList, static record => record.Id);

    public List<DimensionUsage> DimensionUsageList { get; set; } = new();
    public RecordCollection<DimensionUsage> DimensionUsages => new(this, static model => model.DimensionUsageList, static record => record.Id);

    public List<Kpi> KpiList { get; set; } = new();
    public RecordCollection<Kpi> Kpis => new(this, static model => model.KpiList, static record => record.Id);

    public List<KpiTranslation> KpiTranslationList { get; set; } = new();
    public RecordCollection<KpiTranslation> KpiTranslations => new(this, static model => model.KpiTranslationList, static record => record.Id);

    public List<MdxCalculation> MdxCalculationList { get; set; } = new();
    public RecordCollection<MdxCalculation> MdxCalculations => new(this, static model => model.MdxCalculationList, static record => record.Id);

    public List<Measure> MeasureList { get; set; } = new();
    public RecordCollection<Measure> Measures => new(this, static model => model.MeasureList, static record => record.Id);

    public List<MeasureGroup> MeasureGroupList { get; set; } = new();
    public RecordCollection<MeasureGroup> MeasureGroups => new(this, static model => model.MeasureGroupList, static record => record.Id);

    public List<MeasureTranslation> MeasureTranslationList { get; set; } = new();
    public RecordCollection<MeasureTranslation> MeasureTranslations => new(this, static model => model.MeasureTranslationList, static record => record.Id);

    public List<MultiDimensionalDatabase> MultiDimensionalDatabaseList { get; set; } = new();
    public RecordCollection<MultiDimensionalDatabase> MultiDimensionalDatabases => new(this, static model => model.MultiDimensionalDatabaseList, static record => record.Id);

    public List<MultiDimensionalDataSource> MultiDimensionalDataSourceList { get; set; } = new();
    public RecordCollection<MultiDimensionalDataSource> MultiDimensionalDataSources => new(this, static model => model.MultiDimensionalDataSourceList, static record => record.Id);

    public List<NamedSet> NamedSetList { get; set; } = new();
    public RecordCollection<NamedSet> NamedSets => new(this, static model => model.NamedSetList, static record => record.Id);

    public List<NamedSetTranslation> NamedSetTranslationList { get; set; } = new();
    public RecordCollection<NamedSetTranslation> NamedSetTranslations => new(this, static model => model.NamedSetTranslationList, static record => record.Id);

    public List<Partition> PartitionList { get; set; } = new();
    public RecordCollection<Partition> Partitions => new(this, static model => model.PartitionList, static record => record.Id);

    public List<Perspective> PerspectiveList { get; set; } = new();
    public RecordCollection<Perspective> Perspectives => new(this, static model => model.PerspectiveList, static record => record.Id);

    public List<PerspectiveAction> PerspectiveActionList { get; set; } = new();
    public RecordCollection<PerspectiveAction> PerspectiveActions => new(this, static model => model.PerspectiveActionList, static record => record.Id);

    public List<PerspectiveCalculation> PerspectiveCalculationList { get; set; } = new();
    public RecordCollection<PerspectiveCalculation> PerspectiveCalculations => new(this, static model => model.PerspectiveCalculationList, static record => record.Id);

    public List<PerspectiveDimension> PerspectiveDimensionList { get; set; } = new();
    public RecordCollection<PerspectiveDimension> PerspectiveDimensions => new(this, static model => model.PerspectiveDimensionList, static record => record.Id);

    public List<PerspectiveKpi> PerspectiveKpiList { get; set; } = new();
    public RecordCollection<PerspectiveKpi> PerspectiveKpis => new(this, static model => model.PerspectiveKpiList, static record => record.Id);

    public List<PerspectiveMeasure> PerspectiveMeasureList { get; set; } = new();
    public RecordCollection<PerspectiveMeasure> PerspectiveMeasures => new(this, static model => model.PerspectiveMeasureList, static record => record.Id);

    public List<PerspectiveMeasureGroup> PerspectiveMeasureGroupList { get; set; } = new();
    public RecordCollection<PerspectiveMeasureGroup> PerspectiveMeasureGroups => new(this, static model => model.PerspectiveMeasureGroupList, static record => record.Id);

    public List<PerspectiveNamedSet> PerspectiveNamedSetList { get; set; } = new();
    public RecordCollection<PerspectiveNamedSet> PerspectiveNamedSets => new(this, static model => model.PerspectiveNamedSetList, static record => record.Id);

    public List<PerspectiveTranslation> PerspectiveTranslationList { get; set; } = new();
    public RecordCollection<PerspectiveTranslation> PerspectiveTranslations => new(this, static model => model.PerspectiveTranslationList, static record => record.Id);

    public List<RoleMember> RoleMemberList { get; set; } = new();
    public RecordCollection<RoleMember> RoleMembers => new(this, static model => model.RoleMemberList, static record => record.Id);

    public List<SecurityRole> SecurityRoleList { get; set; } = new();
    public RecordCollection<SecurityRole> SecurityRoles => new(this, static model => model.SecurityRoleList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaMultiDimensionalModel model,
        global::System.Func<MetaMultiDimensionalModel, List<T>> getRecords,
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

public static partial class MetaMultiDimensionalInstance
{
    public static MetaMultiDimensionalModel Create()
    {
        var model = MetaMultiDimensionalModel.CreateEmpty();

        return model;
    }
}
