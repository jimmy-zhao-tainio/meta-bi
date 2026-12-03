using MetaDataQuality;

namespace MetaDataQuality.Core;

public sealed class MetaDataQualityPromotionService
{
    public MetaDataQualityPromotionResult Promote(
        MetaDataQualityModel model,
        IReadOnlyList<string> candidateIds,
        bool promoteAll,
        IReadOnlyList<string> candidateKinds)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(candidateIds);
        ArgumentNullException.ThrowIfNull(candidateKinds);

        var byId = model.DataQualityCandidateList.ToDictionary(candidate => candidate.Id, StringComparer.Ordinal);
        var selected = promoteAll
            ? model.DataQualityCandidateList.ToArray()
            : candidateIds.Concat(ResolveCandidateIdsByKind(model, candidateKinds))
                .Where(id => !string.IsNullOrWhiteSpace(id)).Distinct(StringComparer.Ordinal)
                .Select(id => byId.TryGetValue(id, out var candidate)
                    ? candidate : throw new MetaDataQualityCandidateNotFoundException(id)).ToArray();
        foreach (var candidate in selected.Where(candidate => candidateIds.Contains(candidate.Id, StringComparer.Ordinal)))
        {
            if (CandidateStatuses.IsNonExecutable(candidate))
                throw new InvalidOperationException($"Cannot generate SQL for check '{candidate.Id}'. {candidate.NonExecutableReason}");
        }

        var promotedCount = 0;
        var nonExecutableCount = 0;
        foreach (var candidate in selected)
        {
            if (CandidateStatuses.IsNonExecutable(candidate))
                nonExecutableCount++;
            else if (CandidateStatuses.IsPending(candidate))
            {
                candidate.Status = CandidateStatuses.Promoted;
                promotedCount++;
            }
        }

        var totalPromoted = model.DataQualityCandidateList.Count(CandidateStatuses.IsPromoted);
        return new MetaDataQualityPromotionResult(promotedCount, totalPromoted, nonExecutableCount);
    }

    private static IEnumerable<string> ResolveCandidateIdsByKind(
        MetaDataQualityModel model,
        IReadOnlyList<string> candidateKinds)
    {
        var requestedKinds = candidateKinds
            .Where(static item => !string.IsNullOrWhiteSpace(item))
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        foreach (var candidateKind in requestedKinds)
        {
            if (!MetaDataQualityCandidateKindMap.KnownKinds.Contains(candidateKind))
            {
                throw new MetaDataQualityCandidateKindNotFoundException(candidateKind);
            }
        }

        if (requestedKinds.Length == 0)
        {
            return [];
        }

        var requestedKindSet = requestedKinds.ToHashSet(StringComparer.Ordinal);
        return MetaDataQualityCandidateKindMap.Resolve(model)
            .Where(pair => requestedKindSet.Contains(pair.Value))
            .Select(static pair => pair.Key);
    }
}

public sealed record MetaDataQualityPromotionResult(
    int PromotedThisRunCount,
    int TotalPromotedCount,
    int NonExecutableCount);

public sealed class MetaDataQualityCandidateNotFoundException : InvalidOperationException
{
    public MetaDataQualityCandidateNotFoundException(string candidateId)
        : base($"Data quality candidate id '{candidateId}' was not found.")
    {
        CandidateId = candidateId;
    }

    public string CandidateId { get; }
}

public sealed class MetaDataQualityCandidateKindNotFoundException : InvalidOperationException
{
    public MetaDataQualityCandidateKindNotFoundException(string candidateKind)
        : base($"Data quality candidate kind '{candidateKind}' was not recognized.")
    {
        CandidateKind = candidateKind;
    }

    public string CandidateKind { get; }
}
