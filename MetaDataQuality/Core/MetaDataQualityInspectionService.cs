using MetaDataQuality;

namespace MetaDataQuality.Core;

public sealed record RowReductionSituation(string Transform, string Input, string Operation, IReadOnlyList<string> CandidateIds);

public sealed class MetaDataQualityInspectionService
{
    public MetaDataQualityInspectionResult Inspect(MetaDataQualityModel model)
        => Inspect(model, Directory.GetCurrentDirectory());

    public MetaDataQualityInspectionResult Inspect(MetaDataQualityModel model, string workspaceDirectory)
    {
        ArgumentNullException.ThrowIfNull(model);

        var candidateTypes = MetaDataQualityCandidateKindMap.Resolve(model);
        var reductionOperations = model.RankedRowReductionList.Select(r => (r.RowReduction.Id, Label: $"ROW_NUMBER ({r.MetaTransformScriptFunctionCallId})"))
            .Concat(model.CorrelatedTopRowReductionList.Select(r => (r.RowReduction.Id, $"TOP (1) ({r.MetaTransformScriptTopRowFilterId})")))
            .Concat(model.GroupedExtremaReductionList.Select(r => (r.RowReduction.Id, $"grouped MIN/MAX ({r.MetaTransformScriptGroupByClauseId})")))
            .ToDictionary(r => r.Item1, r => r.Item2, StringComparer.Ordinal);
        var candidateById = model.DataQualityCandidateList.ToDictionary(item => item.Id, StringComparer.Ordinal);
        var occurrencesByPatternId = model.JoinPatternOccurrenceList
            .GroupBy(item => item.JoinPattern.Id, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.ToArray(), StringComparer.Ordinal);
        var baseTablesByOccurrenceId = model.JoinPatternOccurrenceBaseTableList
            .GroupBy(item => item.JoinPatternOccurrence.Id, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.ToArray(), StringComparer.Ordinal);
        var keyPartsByPatternId = model.JoinPatternKeyPartList
            .GroupBy(item => item.JoinPattern.Id, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.ToArray(), StringComparer.Ordinal);
        var candidateIdsByPattern = model.DataQualityCandidateJoinPatternLinkList
            .GroupBy(item => item.JoinPattern.Id, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.Select(item => item.DataQualityCandidate.Id).Distinct(StringComparer.Ordinal).ToArray(), StringComparer.Ordinal);
        var situations = BuildJoinSituations(
            model,
            candidateById,
            candidateTypes,
            occurrencesByPatternId,
            baseTablesByOccurrenceId,
            keyPartsByPatternId,
            candidateIdsByPattern);
        var pendingSituations = situations
            .Where(static item => item.WaitingCount > 0)
            .OrderByDescending(static item => item.WaitingCount)
            .ThenBy(static item => item.JoinDescription, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        var viewFamilies = model.DataQualityCandidateList
            .Where(item => !CandidateStatuses.IsNonExecutable(item))
            .Select(item => candidateTypes.TryGetValue(item.Id, out var kind) ? kind : "(untyped)")
            .Select(ToHumanCheckLabel)
            .GroupBy(static label => label, StringComparer.OrdinalIgnoreCase)
            .OrderBy(group => CheckLabelSortOrder(group.Key))
            .ThenBy(static group => group.Key, StringComparer.OrdinalIgnoreCase)
            .Select(group => new MetaDataQualityCheckFamily(group.Key, group.Count()))
            .ToArray();
        var dominantCorpusPatternCount = model.CorpusRelationshipPatternList.Count(static row => IsTrueFlag(row.IsDominant));
        var minoritySummary = SummarizeCandidateStatuses(
            model.MinorityJoinPatternList.Select(static row => row.DataQualityCandidate.Id),
            candidateById);
        var incompleteSummary = SummarizeCandidateStatuses(
            model.IncompleteCompositeJoinList.Select(static row => row.DataQualityCandidate.Id),
            candidateById);
        var extraSummary = SummarizeCandidateStatuses(
            model.SuspiciousExtraJoinPredicateList.Select(static row => row.DataQualityCandidate.Id),
            candidateById);
        var missingCommonFilterSummary = SummarizeCandidateStatuses(
            model.MissingCommonFilterList.Select(static row => row.DataQualityCandidate.Id),
            candidateById);
        var minorityColumnEquivalenceSummary = SummarizeCandidateStatuses(
            model.MinorityColumnEquivalenceList.Select(static row => row.DataQualityCandidate.Id),
            candidateById);
        var innerAgainstOptionalSummary = SummarizeCandidateStatuses(
            model.InnerJoinAgainstUsuallyOptionalRelationshipList.Select(static row => row.DataQualityCandidate.Id),
            candidateById);
        var leftAgainstMandatorySummary = SummarizeCandidateStatuses(
            model.LeftJoinAgainstUsuallyMandatoryRelationshipList.Select(static row => row.DataQualityCandidate.Id),
            candidateById);
        var impliedJoinFanoutSummary = SummarizeCandidateStatuses(
            model.ImpliedJoinFanoutRiskList.Select(static row => row.DataQualityCandidate.Id),
            candidateById);
        var impliedOutputDuplicateSummary = SummarizeCandidateStatuses(
            model.ImpliedOutputDuplicateRiskList.Select(static row => row.DataQualityCandidate.Id),
            candidateById);

        return new MetaDataQualityInspectionResult(
            model.DataQualityCandidateList.Count,
            model.DataQualityCandidateList.Count(CandidateStatuses.IsPromoted),
            model.DataQualityCandidateList.Count(CandidateStatuses.IsPending),
            viewFamilies,
            situations.Count,
            new MetaDataQualityCorpusInferenceSummary(
                model.CorpusRelationshipList.Count,
                dominantCorpusPatternCount,
                model.CorpusColumnEquivalenceList.Count,
                minoritySummary,
                incompleteSummary,
                extraSummary,
                missingCommonFilterSummary,
                minorityColumnEquivalenceSummary,
                innerAgainstOptionalSummary,
                leftAgainstMandatorySummary,
                impliedJoinFanoutSummary,
                impliedOutputDuplicateSummary),
            pendingSituations,
            model.DataQualityCandidateList.Where(CandidateStatuses.IsNonExecutable)
                .GroupBy(candidate => string.IsNullOrWhiteSpace(candidate.NonExecutableReason)
                    ? "No runtime comparison is available."
                    : candidate.NonExecutableReason, StringComparer.Ordinal)
                .OrderBy(group => group.Key, StringComparer.Ordinal)
                .Select(group => new NonExecutableFindingGroup(group.Key, group.OrderBy(row => row.Id, StringComparer.Ordinal)
                    .Select(row => row.Id).ToArray())).ToArray())
        {
            BindingAssessment = model.BindingAssessmentSourceList.SingleOrDefault() is { } source
                ? BindingAssessmentInspection.Read(source, workspaceDirectory) : null,
            RowReductions = model.ForcedUniquenessList.Select(x => (x.RowReduction, x.DataQualityCandidate))
                .Concat(model.NonDeterministicRowSelectionList.Select(x => (x.RowReduction, x.DataQualityCandidate)))
                .Concat(model.ConflictingDiscardedValuesList.Select(x => (x.RowReduction, x.DataQualityCandidate)))
                .Where(x => CandidateStatuses.IsPending(x.DataQualityCandidate))
                .GroupBy(x => x.RowReduction)
                .OrderBy(g => g.Key.TransformScriptName, StringComparer.Ordinal).ThenBy(g => g.Key.Id, StringComparer.Ordinal)
                .Select(g => new RowReductionSituation(g.Key.TransformScriptName, g.Key.InputName, reductionOperations.GetValueOrDefault(g.Key.Id, g.Key.MetaTransformScriptQuerySpecificationId),
                    g.Select(x => x.DataQualityCandidate.Id).Order(StringComparer.Ordinal).ToArray())).ToArray(),
            UnsupportedJoinPatterns = model.JoinPatternList
                .Where(pattern => !string.IsNullOrWhiteSpace(pattern.UnsupportedReason))
                .OrderBy(pattern => pattern.Id, StringComparer.Ordinal)
                .Select(pattern => new UnsupportedJoinPatternFinding(pattern.Id, pattern.UnsupportedReason!))
                .ToArray(),
        };
    }

    private static string FormatQualifiedJoinType(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "(unspecified)";
        }

        return value switch
        {
            "Inner" => "Inner",
            "LeftOuter" => "Left Outer",
            "RightOuter" => "Right Outer",
            "FullOuter" => "Full Outer",
            "Cross" => "Cross",
            _ => value,
        };
    }

    private static string[] ResolveSideTableNames(
        IReadOnlyDictionary<string, JoinPatternOccurrenceBaseTable[]> baseTablesByOccurrenceId,
        string joinPatternOccurrenceId,
        string? joinInputTableReferenceId)
    {
        if (!baseTablesByOccurrenceId.TryGetValue(joinPatternOccurrenceId, out var rows))
        {
            return [];
        }

        return rows
            .Where(row => string.Equals(row.JoinInputTableReferenceId, joinInputTableReferenceId, StringComparison.Ordinal))
            .Select(static row => row.BaseObjectName)
            .Where(static value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(static value => value, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private static string ResolveJoinOnText(
        IReadOnlyDictionary<string, JoinPatternKeyPart[]> keyPartsByPatternId,
        string joinPatternId)
    {
        if (!keyPartsByPatternId.TryGetValue(joinPatternId, out var keyParts) || keyParts.Length == 0)
        {
            return "(no equality predicates captured)";
        }

        var parts = keyParts
            .OrderBy(static row => ParseOrdinalOrMax(row.Ordinal))
            .Select(static row =>
            {
                var left = FormatExpressionDisplay(string.IsNullOrWhiteSpace(row.FirstExpressionDisplay) ? row.FirstExpressionId : row.FirstExpressionDisplay);
                var right = FormatExpressionDisplay(string.IsNullOrWhiteSpace(row.SecondExpressionDisplay) ? row.SecondExpressionId : row.SecondExpressionDisplay);
                return $"{left} = {right}";
            })
            .Where(static value => !string.IsNullOrWhiteSpace(value))
            .ToArray();
        return parts.Length == 0
            ? "(no equality predicates captured)"
            : string.Join("; ", parts);
    }

    private static int ParseOrdinalOrMax(string ordinal)
    {
        return int.TryParse(ordinal, out var parsed)
            ? parsed
            : int.MaxValue;
    }

    private static List<MetaDataQualityJoinSituation> BuildJoinSituations(
        MetaDataQualityModel model,
        IReadOnlyDictionary<string, DataQualityCandidate> candidateById,
        IReadOnlyDictionary<string, string> candidateTypes,
        IReadOnlyDictionary<string, JoinPatternOccurrence[]> occurrencesByPatternId,
        IReadOnlyDictionary<string, JoinPatternOccurrenceBaseTable[]> baseTablesByOccurrenceId,
        IReadOnlyDictionary<string, JoinPatternKeyPart[]> keyPartsByPatternId,
        IReadOnlyDictionary<string, string[]> candidateIdsByPattern)
    {
        var result = new List<MetaDataQualityJoinSituation>();
        foreach (var pattern in model.JoinPatternList
                     .OrderBy(item => FormatQualifiedJoinType(item.QualifiedJoinType), StringComparer.OrdinalIgnoreCase)
                     .ThenBy(static item => item.CanonicalSignature, StringComparer.Ordinal))
        {
            var patternId = pattern.Id;
            var occurrences = occurrencesByPatternId.TryGetValue(patternId, out var groupedOccurrences)
                ? groupedOccurrences
                : [];
            var anchor = occurrences
                .OrderBy(static item => item.TransformScriptName, StringComparer.OrdinalIgnoreCase)
                .ThenBy(static item => item.QualifiedJoinId, StringComparer.Ordinal)
                .FirstOrDefault();

            var joinDescription = "Unknown table joined with unknown table";
            if (anchor != null)
            {
                var leftTables = ResolveSideTableNames(
                    baseTablesByOccurrenceId,
                    anchor.Id,
                    anchor.FirstTableReferenceId);
                var rightTables = ResolveSideTableNames(
                    baseTablesByOccurrenceId,
                    anchor.Id,
                    anchor.SecondTableReferenceId);
                var left = FormatTableSide(leftTables, "(unknown left)");
                var right = FormatTableSide(rightTables, "(unknown right)");
                joinDescription = $"{left} joined with {right}";
            }

            var candidateIds = candidateIdsByPattern.TryGetValue(patternId, out var links)
                ? links.Where(candidateById.ContainsKey).Distinct(StringComparer.Ordinal).OrderBy(static id => id, StringComparer.Ordinal).ToArray()
                : [];
            var viewLabels = candidateIds
                .Where(id => !CandidateStatuses.IsNonExecutable(candidateById[id]))
                .Select(id => candidateTypes.TryGetValue(id, out var type) ? type : "(untyped)")
                .Select(ToHumanCheckLabel)
                .Where(static label => !string.IsNullOrWhiteSpace(label))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(CheckLabelSortOrder)
                .ThenBy(static label => label, StringComparer.OrdinalIgnoreCase)
                .ToArray();
            var pendingCandidateIds = candidateIds
                .Where(id => CandidateStatuses.IsPending(candidateById[id]))
                .ToArray();
            var waitingCount = pendingCandidateIds.Length;

            result.Add(new MetaDataQualityJoinSituation(
                joinDescription,
                ResolveJoinOnText(keyPartsByPatternId, patternId),
                FormatQualifiedJoinType(pattern.QualifiedJoinType),
                viewLabels.Length == 0 ? ["(none)"] : viewLabels,
                waitingCount,
                pendingCandidateIds));
        }

        return result;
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

    private static string FormatTableSide(IReadOnlyList<string> tableNames, string emptyText)
    {
        if (tableNames.Count == 0)
        {
            return emptyText;
        }

        const int maxVisibleTables = 3;
        if (tableNames.Count <= maxVisibleTables)
        {
            return string.Join(", ", tableNames);
        }

        return $"{string.Join(", ", tableNames.Take(maxVisibleTables))}, ... (+{tableNames.Count - maxVisibleTables})";
    }

    private static bool IsTrueFlag(string value) =>
        string.Equals(value?.Trim(), "true", StringComparison.OrdinalIgnoreCase);

    private static MetaDataQualityCandidateStatusSummary SummarizeCandidateStatuses(
        IEnumerable<string> candidateIds,
        IReadOnlyDictionary<string, DataQualityCandidate> candidateById)
    {
        var total = 0;
        var promoted = 0;
        var nonExecutable = 0;
        foreach (var candidateId in candidateIds
                     .Where(static id => !string.IsNullOrWhiteSpace(id))
                     .Distinct(StringComparer.Ordinal))
        {
            if (!candidateById.TryGetValue(candidateId, out var candidate))
            {
                continue;
            }

            total++;
            if (CandidateStatuses.IsNonExecutable(candidate))
            {
                nonExecutable++;
            }
            else if (CandidateStatuses.IsPromoted(candidate))
            {
                promoted++;
            }
        }

        return new MetaDataQualityCandidateStatusSummary(total, promoted) { NonExecutable = nonExecutable };
    }

    private static string ToHumanCheckLabel(string candidateType)
    {
        return candidateType switch
        {
            CandidateKinds.ForcedUniqueness => "Multiple rows per retained key",
            CandidateKinds.NonDeterministicRowSelection => "Ties for the retained row",
            CandidateKinds.ConflictingDiscardedValues => "Conflicting values in reduced groups",
            CandidateKinds.JoinOrphan => "Missing referenced rows",
            CandidateKinds.OuterJoinNullExpansion => "Unexpected NULLs from outer joins",
            CandidateKinds.JoinMultiplicityExplosion => "Row multiplication",
            CandidateKinds.OutputDuplicateRisk => "Duplicate output rows",
            CandidateKinds.MinorityJoinPattern => "Minority join pattern",
            CandidateKinds.IncompleteCompositeJoin => "Incomplete composite join",
            CandidateKinds.SuspiciousExtraJoinPredicate => "Suspicious extra join predicate",
            CandidateKinds.MissingCommonFilter => "Missing common filter",
            CandidateKinds.MinorityColumnEquivalence => "Minority column equivalence",
            CandidateKinds.InnerJoinAgainstUsuallyOptionalRelationship => "Inner join against usually optional side",
            CandidateKinds.LeftJoinAgainstUsuallyMandatoryRelationship => "Left join against usually mandatory side",
            CandidateKinds.ImpliedForeignKeyMissingReference => "Implied missing referenced rows",
            CandidateKinds.ImpliedUniqueKeyViolation => "Implied unique-key violation",
            CandidateKinds.ImpliedJoinFanoutRisk => "Implied join fanout risk",
            CandidateKinds.ImpliedOutputDuplicateRisk => "Implied output duplicate risk",
            _ => candidateType,
        };
    }

    private static int CheckLabelSortOrder(string label)
    {
        return label switch
        {
            "Row multiplication" => 0,
            "Missing referenced rows" => 1,
            "Duplicate output rows" => 2,
            "Unexpected NULLs from outer joins" => 3,
            "Minority join pattern" => 4,
            "Incomplete composite join" => 5,
            "Suspicious extra join predicate" => 6,
            "Missing common filter" => 7,
            "Minority column equivalence" => 8,
            "Inner join against usually optional side" => 9,
            "Left join against usually mandatory side" => 10,
            "Implied missing referenced rows" => 11,
            "Implied unique-key violation" => 12,
            "Implied join fanout risk" => 13,
            "Implied output duplicate risk" => 14,
            _ => 100,
        };
    }
}

public sealed record MetaDataQualityInspectionResult(
    int CandidateCount,
    int PromotedCount,
    int PendingCount,
    IReadOnlyList<MetaDataQualityCheckFamily> CheckFamilies,
    int RelationshipSituationCount,
    MetaDataQualityCorpusInferenceSummary CorpusInference,
    IReadOnlyList<MetaDataQualityJoinSituation> PendingSituations,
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
    MetaDataQualityCandidateStatusSummary MinorityJoinPattern,
    MetaDataQualityCandidateStatusSummary IncompleteComposite,
    MetaDataQualityCandidateStatusSummary SuspiciousExtraPredicate,
    MetaDataQualityCandidateStatusSummary MissingCommonFilter,
    MetaDataQualityCandidateStatusSummary MinorityColumnEquivalence,
    MetaDataQualityCandidateStatusSummary InnerAgainstUsuallyOptional,
    MetaDataQualityCandidateStatusSummary LeftAgainstUsuallyMandatory,
    MetaDataQualityCandidateStatusSummary ImpliedJoinFanout,
    MetaDataQualityCandidateStatusSummary ImpliedOutputDuplicate);

public sealed record MetaDataQualityJoinSituation(
    string JoinDescription,
    string JoinCondition,
    string JoinType,
    string[] ViewLabels,
    int WaitingCount,
    string[] PendingCandidateIds);

public sealed record MetaDataQualityCandidateStatusSummary(
    int Total,
    int Promoted)
{
    public int NonExecutable { get; init; }

    public int Waiting => Math.Max(Total - Promoted - NonExecutable, 0);
}
