using Meta.Integration;
using MetaDataQuality;

namespace MetaDataQuality.Core;

public sealed record RowReductionSituation(string Transform, string Input, string Operation, IReadOnlyList<string> CandidateIds);

public sealed class MetaDataQualityInspectionService
{
    public async Task<MetaDataQualityInspectionResult> InspectWorkspaceAsync(
        string workspaceDirectory, CancellationToken cancellationToken = default)
    {
        var path = Path.GetFullPath(workspaceDirectory);
        var model = await TypedWorkspaceModelMapper.LoadAsync(path, new MetaDataQualityWorkspaceBinding(),
            cancellationToken: cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        return Inspect(model, path);
    }

    public MetaDataQualityInspectionResult Inspect(MetaDataQualityModel model)
        => Inspect(model, Directory.GetCurrentDirectory());

    public MetaDataQualityInspectionResult Inspect(MetaDataQualityModel model, string workspaceDirectory)
    {
        ArgumentNullException.ThrowIfNull(model);

        var candidateTypes = MetaDataQualityCandidateKindMap.Resolve(model);
        var excluded = model.GenerationExclusions.Select(e => e.DataQualityCandidate).ToHashSet();
        bool Included(DataQualityCandidate check) => check.NonExecutableReason is null && !excluded.Contains(check);
        var checks = model.DataQualityCandidateList.Where(Included).ToHashSet();
        var viewFamilies = model.DataQualityCandidateList
            .Where(checks.Contains)
            .Select(candidate => CheckLabel(candidate.Id, candidateTypes))
            .GroupBy(item => item.Label, StringComparer.OrdinalIgnoreCase)
            .OrderBy(group => group.First().Order)
            .ThenBy(group => group.Key, StringComparer.OrdinalIgnoreCase)
            .Select(group => new MetaDataQualityCheckFamily(group.Key, group.Count()))
            .ToArray();

        var dominantCorpusPatternCount = model.CorpusRelationshipPatternList.Count(static row => IsTrueFlag(row.IsDominant));
        MetaDataQualityCheckSummary Summarize(IEnumerable<DataQualityCandidate> candidates)
        {
            var included = 0;
            var outsideScope = 0;
            var nonExecutable = 0;
            foreach (var check in candidates.Distinct())
            {
                if (check.NonExecutableReason is not null) nonExecutable++;
                else if (excluded.Contains(check)) outsideScope++;
                else included++;
            }
            return new(included, outsideScope, nonExecutable);
        }

        MetaDataQualityCheckSummary SummarizeFamily(string kind) =>
            Summarize(MetaDataQualityCandidateKindMap.GetFamily(kind).Candidates(model));

        var totals = Summarize(model.DataQualityCandidateList);
        return new MetaDataQualityInspectionResult(
            model.DataQualityCandidateList.Count,
            totals.CheckCount,
            totals.OutsideScope,
            viewFamilies,
            model.JoinPatternList.Count,
            new MetaDataQualityCorpusInferenceSummary(
                model.CorpusRelationshipList.Count,
                dominantCorpusPatternCount,
                model.CorpusColumnEquivalenceList.Count,
                SummarizeFamily(CandidateKinds.MinorityJoinPattern),
                SummarizeFamily(CandidateKinds.IncompleteCompositeJoin),
                SummarizeFamily(CandidateKinds.SuspiciousExtraJoinPredicate),
                SummarizeFamily(CandidateKinds.MissingCommonFilter),
                SummarizeFamily(CandidateKinds.MinorityColumnEquivalence),
                SummarizeFamily(CandidateKinds.InnerJoinAgainstUsuallyOptionalRelationship),
                SummarizeFamily(CandidateKinds.LeftJoinAgainstUsuallyMandatoryRelationship),
                SummarizeFamily(CandidateKinds.ImpliedJoinFanoutRisk),
                SummarizeFamily(CandidateKinds.ImpliedOutputDuplicateRisk)),
            BuildJoinSituations(model, checks, candidateTypes),
            model.DataQualityCandidateList.Where(c => c.NonExecutableReason is not null)
                .GroupBy(candidate => string.IsNullOrWhiteSpace(candidate.NonExecutableReason)
                    ? "No runtime comparison is available."
                    : candidate.NonExecutableReason, StringComparer.Ordinal)
                .OrderBy(group => group.Key, StringComparer.Ordinal)
                .Select(group => new NonExecutableFindingGroup(group.Key, group.OrderBy(row => row.Id, StringComparer.Ordinal)
                    .Select(row => row.Id).ToArray())).ToArray())
        {
            BindingAssessment = model.BindingAssessmentSourceList.SingleOrDefault() is { } source
                ? BindingAssessmentInspection.Read(source, workspaceDirectory) : null,
            RowReductions = BuildRowReductions(model, checks),
            UnsupportedJoinPatterns = model.JoinPatternList
                .Where(pattern => !string.IsNullOrWhiteSpace(pattern.UnsupportedReason))
                .OrderBy(pattern => pattern.Id, StringComparer.Ordinal)
                .Select(pattern => new UnsupportedJoinPatternFinding(pattern.Id, pattern.UnsupportedReason!))
                .ToArray(),
        };
    }

    private static RowReductionSituation[] BuildRowReductions(
        MetaDataQualityModel model, IReadOnlySet<DataQualityCandidate> checks)
    {
        var operations = model.RankedRowReductionList.Select(r => (r.RowReduction, Label: $"ROW_NUMBER ({r.MetaTransformScriptFunctionCallId})"))
            .Concat(model.CorrelatedTopRowReductionList.Select(r => (r.RowReduction, Label: $"TOP (1) ({r.MetaTransformScriptTopRowFilterId})")))
            .Concat(model.GroupedExtremaReductionList.Select(r => (r.RowReduction, Label: $"grouped MIN/MAX ({r.MetaTransformScriptGroupByClauseId})")))
            .ToDictionary(r => r.RowReduction, r => r.Label);

        return model.ForcedUniquenessList.Select(x => (x.RowReduction, x.DataQualityCandidate))
            .Concat(model.NonDeterministicRowSelectionList.Select(x => (x.RowReduction, x.DataQualityCandidate)))
            .Concat(model.ConflictingDiscardedValuesList.Select(x => (x.RowReduction, x.DataQualityCandidate)))
            .Where(x => checks.Contains(x.DataQualityCandidate))
            .GroupBy(x => x.RowReduction)
            .OrderBy(g => g.Key.TransformScriptName, StringComparer.Ordinal)
            .ThenBy(g => g.Key.Id, StringComparer.Ordinal)
            .Select(g => new RowReductionSituation(
                g.Key.TransformScriptName,
                g.Key.InputName,
                operations.GetValueOrDefault(g.Key, g.Key.MetaTransformScriptQuerySpecificationId),
                g.Select(x => x.DataQualityCandidate.Id).Order(StringComparer.Ordinal).ToArray()))
            .ToArray();
    }

    private static (string Label, int Order) CheckLabel(string id, IReadOnlyDictionary<string, string> candidateTypes)
    {
        if (!candidateTypes.TryGetValue(id, out var kind)) return ("(untyped)", 100);
        var family = MetaDataQualityCandidateKindMap.GetFamily(kind);
        return (family.Label, family.DisplayOrder);
    }

    private static string FormatQualifiedJoinType(string? value) => value switch
    {
        "LeftOuter" => "Left Outer",
        "RightOuter" => "Right Outer",
        "FullOuter" => "Full Outer",
        _ => string.IsNullOrWhiteSpace(value) ? "(unspecified)" : value,
    };

    private static MetaDataQualityJoinSituation[] BuildJoinSituations(
        MetaDataQualityModel model,
        IReadOnlySet<DataQualityCandidate> checks,
        IReadOnlyDictionary<string, string> candidateTypes)
    {
        var occurrences = model.JoinPatternOccurrenceList.ToLookup(row => row.JoinPattern);
        var tables = model.JoinPatternOccurrenceBaseTableList.ToLookup(row => row.JoinPatternOccurrence);
        var keyParts = model.JoinPatternKeyPartList.ToLookup(row => row.JoinPattern);
        var links = model.DataQualityCandidateJoinPatternLinkList
            .Where(link => checks.Contains(link.DataQualityCandidate))
            .ToLookup(link => link.JoinPattern, link => link.DataQualityCandidate.Id);

        var result = new List<MetaDataQualityJoinSituation>();
        foreach (var pattern in model.JoinPatternList
                     .Where(links.Contains)
                     .OrderBy(item => FormatQualifiedJoinType(item.QualifiedJoinType), StringComparer.OrdinalIgnoreCase)
                     .ThenBy(item => item.CanonicalSignature, StringComparer.Ordinal))
        {
            var anchor = occurrences[pattern]
                .OrderBy(item => item.TransformScriptName, StringComparer.OrdinalIgnoreCase)
                .ThenBy(item => item.QualifiedJoinId, StringComparer.Ordinal)
                .FirstOrDefault();

            var description = "Unknown table joined with unknown table";
            if (anchor is not null)
            {
                var left = FormatTableSide(tables[anchor], anchor.FirstTableReferenceId, "(unknown left)");
                var right = FormatTableSide(tables[anchor], anchor.SecondTableReferenceId, "(unknown right)");
                description = $"{left} joined with {right}";
            }

            var candidateIds = links[pattern].Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
            var labels = candidateIds.Select(id => CheckLabel(id, candidateTypes))
                .OrderBy(item => item.Order)
                .ThenBy(item => item.Label, StringComparer.OrdinalIgnoreCase)
                .Select(item => item.Label)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
            result.Add(new MetaDataQualityJoinSituation(
                description, ResolveJoinOnText(keyParts[pattern]), FormatQualifiedJoinType(pattern.QualifiedJoinType),
                labels, candidateIds));
        }

        return result.OrderByDescending(item => item.CandidateIds.Length)
            .ThenBy(item => item.JoinDescription, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private static string ResolveJoinOnText(IEnumerable<JoinPatternKeyPart> keyParts)
    {
        var parts = keyParts
            .OrderBy(row => CorpusInferenceNormalization.ParseOrdinalOrMax(row.Ordinal))
            .Select(row =>
            {
                var left = FormatExpressionDisplay(string.IsNullOrWhiteSpace(row.FirstExpressionDisplay) ? row.FirstExpressionId : row.FirstExpressionDisplay);
                var right = FormatExpressionDisplay(string.IsNullOrWhiteSpace(row.SecondExpressionDisplay) ? row.SecondExpressionId : row.SecondExpressionDisplay);
                return $"{left} = {right}";
            });
        var text = string.Join("; ", parts);
        return text.Length == 0 ? "(no equality predicates captured)" : text;
    }

    private static string FormatExpressionDisplay(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "(scalar expression)";
        }

        var trimmed = value.Trim();
        if (trimmed.StartsWith("ScalarExpression:", StringComparison.OrdinalIgnoreCase))
        {
            return "(scalar expression)";
        }

        const int maxLength = 120;
        if (trimmed.Length <= maxLength)
        {
            return trimmed;
        }

        return $"{trimmed[..58]}...{trimmed[^58..]}";
    }

    private static string FormatTableSide(
        IEnumerable<JoinPatternOccurrenceBaseTable> tables, string? inputReferenceId, string emptyText)
    {
        var names = tables.Where(row => row.JoinInputTableReferenceId == inputReferenceId)
            .Select(row => row.BaseObjectName)
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        if (names.Length == 0) return emptyText;

        const int maxVisibleTables = 3;
        return names.Length <= maxVisibleTables
            ? string.Join(", ", names)
            : $"{string.Join(", ", names.Take(maxVisibleTables))}, ... (+{names.Length - maxVisibleTables})";
    }

    private static bool IsTrueFlag(string value) =>
        string.Equals(value?.Trim(), "true", StringComparison.OrdinalIgnoreCase);
}

public sealed record MetaDataQualityInspectionResult(
    int CandidateCount,
    int CheckCount,
    int OutsideScopeCount,
    IReadOnlyList<MetaDataQualityCheckFamily> CheckFamilies,
    int RelationshipSituationCount,
    MetaDataQualityCorpusInferenceSummary CorpusInference,
    IReadOnlyList<MetaDataQualityJoinSituation> CheckSituations,
    IReadOnlyList<NonExecutableFindingGroup> NonExecutableFindings)
{
    public BindingAssessmentInspection? BindingAssessment { get; init; }
    public IReadOnlyList<RowReductionSituation> RowReductions { get; init; } = [];
    public IReadOnlyList<UnsupportedJoinPatternFinding> UnsupportedJoinPatterns { get; init; } = [];
}

public sealed record NonExecutableFindingGroup(string Reason, IReadOnlyList<string> CandidateIds);

public sealed record UnsupportedJoinPatternFinding(string JoinPatternId, string Reason);

public sealed record MetaDataQualityCheckFamily(
    string Label,
    int Count);

public sealed record MetaDataQualityCorpusInferenceSummary(
    int RelationshipCount,
    int DominantRelationshipPatternCount,
    int ColumnEquivalenceEdgeCount,
    MetaDataQualityCheckSummary MinorityJoinPattern,
    MetaDataQualityCheckSummary IncompleteComposite,
    MetaDataQualityCheckSummary SuspiciousExtraPredicate,
    MetaDataQualityCheckSummary MissingCommonFilter,
    MetaDataQualityCheckSummary MinorityColumnEquivalence,
    MetaDataQualityCheckSummary InnerAgainstUsuallyOptional,
    MetaDataQualityCheckSummary LeftAgainstUsuallyMandatory,
    MetaDataQualityCheckSummary ImpliedJoinFanout,
    MetaDataQualityCheckSummary ImpliedOutputDuplicate);

public sealed record MetaDataQualityJoinSituation(
    string JoinDescription,
    string JoinCondition,
    string JoinType,
    string[] ViewLabels,
    string[] CandidateIds);

public sealed record MetaDataQualityCheckSummary(int CheckCount, int OutsideScope, int NonExecutable)
{
    public int Total => CheckCount + OutsideScope + NonExecutable;
}
