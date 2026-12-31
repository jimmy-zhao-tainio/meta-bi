namespace MetaAnalytics.Script;

// The provider signature fixes the order of its named inputs. The authored
// record and either engine may present the observations in a different order.
public sealed record PredictorBinding(string Input, string Role, string ResultMeasure, IReadOnlyList<string> Features);
public sealed record FeatureRow(long Key, IReadOnlyList<decimal> Values);
public sealed record PredictedValue(long Key, decimal? Value);

public sealed record PredictionTarget(string Input, string Table, string KeyColumn, string ValueColumn,
    IReadOnlyList<string> Features)
{
    // One answer, possibly missing, for each submitted identity. Never associate
    // scores by position. The host can replace a snapshot only after validation.
    public IReadOnlyList<PredictedValue> Score(IEnumerable<FeatureRow> observations,
        Func<IReadOnlyList<FeatureRow>, IEnumerable<PredictedValue>> provider)
    {
        var snapshot = observations.Select(r => new FeatureRow(r.Key, Array.AsReadOnly(r.Values.ToArray()))).ToArray();
        var remaining = new HashSet<long>();
        foreach (var row in snapshot)
            if (row.Values.Count != Features.Count || !remaining.Add(row.Key))
                throw new InvalidOperationException($"Invalid feature row for key {row.Key}.");
        if (snapshot.Length == 0) return [];
        var results = new List<PredictedValue>();
        foreach (var result in provider(Array.AsReadOnly(snapshot)))
        {
            if (!remaining.Remove(result.Key))
                throw new InvalidOperationException($"Unknown or repeated prediction key {result.Key}.");
            results.Add(result);
        }
        if (remaining.Count != 0)
            throw new InvalidOperationException("The predictor omitted an input key.");
        return results.OrderBy(r => r.Key).ToArray();
    }
}
