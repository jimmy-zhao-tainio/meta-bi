#nullable enable
using System;
using System.Collections.Generic;

namespace MetaTransformPattern;

public sealed partial class TransformPattern
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class TransformPatternItem
{
    public string Id { get; set; } = null!;
    public TransformPatternItem? PreviousItem { get; set; }
    public TransformPattern TransformPattern { get; set; } = null!;
}

public sealed partial class TransformPatternPlaceholder
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public TransformPattern TransformPattern { get; set; } = null!;
}

public sealed partial class TransformPatternPlaceholderItem
{
    public string Id { get; set; } = null!;
    public TransformPatternItem TransformPatternItem { get; set; } = null!;
    public TransformPatternPlaceholder TransformPatternPlaceholder { get; set; } = null!;
}

public sealed partial class TransformPatternText
{
    public string Id { get; set; } = null!;
    public string SqlText { get; set; } = null!;
    public TransformPatternItem TransformPatternItem { get; set; } = null!;
}

public sealed partial class MetaTransformPatternModel
{
    public static MetaTransformPatternModel CreateEmpty() => new();

    public List<TransformPattern> TransformPatternList { get; set; } = new();
    public RecordCollection<TransformPattern> TransformPatterns => new(this, static model => model.TransformPatternList, static record => record.Id);

    public List<TransformPatternItem> TransformPatternItemList { get; set; } = new();
    public RecordCollection<TransformPatternItem> TransformPatternItems => new(this, static model => model.TransformPatternItemList, static record => record.Id);

    public List<TransformPatternPlaceholder> TransformPatternPlaceholderList { get; set; } = new();
    public RecordCollection<TransformPatternPlaceholder> TransformPatternPlaceholders => new(this, static model => model.TransformPatternPlaceholderList, static record => record.Id);

    public List<TransformPatternPlaceholderItem> TransformPatternPlaceholderItemList { get; set; } = new();
    public RecordCollection<TransformPatternPlaceholderItem> TransformPatternPlaceholderItems => new(this, static model => model.TransformPatternPlaceholderItemList, static record => record.Id);

    public List<TransformPatternText> TransformPatternTextList { get; set; } = new();
    public RecordCollection<TransformPatternText> TransformPatternTexts => new(this, static model => model.TransformPatternTextList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaTransformPatternModel model,
        global::System.Func<MetaTransformPatternModel, List<T>> getRecords,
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

public static partial class MetaTransformPatternInstance
{
    public static MetaTransformPatternModel Create()
    {
        var model = MetaTransformPatternModel.CreateEmpty();

        return model;
    }
}
