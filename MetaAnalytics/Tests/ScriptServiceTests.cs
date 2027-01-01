using Meta.Operations.Domain;
using MetaAnalytics.Script;
using MetaAnalytics.Core;

namespace MetaAnalytics.Tests;

public sealed class ScriptServiceTests
{
    private readonly AnalyticsScriptService script = new();

    [Fact]
    public void TypedSourcesAndCalculatedOperands_RoundTripTheEntireAuthoredGraph()
    {
        const string input = """"
            model `Öresund`
            stored {
                source sales(
                    key id: Int64, `unit "price"`: Decimal?, units: Int32)
                source budget(target: Decimal)

                -- Forward references and a hidden expression inside a conditional.
                attainment on sales = if target > 0 then (revenue - cost * units) / target else missing
                units = sum(sales.units)
                target = sum(budget.target)
                revenue = sum(known(sales.`unit "price"`))
                hidden cost on sales = -2
                `missing` on sales = if target != cost then target else cost
            }
            """";
        var first = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(first, input);

        var condition = Assert.Single(first.ConditionalMeasureList, c => c.Measure.Name == "attainment");
        Assert.Null(condition.WhenFalse);
        Assert.NotNull(condition.MeasureComparison);
        Assert.Equal("target", condition.MeasureComparison.LeftMeasure.Name);
        Assert.Equal("0", Assert.Single(first.MeasureConstantList, c => c.Measure == condition.MeasureComparison.RightMeasure).IntegerValue);
        Assert.Equal("true", condition.WhenTrue.IsHidden);
        var ratio = Assert.Single(first.RatioMeasureList);
        Assert.Same(ratio.Measure, condition.WhenTrue);
        Assert.Equal("target", ratio.DenominatorMeasure.Name);
        var subtraction = Assert.Single(first.MeasureArithmeticList, a => a.Measure == ratio.NumeratorMeasure);
        Assert.Equal("revenue", subtraction.LeftMeasure.Name);
        var multiply = Assert.Single(first.MeasureArithmeticList, a => a.Measure == subtraction.RightMeasure);
        Assert.Same(Assert.Single(first.MultiplicationList).ArithmeticOperation, multiply.ArithmeticOperation);
        Assert.Equal("cost", multiply.LeftMeasure.Name);
        Assert.Equal("units", multiply.RightMeasure.Name);
        Assert.Equal("true", Assert.Single(first.AttributeList, a => a.Name == "id").IsKey);
        Assert.Equal("true", Assert.Single(first.AttributeList, a => a.Name == "unit \"price\"").IsNullable);

        var text = script.ExportCode(first);
        Assert.Contains("hidden cost on sales = -2", text);
        Assert.Contains("attainment on sales = if target > 0 then (revenue - cost * units) / target else missing", text);
        var second = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(second, text);
        Assert.Equal(text, script.ExportCode(second));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(State(first), State(second)));
    }

    [Theory]
    [InlineData("a - (b - a)")]
    [InlineData("a * (b / a)")]
    [InlineData("(if a > b then b else a) + 1")]
    [InlineData("if a + 1 >= b * 3 then a / (b + 1) else -2")]
    [InlineData("sum(facts.x) + count(facts.y)")]
    public void Export_PreservesTheOperandTree(string formula)
    {
        var first = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(first, $$"""
            model Formulas
            stored {
                source facts(x: Int64, y: Int64)
                a = sum(facts.x)
                b = sum(facts.y)
                result = {{formula}}
            }
            """);
        var text = script.ExportCode(first);
        Assert.Contains($"result = {formula}", text);
        Assert.DoesNotContain("hidden ", text);
        var second = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(second, text);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(State(first), State(second)));
    }

    [Theory]
    [InlineData("other", "")]
    [InlineData("facts", "again = base * `answer (1)`")]
    public void Export_LeavesSharedOrDifferentlyHomedOperandsExplicit(string home, string use)
    {
        var first = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(first, $$"""
            model Independent
            stored {
                source facts(x: Int64)
                source other(y: Int64)
                base = sum(facts.x)
                hidden `answer (1)` on {{home}} = 1
                answer on facts = base + `answer (1)`
                {{use}}
            }
            """);
        var text = script.ExportCode(first);
        Assert.Contains($"hidden `answer (1)` on {home} = 1", text);
        Assert.Contains("answer on facts = base + `answer (1)`", text);
        var second = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(second, text);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(State(first), State(second)));
    }

    [Fact]
    public void Export_KeepsAnAuthoredHiddenFormulaAvailableByName()
    {
        var first = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(first, """
            model Retail
            stored {
                source lines(amount: Decimal)
                hidden adjusted = sum(lines.amount) - 1
                result = adjusted * 2
            }
            """);
        var text = script.ExportCode(first);
        Assert.Contains("hidden adjusted = sum(lines.amount) - 1", text);
        Assert.Contains("result = adjusted * 2", text);
        var second = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(second, text);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(State(first), State(second)));
    }

    [Fact]
    public void Commerce_BindsExistingIdentitiesWithoutChangingTheirMetadata()
    {
        var model = TestModels.LoadSampleCommerce();
        var original = State(model);
        script.ImportCode(model, """
            model `Commerce Analytics`
            stored {
                `Unit price` = measure("measure:sales-amount") / Quantity
            }
            """);
        var ratio = Assert.Single(model.RatioMeasureList);
        Assert.Same(model.MeasureList.Single(m => m.Id == "measure:sales-amount"), ratio.NumeratorMeasure);
        Assert.Same(model.MeasureList.Single(m => m.Id == "measure:quantity"), ratio.DenominatorMeasure);
        Assert.Contains("`Unit price` = `Sales Amount` / Quantity", script.ExportCode(model));
        model.RatioMeasureList.Remove(ratio);
        model.MeasureList.Remove(ratio.Measure);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(original, State(model)));
    }

    [Theory]
    [InlineData("bad = sum(Sales.Quanity)", "Unknown column")]
    [InlineData("bad = 12 + nowhere", "Unknown measure")]
    [InlineData("bad on Product = 1", "fact")]
    [InlineData("bad on Sales = 2147483648", "32-bit")]
    [InlineData("bad on Sales = -2147483649", "32-bit")]
    [InlineData("bad = Quantity + `pending (1)`", "Unknown measure")]
    [InlineData("bad = sum(Other.amount)", "Unknown source")]
    [InlineData("bad = if Quantity then Quantity else missing", "comparison")]
    public void InvalidAmendment_IsLocatedAndDoesNotMutateTheInput(string line, string diagnostic)
    {
        var model = TestModels.LoadSampleCommerce();
        var before = State(model);
        var ex = Assert.Throws<InvalidOperationException>(() => script.ImportCode(model,
            $"model `Commerce Analytics`\nstored {{\npending = Quantity + sum(Sales.Quantity)\n{line}\n}}"));
        Assert.Contains("line 4, column", ex.Message);
        Assert.Contains(diagnostic, ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(before, State(model)));
    }

    [Fact]
    public void Count_ExplicitlyReturnsZeroForAnEmptyFamily()
    {
        var first = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(first, """
            model Sales
            stored {
                source lines(key id: Int64, customer: Int64)
                tickets = count(lines.id)
                buyers = count(distinct(lines.customer))
            }
            """);
        Assert.Equal(2, first.MeasureArithmeticList.Count);
        foreach (var a in first.MeasureArithmeticList)
        {
            Assert.Contains(first.AdditionList, x => x.ArithmeticOperation == a.ArithmeticOperation);
            Assert.Contains(first.TreatMissingOperandsAsZeroList, x => x.MissingOperandPolicy == a.MissingOperandPolicy);
            Assert.Equal("true", a.LeftMeasure.IsHidden);
            Assert.Equal("true", a.RightMeasure.IsHidden);
            Assert.Equal("0", first.MeasureConstantList.Single(x => x.Measure == a.RightMeasure).IntegerValue);
            var aggregate = a.Measure.Name == "tickets"
                ? Assert.Single(first.CountAggregateFunctionList).AggregateFunction
                : Assert.Single(first.DistinctCountAggregateFunctionList).AggregateFunction;
            Assert.Same(aggregate, a.LeftMeasure.AggregateFunction);
        }
        var text = script.ExportCode(first);
        Assert.Contains("tickets = count(lines.id)", text);
        Assert.Contains("buyers = count(distinct(lines.customer))", text);
        var second = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(second, text);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(State(first), State(second)));
    }

    [Fact]
    public void Export_RejectsChangesThatWouldRebindAnAggregate()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(model, "model Sales\nstored {\nsource facts(value: Decimal)\ns = sum(facts.value)\n}");
        var m = Assert.Single(model.MeasureList);
        m.SourceAttribute!.SourceName = "physical_amount";
        Assert.Contains("physical_amount", Assert.Throws<InvalidOperationException>(() => script.ExportCode(model)).Message);
        m.SourceAttribute.SourceName = null;
        m.DataTypeId = "meta:type:Int32";
        Assert.Contains("Int32", Assert.Throws<InvalidOperationException>(() => script.ExportCode(model)).Message);
        m.DataTypeId = null;
        m.SourceAttribute.DataTypeId = "meta:type:String";
        Assert.Contains("numeric", Assert.Throws<InvalidOperationException>(() => script.ExportCode(model)).Message);
    }

    [Fact]
    public void ExportFile_RequiresANewScriptFileAndPreservesExistingInput()
    {
        var model = TestModels.LoadSampleCommerce();
        var root = Directory.CreateTempSubdirectory("meta-analytics-script-");
        try
        {
            var file = Path.Combine(root.FullName, "commerce.mas");
            File.WriteAllText(file, "-- keep me\n");
            Assert.Throws<IOException>(() => script.ExportFile(model, file));
            Assert.Equal("-- keep me\n", File.ReadAllText(file));
            Assert.Throws<ArgumentException>(() => script.ExportFile(model, file + ".txt"));
            Assert.Single(root.GetFiles());
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }

    [Fact]
    public void CountKnownKeepsItsNullableSourceAndZeroOnEmpty()
    {
        var first = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(first, "model Events\nstored {\nsource readings(v: Int64?)\nn = count(known(readings.v))\n}");
        var count = Assert.Single(first.MeasureArithmeticList);
        Assert.Equal("v", count.LeftMeasure.SourceAttribute!.Name);
        Assert.Equal("true", count.LeftMeasure.SourceAttribute.IsNullable);
        Assert.Same(count.LeftMeasure.AggregateFunction, Assert.Single(first.CountAggregateFunctionList).AggregateFunction);
        Assert.Same(count.MissingOperandPolicy, Assert.Single(first.TreatMissingOperandsAsZeroList).MissingOperandPolicy);
        var code = script.ExportCode(first);
        Assert.Contains("count(known(readings.v))", code);
        var second = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(second, code);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(State(first), State(second)));
        Assert.Throws<InvalidOperationException>(() => script.ImportCode(MetaAnalyticsModel.CreateEmpty(),
            "model Events\nstored {\nsource readings(v: Int64?)\nn = count(readings.v)\n}"));
    }

    [Fact]
    public void MissingValues_RequireAnExplicitChoiceAndSurviveExport()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        const string schema = "model Sales\nstored {\nsource facts(value: Decimal?)\n";
        var error = Assert.Throws<InvalidOperationException>(() => script.ImportCode(model, schema + "s = sum(facts.value)\n}"));
        Assert.Contains("known", error.Message);
        Assert.Empty(model.AnalyticsModelList);
        script.ImportCode(model, schema + "s = sum(known(facts.value))\na = s + s\n}");
        Assert.Contains("sum(known(facts.value))", script.ExportCode(model));
        var policy = Assert.Single(model.PropagateMissingOperandsList);
        model.PropagateMissingOperandsList.Clear();
        model.TreatMissingOperandsAsZeroList.Add(new TreatMissingOperandsAsZero
            { Id = "zero", MissingOperandPolicy = policy.MissingOperandPolicy });
        Assert.Contains("missing", Assert.Throws<InvalidOperationException>(() => script.ExportCode(model)).Message);
    }

    private static InMemoryWorkspace State(MetaAnalyticsModel model) =>
        new MetaAnalyticsWorkspaceBinding().Write(model, AnalyticsModels.LoadContract());
}
