#nullable enable
using System;
using System.Collections.Generic;

namespace MetaDataType;

public sealed partial class DataType
{
    public string Id { get; set; } = null!;
    public string? Category { get; set; }
    public string? Description { get; set; }
    public string? IsCanonical { get; set; }
    public string Name { get; set; } = null!;
    public DataTypeSystem DataTypeSystem { get; set; } = null!;
}

public sealed partial class DataTypeSystem
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class MetaDataTypeModel
{
    public static MetaDataTypeModel CreateEmpty() => new();

    public List<DataType> DataTypeList { get; set; } = new();
    public RecordCollection<DataType> DataTypes => new(this, static model => model.DataTypeList, static record => record.Id);

    public List<DataTypeSystem> DataTypeSystemList { get; set; } = new();
    public RecordCollection<DataTypeSystem> DataTypeSystems => new(this, static model => model.DataTypeSystemList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaDataTypeModel model,
        global::System.Func<MetaDataTypeModel, List<T>> getRecords,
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

public static partial class MetaDataTypeInstance
{
    public static MetaDataTypeModel Create()
    {
        var model = MetaDataTypeModel.CreateEmpty();

        model.DataTypes.Add(new()
        {
            Id = "csharp:type:bool",
            Category = "Logical",
            Name = "bool"
        });

        model.DataTypes.Add(new()
        {
            Id = "csharp:type:byte[]",
            Category = "Binary",
            Name = "byte[]"
        });

        model.DataTypes.Add(new()
        {
            Id = "csharp:type:DateOnly",
            Category = "Temporal",
            Name = "DateOnly"
        });

        model.DataTypes.Add(new()
        {
            Id = "csharp:type:DateTime",
            Category = "Temporal",
            Name = "DateTime"
        });

        model.DataTypes.Add(new()
        {
            Id = "csharp:type:DateTimeOffset",
            Category = "Temporal",
            Name = "DateTimeOffset"
        });

        model.DataTypes.Add(new()
        {
            Id = "csharp:type:decimal",
            Category = "Numeric",
            Name = "decimal"
        });

        model.DataTypes.Add(new()
        {
            Id = "csharp:type:double",
            Category = "Numeric",
            Name = "double"
        });

        model.DataTypes.Add(new()
        {
            Id = "csharp:type:Guid",
            Category = "Identifier",
            Name = "Guid"
        });

        model.DataTypes.Add(new()
        {
            Id = "csharp:type:int",
            Category = "Numeric",
            Name = "int"
        });

        model.DataTypes.Add(new()
        {
            Id = "csharp:type:long",
            Category = "Numeric",
            Name = "long"
        });

        model.DataTypes.Add(new()
        {
            Id = "csharp:type:object",
            Category = "Structured",
            Name = "object"
        });

        model.DataTypes.Add(new()
        {
            Id = "csharp:type:string",
            Category = "Text",
            Name = "string"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:AnsiString",
            Category = "Text",
            IsCanonical = "true",
            Name = "AnsiString"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:AnsiStringFixedLength",
            Category = "Text",
            IsCanonical = "true",
            Name = "AnsiStringFixedLength"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:Binary",
            Category = "Binary",
            IsCanonical = "true",
            Name = "Binary"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:Boolean",
            Category = "Logical",
            IsCanonical = "true",
            Name = "Boolean"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:Byte",
            Category = "Numeric",
            IsCanonical = "true",
            Name = "Byte"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:Date",
            Category = "Temporal",
            IsCanonical = "true",
            Name = "Date"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:DateTime",
            Category = "Temporal",
            IsCanonical = "true",
            Name = "DateTime"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:DateTime2",
            Category = "Temporal",
            IsCanonical = "true",
            Name = "DateTime2"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:DateTimeOffset",
            Category = "Temporal",
            IsCanonical = "true",
            Name = "DateTimeOffset"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:Decimal",
            Category = "Numeric",
            IsCanonical = "true",
            Name = "Decimal"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:Double",
            Category = "Numeric",
            IsCanonical = "true",
            Name = "Double"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:geography",
            Category = "Spatial",
            IsCanonical = "true",
            Name = "geography"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:geometry",
            Category = "Spatial",
            IsCanonical = "true",
            Name = "geometry"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:Guid",
            Category = "Identifier",
            IsCanonical = "true",
            Name = "Guid"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:hierarchyid",
            Category = "Spatial",
            IsCanonical = "true",
            Name = "hierarchyid"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:Int16",
            Category = "Numeric",
            IsCanonical = "true",
            Name = "Int16"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:Int32",
            Category = "Numeric",
            IsCanonical = "true",
            Name = "Int32"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:Int64",
            Category = "Numeric",
            IsCanonical = "true",
            Name = "Int64"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:Object",
            Category = "Structured",
            IsCanonical = "true",
            Name = "Object"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:SByte",
            Category = "Numeric",
            IsCanonical = "true",
            Name = "SByte"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:Single",
            Category = "Numeric",
            IsCanonical = "true",
            Name = "Single"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:String",
            Category = "Text",
            IsCanonical = "true",
            Name = "String"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:StringFixedLength",
            Category = "Text",
            IsCanonical = "true",
            Name = "StringFixedLength"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:Time",
            Category = "Temporal",
            IsCanonical = "true",
            Name = "Time"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:UInt16",
            Category = "Numeric",
            IsCanonical = "true",
            Name = "UInt16"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:UInt32",
            Category = "Numeric",
            IsCanonical = "true",
            Name = "UInt32"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:UInt64",
            Category = "Numeric",
            IsCanonical = "true",
            Name = "UInt64"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:VarNumeric",
            Category = "Numeric",
            IsCanonical = "true",
            Name = "VarNumeric"
        });

        model.DataTypes.Add(new()
        {
            Id = "meta:type:Xml",
            Category = "Structured",
            IsCanonical = "true",
            Name = "Xml"
        });

        model.DataTypes.Add(new()
        {
            Id = "snowflake:type:binary",
            Category = "Binary",
            Name = "binary"
        });

        model.DataTypes.Add(new()
        {
            Id = "snowflake:type:boolean",
            Category = "Logical",
            Name = "boolean"
        });

        model.DataTypes.Add(new()
        {
            Id = "snowflake:type:date",
            Category = "Temporal",
            Name = "date"
        });

        model.DataTypes.Add(new()
        {
            Id = "snowflake:type:float",
            Category = "Numeric",
            Name = "float"
        });

        model.DataTypes.Add(new()
        {
            Id = "snowflake:type:number",
            Category = "Numeric",
            Name = "number"
        });

        model.DataTypes.Add(new()
        {
            Id = "snowflake:type:timestamp_ntz",
            Category = "Temporal",
            Name = "timestamp_ntz"
        });

        model.DataTypes.Add(new()
        {
            Id = "snowflake:type:timestamp_tz",
            Category = "Temporal",
            Name = "timestamp_tz"
        });

        model.DataTypes.Add(new()
        {
            Id = "snowflake:type:varchar",
            Category = "Text",
            Name = "varchar"
        });

        model.DataTypes.Add(new()
        {
            Id = "snowflake:type:variant",
            Category = "Structured",
            Name = "variant"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:AccountNumber",
            Category = "Text",
            Name = "AccountNumber"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:bigint",
            Category = "Numeric",
            Name = "bigint"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:binary",
            Category = "Binary",
            Name = "binary"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:bit",
            Category = "Logical",
            Name = "bit"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:char",
            Category = "Text",
            Name = "char"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:date",
            Category = "Temporal",
            Name = "date"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:datetime",
            Category = "Temporal",
            Name = "datetime"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:datetime2",
            Category = "Temporal",
            Name = "datetime2"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:datetimeoffset",
            Category = "Temporal",
            Name = "datetimeoffset"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:decimal",
            Category = "Numeric",
            Name = "decimal"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:Flag",
            Category = "Logical",
            Name = "Flag"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:float",
            Category = "Numeric",
            Name = "float"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:geography",
            Category = "Spatial",
            Name = "geography"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:geometry",
            Category = "Spatial",
            Name = "geometry"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:hierarchyid",
            Category = "Spatial",
            Name = "hierarchyid"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:int",
            Category = "Numeric",
            Name = "int"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:money",
            Category = "Numeric",
            Name = "money"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:Name",
            Category = "Text",
            Name = "Name"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:NameStyle",
            Category = "Logical",
            Name = "NameStyle"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:nchar",
            Category = "Text",
            Name = "nchar"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:numeric",
            Category = "Numeric",
            Name = "numeric"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:nvarchar",
            Category = "Text",
            Name = "nvarchar"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:OrderNumber",
            Category = "Text",
            Name = "OrderNumber"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:Phone",
            Category = "Text",
            Name = "Phone"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:real",
            Category = "Numeric",
            Name = "real"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:smallint",
            Category = "Numeric",
            Name = "smallint"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:smallmoney",
            Category = "Numeric",
            Name = "smallmoney"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:sql_variant",
            Category = "Structured",
            Name = "sql_variant"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:sysname",
            Category = "Text",
            Name = "sysname"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:time",
            Category = "Temporal",
            Name = "time"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:tinyint",
            Category = "Numeric",
            Name = "tinyint"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:uniqueidentifier",
            Category = "Identifier",
            Name = "uniqueidentifier"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:varbinary",
            Category = "Binary",
            Name = "varbinary"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:varchar",
            Category = "Text",
            Name = "varchar"
        });

        model.DataTypes.Add(new()
        {
            Id = "sqlserver:type:xml",
            Category = "Structured",
            Name = "xml"
        });

        model.DataTypes.Add(new()
        {
            Id = "ssis:type:DT_BOOL",
            Category = "Logical",
            Name = "DT_BOOL"
        });

        model.DataTypes.Add(new()
        {
            Id = "ssis:type:DT_BYTES",
            Category = "Binary",
            Name = "DT_BYTES"
        });

        model.DataTypes.Add(new()
        {
            Id = "ssis:type:DT_CY",
            Category = "Numeric",
            Name = "DT_CY"
        });

        model.DataTypes.Add(new()
        {
            Id = "ssis:type:DT_DBDATE",
            Category = "Temporal",
            Name = "DT_DBDATE"
        });

        model.DataTypes.Add(new()
        {
            Id = "ssis:type:DT_DBTIME2",
            Category = "Temporal",
            Name = "DT_DBTIME2"
        });

        model.DataTypes.Add(new()
        {
            Id = "ssis:type:DT_DBTIMESTAMP",
            Category = "Temporal",
            Name = "DT_DBTIMESTAMP"
        });

        model.DataTypes.Add(new()
        {
            Id = "ssis:type:DT_DBTIMESTAMP2",
            Category = "Temporal",
            Name = "DT_DBTIMESTAMP2"
        });

        model.DataTypes.Add(new()
        {
            Id = "ssis:type:DT_DBTIMESTAMPOFFSET",
            Category = "Temporal",
            Name = "DT_DBTIMESTAMPOFFSET"
        });

        model.DataTypes.Add(new()
        {
            Id = "ssis:type:DT_GUID",
            Category = "Identifier",
            Name = "DT_GUID"
        });

        model.DataTypes.Add(new()
        {
            Id = "ssis:type:DT_I2",
            Category = "Numeric",
            Name = "DT_I2"
        });

        model.DataTypes.Add(new()
        {
            Id = "ssis:type:DT_I4",
            Category = "Numeric",
            Name = "DT_I4"
        });

        model.DataTypes.Add(new()
        {
            Id = "ssis:type:DT_I8",
            Category = "Numeric",
            Name = "DT_I8"
        });

        model.DataTypes.Add(new()
        {
            Id = "ssis:type:DT_IMAGE",
            Category = "Binary",
            Name = "DT_IMAGE"
        });

        model.DataTypes.Add(new()
        {
            Id = "ssis:type:DT_NTEXT",
            Category = "Structured",
            Name = "DT_NTEXT"
        });

        model.DataTypes.Add(new()
        {
            Id = "ssis:type:DT_NUMERIC",
            Category = "Numeric",
            Name = "DT_NUMERIC"
        });

        model.DataTypes.Add(new()
        {
            Id = "ssis:type:DT_R4",
            Category = "Numeric",
            Name = "DT_R4"
        });

        model.DataTypes.Add(new()
        {
            Id = "ssis:type:DT_R8",
            Category = "Numeric",
            Name = "DT_R8"
        });

        model.DataTypes.Add(new()
        {
            Id = "ssis:type:DT_STR",
            Category = "Text",
            Name = "DT_STR"
        });

        model.DataTypes.Add(new()
        {
            Id = "ssis:type:DT_TEXT",
            Category = "Text",
            Name = "DT_TEXT"
        });

        model.DataTypes.Add(new()
        {
            Id = "ssis:type:DT_UI1",
            Category = "Numeric",
            Name = "DT_UI1"
        });

        model.DataTypes.Add(new()
        {
            Id = "ssis:type:DT_WSTR",
            Category = "Text",
            Name = "DT_WSTR"
        });

        model.DataTypes.Add(new()
        {
            Id = "synapse:type:bigint",
            Category = "Numeric",
            Name = "bigint"
        });

        model.DataTypes.Add(new()
        {
            Id = "synapse:type:bit",
            Category = "Logical",
            Name = "bit"
        });

        model.DataTypes.Add(new()
        {
            Id = "synapse:type:date",
            Category = "Temporal",
            Name = "date"
        });

        model.DataTypes.Add(new()
        {
            Id = "synapse:type:datetime2",
            Category = "Temporal",
            Name = "datetime2"
        });

        model.DataTypes.Add(new()
        {
            Id = "synapse:type:datetimeoffset",
            Category = "Temporal",
            Name = "datetimeoffset"
        });

        model.DataTypes.Add(new()
        {
            Id = "synapse:type:decimal",
            Category = "Numeric",
            Name = "decimal"
        });

        model.DataTypes.Add(new()
        {
            Id = "synapse:type:float",
            Category = "Numeric",
            Name = "float"
        });

        model.DataTypes.Add(new()
        {
            Id = "synapse:type:int",
            Category = "Numeric",
            Name = "int"
        });

        model.DataTypes.Add(new()
        {
            Id = "synapse:type:varbinary",
            Category = "Binary",
            Name = "varbinary"
        });

        model.DataTypes.Add(new()
        {
            Id = "synapse:type:varchar",
            Category = "Text",
            Name = "varchar"
        });

        model.DataTypeSystems.Add(new()
        {
            Id = "CSharp",
            Name = "CSharp"
        });

        model.DataTypeSystems.Add(new()
        {
            Id = "Meta",
            Name = "Meta"
        });

        model.DataTypeSystems.Add(new()
        {
            Id = "Snowflake",
            Name = "Snowflake"
        });

        model.DataTypeSystems.Add(new()
        {
            Id = "SqlServer",
            Name = "SqlServer"
        });

        model.DataTypeSystems.Add(new()
        {
            Id = "SSIS",
            Name = "SSIS"
        });

        model.DataTypeSystems.Add(new()
        {
            Id = "Synapse",
            Name = "Synapse"
        });

        model.DataTypes["csharp:type:bool"].DataTypeSystem = model.DataTypeSystems["CSharp"];
        model.DataTypes["csharp:type:byte[]"].DataTypeSystem = model.DataTypeSystems["CSharp"];
        model.DataTypes["csharp:type:DateOnly"].DataTypeSystem = model.DataTypeSystems["CSharp"];
        model.DataTypes["csharp:type:DateTime"].DataTypeSystem = model.DataTypeSystems["CSharp"];
        model.DataTypes["csharp:type:DateTimeOffset"].DataTypeSystem = model.DataTypeSystems["CSharp"];
        model.DataTypes["csharp:type:decimal"].DataTypeSystem = model.DataTypeSystems["CSharp"];
        model.DataTypes["csharp:type:double"].DataTypeSystem = model.DataTypeSystems["CSharp"];
        model.DataTypes["csharp:type:Guid"].DataTypeSystem = model.DataTypeSystems["CSharp"];
        model.DataTypes["csharp:type:int"].DataTypeSystem = model.DataTypeSystems["CSharp"];
        model.DataTypes["csharp:type:long"].DataTypeSystem = model.DataTypeSystems["CSharp"];
        model.DataTypes["csharp:type:object"].DataTypeSystem = model.DataTypeSystems["CSharp"];
        model.DataTypes["csharp:type:string"].DataTypeSystem = model.DataTypeSystems["CSharp"];
        model.DataTypes["meta:type:AnsiString"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:AnsiStringFixedLength"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:Binary"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:Boolean"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:Byte"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:Date"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:DateTime"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:DateTime2"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:DateTimeOffset"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:Decimal"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:Double"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:geography"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:geometry"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:Guid"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:hierarchyid"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:Int16"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:Int32"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:Int64"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:Object"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:SByte"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:Single"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:String"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:StringFixedLength"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:Time"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:UInt16"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:UInt32"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:UInt64"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:VarNumeric"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["meta:type:Xml"].DataTypeSystem = model.DataTypeSystems["Meta"];
        model.DataTypes["snowflake:type:binary"].DataTypeSystem = model.DataTypeSystems["Snowflake"];
        model.DataTypes["snowflake:type:boolean"].DataTypeSystem = model.DataTypeSystems["Snowflake"];
        model.DataTypes["snowflake:type:date"].DataTypeSystem = model.DataTypeSystems["Snowflake"];
        model.DataTypes["snowflake:type:float"].DataTypeSystem = model.DataTypeSystems["Snowflake"];
        model.DataTypes["snowflake:type:number"].DataTypeSystem = model.DataTypeSystems["Snowflake"];
        model.DataTypes["snowflake:type:timestamp_ntz"].DataTypeSystem = model.DataTypeSystems["Snowflake"];
        model.DataTypes["snowflake:type:timestamp_tz"].DataTypeSystem = model.DataTypeSystems["Snowflake"];
        model.DataTypes["snowflake:type:varchar"].DataTypeSystem = model.DataTypeSystems["Snowflake"];
        model.DataTypes["snowflake:type:variant"].DataTypeSystem = model.DataTypeSystems["Snowflake"];
        model.DataTypes["sqlserver:type:AccountNumber"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:bigint"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:binary"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:bit"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:char"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:date"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:datetime"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:datetime2"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:datetimeoffset"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:decimal"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:Flag"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:float"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:geography"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:geometry"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:hierarchyid"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:int"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:money"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:Name"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:NameStyle"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:nchar"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:numeric"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:nvarchar"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:OrderNumber"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:Phone"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:real"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:smallint"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:smallmoney"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:sql_variant"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:sysname"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:time"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:tinyint"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:uniqueidentifier"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:varbinary"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:varchar"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["sqlserver:type:xml"].DataTypeSystem = model.DataTypeSystems["SqlServer"];
        model.DataTypes["ssis:type:DT_BOOL"].DataTypeSystem = model.DataTypeSystems["SSIS"];
        model.DataTypes["ssis:type:DT_BYTES"].DataTypeSystem = model.DataTypeSystems["SSIS"];
        model.DataTypes["ssis:type:DT_CY"].DataTypeSystem = model.DataTypeSystems["SSIS"];
        model.DataTypes["ssis:type:DT_DBDATE"].DataTypeSystem = model.DataTypeSystems["SSIS"];
        model.DataTypes["ssis:type:DT_DBTIME2"].DataTypeSystem = model.DataTypeSystems["SSIS"];
        model.DataTypes["ssis:type:DT_DBTIMESTAMP"].DataTypeSystem = model.DataTypeSystems["SSIS"];
        model.DataTypes["ssis:type:DT_DBTIMESTAMP2"].DataTypeSystem = model.DataTypeSystems["SSIS"];
        model.DataTypes["ssis:type:DT_DBTIMESTAMPOFFSET"].DataTypeSystem = model.DataTypeSystems["SSIS"];
        model.DataTypes["ssis:type:DT_GUID"].DataTypeSystem = model.DataTypeSystems["SSIS"];
        model.DataTypes["ssis:type:DT_I2"].DataTypeSystem = model.DataTypeSystems["SSIS"];
        model.DataTypes["ssis:type:DT_I4"].DataTypeSystem = model.DataTypeSystems["SSIS"];
        model.DataTypes["ssis:type:DT_I8"].DataTypeSystem = model.DataTypeSystems["SSIS"];
        model.DataTypes["ssis:type:DT_IMAGE"].DataTypeSystem = model.DataTypeSystems["SSIS"];
        model.DataTypes["ssis:type:DT_NTEXT"].DataTypeSystem = model.DataTypeSystems["SSIS"];
        model.DataTypes["ssis:type:DT_NUMERIC"].DataTypeSystem = model.DataTypeSystems["SSIS"];
        model.DataTypes["ssis:type:DT_R4"].DataTypeSystem = model.DataTypeSystems["SSIS"];
        model.DataTypes["ssis:type:DT_R8"].DataTypeSystem = model.DataTypeSystems["SSIS"];
        model.DataTypes["ssis:type:DT_STR"].DataTypeSystem = model.DataTypeSystems["SSIS"];
        model.DataTypes["ssis:type:DT_TEXT"].DataTypeSystem = model.DataTypeSystems["SSIS"];
        model.DataTypes["ssis:type:DT_UI1"].DataTypeSystem = model.DataTypeSystems["SSIS"];
        model.DataTypes["ssis:type:DT_WSTR"].DataTypeSystem = model.DataTypeSystems["SSIS"];
        model.DataTypes["synapse:type:bigint"].DataTypeSystem = model.DataTypeSystems["Synapse"];
        model.DataTypes["synapse:type:bit"].DataTypeSystem = model.DataTypeSystems["Synapse"];
        model.DataTypes["synapse:type:date"].DataTypeSystem = model.DataTypeSystems["Synapse"];
        model.DataTypes["synapse:type:datetime2"].DataTypeSystem = model.DataTypeSystems["Synapse"];
        model.DataTypes["synapse:type:datetimeoffset"].DataTypeSystem = model.DataTypeSystems["Synapse"];
        model.DataTypes["synapse:type:decimal"].DataTypeSystem = model.DataTypeSystems["Synapse"];
        model.DataTypes["synapse:type:float"].DataTypeSystem = model.DataTypeSystems["Synapse"];
        model.DataTypes["synapse:type:int"].DataTypeSystem = model.DataTypeSystems["Synapse"];
        model.DataTypes["synapse:type:varbinary"].DataTypeSystem = model.DataTypeSystems["Synapse"];
        model.DataTypes["synapse:type:varchar"].DataTypeSystem = model.DataTypeSystems["Synapse"];
        return model;
    }
}
