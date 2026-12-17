using MetaDataQuality;
using MetaTransformBinding;
using MetaTransformScript;
using MetaTransformScript.Sql;

namespace MetaDataQuality.Core;

public sealed partial class MetaDataQualityCandidateDiscoveryService
{
    public MetaDataQualityDiscoveryResult DiscoverFromTransformWorkspace(string transformWorkspacePath)
    {
        return DiscoverFromTransformWorkspace(transformWorkspacePath, bindingWorkspacePath: null);
    }

    public MetaDataQualityDiscoveryResult DiscoverFromTransformWorkspace(
        string transformWorkspacePath,
        string? bindingWorkspacePath,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var scriptState = Meta.Integration.TypedWorkspaceModelMapper.LoadStateAsync(transformWorkspacePath, cancellationToken).GetAwaiter().GetResult();
        var model = new MetaTransformScriptWorkspaceBinding().Read(scriptState);
        cancellationToken.ThrowIfCancellationRequested();
        var bindingModel = string.IsNullOrWhiteSpace(bindingWorkspacePath)
            ? null
            : MetaTransform.Binding.TransformBindingModels.LoadWorkspace(bindingWorkspacePath);
        var analysis = bindingModel?.BindingAnalysisList.SingleOrDefault();
        if (analysis is not null &&
            (!string.Equals(Path.TrimEndingDirectorySeparator(Path.GetFullPath(transformWorkspacePath)),
                 Path.TrimEndingDirectorySeparator(analysis.TransformWorkspace), OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal)
             || analysis.TransformFingerprint != MetaTransform.Binding.BindingInputSnapshot.Fingerprint(scriptState)))
            throw new InvalidOperationException("The selected Binding analysis belongs to a different transform workspace or revision. Bind the selected scripts again.");
        var binding = bindingModel is null ? null : new BindingEvidence(bindingModel);
        var includedTransformScriptIds = binding?.ValidatedScripts;
        var dataQualityModel = Discover(model, includedTransformScriptIds, binding, analysis, cancellationToken);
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
        => Discover(transformModel, includedTransformScriptIds, binding: null);

    private static MetaDataQualityModel Discover(
        MetaTransformScriptModel transformModel,
        IReadOnlySet<string>? includedTransformScriptIds,
        BindingEvidence? binding,
        BindingAnalysis? analysis = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var navigation = new TransformScriptNavigator(transformModel);
        var fragments = new TransformScriptSqlFragmentWriter(transformModel);
        var scripts = transformModel.TransformScriptList
            .Where(script => includedTransformScriptIds is null || includedTransformScriptIds.Contains(script.Id))
            .OrderBy(script => script.Name, StringComparer.OrdinalIgnoreCase);
        var model = MaterializeDataQualityModel(scripts.Select(script =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            return new TransformScriptEvidenceExtractor(navigation, fragments, script, binding).Extract();
        }));
        cancellationToken.ThrowIfCancellationRequested();
        new MetaDataQualityCorpusInferenceService().Apply(model);
        if (analysis is not null && binding is not null)
            DiscoverOutputPrimaryKeys(navigation, binding.Model, analysis, model);
        return model;
    }
}
