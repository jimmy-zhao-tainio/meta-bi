namespace MetaAnalytics.Script.Analysis;

// A draw assigns priorities to positions, never to member keys. Both the
// finite query binder and the deployed reports use this exact same stream.
internal static class SamplingPlan
{
    internal static IEnumerable<(int Quota, int[] Priorities)> Draw(IReadOnlyList<int> sizes, int size, int seed)
    {
        if (sizes.Count == 0 || sizes.Any(n => n <= 0) || size < 0 || seed < 0)
            throw new InvalidOperationException("Expected positive stratum sizes and non-negative sample size and seed.");
        var total = sizes.Sum();
        if (size > total)
            throw new InvalidOperationException("Requested more observations than available without replacement.");

        var products = sizes.Select(n => (long)size * n).ToArray();
        var quotas = products.Select(n => (int)(n / total)).ToArray();
        // Largest remainder, with equal remainders in order of appearance.
        foreach (var i in Enumerable.Range(0, sizes.Count)
            .OrderByDescending(i => products[i] % total).Take(size - quotas.Sum()))
            quotas[i]++;

        var random = new Random(seed);
        for (int i = 0; i < sizes.Count; i++)
        {
            var priorities = Enumerable.Range(0, sizes[i]).ToArray();
            for (int j = priorities.Length - 1; j > 0; j--)
            {
                var k = random.Next(j + 1);
                (priorities[j], priorities[k]) = (priorities[k], priorities[j]);
            }
            yield return (quotas[i], priorities);
        }
    }
}
