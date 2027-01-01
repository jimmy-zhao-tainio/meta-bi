using Meta.Integration;
using Meta.Operations.Domain;
using MetaAnalytics;
using MetaAnalytics.Core;
using MetaAnalytics.Script;
using MetaConvert.AnalyticsToTabular;
using MetaTabular.Core;
using MetaBi.Tests.Common;
using MetaWeave.Core;
using MetaWeaveScript.Execution;

namespace MetaTabular.Tests;

public sealed class AnalyticsToTabularConverterTests
{
    [Fact]
    public void TabularBindingAndEditableDaxHaveSeparateResponsibilities()
    {
        var source = CloneSample();
        var ratio = AddRatio(source);
        ratio.NumeratorMeasure.Name = "Årets ] belopp";
        var binding = new MetaWeaveScriptExecutionService().ExecuteDirection(
            LoadSanctionedDirection(), ToState(source), ToState(MetaTabularModel.CreateEmpty()));
        Assert.True(binding.IsSuccess, FormatIssues(binding));
        var metadata = new MetaTabularWorkspaceBinding().Read(binding.OutputWorkspace!);
        Assert.Equal("Unit Price", metadata.TabularMeasures[ratio.Measure.Id].Name);
        Assert.All(metadata.TabularMeasureList, m => Assert.Null(m.Expression));

        var builder = new MeasureDax(source);
        var graph = builder.Expression(ratio.Measure);
        var field = Assert.Single(graph.FieldReferenceList, f => f.Name == "Årets ] belopp");
        const string expected = "DIVIDE([Årets ]] belopp], [Quantity])";
        Assert.Equal(expected, MetaAnalyticsDax.DaxSyntax.Write(graph));
        Assert.Equal(expected, AnalyticsToTabularConverter.Convert(source).TabularMeasures[ratio.Measure.Id].Expression);

        field.Name = "Net";
        Assert.Equal("DIVIDE([Net], [Quantity])", MetaAnalyticsDax.DaxSyntax.Write(graph));
        Assert.Equal(expected, MetaAnalyticsDax.DaxSyntax.Write(builder.Expression(ratio.Measure)));
    }

    [Fact]
    public void SelectedRolesRankAndReadSeparateMeasuresWithMissingScoresLast()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        var script = new AnalyticsScriptService();
        script.ImportApplication(model, """
            model Work
            stored {
                domain Zones(key Code: Int32)
                role zone: Zones
                source jobs(key id: Int64, zoneId: Zones, units: Int64, cost: Int64) by zone = zoneId
                volume = sum(jobs.units)
                expense = sum(jobs.cost)
            }
            """, """
            model Work
            input volume: Number
            role area: Zones
            admitted = top 2 area by volume with ties
            typicalCost = mean(expense by area in admitted)
            """);
        var target = AnalyticsToTabularConverter.Convert(model);
        var expression = Assert.Single(target.TabularMeasureList, m => m.Name == "typicalCost").Expression;
        Assert.Contains("ALLSELECTED('Zones'[Code])", expression);
        Assert.Contains("\"__ByValue\", [expense]", expression);
        Assert.Contains("\"__ByScore\", [volume]", expression);
        Assert.Contains("AVERAGEX(TOPN(2, __ByRows, IF(ISBLANK([__ByScore]), 1, 0), ASC, [__ByScore], DESC)", expression);
    }

    [Fact]
    public void Changes_SeparatesChangeInMarginFromRatioOfChangesInDax()
    {
        var source = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportFile(source, Path.Combine(CliTestRunner.FindRepositoryRoot(),
            "MetaAnalytics", "Script", "Examples", "Closed", "Changes.mas"));
        var measures = AnalyticsToTabularConverter.Convert(source).TabularMeasureList;
        string Dax(string name) => Assert.IsType<string>(Assert.Single(measures, m => m.Name == name).Expression);

        var margin = Assert.Single(measures, m => m.Expression == "DIVIDE([profit], [revenue])");
        Assert.Equal("true", margin.IsHidden);
        CheckChange("marginChange", margin.Name, "marginChange (1)");
        Assert.Equal("DIVIDE([incrementalMargin (1)], [incrementalMargin (3)])", Dax("incrementalMargin"));
        CheckChange("incrementalMargin (1)", "profit", "incrementalMargin (2)");
        CheckChange("incrementalMargin (3)", "revenue", "incrementalMargin (4)");

        void CheckChange(string name, string operand, string prior)
        {
            Assert.StartsWith($"VAR __Left = [{operand}] VAR __Right = [{prior}]", Dax(name));
            Assert.EndsWith("__Left - __Right)", Dax(name));
            Assert.Contains("TOPN((ABS(-1) + 1), FILTER(__PeriodKeys, 'Dates'[Month] <= __CurrentPeriod)", Dax(prior));
            Assert.Contains($"CALCULATE([{operand}], REMOVEFILTERS('Dates'), TREATAS(", Dax(prior));
        }
    }

    [Fact]
    public void KeyedSum_PreviousContractIsRejectedWithoutChangingTheWorkspace()
    {
        var source = ToState(CloneSample());
        AnalyticsToTabularConverter.Convert(source);
        Assert.Equal(1, source.Model.Entities.RemoveAll(e => e.Name == nameof(KeyedMeasureSum)));
        var before = source.Clone();
        var error = Assert.Throws<InvalidOperationException>(() => AnalyticsToTabularConverter.Convert(source));
        Assert.Contains("current MetaAnalytics model contract", error.Message);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(before, source));
    }

    [Fact]
    public void SanctionedWeave_ProjectsExplicitFilterPathAndMatchingKeyGuaranteeIndependently()
    {
        var source = CloneSample();
        var relationship = source.Relationships["relationship:sales:order-date"];
        var path = new ExplicitFilterPath { Id = "authored-path" };
        source.ExplicitFilterPaths.Add(path);
        relationship.ExplicitFilterPath = path;
        relationship.ReferentialIntegrityGuarantee = source.ReferentialIntegrityGuarantees["guaranteed"];

        var target = AnalyticsToTabularConverter.Convert(source).TabularRelationships[relationship.Id];
        Assert.Equal(relationship.Id, target.Name);
        Assert.Equal("false", target.IsActive);
        Assert.Equal("true", target.IsRequired);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SanctionedWeave_ReusesAKeyedMeasureForSumAverageAndRank(bool distinctCustomers)
    {
        var source = CloneSample();
        var input = source.Measures["measure:sales-amount"];
        if (distinctCustomers)
        {
            input.Name = "Distinct Customers";
            input.SourceAttribute = source.Attributes["table:sales:attribute:CustomerKey"];
            input.SourceAttribute.IsNullable = "false";
            input.DataTypeId = input.SourceAttribute.DataTypeId;
            SetAggregateFunctionType(source, Assert.IsType<AggregateFunction>(input.AggregateFunction), typeof(DistinctCountAggregateFunction));
        }
        var score = new Measure { Id = "score", Name = "Product Score", Table = input.Table };
        var sum = new Measure { Id = "sum", Name = "Sum of Product Scores", Table = input.Table };
        var average = new Measure { Id = "average", Name = "Mean Product Score", Table = input.Table };
        var rank = new Measure { Id = "rank", Name = "Product Rank", Table = input.Table };
        source.MeasureList.AddRange([score, sum, average, rank]);
        var definition = new KeyedMeasure
        {
            Id = "product-score",
            Measure = score,
            SourceMeasure = input,
            Relationship = source.Relationships["relationship:sales:product"],
        };
        source.KeyedMeasures.Add(definition);
        source.KeyedMeasureSums.Add(new() { Id = "product-sum", Measure = sum, KeyedMeasure = definition });
        source.KeyedMeasureAverages.Add(new() { Id = "product-mean", Measure = average, KeyedMeasure = definition });
        source.KeyedMeasureRanks.Add(new() { Id = "product-rank", Measure = rank, KeyedMeasure = definition });

        var target = AnalyticsToTabularConverter.Convert(source);
        var scores = "ADDCOLUMNS(ALLSELECTED('Product'[ProductKey]), \"@MetaScore\", CALCULATE([Product Score]))";
        var scoreExpression = target.TabularMeasures["score"].Expression;
        var sumExpression = target.TabularMeasures["sum"].Expression;
        var averageExpression = target.TabularMeasures["average"].Expression;
        var rankExpression = target.TabularMeasures["rank"].Expression;
        // The total retains its population even when only one product was selected.
        // Rank finds the subject inside the peer table, so it needs its own guard.
        const string keyScope = "ISINSCOPE('Product'[ProductKey])";
        Assert.StartsWith($"IF({keyScope} && HASONEVALUE('Product'[ProductKey])", scoreExpression);
        Assert.Contains($"RETURN IF({keyScope} && NOT ISBLANK(__Subject) && NOT ISBLANK(__Score)", rankExpression);
        Assert.DoesNotContain("ISINSCOPE", averageExpression);
        if (distinctCustomers)
            Assert.Equal("DISTINCTCOUNT('Sales'[CustomerKey])", target.TabularMeasures[input.Id].Expression);
        Assert.Contains($"IF(ISEMPTY('Sales'), 0, [{input.Name}])", scoreExpression);
        var present = $"VAR __Scores = {scores} VAR __Present = FILTER(__Scores, NOT ISBLANK([@MetaScore]))";
        Assert.Equal($"{present} RETURN IF(NOT ISEMPTY(__Present), SUMX(__Present, [@MetaScore]))", sumExpression);
        Assert.Equal($"{present} RETURN IF(NOT ISEMPTY(__Present), AVERAGEX(__Present, [@MetaScore]))", averageExpression);
        Assert.Contains(scores, rankExpression);
        Assert.Contains("NOT ISBLANK([@MetaScore]) && [@MetaScore] > __Score", rankExpression);

        sum.Table = definition.Relationship.ToTable;
        var wrongTable = await ExecuteSanctionedWeaveAsync(ToState(source));
        Assert.False(wrongTable.IsSuccess);
        Assert.Null(wrongTable.OutputWorkspace);
        Assert.Contains(wrongTable.Issues, issue => issue.Code == "KeyedMeasureBindingInvalid");

        sum.Table = input.Table;
        definition.Relationship.ExplicitFilterPath = source.ExplicitFilterPaths["explicit"];
        var rejected = await ExecuteSanctionedWeaveAsync(ToState(source));
        Assert.Null(rejected.OutputWorkspace);
        Assert.Contains(rejected.Issues, issue => issue.Code == "KeyedMeasureBindingInvalid");
    }

    [Fact]
    public async Task SanctionedWeave_ConvertsRatioOfMeasures()
    {
        var source = CloneSample();
        var ratio = AddRatio(source);
        ratio.Measure.FormatString = "#,0.00";
        ratio.Measure.DisplayFolder = "Sales";

        var converted = AnalyticsToTabularConverter.Convert(source);
        var result = await ExecuteSanctionedWeaveAsync(ToState(source));
        Assert.True(result.IsSuccess, FormatIssues(result));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(ToState(converted), result.OutputWorkspace!));

        var generated = Assert.Single(converted.TabularMeasureList, row => row.Id == ratio.Measure.Id);
        Assert.Equal("DIVIDE([Sales Amount], [Quantity])", generated.Expression);
        Assert.Equal("table:sales", generated.TabularTable.Id);
        Assert.Equal("#,0.00", generated.FormatString);
        Assert.Equal("Sales", generated.DisplayFolder);
    }

    [Theory]
    [InlineData("recursive operand")]
    [InlineData("base definition")]
    [InlineData("second ratio")]
    public async Task SanctionedWeave_RejectsInvalidRatio(string invalidDefinition)
    {
        var source = CloneSample();
        var ratio = AddRatio(source);
        switch (invalidDefinition)
        {
            case "recursive operand":
                ratio.NumeratorMeasure = ratio.Measure;
                break;
            case "base definition":
                ratio.Measure.AggregateFunction = ratio.NumeratorMeasure.AggregateFunction;
                ratio.Measure.SourceAttribute = ratio.NumeratorMeasure.SourceAttribute;
                break;
            case "second ratio":
                source.RatioMeasures.Add(new RatioMeasure
                {
                    Id = "duplicate",
                    Measure = ratio.Measure,
                    NumeratorMeasure = ratio.NumeratorMeasure,
                    DenominatorMeasure = ratio.DenominatorMeasure,
                });
                break;
        }
        var result = await ExecuteSanctionedWeaveAsync(ToState(source));

        Assert.False(result.IsSuccess);
        Assert.Null(result.OutputWorkspace);
        var expectedCode = invalidDefinition == "recursive operand"
            ? "MeasureDependencyCycle"
            : "CalculatedMeasureDefinitionInvalid";
        Assert.Contains(result.Issues, issue => issue.Code == expectedCode);
    }

    [Fact]
    public void SanctionedWeave_ComposesARatioWithAnArithmeticOperand()
    {
        var source = CloneSample();
        var ratio = AddRatio(source);
        var operand = ratio.NumeratorMeasure;
        var delta = new MetaAnalytics.Measure { Id = "delta", Name = "Delta", Table = operand.Table };
        source.Measures.Add(delta);
        source.MeasureArithmetics.Add(new()
        {
            Id = "delta",
            Measure = delta,
            LeftMeasure = operand,
            RightMeasure = ratio.DenominatorMeasure,
            ArithmeticOperation = source.ArithmeticOperations["Subtract"],
            MissingOperandPolicy = source.MissingOperandPolicys["TreatAsZero"],
        });
        ratio.NumeratorMeasure = delta;

        var target = AnalyticsToTabularConverter.Convert(source);
        Assert.Equal("COALESCE([Sales Amount], 0) - COALESCE([Quantity], 0)", target.TabularMeasures["delta"].Expression);
        Assert.Equal("DIVIDE([Delta], [Quantity])", target.TabularMeasures[ratio.Measure.Id].Expression);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SanctionedWeave_CalendarWindowSupportsSeveralResultsAndRequiresOneSelection(bool duplicateSelection)
    {
        var source = CloneSample();
        var sales = source.Measures["measure:sales-amount"];
        var relationship = source.Relationships["relationship:sales:order-date"];
        relationship.FromAttribute.DataTypeId = relationship.ToAttribute.DataTypeId = "meta:type:DateTime";
        var day = source.HierarchyLevels["hierarchy:date:calendar:level:30"];
        day.Attribute = relationship.ToAttribute;
        day.Hierarchy.HierarchyKind = source.HierarchyKinds["Natural"];
        day.Hierarchy.HierarchyKind.Id = "declared-calendar";
        relationship.RelationshipKind.Id = "declared-relationship";
        relationship.RelationshipCardinality.Id = "declared-cardinality";
        var filterDirection = source.CrossFilterDirections["Single"];
        filterDirection.Id = "declared-filter-direction";
        relationship.CrossFilterDirection = filterDirection;
        var window = new CalendarWindow { Id = "annual", DayLevel = day };
        source.CalendarWindows.Add(window);
        source.CalendarToDates.Add(new()
        {
            Id = "year-to-date",
            CalendarWindow = window,
            PeriodLevel = source.HierarchyLevels["hierarchy:date:calendar:level:10"],
        });
        foreach (var resultKind in new[] { "Total", "LastPresent" })
        {
            var measure = new MetaAnalytics.Measure { Id = resultKind, Name = resultKind, Table = sales.Table };
            source.Measures.Add(measure);
            source.CalendarMeasures.Add(new()
            {
                Id = resultKind, Measure = measure, SourceMeasure = sales,
                CalendarWindow = window, CalendarResult = source.CalendarResults[resultKind], Relationship = relationship,
            });
        }
        if (duplicateSelection)
            source.CalendarTrailingWindows.Add(new() { Id = "trailing", CalendarWindow = window, DayCount = "5" });

        var result = await ExecuteSanctionedWeaveAsync(ToState(source));
        if (duplicateSelection)
        {
            Assert.False(result.IsSuccess);
            Assert.Contains(result.Issues, issue => issue.Code == "CalendarWindowShapeInvalid");
            return;
        }

        Assert.True(result.IsSuccess, FormatIssues(result));
        var generated = AnalyticsToTabularConverter.Convert(source);
        Assert.Contains("VAR __ResultDays = __Window", generated.TabularMeasures["Total"].Expression);
        var lastPresent = generated.TabularMeasures["LastPresent"].Expression;
        Assert.Contains("NOT ISBLANK(CALCULATE([Sales Amount]", lastPresent);
        Assert.Contains("VAR __ResultDays = TOPN(1, __Eligible", lastPresent);
        Assert.Contains("REMOVEFILTERS('Date')", lastPresent);
    }

    [Fact]
    public void SanctionedWeave_ReevaluatesTheNamedRatioAndPublicDistinctCountOverTheWholeWindow()
    {
        var source = CloneSample();
        var ratio = AddRatio(source).Measure;
        var relationship = source.Relationships["relationship:sales:order-date"];
        relationship.FromAttribute.DataTypeId = relationship.ToAttribute.DataTypeId = "meta:type:DateTime";
        var day = source.HierarchyLevels["hierarchy:date:calendar:level:30"];
        day.Attribute = relationship.ToAttribute;
        day.Hierarchy.HierarchyKind = source.HierarchyKinds["Natural"];
        relationship.CrossFilterDirection = source.CrossFilterDirections["Single"];
        var window = new CalendarWindow { Id = "annual", DayLevel = day };
        source.CalendarWindows.Add(window);
        source.CalendarToDates.Add(new()
        {
            Id = "year-to-date", CalendarWindow = window, PeriodLevel = source.HierarchyLevels["hierarchy:date:calendar:level:10"],
        });

        Measure Named(string id, bool hidden = false)
        {
            var measure = new Measure { Id = id, Name = id, Table = ratio.Table, IsHidden = hidden ? "true" : null };
            source.Measures.Add(measure);
            return measure;
        }

        var raw = Named("Raw Customers", true);
        raw.SourceAttribute = source.Attributes["table:sales:attribute:CustomerKey"];
        raw.SourceAttribute.IsNullable = "false";
        raw.AggregateFunction = new AggregateFunction { Id = "distinct" };
        source.AggregateFunctions.Add(raw.AggregateFunction);
        source.DistinctCountAggregateFunctions.Add(new() { Id = "distinct", AggregateFunction = raw.AggregateFunction });
        var zero = Named("Zero", true);
        source.MeasureConstants.Add(new() { Id = "zero", Measure = zero, IntegerValue = "0" });
        var customers = Named("Customers");
        source.ArithmeticOperations.Add(new() { Id = "count-add" });
        source.Additions.Add(new() { Id = "count-add", ArithmeticOperation = source.ArithmeticOperations["count-add"] });
        source.MeasureArithmetics.Add(new()
        {
            Id = "count", Measure = customers, LeftMeasure = raw, RightMeasure = zero,
            ArithmeticOperation = source.ArithmeticOperations["count-add"], MissingOperandPolicy = source.MissingOperandPolicys["TreatAsZero"],
        });
        foreach (var input in new[] { ratio, customers })
            source.CalendarMeasures.Add(new()
            {
                Id = input.Id, Measure = Named(input.Name + " YTD"), SourceMeasure = input,
                CalendarWindow = window, CalendarResult = source.CalendarResults["Total"], Relationship = relationship,
            });

        var target = AnalyticsToTabularConverter.Convert(source);
        foreach (var input in new[] { ratio, customers })
        {
            var expression = target.TabularMeasures[input.Name + " YTD"].Expression;
            Assert.Contains("VAR __ResultDays = __Window", expression);
            Assert.Contains("NOT ISEMPTY(__ResultDays)", expression);
            Assert.Contains($"CALCULATE([{input.Name}], REMOVEFILTERS('Date'), TREATAS(SELECTCOLUMNS(__ResultDays", expression);
        }
    }

    [Theory]
    [InlineData("-7", "Equal", null)]
    [InlineData("1.25", "Equal", "MeasureConstantInvalid")]
    [InlineData("2147483648", "Equal", "MeasureConstantInvalid")]
    [InlineData("0", "Missing", "AnalyticsTypeVariantInvalid")]
    [InlineData("0", "Ambiguous", "AnalyticsTypeVariantInvalid")]
    public async Task SanctionedWeave_ValidatesConditionalMeasuresAndIntegerConstants(
        string value, string comparisonOperator, string? expectedIssue)
    {
        var source = CloneSample();
        var sales = source.Measures["measure:sales-amount"];
        var threshold = new MetaAnalytics.Measure { Id = "threshold", Name = "Threshold", Table = sales.Table };
        var resultMeasure = new MetaAnalytics.Measure { Id = "condition", Name = "Condition", Table = sales.Table };
        source.MeasureList.AddRange([threshold, resultMeasure]);
        source.MeasureConstants.Add(new() { Id = threshold.Id, Measure = threshold, IntegerValue = value });
        var selectedOperator = new ComparisonOperator { Id = "authored-operator" };
        source.ComparisonOperators.Add(selectedOperator);
        if (comparisonOperator is "Equal" or "Ambiguous")
            source.NumericEqualityList.Add(new() { Id = "authored-equality", ComparisonOperator = selectedOperator });
        if (comparisonOperator == "Ambiguous")
            source.NumericInequalityList.Add(new() { Id = "authored-inequality", ComparisonOperator = selectedOperator });
        var comparison = new MeasureComparison
        {
            Id = "sales-equal", LeftMeasure = sales, RightMeasure = threshold, ComparisonOperator = selectedOperator,
        };
        source.MeasureComparisons.Add(comparison);
        source.ConditionalMeasures.Add(new()
        {
            Id = resultMeasure.Id, Measure = resultMeasure, MeasureComparison = comparison,
            WhenTrue = sales,
        });

        var result = await ExecuteSanctionedWeaveAsync(ToState(source));
        if (expectedIssue is not null)
        {
            Assert.False(result.IsSuccess);
            Assert.Null(result.OutputWorkspace);
            Assert.Contains(result.Issues, issue => issue.Code == expectedIssue);
            return;
        }

        Assert.True(result.IsSuccess, FormatIssues(result));
        var generated = AnalyticsToTabularConverter.Convert(source);
        Assert.Equal("-7", generated.TabularMeasures[threshold.Id].Expression);
        Assert.Contains("IF(ISBLANK(__Left) || ISBLANK(__Right), BLANK(), IF(__Left == __Right",
            generated.TabularMeasures[resultMeasure.Id].Expression);
        Assert.EndsWith(", [Sales Amount], BLANK()))", generated.TabularMeasures[resultMeasure.Id].Expression);

    }

    [Theory]
    [InlineData("valid", null)]
    [InlineData("two predicates", "ConditionalMeasurePredicateInvalid")]
    [InlineData("no predicate", "ConditionalMeasurePredicateInvalid")]
    [InlineData("empty condition", "MeasureConditionInvalid")]
    public async Task SanctionedWeave_ValidatesCompoundConditionAndPredicateOwnership(string scenario, string? expectedIssue)
    {
        var source = CloneSample();
        var sales = source.Measures["measure:sales-amount"];
        var quantity = source.Measures["measure:quantity"];
        var resultMeasure = new MetaAnalytics.Measure { Id = "checked", Name = "Checked Sales", Table = sales.Table };
        source.Measures.Add(resultMeasure);
        var comparison = new MeasureComparison
        {
            Id = "sales-check", LeftMeasure = sales, RightMeasure = quantity, ComparisonOperator = source.ComparisonOperators["LessThan"],
        };
        source.MeasureComparisons.Add(comparison);
        var condition = new MeasureCondition { Id = "sales-checks", ConditionCombination = source.ConditionCombinations["Any"] };
        source.MeasureConditions.Add(condition);
        if (scenario != "empty condition")
        {
            source.MeasureConditionComparisons.Add(new()
            {
                Id = "inverse-check", MeasureCondition = condition, MeasureComparison = comparison, Negated = "true",
            });
            source.MeasureConditionPresences.Add(new()
            {
                Id = "quantity-present", MeasureCondition = condition, Measure = quantity, PresenceExpectation = source.PresenceExpectations["Present"],
            });
        }
        source.ConditionalMeasures.Add(new()
        {
            Id = resultMeasure.Id, Measure = resultMeasure,
            MeasureCondition = scenario == "no predicate" ? null : condition,
            MeasureComparison = scenario == "two predicates" ? comparison : null,
            WhenTrue = sales,
        });

        var result = await ExecuteSanctionedWeaveAsync(ToState(source));
        if (expectedIssue is not null)
        {
            Assert.False(result.IsSuccess);
            Assert.Null(result.OutputWorkspace);
            Assert.Contains(result.Issues, issue => issue.Code == expectedIssue);
            return;
        }

        Assert.True(result.IsSuccess, FormatIssues(result));
        var generated = AnalyticsToTabularConverter.Convert(source);
        var expression = generated.TabularMeasures[resultMeasure.Id].Expression;
        Assert.Contains("NOT ([Sales Amount] < [Quantity])", expression);
        Assert.Contains("NOT ISBLANK([Quantity])", expression);
        Assert.Contains("||", expression);
    }

    private static RatioMeasure AddRatio(MetaAnalyticsModel source)
    {
        var numerator = source.Measures["measure:sales-amount"];
        var measure = new Measure { Id = "measure:unit-price", Name = "Unit Price", Table = numerator.Table };
        var ratio = new RatioMeasure
        {
            Id = "ratio:unit-price",
            Measure = measure,
            NumeratorMeasure = numerator,
            DenominatorMeasure = source.Measures["measure:quantity"],
        };
        source.Measures.Add(measure);
        source.RatioMeasures.Add(ratio);
        return ratio;
    }

    [Fact]
    public async Task SanctionedWeave_MatchesEstablishedConverter()
    {
        var source = LoadSampleCommerce();
        // Use IDs that spell different choices to catch ID-based dispatch.
        source.RelationshipCardinalitys["ManyToOne"].Id = "OneToMany";
        source.CrossFilterDirections["Single"].Id = "Both";
        source.ModelPermissions["Read"].Id = "None";
        source.MetadataPermissions["None"].Id = "Read";
        var expected = ToState(AnalyticsToTabularCSharpReference.Convert(source));
        var progress = new List<MetaWeaveScriptExecutionProgress>();
        var converted = ToState(
            AnalyticsToTabularConverter.Convert(source, progress.Add));

        var actual = await ExecuteSanctionedWeaveAsync(ToState(source));

        Assert.True(actual.IsSuccess, FormatIssues(actual));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(expected, converted));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(expected, actual.OutputWorkspace!));
        Assert.Equal(progress[^1].TotalTaskCount, progress[^1].CompletedTaskCount);
    }

    [Fact]
    public async Task SanctionedWeave_ExercisesEveryTransformationPopulation()
    {
        var source = CloneSample();
        source.AttributeTranslationList.Add(new AttributeTranslation
        {
            Id = "translation:attribute",
            Attribute = source.AttributeList[0],
            Culture = source.CultureList[0],
            Caption = "Translated attribute",
        });
        source.PerspectiveAttributeList.Add(new PerspectiveAttribute
        {
            Id = "perspective:attribute",
            Attribute = source.AttributeList[0],
            Perspective = source.PerspectiveList[0],
        });
        source.PerspectiveTranslationList.Add(new PerspectiveTranslation
        {
            Id = "translation:perspective",
            Culture = source.CultureList[0],
            Perspective = source.PerspectiveList[0],
            Caption = "Translated perspective",
        });
        source.TablePermissionList.Add(new TablePermission
        {
            Id = "permission:table",
            SecurityRole = source.SecurityRoleList[0],
            Table = source.TableList[0],
            MetadataPermission = source.MetadataPermissions["Read"],
        });
        var expected = ToState(AnalyticsToTabularCSharpReference.Convert(source));
        var converted = ToState(AnalyticsToTabularConverter.Convert(source));

        var actual = await ExecuteSanctionedWeaveAsync(ToState(source));

        Assert.True(actual.IsSuccess, FormatIssues(actual));
        var output = Assert.IsType<InMemoryWorkspace>(actual.OutputWorkspace);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(expected, converted));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(expected, output));
        foreach (var targetEntity in LoadSanctionedDirection().Transformations
                     .Select(transformation => transformation.TargetEntityName))
        {
            Assert.True(
                output.Instance.RecordsByEntity.TryGetValue(targetEntity, out var records) && records.Count > 0,
                $"Transformation target '{targetEntity}' produced no witness rows.");
        }
    }

    [Theory]
    [InlineData(false, "VariantCount=NULL")]
    [InlineData(true, "VariantCount=2")]
    public async Task SanctionedWeave_RejectsInvalidAggregateFunctionUnion(
        bool addOverlappingVariant,
        string expectedEvidence)
    {
        var source = CloneSample();
        var aggregateFunction = Assert.IsType<AggregateFunction>(source.MeasureList[0].AggregateFunction);
        if (addOverlappingVariant)
        {
            source.AverageAggregateFunctionList.Add(new AverageAggregateFunction
            {
                Id = aggregateFunction.Id + ":average-type",
                AggregateFunction = aggregateFunction,
            });
        }
        else
        {
            source.SumAggregateFunctionList.RemoveAll(
                row => ReferenceEquals(row.AggregateFunction, aggregateFunction));
        }

        var result = await ExecuteSanctionedWeaveAsync(ToState(source));

        Assert.False(result.IsSuccess);
        Assert.Null(result.OutputWorkspace);
        var issue = Assert.Single(result.Issues);
        Assert.Equal("MeasureAggregateFunctionInvalid", issue.Code);
        Assert.Equal("MeasureAggregateFunction", issue.RequirementName);
        Assert.Contains(expectedEvidence, issue.Message, StringComparison.Ordinal);
        Assert.Contains("exactly one", issue.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Convert_CopiesCommonAnalyticsIntent_ToTabularWorkspace()
    {
        var source = LoadSampleCommerce();
        var converted = AnalyticsToTabularConverter.Convert(source);

        Assert.Equal(source.TableList.Count, converted.TabularTableList.Count);
        Assert.Equal(source.AttributeList.Count, converted.TabularColumnList.Count);
        Assert.Equal(source.MeasureList.Count, converted.TabularMeasureList.Count);

        var sales = Assert.Single(converted.TabularTableList, row => row.Id == "table:sales");
        var salesAmount = Assert.Single(converted.TabularMeasureList, row => row.Id == "measure:sales-amount");
        var relationship = Assert.Single(converted.TabularRelationshipList, row => row.Id == "relationship:sales:customer");

        Assert.Same(sales, salesAmount.TabularTable);
        Assert.Same(sales, relationship.FromTable);
        Assert.Contains("SUM", salesAmount.Expression, StringComparison.Ordinal);
        Assert.Empty(converted.TabularRoleFilterList);
    }

    [Theory]
    [InlineData(typeof(SumAggregateFunction), "SUM")]
    [InlineData(typeof(AverageAggregateFunction), "AVERAGE")]
    [InlineData(typeof(CountAggregateFunction), "COUNT")]
    [InlineData(typeof(DistinctCountAggregateFunction), "DISTINCTCOUNT")]
    [InlineData(typeof(MinimumAggregateFunction), "MIN")]
    [InlineData(typeof(MaximumAggregateFunction), "MAX")]
    public async Task Convert_ProjectsEveryNeutralBaseMeasureAggregate(
        Type aggregateFunctionType,
        string daxFunction)
    {
        var source = CloneSample();
        SetAggregateFunctionType(source, Assert.IsType<AggregateFunction>(source.MeasureList[0].AggregateFunction), aggregateFunctionType);

        var expected = AnalyticsToTabularCSharpReference.Convert(source);
        var converted = AnalyticsToTabularConverter.Convert(source);
        var woven = await ExecuteSanctionedWeaveAsync(ToState(source));

        Assert.StartsWith(
            daxFunction + "(",
            converted.TabularMeasureList.Single(row => row.Id == source.MeasureList[0].Id).Expression,
            StringComparison.Ordinal);
        Assert.True(woven.IsSuccess, FormatIssues(woven));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(
            ToState(expected),
            ToState(converted)));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(
            ToState(converted),
            woven.OutputWorkspace!));
    }

    [Fact]
    public void Convert_RejectsAnAggregateWithoutAConcreteType()
    {
        var unsupportedSource = CloneSample();
        unsupportedSource.SumAggregateFunctionList.RemoveAll(
            row => ReferenceEquals(row.AggregateFunction, unsupportedSource.MeasureList[0].AggregateFunction));
        Assert.Contains(
            "exactly one concrete aggregate-function entity",
            Assert.Throws<InvalidOperationException>(
                () => AnalyticsToTabularConverter.Convert(unsupportedSource)).Message,
            StringComparison.Ordinal);
    }

    [Fact]
    public void Convert_RejectsAnAggregateWithOverlappingConcreteTypes()
    {
        var unsupportedSource = CloneSample();
        var aggregateFunction = Assert.IsType<AggregateFunction>(unsupportedSource.MeasureList[0].AggregateFunction);
        unsupportedSource.AverageAggregateFunctionList.Add(new AverageAggregateFunction
        {
            Id = aggregateFunction.Id + ":average-type",
            AggregateFunction = aggregateFunction,
        });

        Assert.Contains(
            "exactly one concrete aggregate-function entity",
            Assert.Throws<InvalidOperationException>(
                () => AnalyticsToTabularConverter.Convert(unsupportedSource)).Message,
            StringComparison.Ordinal);
    }

    private static void SetAggregateFunctionType(
        MetaAnalyticsModel model,
        AggregateFunction aggregateFunction,
        Type aggregateFunctionType)
    {
        model.SumAggregateFunctionList.RemoveAll(row => ReferenceEquals(row.AggregateFunction, aggregateFunction));
        if (aggregateFunctionType == typeof(SumAggregateFunction)) model.SumAggregateFunctionList.Add(new SumAggregateFunction { Id = aggregateFunction.Id + ":type", AggregateFunction = aggregateFunction });
        else if (aggregateFunctionType == typeof(AverageAggregateFunction)) model.AverageAggregateFunctionList.Add(new AverageAggregateFunction { Id = aggregateFunction.Id + ":type", AggregateFunction = aggregateFunction });
        else if (aggregateFunctionType == typeof(CountAggregateFunction)) model.CountAggregateFunctionList.Add(new CountAggregateFunction { Id = aggregateFunction.Id + ":type", AggregateFunction = aggregateFunction });
        else if (aggregateFunctionType == typeof(DistinctCountAggregateFunction)) model.DistinctCountAggregateFunctionList.Add(new DistinctCountAggregateFunction { Id = aggregateFunction.Id + ":type", AggregateFunction = aggregateFunction });
        else if (aggregateFunctionType == typeof(MinimumAggregateFunction)) model.MinimumAggregateFunctionList.Add(new MinimumAggregateFunction { Id = aggregateFunction.Id + ":type", AggregateFunction = aggregateFunction });
        else if (aggregateFunctionType == typeof(MaximumAggregateFunction)) model.MaximumAggregateFunctionList.Add(new MaximumAggregateFunction { Id = aggregateFunction.Id + ":type", AggregateFunction = aggregateFunction });
        else throw new ArgumentOutOfRangeException(nameof(aggregateFunctionType));
    }

    private static MetaAnalyticsModel CloneSample()
    {
        var source = LoadSampleCommerce();
        source.ArithmeticOperations.Add(new() { Id = "Subtract" });
        source.Subtractions.Add(new() { Id = "Subtract", ArithmeticOperation = source.ArithmeticOperations["Subtract"] });
        source.CalendarResults.Add(new() { Id = "LastPresent" });
        source.LastPresentCalendarObservations.Add(new() { Id = "LastPresent", CalendarResult = source.CalendarResults["LastPresent"] });
        source.CalendarResults.Add(new() { Id = "Total" });
        source.CalendarTotals.Add(new() { Id = "Total", CalendarResult = source.CalendarResults["Total"] });
        source.ComparisonOperators.Add(new() { Id = "LessThan" });
        source.NumericLessThans.Add(new() { Id = "LessThan", ComparisonOperator = source.ComparisonOperators["LessThan"] });
        source.ConditionCombinations.Add(new() { Id = "Any" });
        source.AnyClauses.Add(new() { Id = "Any", ConditionCombination = source.ConditionCombinations["Any"] });
        source.ExplicitFilterPaths.Add(new() { Id = "explicit" });
        source.HierarchyKinds.Add(new() { Id = "Natural" });
        source.NaturalHierarchys.Add(new() { Id = "Natural", HierarchyKind = source.HierarchyKinds["Natural"] });
        source.MetadataPermissions.Add(new() { Id = "Read" });
        source.ReadMetadatas.Add(new() { Id = "Read", MetadataPermission = source.MetadataPermissions["Read"] });
        source.MissingOperandPolicys.Add(new() { Id = "TreatAsZero" });
        source.TreatMissingOperandsAsZeros.Add(new() { Id = "TreatAsZero", MissingOperandPolicy = source.MissingOperandPolicys["TreatAsZero"] });
        source.PresenceExpectations.Add(new() { Id = "Present" });
        source.PresentValues.Add(new() { Id = "Present", PresenceExpectation = source.PresenceExpectations["Present"] });
        return source;
    }

    private static InMemoryWorkspace ToState(MetaAnalyticsModel model) =>
        new MetaAnalyticsWorkspaceBinding().Write(model, AnalyticsModels.LoadContract());

    private static InMemoryWorkspace ToState(MetaTabularModel model) =>
        new MetaTabularWorkspaceBinding().Write(model, TabularModels.LoadContract());

    private static MetaAnalyticsModel LoadSampleCommerce()
    {
        var workspacePath = Path.Combine(
            CliTestRunner.FindRepositoryRoot(),
            "Demos",
            "MetaAnalyticsCliIntegration",
            "Commerce");
        return TypedWorkspaceModelMapper.Load(workspacePath, new MetaAnalyticsWorkspaceBinding());
    }

    private static Task<MetaWeaveScriptApplicationResult> ExecuteSanctionedWeaveAsync(
        InMemoryWorkspace source)
        => Task.FromResult(AnalyticsToTabularConverter.ConvertWithDiagnostics(source));

    private static string FormatIssues(MetaWeaveScriptApplicationResult result) =>
        string.Join(Environment.NewLine, result.Issues.Select(issue => $"{issue.Code}: {issue.Message}"));

    private static MetaWeaveScriptDirection LoadSanctionedDirection() =>
        new MetaWeaveScriptDirectionLoader().Load(
            Path.Combine(
                CliTestRunner.FindRepositoryRoot(),
                "MetaConvert",
                "Weaves",
                "AnalyticsToTabular"),
            "bind");
}
