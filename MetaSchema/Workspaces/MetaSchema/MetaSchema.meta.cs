#nullable enable
using System;
using System.Collections.Generic;

namespace MetaSchema;

public sealed partial class Field
{
    public string Id { get; set; } = null!;
    public string? IdentityIncrement { get; set; }
    public string? IdentitySeed { get; set; }
    public string? IsIdentity { get; set; }
    public string? IsNullable { get; set; }
    public string MetaDataTypeId { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Ordinal { get; set; }
    public SchemaObject SchemaObject { get; set; } = null!;
}

public sealed partial class FieldDataTypeDetail
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Value { get; set; } = null!;
    public Field Field { get; set; } = null!;
}

public sealed partial class Key
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Table Table { get; set; } = null!;
}

public sealed partial class KeyField
{
    public string Id { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public Field Field { get; set; } = null!;
    public Key Key { get; set; } = null!;
}

public sealed partial class PrimaryKey
{
    public string Id { get; set; } = null!;
    public Key Key { get; set; } = null!;
}

public sealed partial class Schema
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public System System { get; set; } = null!;
}

public sealed partial class ScalarFunction
{
    public string Id { get; set; } = null!;
    public string ReturnMetaDataTypeId { get; set; } = null!;
    public string? ReturnLength { get; set; }
    public string? ReturnPrecision { get; set; }
    public string? ReturnScale { get; set; }
    public SchemaObject SchemaObject { get; set; } = null!;
}

public sealed partial class TableValuedFunction
{
    public string Id { get; set; } = null!;
    public SchemaObject SchemaObject { get; set; } = null!;
}

public sealed partial class SchemaObject
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Schema Schema { get; set; } = null!;
}

public sealed partial class System
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class Table
{
    public string Id { get; set; } = null!;
    public SchemaObject SchemaObject { get; set; } = null!;
}

public sealed partial class TableRelationship
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Table SourceTable { get; set; } = null!;
    public Table TargetTable { get; set; } = null!;
}

public sealed partial class TableRelationshipField
{
    public string Id { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public Field SourceField { get; set; } = null!;
    public TableRelationship TableRelationship { get; set; } = null!;
    public Field TargetField { get; set; } = null!;
}

public sealed partial class UniqueKey
{
    public string Id { get; set; } = null!;
    public Key Key { get; set; } = null!;
}

public sealed partial class View
{
    public string Id { get; set; } = null!;
    public SchemaObject SchemaObject { get; set; } = null!;
}

public sealed partial class MetaSchemaModel
{
    public static MetaSchemaModel CreateEmpty() => new();

    public List<Field> FieldList { get; set; } = new();
    public RecordCollection<Field> Fields => new(this, static model => model.FieldList, static record => record.Id);

    public List<FieldDataTypeDetail> FieldDataTypeDetailList { get; set; } = new();
    public RecordCollection<FieldDataTypeDetail> FieldDataTypeDetails => new(this, static model => model.FieldDataTypeDetailList, static record => record.Id);

    public List<Key> KeyList { get; set; } = new();
    public RecordCollection<Key> Keys => new(this, static model => model.KeyList, static record => record.Id);

    public List<KeyField> KeyFieldList { get; set; } = new();
    public RecordCollection<KeyField> KeyFields => new(this, static model => model.KeyFieldList, static record => record.Id);

    public List<PrimaryKey> PrimaryKeyList { get; set; } = new();
    public RecordCollection<PrimaryKey> PrimaryKeys => new(this, static model => model.PrimaryKeyList, static record => record.Id);

    public List<Schema> SchemaList { get; set; } = new();
    public RecordCollection<Schema> Schemas => new(this, static model => model.SchemaList, static record => record.Id);

    public List<ScalarFunction> ScalarFunctionList { get; set; } = new();
    public RecordCollection<ScalarFunction> ScalarFunctions => new(this, static model => model.ScalarFunctionList, static record => record.Id);

    public List<TableValuedFunction> TableValuedFunctionList { get; set; } = new();
    public RecordCollection<TableValuedFunction> TableValuedFunctions => new(this, static model => model.TableValuedFunctionList, static record => record.Id);

    public List<SchemaObject> SchemaObjectList { get; set; } = new();
    public RecordCollection<SchemaObject> SchemaObjects => new(this, static model => model.SchemaObjectList, static record => record.Id);

    public List<System> SystemList { get; set; } = new();
    public RecordCollection<System> Systems => new(this, static model => model.SystemList, static record => record.Id);

    public List<Table> TableList { get; set; } = new();
    public RecordCollection<Table> Tables => new(this, static model => model.TableList, static record => record.Id);

    public List<TableRelationship> TableRelationshipList { get; set; } = new();
    public RecordCollection<TableRelationship> TableRelationships => new(this, static model => model.TableRelationshipList, static record => record.Id);

    public List<TableRelationshipField> TableRelationshipFieldList { get; set; } = new();
    public RecordCollection<TableRelationshipField> TableRelationshipFields => new(this, static model => model.TableRelationshipFieldList, static record => record.Id);

    public List<UniqueKey> UniqueKeyList { get; set; } = new();
    public RecordCollection<UniqueKey> UniqueKeys => new(this, static model => model.UniqueKeyList, static record => record.Id);

    public List<View> ViewList { get; set; } = new();
    public RecordCollection<View> Views => new(this, static model => model.ViewList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaSchemaModel model,
        global::System.Func<MetaSchemaModel, List<T>> getRecords,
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
                    if (global::System.StringComparer.Ordinal.Equals(getId(record), id))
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

public static partial class MetaSchemaInstance
{
    public static MetaSchemaModel Create()
    {
        var model = MetaSchemaModel.CreateEmpty();

        return model;
    }
}
