using MetaDataQuality;

namespace MetaDataQuality.Core;

internal static class CorpusObservationBuilder
{
    public static Dictionary<string, RelationshipAggregate> BuildRelationshipAggregates(
        IReadOnlyList<JoinPatternOccurrence> occurrences,
        IReadOnlyDictionary<string, JoinPattern> joinPatternById,
        IReadOnlyDictionary<string, JoinPatternKeyPart[]> keyPartsByPatternId)
    {
        var relationshipBySignature = new Dictionary<string, RelationshipAggregate>(StringComparer.Ordinal);
        foreach (var occurrence in occurrences
                     .OrderBy(item => item.TransformScriptName, StringComparer.OrdinalIgnoreCase)
                     .ThenBy(item => item.Id, StringComparer.Ordinal))
        {
            if (!joinPatternById.TryGetValue(occurrence.JoinPattern.Id, out var joinPattern))
            {
                continue;
            }

            if (!TryBuildOccurrenceObservation(
                    occurrence,
                    joinPattern,
                    keyPartsByPatternId,
                    out var observation))
            {
                continue;
            }

            if (!relationshipBySignature.TryGetValue(observation.RelationshipSignature, out var relationship))
            {
                relationship = new RelationshipAggregate(
                    observation.RelationshipSignature,
                    observation.CanonicalSideAObjectName,
                    observation.CanonicalSideBObjectName);
                relationshipBySignature.Add(observation.RelationshipSignature, relationship);
            }

            relationship.Register(observation);
        }

        return relationshipBySignature;
    }

    private static bool TryBuildOccurrenceObservation(
        JoinPatternOccurrence occurrence,
        JoinPattern joinPattern,
        IReadOnlyDictionary<string, JoinPatternKeyPart[]> keyPartsByPatternId,
        out OccurrenceObservation observation)
    {
        observation = default!;
        if (!keyPartsByPatternId.TryGetValue(joinPattern.Id, out var keyParts) || keyParts.Length == 0)
        {
            return false;
        }

        var leftObjectName = keyParts[0].FirstJoinInputObjectName;
        var rightObjectName = keyParts[0].SecondJoinInputObjectName;
        if (string.IsNullOrEmpty(leftObjectName) || string.IsNullOrEmpty(rightObjectName)
            || !int.TryParse(joinPattern.EqualityPredicateCount, out var expectedParts)
            || keyParts.Length != expectedParts
            || keyParts.Any(part => part.FirstJoinInputObjectName != leftObjectName
                || part.SecondJoinInputObjectName != rightObjectName
                || string.IsNullOrEmpty(part.FirstJoinInputColumnName)
                || string.IsNullOrEmpty(part.SecondJoinInputColumnName)))
        {
            return false;
        }

        // Only complete physical comparisons reach this builder. Expression displays and
        // physical leaves of derived inputs are provenance, never relationship endpoints.
        var pairs = keyParts.Select(part => (
            Left: CorpusInferenceNormalization.FormatIdentifierPart(part.FirstJoinInputColumnName!),
            Right: CorpusInferenceNormalization.FormatIdentifierPart(part.SecondJoinInputColumnName!))).ToArray();
        var forward = OrderedPairs(pairs.Select(pair => $"{pair.Left}={pair.Right}"));
        var reverse = OrderedPairs(pairs.Select(pair => $"{pair.Right}={pair.Left}"));
        var order = string.CompareOrdinal(leftObjectName, rightObjectName);
        var swap = order > 0 || (order == 0 &&
            string.CompareOrdinal(string.Join("&", reverse), string.Join("&", forward)) < 0);
        var (sideA, sideB) = swap ? (rightObjectName, leftObjectName) : (leftObjectName, rightObjectName);
        var canonicalPairs = swap ? reverse : forward;
        var relationshipSignature = $"{sideA}|{sideB}";
        var patternSignature = string.Join("&", canonicalPairs);
        var directionalSignature = $"{leftObjectName}->{rightObjectName}|{string.Join("&", forward)}";

        observation = new OccurrenceObservation(
            occurrence.Id,
            occurrence.TransformScriptId,
            occurrence.TransformScriptName,
            joinPattern.Id,
            joinPattern.QualifiedJoinType ?? string.Empty,
            leftObjectName,
            rightObjectName,
            sideA,
            sideB,
            relationshipSignature,
            patternSignature,
            directionalSignature,
            canonicalPairs.ToHashSet(StringComparer.Ordinal),
            pairs);
        return true;
    }

    private static string[] OrderedPairs(IEnumerable<string> pairs) =>
        pairs.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
}
