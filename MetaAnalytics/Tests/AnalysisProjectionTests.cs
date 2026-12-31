using Meta.Operations.Domain;
using MetaAnalytics.Core;
using MetaAnalytics.Script;

namespace MetaAnalytics.Tests;

public sealed class AnalysisProjectionTests
{
    private const string Model = """
        module Trial
        domain Dates(key Day: Date, Month: Int32, Year: Int32)
        role day: Dates
        calendar fiscal on day (Year, Month, Day)
        domain Regions(key RegionKey: Int64, position: Int64)
        role region: Regions
        domain Batches(key BatchKey: Int32)
        role batch: Batches
        source lines(key id: Int64, Day: Dates, RegionKey: Regions, BatchKey: Batches, amount: Decimal, cost: Decimal)
            by day = Day, region = RegionKey, batch = BatchKey
        revenue = sum(lines.amount)
        expense = sum(lines.cost)
        profit = revenue - expense
        visits = count(lines.id)
        population eligible by region = visits
        """;

    private static InMemoryWorkspace Source(string analysis)
    {
        var script = new AnalyticsScriptService();
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(model, Model);
        script.ImportCode(model, analysis);
        return new MetaAnalyticsWorkspaceBinding().Write(model, AnalyticsModels.LoadContract());
    }

    private static MetaAnalyticsModel Project(string analysis)
    {
        var source = Source(analysis);
        var original = source.Clone();
        var projected = AnalysisConversion.ForConversion(source);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(original, source));
        return new MetaAnalyticsWorkspaceBinding().Read(projected);
    }

    [Fact]
    public void MemberContextRequiresTheCalendarAndMembershipOfTheRightRole()
    {
        var source = Source("""
            analysis Trial
            role dateOfBirth: Dates
            role area: Regions
            input allowed: Areas
            age = years(dateOfBirth.Day, today())
            valid = age >= 18 and area in allowed
            """);
        var request = new MemberRequest("dateOfBirth", ["age", "valid"], "area");
        var bindings = new ReportBindings([], []) { KeySets = [new("allowed", "area", [5, 1, 5])] };
        Assert.Throws<InvalidOperationException>(() => AnalysisConversion.Project(source, bindings, members: request));
        bindings = bindings with { Today = new(2026, 3, 1) };
        var columns = AnalysisConversion.Project(source, bindings, members: request).Reports.Single().Columns;
        var age = Assert.IsType<MemberFunction>(Assert.IsType<ExpressionColumn>(columns[0]).Expression);
        Assert.Equal(ScalarFunction.CompletedYears, age.Function);
        Assert.Equal(new MemberDate(new(2026, 3, 1)), age.Other);
        var valid = Assert.IsType<MemberFunction>(Assert.IsType<ExpressionColumn>(columns[1]).Expression);
        Assert.Equal(ScalarFunction.And, valid.Function);
        Assert.Equal([5, 1], Assert.IsType<MemberInKeys>(valid.Other).Keys);
        Assert.Throws<InvalidOperationException>(() => AnalysisConversion.Project(source, bindings with
        {
            KeySets = [new("allowed", "dateOfBirth", [1])]
        }, members: request));
    }

    [Fact]
    public void ScenarioSwapsInputsSimultaneouslyAndPreservesOriginalMeasureReferences()
    {
        var source = Source("""
            analysis Trial
            input revenue: Number
            input expense: Number
            input profit: Number
            role area: Regions
            input target: Model
            scenario swap {
                revenue = original(expense)
                expense = original(revenue)
            }
            show profit[swap], original(profit)[swap] by area
            publish swap as target.recast
            """);
        var snapshot = source.Clone();
        var result = AnalysisConversion.Project(source, publicationAxes: ["area"]);
        var model = new MetaAnalyticsWorkspaceBinding().Read(result.Measures);
        string Id(string name) => model.MeasureList.Single(m => m.Name == name).Id;
        var report = result.Reports.Single(r => r.Destination == null);
        var publication = result.Reports.Single(r => r.Destination != null);
        Assert.Equal(new PublicationTarget("target", "recast"), publication.Destination);
        Assert.Equal(report.Rows, publication.Rows);
        var edited = Assert.IsType<MemberArithmetic>(Assert.IsType<ExpressionColumn>(report.Columns[0]).Expression);
        Assert.Equal(MemberOperator.Subtract, edited.Operator);
        Assert.Equal(Id("expense"), Assert.IsType<MemberReading>(edited.Left).MeasureId);
        Assert.Equal(Id("revenue"), Assert.IsType<MemberReading>(edited.Right).MeasureId);
        Assert.Equal(edited.Left, Assert.IsType<ExpressionColumn>(publication.Columns[0]).Expression);
        Assert.Equal(edited.Right, Assert.IsType<ExpressionColumn>(publication.Columns[1]).Expression);
        Assert.Equal(Id("profit"), Assert.IsType<MemberReading>(Assert.IsType<ExpressionColumn>(report.Columns[1]).Expression).MeasureId);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(snapshot, source));
        Assert.Throws<InvalidOperationException>(() => AnalysisConversion.Project(source, publicationAxes: ["area","area"]));
    }

    [Fact]
    public void ScenarioCannotAssignADimensionRoleAsAMeasure()
    {
        var source = Source("""
            analysis Trial
            role area: Regions
            scenario alternative { area = 1 }
            show revenue[alternative] by area
            """);
        Assert.Contains("bound measure", Assert.Throws<InvalidOperationException>(() => AnalysisConversion.Project(source)).Message);
    }

    [Fact]
    public void FittedReadingsCanAlsoBeRequestedInScript()
    {
        var source = Source("""
            analysis Trial
            role region: Regions
            points = (revenue, expense) by region
            fit = regress expense on revenue in points
            predicted = fit(revenue)
            difference = expense - predicted
            show predicted, difference by region
            """);
        var report = Assert.Single(AnalysisConversion.Project(source).Reports);
        Assert.Equal("region", report.Axis);
        var forecast = Assert.IsType<SampleReading>(Assert.IsType<ExpressionColumn>(report.Columns[0]).Expression);
        var difference = Assert.IsType<MemberArithmetic>(Assert.IsType<ExpressionColumn>(report.Columns[1]).Expression);
        Assert.Equal(forecast, difference.Right);
        Assert.Equal(forecast.PredictorId, Assert.IsType<MemberReading>(forecast.At).MeasureId);
    }

    [Fact]
    public void RegressionUsesObservationLabelsAndKeepsThePredictionCoordinate()
    {
        var source = Source("""
            analysis Trial
            role region: Regions
            input revenue: Number
            input expense: Number
            points = (expense, revenue) by region
            fit = regress expense on revenue in points
            estimate = fit(revenue: 17)
            """);
        var projection = AnalysisConversion.Project(source, summary: [new("fit.slope"), new("fit.intercept"), new("estimate")]);
        var m = new MetaAnalyticsWorkspaceBinding().Read(projection.Measures);
        var values = Assert.Single(projection.Reports).Columns.Select(c =>
            Assert.IsType<SampleReading>(Assert.IsType<ExpressionColumn>(c).Expression)).ToArray();
        Assert.All(values, r =>
        {
            Assert.Equal("expense", m.MeasureList.Single(v => v.Id == r.ValueId).Name);
            Assert.Equal("revenue", m.MeasureList.Single(v => v.Id == r.PredictorId).Name);
        });
        Assert.Equal(SampleStatistic.Slope, values[0].Statistic);
        Assert.Equal(SampleStatistic.Intercept, values[1].Statistic);
        Assert.Equal(17, Assert.IsType<MemberInteger>(values[2].At).Value);
    }

    [Theory]
    [InlineData("revenue, revenue, expense")]
    [InlineData("revenue, profit")]
    public void AmbiguousOrAbsentRegressionColumnsAreRejected(string tuple)
    {
        var source = Source($"""
            analysis Trial
            role region: Regions
            points = ({tuple}) by region
            fit = regress expense on revenue in points
            """);
        Assert.Contains("observation column", Assert.Throws<InvalidOperationException>(() =>
            AnalysisConversion.Project(source, summary: [new("fit.slope")])).Message);
    }

    [Fact]
    public void IntervalRetainsSampleAndAuthoredConfidenceLevel()
    {
        var source = Source("""
            analysis Trial
            role region: Regions
            population = expense by region
            bounds = confidence(mean(population), 90%)
            """);
        var projection = AnalysisConversion.Project(source, summary: [new("bounds.lower"), new("bounds.upper")]);
        var columns = Assert.Single(projection.Reports).Columns;
        var lower = Assert.IsType<SampleReading>(Assert.IsType<ExpressionColumn>(columns[0]).Expression);
        var upper = Assert.IsType<SampleReading>(Assert.IsType<ExpressionColumn>(columns[1]).Expression);
        Assert.Equal(.9, lower.Parameter);
        Assert.Equal(SampleStatistic.LowerBound, lower.Statistic);
        Assert.Equal(lower with { Statistic = SampleStatistic.UpperBound }, upper);
    }

    [Fact]
    public void SelectionDistributesThroughArithmeticButAveragesKeepTheWholeExpression()
    {
        var m = Project("""
            analysis Trial
            role area: Regions
            rate = profit / revenue
            weighted = rate[area: selected]
            typical = mean(rate by selected area)
            """);
        var weighted = m.RatioMeasureList.Single(r => r.Measure.Name == "weighted");
        var profit = m.MeasureArithmeticList.Single(a => a.Measure == weighted.NumeratorMeasure);
        Assert.Same(profit.LeftMeasure, weighted.DenominatorMeasure);
        Assert.Contains(m.SubtractionList, p => p.ArithmeticOperation == profit.ArithmeticOperation);
        var selected = m.SelectedRoleMeasureList.Select(x => x.RoleReading).ToDictionary(x => x.Measure);
        Assert.Equal(2, selected.Count);
        Assert.Equal("revenue", selected[profit.LeftMeasure].SourceMeasure.Name);
        Assert.Equal("expense", selected[profit.RightMeasure].SourceMeasure.Name);
        var typical = Assert.Single(m.RoleReductionList);
        Assert.Equal("rate", typical.RoleReading.SourceMeasure.Name);
        Assert.Contains(m.AverageAggregateFunctionList, a => a.AggregateFunction == typical.AggregateFunction);
    }

    [Fact]
    public void ReportsReuseExistingMeasuresAndKeepTheirOwnOrderedRecordFields()
    {
        var source = Source("""
            analysis Trial
            input revenue: Number
            role run: Batches
            pair(measure m) = {
                now: m
                before: m[run: previous(run)]
                delta: now - before
            }
            valuesForRun = pair(revenue)
            show valuesForRun, expense by run
            show expense, valuesForRun by run
            """);
        var original = source.Clone();
        Assert.Throws<InvalidOperationException>(() => AnalysisConversion.ForConversion(source));
        var projected = AnalysisConversion.Project(source);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(original, source));
        var model = new MetaAnalyticsWorkspaceBinding().Read(projected.Measures);
        Assert.Empty(model.AnalysisReportList);
        var prior = Assert.Single(model.PreviousRoleMeasureList).RoleReading;
        var first = projected.Reports[0];
        Assert.Equal("run", first.Axis);
        Assert.Equal(prior.Relationship.ToAttribute.Id, first.KeyAttributeId);
        Assert.Equal(["valuesForRun.now", "valuesForRun.before", "valuesForRun.delta", "expense"],
            first.Columns.Select(c => c.Label));
        Assert.Equal(prior.SourceMeasure.Id, Assert.IsType<MeasureColumn>(first.Columns[0]).MeasureId);
        Assert.Equal(prior.Measure.Id, Assert.IsType<MeasureColumn>(first.Columns[1]).MeasureId);
        Assert.Equal(first.Columns.Take(3), projected.Reports[1].Columns.Skip(1));
        Assert.Equal(first.Columns[3], projected.Reports[1].Columns[0]);
    }

    [Fact]
    public void AReportCanRequestAnInputWithoutInventingAnotherMeasure()
    {
        var source = Source("""
            analysis Trial
            input revenue: Number
            role area: Regions
            show revenue by area
            """);
        var result = AnalysisConversion.Project(source);
        var model = new MetaAnalyticsWorkspaceBinding().Read(result.Measures);
        var input = Assert.Single(model.MeasureList, m => m.Name == "revenue");
        Assert.Equal(input.Id, Assert.IsType<MeasureColumn>(Assert.Single(Assert.Single(result.Reports).Columns)).MeasureId);
    }

    [Theory]
    [InlineData("show revenue by area keep revenue > 0")]
    [InlineData("show revenue by area across run keep revenue > 0")]
    [InlineData("show revenue by area, run keep revenue > 0")]
    public void KeepIsBoundAsADetailPredicateOnTheDisplayedMeasure(string request)
    {
        var source = Source($"analysis Trial\nrole area: Regions\nrole run: Batches\n{request}");
        var report = Assert.Single(AnalysisConversion.Project(source).Reports);
        var measure = Assert.IsType<MeasureColumn>(Assert.Single(report.Columns));
        Assert.Equal(new MemberFunction(ScalarFunction.Greater,
            new MemberReading(measure.MeasureId, MemberScope.Current), new MemberInteger(0)), report.Matrix!.Keep);
        Assert.Equal(request.Contains("across") ? 1 : 0, report.Matrix.Columns.Count);
        Assert.Equal(request.Contains("area, run") ? 1 : 0, report.AdditionalRows.Count);
    }

    [Fact]
    public void KeepAcceptsAnExplicitAbsenceTestAndRejectsAnAmount()
    {
        MeasureReport Read(string term) => Assert.Single(AnalysisConversion.Project(
            Source($"analysis Trial\nrole area: Regions\nshow revenue by area keep {term}")).Reports);
        var report = Read("missing revenue");
        var measure = Assert.IsType<MeasureColumn>(Assert.Single(report.Columns));
        Assert.Equal(new MemberFunction(ScalarFunction.Missing,
            new MemberReading(measure.MeasureId, MemberScope.Current)), report.Matrix!.Keep);
        Assert.Contains("Boolean", Assert.Throws<InvalidOperationException>(() => Read("revenue")).Message);
    }

    [Fact]
    public void ASubtotalDropsOnlyTheInnerAxesAndOrderingNeedsAnExplicitTieBreaker()
    {
        var source = Source("""
            analysis Trial
            role area: Regions
            role run: Batches
            show revenue by run, area
                keep revenue > 0
                order area by revenue desc within run
                subtotal run
                total
            """);
        Assert.Throws<InvalidOperationException>(() => AnalysisConversion.Project(source));
        var report = Assert.Single(AnalysisConversion.Project(source, new ReportBindings([], [])
        {
            InputOrders = [new("area","position")]
        }).Reports);
        var layout = report.Matrix!;
        Assert.Equal([1,0], layout.TotalDepths);
        var comparison = Assert.IsType<MemberFunction>(layout.Keep);
        Assert.Equal(Assert.IsType<MemberReading>(comparison.Operand).MeasureId, layout.Order!.MeasureId);
        Assert.True(layout.Order.Descending);
    }

    [Fact]
    public void KeepAcceptsAPublishedComparisonAndAReusableTest()
    {
        var source = Source("""
            analysis Trial
            role area: Regions
            above(measure x, measure y) = x > y
            profitable = revenue > expense
            show revenue by area keep profitable
            show revenue by area keep above(revenue, expense)
            """);
        var projection = AnalysisConversion.Project(source);
        var model = new MetaAnalyticsWorkspaceBinding().Read(projection.Measures);
        MemberReading Operand(string name) =>
            new(model.MeasureList.Single(m => m.Name == name).Id, MemberScope.Current);
        Assert.Equal(Operand("profitable"), projection.Reports[0].Matrix!.Keep);
        Assert.Equal(new MemberFunction(ScalarFunction.Greater, Operand("revenue"), Operand("expense")),
            projection.Reports[1].Matrix!.Keep);
    }

    [Fact]
    public void KeepBindsBothMeasuresEvenWhenTheSecondIsHidden()
    {
        var source = Source("analysis Trial\nrole area: Regions\nrole run: Batches\nshow revenue by area keep revenue > expense");
        var projection = AnalysisConversion.Project(source);
        var model = new MetaAnalyticsWorkspaceBinding().Read(projection.Measures);
        var report = Assert.Single(projection.Reports);
        MemberReading Operand(string name) =>
            new(model.MeasureList.Single(m => m.Name == name).Id, MemberScope.Current);
        Assert.Equal(new MemberFunction(ScalarFunction.Greater, Operand("revenue"), Operand("expense")), report.Matrix!.Keep);
        Assert.Equal("revenue", Assert.Single(report.Columns).Label);
    }

    [Theory]
    [InlineData("show revenue by area keep revenue > area")]
    [InlineData("show revenue by area across run where area in 1..5")]
    [InlineData("show revenue by area, run subtotal run")]
    [InlineData("show revenue by area, area")]
    public void AReportCannotLoseAnUnsupportedClause(string request)
    {
        var source = Source($"analysis Trial\nrole area: Regions\nrole run: Batches\n{request}");
        Assert.Throws<InvalidOperationException>(() => AnalysisConversion.Project(source));
    }

    [Fact]
    public void NestedRolesKeepBothKeysOnTheRowAxis()
    {
        var source = Source("analysis Trial\nrole area: Regions\nrole run: Batches\nshow revenue by area, run");
        var projection = AnalysisConversion.Project(source);
        var report = Assert.Single(projection.Reports);
        Assert.Null(report.Across);
        Assert.Equal("run", Assert.Single(report.AdditionalRows).Name);
        Assert.Equal(new[] { "area", "run" }, report.Axes.Select(a => a.Name));
        var model = new MetaAnalyticsWorkspaceBinding().Read(projection.Measures);
        Assert.Equal(new[] { "Regions", "Batches" },
            report.Axes.Select(axis => model.AttributeList.Single(a => a.Id == axis.KeyAttributeId).Table.Name));
    }

    [Theory]
    [InlineData("share by region")]
    [InlineData("revenue by batch")]
    public void StandaloneDefinitionsSurviveBothRelatedAndUnrelatedReports(string report)
    {
        const string analysis = """
            analysis Trial
            input revenue: Number
            role region: Regions
            role batch: Batches
            selectedAmount = revenue[region: selected]
            share = revenue / selectedAmount
            """;
        var original = AnalysisConversion.ForConversion(Source(analysis));
        var augmented = AnalysisConversion.Project(Source(analysis + "\nshow " + report));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(original, augmented.Measures));
    }

    [Fact]
    public void AddingAReportPreservesPublishedConcentrationMeasures()
    {
        var examples = Path.Combine(AppContext.BaseDirectory, "Examples");
        var source = File.ReadAllText(Path.Combine(examples, "ConcentrationBindings.mas")) + "\n" +
            File.ReadAllText(Path.Combine(examples, "Analysis", "Concentration.mas"));
        InMemoryWorkspace Import(string text)
        {
            var model = MetaAnalyticsModel.CreateEmpty();
            new AnalyticsScriptService().ImportCode(model, text);
            return new MetaAnalyticsWorkspaceBinding().Write(model, AnalyticsModels.LoadContract());
        }
        var original = AnalysisConversion.ForConversion(Import(source));
        var augmented = AnalysisConversion.Project(Import(source + "\nshow trend by year"));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(original, augmented.Measures));
        var field = Assert.Single(Assert.Single(augmented.Reports).Columns);
        Assert.Equal("trend", field.Label);
    }

    [Theory]
    [InlineData("top", "revenue / revenue[run: all]")]
    [InlineData("top", "round(revenue / revenue[run: all], 2)")]
    [InlineData("bottom", "revenue")]
    [InlineData("bottom", "revenue / revenue[run: selected]")]
    public void TheSameScoreCanBeDisplayedAndUsedInAllThreeRankConsumers(string direction, string formula)
    {
        var source = Source($$"""
            analysis Trial
            role area: Regions
            role run: Batches
            score = {{formula}}
            leaders = {{direction}} 1 area by score with ties
            total = revenue[area: leaders]
            component = sum(expense by area in leaders)
            show score by area in leaders
            show total, component by run
            """);
        var projection = AnalysisConversion.Project(source);
        Assert.NotNull(projection.Reports[0].RestrictRows);
        Assert.Equal(2, projection.Reports[1].Columns.Count);
    }

    [Fact]
    public void RebindingAPublishedPredecessorKeepsTheSelectionOutsideTheShift()
    {
        var source = Source("""
            analysis Trial
            role area: Regions
            role run: Batches
            best = top 1 area by revenue with ties
            earlier = revenue[run: previous(run)]
            currentThen = earlier[area: best]
            show currentThen by run
            """);
        var projection = AnalysisConversion.Project(source);
        var report = Assert.Single(projection.Reports);
        var held = Assert.IsType<HeldReading>(Assert.IsType<ExpressionColumn>(Assert.Single(report.Columns)).Expression);
        var prior = Assert.IsType<PreviousReading>(held.Operand);
        var cell = Assert.IsType<BoundReading>(prior.Operand);
        Assert.Same(Assert.Single(held.Choices), Assert.Single(cell.Coordinates));
        var model = new MetaAnalyticsWorkspaceBinding().Read(projection.Measures);
        var published = Assert.Single(model.PreviousRoleMeasureList).RoleReading;
        Assert.Equal(published.SourceMeasure.Id, cell.MeasureId);
        Assert.Equal(published.Relationship.ToAttribute.Id, prior.KeyId);
    }

    [Fact]
    public void MemberChoicesComposeWithIterationAndNavigationInBothOrders()
    {
        var source = Source("""
            analysis Trial
            role area: Regions
            role run: Batches
            best = top 1 area by revenue with ties
            typical = mean(revenue by selected run)
            once = typical[area: best]
            perRun = mean(revenue[area: best] by selected run)
            old = typical[run: previous(run)]
            currentThen = old[area: best]
            priorThen = once[run: previous(run)]
            show once, perRun, currentThen, priorThen by run
            """);
        var report = Assert.Single(AnalysisConversion.Project(source).Reports);
        MemberExpression At(int i) => Assert.IsType<ExpressionColumn>(report.Columns[i]).Expression;
        var held = Assert.IsType<HeldReading>(At(0));
        var fold = Assert.IsType<SetReading>(held.Operand);
        Assert.Same(Assert.Single(held.Choices), Assert.Single(Assert.IsType<BoundReading>(fold.Operand).Coordinates));
        Assert.IsType<BoundReading>(Assert.IsType<SetReading>(At(1)).Operand);
        Assert.IsType<PreviousReading>(Assert.IsType<HeldReading>(At(2)).Operand);
        Assert.IsType<HeldReading>(Assert.IsType<PreviousReading>(At(3)).Operand);
    }

    [Fact]
    public void ReplacingTheAnchorWithASetCannotDefineAPredecessor()
    {
        var source = Source("""
            analysis Trial
            role run: Batches
            prior = revenue[run: previous(run)]
            invalid = prior[run: all]
            show invalid by run
            """);
        var error = Assert.Throws<InvalidOperationException>(() => AnalysisConversion.Project(source));
        Assert.Contains("one current member", error.Message);
    }

    [Fact]
    public void ComposedRoleSetsRemainAvailableForRowsCoordinatesAndIteration()
    {
        var source = Source("""
            analysis Trial
            role area: Regions
            leaders = top 2 area by profit with ties
            laggards = bottom 2 area by profit with ties
            rest(set chosen) = (selected area) except chosen
            middle = leaders intersect laggards
            sides = rest(middle)
            pool = leaders union laggards
            total = revenue[area: sides]
            typical = mean(expense by area in pool)
            show total, typical, count(sides), one(middle) by area in sides
            """);
        var report = Assert.Single(AnalysisConversion.Project(source).Reports);
        Assert.NotNull(report.RestrictRows);
        Assert.Equal(4, report.Columns.Count);
    }

    [Theory]
    [InlineData("intersect")]
    [InlineData("union")]
    [InlineData("except")]
    public void SetOperationsRequireTheSameRoleEvenWhenTheKeysMatch(string operation)
    {
        var source = Source($$"""
            analysis Trial
            role origin: Regions
            role destination: Regions
            start = top 2 origin by revenue with ties
            endAt = top 2 destination by revenue with ties
            wrong = start {{operation}} endAt
            show revenue by origin in wrong
            """);
        Assert.Throws<InvalidOperationException>(() => AnalysisConversion.Project(source));
    }

    [Fact]
    public void ChoosingAMemberCanBeRepeatedThroughAFunction()
    {
        var source = Source("""
            analysis Trial
            role area: Regions
            role run: Batches
            pick(set members, measure m) = m[area: members]
            leaders = top 2 area by revenue with ties
            strongest = top 1 run by revenue with ties
            earlier = pick(leaders, expense)
            answer = pick(leaders, earlier[run: strongest])
            show answer by run across area
            """);
        var report = Assert.Single(AnalysisConversion.Project(source).Reports);
        Assert.Equal("answer", Assert.Single(report.Columns).Label);
    }

    [Fact]
    public void ADeliberatelyIndependentCoordinateDoesNotFilterAScopedReading()
    {
        var source = Source("""
            analysis Trial
            role area: Regions
            role reference: Batches
            overall = revenue[area: all]
            show overall by reference
            """);
        var report = Assert.Single(AnalysisConversion.Project(source,
            new ReportBindings([], [new("reference", "Periods")])).Reports);
        var reading = Assert.IsType<BoundReading>(Assert.IsType<ExpressionColumn>(Assert.Single(report.Columns)).Expression);
        var reset = Assert.IsType<ResetKey>(Assert.Single(reading.Coordinates));
        Assert.NotEqual(report.KeyAttributeId, reset.Key);
        Assert.Equal(MemberScope.EntireDomain, reset.Scope);
    }

    [Fact]
    public void APlainReadingUsesItsOriginalMeasureAlongAnExplicitlyIndependentAxis()
    {
        var source = Source("analysis Trial\nrole area: Regions\nrole run: Batches\nshow revenue by area across run");
        var projection = AnalysisConversion.Project(source);
        var report = Assert.Single(projection.Reports);
        var model = new MetaAnalyticsWorkspaceBinding().Read(projection.Measures);
        Assert.Equal("area", report.Axis);
        Assert.Equal("run", report.Across!.Name);
        Assert.Equal("Regions", model.AttributeList.Single(a => a.Id == report.KeyAttributeId).Table.Name);
        Assert.Equal("Batches", model.AttributeList.Single(a => a.Id == report.Across.KeyAttributeId).Table.Name);
        var independent = AnalysisConversion.Project(source, new ReportBindings([], [new("run","Detached")]));
        var repeated = Assert.Single(independent.Reports);
        Assert.Equal(Assert.Single(report.Columns), Assert.Single(repeated.Columns));
        Assert.Equal(report.KeyAttributeId, repeated.KeyAttributeId);
        Assert.NotEqual(report.Across.KeyAttributeId, repeated.Across!.KeyAttributeId);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" with ties")]
    public void CaptureAndReadingRetainIndependentCoordinatesAndDifferentMeasures(string clause)
    {
        var source = Source($"""
            analysis Trial
            role area: Regions
            role run: Batches
            role reference: Batches
            chosen = top 2 area by revenue{clause}
            original = chosen[run: reference]
            costs = expense[area: original]
            show costs by reference across run
            """);
        var saved = source.Clone();
        Assert.Throws<InvalidOperationException>(() => AnalysisConversion.Project(source));
        Assert.Throws<InvalidOperationException>(() => AnalysisConversion.Project(source,
            new ReportBindings([], [new("reference", "Batches")])));
        var projection = AnalysisConversion.Project(source, new ReportBindings([], [new("reference", "Periods")])
        {
            InputOrders = [new("area", "position")]
        });
        var report = Assert.Single(projection.Reports);
        var m = new MetaAnalyticsWorkspaceBinding().Read(projection.Measures);
        string TableOf(string id) => m.AttributeList.Single(a => a.Id == id).Table.Name;
        Assert.Equal("Periods", TableOf(report.KeyAttributeId));
        Assert.Equal("Batches", TableOf(report.Across!.KeyAttributeId));
        var field = Assert.IsType<BoundReading>(Assert.IsType<ExpressionColumn>(Assert.Single(report.Columns)).Expression);
        var chosen = Assert.IsType<ChooseKeys>(Assert.Single(field.Coordinates)).Rows;
        var rank = Assert.IsType<ReportRanking>(chosen);
        var score = Assert.IsType<BoundReading>(rank.Score);
        Assert.Null(rank.ScoreId);
        Assert.Equal(new ReferenceKey(report.Across.KeyAttributeId, report.KeyAttributeId), Assert.Single(score.Coordinates));
        Assert.Equal("Regions", TableOf(rank.KeyAttributeId));
        var position = m.AttributeList.Single(a => a.Table.Name == "Regions" && a.Name == "position");
        Assert.Equal(clause == "" ? position.Id : null, rank.InputOrderAttributeId);
        Assert.Equal(2, rank.Count);
        Assert.Equal("revenue", m.MeasureList.Single(v => v.Id == score.MeasureId).Name);
        Assert.Equal("expense", m.MeasureList.Single(v => v.Id == field.MeasureId).Name);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(saved, source));
    }

    [Fact]
    public void PropertiesBelongToTheirRankedMembers()
    {
        var source = Source("""
            analysis Trial
            role area: Regions
            role run: Batches
            input code: Number
            chosen = top 2 area by revenue with ties
            show code by area in chosen
            """);
        Assert.Throws<InvalidOperationException>(() => AnalysisConversion.Project(source,
            new ReportBindings([new("code","run","BatchKey")], [])));
        var projection = AnalysisConversion.Project(source, new ReportBindings([new("code","area","RegionKey")], []));
        var report = Assert.Single(projection.Reports);
        var ranking = Assert.IsType<ReportRanking>(report.RestrictRows);
        Assert.Equal(report.KeyAttributeId, ranking.KeyAttributeId);
        Assert.Equal(2, ranking.Count);
        Assert.Equal(report.KeyAttributeId, Assert.IsType<MemberColumn>(Assert.Single(report.Columns)).AttributeId);
    }

    [Fact]
    public void ReevaluateTheArgumentAtThePreviousPeriodBeforeSubtracting()
    {
        var model = Project("""
            analysis Trial
            change(measure x) = x - x[period(fiscal.Month, -1)]
            rateMovement = change(profit / revenue)
            movementsRatio = change(profit) / change(revenue)
            """);
        var profit = Assert.Single(model.MeasureList, m => m.Name == "profit");
        var revenue = Assert.Single(model.MeasureList, m => m.Name == "revenue");
        var rateMovement = Assert.Single(model.MeasureArithmeticList, m => m.Measure.Name == "rateMovement");
        var inline = Assert.Single(model.RatioMeasureList, r => r.Measure == rateMovement.LeftMeasure);
        Assert.Equal("true", inline.Measure.IsHidden);
        Assert.Same(profit, inline.NumeratorMeasure);
        Assert.Same(revenue, inline.DenominatorMeasure);
        var changes = Assert.Single(model.RatioMeasureList, r => r.Measure.Name == "movementsRatio");
        var window = Assert.Single(model.CalendarPeriodList);
        Assert.Equal("Month", window.PeriodLevel.Name);
        Assert.Equal("-1", window.Offset);
        Assert.Same(window.CalendarDaySelection, Assert.Single(model.WholeCalendarPeriodList).CalendarDaySelection);
        CheckChange(rateMovement.Measure, inline.Measure);
        CheckChange(changes.NumeratorMeasure, profit);
        CheckChange(changes.DenominatorMeasure, revenue);

        void CheckChange(Measure result, Measure operand)
        {
            var difference = Assert.Single(model.MeasureArithmeticList, m => m.Measure == result);
            Assert.Contains(model.SubtractionList, s => s.ArithmeticOperation == difference.ArithmeticOperation);
            Assert.Same(operand, difference.LeftMeasure);
            var prior = Assert.Single(model.CalendarMeasureList, m => m.Measure == difference.RightMeasure);
            Assert.Same(operand, prior.SourceMeasure);
            Assert.Same(window.CalendarWindow, prior.CalendarWindow);
        }
    }

    [Fact]
    public void NameARecordAndReadItsFieldsAcrossNestedCallsWithoutCapturingCallerNames()
    {
        var model = Project("""
            analysis Trial
            scale(measure x) = x / revenue
            profile(measure revenue) = { share: scale(revenue), expense: revenue, gap: expense - visits }
            details = profile(profit)
            reported = details.share
            adjusted = details.gap
            """);
        var profit = Assert.Single(model.MeasureList, m => m.Name == "profit");
        var share = Assert.Single(model.RatioMeasureList, r => r.Measure.Name == "reported");
        Assert.Same(profit, share.NumeratorMeasure);
        Assert.Equal("revenue", share.DenominatorMeasure.Name);
        var difference = Assert.Single(model.MeasureArithmeticList, a => a.Measure.Name == "adjusted");
        Assert.Same(profit, difference.LeftMeasure);
        Assert.Equal("visits", difference.RightMeasure.Name);
        Assert.DoesNotContain(model.MeasureList, m => m.Name is "details" or "profile" or "scale");
    }

    [Fact]
    public void SeparateAnAdmittedTotalFromARepeatedSumAndReadAnotherMeasureOnTheSameOrder()
    {
        var model = Project("""
            analysis Trial
            costs = sum(lines.cost)
            ratio = costs / revenue
            total = ratio[selected(eligible)]
            repeated = sum(known(ratio by selected(eligible)))
            order route = selected(eligible) by ratio desc
            standing = place(route)
            ordinal = position(route)
            prior = revenue[route - 1]
            firstVolume = revenue[at(route, 1)]
            """);
        var population = Assert.Single(model.PopulationList);
        var ratio = Assert.Single(model.RatioMeasureList);
        Assert.Equal("cost", ratio.NumeratorMeasure.SourceAttribute!.Name);
        var total = Assert.Single(model.PopulationTotalList);
        var repeated = Assert.Single(model.PopulationSumList);
        Assert.Same(population, total.Population);
        Assert.Same(population, repeated.Population);
        Assert.Same(ratio.Measure, total.SourceMeasure);
        Assert.Same(ratio.Measure, repeated.SourceMeasure);
        Assert.Contains(model.SelectedPopulationReadingList, r => r.Measure == total.Measure);
        Assert.Contains(model.SelectedPopulationReadingList, r => r.Measure == repeated.Measure);
        var order = Assert.Single(model.PopulationOrderList);
        Assert.Same(population, order.Population);
        Assert.Same(ratio.Measure, order.SortMeasure);
        Assert.Same(order, Assert.Single(model.SelectedPopulationOrderList).PopulationOrder);
        Assert.Same(order, Assert.Single(model.DescendingPopulationOrderList).PopulationOrder);
        Assert.Same(order, Assert.Single(model.PopulationRankList).PopulationOrder);
        Assert.Same(order, Assert.Single(model.PopulationPositionList).PopulationOrder);
        var prior = Assert.Single(model.PopulationOffsetList);
        var first = Assert.Single(model.PopulationItemList);
        Assert.Same(order, prior.PopulationOrder);
        Assert.Same(order, first.PopulationOrder);
        Assert.Equal("-1", prior.Offset);
        Assert.Equal("1", first.Position);
        Assert.Same(ratio.DenominatorMeasure, prior.SourceMeasure);
        Assert.Same(ratio.DenominatorMeasure, first.SourceMeasure);
    }

    [Fact]
    public void RepeatedRecordFieldProjectsASinglePriorPeriodMeasure()
    {
        var model = Project("""
            analysis Trial
            comparison(measure x, window baseline) = {
                previous: x[baseline]
                change: x - previous
                growth: change / previous
            }
            growth = comparison(revenue, period(fiscal.Month, -1)).growth
            """);
        var ratio = Assert.Single(model.RatioMeasureList);
        var change = Assert.Single(model.MeasureArithmeticList, m => m.Measure == ratio.NumeratorMeasure);
        var previous = Assert.Single(model.CalendarMeasureList);
        Assert.Same(previous.Measure, ratio.DenominatorMeasure);
        Assert.Same(previous.Measure, change.RightMeasure);
        Assert.Equal("true", previous.Measure.IsHidden);
    }

    [Fact]
    public void ReuseAWindowAsAnArgumentWithoutCapturingTheCallersCalendarName()
    {
        var model = Project("""
            analysis Trial
            previous = period(fiscal.Month, -1)
            compare(measure fiscal, window baseline) = { now: fiscal, prior: fiscal[baseline] }
            report = compare(baseline: previous, fiscal: profit)
            change = report.now - report.prior
            """);
        var change = Assert.Single(model.MeasureArithmeticList, m => m.Measure.Name == "change");
        var window = Assert.Single(model.CalendarPeriodList);
        Assert.Equal("Month", window.PeriodLevel.Name);
        Assert.Equal("-1", window.Offset);
        var prior = Assert.Single(model.CalendarMeasureList);
        Assert.Equal("profit", change.LeftMeasure.Name);
        Assert.Same(change.LeftMeasure, prior.SourceMeasure);
        Assert.Same(change.RightMeasure, prior.Measure);
    }

    [Fact]
    public void RankOnOneCalculationAndReadAnotherThroughTheDeclaredRoles()
    {
        var model = Project("""
            analysis Trial
            input revenue: Number
            input expense: Number
            role area: Regions
            role run: Batches
            shortlist = top 3 area by revenue / visits with ties
            cost = sum(expense by area in shortlist)
            typical = mean(expense by selected area)
            combined = expense[area: selected]
            lag(measure x) = x[run: previous(run)]
            earlier = lag(cost)
            """);

        var area = Assert.Single(model.RelationshipList, r => r.ToTable.Name == "Regions");
        var run = Assert.Single(model.RelationshipList, r => r.ToTable.Name == "Batches");
        var expense = Assert.Single(model.MeasureList, m => m.Name == "expense");
        var top = Assert.Single(model.TopRoleMembersList);
        Assert.Equal("3", top.MemberCount);
        var score = Assert.Single(model.RatioMeasureList, r => r.Measure == top.SortMeasure);
        Assert.Equal("true", score.Measure.IsHidden);
        Assert.Equal("revenue", score.NumeratorMeasure.Name);
        Assert.Equal("visits", score.DenominatorMeasure.Name);
        Assert.DoesNotContain(model.MeasureList, m => m.Name == "shortlist");

        var sum = top.RoleReduction;
        Assert.Equal("cost", sum.RoleReading.Measure.Name);
        Assert.Contains(model.SumAggregateFunctionList, s => s.AggregateFunction == sum.AggregateFunction);
        var mean = Assert.Single(model.RoleReductionList, r => r.RoleReading.Measure.Name == "typical");
        Assert.Contains(model.AverageAggregateFunctionList, a => a.AggregateFunction == mean.AggregateFunction);
        var combined = Assert.Single(model.SelectedRoleMeasureList).RoleReading;
        Assert.Equal("combined", combined.Measure.Name);
        foreach (var reading in new[] { sum.RoleReading, mean.RoleReading, combined })
        {
            Assert.Same(area, reading.Relationship);
            Assert.Same(expense, reading.SourceMeasure);
        }

        var previous = Assert.Single(model.PreviousRoleMeasureList).RoleReading;
        Assert.Equal("earlier", previous.Measure.Name);
        Assert.Same(run, previous.Relationship);
        Assert.Same(sum.RoleReading.Measure, previous.SourceMeasure);
        Assert.Empty(model.CalendarMeasureList);
    }

    [Theory]
    [InlineData("top 2 origin by revenue with ties", "destination")]
    [InlineData("top 2 origin by revenue", "origin")]
    public void DoNotSubstituteTheRoleOrTiePolicyOfARankedReduction(string ranking, string subject)
    {
        var source = Source($"""
            analysis Trial
            role origin: Regions
            role destination: Batches
            chosen = {ranking}
            result = sum(expense by {subject} in chosen)
            """);
        Assert.Throws<InvalidOperationException>(() => AnalysisConversion.ForConversion(source));
    }

    [Fact]
    public void TwoRolesMustNotSilentlyShareOneDimensionCoordinate()
    {
        var source = Source("""
            analysis Trial
            role origin: Regions
            role destination: Regions
            first = sum(revenue by selected origin)
            second = sum(expense by selected destination)
            """);
        Assert.Throws<InvalidOperationException>(() => AnalysisConversion.ForConversion(source));
    }

    [Fact]
    public void ALocalOperandCannotBeDiscardedAsASelectionMarker()
    {
        var source = Source("""
            analysis Trial
            role area: Regions
            expand(measure selected) = revenue[area: selected]
            result = expand(expense)
            """);
        Assert.Throws<InvalidOperationException>(() => AnalysisConversion.ForConversion(source));
    }

    [Fact]
    public void SampleAllocatesTheRemainderInFirstAppearanceOrderWithoutKnowingMemberKeys()
    {
        var source = Source("""
            analysis Trial
            role date: Dates
            role groupKey: Batches
            draw = sample 5 date stratified by groupKey without replacement seed 19
            """);
        SampledMembers Draw(params int[] sizes)
        {
            var bindings = new ReportBindings([], [])
            {
                InputOrders = [new("date","Year")],
                SampleFrames = [new("date","groupKey","Month",sizes)]
            };
            var report = AnalysisConversion.Project(source, bindings, [new("draw", Count: true)]).Reports.Single();
            return Assert.IsType<SampledMembers>(Assert.IsType<MemberCountColumn>(report.Columns.Single()).Source);
        }
        static int[] Quotas(SampledMembers draw) => draw.Groups
            .Select(g => g.Exclude ? g.Size - g.Positions.Count : g.Positions.Count).ToArray();

        Assert.Equal([1,2,2], Quotas(Draw(2,3,4)));
        Assert.Equal([2,2,1], Quotas(Draw(2,2,2)));
        Assert.Equal([2,3], Quotas(Draw(2,3)));
        Assert.Throws<InvalidOperationException>(() => Draw(2,2));
        Assert.Throws<InvalidOperationException>(() => Draw(6,0));
    }

    [Fact]
    public void RejectARoleReboundToAnotherValidDimensionInTheSavedModel()
    {
        var source = Source("""
            analysis Trial
            role area: Regions
            combined = expense[area: selected]
            """);
        var binding = new MetaAnalyticsWorkspaceBinding();
        var model = binding.Read(source);
        var role = Assert.Single(model.AnalysisRoleDomainList);
        Assert.Equal("area", role.AnalysisRole.AnalysisSymbol.Name);
        Assert.Equal("Regions", role.Table.Name);
        role.Table = Assert.Single(model.TableList, t => t.Name == "Batches");
        var changed = binding.Write(model, AnalyticsModels.LoadContract());
        var error = Assert.Throws<InvalidOperationException>(() => AnalysisConversion.ForConversion(changed));
        Assert.Contains("role domain binding", error.Message);
    }

    [Fact]
    public void DoNotInferAnIntegerPredecessorFromADateHierarchy()
    {
        var source = Source("""
            analysis Trial
            role reading: Dates
            prior = revenue[reading: previous(reading)]
            """);
        var error = Assert.Throws<InvalidOperationException>(() => AnalysisConversion.ForConversion(source));
        Assert.Contains("ordered integer key", error.Message);
    }

    [Fact]
    public void AnUnboundContextCannotBecomeAnInventedCalendarWindow()
    {
        var source = Source("""
            analysis Trial
            role year: Period
            next = profit[year: previous(year)]
            """);
        var original = source.Clone();
        Assert.Throws<InvalidOperationException>(() => AnalysisConversion.ForConversion(source));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(original, source));
    }
}
