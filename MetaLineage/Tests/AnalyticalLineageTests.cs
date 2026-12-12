using Meta.Integration;
using MetaLineage.Core;
using Xunit;

namespace MetaLineage.Tests;

public sealed class AnalyticalLineageTests : IDisposable
{
    private readonly MetaLineageModel model = MetaLineageModel.CreateEmpty();
    private readonly string path = Path.Combine(Path.GetTempPath(), "MetaLineage.Tests", Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(path)) Directory.Delete(path, recursive: true);
    }

    [Fact]
    public async Task ScalarQueriesFollowTheirOwnCountPopulationAcrossDeployments()
    {
        var spec = AddWorkspace("spec", "MetaAnalytics");
        var stock = AddRowset(spec, "stock", "Stock");
        model.AnalyticalTables.Add(new() { Id = "stock", Rowset = stock });
        var count = CountRows(stock);

        var table = AddRowset(AddWorkspace("tabular", "MetaTabular"), "table", "Stock");
        model.AnalyticalTables.Add(new() { Id = "table", Rowset = table });
        var group = AddGroup(AddWorkspace("cube", "MetaMultiDimensional"), "snapshot", "Stock");
        Deploy(table, "warehouse");
        var cubeMeasure = Deploy(group.Rowset, "ledger");
        model.CubeMeasureList.Add(new() { Id = "snapshot", Measure = cubeMeasure, MeasureGroup = group });

        var saved = await StoreAsync();
        Assert.Empty(saved.AnalyticalAttributes);
        Assert.Empty(saved.Contributors(Assert.Single(saved.RowCounts).Aggregation.ValueDerivation));
        AssertPath(saved, "tabular", "table", "warehouse");
        AssertPath(saved, "cube", "snapshot", "ledger");

        var mapping = Assert.Single(saved.RowsetRealizationList, r => r.Implementation == saved.Rowsets["table"]);
        mapping.Implementation = saved.Rowsets["snapshot"];
        await Assert.ThrowsAsync<InvalidDataException>(() => LineageWorkspace.SaveAsync(saved, path));

        saved.RowsetRealizationList.Remove(mapping);
        await LineageWorkspace.SaveAsync(saved, path);
        var partial = await LineageWorkspace.LoadAsync(path);
        Assert.Null(partial.ResolveRowset(partial.AnalyticalImplementations["tabular"], partial.Rowsets["stock"]));
        Assert.Empty(partial.SourceRowsets(QueryWriter(partial, "tabular")));
        AssertPath(partial, "cube", "snapshot", "ledger");

        var index = new LineageIndex(partial);
        var target = index.SelectItem("tabular", null, "tabular/count");
        var visit = Assert.Single(index.Trace(target, LineageDirection.Sources, depth: 3));
        var unresolved = Assert.Single(Assert.Single(visit.Branches).Inputs);
        Assert.Same(partial.Rowsets["stock"], unresolved.Declared.Rowset);
        Assert.Null(unresolved.Resolved);

        Measure Deploy(Rowset native, string source)
        {
            var id = native.Workspace.Id;
            var pair = new AnalyticalImplementation { Id = id, Specification = spec, Implementation = native.Workspace };
            var implementation = AddMeasure(native.Workspace, id + "/count", count.Value.Name);
            model.AnalyticalImplementations.Add(pair);
            model.MeasureRealizations.Add(new()
            {
                Id = id, AnalyticalImplementation = pair, Specification = count, Implementation = implementation
            });
            model.RowsetRealizationList.Add(new()
            {
                Id = id, AnalyticalImplementation = pair, Specification = stock, Implementation = native
            });

            var raw = AddRowset(AddWorkspace(source, "MetaSchema"), source, "dbo.Stock");
            var load = new Derivation { Id = id + "/load", Name = "Load stock", Workspace = native.Workspace };
            model.RelationalTables.Add(new() { Id = source, Rowset = raw });
            model.Derivations.Add(load);
            model.RowsetInputs.Add(new() { Id = source, Rowset = raw, Derivation = load });
            model.RowsetDerivations.Add(new() { Id = id, Rowset = native, Derivation = load });
            Query(native.Workspace, implementation);
            return implementation;
        }

        static Derivation QueryWriter(MetaLineageModel m, string deployment)
        {
            var result = Assert.Single(m.AnalyticalQueryResults, q => q.Rowset.Workspace == m.Workspaces[deployment]);
            return Assert.Single(m.RowsetDerivations, r => r.Rowset == result.Rowset).Derivation;
        }

        static void AssertPath(MetaLineageModel m, string deployment, string native, string source)
        {
            var rows = Assert.Single(m.SourceRowsets(QueryWriter(m, deployment)));
            Assert.Same(m.Rowsets[native], rows);
            Assert.Same(rows, m.ResolveRowset(m.AnalyticalImplementations[deployment], m.Rowsets["stock"]));
            var load = Assert.Single(m.RowsetDerivations, r => r.Rowset == rows);
            Assert.Same(m.Rowsets[source], Assert.Single(m.SourceRowsets(load.Derivation)));
        }
    }

    [Fact]
    public async Task FactMeasureUsesItsRealizedGroupWithoutInventingACubeAttribute()
    {
        var spec = AddWorkspace("spec", "MetaAnalytics");
        var sales = AddRowset(spec, "sales", "Sales");
        model.AnalyticalTables.Add(new() { Id = "sales", Rowset = sales });
        var amount = new Value { Id = "amount", Name = "Amount" };
        model.Values.Add(amount);
        model.AnalyticalAttributes.Add(new() { Id = "amount", Rowset = sales, Value = amount });

        var total = AddMeasure(spec, "total", "Revenue");
        var definition = new Derivation { Id = "sum", Name = "Sum the sales amounts", Workspace = spec };
        var rows = new RowsetInput { Id = "source", Rowset = sales, Derivation = definition };
        var source = new ValueInput { Id = "amount", Value = amount, RowsetInput = rows, Derivation = definition };
        var output = new ValueDerivation { Id = "sum", Derivation = definition, Value = total.Value };
        model.Derivations.Add(definition);
        model.RowsetInputs.Add(rows);
        model.ValueInputs.Add(source);
        model.ValueDerivations.Add(output);
        model.ValueContributions.Add(new() { Id = "amount", ValueDerivation = output, ValueInput = source });
        model.Aggregations.Add(new() { Id = "sum", RowsetInput = rows, ValueDerivation = output });

        var cube = AddWorkspace("cube", "MetaMultiDimensional");
        var group = AddGroup(cube, "facts", "Sales transactions");
        var other = AddGroup(cube, "returns", "Returns");
        var native = AddMeasure(cube, "revenue", "Revenue");
        var pair = new AnalyticalImplementation { Id = "deploy", Specification = spec, Implementation = cube };
        model.AnalyticalImplementations.Add(pair);
        model.CubeMeasures.Add(new() { Id = "revenue", Measure = native, MeasureGroup = group });
        model.MeasureRealizations.Add(new() { Id = "measure", Specification = total, Implementation = native, AnalyticalImplementation = pair });
        model.RowsetRealizations.Add(new() { Id = "rows", Specification = sales, Implementation = group.Rowset, AnalyticalImplementation = pair });
        var query = Query(cube, native);

        var saved = await StoreAsync();
        Assert.Empty(saved.AttributeRealizations);
        Assert.Same(saved.Rowsets[group.Rowset.Id], Assert.Single(saved.SourceRowsets(saved.Derivations[query.Id])));
        saved.RowsetRealizations["rows"].Implementation = saved.Rowsets[other.Rowset.Id];
        var error = await Assert.ThrowsAsync<InvalidDataException>(() => LineageWorkspace.SaveAsync(saved, path));
        Assert.Contains("Realized population differs", error.Message);
    }

    [Fact]
    public async Task SharedDateAxisPreservesTheGroupOfEachEvaluatedMeasure()
    {
        var cube = AddWorkspace("cube", "MetaMultiDimensional");
        var receipts = AddGroup(cube, "receipts", "Receipts");
        var returns = AddGroup(cube, "returns", "Returns");
        var received = CountRows(receipts.Rowset);
        var returned = CountRows(returns.Rowset);
        var query = Query(cube, received, returned);
        var date = new Dimension { Id = "calendar", Rowset = AddRowset(cube, "calendar", "Date") };
        var axis = new RowsetInput { Id = "date", Derivation = query, Rowset = date.Rowset };
        var month = new Value { Id = "month", Name = "Month" };
        var key = new ValueInput { Id = month.Id, Value = month, RowsetInput = axis, Derivation = query };
        model.Dimensions.Add(date);
        model.RowsetInputs.Add(axis);
        model.Values.Add(month);
        model.AnalyticalAttributes.Add(new() { Id = month.Id, Value = month, Rowset = date.Rowset });
        model.ValueInputs.Add(key);
        model.GroupingKeys.Add(new() { Id = month.Id, ValueInput = key });

        foreach (var (group, count) in new[] { (receipts, received), (returns, returned) })
        {
            var evaluation = Assert.Single(model.MeasureEvaluations, e =>
                model.Contributors(e.ValueDerivation).Single().Value == count.Value);
            var usage = new DimensionUsage { Id = group.Id, Dimension = date, MeasureGroup = group, RoleName = "Movement date" };
            model.CubeMeasureList.Add(new() { Id = group.Id, Measure = count, MeasureGroup = group });
            model.DimensionUsages.Add(usage);
            model.DimensionInputs.Add(new()
            {
                Id = group.Id, DimensionUsage = usage, RowsetInput = axis, MeasureEvaluation = evaluation
            });
        }

        var saved = await StoreAsync();
        var grouping = Assert.Single(saved.GroupingKeys).ValueInput;
        Assert.Equal(2, saved.MeasureEvaluations.Count);
        Assert.Equal(new[] { "calendar", "receipts", "returns" },
            saved.SourceRowsets(grouping.Derivation).Select(r => r.Id).Order(StringComparer.Ordinal));
        foreach (var evaluation in saved.MeasureEvaluations)
        {
            var input = Assert.Single(saved.DimensionInputs, i => i.MeasureEvaluation == evaluation);
            var value = Assert.Single(saved.Contributors(evaluation.ValueDerivation)).Value;
            var measure = Assert.Single(saved.CubeMeasureList, c => c.Measure.Value == value);
            Assert.Same(grouping.RowsetInput, input.RowsetInput);
            Assert.Same(measure.MeasureGroup, input.DimensionUsage.MeasureGroup);
        }

        saved.DimensionInputs["receipts"].DimensionUsage = saved.DimensionUsages["returns"];
        await Assert.ThrowsAsync<InvalidDataException>(() => LineageWorkspace.SaveAsync(saved, path));
    }

    private MeasureGroup AddGroup(Workspace cube, string id, string name)
    {
        var group = new MeasureGroup { Id = id, Rowset = AddRowset(cube, id, name) };
        model.MeasureGroups.Add(group);
        return group;
    }

    private async Task<MetaLineageModel> StoreAsync()
    {
        var template = await TypedWorkspaceModelMapper.LoadStateAsync(Path.Combine(AppContext.BaseDirectory, "Workspace"));
        await TypedWorkspaceModelMapper.CreateAsync(model, template.Model, LineageWorkspace.Binding, path, "xml");
        return await LineageWorkspace.LoadAsync(path);
    }

    private Workspace AddWorkspace(string id, string modelName)
    {
        var workspace = new Workspace { Id = id, Name = "Inventory", ModelName = modelName };
        model.Workspaces.Add(workspace);
        return workspace;
    }

    private Rowset AddRowset(Workspace workspace, string id, string name)
    {
        var rows = new Rowset { Id = id, Workspace = workspace, Name = name };
        model.Rowsets.Add(rows);
        return rows;
    }

    private Measure AddMeasure(Workspace workspace, string id, string name)
    {
        var measure = new Measure { Id = id, Workspace = workspace, Value = new() { Id = id, Name = name } };
        model.Values.Add(measure.Value);
        model.Measures.Add(measure);
        return measure;
    }

    private Measure CountRows(Rowset population)
    {
        var id = population.Id + "/count";
        var measure = AddMeasure(population.Workspace, id, population.Name + " count");
        var count = new Derivation { Id = id, Workspace = population.Workspace, Name = measure.Value.Name };
        var input = new RowsetInput { Id = id, Derivation = count, Rowset = population };
        var output = new ValueDerivation { Id = id, Derivation = count, Value = measure.Value };
        var aggregate = new Aggregation { Id = id, RowsetInput = input, ValueDerivation = output };
        model.Derivations.Add(count);
        model.RowsetInputs.Add(input);
        model.ValueDerivations.Add(output);
        model.Aggregations.Add(aggregate);
        model.RowCounts.Add(new() { Id = id, Aggregation = aggregate });
        return measure;
    }

    private Derivation Query(Workspace workspace, params Measure[] measures)
    {
        var id = workspace.Id + "/query";
        var result = AddRowset(workspace, id, "Totals");
        var query = new Derivation { Id = id, Workspace = workspace, Name = "Evaluate counts" };
        model.AnalyticalQueryResults.Add(new() { Id = id, Rowset = result });
        model.Derivations.Add(query);
        model.RowsetDerivations.Add(new() { Id = id, Derivation = query, Rowset = result });
        foreach (var measure in measures)
        {
            var key = measure.Id + "/result";
            var value = new Value { Id = key, Name = measure.Value.Name };
            var input = new ValueInput { Id = key, Derivation = query, Value = measure.Value };
            var output = new ValueDerivation { Id = key, Derivation = query, Value = value };
            model.Values.Add(value);
            model.Columns.Add(new() { Id = key, Rowset = result, Value = value });
            model.ValueInputs.Add(input);
            model.ValueDerivations.Add(output);
            model.ValueContributions.Add(new() { Id = key, ValueInput = input, ValueDerivation = output });
            model.MeasureEvaluations.Add(new() { Id = key, ValueDerivation = output });
        }
        return query;
    }
}
