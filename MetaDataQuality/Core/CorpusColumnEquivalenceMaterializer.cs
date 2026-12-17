using System.Globalization;
using MetaDataQuality;

namespace MetaDataQuality.Core;

internal static class CorpusColumnEquivalenceMaterializer
{
    public static List<MaterializedColumnEquivalence> Materialize(
        MetaDataQualityModel model,
        IReadOnlyCollection<ColumnEquivalenceAggregate> aggregates,
        CorpusInferenceIdAllocator ids)
    {
        var materialized = new List<MaterializedColumnEquivalence>();
        foreach (var aggregate in aggregates
                     .OrderBy(item => item.CanonicalUndirectedSignature, StringComparer.Ordinal))
        {
            var equivalenceId = ids.Next("CorpusColumnEquivalence");
            var row = new CorpusColumnEquivalence
            {
                Id = equivalenceId,
                CanonicalUndirectedSignature = aggregate.CanonicalUndirectedSignature,
                CanonicalSideAColumnName = aggregate.CanonicalSideAColumnName,
                CanonicalSideBColumnName = aggregate.CanonicalSideBColumnName,
                OccurrenceCount = aggregate.Observations.Count.ToString(CultureInfo.InvariantCulture),
                TransformCount = aggregate.TransformScriptIds.Count.ToString(CultureInfo.InvariantCulture),
            };
            model.CorpusColumnEquivalenceList.Add(row);

            foreach (var observation in aggregate.Observations)
            {
                var linkId = ids.Next("CorpusColumnEquivalenceOccurrenceLink");
                model.CorpusColumnEquivalenceOccurrenceLinkList.Add(new CorpusColumnEquivalenceOccurrenceLink
                {
                    Id = linkId,
                    CorpusColumnEquivalence = row,
                    JoinPatternOccurrence = observation.Occurrence,
                });
            }

            materialized.Add(new MaterializedColumnEquivalence(row, aggregate));
        }

        return materialized;
    }
}
