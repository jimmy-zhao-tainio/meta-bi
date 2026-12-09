using MetaTransformBinding;

namespace MetaTransform.Binding;

internal readonly record struct AssessmentSite(string Id, string? TableId = null, string? FieldId = null,
    string? ScriptEntityId = null);

internal sealed class TransformAssessmentRecorder(MetaTransformBindingModel model, TransformAssessment assessment)
{
    private readonly Dictionary<string, int> occurrences = new(StringComparer.Ordinal);
    public bool HasObservations => occurrences.Count != 0;

    public void Violation(AssessmentSite site, string code, string message,
        Action<MetaTransformBindingModel, TargetContractViolation>? saveEvidence)
    {
        var observation = Observe(site, code, message);
        var violation = new TargetContractViolation { Id = observation.Id, AssessmentObservation = observation };
        model.TargetContractViolationList.Add(violation);
        saveEvidence?.Invoke(model, violation);
    }

    public void Unresolved(AssessmentSite site, string message, string expectedType)
    {
        var observation = Observe(site, "TargetWriteValueTypeNotResolved", message);
        var limitation = new ValidationLimitation { Id = observation.Id, AssessmentObservation = observation };
        model.ValidationLimitationList.Add(limitation);
        model.UnresolvedWriteTypeList.Add(new() { Id = observation.Id, ValidationLimitation = limitation,
            ExpectedMetaDataTypeId = expectedType });
    }

    public void BindingBlocked(string code, string message, string? scriptEntityId)
    {
        var observation = Observe(new(scriptEntityId ?? assessment.MetaTransformScriptTransformScriptId,
            ScriptEntityId: scriptEntityId), code, message);
        model.BindingLimitationList.Add(new() { Id = observation.Id, AssessmentObservation = observation });
    }

    public void ValidationBlocked(TransformBindingValidationException failure, AssessmentSite? site = null)
    {
        var observation = Observe(site ?? new(assessment.MetaTransformScriptTransformScriptId), failure.Code, failure.Message);
        model.ValidationLimitationList.Add(new() { Id = observation.Id, AssessmentObservation = observation });
    }

    private AssessmentObservation Observe(AssessmentSite site, string code, string message)
    {
        // Prefix lengths keep authored identifiers containing delimiters distinct. The analysis
        // snapshot owns the observation; a rerun of the same script uses the same local key.
        static string Part(string value) => FormattableString.Invariant($"{value.Length}:{value}");
        var key = Part(assessment.Id) + Part(code) + Part(site.Id) + Part(site.TableId ?? "") + Part(site.FieldId ?? "");
        var occurrence = occurrences.GetValueOrDefault(key);
        occurrences[key] = occurrence + 1;
        var observation = new AssessmentObservation
        {
            Id = occurrence == 0 ? key : key + "#" + occurrence.ToString(System.Globalization.CultureInfo.InvariantCulture),
            TransformAssessment = assessment, SiteId = site.Id, MetaSchemaSchemaObjectId = site.TableId,
            MetaSchemaFieldId = site.FieldId, MetaTransformScriptEntityId = site.ScriptEntityId,
            DiagnosticCode = code, Explanation = message
        };
        model.AssessmentObservationList.Add(observation);
        return observation;
    }
}
