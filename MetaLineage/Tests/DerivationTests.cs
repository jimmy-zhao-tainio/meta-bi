using MetaLineage.Core;
using Xunit;

namespace MetaLineage.Tests;

public sealed class DerivationTests
{
    [Fact]
    public async Task WritersOfTheSameColumnKeepTheirOwnContributorsAndRowOccurrences()
    {
        var m = await LoadExampleAsync();
        var writes = m.ValueDerivations.Where(d => d.Value == m.Values["T.x"]).ToArray();
        Assert.Equal(2, writes.Length);
        foreach (var write in writes)
        {
            Assert.Same(m.Rowsets["T"], Assert.Single(m.RowsetDerivations, r => r.Derivation == write.Derivation).Rowset);
            Assert.Single(m.Calculations, c => c.ValueDerivation == write);
        }

        var first = Assert.Single(writes, w => w.Derivation.Id == "load-t");
        var rows = m.SourceRowsets(first.Derivation);
        Assert.Equal(new[] { "K", "M" }, rows.Select(i => i.Name).Order(StringComparer.Ordinal));
        var sources = m.Contributors(first).ToArray();
        Assert.Equal(new[] { "K.z", "M.y" }, sources.Select(i => i.Value.Id).Order(StringComparer.Ordinal));
        var match = Assert.Single(m.KeyMatchList, p => p.Left.Derivation == first.Derivation);
        Assert.Equal(("M.k", "K.k"), (match.Left.Value.Id, match.Right.Value.Id));
        Assert.Same(match.Left.RowsetInput, Assert.Single(sources, s => s.Value.Id == "M.y").RowsetInput);
        Assert.Same(match.Right.RowsetInput, Assert.Single(sources, s => s.Value.Id == "K.z").RowsetInput);

        var second = Assert.Single(writes, w => w != first);
        var relatives = m.Contributors(second).ToArray();
        Assert.Equal(2, relatives.Length);
        var child = Assert.Single(relatives, i => i.RowsetInput?.Alias == "child");
        var parent = Assert.Single(relatives, i => i.RowsetInput?.Alias == "parent");
        Assert.Same(m.Values["M.y"], child.Value);
        Assert.Same(child.Value, parent.Value);
        Assert.Same(child.RowsetInput!.Rowset, parent.RowsetInput!.Rowset);
        var filter = Assert.Single(m.FilterInputs).ValueInput;
        Assert.Same(child.RowsetInput, filter.RowsetInput);
        Assert.Equal("IsActive", filter.Value.Name);
        Assert.DoesNotContain(filter, relatives);
    }

    [Fact]
    public async Task SqlOutputTracesThroughQueryEvaluationNeutralMeasureAndPartition()
    {
        var m = await LoadExampleAsync();
        ValueDerivation Writer(Value value) => Assert.Single(m.ValueDerivations, d => d.Value == value);

        var written = Assert.Single(m.Contributors(Writer(m.Values["OrderSummary.Amount"])));
        Assert.Same(m.AnalyticalQueryResults["by-customer"].Rowset, written.RowsetInput!.Rowset);
        var queryOutput = Writer(written.Value);
        Assert.Single(m.MeasureEvaluations, e => e.ValueDerivation == queryOutput);
        var grouping = Assert.Single(m.GroupingKeys, g => g.ValueInput.Derivation == queryOutput.Derivation);
        Assert.Equal("tabular-sales/CustomerKey", grouping.ValueInput.Value.Id);
        Assert.Contains(m.ValueContributions, c => c.ValueInput == grouping.ValueInput);

        var evaluated = Assert.Single(m.Contributors(queryOutput));
        var measure = Assert.Single(m.MeasureRealizations, r => r.Implementation.Value == evaluated.Value);
        Assert.Same(m.Rowsets["tabular-sales"], Assert.Single(m.SourceRowsets(queryOutput.Derivation)));
        Assert.Same(m.Rowsets["tabular-sales"], Assert.Single(m.MeasuredRowsets(queryOutput.Derivation)));
        var average = Writer(measure.Specification.Value);
        var population = Assert.Single(m.Aggregations, a => a.ValueDerivation == average).RowsetInput;
        var source = Assert.Single(m.Contributors(average));
        Assert.Equal("sales/TotalDue", source.Value.Id);
        Assert.Same(population, source.RowsetInput);
        Assert.Equal("AverageAggregateFunction", Assert.Single(m.ValueDerivationEvidences,
            e => e.ValueDerivation == average).DefinitionReference.EntityName);

        var specification = Assert.Single(m.AnalyticalAttributes, a => a.Value == source.Value);
        var attribute = m.ResolveAttribute(measure.AnalyticalImplementation, specification);
        Assert.NotNull(attribute);
        var column = Writer(attribute.Value);
        var physical = Assert.Single(m.Contributors(column));
        Assert.Equal("TotalDue", physical.Value.Name);
        Assert.Equal("dw.Fact_SalesOrder", physical.RowsetInput!.Rowset.Name);
        Assert.Equal("SalesOrders_TotalDue", Assert.Single(m.ValueDerivationEvidences,
            e => e.ValueDerivation == column).DefinitionReference.RecordId);
        var evidence = Assert.Single(m.DerivationEvidences, e => e.Derivation == column.Derivation).DefinitionReference;
        Assert.Equal("SalesOrders_Partition", evidence.RecordId);
        Assert.Equal("MetaTabular", evidence.WorkspaceRevision.Workspace.ModelName);
        Assert.Equal("216796fbcbbc21b086d9d43691a98fab8c9d322a", evidence.WorkspaceRevision.Revision);
    }

    [Fact]
    public async Task FilteringACountByDateDoesNotMakeDateTheCountedPopulation()
    {
        var m = await LoadExampleAsync();
        var count = m.Derivations["count-orders"];
        var calendar = new RowsetInput { Id = "calendar", Rowset = m.Rowsets["cube/dates"], Derivation = count };
        var day = new ValueInput { Id = "day", Derivation = count, RowsetInput = calendar, Value = m.Values["cube/day"] };
        m.RowsetInputs.Add(calendar);
        m.ValueInputs.Add(day);
        m.FilterInputs.Add(new() { Id = "selected-day", ValueInput = day });

        var query = m.Derivations["ship-month"];
        Assert.Equal("Orders", Assert.Single(m.MeasuredRowsets(query)).Name);
        Assert.Equal(new[] { "Date", "Orders" }, m.SourceRowsets(query).Select(r => r.Name).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task CubeRowCountHasAPopulationAndUsesTheSelectedDateRole()
    {
        var m = await LoadExampleAsync();
        var result = m.AnalyticalQueryResults["cube/by-ship-month"].Rowset;
        var query = Assert.Single(m.RowsetDerivations, r => r.Rowset == result).Derivation;
        Assert.Equal(new[] { "Date", "Orders" }, m.SourceRowsets(query).Select(r => r.Name).Order(StringComparer.Ordinal));
        Assert.Equal("Orders", Assert.Single(m.MeasuredRowsets(query)).Name);
        var evaluation = Assert.Single(m.MeasureEvaluations, e => e.ValueDerivation.Derivation == query);
        var evaluated = Assert.Single(m.Contributors(evaluation.ValueDerivation));
        var count = Assert.Single(m.RowCounts, c => c.Aggregation.ValueDerivation.Value == evaluated.Value).Aggregation;
        Assert.Same(m.MeasureGroups["cube/orders"].Rowset, count.RowsetInput.Rowset);
        Assert.Empty(m.Contributors(count.ValueDerivation));
        var key = Assert.Single(m.GroupingKeys, k => k.ValueInput.Derivation == query).ValueInput;
        var usage = Assert.Single(m.DimensionInputs, i =>
            i.RowsetInput == key.RowsetInput && i.MeasureEvaluation == evaluation).DimensionUsage;
        Assert.Equal("Month", key.Value.Name);
        Assert.Equal("Ship Date", usage.RoleName);
        Assert.Same(m.DimensionUsages["order-date"].Dimension, usage.Dimension);
        Assert.Same(usage.MeasureGroup.Rowset, count.RowsetInput.Rowset);
        Assert.Equal("Day", Assert.Single(m.DimensionGranularityList, g => g.DimensionUsage == usage).AnalyticalAttribute.Value.Name);
        Assert.Same(count.ValueDerivation.Derivation, Assert.Single(m.DerivationLimitations).Derivation);
    }

    private static Task<MetaLineageModel> LoadExampleAsync() =>
        LineageWorkspace.LoadAsync(Path.Combine(AppContext.BaseDirectory, "OrderReporting"));
}
