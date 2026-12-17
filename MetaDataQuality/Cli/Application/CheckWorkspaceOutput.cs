using MetaDataQuality.Core;

namespace MetaDataQuality.Cli.Application;

internal static class CheckWorkspaceOutput
{
    public static void Discovery(MetaDataQualityWorkspaceCreationResult result, string output, bool concise, Action<string> write)
    {
        if (concise)
        {
            write($"{result.CheckCount} discovered {(result.CheckCount == 1 ? "check" : "checks")}");
            if (result.NonExecutableCount > 0) write($"{result.NonExecutableCount} skipped. See Diagnostics.");
            if (result.BindingSkippedTransformScriptCount > 0)
                write($"Transforms excluded from check discovery: {result.BindingSkippedTransformScriptCount}");
            return;
        }
        write($"Workspace: {output}");
        write($"Checks ready for SQL: {result.CheckCount}");
        if (result.NonExecutableCount > 0) write($"Checks skipped: {result.NonExecutableCount}. Run inspect for reasons.");
        write($"Relationships captured: {result.JoinPatternOccurrenceCount}");
        if (result.BindingWorkspaceProvided)
        {
            write($"Transform scripts scanned: {result.AnalyzedTransformScriptCount}/{result.TransformScriptCount}");
            if (result.BindingSkippedTransformScriptCount > 0)
                write($"Transforms excluded from check discovery: {result.BindingSkippedTransformScriptCount}");
        }
    }

    public static void Inspection(MetaDataQualityInspectionResult result, Action<string> write,
        bool showCases, int topCases = 20, bool showCandidateIds = false)
    {
        write($"Checks ready for SQL: {result.CheckCount}");
        if (result.BindingAssessment is { } assessment)
        {
            write($"Transforms assessed: {assessment.Attempted} (validated: {assessment.Validated})");
            write($"Target contract violations: {assessment.Violations.Count}");
            write($"Assessment limitations: {assessment.Limitations.Count}");
            if (showCases)
            {
                var observations = assessment.Violations.Select(v => v.AssessmentObservation).Concat(assessment.Limitations).ToArray();
                foreach (var item in observations.Take(topCases))
                    write($"  {item.TransformAssessment.TransformScriptName} [{item.DiagnosticCode}] {item.MetaSchemaFieldId ?? item.MetaSchemaSchemaObjectId ?? item.SiteId}: {item.Explanation}");
                if (observations.Length > topCases)
                    write($"  Showing {topCases} of {observations.Length} observations. Increase with --top-cases.");
            }
        }
        else
            write("Binding assessment evidence unavailable.");
        foreach (var group in result.NonExecutableFindings)
        {
            write($"Checks skipped ({group.CandidateIds.Count}): {group.Reason}");
            if (showCandidateIds)
                write($"  Check ids: {string.Join(", ", group.CandidateIds)}");
        }
        foreach (var group in result.UnsupportedJoinPatterns.GroupBy(pattern => pattern.Reason, StringComparer.Ordinal)
                     .OrderBy(group => group.Key, StringComparer.Ordinal))
        {
            write($"Joins without a generated comparison ({group.Count()}): {group.Key}");
            if (showCases)
                write($"  Join pattern ids: {string.Join(", ", group.Take(topCases).Select(pattern => pattern.JoinPatternId))}");
        }

        if (result.CheckFamilies.Count > 0)
        {
            write(string.Empty);
            write("Checks:");
            foreach (var family in result.CheckFamilies)
            {
                write($"  {family.Label}: {family.Count}");
            }
        }

        if (result.RelationshipSituationCount > 0)
        {
            write(string.Empty);
            write($"Relationships captured: {result.RelationshipSituationCount}");
        }

        if (result.CorpusInference.RelationshipCount > 0)
        {
            write(string.Empty);
            write("Corpus Inference:");
            write($"  Relationships observed: {result.CorpusInference.RelationshipCount}");
            write($"  Dominant relationship patterns: {result.CorpusInference.DominantRelationshipPatternCount}");
            write($"  Column equivalence edges: {result.CorpusInference.ColumnEquivalenceEdgeCount}");
            write($"  Minority join-pattern checks: {FormatCheckSummary(result.CorpusInference.MinorityJoinPattern)}");
            write($"  Incomplete-composite checks: {FormatCheckSummary(result.CorpusInference.IncompleteComposite)}");
            write($"  Suspicious-extra-predicate checks: {FormatCheckSummary(result.CorpusInference.SuspiciousExtraPredicate)}");
            write($"  Missing-common-filter checks: {FormatCheckSummary(result.CorpusInference.MissingCommonFilter)}");
            write($"  Minority column-equivalence checks: {FormatCheckSummary(result.CorpusInference.MinorityColumnEquivalence)}");
            write($"  Optionality-drift (inner vs usually optional): {FormatCheckSummary(result.CorpusInference.InnerAgainstUsuallyOptional)}");
            write($"  Optionality-drift (left vs usually mandatory): {FormatCheckSummary(result.CorpusInference.LeftAgainstUsuallyMandatory)}");
            write($"  Implied fanout-risk checks: {FormatCheckSummary(result.CorpusInference.ImpliedJoinFanout)}");
            write($"  Implied output-duplicate-risk checks: {FormatCheckSummary(result.CorpusInference.ImpliedOutputDuplicate)}");
        }

        if (result.OutsideScopeCount > 0)
        {
            write(string.Empty);
            write($"Outside generation scope: {result.OutsideScopeCount}");
        }

        if (showCases && result.CheckSituations.Count > 0)
        {
            write(string.Empty);
            write("Relationship Cases:");
            var visible = result.CheckSituations.Take(topCases).ToArray();
            for (var i = 0; i < visible.Length; i++)
            {
                var situation = visible[i];
                write($"  {i + 1}. {situation.JoinDescription}");
                write($"     Keys: {situation.JoinCondition}");
                write($"     SQL join: {situation.JoinType}");
                write($"     Checks: {string.Join(", ", situation.ViewLabels)}");
                if (showCandidateIds)
                {
                    write($"     Check ids: {string.Join(", ", situation.CandidateIds)}");
                }
            }

            if (result.CheckSituations.Count > visible.Length)
            {
                write($"  Showing {visible.Length} of {result.CheckSituations.Count} relationships. Increase with --top-cases.");
            }
        }
        if (showCases && result.RowReductions.Count > 0)
        {
            write($"Row reductions ({result.RowReductions.Count}):");
            foreach (var item in result.RowReductions.Take(topCases))
            {
                write($"  {item.Transform}: {item.Operation} over {item.Input} ({item.CandidateIds.Count} checks)");
                if (showCandidateIds) write($"    Check ids: {string.Join(", ", item.CandidateIds)}");
            }
        }
    }

    private static string FormatCheckSummary(MetaDataQualityCheckSummary summary)
    {
        if (summary.Total == 0)
        {
            return "0";
        }

        var nonExecutable = summary.NonExecutable > 0 ? $", skipped {summary.NonExecutable}" : string.Empty;
        var excluded = summary.OutsideScope > 0 ? $", outside scope {summary.OutsideScope}" : string.Empty;
        return $"{summary.CheckCount}{excluded}{nonExecutable}";
    }
}
