#nullable enable
using System;
using System.Collections.Generic;

namespace MetaDataVaultImplementation;

public sealed partial class BusinessBridgeImplementation
{
    public string Id { get; set; } = null!;
    public string AnchorHubForeignKeyNamePattern { get; set; } = null!;
    public string AuditIdColumnName { get; set; } = null!;
    public string AuditIdDataTypeId { get; set; } = null!;
    public string? AuditIdDefaultExpressionSql { get; set; }
    public string? DepthColumnName { get; set; }
    public string? DepthDataTypeId { get; set; }
    public string? EffectiveFromColumnName { get; set; }
    public string? EffectiveFromDataTypeId { get; set; }
    public string? EffectiveFromPrecision { get; set; }
    public string? EffectiveToColumnName { get; set; }
    public string? EffectiveToDataTypeId { get; set; }
    public string? EffectiveToPrecision { get; set; }
    public string? PathColumnName { get; set; }
    public string? PathDataTypeId { get; set; }
    public string? PathLength { get; set; }
    public string RelatedHashKeyColumnName { get; set; } = null!;
    public string RelatedHashKeyDataTypeId { get; set; } = null!;
    public string RelatedHashKeyLength { get; set; } = null!;
    public string RelatedHubForeignKeyNamePattern { get; set; } = null!;
    public string RootHashKeyColumnName { get; set; } = null!;
    public string RootHashKeyDataTypeId { get; set; } = null!;
    public string RootHashKeyLength { get; set; } = null!;
    public string SchemaName { get; set; } = null!;
    public string TableNamePattern { get; set; } = null!;
}

public sealed partial class BusinessHierarchicalLinkImplementation
{
    public string Id { get; set; } = null!;
    public string AuditIdColumnName { get; set; } = null!;
    public string AuditIdDataTypeId { get; set; } = null!;
    public string? AuditIdDefaultExpressionSql { get; set; }
    public string ChildHashKeyColumnName { get; set; } = null!;
    public string ChildHubForeignKeyNamePattern { get; set; } = null!;
    public string HashKeyColumnName { get; set; } = null!;
    public string HashKeyDataTypeId { get; set; } = null!;
    public string HashKeyLength { get; set; } = null!;
    public string? LoadTimestampColumnName { get; set; }
    public string? LoadTimestampDataTypeId { get; set; }
    public string? LoadTimestampDefaultExpressionSql { get; set; }
    public string? LoadTimestampPrecision { get; set; }
    public string ParentHashKeyColumnName { get; set; } = null!;
    public string ParentHubForeignKeyNamePattern { get; set; } = null!;
    public string PrimaryKeyNamePattern { get; set; } = null!;
    public string? RecordSourceColumnName { get; set; }
    public string? RecordSourceDataTypeId { get; set; }
    public string? RecordSourceLength { get; set; }
    public string SchemaName { get; set; } = null!;
    public string TableNamePattern { get; set; } = null!;
}

public sealed partial class BusinessHierarchicalLinkSatelliteImplementation
{
    public string Id { get; set; } = null!;
    public string AuditIdColumnName { get; set; } = null!;
    public string AuditIdDataTypeId { get; set; } = null!;
    public string? AuditIdDefaultExpressionSql { get; set; }
    public string? HashDiffColumnName { get; set; }
    public string? HashDiffDataTypeId { get; set; }
    public string? HashDiffLength { get; set; }
    public string LoadTimestampColumnName { get; set; } = null!;
    public string LoadTimestampDataTypeId { get; set; } = null!;
    public string? LoadTimestampDefaultExpressionSql { get; set; }
    public string? LoadTimestampPrecision { get; set; }
    public string ParentForeignKeyNamePattern { get; set; } = null!;
    public string ParentHashKeyColumnName { get; set; } = null!;
    public string ParentHashKeyDataTypeId { get; set; } = null!;
    public string ParentHashKeyLength { get; set; } = null!;
    public string PrimaryKeyNamePattern { get; set; } = null!;
    public string? RecordSourceColumnName { get; set; }
    public string? RecordSourceDataTypeId { get; set; }
    public string? RecordSourceLength { get; set; }
    public string SchemaName { get; set; } = null!;
    public string TableNamePattern { get; set; } = null!;
}

public sealed partial class BusinessHubImplementation
{
    public string Id { get; set; } = null!;
    public string AuditIdColumnName { get; set; } = null!;
    public string AuditIdDataTypeId { get; set; } = null!;
    public string? AuditIdDefaultExpressionSql { get; set; }
    public string HashKeyColumnName { get; set; } = null!;
    public string HashKeyDataTypeId { get; set; } = null!;
    public string HashKeyLength { get; set; } = null!;
    public string? LoadTimestampColumnName { get; set; }
    public string? LoadTimestampDataTypeId { get; set; }
    public string? LoadTimestampDefaultExpressionSql { get; set; }
    public string? LoadTimestampPrecision { get; set; }
    public string PrimaryKeyNamePattern { get; set; } = null!;
    public string? RecordSourceColumnName { get; set; }
    public string? RecordSourceDataTypeId { get; set; }
    public string? RecordSourceLength { get; set; }
    public string SchemaName { get; set; } = null!;
    public string TableNamePattern { get; set; } = null!;
}

public sealed partial class BusinessHubSatelliteImplementation
{
    public string Id { get; set; } = null!;
    public string AuditIdColumnName { get; set; } = null!;
    public string AuditIdDataTypeId { get; set; } = null!;
    public string? AuditIdDefaultExpressionSql { get; set; }
    public string? HashDiffColumnName { get; set; }
    public string? HashDiffDataTypeId { get; set; }
    public string? HashDiffLength { get; set; }
    public string LoadTimestampColumnName { get; set; } = null!;
    public string LoadTimestampDataTypeId { get; set; } = null!;
    public string? LoadTimestampDefaultExpressionSql { get; set; }
    public string? LoadTimestampPrecision { get; set; }
    public string ParentForeignKeyNamePattern { get; set; } = null!;
    public string ParentHashKeyColumnName { get; set; } = null!;
    public string ParentHashKeyDataTypeId { get; set; } = null!;
    public string ParentHashKeyLength { get; set; } = null!;
    public string PrimaryKeyNamePattern { get; set; } = null!;
    public string? RecordSourceColumnName { get; set; }
    public string? RecordSourceDataTypeId { get; set; }
    public string? RecordSourceLength { get; set; }
    public string SchemaName { get; set; } = null!;
    public string TableNamePattern { get; set; } = null!;
}

public sealed partial class BusinessLinkImplementation
{
    public string Id { get; set; } = null!;
    public string AuditIdColumnName { get; set; } = null!;
    public string AuditIdDataTypeId { get; set; } = null!;
    public string? AuditIdDefaultExpressionSql { get; set; }
    public string EndHashKeyColumnPattern { get; set; } = null!;
    public string HashKeyColumnName { get; set; } = null!;
    public string HashKeyDataTypeId { get; set; } = null!;
    public string HashKeyLength { get; set; } = null!;
    public string HubForeignKeyNamePattern { get; set; } = null!;
    public string? LoadTimestampColumnName { get; set; }
    public string? LoadTimestampDataTypeId { get; set; }
    public string? LoadTimestampDefaultExpressionSql { get; set; }
    public string? LoadTimestampPrecision { get; set; }
    public string PrimaryKeyNamePattern { get; set; } = null!;
    public string? RecordSourceColumnName { get; set; }
    public string? RecordSourceDataTypeId { get; set; }
    public string? RecordSourceLength { get; set; }
    public string SchemaName { get; set; } = null!;
    public string TableNamePattern { get; set; } = null!;
}

public sealed partial class BusinessLinkSatelliteImplementation
{
    public string Id { get; set; } = null!;
    public string AuditIdColumnName { get; set; } = null!;
    public string AuditIdDataTypeId { get; set; } = null!;
    public string? AuditIdDefaultExpressionSql { get; set; }
    public string? HashDiffColumnName { get; set; }
    public string? HashDiffDataTypeId { get; set; }
    public string? HashDiffLength { get; set; }
    public string LoadTimestampColumnName { get; set; } = null!;
    public string LoadTimestampDataTypeId { get; set; } = null!;
    public string? LoadTimestampDefaultExpressionSql { get; set; }
    public string? LoadTimestampPrecision { get; set; }
    public string ParentForeignKeyNamePattern { get; set; } = null!;
    public string ParentHashKeyColumnName { get; set; } = null!;
    public string ParentHashKeyDataTypeId { get; set; } = null!;
    public string ParentHashKeyLength { get; set; } = null!;
    public string PrimaryKeyNamePattern { get; set; } = null!;
    public string? RecordSourceColumnName { get; set; }
    public string? RecordSourceDataTypeId { get; set; }
    public string? RecordSourceLength { get; set; }
    public string SchemaName { get; set; } = null!;
    public string TableNamePattern { get; set; } = null!;
}

public sealed partial class BusinessPointInTimeImplementation
{
    public string Id { get; set; } = null!;
    public string AnchorHubForeignKeyNamePattern { get; set; } = null!;
    public string AuditIdColumnName { get; set; } = null!;
    public string AuditIdDataTypeId { get; set; } = null!;
    public string? AuditIdDefaultExpressionSql { get; set; }
    public string ParentHashKeyColumnName { get; set; } = null!;
    public string ParentHashKeyDataTypeId { get; set; } = null!;
    public string ParentHashKeyLength { get; set; } = null!;
    public string SatelliteReferenceColumnNamePattern { get; set; } = null!;
    public string SatelliteReferenceDataTypeId { get; set; } = null!;
    public string SatelliteReferencePrecision { get; set; } = null!;
    public string SchemaName { get; set; } = null!;
    public string SnapshotTimestampColumnName { get; set; } = null!;
    public string SnapshotTimestampDataTypeId { get; set; } = null!;
    public string SnapshotTimestampPrecision { get; set; } = null!;
    public string TableNamePattern { get; set; } = null!;
}

public sealed partial class BusinessReferenceImplementation
{
    public string Id { get; set; } = null!;
    public string AuditIdColumnName { get; set; } = null!;
    public string AuditIdDataTypeId { get; set; } = null!;
    public string? AuditIdDefaultExpressionSql { get; set; }
    public string HashKeyColumnName { get; set; } = null!;
    public string HashKeyDataTypeId { get; set; } = null!;
    public string HashKeyLength { get; set; } = null!;
    public string? LoadTimestampColumnName { get; set; }
    public string? LoadTimestampDataTypeId { get; set; }
    public string? LoadTimestampDefaultExpressionSql { get; set; }
    public string? LoadTimestampPrecision { get; set; }
    public string PrimaryKeyNamePattern { get; set; } = null!;
    public string? RecordSourceColumnName { get; set; }
    public string? RecordSourceDataTypeId { get; set; }
    public string? RecordSourceLength { get; set; }
    public string SchemaName { get; set; } = null!;
    public string TableNamePattern { get; set; } = null!;
}

public sealed partial class BusinessReferenceSatelliteImplementation
{
    public string Id { get; set; } = null!;
    public string AuditIdColumnName { get; set; } = null!;
    public string AuditIdDataTypeId { get; set; } = null!;
    public string? AuditIdDefaultExpressionSql { get; set; }
    public string? HashDiffColumnName { get; set; }
    public string? HashDiffDataTypeId { get; set; }
    public string? HashDiffLength { get; set; }
    public string LoadTimestampColumnName { get; set; } = null!;
    public string LoadTimestampDataTypeId { get; set; } = null!;
    public string? LoadTimestampDefaultExpressionSql { get; set; }
    public string? LoadTimestampPrecision { get; set; }
    public string ParentForeignKeyNamePattern { get; set; } = null!;
    public string ParentHashKeyColumnName { get; set; } = null!;
    public string ParentHashKeyDataTypeId { get; set; } = null!;
    public string ParentHashKeyLength { get; set; } = null!;
    public string PrimaryKeyNamePattern { get; set; } = null!;
    public string? RecordSourceColumnName { get; set; }
    public string? RecordSourceDataTypeId { get; set; }
    public string? RecordSourceLength { get; set; }
    public string SchemaName { get; set; } = null!;
    public string TableNamePattern { get; set; } = null!;
}

public sealed partial class BusinessSameAsLinkImplementation
{
    public string Id { get; set; } = null!;
    public string AuditIdColumnName { get; set; } = null!;
    public string AuditIdDataTypeId { get; set; } = null!;
    public string? AuditIdDefaultExpressionSql { get; set; }
    public string EquivalentHashKeyColumnName { get; set; } = null!;
    public string EquivalentHubForeignKeyNamePattern { get; set; } = null!;
    public string HashKeyColumnName { get; set; } = null!;
    public string HashKeyDataTypeId { get; set; } = null!;
    public string HashKeyLength { get; set; } = null!;
    public string? LoadTimestampColumnName { get; set; }
    public string? LoadTimestampDataTypeId { get; set; }
    public string? LoadTimestampDefaultExpressionSql { get; set; }
    public string? LoadTimestampPrecision { get; set; }
    public string PrimaryHashKeyColumnName { get; set; } = null!;
    public string PrimaryHubForeignKeyNamePattern { get; set; } = null!;
    public string PrimaryKeyNamePattern { get; set; } = null!;
    public string? RecordSourceColumnName { get; set; }
    public string? RecordSourceDataTypeId { get; set; }
    public string? RecordSourceLength { get; set; }
    public string SchemaName { get; set; } = null!;
    public string TableNamePattern { get; set; } = null!;
}

public sealed partial class BusinessSameAsLinkSatelliteImplementation
{
    public string Id { get; set; } = null!;
    public string AuditIdColumnName { get; set; } = null!;
    public string AuditIdDataTypeId { get; set; } = null!;
    public string? AuditIdDefaultExpressionSql { get; set; }
    public string? HashDiffColumnName { get; set; }
    public string? HashDiffDataTypeId { get; set; }
    public string? HashDiffLength { get; set; }
    public string LoadTimestampColumnName { get; set; } = null!;
    public string LoadTimestampDataTypeId { get; set; } = null!;
    public string? LoadTimestampDefaultExpressionSql { get; set; }
    public string? LoadTimestampPrecision { get; set; }
    public string ParentForeignKeyNamePattern { get; set; } = null!;
    public string ParentHashKeyColumnName { get; set; } = null!;
    public string ParentHashKeyDataTypeId { get; set; } = null!;
    public string ParentHashKeyLength { get; set; } = null!;
    public string PrimaryKeyNamePattern { get; set; } = null!;
    public string? RecordSourceColumnName { get; set; }
    public string? RecordSourceDataTypeId { get; set; }
    public string? RecordSourceLength { get; set; }
    public string SchemaName { get; set; } = null!;
    public string TableNamePattern { get; set; } = null!;
}

public sealed partial class RawHubImplementation
{
    public string Id { get; set; } = null!;
    public string AuditIdColumnName { get; set; } = null!;
    public string AuditIdDataTypeId { get; set; } = null!;
    public string? AuditIdDefaultExpressionSql { get; set; }
    public string HashKeyColumnName { get; set; } = null!;
    public string HashKeyDataTypeId { get; set; } = null!;
    public string HashKeyLength { get; set; } = null!;
    public string LoadTimestampColumnName { get; set; } = null!;
    public string LoadTimestampDataTypeId { get; set; } = null!;
    public string? LoadTimestampDefaultExpressionSql { get; set; }
    public string LoadTimestampPrecision { get; set; } = null!;
    public string PrimaryKeyNamePattern { get; set; } = null!;
    public string RecordSourceColumnName { get; set; } = null!;
    public string RecordSourceDataTypeId { get; set; } = null!;
    public string RecordSourceLength { get; set; } = null!;
    public string SchemaName { get; set; } = null!;
    public string TableNamePattern { get; set; } = null!;
}

public sealed partial class RawHubSatelliteImplementation
{
    public string Id { get; set; } = null!;
    public string AuditIdColumnName { get; set; } = null!;
    public string AuditIdDataTypeId { get; set; } = null!;
    public string? AuditIdDefaultExpressionSql { get; set; }
    public string HashDiffColumnName { get; set; } = null!;
    public string HashDiffDataTypeId { get; set; } = null!;
    public string HashDiffLength { get; set; } = null!;
    public string LoadTimestampColumnName { get; set; } = null!;
    public string LoadTimestampDataTypeId { get; set; } = null!;
    public string? LoadTimestampDefaultExpressionSql { get; set; }
    public string LoadTimestampPrecision { get; set; } = null!;
    public string ParentForeignKeyNamePattern { get; set; } = null!;
    public string ParentHashKeyColumnName { get; set; } = null!;
    public string ParentHashKeyDataTypeId { get; set; } = null!;
    public string ParentHashKeyLength { get; set; } = null!;
    public string PrimaryKeyNamePattern { get; set; } = null!;
    public string RecordSourceColumnName { get; set; } = null!;
    public string RecordSourceDataTypeId { get; set; } = null!;
    public string RecordSourceLength { get; set; } = null!;
    public string SchemaName { get; set; } = null!;
    public string TableNamePattern { get; set; } = null!;
}

public sealed partial class RawLinkImplementation
{
    public string Id { get; set; } = null!;
    public string AuditIdColumnName { get; set; } = null!;
    public string AuditIdDataTypeId { get; set; } = null!;
    public string? AuditIdDefaultExpressionSql { get; set; }
    public string EndHashKeyColumnPattern { get; set; } = null!;
    public string HashKeyColumnName { get; set; } = null!;
    public string HashKeyDataTypeId { get; set; } = null!;
    public string HashKeyLength { get; set; } = null!;
    public string HubForeignKeyNamePattern { get; set; } = null!;
    public string LoadTimestampColumnName { get; set; } = null!;
    public string LoadTimestampDataTypeId { get; set; } = null!;
    public string? LoadTimestampDefaultExpressionSql { get; set; }
    public string LoadTimestampPrecision { get; set; } = null!;
    public string PrimaryKeyNamePattern { get; set; } = null!;
    public string RecordSourceColumnName { get; set; } = null!;
    public string RecordSourceDataTypeId { get; set; } = null!;
    public string RecordSourceLength { get; set; } = null!;
    public string SchemaName { get; set; } = null!;
    public string TableNamePattern { get; set; } = null!;
}

public sealed partial class RawLinkSatelliteImplementation
{
    public string Id { get; set; } = null!;
    public string AuditIdColumnName { get; set; } = null!;
    public string AuditIdDataTypeId { get; set; } = null!;
    public string? AuditIdDefaultExpressionSql { get; set; }
    public string HashDiffColumnName { get; set; } = null!;
    public string HashDiffDataTypeId { get; set; } = null!;
    public string HashDiffLength { get; set; } = null!;
    public string LoadTimestampColumnName { get; set; } = null!;
    public string LoadTimestampDataTypeId { get; set; } = null!;
    public string? LoadTimestampDefaultExpressionSql { get; set; }
    public string LoadTimestampPrecision { get; set; } = null!;
    public string ParentForeignKeyNamePattern { get; set; } = null!;
    public string ParentHashKeyColumnName { get; set; } = null!;
    public string ParentHashKeyDataTypeId { get; set; } = null!;
    public string ParentHashKeyLength { get; set; } = null!;
    public string PrimaryKeyNamePattern { get; set; } = null!;
    public string RecordSourceColumnName { get; set; } = null!;
    public string RecordSourceDataTypeId { get; set; } = null!;
    public string RecordSourceLength { get; set; } = null!;
    public string SchemaName { get; set; } = null!;
    public string TableNamePattern { get; set; } = null!;
}

public sealed partial class MetaDataVaultImplementationModel
{
    public static MetaDataVaultImplementationModel CreateEmpty() => new();

    public List<BusinessBridgeImplementation> BusinessBridgeImplementationList { get; set; } = new();
    public RecordCollection<BusinessBridgeImplementation> BusinessBridgeImplementations => new(this, static model => model.BusinessBridgeImplementationList, static record => record.Id);

    public List<BusinessHierarchicalLinkImplementation> BusinessHierarchicalLinkImplementationList { get; set; } = new();
    public RecordCollection<BusinessHierarchicalLinkImplementation> BusinessHierarchicalLinkImplementations => new(this, static model => model.BusinessHierarchicalLinkImplementationList, static record => record.Id);

    public List<BusinessHierarchicalLinkSatelliteImplementation> BusinessHierarchicalLinkSatelliteImplementationList { get; set; } = new();
    public RecordCollection<BusinessHierarchicalLinkSatelliteImplementation> BusinessHierarchicalLinkSatelliteImplementations => new(this, static model => model.BusinessHierarchicalLinkSatelliteImplementationList, static record => record.Id);

    public List<BusinessHubImplementation> BusinessHubImplementationList { get; set; } = new();
    public RecordCollection<BusinessHubImplementation> BusinessHubImplementations => new(this, static model => model.BusinessHubImplementationList, static record => record.Id);

    public List<BusinessHubSatelliteImplementation> BusinessHubSatelliteImplementationList { get; set; } = new();
    public RecordCollection<BusinessHubSatelliteImplementation> BusinessHubSatelliteImplementations => new(this, static model => model.BusinessHubSatelliteImplementationList, static record => record.Id);

    public List<BusinessLinkImplementation> BusinessLinkImplementationList { get; set; } = new();
    public RecordCollection<BusinessLinkImplementation> BusinessLinkImplementations => new(this, static model => model.BusinessLinkImplementationList, static record => record.Id);

    public List<BusinessLinkSatelliteImplementation> BusinessLinkSatelliteImplementationList { get; set; } = new();
    public RecordCollection<BusinessLinkSatelliteImplementation> BusinessLinkSatelliteImplementations => new(this, static model => model.BusinessLinkSatelliteImplementationList, static record => record.Id);

    public List<BusinessPointInTimeImplementation> BusinessPointInTimeImplementationList { get; set; } = new();
    public RecordCollection<BusinessPointInTimeImplementation> BusinessPointInTimeImplementations => new(this, static model => model.BusinessPointInTimeImplementationList, static record => record.Id);

    public List<BusinessReferenceImplementation> BusinessReferenceImplementationList { get; set; } = new();
    public RecordCollection<BusinessReferenceImplementation> BusinessReferenceImplementations => new(this, static model => model.BusinessReferenceImplementationList, static record => record.Id);

    public List<BusinessReferenceSatelliteImplementation> BusinessReferenceSatelliteImplementationList { get; set; } = new();
    public RecordCollection<BusinessReferenceSatelliteImplementation> BusinessReferenceSatelliteImplementations => new(this, static model => model.BusinessReferenceSatelliteImplementationList, static record => record.Id);

    public List<BusinessSameAsLinkImplementation> BusinessSameAsLinkImplementationList { get; set; } = new();
    public RecordCollection<BusinessSameAsLinkImplementation> BusinessSameAsLinkImplementations => new(this, static model => model.BusinessSameAsLinkImplementationList, static record => record.Id);

    public List<BusinessSameAsLinkSatelliteImplementation> BusinessSameAsLinkSatelliteImplementationList { get; set; } = new();
    public RecordCollection<BusinessSameAsLinkSatelliteImplementation> BusinessSameAsLinkSatelliteImplementations => new(this, static model => model.BusinessSameAsLinkSatelliteImplementationList, static record => record.Id);

    public List<RawHubImplementation> RawHubImplementationList { get; set; } = new();
    public RecordCollection<RawHubImplementation> RawHubImplementations => new(this, static model => model.RawHubImplementationList, static record => record.Id);

    public List<RawHubSatelliteImplementation> RawHubSatelliteImplementationList { get; set; } = new();
    public RecordCollection<RawHubSatelliteImplementation> RawHubSatelliteImplementations => new(this, static model => model.RawHubSatelliteImplementationList, static record => record.Id);

    public List<RawLinkImplementation> RawLinkImplementationList { get; set; } = new();
    public RecordCollection<RawLinkImplementation> RawLinkImplementations => new(this, static model => model.RawLinkImplementationList, static record => record.Id);

    public List<RawLinkSatelliteImplementation> RawLinkSatelliteImplementationList { get; set; } = new();
    public RecordCollection<RawLinkSatelliteImplementation> RawLinkSatelliteImplementations => new(this, static model => model.RawLinkSatelliteImplementationList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaDataVaultImplementationModel model,
        global::System.Func<MetaDataVaultImplementationModel, List<T>> getRecords,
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

public static partial class MetaDataVaultImplementationInstance
{
    public static MetaDataVaultImplementationModel Create()
    {
        var model = MetaDataVaultImplementationModel.CreateEmpty();

        model.BusinessBridgeImplementations.Add(new()
        {
            Id = "default-business-bridge",
            AnchorHubForeignKeyNamePattern = "FK_{TableName}_{ParentTableName}",
            AuditIdColumnName = "AuditId",
            AuditIdDataTypeId = "meta:type:Int64",
            AuditIdDefaultExpressionSql = "CONVERT(bigint, SESSION_CONTEXT(N'MetaPipeline.AuditId'))",
            DepthColumnName = "Depth",
            DepthDataTypeId = "meta:type:Int32",
            EffectiveFromColumnName = "EffectiveFrom",
            EffectiveFromDataTypeId = "meta:type:DateTime2",
            EffectiveFromPrecision = "7",
            EffectiveToColumnName = "EffectiveTo",
            EffectiveToDataTypeId = "meta:type:DateTime2",
            EffectiveToPrecision = "7",
            PathColumnName = "Path",
            PathDataTypeId = "meta:type:String",
            PathLength = "4000",
            RelatedHashKeyColumnName = "RelatedHashKey",
            RelatedHashKeyDataTypeId = "meta:type:Binary",
            RelatedHashKeyLength = "32",
            RelatedHubForeignKeyNamePattern = "FK_{TableName}_{ParentTableName}_Related",
            RootHashKeyColumnName = "RootHashKey",
            RootHashKeyDataTypeId = "meta:type:Binary",
            RootHashKeyLength = "32",
            SchemaName = "dbo",
            TableNamePattern = "BR_{Name}"
        });

        model.BusinessHierarchicalLinkImplementations.Add(new()
        {
            Id = "default-business-hierarchical-link",
            AuditIdColumnName = "AuditId",
            AuditIdDataTypeId = "meta:type:Int64",
            AuditIdDefaultExpressionSql = "CONVERT(bigint, SESSION_CONTEXT(N'MetaPipeline.AuditId'))",
            ChildHashKeyColumnName = "ChildHashKey",
            ChildHubForeignKeyNamePattern = "FK_{TableName}_{TargetTableName}_{SourceColumnName}",
            HashKeyColumnName = "HashKey",
            HashKeyDataTypeId = "meta:type:Binary",
            HashKeyLength = "32",
            LoadTimestampColumnName = "LoadTimestamp",
            LoadTimestampDataTypeId = "meta:type:DateTime2",
            LoadTimestampDefaultExpressionSql = "CONVERT(datetime2(7), SESSION_CONTEXT(N'MetaPipeline.TaskStartedAtUtc'))",
            LoadTimestampPrecision = "7",
            ParentHashKeyColumnName = "ParentHashKey",
            ParentHubForeignKeyNamePattern = "FK_{TableName}_{TargetTableName}_{SourceColumnName}",
            PrimaryKeyNamePattern = "PK_{TableName}",
            RecordSourceColumnName = "RecordSource",
            RecordSourceDataTypeId = "meta:type:String",
            RecordSourceLength = "256",
            SchemaName = "dbo",
            TableNamePattern = "BHAL_{Name}"
        });

        model.BusinessHierarchicalLinkSatelliteImplementations.Add(new()
        {
            Id = "default-business-hierarchical-link-satellite",
            AuditIdColumnName = "AuditId",
            AuditIdDataTypeId = "meta:type:Int64",
            AuditIdDefaultExpressionSql = "CONVERT(bigint, SESSION_CONTEXT(N'MetaPipeline.AuditId'))",
            HashDiffColumnName = "HashDiff",
            HashDiffDataTypeId = "meta:type:Binary",
            HashDiffLength = "32",
            LoadTimestampColumnName = "LoadTimestamp",
            LoadTimestampDataTypeId = "meta:type:DateTime2",
            LoadTimestampDefaultExpressionSql = "CONVERT(datetime2(7), SESSION_CONTEXT(N'MetaPipeline.TaskStartedAtUtc'))",
            LoadTimestampPrecision = "7",
            ParentForeignKeyNamePattern = "FK_{TableName}_{ParentTableName}",
            ParentHashKeyColumnName = "LinkHashKey",
            ParentHashKeyDataTypeId = "meta:type:Binary",
            ParentHashKeyLength = "32",
            PrimaryKeyNamePattern = "PK_{TableName}",
            RecordSourceColumnName = "RecordSource",
            RecordSourceDataTypeId = "meta:type:String",
            RecordSourceLength = "256",
            SchemaName = "dbo",
            TableNamePattern = "BHALS_{ParentName}_{Name}"
        });

        model.BusinessHubImplementations.Add(new()
        {
            Id = "default-business-hub",
            AuditIdColumnName = "AuditId",
            AuditIdDataTypeId = "meta:type:Int64",
            AuditIdDefaultExpressionSql = "CONVERT(bigint, SESSION_CONTEXT(N'MetaPipeline.AuditId'))",
            HashKeyColumnName = "HashKey",
            HashKeyDataTypeId = "meta:type:Binary",
            HashKeyLength = "32",
            LoadTimestampColumnName = "LoadTimestamp",
            LoadTimestampDataTypeId = "meta:type:DateTime2",
            LoadTimestampDefaultExpressionSql = "CONVERT(datetime2(7), SESSION_CONTEXT(N'MetaPipeline.TaskStartedAtUtc'))",
            LoadTimestampPrecision = "7",
            PrimaryKeyNamePattern = "PK_{TableName}",
            RecordSourceColumnName = "RecordSource",
            RecordSourceDataTypeId = "meta:type:String",
            RecordSourceLength = "256",
            SchemaName = "dbo",
            TableNamePattern = "BH_{Name}"
        });

        model.BusinessHubSatelliteImplementations.Add(new()
        {
            Id = "default-business-hub-satellite",
            AuditIdColumnName = "AuditId",
            AuditIdDataTypeId = "meta:type:Int64",
            AuditIdDefaultExpressionSql = "CONVERT(bigint, SESSION_CONTEXT(N'MetaPipeline.AuditId'))",
            HashDiffColumnName = "HashDiff",
            HashDiffDataTypeId = "meta:type:Binary",
            HashDiffLength = "32",
            LoadTimestampColumnName = "LoadTimestamp",
            LoadTimestampDataTypeId = "meta:type:DateTime2",
            LoadTimestampDefaultExpressionSql = "CONVERT(datetime2(7), SESSION_CONTEXT(N'MetaPipeline.TaskStartedAtUtc'))",
            LoadTimestampPrecision = "7",
            ParentForeignKeyNamePattern = "FK_{TableName}_{ParentTableName}",
            ParentHashKeyColumnName = "HubHashKey",
            ParentHashKeyDataTypeId = "meta:type:Binary",
            ParentHashKeyLength = "32",
            PrimaryKeyNamePattern = "PK_{TableName}",
            RecordSourceColumnName = "RecordSource",
            RecordSourceDataTypeId = "meta:type:String",
            RecordSourceLength = "256",
            SchemaName = "dbo",
            TableNamePattern = "BHS_{ParentName}_{Name}"
        });

        model.BusinessLinkImplementations.Add(new()
        {
            Id = "default-business-link",
            AuditIdColumnName = "AuditId",
            AuditIdDataTypeId = "meta:type:Int64",
            AuditIdDefaultExpressionSql = "CONVERT(bigint, SESSION_CONTEXT(N'MetaPipeline.AuditId'))",
            EndHashKeyColumnPattern = "{RoleName}HashKey",
            HashKeyColumnName = "HashKey",
            HashKeyDataTypeId = "meta:type:Binary",
            HashKeyLength = "32",
            HubForeignKeyNamePattern = "FK_{TableName}_{TargetTableName}_{SourceColumnName}",
            LoadTimestampColumnName = "LoadTimestamp",
            LoadTimestampDataTypeId = "meta:type:DateTime2",
            LoadTimestampDefaultExpressionSql = "CONVERT(datetime2(7), SESSION_CONTEXT(N'MetaPipeline.TaskStartedAtUtc'))",
            LoadTimestampPrecision = "7",
            PrimaryKeyNamePattern = "PK_{TableName}",
            RecordSourceColumnName = "RecordSource",
            RecordSourceDataTypeId = "meta:type:String",
            RecordSourceLength = "256",
            SchemaName = "dbo",
            TableNamePattern = "BL_{Name}"
        });

        model.BusinessLinkSatelliteImplementations.Add(new()
        {
            Id = "default-business-link-satellite",
            AuditIdColumnName = "AuditId",
            AuditIdDataTypeId = "meta:type:Int64",
            AuditIdDefaultExpressionSql = "CONVERT(bigint, SESSION_CONTEXT(N'MetaPipeline.AuditId'))",
            HashDiffColumnName = "HashDiff",
            HashDiffDataTypeId = "meta:type:Binary",
            HashDiffLength = "32",
            LoadTimestampColumnName = "LoadTimestamp",
            LoadTimestampDataTypeId = "meta:type:DateTime2",
            LoadTimestampDefaultExpressionSql = "CONVERT(datetime2(7), SESSION_CONTEXT(N'MetaPipeline.TaskStartedAtUtc'))",
            LoadTimestampPrecision = "7",
            ParentForeignKeyNamePattern = "FK_{TableName}_{ParentTableName}",
            ParentHashKeyColumnName = "LinkHashKey",
            ParentHashKeyDataTypeId = "meta:type:Binary",
            ParentHashKeyLength = "32",
            PrimaryKeyNamePattern = "PK_{TableName}",
            RecordSourceColumnName = "RecordSource",
            RecordSourceDataTypeId = "meta:type:String",
            RecordSourceLength = "256",
            SchemaName = "dbo",
            TableNamePattern = "BLS_{ParentName}_{Name}"
        });

        model.BusinessPointInTimeImplementations.Add(new()
        {
            Id = "default-business-pit",
            AnchorHubForeignKeyNamePattern = "FK_{TableName}_{ParentTableName}",
            AuditIdColumnName = "AuditId",
            AuditIdDataTypeId = "meta:type:Int64",
            AuditIdDefaultExpressionSql = "CONVERT(bigint, SESSION_CONTEXT(N'MetaPipeline.AuditId'))",
            ParentHashKeyColumnName = "HubHashKey",
            ParentHashKeyDataTypeId = "meta:type:Binary",
            ParentHashKeyLength = "32",
            SatelliteReferenceColumnNamePattern = "{SatelliteName}LoadTimestamp",
            SatelliteReferenceDataTypeId = "meta:type:DateTime2",
            SatelliteReferencePrecision = "7",
            SchemaName = "dbo",
            SnapshotTimestampColumnName = "SnapshotTimestamp",
            SnapshotTimestampDataTypeId = "meta:type:DateTime2",
            SnapshotTimestampPrecision = "7",
            TableNamePattern = "PIT_{Name}"
        });

        model.BusinessReferenceImplementations.Add(new()
        {
            Id = "default-business-reference",
            AuditIdColumnName = "AuditId",
            AuditIdDataTypeId = "meta:type:Int64",
            AuditIdDefaultExpressionSql = "CONVERT(bigint, SESSION_CONTEXT(N'MetaPipeline.AuditId'))",
            HashKeyColumnName = "HashKey",
            HashKeyDataTypeId = "meta:type:Binary",
            HashKeyLength = "32",
            LoadTimestampColumnName = "LoadTimestamp",
            LoadTimestampDataTypeId = "meta:type:DateTime2",
            LoadTimestampDefaultExpressionSql = "CONVERT(datetime2(7), SESSION_CONTEXT(N'MetaPipeline.TaskStartedAtUtc'))",
            LoadTimestampPrecision = "7",
            PrimaryKeyNamePattern = "PK_{TableName}",
            RecordSourceColumnName = "RecordSource",
            RecordSourceDataTypeId = "meta:type:String",
            RecordSourceLength = "256",
            SchemaName = "dbo",
            TableNamePattern = "REF_{Name}"
        });

        model.BusinessReferenceSatelliteImplementations.Add(new()
        {
            Id = "default-business-reference-satellite",
            AuditIdColumnName = "AuditId",
            AuditIdDataTypeId = "meta:type:Int64",
            AuditIdDefaultExpressionSql = "CONVERT(bigint, SESSION_CONTEXT(N'MetaPipeline.AuditId'))",
            HashDiffColumnName = "HashDiff",
            HashDiffDataTypeId = "meta:type:Binary",
            HashDiffLength = "32",
            LoadTimestampColumnName = "LoadTimestamp",
            LoadTimestampDataTypeId = "meta:type:DateTime2",
            LoadTimestampDefaultExpressionSql = "CONVERT(datetime2(7), SESSION_CONTEXT(N'MetaPipeline.TaskStartedAtUtc'))",
            LoadTimestampPrecision = "7",
            ParentForeignKeyNamePattern = "FK_{TableName}_{ParentTableName}",
            ParentHashKeyColumnName = "ReferenceHashKey",
            ParentHashKeyDataTypeId = "meta:type:Binary",
            ParentHashKeyLength = "32",
            PrimaryKeyNamePattern = "PK_{TableName}",
            RecordSourceColumnName = "RecordSource",
            RecordSourceDataTypeId = "meta:type:String",
            RecordSourceLength = "256",
            SchemaName = "dbo",
            TableNamePattern = "RSAT_{ParentName}_{Name}"
        });

        model.BusinessSameAsLinkImplementations.Add(new()
        {
            Id = "default-business-same-as-link",
            AuditIdColumnName = "AuditId",
            AuditIdDataTypeId = "meta:type:Int64",
            AuditIdDefaultExpressionSql = "CONVERT(bigint, SESSION_CONTEXT(N'MetaPipeline.AuditId'))",
            EquivalentHashKeyColumnName = "EquivalentHashKey",
            EquivalentHubForeignKeyNamePattern = "FK_{TableName}_{TargetTableName}_{SourceColumnName}",
            HashKeyColumnName = "HashKey",
            HashKeyDataTypeId = "meta:type:Binary",
            HashKeyLength = "32",
            LoadTimestampColumnName = "LoadTimestamp",
            LoadTimestampDataTypeId = "meta:type:DateTime2",
            LoadTimestampDefaultExpressionSql = "CONVERT(datetime2(7), SESSION_CONTEXT(N'MetaPipeline.TaskStartedAtUtc'))",
            LoadTimestampPrecision = "7",
            PrimaryHashKeyColumnName = "PrimaryHashKey",
            PrimaryHubForeignKeyNamePattern = "FK_{TableName}_{TargetTableName}_{SourceColumnName}",
            PrimaryKeyNamePattern = "PK_{TableName}",
            RecordSourceColumnName = "RecordSource",
            RecordSourceDataTypeId = "meta:type:String",
            RecordSourceLength = "256",
            SchemaName = "dbo",
            TableNamePattern = "BSAL_{Name}"
        });

        model.BusinessSameAsLinkSatelliteImplementations.Add(new()
        {
            Id = "default-business-same-as-link-satellite",
            AuditIdColumnName = "AuditId",
            AuditIdDataTypeId = "meta:type:Int64",
            AuditIdDefaultExpressionSql = "CONVERT(bigint, SESSION_CONTEXT(N'MetaPipeline.AuditId'))",
            HashDiffColumnName = "HashDiff",
            HashDiffDataTypeId = "meta:type:Binary",
            HashDiffLength = "32",
            LoadTimestampColumnName = "LoadTimestamp",
            LoadTimestampDataTypeId = "meta:type:DateTime2",
            LoadTimestampDefaultExpressionSql = "CONVERT(datetime2(7), SESSION_CONTEXT(N'MetaPipeline.TaskStartedAtUtc'))",
            LoadTimestampPrecision = "7",
            ParentForeignKeyNamePattern = "FK_{TableName}_{ParentTableName}",
            ParentHashKeyColumnName = "LinkHashKey",
            ParentHashKeyDataTypeId = "meta:type:Binary",
            ParentHashKeyLength = "32",
            PrimaryKeyNamePattern = "PK_{TableName}",
            RecordSourceColumnName = "RecordSource",
            RecordSourceDataTypeId = "meta:type:String",
            RecordSourceLength = "256",
            SchemaName = "dbo",
            TableNamePattern = "BSALS_{ParentName}_{Name}"
        });

        model.RawHubImplementations.Add(new()
        {
            Id = "default-raw-hub",
            AuditIdColumnName = "AuditId",
            AuditIdDataTypeId = "meta:type:Int64",
            AuditIdDefaultExpressionSql = "CONVERT(bigint, SESSION_CONTEXT(N'MetaPipeline.AuditId'))",
            HashKeyColumnName = "HashKey",
            HashKeyDataTypeId = "meta:type:Binary",
            HashKeyLength = "32",
            LoadTimestampColumnName = "LoadTimestamp",
            LoadTimestampDataTypeId = "meta:type:DateTime2",
            LoadTimestampDefaultExpressionSql = "CONVERT(datetime2(7), SESSION_CONTEXT(N'MetaPipeline.TaskStartedAtUtc'))",
            LoadTimestampPrecision = "7",
            PrimaryKeyNamePattern = "PK_{TableName}",
            RecordSourceColumnName = "RecordSource",
            RecordSourceDataTypeId = "meta:type:String",
            RecordSourceLength = "256",
            SchemaName = "dbo",
            TableNamePattern = "H_{Name}"
        });

        model.RawHubSatelliteImplementations.Add(new()
        {
            Id = "default-raw-hub-satellite",
            AuditIdColumnName = "AuditId",
            AuditIdDataTypeId = "meta:type:Int64",
            AuditIdDefaultExpressionSql = "CONVERT(bigint, SESSION_CONTEXT(N'MetaPipeline.AuditId'))",
            HashDiffColumnName = "HashDiff",
            HashDiffDataTypeId = "meta:type:Binary",
            HashDiffLength = "32",
            LoadTimestampColumnName = "LoadTimestamp",
            LoadTimestampDataTypeId = "meta:type:DateTime2",
            LoadTimestampDefaultExpressionSql = "CONVERT(datetime2(7), SESSION_CONTEXT(N'MetaPipeline.TaskStartedAtUtc'))",
            LoadTimestampPrecision = "7",
            ParentForeignKeyNamePattern = "FK_{TableName}_{ParentTableName}",
            ParentHashKeyColumnName = "HubHashKey",
            ParentHashKeyDataTypeId = "meta:type:Binary",
            ParentHashKeyLength = "32",
            PrimaryKeyNamePattern = "PK_{TableName}",
            RecordSourceColumnName = "RecordSource",
            RecordSourceDataTypeId = "meta:type:String",
            RecordSourceLength = "256",
            SchemaName = "dbo",
            TableNamePattern = "HS_{ParentName}_{Name}"
        });

        model.RawLinkImplementations.Add(new()
        {
            Id = "default-raw-link",
            AuditIdColumnName = "AuditId",
            AuditIdDataTypeId = "meta:type:Int64",
            AuditIdDefaultExpressionSql = "CONVERT(bigint, SESSION_CONTEXT(N'MetaPipeline.AuditId'))",
            EndHashKeyColumnPattern = "{Role}HashKey",
            HashKeyColumnName = "HashKey",
            HashKeyDataTypeId = "meta:type:Binary",
            HashKeyLength = "32",
            HubForeignKeyNamePattern = "FK_{TableName}_{SourceColumnName}",
            LoadTimestampColumnName = "LoadTimestamp",
            LoadTimestampDataTypeId = "meta:type:DateTime2",
            LoadTimestampDefaultExpressionSql = "CONVERT(datetime2(7), SESSION_CONTEXT(N'MetaPipeline.TaskStartedAtUtc'))",
            LoadTimestampPrecision = "7",
            PrimaryKeyNamePattern = "PK_{TableName}",
            RecordSourceColumnName = "RecordSource",
            RecordSourceDataTypeId = "meta:type:String",
            RecordSourceLength = "256",
            SchemaName = "dbo",
            TableNamePattern = "L_{Name}"
        });

        model.RawLinkSatelliteImplementations.Add(new()
        {
            Id = "default-raw-link-satellite",
            AuditIdColumnName = "AuditId",
            AuditIdDataTypeId = "meta:type:Int64",
            AuditIdDefaultExpressionSql = "CONVERT(bigint, SESSION_CONTEXT(N'MetaPipeline.AuditId'))",
            HashDiffColumnName = "HashDiff",
            HashDiffDataTypeId = "meta:type:Binary",
            HashDiffLength = "32",
            LoadTimestampColumnName = "LoadTimestamp",
            LoadTimestampDataTypeId = "meta:type:DateTime2",
            LoadTimestampDefaultExpressionSql = "CONVERT(datetime2(7), SESSION_CONTEXT(N'MetaPipeline.TaskStartedAtUtc'))",
            LoadTimestampPrecision = "7",
            ParentForeignKeyNamePattern = "FK_{TableName}_{ParentTableName}",
            ParentHashKeyColumnName = "LinkHashKey",
            ParentHashKeyDataTypeId = "meta:type:Binary",
            ParentHashKeyLength = "32",
            PrimaryKeyNamePattern = "PK_{TableName}",
            RecordSourceColumnName = "RecordSource",
            RecordSourceDataTypeId = "meta:type:String",
            RecordSourceLength = "256",
            SchemaName = "dbo",
            TableNamePattern = "LS_{ParentName}_{Name}"
        });

        return model;
    }
}
