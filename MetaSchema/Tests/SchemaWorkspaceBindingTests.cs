using Meta.Integration;
using Meta.Operations.Domain;
using MetaBi.Tests.Common;
using MetaSchema.Core;

namespace MetaSchema.Tests;

public sealed class SchemaWorkspaceBindingTests
{
    [Fact]
    public void FunctionEntitiesAreRequiredEvenWhenThereAreNoFunctions()
    {
        var binding = new MetaSchemaWorkspaceBinding();
        var current = MetaSchemaModels.CreateMetaSchemaModel();
        var empty = MetaSchemaModel.CreateEmpty();
        var saved = binding.Write(empty, current);
        var loaded = binding.Read(saved);
        Assert.Empty(loaded.ScalarFunctionList);
        Assert.Empty(loaded.TableValuedFunctionList);

        var previous = current.Clone();
        previous.Entities.RemoveAll(entity => entity.Name is nameof(ScalarFunction) or nameof(TableValuedFunction));
        var previousWorkspace = new InMemoryWorkspace(previous, new GenericInstance { ModelName = previous.Name });
        Assert.Throws<InvalidOperationException>(() => binding.Read(previousWorkspace));
        Assert.Throws<InvalidOperationException>(() => binding.Write(empty, previous));
    }

    [Theory]
    [InlineData("MetaTransformBindingCliIntegration/SchemaWS")]
    [InlineData("MetaTransformScriptTpcDsCliIntegration/SchemaWS")]
    [InlineData("AdventureWorksBiStackDemo/Runs/source/AdventureWorks2022/Schema")]
    [InlineData("AdventureWorksBiStackDemo/Runs/rdv/Schema")]
    [InlineData("AdventureWorksBiStackDemo/Runs/bdv/Schema")]
    [InlineData("AdventureWorksBiStackDemo/Runs/dw/Schema")]
    public async Task SavedDemoSchemaRoundTripsThroughCurrentBinding(string workspace)
    {
        var path = Path.Combine(CliTestRunner.FindRepositoryRoot("Demos"), "Demos", workspace);
        var saved = await TypedWorkspaceModelMapper.LoadStateAsync(path);
        var binding = new MetaSchemaWorkspaceBinding();
        var written = binding.Write(binding.Read(saved), MetaSchemaModels.CreateMetaSchemaModel());
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(saved, written));
    }
}
