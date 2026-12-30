using Meta.Integration;
using Meta.Operations.Domain;
using MetaBi.Tests.Common;
using MetaConvert.AnalyticsToMultiDimensional;
using MetaConvert.AnalyticsToTabular;
using MetaLineage.Core;
using MetaLineage.Transform;
using Xunit;
using A = MetaAnalytics;
using M = MetaMultiDimensional;
using T = MetaTabular;

namespace MetaLineage.Tests;

public sealed class AnalyticalDeriveCliTests : IDisposable
{
    private readonly DirectoryInfo root = Directory.CreateTempSubdirectory("meta-lineage-analytics-");
    private static readonly string Runs = Path.Combine(CliTestRunner.FindRepositoryRoot("Demos"),
        "Demos", "AdventureWorksBiStackDemo", "Runs");
    private static readonly string Analytics = Path.Combine(Runs, "analytics", "Analytics");
    private static readonly string Tabular = Path.Combine(Runs, "analytics", "Tabular");
    private static readonly string Warehouse = Path.Combine(Runs, "dw", "Schema");
    private string Output => Path.Combine(root.FullName, "Lineage");

    [Fact]
    public async Task NativeProjectionsResolveTheirOwnMeasuresAndKeepChangedDaxSeparate()
    {
        var source = SalesModel();
        var analytics = Path.Combine(root.FullName, "Analytics");
        TypedWorkspaceModelMapper.Create(source, A.Core.AnalyticsModels.LoadContract(),
            new A.MetaAnalyticsWorkspaceBinding(), analytics, "xml");

        var cube = AnalyticsToMultiDimensionalConverter.Convert(source);
        var cubePath = Path.Combine(root.FullName, "Cube");
        var usage = Assert.Single(cube.DimensionUsageList);
        usage.RoleName = "Order date";
        cube.PartitionList.Add(new()
        {
            Id = "quarter", Name = "Quarter", Ordinal = "1", MeasureGroup = usage.MeasureGroup,
            MultiDimensionalDataSource = Assert.Single(cube.MultiDimensionalDataSourceList),
            SourceExpression = "SELECT s.TotalDue AS Amount, s.OrderCount AS Units, s.OrderDateKey AS OrderDay FROM dw.Fact_SalesOrder AS s"
        });
        TypedWorkspaceModelMapper.Create(cube, M.Core.MultiDimensionalModels.LoadContract(),
            new M.MetaMultiDimensionalWorkspaceBinding(), cubePath, "xml");

        var tabular = AnalyticsToTabularConverter.Convert(source);
        var tabularPath = Path.Combine(root.FullName, "Tabular");
        tabular.TabularMeasures["price"].Expression = "42";
        TypedWorkspaceModelMapper.Create(tabular, T.Core.TabularModels.LoadContract(),
            new T.MetaTabularWorkspaceBinding(), tabularPath, "xml");
        var model = await Derive($"--analytics-workspace \"{analytics}\" --multidimensional-workspace \"{cubePath}\" " +
            $"--tabular-workspace \"{tabularPath}\" --source-schema \"SalesDb={Warehouse}\"");

        var cubeImpl = Assert.Single(model.AnalyticalImplementations, a => a.Implementation.ModelName == "MetaMultiDimensional");
        var tabularImpl = Assert.Single(model.AnalyticalImplementations, a => a.Implementation.ModelName == "MetaTabular");
        var role = Assert.Single(model.DimensionUsages);
        Assert.Equal("Order date", role.RoleName);
        Assert.Equal("Calendar", role.Dimension.Rowset.Name);
        Assert.Equal("Sales", role.MeasureGroup.Rowset.Name);
        Assert.Equal("DayKey", Assert.Single(model.DimensionGranularityList).AnalyticalAttribute.Value.Name);
        Assert.Equal(2, model.CubeMeasureList.Count);
        var inspected = Run($"inspect --workspace \"{Output}\" --in {cubeImpl.Implementation.Id} --rowset Sales");
        Assert.Contains("Measure  Revenue", inspected);
        Assert.Contains("Calendar as Order date at DayKey", inspected);
        var index = new LineageIndex(model);
        var price = index.SelectItem(cubeImpl.Implementation.Id, null, cube.MdxCalculations["price"].Name);
        Assert.Contains(model.MeasureRealizations, link => link.Implementation.Value == price.Value &&
            link.Specification.Value.Name == "Unit Price" && link.AnalyticalImplementation == cubeImpl);
        var trace = index.Trace(price, LineageDirection.Sources, 3).ToArray();
        var calculation = Assert.Single(trace[0].Branches);
        Assert.Equal(LineageMethod.Calculation, index.Explain(calculation).Method);
        Assert.Equal(new[] { "Revenue", "Volume" }, calculation.Inputs.Select(i => i.Resolved!.Name).Order());
        Assert.All(calculation.Inputs, i => Assert.Same(cubeImpl.Implementation, i.Resolved!.Workspace));
        var amount = Assert.Single(trace, visit => visit.Item.Rowset == role.MeasureGroup.Rowset && visit.Item.Name == "Amount");
        var warehouse = Assert.Single(Assert.Single(amount.Branches).Inputs);
        Assert.Equal("TotalDue", warehouse.Resolved!.Name);
        Assert.Equal("s", warehouse.Occurrence!.Alias);
        Assert.DoesNotContain(model.DerivationLimitations, l => l.Derivation.Workspace == cubeImpl.Implementation);
        var changed = index.SelectItem(tabularImpl.Implementation.Id, null, "Unit Price");
        var gap = Assert.Single(Assert.Single(index.Trace(changed, LineageDirection.Sources)).Branches);
        Assert.Empty(gap.Inputs);
        Assert.Contains("does not match", Assert.Single(index.Limitations(gap.Writer)).Explanation);
        Assert.DoesNotContain(model.MeasureRealizations, link => link.Implementation.Value == changed.Value);
    }

    [Fact]
    public async Task NativeCubeKeepsDirectAndAmbiguousPartitionProjectionsSeparate()
    {
        var source = M.MetaMultiDimensionalModel.CreateEmpty();
        var database = new M.MultiDimensionalDatabase { Id = "db", Name = "Orders" };
        var cube = new M.Cube { Id = "sales", MultiDimensionalDatabase = database, Name = "Sales" };
        var group = new M.MeasureGroup { Id = "orders", Name = "Orders", Cube = cube };
        var connection = new M.MultiDimensionalDataSource
        {
            Id = "sql", Name = "Storage", ConnectionReference = "store", MultiDimensionalDatabase = database
        };
        source.MultiDimensionalDatabaseList.Add(database);
        source.CubeList.Add(cube);
        source.MultiDimensionalDataSourceList.Add(connection);
        source.MeasureGroupList.Add(group);
        source.MeasureList.Add(new()
        {
            Id = "sum", Name = "Revenue", SourceName = "Amount", MeasureGroup = group, AggregateFunction = "Sum"
        });
        source.MeasureList.Add(new()
        {
            Id = "count", Name = "Observations", SourceName = "Amount", MeasureGroup = group, AggregateFunction = "Count"
        });
        void Partition(string id, string expression) => source.PartitionList.Add(new()
        {
            Id = id, Name = id, Ordinal = (source.PartitionList.Count + 1).ToString(),
            MeasureGroup = group, MultiDimensionalDataSource = connection, SourceExpression = expression
        });
        Partition("valid", "SELECT TotalDue AS Amount FROM dw.Fact_SalesOrder");
        Partition("duplicate", "SELECT TotalDue AS Amount, OrderCount AS Amount FROM dw.Fact_SalesOrder");
        Partition("expression", "SELECT TotalDue * OrderCount AS Amount FROM dw.Fact_SalesOrder");
        Partition("wrong", "SELECT TotalDue AS Amount FROM Elsewhere.dw.Fact_SalesOrder");
        var path = Path.Combine(root.FullName, "Cube");
        TypedWorkspaceModelMapper.Create(source, M.Core.MultiDimensionalModels.LoadContract(),
            new M.MetaMultiDimensionalWorkspaceBinding(), path, "xml");

        var model = await Derive($"--multidimensional-workspace \"{path}\" --source-schema \"store={Warehouse}\"");
        var amount = Assert.Single(model.AnalyticalAttributes);
        Assert.Equal(2, model.AggregationList.Count);
        Assert.Empty(model.RowCounts);
        Assert.All(model.Aggregations, a => Assert.Same(amount.Value, Assert.Single(model.Contributors(a.ValueDerivation)).Value));
        var outputs = model.ValueDerivations.Where(d => d.Value == amount.Value).ToDictionary(d => d.Derivation.Name);
        Assert.Equal(4, outputs.Count);
        Assert.Equal("TotalDue", Assert.Single(model.Contributors(outputs["valid"])).Value.Name);
        foreach (var name in new[] { "duplicate", "expression" })
        {
            Assert.Empty(model.Contributors(outputs[name]));
            Assert.Contains(model.ValueDerivationLimitations, l => l.ValueDerivation == outputs[name]);
        }
        Assert.Empty(model.Contributors(outputs["wrong"]));
        Assert.Contains(model.DerivationLimitations, l => l.Derivation == outputs["wrong"].Derivation);
        Assert.Empty(model.SourceRowsets(outputs["wrong"].Derivation));
    }

    [Fact]
    public async Task SchemaMappingAloneIsNotADerivation()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => LineageDerivationService.DeriveAsync(
            new LineageInputs { PartitionSources = [new("store", Warehouse)] }));
        var result = CliTestRunner.RunStandardCli("meta-lineage",
            $"derive --source-schema \"store={Warehouse}\" --xml \"{Output}\"");
        Assert.NotEqual(0, result.ExitCode);
        Assert.Contains("input", result.Output, StringComparison.OrdinalIgnoreCase);
        Assert.False(Directory.Exists(Output));
    }

    [Fact]
    public async Task StandaloneTabularRetainsUnknownPartitionAndMeasureWithoutGuessingTheWarehouse()
    {
        var direct = await LineageDerivationService.DeriveAsync(new LineageInputs
        {
            Tabular = [Tabular],
            PartitionSources = [new("Unrelated", Warehouse)]
        });
        Assert.Contains(direct.Warnings, warning => warning.Contains("AW_DW_SQL"));
        Assert.All(direct.Model.WorkspaceRevisions, revision => Assert.True(Path.IsPathFullyQualified(revision.Location)));
        var model = await Derive($"--tabular-workspace \"{Tabular}\" --source-schema \"Unrelated={Warehouse}\"");
        Assert.Empty(model.AnalyticalImplementations);
        var table = Assert.Single(model.Rowsets, r => r.Name == "Sales Orders");
        var writer = Assert.Single(model.RowsetDerivations, r => r.Rowset == table).Derivation;
        Assert.Empty(model.SourceRowsets(writer));
        Assert.Contains("AW_DW_SQL", Assert.Single(model.DerivationLimitations, l => l.Derivation == writer).Explanation);
        var measure = Assert.Single(model.ValueDerivations, d => d.Value.Name == "Average Order Value");
        Assert.Empty(model.Contributors(measure));
        Assert.Contains(model.DerivationLimitations, l => l.Derivation == measure.Derivation);
    }

    [Fact]
    public async Task SpecificationAloneSeparatesConditionOperandsFromPossibleResults()
    {
        var source = SalesModel();
        var analytics = Path.Combine(root.FullName, "Analytics");
        var price = source.Measures["price"];
        var output = new A.Measure { Id = "valid", Name = "Valid price", Table = price.Table };
        var threshold = new A.Measure { Id = "threshold", Name = "Minimum volume", Table = price.Table };
        source.MeasureList.AddRange([output, threshold]);
        source.MeasureConstantList.Add(new() { Id = "constant", Measure = threshold, IntegerValue = "10" });
        var op = new A.ComparisonOperator { Id = "op" };
        source.ComparisonOperatorList.Add(op);
        source.NumericGreaterOrEqualList.Add(new() { Id = "gte", ComparisonOperator = op });
        var test = new A.MeasureComparison
        {
            Id = "test", LeftMeasure = source.Measures["volume"], RightMeasure = threshold, ComparisonOperator = op
        };
        source.MeasureComparisonList.Add(test);
        source.ConditionalMeasureList.Add(new() { Id = "condition", Measure = output, MeasureComparison = test, WhenTrue = price });
        TypedWorkspaceModelMapper.Create(source, A.Core.AnalyticsModels.LoadContract(),
            new A.MetaAnalyticsWorkspaceBinding(), analytics, "xml");
        var model = await Derive($"--analytics-workspace \"{analytics}\"");
        var selection = Assert.Single(model.ConditionalSelections);
        Assert.Equal("Unit Price", Assert.Single(model.Contributors(selection.ValueDerivation)).Value.Name);
        Assert.Equal(new[] { "Minimum volume", "Volume" }, model.SelectionConditions.Select(c => c.ValueInput.Value.Name).Order());
        Assert.Equal("Minimum volume", Assert.Single(model.GeneratedValues).ValueDerivation.Value.Name);
        Assert.Empty(model.DerivationLimitations);
    }

    [Fact]
    public async Task KeyedSumAndAverageAggregateScoresOverTheDimensionKey()
    {
        var source = SalesModel();
        var revenue = source.Measures["revenue"];
        var daily = new A.Measure { Id = "daily", Name = "Daily revenue", Table = revenue.Table };
        var total = new A.Measure { Id = "total", Name = "Total revenue", Table = revenue.Table };
        var mean = new A.Measure { Id = "mean", Name = "Mean revenue", Table = revenue.Table };
        source.MeasureList.AddRange([daily, total, mean]);
        var score = new A.KeyedMeasure
        {
            Id = "per-day", Measure = daily, SourceMeasure = revenue, Relationship = source.Relationships["ordered"]
        };
        source.KeyedMeasureList.Add(score);
        source.KeyedMeasureSumList.Add(new() { Id = "sum-days", Measure = total, KeyedMeasure = score });
        source.KeyedMeasureAverageList.Add(new() { Id = "average-days", Measure = mean, KeyedMeasure = score });
        var analytics = Path.Combine(root.FullName, "Analytics");
        TypedWorkspaceModelMapper.Create(source, A.Core.AnalyticsModels.LoadContract(),
            new A.MetaAnalyticsWorkspaceBinding(), analytics, "xml");

        var model = await Derive($"--analytics-workspace \"{analytics}\"");
        Assert.Empty(model.DerivationLimitations);
        var contribution = Assert.Single(model.Measures, m => m.Value.Name == "Daily revenue").Value;
        var day = Assert.Single(model.AnalyticalAttributes, a => a.Value.Name == "DayKey");
        Assert.Equal("Calendar", day.Rowset.Name);
        Check("Total revenue", "KeyedMeasureSum", "sum-days");
        Check("Mean revenue", "KeyedMeasureAverage", "average-days");

        void Check(string name, string entity, string id)
        {
            var output = Assert.Single(model.ValueDerivations, d => d.Value.Name == name);
            var evidence = Assert.Single(model.ValueDerivationEvidences, e => e.ValueDerivation == output).DefinitionReference;
            Assert.Equal((entity, id), (evidence.EntityName, evidence.RecordId));
            Assert.Same(contribution, Assert.Single(model.Contributors(output)).Value);
            var rows = Assert.Single(model.Aggregations, a => a.ValueDerivation == output).RowsetInput;
            Assert.Same(day.Rowset, rows.Rowset);
            var key = Assert.Single(model.GroupingKeys, k => k.ValueInput.Derivation == output.Derivation).ValueInput;
            Assert.Same(day.Value, key.Value);
            Assert.Same(rows, key.RowsetInput);
        }
    }

    [Fact]
    public async Task AdventureWorksTracesTheAverageAcrossTheTabularPartitionAndBothWarehouseWriters()
    {
        var binding = Path.Combine(Runs, "dw", "Binding");
        var model = await Derive($"--binding-workspace \"{binding}\" --analytics-workspace \"{Analytics}\" " +
            $"--tabular-workspace \"{Tabular}\" --source-schema \"AW_DW_SQL={Warehouse}\"");
        var inputs = new LineageInputs
        {
            Bindings = [binding], Analytics = Analytics, Tabular = [Tabular],
            PartitionSources = [new("AW_DW_SQL", Warehouse)]
        };
        var direct = await LineageDerivationService.DeriveAsync(inputs);
        var saved = await TypedWorkspaceModelMapper.LoadStateAsync(Output);
        foreach (var revision in model.WorkspaceRevisions)
        {
            Assert.False(Path.IsPathRooted(revision.Location));
            Assert.DoesNotContain('\\', revision.Location);
            revision.Location = Path.GetFullPath(revision.Location, Output);
        }
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(
            LineageWorkspace.Binding.Write(model, saved.Model), LineageWorkspace.Binding.Write(direct.Model, saved.Model)));
        var pair = Assert.Single(model.AnalyticalImplementations);
        Assert.Equal("MetaAnalytics", pair.Specification.ModelName);
        Assert.Equal("MetaTabular", pair.Implementation.ModelName);
        Assert.Equal(11, model.RowsetRealizationList.Count);
        Assert.Equal(72, model.AttributeRealizationList.Count);
        Assert.Equal(11, model.MeasureRealizationList.Count);
        Assert.DoesNotContain(model.DerivationLimitations, l =>
            l.Derivation.Workspace == pair.Specification || l.Derivation.Workspace == pair.Implementation);
        var measure = Assert.Single(model.MeasureRealizations, m => m.Implementation.Value.Name == "Average Order Value");
        var aggregate = Assert.Single(model.Aggregations, a => a.ValueDerivation.Value == measure.Specification.Value);
        Assert.Equal("Sales Orders", aggregate.RowsetInput.Rowset.Name);
        var function = Assert.Single(model.ValueDerivationEvidences, e => e.ValueDerivation == aggregate.ValueDerivation);
        Assert.Equal("AverageAggregateFunction", function.DefinitionReference.EntityName);
        var attribute = Assert.Single(model.Contributors(aggregate.ValueDerivation));
        var native = Assert.Single(model.AttributeRealizations, a => a.Specification.Value == attribute.Value);
        Assert.Same(pair, native.AnalyticalImplementation);
        Assert.Equal("Total Due Value", native.Implementation.Value.Name);
        var read = Assert.Single(model.ValueDerivations, d => d.Value == native.Implementation.Value);
        var partition = Assert.Single(model.DerivationEvidences, e => e.Derivation == read.Derivation).DefinitionReference;
        Assert.Equal(("TabularPartition", "SalesOrders_Partition"), (partition.EntityName, partition.RecordId));
        var total = Assert.Single(model.Contributors(read));
        Assert.Equal(("dw.Fact_SalesOrder", "TotalDue"), (total.RowsetInput!.Rowset.Name, total.Value.Name));
        Assert.Equal(2, model.ValueDerivations.Count(v => v.Value == total.Value));
        var traced = Run($"sources --workspace \"{Output}\" --in {pair.Implementation.Id} --value \"Average Order Value\" --depth 3");
        Assert.Contains("Sales Orders.Total Due Value", traced);
        Assert.Contains("dw.Fact_SalesOrder.TotalDue", traced);
        Assert.Contains("dbo.BHS_SalesOrder_SalesOrderHeader.TotalDue", traced);
    }

    private static A.MetaAnalyticsModel SalesModel()
    {
        var model = A.MetaAnalyticsModel.CreateEmpty();
        var sales = new A.AnalyticsModel { Id = "store", Name = "Store" };
        model.AnalyticsModelList.Add(sales);
        model.DataSourceList.Add(new() { Id = "db", Name = "Source", ConnectionReference = "SalesDb", AnalyticsModel = sales });
        var fact = new A.TableKind { Id = "fact" };
        var dimension = new A.TableKind { Id = "dimension" };
        model.TableKindList.AddRange([fact, dimension]);
        model.DimensionTableList.Add(new() { Id = "calendar", TableKind = dimension });
        model.FactTableList.Add(new() { Id = "receipts", TableKind = fact });
        var receipts = new A.Table { Id = "receipts", Name = "Sales", AnalyticsModel = sales, TableKind = fact };
        var dates = new A.Table { Id = "dates", Name = "Calendar", AnalyticsModel = sales, TableKind = dimension };
        model.TableList.AddRange([receipts, dates]);
        A.Attribute Field(A.Table table, string name, string ordinal) => new()
        {
            Id = name, Name = name, Table = table, Ordinal = ordinal, DataTypeId = "meta:type:Int32", SourceName = name
        };
        var day = Field(dates, "DayKey", "1");
        day.IsKey = "true";
        var orderDay = Field(receipts, "OrderDay", "1");
        var amount = Field(receipts, "Amount", "2");
        var units = Field(receipts, "Units", "3");
        model.AttributeList.AddRange([day, orderDay, amount, units]);
        var kind = new A.RelationshipKind { Id = "regular" };
        var cardinality = new A.RelationshipCardinality { Id = "many" };
        model.RelationshipKindList.Add(kind);
        model.RegularRelationshipList.Add(new() { Id = "regular", RelationshipKind = kind });
        model.RelationshipCardinalityList.Add(cardinality);
        model.ManyToOneCardinalityList.Add(new() { Id = "many", RelationshipCardinality = cardinality });
        model.RelationshipList.Add(new()
        {
            Id = "ordered", FromTable = receipts, FromAttribute = orderDay, ToTable = dates, ToAttribute = day,
            GranularityAttribute = day, RelationshipKind = kind, RelationshipCardinality = cardinality
        });
        var sum = new A.AggregateFunction { Id = "sum" };
        model.AggregateFunctionList.Add(sum);
        model.SumAggregateFunctionList.Add(new() { Id = "sum", AggregateFunction = sum });
        var revenue = new A.Measure { Id = "revenue", Name = "Revenue", SourceAttribute = amount, AggregateFunction = sum, Table = receipts };
        var volume = new A.Measure { Id = "volume", Name = "Volume", SourceAttribute = units, AggregateFunction = sum, Table = receipts };
        var price = new A.Measure { Id = "price", Name = "Unit Price", Table = receipts };
        model.MeasureList.AddRange([revenue, volume, price]);
        model.RatioMeasureList.Add(new() { Id = "ratio", Measure = price, NumeratorMeasure = revenue, DenominatorMeasure = volume });
        return model;
    }

    private async Task<MetaLineageModel> Derive(string args)
    {
        Run($"derive {args} --xml \"{Output}\"");
        return await LineageWorkspace.LoadAsync(Output);
    }

    private static string Run(string args)
    {
        var result = CliTestRunner.RunStandardCli("meta-lineage", args);
        Assert.True(result.ExitCode == 0, result.Output);
        return result.Output;
    }

    public void Dispose() => root.Delete(recursive: true);
}
