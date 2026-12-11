using Meta.Integration;
using Meta.Operations.Domain;

namespace MetaDataQuality.Core;

public static class MetaDataQualityModels
{
    public static GenericModel LoadContract() => TypedWorkspaceModelMapper.LoadStateAsync(
        Path.Combine(AppContext.BaseDirectory, "Workspaces", "MetaDataQuality"))
        .GetAwaiter().GetResult().Model;

    public static InMemoryWorkspace IncludeAssessmentSource(InMemoryWorkspace state)
    {
        if (state.Model.FindEntity("BindingAssessmentSource") is not null &&
            state.Model.FindEntity("RowsetJoinComparison") is not null && HasReductionScope(state.Model)
            && HasJoinInputs(state.Model) && state.Model.FindEntity(nameof(ViewOutputPrimaryKey)) is not null) return state;
        var current = LoadContract();
        var earlier = current.Clone();
        earlier.Entities.RemoveAll(entity => (entity.Name is "BindingAssessmentSource" or "RowsetJoinComparison" or "RowReduction" or "ForcedUniqueness"
            or "NonDeterministicRowSelection" or "ConflictingDiscardedValues" or "RankedRowReduction" or "CorrelatedTopRowReduction" or "GroupedExtremaReduction"
            or nameof(ViewOutputPrimaryKey) or nameof(ViewOutputKeyColumn))
            && state.Model.FindEntity(entity.Name) is null);
        if (state.Model.FindEntity(nameof(ViewOutputPrimaryKey)) is null)
            foreach (var property in earlier.FindEntity(nameof(OutputDuplicateRisk))!.Properties)
                property.IsNullable = false;
        if (!HasJoinInputs(state.Model))
            earlier.FindEntity(nameof(RowsetJoinComparison))?.Properties.RemoveAll(p => p.Name is
                nameof(RowsetJoinComparison.FirstInputSourceSql) or nameof(RowsetJoinComparison.FirstKeyColumnsSql) or
                nameof(RowsetJoinComparison.SecondInputSourceSql) or nameof(RowsetJoinComparison.SecondKeyColumnsSql) or
                nameof(RowsetJoinComparison.JoinConditionSql));
        if (!HasReductionScope(state.Model))
            earlier.FindEntity("RowReduction")?.Properties.RemoveAll(p => p.Name == nameof(RowReduction.WithClauseSql));
        if (state.Model.ComputeContractSignature() != earlier.ComputeContractSignature())
            throw new InvalidOperationException("The saved DQ contract is incompatible. Recreate it from its source workspaces.");
        return new InMemoryWorkspace(current, state.Instance);
    }

    internal static bool HasJoinInputs(GenericModel contract) =>
        contract.FindEntity(nameof(RowsetJoinComparison))?.Properties.Any(p => p.Name == nameof(RowsetJoinComparison.JoinConditionSql)) == true;

    internal static bool HasReductionScope(GenericModel contract) =>
        contract.FindEntity("RowReduction")?.Properties.Any(p => p.Name == nameof(RowReduction.WithClauseSql)) == true;
}

public sealed class DataQualityWorkspaceReader : Meta.TypedModels.ITypedWorkspaceBinding<MetaDataQualityModel>
{
    private readonly MetaDataQualityWorkspaceBinding binding = new();
    public MetaDataQualityModel Read(InMemoryWorkspace state) => binding.Read(MetaDataQualityModels.IncludeAssessmentSource(state));

    public InMemoryWorkspace Write(MetaDataQualityModel model, GenericModel contract)
    {
        var state = MetaDataQualityModels.IncludeAssessmentSource(new InMemoryWorkspace(contract, new GenericInstance()));
        var desired = binding.Write(model, state.Model);
        if (ReferenceEquals(state.Model, contract)) return desired;
        if (!MetaDataQualityModels.HasJoinInputs(contract) && model.RowsetJoinComparisonList.Any(r => r.JoinConditionSql is not null))
            throw new InvalidOperationException("The saved DQ contract cannot represent the join inputs. Recreate the workspace from transforms and binding.");
        if (!MetaDataQualityModels.HasReductionScope(contract) && model.RowReductionList.Any(r => r.WithClauseSql is not null))
            throw new InvalidOperationException("The saved DQ contract cannot represent the CTE scope of this reduction.");
        foreach (var name in desired.Instance.RecordsByEntity.Keys.Where(n => contract.FindEntity(n) is null).ToArray())
        {
            if (desired.Instance.RecordsByEntity[name].Count > 0)
                throw new InvalidOperationException($"The original DQ workspace cannot represent {name}.");
            desired.Instance.RecordsByEntity.Remove(name);
        }
        return new InMemoryWorkspace(contract, desired.Instance);
    }
}
