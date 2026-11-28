#nullable enable
using System;
using System.Collections.Generic;

namespace MetaSqlDeployManifest;

public sealed partial class AddForeignKey
{
    public string Id { get; set; } = null!;
    public string SourceForeignKeyId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class AddFunction
{
    public string Id { get; set; } = null!;
    public string SourceFunctionId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class AddIndex
{
    public string Id { get; set; } = null!;
    public string SourceIndexId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class AddPrimaryKey
{
    public string Id { get; set; } = null!;
    public string SourcePrimaryKeyId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class AddSchema
{
    public string Id { get; set; } = null!;
    public string SourceSchemaId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class AddStoredProcedure
{
    public string Id { get; set; } = null!;
    public string SourceStoredProcedureId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class AddTable
{
    public string Id { get; set; } = null!;
    public string SourceTableId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class AddTableColumn
{
    public string Id { get; set; } = null!;
    public string SourceTableColumnId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class AddView
{
    public string Id { get; set; } = null!;
    public string SourceViewId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class AlterTableColumn
{
    public string Id { get; set; } = null!;
    public string LiveTableColumnId { get; set; } = null!;
    public string SourceTableColumnId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class BlockForeignKeyDifference
{
    public string Id { get; set; } = null!;
    public string DifferenceSummary { get; set; } = null!;
    public string LiveForeignKeyId { get; set; } = null!;
    public string SourceForeignKeyId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class BlockFunctionDifference
{
    public string Id { get; set; } = null!;
    public string DifferenceSummary { get; set; } = null!;
    public string LiveFunctionId { get; set; } = null!;
    public string SourceFunctionId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class BlockIndexDifference
{
    public string Id { get; set; } = null!;
    public string DifferenceSummary { get; set; } = null!;
    public string LiveIndexId { get; set; } = null!;
    public string SourceIndexId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class BlockPrimaryKeyDifference
{
    public string Id { get; set; } = null!;
    public string DifferenceSummary { get; set; } = null!;
    public string LivePrimaryKeyId { get; set; } = null!;
    public string SourcePrimaryKeyId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class BlockStoredProcedureDifference
{
    public string Id { get; set; } = null!;
    public string DifferenceSummary { get; set; } = null!;
    public string LiveStoredProcedureId { get; set; } = null!;
    public string SourceStoredProcedureId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class BlockTableColumnDifference
{
    public string Id { get; set; } = null!;
    public string DifferenceSummary { get; set; } = null!;
    public string LiveTableColumnId { get; set; } = null!;
    public string SourceTableColumnId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class BlockTableDifference
{
    public string Id { get; set; } = null!;
    public string DifferenceSummary { get; set; } = null!;
    public string LiveTableId { get; set; } = null!;
    public string SourceTableId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class BlockViewDifference
{
    public string Id { get; set; } = null!;
    public string DifferenceSummary { get; set; } = null!;
    public string LiveViewId { get; set; } = null!;
    public string SourceViewId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class DeployManifest
{
    public string Id { get; set; } = null!;
    public string CreatedUtc { get; set; } = null!;
    public string ExpectedLiveDatabasePresence { get; set; } = null!;
    public string LiveInstanceFingerprint { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string SourceInstanceFingerprint { get; set; } = null!;
    public string? TargetDescription { get; set; }
}

public sealed partial class DropForeignKey
{
    public string Id { get; set; } = null!;
    public string LiveForeignKeyId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class DropFunction
{
    public string Id { get; set; } = null!;
    public string LiveFunctionId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class DropIndex
{
    public string Id { get; set; } = null!;
    public string LiveIndexId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class DropPrimaryKey
{
    public string Id { get; set; } = null!;
    public string LivePrimaryKeyId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class DropStoredProcedure
{
    public string Id { get; set; } = null!;
    public string LiveStoredProcedureId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class DropTable
{
    public string Id { get; set; } = null!;
    public string LiveTableId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class DropTableColumn
{
    public string Id { get; set; } = null!;
    public string LiveTableColumnId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class DropView
{
    public string Id { get; set; } = null!;
    public string LiveViewId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class ReplaceForeignKey
{
    public string Id { get; set; } = null!;
    public string LiveForeignKeyId { get; set; } = null!;
    public string SourceForeignKeyId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class ReplaceFunction
{
    public string Id { get; set; } = null!;
    public string LiveFunctionId { get; set; } = null!;
    public string SourceFunctionId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class ReplaceIndex
{
    public string Id { get; set; } = null!;
    public string LiveIndexId { get; set; } = null!;
    public string SourceIndexId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class ReplacePrimaryKey
{
    public string Id { get; set; } = null!;
    public string LivePrimaryKeyId { get; set; } = null!;
    public string SourcePrimaryKeyId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class ReplaceStoredProcedure
{
    public string Id { get; set; } = null!;
    public string LiveStoredProcedureId { get; set; } = null!;
    public string SourceStoredProcedureId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class ReplaceView
{
    public string Id { get; set; } = null!;
    public string LiveViewId { get; set; } = null!;
    public string SourceViewId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class TruncateTableColumnData
{
    public string Id { get; set; } = null!;
    public string LiveTableColumnId { get; set; } = null!;
    public string SourceTableColumnId { get; set; } = null!;
    public DeployManifest DeployManifest { get; set; } = null!;
}

public sealed partial class MetaSqlDeployManifestModel
{
    public static MetaSqlDeployManifestModel CreateEmpty() => new();

    public List<AddForeignKey> AddForeignKeyList { get; set; } = new();
    public RecordCollection<AddForeignKey> AddForeignKeys => new(this, static model => model.AddForeignKeyList, static record => record.Id);

    public List<AddFunction> AddFunctionList { get; set; } = new();
    public RecordCollection<AddFunction> AddFunctions => new(this, static model => model.AddFunctionList, static record => record.Id);

    public List<AddIndex> AddIndexList { get; set; } = new();
    public RecordCollection<AddIndex> AddIndexs => new(this, static model => model.AddIndexList, static record => record.Id);

    public List<AddPrimaryKey> AddPrimaryKeyList { get; set; } = new();
    public RecordCollection<AddPrimaryKey> AddPrimaryKeys => new(this, static model => model.AddPrimaryKeyList, static record => record.Id);

    public List<AddSchema> AddSchemaList { get; set; } = new();
    public RecordCollection<AddSchema> AddSchemas => new(this, static model => model.AddSchemaList, static record => record.Id);

    public List<AddStoredProcedure> AddStoredProcedureList { get; set; } = new();
    public RecordCollection<AddStoredProcedure> AddStoredProcedures => new(this, static model => model.AddStoredProcedureList, static record => record.Id);

    public List<AddTable> AddTableList { get; set; } = new();
    public RecordCollection<AddTable> AddTables => new(this, static model => model.AddTableList, static record => record.Id);

    public List<AddTableColumn> AddTableColumnList { get; set; } = new();
    public RecordCollection<AddTableColumn> AddTableColumns => new(this, static model => model.AddTableColumnList, static record => record.Id);

    public List<AddView> AddViewList { get; set; } = new();
    public RecordCollection<AddView> AddViews => new(this, static model => model.AddViewList, static record => record.Id);

    public List<AlterTableColumn> AlterTableColumnList { get; set; } = new();
    public RecordCollection<AlterTableColumn> AlterTableColumns => new(this, static model => model.AlterTableColumnList, static record => record.Id);

    public List<BlockForeignKeyDifference> BlockForeignKeyDifferenceList { get; set; } = new();
    public RecordCollection<BlockForeignKeyDifference> BlockForeignKeyDifferences => new(this, static model => model.BlockForeignKeyDifferenceList, static record => record.Id);

    public List<BlockFunctionDifference> BlockFunctionDifferenceList { get; set; } = new();
    public RecordCollection<BlockFunctionDifference> BlockFunctionDifferences => new(this, static model => model.BlockFunctionDifferenceList, static record => record.Id);

    public List<BlockIndexDifference> BlockIndexDifferenceList { get; set; } = new();
    public RecordCollection<BlockIndexDifference> BlockIndexDifferences => new(this, static model => model.BlockIndexDifferenceList, static record => record.Id);

    public List<BlockPrimaryKeyDifference> BlockPrimaryKeyDifferenceList { get; set; } = new();
    public RecordCollection<BlockPrimaryKeyDifference> BlockPrimaryKeyDifferences => new(this, static model => model.BlockPrimaryKeyDifferenceList, static record => record.Id);

    public List<BlockStoredProcedureDifference> BlockStoredProcedureDifferenceList { get; set; } = new();
    public RecordCollection<BlockStoredProcedureDifference> BlockStoredProcedureDifferences => new(this, static model => model.BlockStoredProcedureDifferenceList, static record => record.Id);

    public List<BlockTableColumnDifference> BlockTableColumnDifferenceList { get; set; } = new();
    public RecordCollection<BlockTableColumnDifference> BlockTableColumnDifferences => new(this, static model => model.BlockTableColumnDifferenceList, static record => record.Id);

    public List<BlockTableDifference> BlockTableDifferenceList { get; set; } = new();
    public RecordCollection<BlockTableDifference> BlockTableDifferences => new(this, static model => model.BlockTableDifferenceList, static record => record.Id);

    public List<BlockViewDifference> BlockViewDifferenceList { get; set; } = new();
    public RecordCollection<BlockViewDifference> BlockViewDifferences => new(this, static model => model.BlockViewDifferenceList, static record => record.Id);

    public List<DeployManifest> DeployManifestList { get; set; } = new();
    public RecordCollection<DeployManifest> DeployManifests => new(this, static model => model.DeployManifestList, static record => record.Id);

    public List<DropForeignKey> DropForeignKeyList { get; set; } = new();
    public RecordCollection<DropForeignKey> DropForeignKeys => new(this, static model => model.DropForeignKeyList, static record => record.Id);

    public List<DropFunction> DropFunctionList { get; set; } = new();
    public RecordCollection<DropFunction> DropFunctions => new(this, static model => model.DropFunctionList, static record => record.Id);

    public List<DropIndex> DropIndexList { get; set; } = new();
    public RecordCollection<DropIndex> DropIndexs => new(this, static model => model.DropIndexList, static record => record.Id);

    public List<DropPrimaryKey> DropPrimaryKeyList { get; set; } = new();
    public RecordCollection<DropPrimaryKey> DropPrimaryKeys => new(this, static model => model.DropPrimaryKeyList, static record => record.Id);

    public List<DropStoredProcedure> DropStoredProcedureList { get; set; } = new();
    public RecordCollection<DropStoredProcedure> DropStoredProcedures => new(this, static model => model.DropStoredProcedureList, static record => record.Id);

    public List<DropTable> DropTableList { get; set; } = new();
    public RecordCollection<DropTable> DropTables => new(this, static model => model.DropTableList, static record => record.Id);

    public List<DropTableColumn> DropTableColumnList { get; set; } = new();
    public RecordCollection<DropTableColumn> DropTableColumns => new(this, static model => model.DropTableColumnList, static record => record.Id);

    public List<DropView> DropViewList { get; set; } = new();
    public RecordCollection<DropView> DropViews => new(this, static model => model.DropViewList, static record => record.Id);

    public List<ReplaceForeignKey> ReplaceForeignKeyList { get; set; } = new();
    public RecordCollection<ReplaceForeignKey> ReplaceForeignKeys => new(this, static model => model.ReplaceForeignKeyList, static record => record.Id);

    public List<ReplaceFunction> ReplaceFunctionList { get; set; } = new();
    public RecordCollection<ReplaceFunction> ReplaceFunctions => new(this, static model => model.ReplaceFunctionList, static record => record.Id);

    public List<ReplaceIndex> ReplaceIndexList { get; set; } = new();
    public RecordCollection<ReplaceIndex> ReplaceIndexs => new(this, static model => model.ReplaceIndexList, static record => record.Id);

    public List<ReplacePrimaryKey> ReplacePrimaryKeyList { get; set; } = new();
    public RecordCollection<ReplacePrimaryKey> ReplacePrimaryKeys => new(this, static model => model.ReplacePrimaryKeyList, static record => record.Id);

    public List<ReplaceStoredProcedure> ReplaceStoredProcedureList { get; set; } = new();
    public RecordCollection<ReplaceStoredProcedure> ReplaceStoredProcedures => new(this, static model => model.ReplaceStoredProcedureList, static record => record.Id);

    public List<ReplaceView> ReplaceViewList { get; set; } = new();
    public RecordCollection<ReplaceView> ReplaceViews => new(this, static model => model.ReplaceViewList, static record => record.Id);

    public List<TruncateTableColumnData> TruncateTableColumnDataList { get; set; } = new();
    public RecordCollection<TruncateTableColumnData> TruncateTableColumnDatas => new(this, static model => model.TruncateTableColumnDataList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaSqlDeployManifestModel model,
        global::System.Func<MetaSqlDeployManifestModel, List<T>> getRecords,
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

public static partial class MetaSqlDeployManifestInstance
{
    public static MetaSqlDeployManifestModel Create()
    {
        var model = MetaSqlDeployManifestModel.CreateEmpty();

        return model;
    }
}
