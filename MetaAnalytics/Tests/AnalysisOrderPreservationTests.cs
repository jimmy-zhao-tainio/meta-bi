using MetaAnalytics.Core;
using MetaAnalytics.Script;
using MetaAnalytics.Script.Analysis.Query;

namespace MetaAnalytics.Tests;

public sealed class AnalysisOrderPreservationTests
{
    private static AnalysisQuery Read(string expression)
    {
        var m = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportCode(m, """
            model Compare
            role day: Day
            input units: Number
            days = selected day
            ranked = days ordered by units desc
            rest = ranked where units < 5
            eligible = days where units < 5
            reordered = eligible ordered by units desc
            """);
        var data = new AnalysisData().Table("sales", "id day amount", [11,1,2], [12,2,7], [13,3,4])
            .Sum("units","sales","amount").Role("day","dates").At("day",3)
            .Link("sales","day","day")
            .Table("dates","id",[1],[2],[3]);
        return AnalysisQuery.Select(m, data, expression);
    }

    private static void Same(string expected, string actual)
    {
        var a = Read(expected);
        var b = Read(actual);
        Assert.Equal(a.Dax(), b.Dax());
        Assert.Equal(a.Mdx("Compare"), b.Mdx("Compare"));
    }

    [Theory]
    [InlineData("first")]
    [InlineData("last")]
    public void ReadingEachMemberPreservesTheOrderingOfThePopulation(string pick) =>
        Same($"{pick}(units[day:d] for d in ranked)", $"{pick}(units by ranked)");

    [Theory]
    [InlineData("first(rest)")]
    [InlineData("last(rest)")]
    [InlineData("position(rest)")]
    [InlineData("units[at(rest,1)]")]
    [InlineData("units[rest + 1]")]
    [InlineData("first(rest[0..+1 relative])")]
    public void PositionsAfterFilteringAreRelativeToTheSurvivors(string expression) =>
        Same(expression.Replace("rest", "reordered"), expression);

    [Fact]
    public void FilteringKeepsTheOriginalCompetitivePlace()
    {
        // Day three was second. It is first among the survivors.
        Assert.NotEqual(Read("place(reordered)").Dax(), Read("place(rest)").Dax());
        Assert.NotEqual(Read("place(reordered)").Mdx("Compare"), Read("place(rest)").Mdx("Compare"));
    }

    [Theory]
    [InlineData("place(days)")]
    [InlineData("position(days)")]
    [InlineData("count(days[1..2])")]
    [InlineData("first(ranked union reordered)")]
    [InlineData("first(units by (ranked union reordered))")]
    [InlineData("first(d for d in (ranked union reordered))")]
    [InlineData("position(ranked union reordered)")]
    public void PositionalReadingsNeedOneOrder(string expression) =>
        Assert.Contains("order", Assert.Throws<InvalidOperationException>(() => Read(expression)).Message);

    [Fact]
    public void ACombinedPopulationCanBeOrderedAgain() =>
        Read("first((ranked union reordered) ordered by units desc)");
}
