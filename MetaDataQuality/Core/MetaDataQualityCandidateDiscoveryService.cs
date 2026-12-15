using MetaDataQuality;
using MetaTransformBinding;
using MetaTransformScript;

namespace MetaDataQuality.Core;

public sealed partial class MetaDataQualityCandidateDiscoveryService
{
    public MetaDataQualityDiscoveryResult DiscoverFromTransformWorkspace(string transformWorkspacePath)
    {
        return DiscoverFromTransformWorkspace(transformWorkspacePath, bindingWorkspacePath: null);
    }

    public MetaDataQualityDiscoveryResult DiscoverFromTransformWorkspace(
        string transformWorkspacePath,
        string? bindingWorkspacePath)
    {
        var scriptState = Meta.Integration.TypedWorkspaceModelMapper.LoadStateAsync(transformWorkspacePath).GetAwaiter().GetResult();
        var model = new MetaTransformScriptWorkspaceBinding().Read(scriptState);
        var bindingModel = string.IsNullOrWhiteSpace(bindingWorkspacePath)
            ? null
            : MetaTransform.Binding.TransformBindingModels.LoadWorkspace(bindingWorkspacePath);
        var analysis = bindingModel?.BindingAnalysisList.SingleOrDefault();
        if (analysis is not null &&
            (!string.Equals(Path.TrimEndingDirectorySeparator(Path.GetFullPath(transformWorkspacePath)),
                 Path.TrimEndingDirectorySeparator(analysis.TransformWorkspace), OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal)
             || analysis.TransformFingerprint != MetaTransform.Binding.BindingInputSnapshot.Fingerprint(scriptState)))
            throw new InvalidOperationException("The selected Binding analysis belongs to a different transform workspace or revision. Bind the selected scripts again.");
        var includedTransformScriptIds = bindingModel is null ? null : GetValidatedTransformScriptIds(bindingModel);
        var dataQualityModel = Discover(model, includedTransformScriptIds, bindingModel, analysis);
        if (bindingModel is not null)
            dataQualityModel.BindingAssessmentSourceList.Add(new() { Id = "binding", Workspace = Path.GetFullPath(bindingWorkspacePath!),
                BindingAnalysisId = analysis?.Id });
        var analyzedTransformScriptCount = includedTransformScriptIds is null
            ? model.TransformScriptList.Count
            : model.TransformScriptList.Count(item => includedTransformScriptIds.Contains(item.Id));

        return new MetaDataQualityDiscoveryResult
        {
            Model = dataQualityModel,
            TransformScriptCount = model.TransformScriptList.Count,
            AnalyzedTransformScriptCount = analyzedTransformScriptCount,
            BindingSkippedTransformScriptCount = model.TransformScriptList.Count - analyzedTransformScriptCount,
        };
    }

    public MetaDataQualityModel Discover(MetaTransformScriptModel transformModel)
    {
        return Discover(transformModel, includedTransformScriptIds: null);
    }

    public MetaDataQualityModel Discover(
        MetaTransformScriptModel transformModel,
        IReadOnlySet<string>? includedTransformScriptIds)
        => Discover(transformModel, includedTransformScriptIds, bindingModel: null);

    private static MetaDataQualityModel Discover(
        MetaTransformScriptModel transformModel,
        IReadOnlySet<string>? includedTransformScriptIds,
        MetaTransformBindingModel? bindingModel,
        BindingAnalysis? analysis = null)
    {
        // Phase 1: Extract minimal, reusable DQ evidence from TransformScript instances.
        var navigation = new TransformScriptNavigator(transformModel);
        var extracted = ExtractWorkspaceEvidence(transformModel, navigation, includedTransformScriptIds, bindingModel);

        // Phase 2: Iterate extracted evidence and project sanctioned MetaDataQuality entities.
        var model = MaterializeDataQualityModel(extracted);

        // Phase 3: Build corpus-level relationship inference and candidate evidence.
        new MetaDataQualityCorpusInferenceService().Apply(model);
        if (analysis is not null && bindingModel is not null)
            DiscoverOutputPrimaryKeys(navigation, bindingModel, analysis, model);
        return model;
    }

    private static IReadOnlySet<string> GetValidatedTransformScriptIds(MetaTransformBindingModel bindingModel)
    {
        var validatedBindingIds = bindingModel.ValidationList
            .Select(static item => item.TransformBinding.Id)
            .Where(static item => !string.IsNullOrWhiteSpace(item))
            .ToHashSet(StringComparer.Ordinal);

        return bindingModel.TransformBindingList
            .Where(item => validatedBindingIds.Contains(item.Id))
            .Select(static item => item.MetaTransformScriptTransformScriptId)
            .Where(static item => !string.IsNullOrWhiteSpace(item))
            .ToHashSet(StringComparer.Ordinal);
    }
}
