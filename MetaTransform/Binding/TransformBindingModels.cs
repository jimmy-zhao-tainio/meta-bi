using Meta.Integration;
using Meta.Operations.Domain;
using MetaTransformBinding;

namespace MetaTransform.Binding;

public static class TransformBindingModels
{
    public static MetaTransformBindingModel LoadWorkspace(string path)
    {
        var binding = TypedWorkspaceModelMapper.Load(path, new MetaTransformBindingWorkspaceBinding());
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
