using MetaDataQuality;

namespace MetaDataQuality.Core;

public static class MetaDataQualityCandidateKindMap
{
    internal sealed record Family(
        string Kind,
        string Label,
        Func<MetaDataQualityModel, IEnumerable<DataQualityCandidate>> Candidates,
        int DisplayOrder = 100);

    private static readonly Family[] Families =
    [
        new(CandidateKinds.ForcedUniqueness, "Multiple rows per retained key",
            static model => model.ForcedUniquenessList.Select(row => row.DataQualityCandidate)),
        new(CandidateKinds.NonDeterministicRowSelection, "Ambiguous retained row",
            static model => model.NonDeterministicRowSelectionList.Select(row => row.DataQualityCandidate)),
        new(CandidateKinds.ConflictingDiscardedValues, "Conflicting values in reduced groups",
            static model => model.ConflictingDiscardedValuesList.Select(row => row.DataQualityCandidate)),
        new(CandidateKinds.JoinOrphan, "Missing referenced rows",
            static model => model.JoinOrphanList.Select(row => row.DataQualityCandidate), 1),
        new(CandidateKinds.OuterJoinNullExpansion, "Unexpected NULLs from outer joins",
            static model => model.OuterJoinNullExpansionList.Select(row => row.DataQualityCandidate), 3),
        new(CandidateKinds.JoinMultiplicityExplosion, "Row multiplication",
            static model => model.JoinMultiplicityExplosionList.Select(row => row.DataQualityCandidate), 0),
        new(CandidateKinds.OutputDuplicateRisk, "Duplicate output rows",
            static model => model.OutputDuplicateRiskList.Select(row => row.DataQualityCandidate), 2),
        new(CandidateKinds.MinorityJoinPattern, "Minority join pattern",
            static model => model.MinorityJoinPatternList.Select(row => row.DataQualityCandidate), 4),
        new(CandidateKinds.IncompleteCompositeJoin, "Incomplete composite join",
            static model => model.IncompleteCompositeJoinList.Select(row => row.DataQualityCandidate), 5),
        new(CandidateKinds.SuspiciousExtraJoinPredicate, "Suspicious extra join predicate",
            static model => model.SuspiciousExtraJoinPredicateList.Select(row => row.DataQualityCandidate), 6),
        new(CandidateKinds.MissingCommonFilter, "Missing common filter",
            static model => model.MissingCommonFilterList.Select(row => row.DataQualityCandidate), 7),
        new(CandidateKinds.MinorityColumnEquivalence, "Minority column equivalence",
            static model => model.MinorityColumnEquivalenceList.Select(row => row.DataQualityCandidate), 8),
        new(CandidateKinds.InnerJoinAgainstUsuallyOptionalRelationship, "Inner join against usually optional side",
            static model => model.InnerJoinAgainstUsuallyOptionalRelationshipList.Select(row => row.DataQualityCandidate), 9),
        new(CandidateKinds.LeftJoinAgainstUsuallyMandatoryRelationship, "Left join against usually mandatory side",
            static model => model.LeftJoinAgainstUsuallyMandatoryRelationshipList.Select(row => row.DataQualityCandidate), 10),
        new(CandidateKinds.ImpliedForeignKeyMissingReference, "Implied missing referenced rows",
            static model => model.ImpliedForeignKeyMissingReferenceList.Select(row => row.DataQualityCandidate), 11),
        new(CandidateKinds.ImpliedUniqueKeyViolation, "Implied unique-key violation",
            static model => model.ImpliedUniqueKeyViolationList.Select(row => row.DataQualityCandidate), 12),
        new(CandidateKinds.ImpliedJoinFanoutRisk, "Implied join fanout risk",
            static model => model.ImpliedJoinFanoutRiskList.Select(row => row.DataQualityCandidate), 13),
        new(CandidateKinds.ImpliedOutputDuplicateRisk, "Implied output duplicate risk",
            static model => model.ImpliedOutputDuplicateRiskList.Select(row => row.DataQualityCandidate), 14),
    ];

    private static readonly Dictionary<string, Family> ByKind = Families.ToDictionary(family => family.Kind, StringComparer.Ordinal);

    internal static IEnumerable<string> KnownKinds => ByKind.Keys;

    internal static Family GetFamily(string kind) => ByKind[kind];

    public static IReadOnlyDictionary<string, string> Resolve(MetaDataQualityModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        var map = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var family in Families)
        {
            foreach (var candidate in family.Candidates(model))
            {
                if (!string.IsNullOrWhiteSpace(candidate.Id))
                    map[candidate.Id] = family.Kind;
            }
        }
        return map;
    }
}
