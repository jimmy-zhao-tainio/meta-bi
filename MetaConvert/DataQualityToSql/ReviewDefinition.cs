using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using MetaDataQuality;
using MetaDataQuality.Core;

namespace MetaConvert.DataQualityToSql;

public sealed partial class DataQualityToSqlConverter
{
    private static RegisteredCheck[] IncludeReviewDefinitionHashes(MetaDataQualityModel model, RegisteredCheck[] checks)
    {
        var kinds = MetaDataQualityCandidateKindMap.Resolve(model);
        var patternDefinitions = PatternReviewDefinitions(model);
        return checks.Select(check =>
        {
            if (!kinds.TryGetValue(check.Id, out var kind))
                return check;

            var purpose = GeneratedPurpose(check);
            // The executable detail query defines the measured population and suspect rows.
            // Pattern-review SQL is a presentation of modeled evidence, including run-local IDs
            // and corpus counts. Use the actual comparison for that family of checks.
            string[]? definition = purpose == "Generated measurement"
                ? [check.DetailSql, check.PerInputRow ? "per input row" : "grouped"]
                : patternDefinitions.GetValueOrDefault(check.Id);
            return definition is null ? check : check with
            {
                ReviewDefinitionHash = HashReviewDefinition(["MetaDQ review definition v1", kind, purpose, .. definition]),
            };
        }).ToArray();
    }

    private static Dictionary<string, string[]> PatternReviewDefinitions(MetaDataQualityModel model)
    {
        return model.MinorityJoinPatternList.Select(row => (row.DataQualityCandidate.Id, Definition: Compare(row.DominantPattern, row.OutlierPattern)))
            .Concat(model.IncompleteCompositeJoinList.Select(row => (row.DataQualityCandidate.Id, Definition: Compare(row.DominantPattern, row.OutlierPattern))))
            .Concat(model.SuspiciousExtraJoinPredicateList.Select(row => (row.DataQualityCandidate.Id, Definition: Compare(row.DominantPattern, row.OutlierPattern))))
            .Concat(model.MissingCommonFilterList.Select(row => (row.DataQualityCandidate.Id, Definition:
                new[] { row.BaseObjectName, row.CommonPredicateSignature }.Concat(Compare(row.DominantPattern, row.OutlierPattern)).ToArray())))
            .Concat(model.MinorityColumnEquivalenceList.Select(row => (row.DataQualityCandidate.Id, Definition:
                new[] { row.DominantEquivalence.CanonicalUndirectedSignature, row.OutlierEquivalence.CanonicalUndirectedSignature })))
            .Concat(model.InnerJoinAgainstUsuallyOptionalRelationshipList.Select(row => (row.DataQualityCandidate.Id, Definition: Describe(row.CorpusRelationshipPattern))))
            .Concat(model.LeftJoinAgainstUsuallyMandatoryRelationshipList.Select(row => (row.DataQualityCandidate.Id, Definition: Describe(row.CorpusRelationshipPattern))))
            .Concat(model.ImpliedJoinFanoutRiskList.Select(row => (row.DataQualityCandidate.Id, Definition: Describe(row.DominantPattern))))
            .Concat(model.ImpliedOutputDuplicateRiskList.Select(row => (row.DataQualityCandidate.Id, Definition: Describe(row.DominantPattern))))
            .ToDictionary(row => row.Id, row => row.Definition, StringComparer.Ordinal);
    }

    private static string[] Compare(CorpusRelationshipPattern dominant, CorpusRelationshipPattern outlier)
        => [.. Describe(dominant), .. Describe(outlier)];

    private static string[] Describe(CorpusRelationshipPattern pattern) =>
    [
        pattern.CorpusRelationship.CanonicalSideAObjectName,
        pattern.CorpusRelationship.CanonicalSideBObjectName,
        pattern.CanonicalKeyPartSetSignature,
        pattern.RepresentativeDirectionalSignature,
    ];

    private static string HashReviewDefinition(IEnumerable<string> fields)
    {
        var input = new StringBuilder();
        foreach (var field in fields)
            input.Append(field.Length.ToString(CultureInfo.InvariantCulture)).Append(':').Append(field);

        return System.Convert.ToHexString(SHA256.HashData(Encoding.Unicode.GetBytes(input.ToString())));
    }

    private static string SqlHash(string? hash) => hash is null ? "NULL" : "0x" + hash;
}
