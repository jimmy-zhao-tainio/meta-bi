namespace MetaDataQuality.Core;

internal static class CorpusColumnEquivalenceBuilder
{
    public static Dictionary<string, ColumnEquivalenceAggregate> BuildColumnEquivalenceAggregates(
        IReadOnlyDictionary<string, RelationshipAggregate> relationshipBySignature)
    {
        var equivalenceBySignature = new Dictionary<string, ColumnEquivalenceAggregate>(StringComparer.Ordinal);
        foreach (var relationship in relationshipBySignature.Values
                     .OrderBy(item => item.RelationshipSignature, StringComparer.Ordinal))
        {
            foreach (var pattern in relationship.Patterns.Values
                         .OrderBy(item => item.CanonicalPatternSignature, StringComparer.Ordinal))
            {
                foreach (var observation in pattern.Observations
                             .OrderBy(static item => item.TransformScriptName, StringComparer.OrdinalIgnoreCase)
                             .ThenBy(static item => item.OccurrenceId, StringComparer.Ordinal))
                {
                    if (string.IsNullOrWhiteSpace(observation.LeftObjectName)
                        || string.IsNullOrWhiteSpace(observation.RightObjectName))
                    {
                        continue;
                    }

                    var seenSignatures = new HashSet<string>(StringComparer.Ordinal);
                    foreach (var pair in observation.DirectionalPairs)
                    {
                        var leftNode = $"{observation.LeftObjectName}.{pair.Left}";
                        var rightNode = $"{observation.RightObjectName}.{pair.Right}";

                        var sideA = leftNode;
                        var sideB = rightNode;
                        if (string.CompareOrdinal(sideA, sideB) > 0)
                        {
                            (sideA, sideB) = (sideB, sideA);
                        }

                        var signature =
                            $"{sideA}|{sideB}";
                        if (!seenSignatures.Add(signature))
                        {
                            continue;
                        }

                        if (!equivalenceBySignature.TryGetValue(signature, out var aggregate))
                        {
                            aggregate = new ColumnEquivalenceAggregate(signature, sideA, sideB);
                            equivalenceBySignature.Add(signature, aggregate);
                        }

                        aggregate.Register(new ColumnEquivalenceObservation(
                            observation.OccurrenceId,
                            observation.TransformScriptId,
                            observation.TransformScriptName,
                            observation.RelationshipSignature));
                    }
                }
            }
        }

        return equivalenceBySignature;
    }
}
