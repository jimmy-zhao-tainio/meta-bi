using Meta.Integration;
using Meta.Operations.Domain;

namespace MetaTransform.Binding;

public static class TransformBindingModels
{
    public static MetaTransformBinding.MetaTransformBindingModel LoadWorkspace(string path)
    {
        var state = TypedWorkspaceModelMapper.LoadStateAsync(path).GetAwaiter().GetResult();
        return new AssessmentAwareBindingReader().Read(state);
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
