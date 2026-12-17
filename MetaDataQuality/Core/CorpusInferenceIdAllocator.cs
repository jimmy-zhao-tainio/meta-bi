namespace MetaDataQuality.Core;

internal sealed class CorpusInferenceIdAllocator(MetaDataQualityModel model)
{
    private readonly HashSet<string> used = model.DataQualityCandidateList.Select(row => row.Id)
        .Concat(model.DataQualityCandidateJoinPatternLinkList.Select(row => row.Id))
        .ToHashSet(StringComparer.Ordinal);
    private readonly Dictionary<string, int> counters = new(StringComparer.Ordinal);

    public string Next(string prefix)
    {
        counters.TryGetValue(prefix, out var number);
        string id;
        do
        {
            id = $"{prefix}.{++number}";
        } while (!used.Add(id));
        counters[prefix] = number;
        return id;
    }
}
