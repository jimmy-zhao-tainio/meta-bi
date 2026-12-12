using MetaLineage.Core;
using Xunit;

namespace MetaLineage.Tests;

public sealed class AdventureWorksTests
{
    [Fact]
    public async Task SavedStackKeepsAllTablesAndSeparatesWritesFromInputOccurrences()
    {
        var m = await LineageWorkspace.LoadAsync(Path.Combine(AppContext.BaseDirectory, "AdventureWorks"));
        Assert.Equal(12, m.WorkspaceRevisionList.Count);
        Assert.All(m.WorkspaceRevisions, w =>
        {
            Assert.StartsWith("../../", w.Location);
            Assert.Matches("^[A-F0-9]{64}$", w.Revision);
        });
        Assert.Equal(71, m.RelationalTables.Count(t => t.Rowset.Workspace.Name == "AdventureWorks2022"));
        foreach (var (layer, tables, written, writes, reads, previous, sources) in new[]
        {
            ("AdventureWorksRawVault", 232, 53, 53, 165, "AdventureWorks2022", 16),
            ("AdventureWorksBusinessVault", 47, 47, 47, 162, "AdventureWorksRawVault", 49),
            ("AdventureWorksAnalytics", 11, 11, 28, 164, "AdventureWorksBusinessVault", 38),
            ("AdventureWorks Sales (Tabular)", 11, 11, 11, 11, "AdventureWorksAnalytics", 11)
        })
        {
            Assert.Equal(tables, m.Rowsets.Count(r => r.Workspace.Name == layer));
            var outputs = m.RowsetDerivations.Where(d => d.Rowset.Workspace.Name == layer).ToArray();
            Assert.Equal(written, outputs.Select(d => d.Rowset).Distinct().Count());
            var writers = outputs.Select(o => o.Derivation).ToHashSet();
            Assert.Equal(writes, writers.Count);
            var inputs = m.RowsetInputs.Where(i => writers.Contains(i.Derivation)).ToArray();
            Assert.Equal(reads, inputs.Length);
            Assert.Equal(sources, inputs.Where(i => i.Rowset.Workspace.Name == previous).Select(i => i.Rowset).Distinct().Count());
            Assert.All(inputs, input => Assert.Contains(input.Rowset.Workspace.Name, new[] { previous, layer }));
        }

        Assert.Equal(11, m.RowsetRealizationList.Count);
        Assert.Equal(72, m.AttributeRealizationList.Count);
        Assert.Equal(11, m.MeasureRealizationList.Count);
        var writesByValue = m.ValueDerivationEvidences.Where(e => e.DefinitionReference.EntityName == "WriteValue")
            .Select(e => e.ValueDerivation).ToHashSet();
        Assert.Equal(913, writesByValue.Count);
        var expressions = m.ValueDerivationEvidences.Where(e => e.DefinitionReference.EntityName == "ScalarExpression")
            .Select(e => e.ValueDerivation).ToHashSet();
        Assert.True(writesByValue.SetEquals(expressions));
        var classified = m.DirectCopyList.Where(c => writesByValue.Contains(c.ValueDerivation)).Select(c => c.ValueDerivation)
            .Concat(m.Conversions.Select(c => c.ValueDerivation))
            .Concat(m.Calculations.Select(c => c.ValueDerivation))
            .Concat(m.GeneratedValues.Select(c => c.ValueDerivation))
            .Concat(m.ConditionalSelections.Select(c => c.ValueDerivation))
            .Concat(m.SessionContextInputs.Select(s => s.ValueDerivation)).ToArray();
        Assert.Equal(writesByValue.Count, classified.Length);
        Assert.True(writesByValue.SetEquals(classified));
        Assert.Empty(m.DerivationLimitations);
        Assert.Empty(m.ValueDerivationLimitations);
        Assert.Equal(240, m.SessionContextInputList.Count);
        Assert.Equal(120, m.SessionContextInputs.Count(s => s.Key == "MetaPipeline.AuditId"));
        Assert.All(m.SessionContextInputs, s =>
        {
            var name = s.ValueDerivation.Value.Name;
            Assert.Contains(name, new[] { "AuditId", "LoadTimestamp", "InsertDateTime2" });
            Assert.Equal(name == "AuditId" ? "MetaPipeline.AuditId" : "MetaPipeline.TaskStartedAtUtc", s.Key);
            Assert.Equal("FunctionCall", s.DefinitionReference.EntityName);
            Assert.Empty(m.Contributors(s.ValueDerivation));
        });
    }

    [Fact]
    public async Task SavedStackKeepsDateControlsAndMergeTargetKeysOutOfValueContributions()
    {
        var m = await LineageWorkspace.LoadAsync(Path.Combine(AppContext.BaseDirectory, "AdventureWorks"));
        Assert.Equal(363, m.JoinConditionList.Count);
        Assert.Equal(118, m.RowFilterList.Count);
        Assert.Equal(4, m.DuplicateEliminationList.Count);
        Assert.Equal(20, m.TargetMatchList.Count);
        Assert.Equal(20, m.ActionConditionList.Count);
        var dates = m.ConditionalSelections.Where(c => c.ValueDerivation.Value.Name is "DayName" or "MonthName").ToArray();
        Assert.Equal(8, dates.Length);
        foreach (var date in dates)
        {
            var writer = date.ValueDerivation.Derivation;
            var input = Assert.Single(m.SelectionConditions, c => c.ConditionalSelection == date).ValueInput;
            Assert.Contains(input.Value.Name, writer.Name);
            Assert.Empty(m.Contributors(date.ValueDerivation));
        }
        var lines = m.TargetMatches.Where(t => t.RowCondition.Derivation.Name.StartsWith("Fact_SalesLine (")).ToArray();
        Assert.Equal(2, lines.Length);
        foreach (var match in lines)
        {
            var keys = m.TargetConditionInputs.Where(i => i.RowCondition == match.RowCondition);
            Assert.Equal(new[] { "SalesOrderDetailID", "SalesOrderID" }, keys.Select(i => i.Column.Value.Name).Order());
            Assert.DoesNotContain(m.RowsetInputs, i => i.Derivation == match.RowCondition.Derivation &&
                i.Rowset.Name == "dw.Fact_SalesLine");
        }
    }

    [Fact]
    public async Task BothSalesOrderMergeActionsTraceTheTabularAverageToTheSameSourceField()
    {
        var m = await LineageWorkspace.LoadAsync(Path.Combine(AppContext.BaseDirectory, "AdventureWorks"));
        var measure = Assert.Single(m.MeasureRealizations, r => r.Implementation.Value.Name == "Average Order Value");
        var aggregate = Assert.Single(m.Aggregations, a => a.ValueDerivation.Value == measure.Specification.Value);
        var source = Assert.Single(m.Contributors(aggregate.ValueDerivation));
        var attribute = Assert.Single(m.AnalyticalAttributes, a => a.Value == source.Value);
        var implemented = m.ResolveAttribute(measure.AnalyticalImplementation, attribute);
        Assert.Equal(("Sales Orders", "Total Due Value"), (implemented!.Rowset.Name, implemented.Value.Name));

        void CheckField(Value value, string workspace, string table)
        {
            var rows = Assert.Single(m.Columns, c => c.Value == value).Rowset;
            Assert.Equal((workspace, table, "TotalDue"), (rows.Workspace.Name, rows.Name, value.Name));
        }

        Value Contributor(Value result, int writers = 1)
        {
            var definitions = m.ValueDerivations.Where(d => d.Value == result).ToArray();
            Assert.Equal(writers, definitions.Length);
            return Assert.Single(definitions.Select(d => Assert.Single(m.Contributors(d)).Value).Distinct());
        }

        var fact = Contributor(implemented.Value);
        CheckField(fact, "AdventureWorksAnalytics", "dw.Fact_SalesOrder");
        var actions = m.ValueDerivations.Where(d => d.Value == fact).ToArray();
        Assert.Equal(new[] { "Fact_SalesOrder (MERGE INSERT)", "Fact_SalesOrder (MERGE UPDATE)" },
            actions.Select(a => a.Derivation.Name).Order(StringComparer.Ordinal));
        var business = Contributor(fact, 2);
        CheckField(business, "AdventureWorksBusinessVault", "dbo.BHS_SalesOrder_SalesOrderHeader");
        var raw = Contributor(business);
        CheckField(raw, "AdventureWorksRawVault", "dbo.HS_SalesOrderHeader_SalesOrderHeader");
        CheckField(Contributor(raw), "AdventureWorks2022", "Sales.SalesOrderHeader");
    }
}
