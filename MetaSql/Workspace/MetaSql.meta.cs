#nullable enable
using System;
using System.Collections.Generic;

namespace MetaSql;

public sealed partial class Database
{
    public string Id { get; set; } = null!;
    public string? Collation { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class ForeignKey
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Table SourceTable { get; set; } = null!;
    public Table TargetTable { get; set; } = null!;
}

public sealed partial class ForeignKeyColumn
{
    public string Id { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public ForeignKey ForeignKey { get; set; } = null!;
    public TableColumn SourceColumn { get; set; } = null!;
    public TableColumn TargetColumn { get; set; } = null!;
}

public sealed partial class Function
{
    public string Id { get; set; } = null!;
    public string DefinitionSql { get; set; } = null!;
    public string? DeployOrdinal { get; set; }
    public string FunctionKind { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Schema Schema { get; set; } = null!;
}

public sealed partial class Index
{
    public string Id { get; set; } = null!;
    public string? FilterSql { get; set; }
    public string? IsClustered { get; set; }
    public string? IsUnique { get; set; }
    public string Name { get; set; } = null!;
    public Table Table { get; set; } = null!;
}

public sealed partial class IndexColumn
{
    public string Id { get; set; } = null!;
    public string? IsDescending { get; set; }
    public string? IsIncluded { get; set; }
    public string Ordinal { get; set; } = null!;
    public Index Index { get; set; } = null!;
    public TableColumn TableColumn { get; set; } = null!;
}

public sealed partial class PrimaryKey
{
    public string Id { get; set; } = null!;
    public string? IsClustered { get; set; }
    public string Name { get; set; } = null!;
    public Table Table { get; set; } = null!;
}

public sealed partial class PrimaryKeyColumn
{
    public string Id { get; set; } = null!;
    public string? IsDescending { get; set; }
    public string Ordinal { get; set; } = null!;
    public PrimaryKey PrimaryKey { get; set; } = null!;
    public TableColumn TableColumn { get; set; } = null!;
}

public sealed partial class Schema
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Database Database { get; set; } = null!;
}

public sealed partial class StoredProcedure
{
    public string Id { get; set; } = null!;
    public string DefinitionSql { get; set; } = null!;
    public string? DeployOrdinal { get; set; }
    public string Name { get; set; } = null!;
    public Schema Schema { get; set; } = null!;
}

public sealed partial class Table
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Schema Schema { get; set; } = null!;
}

public sealed partial class TableColumn
{
    public string Id { get; set; } = null!;
    public string? DefaultExpressionSql { get; set; }
    public string? ExpressionSql { get; set; }
    public string? IdentityIncrement { get; set; }
    public string? IdentitySeed { get; set; }
    public string? IsIdentity { get; set; }
    public string? IsNullable { get; set; }
    public string MetaDataTypeId { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Ordinal { get; set; }
    public Table Table { get; set; } = null!;
}

public sealed partial class TableColumnDataTypeDetail
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Value { get; set; } = null!;
    public TableColumn TableColumn { get; set; } = null!;
}

public sealed partial class View
{
    public string Id { get; set; } = null!;
    public string DefinitionSql { get; set; } = null!;
    public string? DeployOrdinal { get; set; }
    public string Name { get; set; } = null!;
    public Schema Schema { get; set; } = null!;
}

public sealed partial class MetaSqlModel
{
    public static MetaSqlModel CreateEmpty() => new();

    public List<Database> DatabaseList { get; set; } = new();
    public RecordCollection<Database> Databases => new(this, static model => model.DatabaseList, static record => record.Id);

    public List<ForeignKey> ForeignKeyList { get; set; } = new();
    public RecordCollection<ForeignKey> ForeignKeys => new(this, static model => model.ForeignKeyList, static record => record.Id);

    public List<ForeignKeyColumn> ForeignKeyColumnList { get; set; } = new();
    public RecordCollection<ForeignKeyColumn> ForeignKeyColumns => new(this, static model => model.ForeignKeyColumnList, static record => record.Id);

    public List<Function> FunctionList { get; set; } = new();
    public RecordCollection<Function> Functions => new(this, static model => model.FunctionList, static record => record.Id);

    public List<Index> IndexList { get; set; } = new();
    public RecordCollection<Index> Indexs => new(this, static model => model.IndexList, static record => record.Id);

    public List<IndexColumn> IndexColumnList { get; set; } = new();
    public RecordCollection<IndexColumn> IndexColumns => new(this, static model => model.IndexColumnList, static record => record.Id);

    public List<PrimaryKey> PrimaryKeyList { get; set; } = new();
    public RecordCollection<PrimaryKey> PrimaryKeys => new(this, static model => model.PrimaryKeyList, static record => record.Id);

    public List<PrimaryKeyColumn> PrimaryKeyColumnList { get; set; } = new();
    public RecordCollection<PrimaryKeyColumn> PrimaryKeyColumns => new(this, static model => model.PrimaryKeyColumnList, static record => record.Id);

    public List<Schema> SchemaList { get; set; } = new();
    public RecordCollection<Schema> Schemas => new(this, static model => model.SchemaList, static record => record.Id);

    public List<StoredProcedure> StoredProcedureList { get; set; } = new();
    public RecordCollection<StoredProcedure> StoredProcedures => new(this, static model => model.StoredProcedureList, static record => record.Id);

    public List<Table> TableList { get; set; } = new();
    public RecordCollection<Table> Tables => new(this, static model => model.TableList, static record => record.Id);

    public List<TableColumn> TableColumnList { get; set; } = new();
    public RecordCollection<TableColumn> TableColumns => new(this, static model => model.TableColumnList, static record => record.Id);

    public List<TableColumnDataTypeDetail> TableColumnDataTypeDetailList { get; set; } = new();
    public RecordCollection<TableColumnDataTypeDetail> TableColumnDataTypeDetails => new(this, static model => model.TableColumnDataTypeDetailList, static record => record.Id);

    public List<View> ViewList { get; set; } = new();
    public RecordCollection<View> Views => new(this, static model => model.ViewList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaSqlModel model,
        global::System.Func<MetaSqlModel, List<T>> getRecords,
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

public static partial class MetaSqlInstance
{
    public static MetaSqlModel Create()
    {
        var model = MetaSqlModel.CreateEmpty();

        return model;
    }
}
