using Meta.Operations.Domain;
using Meta.TypedModels;
using MetaSchema.Core;

namespace MetaSchema;

/// <summary>Reads pre-function schema workspaces as having no declared function contracts.</summary>
public sealed class MetaSchemaWorkspaceBinding : ITypedWorkspaceBinding<MetaSchemaModel>
{
    private readonly Generated.MetaSchemaWorkspaceBinding binding = new();
    private static readonly Lazy<GenericModel> Current = new(MetaSchemaModels.CreateMetaSchemaModel);

    public MetaSchemaModel Read(InMemoryWorkspace state)
    {
        var contract = WithFunctionEntities(state.Model);
        if (ReferenceEquals(contract, state.Model)) return binding.Read(state);
        TypedWorkspaceBindingValidation.RequireValid(state);
        return binding.Read(new InMemoryWorkspace(contract, state.Instance));
    }

    public InMemoryWorkspace Write(MetaSchemaModel model, GenericModel contract)
    {
        var current = WithFunctionEntities(contract);
        if (ReferenceEquals(current, contract)) return binding.Write(model, contract);
        if (model.ScalarFunctionList.Count != 0 || model.TableValuedFunctionList.Count != 0)
            throw new InvalidOperationException("The selected MetaSchema contract cannot store function declarations.");
        var instance = binding.Write(model, current).Instance;
        instance.RecordsByEntity.Remove(nameof(ScalarFunction));
        instance.RecordsByEntity.Remove(nameof(TableValuedFunction));
        return new InMemoryWorkspace(contract, instance);
    }

    private static GenericModel WithFunctionEntities(GenericModel contract)
    {
        if (contract.FindEntity(nameof(ScalarFunction)) is not null ||
            contract.FindEntity(nameof(TableValuedFunction)) is not null) return contract;
        var upgraded = contract.Clone();
        upgraded.Entities.Add(Current.Value.FindEntity(nameof(ScalarFunction))!);
        upgraded.Entities.Add(Current.Value.FindEntity(nameof(TableValuedFunction))!);
        return upgraded; // The generated binding still requires an exact contract match.
    }
}
