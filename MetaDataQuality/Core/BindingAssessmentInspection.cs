using MetaTransform.Binding;
using MetaTransformBinding;

namespace MetaDataQuality.Core;

public sealed record BindingAssessmentInspection(
    int Attempted, int Validated, IReadOnlyList<TargetContractViolation> Violations,
    IReadOnlyList<AssessmentObservation> Limitations)
{
    public static MetaTransformBindingModel? LoadReferencedAnalysis(BindingAssessmentSource? source, string workspaceDirectory)
    {
        if (source?.BindingAnalysisId is null) return null;
        var binding = TransformBindingModels.LoadWorkspace(Path.GetFullPath(source.Workspace, workspaceDirectory));
        if (binding.BindingAnalysisList.SingleOrDefault()?.Id != source.BindingAnalysisId)
            throw new InvalidOperationException("The referenced Binding analysis has been replaced. Recreate the DQ workspace from the selected analysis.");
        return binding;
    }

    public static BindingAssessmentInspection? Read(BindingAssessmentSource source, string workspaceDirectory)
    {
        var binding = LoadReferencedAnalysis(source, workspaceDirectory);
        if (binding is null) return null;
        var violations = binding.TargetContractViolationList.OrderBy(v => v.Id, StringComparer.Ordinal).ToArray();
        var limitations = binding.BindingLimitationList.Select(l => l.AssessmentObservation)
            .Concat(binding.ValidationLimitationList.Select(l => l.AssessmentObservation))
            .OrderBy(o => o.Id, StringComparer.Ordinal).ToArray();
        return new(binding.TransformAssessmentList.Count, binding.TransformAssessmentList.Count(a => a.Validation is not null),
            violations, limitations);
    }
}
