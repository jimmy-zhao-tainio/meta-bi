#nullable enable
using System;
using System.Collections.Generic;

namespace MetaTransformPatternInstance;

public sealed partial class TransformPatternInstance
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string TransformPatternId { get; set; } = null!;
}

public sealed partial class TransformPatternInstancePlaceholder
{
    public string Id { get; set; } = null!;
    public string? SqlText { get; set; }
    public string TransformPatternPlaceholderId { get; set; } = null!;
    public TransformPatternInstance TransformPatternInstance { get; set; } = null!;
}

public sealed partial class MetaTransformPatternInstanceModel
{
    public static MetaTransformPatternInstanceModel CreateEmpty() => new();

    public List<TransformPatternInstance> TransformPatternInstanceList { get; set; } = new();
    public RecordCollection<TransformPatternInstance> TransformPatternInstances => new(this, static model => model.TransformPatternInstanceList, static record => record.Id);

    public List<TransformPatternInstancePlaceholder> TransformPatternInstancePlaceholderList { get; set; } = new();
    public RecordCollection<TransformPatternInstancePlaceholder> TransformPatternInstancePlaceholders => new(this, static model => model.TransformPatternInstancePlaceholderList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaTransformPatternInstanceModel model,
        global::System.Func<MetaTransformPatternInstanceModel, List<T>> getRecords,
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

public static partial class MetaTransformPatternInstanceInstance
{
    public static MetaTransformPatternInstanceModel Create()
    {
        var model = MetaTransformPatternInstanceModel.CreateEmpty();

        return model;
    }
}
