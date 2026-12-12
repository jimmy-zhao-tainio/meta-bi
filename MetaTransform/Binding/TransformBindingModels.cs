using Meta.Integration;
using Meta.Operations.Domain;
using MetaTransformBinding;

namespace MetaTransform.Binding;

public static class TransformBindingModels
{
    public static MetaTransformBindingModel LoadWorkspace(string path)
    {
        var state = TypedWorkspaceModelMapper.LoadStateAsync(path).GetAwaiter().GetResult();
        var binding = new AssessmentAwareBindingReader().Read(state);
        ResolveInputPaths(binding, path);
        return binding;
    }

    public static void MakeInputPathsRelative(MetaTransformBindingModel binding, string directory)
    {
        var root = Path.GetFullPath(directory);
        MapInputPaths(binding, path => Path.GetRelativePath(root, path));
        // Source records are keyed by workspace path. Keep the saved identities portable too.
        foreach (var source in binding.AnalysisSourceSchemaList)
            source.Id = source.Workspace;
    }

    public static void ResolveInputPaths(MetaTransformBindingModel binding, string directory)
    {
        var root = Path.GetFullPath(directory);
        MapInputPaths(binding, path => Path.GetFullPath(path, root));
    }

    private static void MapInputPaths(MetaTransformBindingModel binding, Func<string, string> map)
    {
        foreach (var analysis in binding.BindingAnalysisList)
        {
            analysis.TransformWorkspace = map(analysis.TransformWorkspace);
            analysis.TargetSchemaWorkspace = map(analysis.TargetSchemaWorkspace);
            analysis.DataTypeWorkspace = map(analysis.DataTypeWorkspace);
        }
        foreach (var source in binding.AnalysisSourceSchemaList)
            source.Workspace = map(source.Workspace);
    }

    public static GenericModel LoadContract() =>
        TypedWorkspaceModelMapper.LoadStateAsync(
                Path.Combine(AppContext.BaseDirectory, "Workspaces", "MetaTransformBinding"))
            .GetAwaiter().GetResult().Model;
}

public sealed class AssessmentAwareBindingReader : Meta.TypedModels.ITypedWorkspaceBinding<MetaTransformBinding.MetaTransformBindingModel>
{
    private readonly MetaTransformBinding.MetaTransformBindingWorkspaceBinding binding = new();

    public MetaTransformBinding.MetaTransformBindingModel Read(InMemoryWorkspace state)
    {
        if (state.Model.FindEntity("BindingAnalysis") is null)
        {
            var current = TransformBindingModels.LoadContract();
            var prior = current.Clone();
            var added = new HashSet<string>(StringComparer.Ordinal) { "BindingAnalysis" };
            // All assessment entities depend on the analysis, directly or through another new entity.
            for (var previousCount = 0; previousCount != added.Count;)
            {
                previousCount = added.Count;
                foreach (var entity in prior.Entities)
                    if (entity.Relationships.Any(link => added.Contains(link.Entity))) added.Add(entity.Name);
            }
            prior.Entities.RemoveAll(entity => added.Contains(entity.Name));
            if (prior.ComputeContractSignature() == state.Model.ComputeContractSignature())
                state = new InMemoryWorkspace(current, state.Instance);
        }
        return binding.Read(state);
    }

    public InMemoryWorkspace Write(MetaTransformBinding.MetaTransformBindingModel model, GenericModel contract)
        => binding.Write(model, contract);
}
