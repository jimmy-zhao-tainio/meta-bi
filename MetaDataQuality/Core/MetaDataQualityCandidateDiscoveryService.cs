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
        var model = Meta.Integration.TypedWorkspaceModelMapper.Load(transformWorkspacePath, new global::MetaTransformScript.MetaTransformScriptWorkspaceBinding(), searchUpward: false);
        var bindingModel = string.IsNullOrWhiteSpace(bindingWorkspacePath)
            ? null
            : Meta.Integration.TypedWorkspaceModelMapper.Load(bindingWorkspacePath, new global::MetaTransformBinding.MetaTransformBindingWorkspaceBinding(), searchUpward: false);
        var includedTransformScriptIds = bindingModel is null ? null : GetValidatedTransformScriptIds(bindingModel);
        var dataQualityModel = Discover(model, includedTransformScriptIds, bindingModel);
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
        MetaTransformBindingModel? bindingModel)
    {
        // Phase 1: Extract minimal, reusable DQ evidence from TransformScript instances.
        var extracted = ExtractWorkspaceEvidence(transformModel, includedTransformScriptIds, bindingModel);

        // Phase 2: Iterate extracted evidence and project sanctioned MetaDataQuality entities.
        var model = MaterializeDataQualityModel(extracted);

        // Phase 3: Build corpus-level relationship inference and candidate evidence.
        new MetaDataQualityCorpusInferenceService().Apply(model);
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
