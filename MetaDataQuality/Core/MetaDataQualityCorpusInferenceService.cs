using MetaDataQuality;

namespace MetaDataQuality.Core;

public sealed class MetaDataQualityCorpusInferenceService
{
    public void Apply(
        MetaDataQualityModel model,
        CorpusInferenceOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(model);
        ClearInferences(model);

        var corpus = new CorpusObservationBuilder(model);
        if (corpus.Relationships.Count == 0) return;

        var ids = new CorpusInferenceIdAllocator(model);
        var relationships = CorpusPatternMaterializer.Materialize(model, corpus.Relationships, ids);
        var columns = CorpusColumnEquivalenceMaterializer.Materialize(model, corpus.ColumnEquivalences, ids);
        new CorpusCandidateEmitter(model, options ?? CorpusInferenceOptions.Conservative, ids).Emit(relationships, columns);
    }

    private static void ClearInferences(MetaDataQualityModel model)
    {
        // Retire inferred checks and their links with the evidence that justified them.
        var previousCandidates = model.DataQualityCandidateEvidenceList.Select(row => row.DataQualityCandidate).ToHashSet();
        previousCandidates.ExceptWith(model.JoinOrphanList.Select(row => row.DataQualityCandidate));
        previousCandidates.ExceptWith(model.JoinMultiplicityExplosionList.Select(row => row.DataQualityCandidate));
        previousCandidates.ExceptWith(model.OuterJoinNullExpansionList.Select(row => row.DataQualityCandidate));
        previousCandidates.ExceptWith(model.OutputDuplicateRiskList.Select(row => row.DataQualityCandidate));
        model.DataQualityCandidateJoinPatternLinkList.RemoveAll(link => previousCandidates.Contains(link.DataQualityCandidate));
        model.GenerationExclusionList.RemoveAll(link => previousCandidates.Contains(link.DataQualityCandidate));
        model.DataQualityCandidateList.RemoveAll(previousCandidates.Contains);

        model.CorpusRelationshipList.Clear();
        model.CorpusRelationshipPatternList.Clear();
        model.CorpusRelationshipPatternOccurrenceLinkList.Clear();
        model.CorpusColumnEquivalenceList.Clear();
        model.CorpusColumnEquivalenceOccurrenceLinkList.Clear();
        model.JoinOutlierList.Clear();
        model.DataQualityCandidateEvidenceList.Clear();
        model.MinorityJoinPatternList.Clear();
        model.IncompleteCompositeJoinList.Clear();
        model.SuspiciousExtraJoinPredicateList.Clear();
        model.MissingCommonFilterList.Clear();
        model.MinorityColumnEquivalenceList.Clear();
        model.InnerJoinAgainstUsuallyOptionalRelationshipList.Clear();
        model.LeftJoinAgainstUsuallyMandatoryRelationshipList.Clear();
        model.ImpliedForeignKeyMissingReferenceList.Clear();
        model.ImpliedUniqueKeyViolationList.Clear();
        model.ImpliedJoinFanoutRiskList.Clear();
        model.ImpliedOutputDuplicateRiskList.Clear();
    }
}
