using System.Text;
using MetaDataQuality;
using MetaDataQuality.Core;
using MetaTransformBinding;

namespace MetaConvert.DataQualityToSql;

public sealed partial class DataQualityToSqlConverter
{
    private sealed record ObservationEvidence(string Category, string? Observed = null, string? Expected = null);

    private static string BuildAssessmentRegistration(MetaDataQualityModel quality, MetaTransformBindingModel? binding,
        RegisteredCheck[] generated, CheckTransform[] scope)
    {
        var sql = new StringBuilder();
        var assessed = binding?.TransformAssessmentList.ToDictionary(t => t.MetaTransformScriptTransformScriptId, StringComparer.Ordinal)
            ?? new Dictionary<string, TransformAssessment>(StringComparer.Ordinal);
        var unsupportedJoins = quality.JoinPatternOccurrenceList.Where(o => !string.IsNullOrWhiteSpace(o.JoinPattern.UnsupportedReason))
            .OrderBy(o => o.Id, StringComparer.Ordinal).ToArray();
        var transforms = assessed.Values.Select(t => (Id: t.MetaTransformScriptTransformScriptId, Name: t.TransformScriptName))
            .Concat(unsupportedJoins.Select(o => (Id: o.TransformScriptId, Name: o.TransformScriptName)))
            .Concat(scope.Select(t => (Id: t.ScriptId, t.Name))).Distinct()
            .OrderBy(t => t.Id, StringComparer.Ordinal).ToArray();
        var numbers = transforms.Select((t, i) => (t.Id, Number: i + 1)).ToDictionary(t => t.Id, t => t.Number, StringComparer.Ordinal);
        var blocked = binding?.BindingLimitationList.Select(l => l.AssessmentObservation.TransformAssessment.Id).ToHashSet(StringComparer.Ordinal);
        var observed = binding?.AssessmentObservationList.Select(o => o.TransformAssessment.Id).ToHashSet(StringComparer.Ordinal);
        foreach (var transform in transforms)
        {
            string? outcome = null;
            if (assessed.TryGetValue(transform.Id, out var assessment))
            {
                if (assessment.Validation is not null && observed!.Contains(assessment.Id))
                    throw new InvalidOperationException($"Validated transformation '{assessment.Id}' also has failure evidence.");
                outcome = assessment.Validation is not null ? "Validated" : blocked!.Contains(assessment.Id) ? "Binding failed"
                    : observed!.Contains(assessment.Id) ? "Validation failed" : "Outcome unavailable";
            }
            sql.Append(
                "INSERT [MetaDQ].dbo.AssessmentTransform" +
                "(AssessmentId,TransformNo,TransformScriptId,[Transform],Outcome) " +
                $"VALUES(@assessment,{numbers[transform.Id]},{EvidenceText(transform.Id)},{EvidenceText(transform.Name)}," +
                $"{EvidenceText(outcome)});\n");
        }
        if (binding is not null) AppendObservations(sql, binding, numbers);
        var findingNo = binding?.AssessmentObservationList.Count ?? 0;
        foreach (var occurrence in unsupportedJoins)
            sql.Append(
                "INSERT [MetaDQ].dbo.AssessmentFinding" +
                "(AssessmentId,FindingNo,TransformNo,ObservationId,FindingClass,Category,DiagnosticCode,SiteId," +
                "ScriptEntityId,Explanation) " +
                $"VALUES(@assessment,{++findingNo},{numbers[occurrence.TransformScriptId]},{EvidenceText(occurrence.Id)}," +
                $"N'Join comparison limitation',N'Join comparison unavailable',NULL,{EvidenceText(occurrence.QualifiedJoinId)}," +
                $"{EvidenceText(occurrence.QualifiedJoinId)},{EvidenceText(occurrence.JoinPattern.UnsupportedReason!)});\n");

        var checks = generated.ToDictionary(c => c.Id, StringComparer.Ordinal);
        var excluded = quality.GenerationExclusions.Select(e => e.DataQualityCandidate).ToHashSet();
        var placement = scope.ToLookup(t => t.CandidateId, StringComparer.Ordinal);
        var kinds = MetaDataQualityCandidateKindMap.Resolve(quality);
        var candidateNo = 0;
        foreach (var candidate in quality.DataQualityCandidateList.OrderBy(c => c.Id, StringComparer.Ordinal))
        {
            candidateNo++;
            var status = checks.TryGetValue(candidate.Id, out var check) ? GeneratedPurpose(check)
                : candidate.NonExecutableReason is not null ? "Cannot generate"
                : excluded.Contains(candidate) ? "Outside generation scope" : "No SQL produced";
            sql.Append(
                "INSERT [MetaDQ].dbo.AssessmentCandidate" +
                "(AssessmentId,CandidateNo,CandidateId,CheckName,Kind,GenerationOutcome,Reason,Rationale,Assumptions,ReviewDefinitionHash) " +
                $"VALUES(@assessment,{candidateNo},{EvidenceText(candidate.Id)},{EvidenceText(candidate.Name)}," +
                $"{EvidenceText(kinds.GetValueOrDefault(candidate.Id))},{EvidenceText(status)}," +
                $"{EvidenceText(candidate.NonExecutableReason)},{EvidenceText(candidate.Rationale)}," +
                $"{EvidenceText(candidate.Assumptions)},{SqlHash(check?.ReviewDefinitionHash)});\n");
            foreach (var t in placement[candidate.Id])
                sql.Append(
                    "INSERT [MetaDQ].dbo.AssessmentPlacement" +
                    "(AssessmentId,CandidateNo,TransformNo) " +
                    $"VALUES(@assessment,{candidateNo},{numbers[t.ScriptId]});\n");
        }
        return sql.ToString();
    }

    // A modeled diagnostic can contain an entire SQL batch separator on its own line.
    // The deployer's batch reader must see one scalar literal, while SQL preserves every code unit.
    private static string EvidenceText(string? value) =>
        value is not null && value.IndexOfAny(['\r', '\n']) >= 0
            ? $"CONVERT(nvarchar(max),0x{System.Convert.ToHexString(Encoding.Unicode.GetBytes(value))})"
            : SqlStringOrNull(value);

    private static string GeneratedPurpose(RegisteredCheck check)
    {
        // The weave declares its result mode in the summary projection, before the detail query.
        using var projection = new StringReader(check.SummaryBody);
        while (projection.ReadLine() is { } line)
        {
            switch (line.Trim())
            {
                case "CAST(N'RuntimeCheck' AS nvarchar(64)) AS [OutputMode],": return "Generated measurement";
                case "CAST(N'SemanticReviewFinding' AS nvarchar(64)) AS [OutputMode],": return "Generated pattern review";
            }
        }
        throw new InvalidOperationException($"Generated check '{check.Id}' has no recognized result mode.");
    }

    private static void AppendObservations(StringBuilder sql, MetaTransformBindingModel binding, Dictionary<string, int> transforms)
    {
        var classification = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var row in binding.TargetContractViolationList)
            classification.Add(row.AssessmentObservation.Id, "Target contract violation");
        foreach (var row in binding.BindingLimitationList)
            classification.Add(row.AssessmentObservation.Id, "Binding limitation");
        foreach (var row in binding.ValidationLimitationList)
            classification.Add(row.AssessmentObservation.Id, "Validation limitation");
        var evidence = new Dictionary<string, ObservationEvidence>(StringComparer.Ordinal);
        foreach (var v in binding.TargetTypeMismatchList)
            evidence.Add(v.TargetContractViolation.AssessmentObservation.Id, new("Data type mismatch", v.InferredMetaDataTypeId, v.ExpectedMetaDataTypeId));
        foreach (var v in binding.TargetLengthExceededList)
            evidence.Add(v.TargetContractViolation.AssessmentObservation.Id, new("Length exceeds target", v.InferredLength, v.TargetLength));
        foreach (var v in binding.TargetPrecisionExceededList)
            evidence.Add(v.TargetContractViolation.AssessmentObservation.Id, new("Precision exceeds target", v.InferredPrecision, v.TargetPrecision));
        foreach (var v in binding.TargetScaleExceededList)
            evidence.Add(v.TargetContractViolation.AssessmentObservation.Id, new("Scale exceeds target", v.InferredScale, v.TargetScale));
        foreach (var v in binding.TargetColumnCountExceededList)
            evidence.Add(v.TargetContractViolation.AssessmentObservation.Id, new("Too many write columns", v.WriteColumnCount, v.WritableColumnCount));
        foreach (var v in binding.TargetNullabilityMismatchList)
            evidence.Add(v.TargetContractViolation.AssessmentObservation.Id, new("Nullability mismatch"));
        foreach (var v in binding.MissingRequiredTargetFieldList)
            evidence.Add(v.TargetContractViolation.AssessmentObservation.Id, new("Required target field missing"));
        foreach (var v in binding.UnmappedWriteColumnList)
            evidence.Add(v.TargetContractViolation.AssessmentObservation.Id, new("Unmapped write column", v.OutputName));
        foreach (var v in binding.DuplicateWriteMappingList)
            evidence.Add(v.TargetContractViolation.AssessmentObservation.Id, new("Duplicate write mapping"));
        foreach (var v in binding.ReadOnlyWriteTargetList)
            evidence.Add(v.TargetContractViolation.AssessmentObservation.Id, new("Read-only write target"));
        foreach (var v in binding.UnresolvedWriteTypeList)
            evidence.Add(v.ValidationLimitation.AssessmentObservation.Id, new("Write type unresolved", Expected: v.ExpectedMetaDataTypeId));
        var findingNo = 0;
        foreach (var observation in binding.AssessmentObservationList.OrderBy(o => o.Id, StringComparer.Ordinal))
        {
            var detail = evidence.GetValueOrDefault(observation.Id) ?? new(observation.DiagnosticCode switch
            {
                "TargetColumnIntegralDigitsExceeded" => "Integer digits exceed target",
                "TargetWriteNullabilityNotResolved" => "Write nullability unresolved",
                _ => observation.DiagnosticCode
            });
            sql.Append(
                "INSERT [MetaDQ].dbo.AssessmentFinding" +
                "(AssessmentId,FindingNo,TransformNo,ObservationId,FindingClass,Category,DiagnosticCode,SiteId," +
                "ScriptEntityId,SchemaObjectId,FieldId,Explanation,ObservedValue,ExpectedValue) " +
                $"VALUES(@assessment,{++findingNo}," +
                $"{transforms[observation.TransformAssessment.MetaTransformScriptTransformScriptId]},{EvidenceText(observation.Id)}," +
                $"{EvidenceText(classification[observation.Id])},{EvidenceText(detail.Category)}," +
                $"{EvidenceText(observation.DiagnosticCode)},{EvidenceText(observation.SiteId)}," +
                $"{EvidenceText(observation.MetaTransformScriptEntityId)},{EvidenceText(observation.MetaSchemaSchemaObjectId)}," +
                $"{EvidenceText(observation.MetaSchemaFieldId)},{EvidenceText(observation.Explanation)}," +
                $"{EvidenceText(detail.Observed)},{EvidenceText(detail.Expected)});\n");
        }
    }
}
