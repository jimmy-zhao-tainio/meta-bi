#nullable enable
using System;
using System.Collections.Generic;

namespace MetaTransformBinding;

public sealed partial class Column
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public Rowset Rowset { get; set; } = null!;
}

public sealed partial class ColumnReference
{
    public string Id { get; set; } = null!;
    public string MetaTransformScriptColumnReferenceId { get; set; } = null!;
    public Column Column { get; set; } = null!;
    public TableSource TableSource { get; set; } = null!;
    public TransformBinding TransformBinding { get; set; } = null!;
}

public sealed partial class Delete
{
    public string Id { get; set; } = null!;
    public string MetaTransformScriptDeleteStatementId { get; set; } = null!;
    public ValidationTargetRowsetLink ValidationTargetRowsetLink { get; set; } = null!;
}

public sealed partial class InsertQueryWrite
{
    public string Id { get; set; } = null!;
    public string MetaTransformScriptQueryExpressionId { get; set; } = null!;
    public Write Write { get; set; } = null!;
}

public sealed partial class InsertValuesWrite
{
    public string Id { get; set; } = null!;
    public string MetaTransformScriptRowValueId { get; set; } = null!;
    public Write Write { get; set; } = null!;
}

public sealed partial class MergeDelete
{
    public string Id { get; set; } = null!;
    public string MetaTransformScriptMergeDeleteActionId { get; set; } = null!;
    public ValidationTargetRowsetLink ValidationTargetRowsetLink { get; set; } = null!;
}

public sealed partial class MergeInsertWrite
{
    public string Id { get; set; } = null!;
    public string MetaTransformScriptMergeInsertActionId { get; set; } = null!;
    public Write Write { get; set; } = null!;
}

public sealed partial class MergeUpdateWrite
{
    public string Id { get; set; } = null!;
    public string MetaTransformScriptMergeUpdateActionId { get; set; } = null!;
    public Write Write { get; set; } = null!;
}

public sealed partial class OutputRowset
{
    public string Id { get; set; } = null!;
    public Rowset Rowset { get; set; } = null!;
    public TransformBinding TransformBinding { get; set; } = null!;
}

public sealed partial class Rowset
{
    public string Id { get; set; } = null!;
    public string DerivationKind { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? SqlIdentifier { get; set; }
    public TransformBinding TransformBinding { get; set; } = null!;
}

public sealed partial class SourceTarget
{
    public string Id { get; set; } = null!;
    public string? InputRole { get; set; }
    public string Ordinal { get; set; } = null!;
    public Rowset Source { get; set; } = null!;
    public Rowset Target { get; set; } = null!;
}

public sealed partial class StoredProcedureOperationBinding
{
    public string Id { get; set; } = null!;
    public string MetaTransformScriptStoredProcedureContractOperationId { get; set; } = null!;
    public Rowset Rowset { get; set; } = null!;
    public TransformBinding TransformBinding { get; set; } = null!;
}

public sealed partial class TableSource
{
    public string Id { get; set; } = null!;
    public string ExposedName { get; set; } = null!;
    public string MetaTransformScriptTableReferenceId { get; set; } = null!;
    public Rowset Rowset { get; set; } = null!;
    public TransformBinding TransformBinding { get; set; } = null!;
}

public sealed partial class TargetColumnReference
{
    public string Id { get; set; } = null!;
    public string MetaSchemaFieldId { get; set; } = null!;
    public string MetaTransformScriptColumnReferenceId { get; set; } = null!;
    public Column Column { get; set; } = null!;
    public TransformBindingTarget TransformBindingTarget { get; set; } = null!;
}

public sealed partial class TransformBinding
{
    public string Id { get; set; } = null!;
    public string MetaTransformScriptTransformScriptId { get; set; } = null!;
    public string? TransformScriptName { get; set; }
}

public sealed partial class TransformBindingTarget
{
    public string Id { get; set; } = null!;
    public string SqlIdentifier { get; set; } = null!;
    public TransformBinding TransformBinding { get; set; } = null!;
}

public sealed partial class Truncate
{
    public string Id { get; set; } = null!;
    public string MetaTransformScriptTruncateStatementId { get; set; } = null!;
    public ValidationTargetRowsetLink ValidationTargetRowsetLink { get; set; } = null!;
}

public sealed partial class UpdateWrite
{
    public string Id { get; set; } = null!;
    public string MetaTransformScriptSetClauseId { get; set; } = null!;
    public Write Write { get; set; } = null!;
}

public sealed partial class Validation
{
    public string Id { get; set; } = null!;
    public TransformBinding TransformBinding { get; set; } = null!;
}

public sealed partial class ValidationSourceColumnLink
{
    public string Id { get; set; } = null!;
    public string MetaSchemaFieldId { get; set; } = null!;
    public Column Column { get; set; } = null!;
    public ValidationSourceRowsetLink ValidationSourceRowsetLink { get; set; } = null!;
}

public sealed partial class ValidationSourceRowsetLink
{
    public string Id { get; set; } = null!;
    public string MetaSchemaTableId { get; set; } = null!;
    public string ResolvedSqlIdentifier { get; set; } = null!;
    public Rowset Rowset { get; set; } = null!;
    public Validation Validation { get; set; } = null!;
}

public sealed partial class ValidationStoredProcedureOperationLink
{
    public string Id { get; set; } = null!;
    public string MetaSchemaTableId { get; set; } = null!;
    public string ResolvedSqlIdentifier { get; set; } = null!;
    public StoredProcedureOperationBinding StoredProcedureOperationBinding { get; set; } = null!;
    public Validation Validation { get; set; } = null!;
}

public sealed partial class ValidationTargetColumnLink
{
    public string Id { get; set; } = null!;
    public string MetaSchemaFieldId { get; set; } = null!;
    public Column Column { get; set; } = null!;
    public ValidationTargetRowsetLink ValidationTargetRowsetLink { get; set; } = null!;
}

public sealed partial class ValidationTargetColumnTypeExact
{
    public string Id { get; set; } = null!;
    public string SourceMetaDataTypeId { get; set; } = null!;
    public string TargetMetaDataTypeId { get; set; } = null!;
    public ValidationTargetColumnLink ValidationTargetColumnLink { get; set; } = null!;
}

public sealed partial class ValidationTargetIgnoredColumn
{
    public string Id { get; set; } = null!;
    public string MetaSchemaFieldId { get; set; } = null!;
    public ValidationTargetRowsetLink ValidationTargetRowsetLink { get; set; } = null!;
}

public sealed partial class ValidationTargetRowsetLink
{
    public string Id { get; set; } = null!;
    public string MetaSchemaTableId { get; set; } = null!;
    public string ResolvedSqlIdentifier { get; set; } = null!;
    public Rowset Rowset { get; set; } = null!;
    public TransformBindingTarget TransformBindingTarget { get; set; } = null!;
    public Validation Validation { get; set; } = null!;
}

public sealed partial class Write
{
    public string Id { get; set; } = null!;
    public ValidationTargetRowsetLink ValidationTargetRowsetLink { get; set; } = null!;
}

public sealed partial class WriteValue
{
    public string Id { get; set; } = null!;
    public ValidationTargetColumnLink ValidationTargetColumnLink { get; set; } = null!;
    public Write Write { get; set; } = null!;
}

public sealed partial class WriteValueScalarExpression
{
    public string Id { get; set; } = null!;
    public string MetaTransformScriptScalarExpressionId { get; set; } = null!;
    public WriteValue WriteValue { get; set; } = null!;
}

public sealed partial class MetaTransformBindingModel
{
    public static MetaTransformBindingModel CreateEmpty() => new();

    public List<Column> ColumnList { get; set; } = new();
    public RecordCollection<Column> Columns => new(this, static model => model.ColumnList, static record => record.Id);

    public List<ColumnReference> ColumnReferenceList { get; set; } = new();
    public RecordCollection<ColumnReference> ColumnReferences => new(this, static model => model.ColumnReferenceList, static record => record.Id);

    public List<Delete> DeleteList { get; set; } = new();
    public RecordCollection<Delete> Deletes => new(this, static model => model.DeleteList, static record => record.Id);

    public List<InsertQueryWrite> InsertQueryWriteList { get; set; } = new();
    public RecordCollection<InsertQueryWrite> InsertQueryWrites => new(this, static model => model.InsertQueryWriteList, static record => record.Id);

    public List<InsertValuesWrite> InsertValuesWriteList { get; set; } = new();
    public RecordCollection<InsertValuesWrite> InsertValuesWrites => new(this, static model => model.InsertValuesWriteList, static record => record.Id);

    public List<MergeDelete> MergeDeleteList { get; set; } = new();
    public RecordCollection<MergeDelete> MergeDeletes => new(this, static model => model.MergeDeleteList, static record => record.Id);

    public List<MergeInsertWrite> MergeInsertWriteList { get; set; } = new();
    public RecordCollection<MergeInsertWrite> MergeInsertWrites => new(this, static model => model.MergeInsertWriteList, static record => record.Id);

    public List<MergeUpdateWrite> MergeUpdateWriteList { get; set; } = new();
    public RecordCollection<MergeUpdateWrite> MergeUpdateWrites => new(this, static model => model.MergeUpdateWriteList, static record => record.Id);

    public List<OutputRowset> OutputRowsetList { get; set; } = new();
    public RecordCollection<OutputRowset> OutputRowsets => new(this, static model => model.OutputRowsetList, static record => record.Id);

    public List<Rowset> RowsetList { get; set; } = new();
    public RecordCollection<Rowset> Rowsets => new(this, static model => model.RowsetList, static record => record.Id);

    public List<SourceTarget> SourceTargetList { get; set; } = new();
    public RecordCollection<SourceTarget> SourceTargets => new(this, static model => model.SourceTargetList, static record => record.Id);

    public List<StoredProcedureOperationBinding> StoredProcedureOperationBindingList { get; set; } = new();
    public RecordCollection<StoredProcedureOperationBinding> StoredProcedureOperationBindings => new(this, static model => model.StoredProcedureOperationBindingList, static record => record.Id);

    public List<TableSource> TableSourceList { get; set; } = new();
    public RecordCollection<TableSource> TableSources => new(this, static model => model.TableSourceList, static record => record.Id);

    public List<TargetColumnReference> TargetColumnReferenceList { get; set; } = new();
    public RecordCollection<TargetColumnReference> TargetColumnReferences => new(this, static model => model.TargetColumnReferenceList, static record => record.Id);

    public List<TransformBinding> TransformBindingList { get; set; } = new();
    public RecordCollection<TransformBinding> TransformBindings => new(this, static model => model.TransformBindingList, static record => record.Id);

    public List<TransformBindingTarget> TransformBindingTargetList { get; set; } = new();
    public RecordCollection<TransformBindingTarget> TransformBindingTargets => new(this, static model => model.TransformBindingTargetList, static record => record.Id);

    public List<Truncate> TruncateList { get; set; } = new();
    public RecordCollection<Truncate> Truncates => new(this, static model => model.TruncateList, static record => record.Id);

    public List<UpdateWrite> UpdateWriteList { get; set; } = new();
    public RecordCollection<UpdateWrite> UpdateWrites => new(this, static model => model.UpdateWriteList, static record => record.Id);

    public List<Validation> ValidationList { get; set; } = new();
    public RecordCollection<Validation> Validations => new(this, static model => model.ValidationList, static record => record.Id);

    public List<ValidationSourceColumnLink> ValidationSourceColumnLinkList { get; set; } = new();
    public RecordCollection<ValidationSourceColumnLink> ValidationSourceColumnLinks => new(this, static model => model.ValidationSourceColumnLinkList, static record => record.Id);

    public List<ValidationSourceRowsetLink> ValidationSourceRowsetLinkList { get; set; } = new();
    public RecordCollection<ValidationSourceRowsetLink> ValidationSourceRowsetLinks => new(this, static model => model.ValidationSourceRowsetLinkList, static record => record.Id);

    public List<ValidationStoredProcedureOperationLink> ValidationStoredProcedureOperationLinkList { get; set; } = new();
    public RecordCollection<ValidationStoredProcedureOperationLink> ValidationStoredProcedureOperationLinks => new(this, static model => model.ValidationStoredProcedureOperationLinkList, static record => record.Id);

    public List<ValidationTargetColumnLink> ValidationTargetColumnLinkList { get; set; } = new();
    public RecordCollection<ValidationTargetColumnLink> ValidationTargetColumnLinks => new(this, static model => model.ValidationTargetColumnLinkList, static record => record.Id);

    public List<ValidationTargetColumnTypeExact> ValidationTargetColumnTypeExactList { get; set; } = new();
    public RecordCollection<ValidationTargetColumnTypeExact> ValidationTargetColumnTypeExacts => new(this, static model => model.ValidationTargetColumnTypeExactList, static record => record.Id);

    public List<ValidationTargetIgnoredColumn> ValidationTargetIgnoredColumnList { get; set; } = new();
    public RecordCollection<ValidationTargetIgnoredColumn> ValidationTargetIgnoredColumns => new(this, static model => model.ValidationTargetIgnoredColumnList, static record => record.Id);

    public List<ValidationTargetRowsetLink> ValidationTargetRowsetLinkList { get; set; } = new();
    public RecordCollection<ValidationTargetRowsetLink> ValidationTargetRowsetLinks => new(this, static model => model.ValidationTargetRowsetLinkList, static record => record.Id);

    public List<Write> WriteList { get; set; } = new();
    public RecordCollection<Write> Writes => new(this, static model => model.WriteList, static record => record.Id);

    public List<WriteValue> WriteValueList { get; set; } = new();
    public RecordCollection<WriteValue> WriteValues => new(this, static model => model.WriteValueList, static record => record.Id);

    public List<WriteValueScalarExpression> WriteValueScalarExpressionList { get; set; } = new();
    public RecordCollection<WriteValueScalarExpression> WriteValueScalarExpressions => new(this, static model => model.WriteValueScalarExpressionList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaTransformBindingModel model,
        global::System.Func<MetaTransformBindingModel, List<T>> getRecords,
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

public static partial class MetaTransformBindingInstance
{
    public static MetaTransformBindingModel Create()
    {
        var model = MetaTransformBindingModel.CreateEmpty();

        return model;
    }
}
