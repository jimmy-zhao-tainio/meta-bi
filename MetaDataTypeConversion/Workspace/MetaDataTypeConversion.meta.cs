#nullable enable
using System;
using System.Collections.Generic;

namespace MetaDataTypeConversion;

public sealed partial class ConversionImplementation
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public SqlConversionSnippet? SqlConversionSnippet { get; set; }
}

public sealed partial class DataTypeMapping
{
    public string Id { get; set; } = null!;
    public string? Notes { get; set; }
    public string SourceDataTypeId { get; set; } = null!;
    public string TargetDataTypeId { get; set; } = null!;
    public ConversionImplementation ConversionImplementation { get; set; } = null!;
}

public sealed partial class SqlConversionParameter
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
}

public sealed partial class SqlConversionParameterBinding
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public SqlConversionParameter SqlConversionParameter { get; set; } = null!;
    public SqlConversionSnippet SqlConversionSnippet { get; set; } = null!;
}

public sealed partial class SqlConversionSnippet
{
    public string Id { get; set; } = null!;
    public string TransformScript { get; set; } = null!;
}

public sealed partial class MetaDataTypeConversionModel
{
    public static MetaDataTypeConversionModel CreateEmpty() => new();

    public List<ConversionImplementation> ConversionImplementationList { get; set; } = new();
    public RecordCollection<ConversionImplementation> ConversionImplementations => new(this, static model => model.ConversionImplementationList, static record => record.Id);

    public List<DataTypeMapping> DataTypeMappingList { get; set; } = new();
    public RecordCollection<DataTypeMapping> DataTypeMappings => new(this, static model => model.DataTypeMappingList, static record => record.Id);

    public List<SqlConversionParameter> SqlConversionParameterList { get; set; } = new();
    public RecordCollection<SqlConversionParameter> SqlConversionParameters => new(this, static model => model.SqlConversionParameterList, static record => record.Id);

    public List<SqlConversionParameterBinding> SqlConversionParameterBindingList { get; set; } = new();
    public RecordCollection<SqlConversionParameterBinding> SqlConversionParameterBindings => new(this, static model => model.SqlConversionParameterBindingList, static record => record.Id);

    public List<SqlConversionSnippet> SqlConversionSnippetList { get; set; } = new();
    public RecordCollection<SqlConversionSnippet> SqlConversionSnippets => new(this, static model => model.SqlConversionSnippetList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaDataTypeConversionModel model,
        global::System.Func<MetaDataTypeConversionModel, List<T>> getRecords,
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

public static partial class MetaDataTypeConversionInstance
{
    public static MetaDataTypeConversionModel Create()
    {
        var model = MetaDataTypeConversionModel.CreateEmpty();

        model.ConversionImplementations.Add(new()
        {
            Id = "MetaDataTypeConversion:implementation:direct",
            Description = "Direct sanctioned type mapping.",
            Name = "Direct"
        });

        model.ConversionImplementations.Add(new()
        {
            Id = "MetaDataTypeConversion:implementation:structural",
            Description = "Structural sanctioned type mapping for non-scalar types.",
            Name = "Structural"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:AnsiString",
            SourceDataTypeId = "meta:type:AnsiString",
            TargetDataTypeId = "sqlserver:type:varchar"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:AnsiStringFixedLength",
            SourceDataTypeId = "meta:type:AnsiStringFixedLength",
            TargetDataTypeId = "sqlserver:type:char"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:Binary",
            SourceDataTypeId = "meta:type:Binary",
            TargetDataTypeId = "sqlserver:type:binary"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:Boolean",
            SourceDataTypeId = "meta:type:Boolean",
            TargetDataTypeId = "sqlserver:type:bit"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:Byte",
            SourceDataTypeId = "meta:type:Byte",
            TargetDataTypeId = "sqlserver:type:tinyint"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:Date",
            SourceDataTypeId = "meta:type:Date",
            TargetDataTypeId = "sqlserver:type:date"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:DateTime",
            SourceDataTypeId = "meta:type:DateTime",
            TargetDataTypeId = "sqlserver:type:datetime"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:DateTime2",
            SourceDataTypeId = "meta:type:DateTime2",
            TargetDataTypeId = "sqlserver:type:datetime2"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:DateTimeOffset",
            SourceDataTypeId = "meta:type:DateTimeOffset",
            TargetDataTypeId = "sqlserver:type:datetimeoffset"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:Decimal",
            SourceDataTypeId = "meta:type:Decimal",
            TargetDataTypeId = "sqlserver:type:decimal"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:Double",
            SourceDataTypeId = "meta:type:Double",
            TargetDataTypeId = "sqlserver:type:float"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:geography",
            SourceDataTypeId = "meta:type:geography",
            TargetDataTypeId = "sqlserver:type:geography"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:geometry",
            SourceDataTypeId = "meta:type:geometry",
            TargetDataTypeId = "sqlserver:type:geometry"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:Guid",
            SourceDataTypeId = "meta:type:Guid",
            TargetDataTypeId = "sqlserver:type:uniqueidentifier"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:hierarchyid",
            SourceDataTypeId = "meta:type:hierarchyid",
            TargetDataTypeId = "sqlserver:type:hierarchyid"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:Int16",
            SourceDataTypeId = "meta:type:Int16",
            TargetDataTypeId = "sqlserver:type:smallint"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:Int32",
            SourceDataTypeId = "meta:type:Int32",
            TargetDataTypeId = "sqlserver:type:int"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:Int64",
            SourceDataTypeId = "meta:type:Int64",
            TargetDataTypeId = "sqlserver:type:bigint"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:Object",
            SourceDataTypeId = "meta:type:Object",
            TargetDataTypeId = "sqlserver:type:sql_variant"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:Single",
            SourceDataTypeId = "meta:type:Single",
            TargetDataTypeId = "sqlserver:type:real"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:String",
            SourceDataTypeId = "meta:type:String",
            TargetDataTypeId = "sqlserver:type:nvarchar"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:StringFixedLength",
            SourceDataTypeId = "meta:type:StringFixedLength",
            TargetDataTypeId = "sqlserver:type:nchar"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:Time",
            SourceDataTypeId = "meta:type:Time",
            TargetDataTypeId = "sqlserver:type:time"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:meta:Xml",
            SourceDataTypeId = "meta:type:Xml",
            TargetDataTypeId = "sqlserver:type:xml"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:AccountNumber",
            SourceDataTypeId = "sqlserver:type:AccountNumber",
            TargetDataTypeId = "meta:type:String"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:AccountNumber-to-nvarchar",
            Notes = "SQL Server alias/user-defined type compatibility.",
            SourceDataTypeId = "sqlserver:type:AccountNumber",
            TargetDataTypeId = "sqlserver:type:nvarchar"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:bigint",
            SourceDataTypeId = "sqlserver:type:bigint",
            TargetDataTypeId = "meta:type:Int64"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:binary",
            SourceDataTypeId = "sqlserver:type:binary",
            TargetDataTypeId = "meta:type:Binary"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:bit",
            SourceDataTypeId = "sqlserver:type:bit",
            TargetDataTypeId = "meta:type:Boolean"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:char",
            SourceDataTypeId = "sqlserver:type:char",
            TargetDataTypeId = "meta:type:AnsiStringFixedLength"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:char-to-nvarchar",
            Notes = "SQL Server write compatibility for text normalization.",
            SourceDataTypeId = "sqlserver:type:char",
            TargetDataTypeId = "sqlserver:type:nvarchar"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:date",
            SourceDataTypeId = "sqlserver:type:date",
            TargetDataTypeId = "meta:type:Date"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:datetime",
            SourceDataTypeId = "sqlserver:type:datetime",
            TargetDataTypeId = "meta:type:DateTime"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:datetime2",
            SourceDataTypeId = "sqlserver:type:datetime2",
            TargetDataTypeId = "meta:type:DateTime2"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:datetimeoffset",
            SourceDataTypeId = "sqlserver:type:datetimeoffset",
            TargetDataTypeId = "meta:type:DateTimeOffset"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:decimal",
            SourceDataTypeId = "sqlserver:type:decimal",
            TargetDataTypeId = "meta:type:Decimal"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:Flag",
            SourceDataTypeId = "sqlserver:type:Flag",
            TargetDataTypeId = "meta:type:Boolean"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:Flag-to-bit",
            Notes = "SQL Server alias/user-defined type compatibility.",
            SourceDataTypeId = "sqlserver:type:Flag",
            TargetDataTypeId = "sqlserver:type:bit"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:float",
            SourceDataTypeId = "sqlserver:type:float",
            TargetDataTypeId = "meta:type:Double"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:geography",
            SourceDataTypeId = "sqlserver:type:geography",
            TargetDataTypeId = "meta:type:geography"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:geometry",
            SourceDataTypeId = "sqlserver:type:geometry",
            TargetDataTypeId = "meta:type:geometry"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:hierarchyid",
            SourceDataTypeId = "sqlserver:type:hierarchyid",
            TargetDataTypeId = "meta:type:hierarchyid"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:int",
            SourceDataTypeId = "sqlserver:type:int",
            TargetDataTypeId = "meta:type:Int32"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:money",
            SourceDataTypeId = "sqlserver:type:money",
            TargetDataTypeId = "meta:type:Decimal"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:Name",
            SourceDataTypeId = "sqlserver:type:Name",
            TargetDataTypeId = "meta:type:String"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:Name-to-nvarchar",
            Notes = "SQL Server alias/user-defined type compatibility.",
            SourceDataTypeId = "sqlserver:type:Name",
            TargetDataTypeId = "sqlserver:type:nvarchar"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:NameStyle",
            SourceDataTypeId = "sqlserver:type:NameStyle",
            TargetDataTypeId = "meta:type:Boolean"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:NameStyle-to-bit",
            Notes = "SQL Server alias/user-defined type compatibility.",
            SourceDataTypeId = "sqlserver:type:NameStyle",
            TargetDataTypeId = "sqlserver:type:bit"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:nchar",
            SourceDataTypeId = "sqlserver:type:nchar",
            TargetDataTypeId = "meta:type:StringFixedLength"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:numeric",
            SourceDataTypeId = "sqlserver:type:numeric",
            TargetDataTypeId = "meta:type:Decimal"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:nvarchar",
            SourceDataTypeId = "sqlserver:type:nvarchar",
            TargetDataTypeId = "meta:type:String"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:OrderNumber",
            SourceDataTypeId = "sqlserver:type:OrderNumber",
            TargetDataTypeId = "meta:type:String"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:OrderNumber-to-nvarchar",
            Notes = "SQL Server alias/user-defined type compatibility.",
            SourceDataTypeId = "sqlserver:type:OrderNumber",
            TargetDataTypeId = "sqlserver:type:nvarchar"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:Phone",
            SourceDataTypeId = "sqlserver:type:Phone",
            TargetDataTypeId = "meta:type:String"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:Phone-to-nvarchar",
            Notes = "SQL Server alias/user-defined type compatibility.",
            SourceDataTypeId = "sqlserver:type:Phone",
            TargetDataTypeId = "sqlserver:type:nvarchar"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:real",
            SourceDataTypeId = "sqlserver:type:real",
            TargetDataTypeId = "meta:type:Single"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:smallint",
            SourceDataTypeId = "sqlserver:type:smallint",
            TargetDataTypeId = "meta:type:Int16"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:smallmoney",
            SourceDataTypeId = "sqlserver:type:smallmoney",
            TargetDataTypeId = "meta:type:Decimal"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:sql_variant",
            SourceDataTypeId = "sqlserver:type:sql_variant",
            TargetDataTypeId = "meta:type:Object"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:sysname",
            SourceDataTypeId = "sqlserver:type:sysname",
            TargetDataTypeId = "meta:type:String"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:sysname-to-nvarchar",
            Notes = "SQL Server alias/user-defined type compatibility.",
            SourceDataTypeId = "sqlserver:type:sysname",
            TargetDataTypeId = "sqlserver:type:nvarchar"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:time",
            SourceDataTypeId = "sqlserver:type:time",
            TargetDataTypeId = "meta:type:Time"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:tinyint",
            SourceDataTypeId = "sqlserver:type:tinyint",
            TargetDataTypeId = "meta:type:Byte"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:uniqueidentifier",
            SourceDataTypeId = "sqlserver:type:uniqueidentifier",
            TargetDataTypeId = "meta:type:Guid"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:varbinary",
            SourceDataTypeId = "sqlserver:type:varbinary",
            TargetDataTypeId = "meta:type:Binary"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:varchar",
            SourceDataTypeId = "sqlserver:type:varchar",
            TargetDataTypeId = "meta:type:AnsiString"
        });

        model.DataTypeMappings.Add(new()
        {
            Id = "MetaDataTypeConversion:mapping:sqlserver:xml",
            SourceDataTypeId = "sqlserver:type:xml",
            TargetDataTypeId = "meta:type:Xml"
        });

        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:AnsiString"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:AnsiStringFixedLength"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:Binary"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:Boolean"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:Byte"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:Date"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:DateTime"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:DateTime2"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:DateTimeOffset"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:Decimal"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:Double"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:geography"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:structural"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:geometry"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:structural"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:Guid"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:hierarchyid"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:structural"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:Int16"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:Int32"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:Int64"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:Object"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:structural"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:Single"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:String"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:StringFixedLength"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:Time"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:meta:Xml"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:structural"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:AccountNumber"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:AccountNumber-to-nvarchar"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:bigint"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:binary"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:bit"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:char"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:char-to-nvarchar"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:date"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:datetime"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:datetime2"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:datetimeoffset"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:decimal"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:Flag"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:Flag-to-bit"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:float"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:geography"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:structural"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:geometry"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:structural"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:hierarchyid"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:structural"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:int"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:money"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:Name"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:Name-to-nvarchar"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:NameStyle"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:NameStyle-to-bit"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:nchar"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:numeric"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:nvarchar"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:OrderNumber"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:OrderNumber-to-nvarchar"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:Phone"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:Phone-to-nvarchar"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:real"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:smallint"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:smallmoney"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:sql_variant"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:structural"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:sysname"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:sysname-to-nvarchar"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:time"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:tinyint"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:uniqueidentifier"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:varbinary"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:varchar"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:direct"];
        model.DataTypeMappings["MetaDataTypeConversion:mapping:sqlserver:xml"].ConversionImplementation = model.ConversionImplementations["MetaDataTypeConversion:implementation:structural"];
        return model;
    }
}
