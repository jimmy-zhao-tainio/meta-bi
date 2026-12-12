using Meta.Integration;
using Meta.Operations.Domain;
using Meta.Surfaces;
using MetaLineage.Core;
using Xunit;

namespace MetaLineage.Tests;

public sealed class LineageIntegrityTests : IDisposable
{
    private static readonly string Example = Path.Combine(AppContext.BaseDirectory, "OrderReporting");
    private readonly string path = Path.Combine(Path.GetTempPath(), "MetaLineage.Tests", Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(path)) Directory.Delete(path, recursive: true);
    }

    [Fact]
    public async Task RowConditionsRejectInputsFromOtherWritersAndColumnsFromOtherTargets()
    {
        var state = await TypedWorkspaceModelMapper.LoadStateAsync(Path.Combine(AppContext.BaseDirectory, "AdventureWorks"));
        var model = LineageWorkspace.Binding.Read(state);
        var source = model.RowConditionInputs.First();
        var original = source.ValueInput;
        source.ValueInput = model.ValueInputs.First(v => v.Derivation != source.RowCondition.Derivation);
        var error = Assert.Throws<InvalidDataException>(() => LineageWorkspace.Binding.Write(model, state.Model));
        Assert.Contains("distinct inputs from its own derivation", error.Message);

        source.ValueInput = original;
        var target = model.TargetConditionInputs.First();
        target.Column = model.Columns.First(c => c.Rowset != target.Column.Rowset);
        error = Assert.Throws<InvalidDataException>(() => LineageWorkspace.Binding.Write(model, state.Model));
        Assert.Contains("distinct columns of the write target", error.Message);
    }

    [Fact]
    public async Task RejectsAContributionFromAnotherWriterOfTheSameValue()
    {
        var state = await TypedWorkspaceModelMapper.LoadStateAsync(Example);
        var contributions = state.Instance.RecordsByEntity["ValueContribution"];
        var otherWriter = contributions.Single(c => c.Id == "parent/value");
        contributions.Single(c => c.Id == "z").RelationshipIds["ValueDerivationId"] =
            otherWriter.RelationshipIds["ValueDerivationId"];

        await WorkspaceSurface.CreateAsync(state, path, "xml");
        var error = await Assert.ThrowsAsync<InvalidDataException>(() => LineageWorkspace.LoadAsync(path));
        Assert.Contains("'z'", error.Message);
        Assert.Contains("Contribution belongs to a different derivation", error.Message);
    }

    [Fact]
    public async Task AuthoredGraphSurvivesSavingAndReloadingAndBadEditsDoNotReachDisk()
    {
        var original = await TypedWorkspaceModelMapper.LoadStateAsync(Example);
        var model = LineageWorkspace.Binding.Read(original);
        await TypedWorkspaceModelMapper.CreateAsync(model, original.Model, LineageWorkspace.Binding, path, "xml");
        var reloaded = await LineageWorkspace.LoadAsync(path);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(original, LineageWorkspace.Binding.Write(reloaded, original.Model)));

        reloaded.ValueInputs["y"].RowsetInput = reloaded.RowsetInputs["child"];
        var error = await Assert.ThrowsAsync<InvalidDataException>(() => LineageWorkspace.SaveAsync(reloaded, path));
        Assert.Contains("Rowset input belongs to a different derivation", error.Message);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(original, await TypedWorkspaceModelMapper.LoadStateAsync(path)));
    }

    [Fact]
    public async Task AnInputAliasMayBeAbsentEmptyOrContainSignificantText()
    {
        var original = await TypedWorkspaceModelMapper.LoadStateAsync(Example);
        var model = LineageWorkspace.Binding.Read(original);
        model.RowsetInputs["child"].Alias = "  Förälder\t左  ";
        model.RowsetInputs["parent"].Alias = "";
        await TypedWorkspaceModelMapper.CreateAsync(model, original.Model, LineageWorkspace.Binding, path, "csharp");
        var reloaded = await LineageWorkspace.LoadAsync(path);
        Assert.Equal("  Förälder\t左  ", reloaded.RowsetInputs["child"].Alias);
        Assert.Equal("", reloaded.RowsetInputs["parent"].Alias);
        Assert.Null(reloaded.RowsetInputs["order-population"].Alias);
    }

    [Fact]
    public async Task EditableCSharpWorkspaceKeepsItsCompilableSourceAfterSave()
    {
        var source = Path.Combine(AppContext.BaseDirectory, "Workspace");
        Directory.CreateDirectory(path);
        foreach (var file in Directory.GetFiles(source))
            File.Copy(file, Path.Combine(path, Path.GetFileName(file)));
        var template = await TypedWorkspaceModelMapper.LoadStateAsync(path);
        Assert.Empty(LineageWorkspace.Binding.Read(template).Workspaces);
        var example = await TypedWorkspaceModelMapper.LoadStateAsync(Example);
        var model = LineageWorkspace.Binding.Read(example);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(example, LineageWorkspace.Binding.Write(model, template.Model)));
        await LineageWorkspace.SaveAsync(model, path);
        var saved = await TypedWorkspaceModelMapper.LoadStateAsync(path);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(example, saved));
        Assert.Equal(new[] { "MetaLineage.meta.cs", "workspace.meta" },
            Directory.GetFiles(path).Select(Path.GetFileName).Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData("record", "valid entity name and record identity")]
    [InlineData("entity", "valid entity name and record identity")]
    [InlineData("snapshot", "one revision per workspace")]
    [InlineData("grain", "one granularity")]
    [InlineData("measure group", "different measure group")]
    [InlineData("population", "attribute and population disagree")]
    [InlineData("contributor", "Duplicate contributing value")]
    public async Task RefusesContradictoryOrUnusableLineage(string problem, string expected)
    {
        var state = await TypedWorkspaceModelMapper.LoadStateAsync(Example);
        var m = LineageWorkspace.Binding.Read(state);
        switch (problem)
        {
            case "record":
                m.DefinitionReferences[0].RecordId = "";
                break;
            case "entity":
                m.DefinitionReferences[0].EntityName = "invalid field";
                break;
            case "snapshot":
                var previous = m.WorkspaceRevisions[0];
                m.WorkspaceRevisions.Add(new()
                {
                    Id = "another", Workspace = previous.Workspace, Location = previous.Location, Revision = "next"
                });
                break;
            case "grain":
                m.DimensionGranularityList.Add(new()
                {
                    Id = "second", DimensionUsage = m.DimensionUsages["ship-date"],
                    AnalyticalAttribute = m.AnalyticalAttributes["cube/month"]
                });
                break;
            case "measure group":
                var returns = new Rowset { Id = "returns", Name = "Returns", Workspace = m.Workspaces["cube"] };
                m.Rowsets.Add(returns);
                m.MeasureGroups.Add(new() { Id = "returns", Rowset = returns });
                m.DimensionUsages["ship-date"].MeasureGroup = m.MeasureGroups["returns"];
                break;
            case "population":
                var population = new RowsetInput
                {
                    Id = "other", Rowset = m.Rowsets["K"], Derivation = m.Derivations["average"]
                };
                m.RowsetInputs.Add(population);
                m.Aggregations["average-orders"].RowsetInput = population;
                break;
            case "contributor":
                m.ValueContributions.Add(new()
                {
                    Id = "duplicate", ValueDerivation = m.ValueDerivations["derive-x"], ValueInput = m.ValueInputs["y"]
                });
                break;
        }
        var error = Assert.Throws<InvalidDataException>(() => LineageWorkspace.Binding.Write(m, state.Model));
        Assert.Contains(expected, error.Message);
    }

    [Fact]
    public async Task ConditionalAggregateKeepsItsConditionLocalToOneOutput()
    {
        var state = await TypedWorkspaceModelMapper.LoadStateAsync(Example);
        var m = LineageWorkspace.Binding.Read(state);
        var total = m.ValueDerivations["average-result"];
        var other = new Value { Id = "unconditional", Name = "All orders" };
        var plain = new ValueDerivation { Id = "all", Value = other, Derivation = total.Derivation };
        m.Values.Add(other);
        m.Measures.Add(new() { Id = "all", Workspace = total.Derivation.Workspace, Value = other });
        m.ValueDerivations.Add(plain);
        m.ValueContributions.Add(new() { Id = "all", ValueDerivation = plain, ValueInput = m.ValueInputs["order-total"] });
        m.Aggregations.Add(new() { Id = "all", ValueDerivation = plain, RowsetInput = m.RowsetInputs["order-population"] });
        var conditional = new ConditionalSelection { Id = "selected", ValueDerivation = total };
        var customer = new ValueInput
        {
            Id = "customer", Derivation = total.Derivation,
            RowsetInput = m.RowsetInputs["order-population"], Value = m.Values["sales/CustomerKey"]
        };
        m.ConditionalSelections.Add(conditional);
        m.ValueInputs.Add(customer);
        m.SelectionConditions.Add(new() { Id = "key", ConditionalSelection = conditional, ValueInput = customer });
        await TypedWorkspaceModelMapper.CreateAsync(m, state.Model, LineageWorkspace.Binding, path, "xml");
        var saved = await LineageWorkspace.LoadAsync(path);
        var condition = Assert.Single(saved.SelectionConditions);
        var output = saved.Aggregations["average-orders"].ValueDerivation;
        Assert.Same(output, condition.ConditionalSelection.ValueDerivation);
        Assert.Equal("sales/CustomerKey", condition.ValueInput.Value.Id);
        Assert.Equal("sales/TotalDue", Assert.Single(saved.Contributors(output)).Value.Id);
        Assert.Same(Assert.Single(saved.Contributors(output)), Assert.Single(saved.Contributors(saved.ValueDerivations["all"])));
        Assert.DoesNotContain(saved.ConditionalSelections, s => s.ValueDerivation == saved.ValueDerivations["all"]);
        Assert.DoesNotContain(saved.FilterInputs, f => f.ValueInput == condition.ValueInput);
    }

    [Fact]
    public async Task RejectsContradictoryRowsetsKeysAndMethods()
    {
        var example = await TypedWorkspaceModelMapper.LoadStateAsync(Example);
        void Reject(Action<MetaLineageModel> change, string reason)
        {
            var model = LineageWorkspace.Binding.Read(example);
            change(model);
            var error = Assert.Throws<InvalidDataException>(() => LineageWorkspace.Binding.Write(model, example.Model));
            Assert.Contains(reason, error.Message);
        }

        Reject(m => m.ValueDerivations["derive-x"].Value = m.Values["M.y"], "result of this derivation");
        Reject(m => m.ValueInputs["y"].Value = m.Values["K.z"], "input rowset");
        Reject(m => m.KeyMatchList[0].Right = m.KeyMatchList[1].Right, "distinct rowset inputs");
        Reject(m => m.KeyMatchList[0].Right = m.KeyMatchList[0].Left, "distinct rowset inputs");
        Reject(m => m.Calculations["x"].ValueDerivation = m.ValueDerivations["derive-ratio"], "More than one");
        Reject(m => m.ValueInputs["evaluated-measure"].RowsetInput = m.RowsetInputs["customer-axis"], "input rowset");
        Reject(m => m.ValueInputs["evaluated-measure"].Derivation = m.Derivations["ship-month"],
            "Contribution belongs to a different derivation");
        Reject(m => m.ValueContributions["evaluated-measure"].ValueInput = m.ValueInputs["project-customer/source"],
            "requires a measure");
        Reject(m => m.Aggregations["cube-count"].RowsetInput = m.RowsetInputs["order-population"], "population belongs");
        Reject(m => m.RowCounts.Add(new() { Id = "count-with-value", Aggregation = m.Aggregations["average-orders"] }),
            "population alone");
        Reject(m => m.DimensionGranularityList[0].AnalyticalAttribute = m.AnalyticalAttributes["sales/TotalDue"],
            "selected dimension");
        Reject(m => m.DimensionInputs.Add(new()
        {
            Id = "ambiguous", RowsetInput = m.RowsetInputs["ship-axis"], DimensionUsage = m.DimensionUsages["order-date"],
            MeasureEvaluation = m.MeasureEvaluations["monthly-count"]
        }), "one role");
    }
}
