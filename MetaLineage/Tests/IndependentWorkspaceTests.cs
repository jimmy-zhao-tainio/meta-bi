using Meta.Integration;
using MetaLineage.Core;
using Xunit;

namespace MetaLineage.Tests;

public sealed class IndependentWorkspaceTests : IDisposable
{
    private readonly string path = Path.Combine(Path.GetTempPath(), "MetaLineage.Tests", Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(path)) Directory.Delete(path, recursive: true);
    }

    private async Task<MetaLineageModel> StoreAsync(MetaLineageModel model)
    {
        var workspace = await TypedWorkspaceModelMapper.LoadStateAsync(Path.Combine(AppContext.BaseDirectory, "Workspace"));
        await TypedWorkspaceModelMapper.CreateAsync(model, workspace.Model, LineageWorkspace.Binding, path, "xml");
        return await LineageWorkspace.LoadAsync(path);
    }

    [Fact]
    public async Task SameNamedDeploymentsKeepTheirOwnMeasureAndAttributeMappings()
    {
        var model = MetaLineageModel.CreateEmpty();
        var neutral = AddModel("spec", "MetaAnalytics");
        foreach (var id in new[] { "east", "west" })
        {
            var native = AddModel(id, "MetaTabular");
            var pair = new AnalyticalImplementation
            {
                Id = id, Specification = neutral.Workspace, Implementation = native.Workspace
            };
            model.AnalyticalImplementations.Add(pair);
            model.RowsetRealizations.Add(new()
            {
                Id = id, AnalyticalImplementation = pair,
                Specification = neutral.Attribute.Rowset, Implementation = native.Attribute.Rowset
            });
            model.MeasureRealizations.Add(new()
            {
                Id = id, AnalyticalImplementation = pair, Specification = neutral.Measure, Implementation = native.Measure
            });
            model.AttributeRealizations.Add(new()
            {
                Id = id, AnalyticalImplementation = pair, Specification = neutral.Attribute, Implementation = native.Attribute
            });
        }

        var saved = await StoreAsync(model);
        Assert.Equal(3, saved.Workspaces.Count);
        var field = saved.AnalyticalAttributes["spec"];
        var east = saved.MeasureRealizations["east"].AnalyticalImplementation;
        var west = saved.MeasureRealizations["west"].AnalyticalImplementation;
        Assert.Same(saved.AnalyticalAttributes["east"], saved.ResolveAttribute(east, field));
        Assert.Same(saved.AnalyticalAttributes["west"], saved.ResolveAttribute(west, field));

        saved.AttributeRealizations["east"].Implementation = saved.AnalyticalAttributes["west"];
        var mismatch = await Assert.ThrowsAsync<InvalidDataException>(() => LineageWorkspace.SaveAsync(saved, path));
        Assert.Contains("outside its analytical implementation", mismatch.Message);

        saved.AttributeRealizationList.Remove(saved.AttributeRealizations["east"]);
        await LineageWorkspace.SaveAsync(saved, path);
        var partial = await LineageWorkspace.LoadAsync(path);
        Assert.Null(partial.ResolveAttribute(partial.AnalyticalImplementations["east"], partial.AnalyticalAttributes["spec"]));
        Assert.Same(partial.AnalyticalAttributes["west"],
            partial.ResolveAttribute(partial.AnalyticalImplementations["west"], partial.AnalyticalAttributes["spec"]));

        (Workspace Workspace, Measure Measure, AnalyticalAttribute Attribute) AddModel(string id, string modelName)
        {
            var workspace = new Workspace { Id = id, Name = "Inventory", ModelName = modelName };
            var rowset = new Rowset { Id = id, Workspace = workspace, Name = "Stock" };
            var measure = new Measure { Id = id, Workspace = workspace, Value = new() { Id = id + "/total", Name = "Total" } };
            var attribute = new AnalyticalAttribute
            {
                Id = id, Rowset = rowset, Value = new() { Id = id + "/units", Name = "Units" }
            };
            model.Workspaces.Add(workspace);
            model.Rowsets.Add(rowset);
            model.AnalyticalTables.Add(new() { Id = id, Rowset = rowset });
            model.Values.Add(measure.Value);
            model.Values.Add(attribute.Value);
            model.Measures.Add(measure);
            model.AnalyticalAttributes.Add(attribute);
            return (workspace, measure, attribute);
        }
    }

    [Fact]
    public async Task FileToTableSeparatesSourcesConditionsAndGeneratedValues()
    {
        var model = MetaLineageModel.CreateEmpty();
        var feed = new Workspace { Id = "feed", Name = "Devices", ModelName = "FileLayout" };
        var warehouse = new Workspace { Id = "warehouse", Name = "Monitoring", ModelName = "MetaSchema" };
        model.WorkspaceList.AddRange([feed, warehouse]);
        var file = new Rowset { Id = "file", Name = "readings.csv", Workspace = feed };
        var devices = new Rowset { Id = "devices", Name = "Device", Workspace = warehouse };
        var result = new Rowset { Id = "result", Name = "Reading", Workspace = warehouse };
        model.RowsetList.AddRange([file, devices, result]);
        model.RelationalTables.Add(new() { Id = "devices", Rowset = devices });
        model.RelationalTables.Add(new() { Id = "result", Rowset = result });
        var load = new Derivation { Id = "import", Workspace = feed, Name = "Import device readings" };
        model.Derivations.Add(load);
        model.RowsetDerivations.Add(new() { Id = "result", Rowset = result, Derivation = load });
        var readings = new RowsetInput { Id = "readings", Derivation = load, Rowset = file };
        var lookup = new RowsetInput { Id = "lookup", Derivation = load, Rowset = devices };
        model.RowsetInputList.AddRange([readings, lookup]);
        model.KeyMatchList.Add(new() { Id = "serial", Left = Read(readings, "Serial"), Right = Read(lookup, "Serial") });
        model.FilterInputs.Add(new() { Id = "valid", ValueInput = Read(readings, "Valid") });
        var choice = new ConditionalSelection
        {
            Id = "choose", ValueDerivation = Write("Reading", Read(readings, "Raw"), Read(readings, "Corrected"))
        };
        model.ConditionalSelections.Add(choice);
        model.SelectionConditions.Add(new() { Id = "useCorrection", ConditionalSelection = choice, ValueInput = Read(readings, "Calibrated") });
        model.GeneratedValues.Add(new() { Id = "timestamp", ValueDerivation = Write("ImportedAt") });
        model.Conversions.Add(new() { Id = "date", ValueDerivation = Write("RecordedAt", Read(readings, "Timestamp")) });
        model.Lookups.Add(new() { Id = "device", ValueDerivation = Write("DeviceId", Read(lookup, "Id")) });

        var saved = await StoreAsync(model);
        var selected = Assert.Single(saved.ConditionalSelections);
        Assert.Equal(new[] { "Corrected", "Raw" }, saved.Contributors(selected.ValueDerivation)
            .Select(i => i.Value.Name).Order(StringComparer.Ordinal));
        var condition = Assert.Single(saved.SelectionConditions);
        Assert.Same(selected, condition.ConditionalSelection);
        Assert.Equal("Calibrated", condition.ValueInput.Value.Name);
        Assert.Equal("Valid", Assert.Single(saved.FilterInputs).ValueInput.Value.Name);
        Assert.Empty(saved.Contributors(Assert.Single(saved.GeneratedValues).ValueDerivation));
        var timestamp = Assert.Single(saved.Conversions).ValueDerivation;
        var device = Assert.Single(saved.Lookups).ValueDerivation;
        Assert.Equal("readings.csv", Assert.Single(saved.Contributors(timestamp)).RowsetInput!.Rowset.Name);
        Assert.Equal("Device", Assert.Single(saved.Contributors(device)).RowsetInput!.Rowset.Name);

        saved.SelectionConditionList.Clear();
        var missing = await Assert.ThrowsAsync<InvalidDataException>(() => LineageWorkspace.SaveAsync(saved, path));
        Assert.Contains("Conditional selection needs a condition", missing.Message);

        Value Field(Rowset owner, string name)
        {
            var value = new Value { Id = owner.Id + "/" + name, Name = name };
            model.Values.Add(value);
            model.Columns.Add(new() { Id = value.Id, Rowset = owner, Value = value });
            return value;
        }

        ValueInput Read(RowsetInput input, string name)
        {
            var field = Field(input.Rowset, name);
            var use = new ValueInput { Id = field.Id, Derivation = load, Value = field, RowsetInput = input };
            model.ValueInputs.Add(use);
            return use;
        }

        ValueDerivation Write(string name, params ValueInput[] sources)
        {
            var output = new ValueDerivation { Id = name, Derivation = load, Value = Field(result, name) };
            model.ValueDerivations.Add(output);
            foreach (var source in sources)
                model.ValueContributions.Add(new() { Id = source.Id, ValueDerivation = output, ValueInput = source });
            return output;
        }
    }
}
