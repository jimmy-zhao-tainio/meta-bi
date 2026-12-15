using Meta.Integration;
using Meta.Operations.Domain;
using Meta.TypedModels;

namespace MetaLineage.Core;

/// <summary>Applies lineage invariants to the selected workspace on both read and write.</summary>
public sealed class LineageWorkspace : ITypedWorkspaceBinding<MetaLineageModel>
{
    private static readonly MetaLineageWorkspaceBinding Projection = new();
    public static LineageWorkspace Binding { get; } = new();

    public static async Task<GenericModel> LoadContractAsync(CancellationToken cancellationToken = default)
    {
        var template = Path.Combine(AppContext.BaseDirectory, "Workspaces", "MetaLineage");
        return (await TypedWorkspaceModelMapper.LoadStateAsync(template, cancellationToken).ConfigureAwait(false)).Model;
    }

    public static Task<MetaLineageModel> LoadAsync(string path, CancellationToken cancellationToken = default) =>
        TypedWorkspaceModelMapper.LoadAsync(path, Binding, cancellationToken: cancellationToken);

    public static Task SaveAsync(MetaLineageModel model, string path, CancellationToken cancellationToken = default) =>
        TypedWorkspaceModelMapper.SaveAsync(model, path, Binding, cancellationToken);

    public MetaLineageModel Read(InMemoryWorkspace state)
    {
        var model = Projection.Read(state);
        LineageIntegrity.Validate(model);
        return model;
    }

    public InMemoryWorkspace Write(MetaLineageModel model, GenericModel contract)
    {
        var state = Projection.Write(model, contract);
        LineageIntegrity.Validate(model);
        return state;
    }
}
