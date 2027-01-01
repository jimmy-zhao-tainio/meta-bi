using Meta.Integration;
using Meta.Operations.Domain;
using MetaBi.Tests.Common;

namespace MetaAnalytics.Tests;

public sealed class ScriptCliTests : IDisposable
{
    private const string Sales = """
        model Sales
        stored {
            source sales(amount: Decimal, cost: Decimal)
            revenue = sum(sales.amount)
            cost = sum(sales.cost)
            profit = revenue - cost
            margin = profit / revenue
        }
        """;

    private readonly DirectoryInfo root = Directory.CreateTempSubdirectory("meta-analytics-script-");

    public void Dispose() => root.Delete(recursive: true);

    [Theory]
    [InlineData("from script-file", "--path")]
    [InlineData("from script-code", "--code")]
    [InlineData("to script-path", "--out")]
    [InlineData("to script-code", null)]
    public void Help_ShowsScriptCommandsAndOptions(string command, string? option)
    {
        var help = Run($"{command} --help");
        Assert.Contains($"meta-analytics {command}", help);
        Assert.Contains("--workspace <path>", help);
        if (option is not null)
            Assert.Contains(option, help);
    }

    [Fact]
    public void FromScriptFile_SavesMeasuresAndExportsOnlyScriptTextToConsoleAndFile()
    {
        var input = Path.Combine(root.FullName, "sales.mas");
        var workspace = Path.Combine(root.FullName, "xml");
        var output = Path.Combine(root.FullName, "export.mas");
        File.WriteAllText(input, Sales);

        Run($"from script-file --path \"{input}\" --output-xml \"{workspace}\"");
        AssertSales(Load(workspace));

        var text = Run($"to script-code --workspace \"{workspace}\"");
        var lines = text.ReplaceLineEndings("\n").Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal("model Sales", lines[0]);
        Assert.Equal("stored {", lines[1]);
        Assert.Equal("    source sales(amount: Decimal, cost: Decimal)", lines[2]);
        Assert.Equal("}", lines[^1]);
        var declarations = Sales.ReplaceLineEndings("\n").Split('\n')[3..^1];
        Assert.Equal(declarations.Order(StringComparer.Ordinal), lines[3..^1].Order(StringComparer.Ordinal));
        Run($"to script-path --out \"{output}\" --workspace \"{workspace}\"");
        Assert.Equal(text, File.ReadAllText(output));
    }

    [Fact]
    public void EmittedScriptCode_RecreatesSalesInCSharp()
    {
        var xml = Path.Combine(root.FullName, "xml");
        var csharp = Path.Combine(root.FullName, "csharp");
        Run($"from script-code --code \"{Sales}\" --output-xml \"{xml}\"");
        var text = Run($"to script-code --workspace \"{xml}\"");

        Run($"from script-code --code \"{text}\" --output-csharp \"{csharp}\"");

        AssertSales(Load(csharp));
        Assert.Equal(text, Run($"to script-code --workspace \"{csharp}\""));
    }

    [Fact]
    public async Task MarketExample_PreservesTheSavedMeasureGraphAcrossFileAndWorkspaceSurfaces()
    {
        var path = Path.Combine(CliTestRunner.FindRepositoryRoot(), "MetaAnalytics", "Script", "Examples", "Market.mas");
        var xml = Path.Combine(root.FullName, "xml");
        var csharp = Path.Combine(root.FullName, "csharp");
        var output = Path.Combine(root.FullName, "market.mas");
        Run($"from script-file --path \"{path}\" --output-xml \"{xml}\"");
        Run($"to script-path --out \"{output}\" --workspace \"{xml}\"");
        Run($"from script-file --path \"{output}\" --output-csharp \"{csharp}\"");

        var model = Load(csharp);
        Assert.Equal("sales", Assert.Single(model.ConditionalMeasureList).Measure.Table.Name);
        Assert.Equal("budget", Assert.Single(model.RatioMeasureList).DenominatorMeasure.Table.Name);
        Assert.Equal("true", Assert.Single(model.AttributeList, a => a.Name == "amount").IsNullable);
        Assert.Equal(2, model.TreatMissingOperandsAsZeroList.Count);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(
            await TypedWorkspaceModelMapper.LoadStateAsync(xml),
            await TypedWorkspaceModelMapper.LoadStateAsync(csharp)));
    }

    [Fact]
    public async Task Calendar_SecondAuthorReusesTheMonthlyWindowForLastDayAndLastPresentObservation()
    {
        var path = Path.Combine(CliTestRunner.FindRepositoryRoot(), "MetaAnalytics", "Script", "Examples", "Calendar.mas");
        var xml = Path.Combine(root.FullName, "xml");
        var csharp = Path.Combine(root.FullName, "csharp");
        var output = Path.Combine(root.FullName, "calendar.mas");
        Run($"from script-file --path \"{path}\" --output-xml \"{xml}\"");
        const string amendment = """
            model Retail
            stored {
                closing = last(sales[toDate(fiscal.Month)])
                lastSale = last(known(sales[toDate(fiscal.Month)]))
            }
            """;
        Run($"from script-code --code \"{amendment}\" --workspace \"{xml}\"");
        Run($"to script-path --out \"{output}\" --workspace \"{xml}\"");
        Run($"from script-file --path \"{output}\" --output-csharp \"{csharp}\"");

        var model = Load(csharp);
        var sales = Assert.Single(model.MeasureList, m => m.Name == "sales");
        var day = Assert.Single(model.RelationshipList);
        var measures = model.CalendarMeasureList.ToDictionary(m => m.Measure.Name);
        Assert.Equal(6, measures.Count);
        Assert.All(measures.Values, m =>
        {
            Assert.Same(sales, m.SourceMeasure);
            Assert.Same(day, m.Relationship);
            Assert.Same(day.ToAttribute, m.CalendarWindow.DayLevel.Attribute);
        });
        Assert.Equal(4, model.CalendarWindowList.Count);
        var month = Assert.Single(model.CalendarToDateList, w => w.PeriodLevel.Attribute.Name == "Month");
        foreach (var name in new[] { "mtd", "closing", "lastSale" })
            Assert.Same(month.CalendarWindow, measures[name].CalendarWindow);
        Assert.Same(Assert.Single(model.CalendarTotalList).CalendarResult, measures["mtd"].CalendarResult);
        Assert.Same(Assert.Single(model.LastCalendarDayList).CalendarResult, measures["closing"].CalendarResult);
        Assert.Same(Assert.Single(model.LastPresentCalendarObservationList).CalendarResult, measures["lastSale"].CalendarResult);
        Assert.NotSame(measures["closing"].CalendarResult, measures["lastSale"].CalendarResult);
        var quarter = Assert.Single(model.CalendarToDateList, w => w.PeriodLevel.Attribute.Name == "Quarter");
        Assert.Same(quarter.CalendarWindow, measures["qtd"].CalendarWindow);
        var trailing = Assert.Single(model.CalendarTrailingWindowList);
        Assert.Equal("7", trailing.DayCount);
        Assert.Same(trailing.CalendarWindow, measures["rolling"].CalendarWindow);
        var period = Assert.Single(model.CalendarPeriodList);
        Assert.Equal("-1", period.Offset);
        Assert.Same(month.PeriodLevel, period.PeriodLevel);
        Assert.Same(period.CalendarWindow, measures["previous"].CalendarWindow);
        Assert.Same(measures["previous"].Measure, Assert.Single(model.MeasureArithmeticList).RightMeasure);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(
            await TypedWorkspaceModelMapper.LoadStateAsync(xml),
            await TypedWorkspaceModelMapper.LoadStateAsync(csharp)));
    }

    [Fact]
    public async Task Reach_SharesOnePhysicalDistinctCountAcrossThePeriodAndTheMonthlyMeasures()
    {
        var path = Path.Combine(CliTestRunner.FindRepositoryRoot(), "MetaAnalytics", "Script", "Examples", "Reach.mas");
        var xml = Path.Combine(root.FullName, "xml");
        var csharp = Path.Combine(root.FullName, "csharp");
        var text = Path.Combine(root.FullName, "reach.mas");
        Run($"from script-file --path \"{path}\" --output-xml \"{xml}\"");
        Run($"to script-path --out \"{text}\" --workspace \"{xml}\"");
        Run($"from script-file --path \"{text}\" --output-csharp \"{csharp}\"");

        var model = Load(csharp);
        var customers = Assert.Single(model.MeasureArithmeticList);
        var monthly = Assert.Single(model.KeyedMeasureList);
        Assert.Equal("customers", customers.Measure.Name);
        Assert.Equal("CustomerKey", monthly.SourceMeasure.SourceAttribute!.Name);
        Assert.Same(Assert.Single(model.DistinctCountAggregateFunctionList).AggregateFunction, monthly.SourceMeasure.AggregateFunction);
        Assert.Same(customers.LeftMeasure, monthly.SourceMeasure);
        Assert.Equal("MonthKey", monthly.Relationship.ToAttribute.Name);
        Assert.Same(monthly, Assert.Single(model.KeyedMeasureSumList).KeyedMeasure);
        Assert.Same(monthly, Assert.Single(model.KeyedMeasureAverageList).KeyedMeasure);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(
            await TypedWorkspaceModelMapper.LoadStateAsync(xml),
            await TypedWorkspaceModelMapper.LoadStateAsync(csharp)));
    }

    [Fact]
    public async Task Peers_SupportsSeparateAuthorsAndRebuildsTheSavedRelationships()
    {
        var path = Path.Combine(CliTestRunner.FindRepositoryRoot(), "MetaAnalytics", "Script", "Examples", "Peers.mas");
        var xml = Path.Combine(root.FullName, "xml");
        var csharp = Path.Combine(root.FullName, "csharp");
        var output = Path.Combine(root.FullName, "peers.mas");
        Run($"from script-file --path \"{path}\" --output-xml \"{xml}\"");
        const string amendment = """
            model Peers
            stored {
                gap = score - market
                relative = score / market
            }
            """;
        Run($"from script-code --code \"{amendment}\" --workspace \"{xml}\"");
        Run($"to script-path --out \"{output}\" --workspace \"{xml}\"");
        Assert.Contains("leader = if standing <= 1 then 1 else missing", File.ReadAllText(output));
        Run($"from script-file --path \"{output}\" --output-csharp \"{csharp}\"");

        var model = Load(csharp);
        var score = Assert.Single(model.KeyedMeasureList);
        var market = Assert.Single(model.KeyedMeasureAverageList);
        Assert.Same(Assert.Single(model.RelationshipList), score.Relationship);
        Assert.Same(score, market.KeyedMeasure);
        var standing = Assert.Single(model.KeyedMeasureRankList);
        Assert.Same(score, standing.KeyedMeasure);
        var leader = Assert.Single(model.ConditionalMeasureList);
        Assert.Equal("leader", leader.Measure.Name);
        Assert.Same(standing.Measure, leader.MeasureComparison!.LeftMeasure);
        Assert.Same(Assert.Single(model.NumericLessOrEqualList).ComparisonOperator, leader.MeasureComparison.ComparisonOperator);
        Assert.Null(leader.WhenFalse);
        Assert.Null(leader.WhenMissing);
        var gap = Assert.Single(model.MeasureArithmeticList);
        var relative = Assert.Single(model.RatioMeasureList);
        Assert.Same(score.Measure, gap.LeftMeasure);
        Assert.Same(market.Measure, gap.RightMeasure);
        Assert.Same(score.Measure, relative.NumeratorMeasure);
        Assert.Same(market.Measure, relative.DenominatorMeasure);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(
            await TypedWorkspaceModelMapper.LoadStateAsync(xml),
            await TypedWorkspaceModelMapper.LoadStateAsync(csharp)));
    }

    [Fact]
    public void FromScriptCode_AddsToExistingModuleUsingPersistedMeasures()
    {
        var workspace = Path.Combine(root.FullName, "xml");
        Run($"from script-code --code \"{Sales}\" --output-xml \"{workspace}\"");
        Run($"from script-code --code \"model Sales\nstored {{\namountPlus = profit + cost\n}}\" --workspace \"{workspace}\"");

        var model = Load(workspace);
        var added = Assert.Single(model.MeasureList, row => row.Name == "amountPlus");
        Assert.Equal(5, model.MeasureList.Count);
        Assert.Same(Assert.Single(model.AnalyticsModelList), added.Table.AnalyticsModel);
        var addition = Assert.Single(model.MeasureArithmeticList, row => row.Measure == added);
        Assert.Same(Assert.Single(model.AdditionList).ArithmeticOperation, addition.ArithmeticOperation);
        Assert.Same(Assert.Single(model.MeasureList, row => row.Name == "profit"), addition.LeftMeasure);
        Assert.Same(Assert.Single(model.MeasureList, row => row.Name == "cost"), addition.RightMeasure);
        Assert.Contains(model.PropagateMissingOperandsList, row => row.MissingOperandPolicy == addition.MissingOperandPolicy);
    }

    [Theory]
    [InlineData("broken = pending + unknownMeasure", "unknownMeasure")]
    [InlineData("first = second - pending\nsecond = first + pending", "cycle")]
    public async Task InvalidInput_DoesNotPersistEarlierDeclarations(string invalid, string diagnostic)
    {
        var workspace = Path.Combine(root.FullName, "xml");
        Run($"from script-code --code \"{Sales}\" --output-xml \"{workspace}\"");
        var original = await TypedWorkspaceModelMapper.LoadStateAsync(workspace);
        var code = $"model Sales\nstored {{\npending = sum(sales.amount)\n{invalid}\n}}";

        var result = CliTestRunner.RunStandardCli("meta-analytics",
            $"from script-code --code \"{code}\" --workspace \"{workspace}\"");

        Assert.Equal(4, result.ExitCode);
        Assert.Contains(diagnostic, result.Output, StringComparison.OrdinalIgnoreCase);
        var reloaded = await TypedWorkspaceModelMapper.LoadStateAsync(workspace);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(original, reloaded));

        var fresh = Path.Combine(root.FullName, "fresh");
        var initial = $"model Sales\nstored {{\nsource sales(amount: Decimal)\npending = sum(sales.amount)\n{invalid}\n}}";
        var create = CliTestRunner.RunStandardCli("meta-analytics",
            $"from script-code --code \"{initial}\" --output-xml \"{fresh}\"");
        Assert.Equal(4, create.ExitCode);
        Assert.Contains(diagnostic, create.Output, StringComparison.OrdinalIgnoreCase);
        if (Directory.Exists(fresh))
            Assert.Empty(Directory.EnumerateFiles(fresh, "*", SearchOption.AllDirectories));
    }

    private static void AssertSales(MetaAnalyticsModel model)
    {
        var owner = Assert.Single(model.AnalyticsModelList);
        Assert.Equal("Sales", owner.Name);
        var table = Assert.Single(model.TableList);
        Assert.Same(owner, table.AnalyticsModel);
        Assert.Equal("sales", table.Name);
        Assert.All(model.MeasureList, row => Assert.Same(table, row.Table));
        Assert.Equal(4, model.MeasureList.Count);
        var revenue = Assert.Single(model.MeasureList, row => row.Name == "revenue");
        var cost = Assert.Single(model.MeasureList, row => row.Name == "cost");
        var profit = Assert.Single(model.MeasureList, row => row.Name == "profit");
        var margin = Assert.Single(model.MeasureList, row => row.Name == "margin");
        AssertSum(revenue, "amount");
        AssertSum(cost, "cost");

        var subtraction = Assert.Single(model.MeasureArithmeticList);
        Assert.Same(profit, subtraction.Measure);
        Assert.Same(revenue, subtraction.LeftMeasure);
        Assert.Same(cost, subtraction.RightMeasure);
        Assert.Null(profit.AggregateFunction);
        Assert.Null(profit.SourceAttribute);
        Assert.Same(Assert.Single(model.SubtractionList).ArithmeticOperation, subtraction.ArithmeticOperation);
        Assert.Same(Assert.Single(model.PropagateMissingOperandsList).MissingOperandPolicy, subtraction.MissingOperandPolicy);

        var ratio = Assert.Single(model.RatioMeasureList);
        Assert.Same(margin, ratio.Measure);
        Assert.Same(profit, ratio.NumeratorMeasure);
        Assert.Same(revenue, ratio.DenominatorMeasure);
        Assert.Null(margin.AggregateFunction);
        Assert.Null(margin.SourceAttribute);

        void AssertSum(Measure measure, string name)
        {
            var attribute = Assert.Single(model.AttributeList, row => row.Name == name);
            Assert.Same(table, attribute.Table);
            Assert.Equal("meta:type:Decimal", attribute.DataTypeId);
            Assert.Same(attribute, measure.SourceAttribute);
            Assert.Contains(model.SumAggregateFunctionList, row => row.AggregateFunction == measure.AggregateFunction);
        }
    }

    private static MetaAnalyticsModel Load(string path) =>
        TypedWorkspaceModelMapper.Load<MetaAnalyticsModel>(path, new MetaAnalyticsWorkspaceBinding(), searchUpward: false);

    private static string Run(string arguments)
    {
        var result = CliTestRunner.RunStandardCli("meta-analytics", arguments);
        Assert.True(result.ExitCode == 0, result.Output);
        return result.Output;
    }
}
