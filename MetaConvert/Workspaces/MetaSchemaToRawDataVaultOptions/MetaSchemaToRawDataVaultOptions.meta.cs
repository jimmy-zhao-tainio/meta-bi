#nullable enable
using System;
using System.Collections.Generic;

namespace MetaSchemaToRawDataVaultOptions;

public sealed partial class ConversionOptions
{
    public string Id { get; set; } = null!;
}

public sealed partial class IgnoredFieldName
{
    public string Id { get; set; } = null!;
    public string Value { get; set; } = null!;
    public ConversionOptions ConversionOptions { get; set; } = null!;
}

public sealed partial class IgnoredFieldSuffix
{
    public string Id { get; set; } = null!;
    public string Value { get; set; } = null!;
    public ConversionOptions ConversionOptions { get; set; } = null!;
}

public sealed partial class IncludeViewsOption
{
    public string Id { get; set; } = null!;
    public ConversionOptions ConversionOptions { get; set; } = null!;
}

public sealed partial class MetaSchemaToRawDataVaultOptionsModel
{
    public static MetaSchemaToRawDataVaultOptionsModel CreateEmpty() => new();

    public List<ConversionOptions> ConversionOptionsList { get; set; } = new();
    public RecordCollection<ConversionOptions> ConversionOptionss => new(this, static model => model.ConversionOptionsList, static record => record.Id);

    public List<IgnoredFieldName> IgnoredFieldNameList { get; set; } = new();
    public RecordCollection<IgnoredFieldName> IgnoredFieldNames => new(this, static model => model.IgnoredFieldNameList, static record => record.Id);

    public List<IgnoredFieldSuffix> IgnoredFieldSuffixList { get; set; } = new();
    public RecordCollection<IgnoredFieldSuffix> IgnoredFieldSuffixs => new(this, static model => model.IgnoredFieldSuffixList, static record => record.Id);

    public List<IncludeViewsOption> IncludeViewsOptionList { get; set; } = new();
    public RecordCollection<IncludeViewsOption> IncludeViewsOptions => new(this, static model => model.IncludeViewsOptionList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaSchemaToRawDataVaultOptionsModel model,
        global::System.Func<MetaSchemaToRawDataVaultOptionsModel, List<T>> getRecords,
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

public static partial class MetaSchemaToRawDataVaultOptionsInstance
{
    public static MetaSchemaToRawDataVaultOptionsModel Create()
    {
        var model = MetaSchemaToRawDataVaultOptionsModel.CreateEmpty();

        model.ConversionOptionss.Add(new()
        {
            Id = "options"
        });

        return model;
    }
}
