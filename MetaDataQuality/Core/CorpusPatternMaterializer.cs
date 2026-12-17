using System.Globalization;
using MetaDataQuality;

namespace MetaDataQuality.Core;

internal static class CorpusPatternMaterializer
{
    public static List<MaterializedRelationship> Materialize(
        MetaDataQualityModel model,
        IReadOnlyCollection<RelationshipAggregate> aggregates,
        CorpusInferenceIdAllocator ids)
    {
        var materializedRelationships = new List<MaterializedRelationship>();
        foreach (var relationship in aggregates
                     .OrderBy(item => item.RelationshipSignature, StringComparer.Ordinal))
        {
            var relationshipId = ids.Next("CorpusRelationship");
            var relationshipRow = new CorpusRelationship
            {
                Id = relationshipId,
                CanonicalUndirectedSignature = relationship.RelationshipSignature,
                CanonicalSideAObjectName = relationship.CanonicalSideAObjectName,
                CanonicalSideBObjectName = relationship.CanonicalSideBObjectName,
                OccurrenceCount = relationship.OccurrenceCount.ToString(CultureInfo.InvariantCulture),
                TransformCount = relationship.TransformScriptIds.Count.ToString(CultureInfo.InvariantCulture),
            };
            model.CorpusRelationshipList.Add(relationshipRow);

            var patternRows = new List<MaterializedPattern>();
            foreach (var pattern in relationship.Patterns.Values
                         .OrderBy(item => item.CanonicalPatternSignature, StringComparer.Ordinal))
            {
                var patternId = ids.Next("CorpusRelationshipPattern");
                var ratio = pattern.Observations.Count / (double)relationship.OccurrenceCount;
                var patternRow = new CorpusRelationshipPattern
                {
                    Id = patternId,
                    CorpusRelationship = relationshipRow,
                    CanonicalKeyPartSetSignature = pattern.CanonicalPatternSignature,
                    RepresentativeDirectionalSignature = pattern.RepresentativeDirectionalSignature,
                    KeyPartCount = pattern.KeyParts.Count.ToString(CultureInfo.InvariantCulture),
                    OccurrenceCount = pattern.Observations.Count.ToString(CultureInfo.InvariantCulture),
                    TransformCount = pattern.TransformScriptIds.Count.ToString(CultureInfo.InvariantCulture),
                    OccurrenceRatio = CorpusInferenceNormalization.FormatRatio(ratio),
                    IsDominant = "false",
                };
                model.CorpusRelationshipPatternList.Add(patternRow);

                foreach (var observation in pattern.Observations)
                {
                    var occurrenceLinkId = ids.Next("CorpusRelationshipPatternOccurrenceLink");
                    model.CorpusRelationshipPatternOccurrenceLinkList.Add(new CorpusRelationshipPatternOccurrenceLink
                    {
                        Id = occurrenceLinkId,
                        CorpusRelationshipPattern = patternRow,
                        JoinPatternOccurrence = observation.Occurrence,
                    });
                }

                patternRows.Add(new MaterializedPattern(patternRow, pattern));
            }

            materializedRelationships.Add(new MaterializedRelationship(relationshipRow, relationship, patternRows));
        }

        return materializedRelationships;
    }
}
