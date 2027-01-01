namespace MetaAnalytics.Syntax;

internal static partial class SyntaxGraph
{
    // Physical storage order is irrelevant on every Meta surface.
    internal static IReadOnlyList<T> InOrder<T>(IEnumerable<T> rows, Func<T, T?> previous) where T : class
    {
        var next = new Dictionary<T, T>(ReferenceEqualityComparer.Instance);
        T? head = null;
        int count = 0;
        foreach (var row in rows)
        {
            count++;
            if (previous(row) is { } predecessor)
            {
                if (!next.TryAdd(predecessor, row))
                    throw new InvalidOperationException("Two entries follow the same predecessor.");
            }
            else if (head is null)
                head = row;
            else
                throw new InvalidOperationException("Multiple first entries in one sequence.");
        }

        var ordered = new List<T>(count);
        for (var item = head; item is not null; item = next.GetValueOrDefault(item))
        {
            if (ordered.Count == count)
                throw new InvalidOperationException("Cycle in sequence.");
            ordered.Add(item);
        }
        if (ordered.Count != count)
            throw new InvalidOperationException("Sequence contains a cycle or a predecessor outside the sequence.");
        return ordered;
    }
}
