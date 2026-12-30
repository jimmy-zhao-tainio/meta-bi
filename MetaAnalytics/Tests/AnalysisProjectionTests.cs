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
        domain Regions(key RegionKey: Int64)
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
