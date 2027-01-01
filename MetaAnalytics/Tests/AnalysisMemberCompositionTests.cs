using Meta.Operations.Domain;
using MetaAnalytics.Core;
using MetaAnalytics.Script;

namespace MetaAnalytics.Tests;

public sealed class AnalysisMemberCompositionTests
{
    private static InMemoryWorkspace Source(string definitions)
    {
        var script = new AnalyticsScriptService();
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(model, """
            model Trial
            stored {
                domain Day(key DayID: Int32)
                role reading: Day
                source Observation(key id: Int32, posted: Day, amount: Int64) by reading = posted
                units = sum(Observation.amount)
            }
            role day: Day
            input units: Number

            """ + definitions);
        var saved = new MetaAnalyticsWorkspaceBinding().Write(model, AnalyticsModels.LoadContract());
        var restored = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(restored, script.ExportCode(new MetaAnalyticsWorkspaceBinding().Read(saved)));
        return new MetaAnalyticsWorkspaceBinding().Write(restored, saved.Model);
    }

    private static MemberExpression[] Read(string script)
    {
        var report = Assert.Single(AnalysisConversion.Project(Source(script), new([], [])).Reports);
        return report.Columns.Select(c => Assert.IsType<ExpressionColumn>(c).Expression).ToArray();
    }

    [Theory]
    [InlineData("d for d in days")]
    [InlineData("pass(d) for d in days")]
    [InlineData("pass({item: d}.item) for d in days")]
    [InlineData("unpack({item: pass(d)}) for d in days")]
    [InlineData("r.item for r in ({item: d} for d in days)")]
    [InlineData("({item: d} for d in days).item")]
    public void IdentityIsIndependentOfSpellingAndOfReportPresence(string expression)
    {
        const string direct = "total = sum(units by selected day)";
        var script = $"""
            pass(Day v) = v
            unpack(record r) = r.item
            days = selected day
            copy = {expression}
            total = sum(units by copy)
            """;
        var standalone = AnalysisConversion.ForConversion(Source(direct));
        var projected = AnalysisConversion.ForConversion(Source(script));
        var report = AnalysisConversion.Project(Source(script + "\nshow total by day"), new([], []));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(standalone, projected));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(standalone, report.Measures));
        var column = Assert.IsType<ExpressionColumn>(Assert.Single(Assert.Single(report.Reports).Columns));
        Assert.IsType<SelectedMembers>(Assert.IsType<SetReading>(column.Expression).Source);
    }

    [Theory]
    [InlineData("sum(units by day)")]
    [InlineData("sum(units by selected day)")]
    [InlineData("sum(units[day: d] for d in selected day)")]
    [InlineData("sum(units[day: pass(d)] for d in selected day)")]
    [InlineData("sum(readings(selected day))")]
    public void ChangingTheCoordinateHasTheSameMeaningInPublishedMeasures(string expression)
    {
        var target = AnalysisConversion.ForConversion(Source("total = sum(units by selected day)"));
        var script = $"pass(Day d) = d\nreadings(set s) = units by s\ntotal = {expression}";
        var standalone = AnalysisConversion.ForConversion(Source(script));
        var report = AnalysisConversion.Project(Source(script + "\nshow total by day"), new([], []));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(target, standalone));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(target, report.Measures));
    }

    [Fact]
    public void OneSeriesCanServeAnOrdinaryTotalAndAStatistic()
    {
        const string definitions = """
            days = selected day
            readings = units by days
            total = sum(readings)
            typical = mean(readings)
            """;
        var saved = AnalysisConversion.ForConversion(Source(definitions));
        var direct = AnalysisConversion.ForConversion(Source("total = sum(units by day)\ntypical = mean(units by day)"));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(direct, saved));
        var projection = AnalysisConversion.Project(Source(definitions +
            "\nshow total, typical, median(readings), deviation(readings), confidence(typical, 95%) by day"), new([], []));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(direct, projection.Measures));
        var expressions = Assert.Single(projection.Reports).Columns.Cast<ExpressionColumn>().Select(c => c.Expression).ToArray();
        Assert.Equal(SetOperation.Sum, Assert.IsType<SetReading>(expressions[0]).Operation);
        Assert.Equal(SetOperation.Mean, Assert.IsType<SetReading>(expressions[1]).Operation);
        Assert.Equal(new[]{ SampleStatistic.Percentile, SampleStatistic.Deviation,
            SampleStatistic.LowerBound, SampleStatistic.UpperBound },
            expressions.Skip(2).Select(e => Assert.IsType<SampleReading>(e).Statistic));
    }

    [Fact]
    public void SeriesCanBeNamedPassedAndReducedWithoutChangingMeaning()
    {
        var result = Read("""
            days = selected day
            high = days where units > 5
            valuesAt(set members) = units by members
            series = valuesAt(high)
            show sum(units by high), sum(units by (days where units > 5)), sum(series),
                 min(series), max(series), count(series) by day
            """);
        var sum = Assert.IsType<SetReading>(result[0]);
        Assert.IsType<MatchingMembers>(sum.Source);
        Assert.Equal(sum, result[1]);
        Assert.Equal(sum, result[2]);
        Assert.Equal(sum with { Operation = SetOperation.Min }, result[3]);
        Assert.Equal(sum with { Operation = SetOperation.Max }, result[4]);
        Assert.Equal(new SetReading(sum.Source, SetOperation.Count), result[5]);
    }

    [Fact]
    public void AReadingThatNeedsTheReportContextIsNotPublishedAsAnOrdinarySum()
    {
        const string definition = "fixedTotal = sum(units for d in selected day)";
        var error = Assert.Throws<InvalidOperationException>(() => AnalysisConversion.ForConversion(Source(definition)));
        Assert.Contains("fixedTotal", error.Message);
        Assert.Contains("report", error.Message, StringComparison.OrdinalIgnoreCase);
        var projection = AnalysisConversion.Project(Source(definition + "\nshow fixedTotal by day"), new([], []));
        var model = new MetaAnalyticsWorkspaceBinding().Read(projection.Measures);
        Assert.DoesNotContain(model.MeasureList, m => m.Name == "fixedTotal");
        var column = Assert.IsType<ExpressionColumn>(Assert.Single(Assert.Single(projection.Reports).Columns));
        var saved = Assert.IsType<LetValue>(column.Expression);
        var series = Assert.IsType<SetReading>(saved.Body);
        Assert.Same(saved.Slot, Assert.IsType<LocalValue>(series.Operand).Slot);
    }

    [Fact]
    public void AProjectionKeepsTheOrderUsedToDetermineTies()
    {
        var result = Read("""
            ranked = day ordered by units desc
            same(Day v) = v
            replica = same(d) for d in ranked
            show place(ranked), place(replica) by day
            """);
        var original = Assert.IsType<OrderedWindowReading>(result[0]);
        var copy = Assert.IsType<OrderedWindowReading>(result[1]);
        Assert.Equal(WindowReduction.Place, copy.Reduction);
        Assert.Equal(original.Sorts, copy.Sorts);
    }

    [Fact]
    public void MappingValuesAndCountingThemUsesTheNumberOfOccurrences()
    {
        var result = Read("""
            days = selected day
            valuesAtDay = d.DayID for d in days
            show count(days), count(valuesAtDay), count({item:d} for d in days) by day
            """);
        Assert.Equal(result[0], result[1]);
        Assert.Equal(result[0], result[2]);
    }

    [Fact]
    public void LexicalProjectionDoesNotTurnAKeyIntoAMember()
    {
        var error = Assert.Throws<InvalidOperationException>(() => Read("""
            keys = d.DayID for d in selected day
            show sum(units by keys) by day
            """));
        Assert.Contains("member", error.Message, StringComparison.OrdinalIgnoreCase);
    }
}
