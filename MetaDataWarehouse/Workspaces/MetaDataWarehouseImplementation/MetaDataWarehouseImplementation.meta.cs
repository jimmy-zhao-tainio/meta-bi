#nullable enable
using System;
using System.Collections.Generic;

namespace MetaDataWarehouseImplementation;

public sealed partial class AccumulatingSnapshotFactTableImplementation
{
    public string Id { get; set; } = null!;
    public string MilestoneDateColumnPattern { get; set; } = null!;
    public string MilestoneDateDataTypeId { get; set; } = null!;
}

public sealed partial class AggregateFactTableImplementation
{
    public string Id { get; set; } = null!;
    public string SchemaName { get; set; } = null!;
    public string? SourceFactForeignKeyNamePattern { get; set; }
    public string TableNamePattern { get; set; } = null!;
}

public sealed partial class BridgeTableImplementation
{
    public string Id { get; set; } = null!;
    public string ParticipantForeignKeyNamePattern { get; set; } = null!;
    public string ParticipantKeyColumnPattern { get; set; } = null!;
    public string PrimaryKeyNamePattern { get; set; } = null!;
    public string SchemaName { get; set; } = null!;
    public string TableNamePattern { get; set; } = null!;
    public string? WeightColumnName { get; set; }
    public string? WeightDataTypeId { get; set; }
}

public sealed partial class DimensionTableImplementation
{
    public string Id { get; set; } = null!;
    public string AttributeColumnPattern { get; set; } = null!;
    public string BusinessKeyColumnPattern { get; set; } = null!;
    public string PrimaryKeyNamePattern { get; set; } = null!;
    public string SchemaName { get; set; } = null!;
    public string SurrogateKeyColumnName { get; set; } = null!;
    public string SurrogateKeyDataTypeId { get; set; } = null!;
    public string TableNamePattern { get; set; } = null!;
}

public sealed partial class FactTableImplementation
{
    public string Id { get; set; } = null!;
    public string DegenerateDimensionColumnPattern { get; set; } = null!;
    public string DimensionForeignKeyNamePattern { get; set; } = null!;
    public string DimensionKeyColumnPattern { get; set; } = null!;
    public string MeasureColumnPattern { get; set; } = null!;
    public string? PrimaryKeyNamePattern { get; set; }
    public string SchemaName { get; set; } = null!;
    public string TableNamePattern { get; set; } = null!;
}

public sealed partial class IndexImplementation
{
    public string Id { get; set; } = null!;
    public string AppliesToBridgeTables { get; set; } = null!;
    public string AppliesToDimensionTables { get; set; } = null!;
    public string AppliesToFactTables { get; set; } = null!;
    public string ColumnNamePattern { get; set; } = null!;
    public string? FilterSql { get; set; }
    public string? IsClustered { get; set; }
    public string? IsUnique { get; set; }
    public string NamePattern { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
}

public sealed partial class PeriodicSnapshotFactTableImplementation
{
    public string Id { get; set; } = null!;
    public string PeriodDataTypeId { get; set; } = null!;
    public string? PeriodEndColumnName { get; set; }
    public string PeriodStartColumnName { get; set; } = null!;
}

public sealed partial class PlatformColumnImplementation
{
    public string Id { get; set; } = null!;
    public string AppliesToBridgeTables { get; set; } = null!;
    public string AppliesToDimensionTables { get; set; } = null!;
    public string AppliesToFactTables { get; set; } = null!;
    public string ColumnName { get; set; } = null!;
    public string DataTypeId { get; set; } = null!;
    public string? DefaultExpressionSql { get; set; }
    public string? IsNullable { get; set; }
    public string? Length { get; set; }
    public string Ordinal { get; set; } = null!;
    public string? Precision { get; set; }
    public string? Scale { get; set; }
}

public sealed partial class SlowlyChangingDimensionTableImplementation
{
    public string Id { get; set; } = null!;
    public string CurrentFlagColumnName { get; set; } = null!;
    public string CurrentFlagDataTypeId { get; set; } = null!;
    public string EffectiveFromColumnName { get; set; } = null!;
    public string EffectiveFromDataTypeId { get; set; } = null!;
    public string EffectiveToColumnName { get; set; } = null!;
    public string EffectiveToDataTypeId { get; set; } = null!;
    public string? HashDiffColumnName { get; set; }
    public string? HashDiffDataTypeId { get; set; }
}

public sealed partial class MetaDataWarehouseImplementationModel
{
    public static MetaDataWarehouseImplementationModel CreateEmpty() => new();

    public List<AccumulatingSnapshotFactTableImplementation> AccumulatingSnapshotFactTableImplementationList { get; set; } = new();
    public RecordCollection<AccumulatingSnapshotFactTableImplementation> AccumulatingSnapshotFactTableImplementations => new(this, static model => model.AccumulatingSnapshotFactTableImplementationList, static record => record.Id);

    public List<AggregateFactTableImplementation> AggregateFactTableImplementationList { get; set; } = new();
    public RecordCollection<AggregateFactTableImplementation> AggregateFactTableImplementations => new(this, static model => model.AggregateFactTableImplementationList, static record => record.Id);

    public List<BridgeTableImplementation> BridgeTableImplementationList { get; set; } = new();
    public RecordCollection<BridgeTableImplementation> BridgeTableImplementations => new(this, static model => model.BridgeTableImplementationList, static record => record.Id);

    public List<DimensionTableImplementation> DimensionTableImplementationList { get; set; } = new();
    public RecordCollection<DimensionTableImplementation> DimensionTableImplementations => new(this, static model => model.DimensionTableImplementationList, static record => record.Id);

    public List<FactTableImplementation> FactTableImplementationList { get; set; } = new();
    public RecordCollection<FactTableImplementation> FactTableImplementations => new(this, static model => model.FactTableImplementationList, static record => record.Id);

    public List<IndexImplementation> IndexImplementationList { get; set; } = new();
    public RecordCollection<IndexImplementation> IndexImplementations => new(this, static model => model.IndexImplementationList, static record => record.Id);

    public List<PeriodicSnapshotFactTableImplementation> PeriodicSnapshotFactTableImplementationList { get; set; } = new();
    public RecordCollection<PeriodicSnapshotFactTableImplementation> PeriodicSnapshotFactTableImplementations => new(this, static model => model.PeriodicSnapshotFactTableImplementationList, static record => record.Id);

    public List<PlatformColumnImplementation> PlatformColumnImplementationList { get; set; } = new();
    public RecordCollection<PlatformColumnImplementation> PlatformColumnImplementations => new(this, static model => model.PlatformColumnImplementationList, static record => record.Id);

    public List<SlowlyChangingDimensionTableImplementation> SlowlyChangingDimensionTableImplementationList { get; set; } = new();
    public RecordCollection<SlowlyChangingDimensionTableImplementation> SlowlyChangingDimensionTableImplementations => new(this, static model => model.SlowlyChangingDimensionTableImplementationList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaDataWarehouseImplementationModel model,
        global::System.Func<MetaDataWarehouseImplementationModel, List<T>> getRecords,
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

public static partial class MetaDataWarehouseImplementationInstance
{
    public static MetaDataWarehouseImplementationModel Create()
    {
        var model = MetaDataWarehouseImplementationModel.CreateEmpty();

        model.AccumulatingSnapshotFactTableImplementations.Add(new()
        {
            Id = "default-accumulating-snapshot-fact",
            MilestoneDateColumnPattern = "{DateRoleName}Date",
            MilestoneDateDataTypeId = "meta:type:Date"
        });

        model.AggregateFactTableImplementations.Add(new()
        {
            Id = "default-aggregate-fact-table",
            SchemaName = "dw",
            SourceFactForeignKeyNamePattern = "FK_{TableName}_{SourceFactName}",
            TableNamePattern = "Agg_{Name}"
        });

        model.BridgeTableImplementations.Add(new()
        {
            Id = "default-bridge-table",
            ParticipantForeignKeyNamePattern = "FK_{TableName}_{RoleName}",
            ParticipantKeyColumnPattern = "{RoleName}Key",
            PrimaryKeyNamePattern = "PK_{TableName}",
            SchemaName = "dw",
            TableNamePattern = "Bridge_{Name}",
            WeightColumnName = "Weight",
            WeightDataTypeId = "meta:type:Decimal"
        });

        model.DimensionTableImplementations.Add(new()
        {
            Id = "default-dimension-table",
            AttributeColumnPattern = "{Name}",
            BusinessKeyColumnPattern = "{PartName}",
            PrimaryKeyNamePattern = "PK_{TableName}",
            SchemaName = "dw",
            SurrogateKeyColumnName = "{Name}Key",
            SurrogateKeyDataTypeId = "meta:type:Int64",
            TableNamePattern = "Dim_{Name}"
        });

        model.FactTableImplementations.Add(new()
        {
            Id = "default-fact-table",
            DegenerateDimensionColumnPattern = "{Name}",
            DimensionForeignKeyNamePattern = "FK_{TableName}_{RoleName}",
            DimensionKeyColumnPattern = "{RoleName}Key",
            MeasureColumnPattern = "{Name}",
            PrimaryKeyNamePattern = "PK_{TableName}",
            SchemaName = "dw",
            TableNamePattern = "Fact_{Name}"
        });

        model.IndexImplementations.Add(new()
        {
            Id = "default-dimension-business-key-index",
            AppliesToBridgeTables = "false",
            AppliesToDimensionTables = "true",
            AppliesToFactTables = "false",
            ColumnNamePattern = "{ColumnName}",
            IsClustered = "false",
            IsUnique = "false",
            NamePattern = "IX_{TableName}_{ColumnName}",
            Ordinal = "10"
        });

        model.IndexImplementations.Add(new()
        {
            Id = "default-fact-date-index",
            AppliesToBridgeTables = "false",
            AppliesToDimensionTables = "false",
            AppliesToFactTables = "true",
            ColumnNamePattern = "{ColumnName}",
            IsClustered = "false",
            IsUnique = "false",
            NamePattern = "IX_{TableName}_{ColumnName}",
            Ordinal = "20"
        });

        model.PeriodicSnapshotFactTableImplementations.Add(new()
        {
            Id = "default-periodic-snapshot-fact",
            PeriodDataTypeId = "meta:type:Date",
            PeriodEndColumnName = "PeriodEndDate",
            PeriodStartColumnName = "PeriodStartDate"
        });

        model.PlatformColumnImplementations.Add(new()
        {
            Id = "platform-audit-id",
            AppliesToBridgeTables = "true",
            AppliesToDimensionTables = "true",
            AppliesToFactTables = "true",
            ColumnName = "AuditId",
            DataTypeId = "meta:type:Int64",
            DefaultExpressionSql = "CONVERT(bigint, SESSION_CONTEXT(N'MetaPipeline.AuditId'))",
            IsNullable = "false",
            Ordinal = "9000"
        });

        model.PlatformColumnImplementations.Add(new()
        {
            Id = "platform-insert-datetime2",
            AppliesToBridgeTables = "true",
            AppliesToDimensionTables = "true",
            AppliesToFactTables = "true",
            ColumnName = "InsertDateTime2",
            DataTypeId = "meta:type:DateTime2",
            DefaultExpressionSql = "CONVERT(datetime2(7), SESSION_CONTEXT(N'MetaPipeline.TaskStartedAtUtc'))",
            IsNullable = "false",
            Ordinal = "9010",
            Precision = "7"
        });

        model.SlowlyChangingDimensionTableImplementations.Add(new()
        {
            Id = "default-slowly-changing-dimension",
            CurrentFlagColumnName = "IsCurrent",
            CurrentFlagDataTypeId = "meta:type:Boolean",
            EffectiveFromColumnName = "EffectiveFromDateTime2",
            EffectiveFromDataTypeId = "meta:type:DateTime2",
            EffectiveToColumnName = "EffectiveToDateTime2",
            EffectiveToDataTypeId = "meta:type:DateTime2",
            HashDiffColumnName = "HashDiff",
            HashDiffDataTypeId = "meta:type:Binary"
        });

        return model;
    }
}
