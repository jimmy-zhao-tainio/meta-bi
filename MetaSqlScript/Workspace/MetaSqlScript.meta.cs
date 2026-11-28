#nullable enable
using System;
using System.Collections.Generic;

namespace MetaSqlScript;

public sealed partial class SqlScript
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string SqlText { get; set; } = null!;
}

public sealed partial class MetaSqlScriptModel
{
    public static MetaSqlScriptModel CreateEmpty() => new();

    public List<SqlScript> SqlScriptList { get; set; } = new();
    public RecordCollection<SqlScript> SqlScripts => new(this, static model => model.SqlScriptList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaSqlScriptModel model,
        global::System.Func<MetaSqlScriptModel, List<T>> getRecords,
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

public static partial class MetaSqlScriptInstance
{
    public static MetaSqlScriptModel Create()
    {
        var model = MetaSqlScriptModel.CreateEmpty();

        return model;
    }
}
