using MetaAnalytics.Core;
using MetaAnalytics.Script;
using MetaAnalytics.Script.Analysis.Query;

namespace MetaAnalytics.Tests;

public sealed class AnalysisIterationQueryTests
{
    private static MetaAnalyticsModel Parse(string text)
    {
        var m = MetaAnalyticsModel.CreateEmpty();
        var script = new AnalyticsScriptService();
        script.ImportCode(m, text);
        var workspace = new MetaAnalyticsWorkspaceBinding();
        var saved = workspace.Read(workspace.Write(m, AnalyticsModels.LoadContract()));
        var round = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(round, script.ExportCode(saved));
        return round;
    }

    private static readonly Lazy<MetaAnalyticsModel> Calendar = new(() => Parse("""
        model Compare
        role day: Day
        role baseline: Day
        role period: Period
        input units: Number
        days = selected day
        copy = d for d in days
        pass(Day d) = d
        unpack(record row) = row.item
        passThrough = unpack({item: pass(d)}) for d in days
        numbers = d.id for d in days
        none = (selected baseline) where false
        left = days union none
        right = none union days
        repeatReading(value v) = sum(v by selected day)
        ranked = day ordered by units desc
        replica = d for d in ranked
        """));

    private static AnalysisData Readings(bool extra = false)
    {
        var data = new AnalysisData().Table("sales", "id day amount", [11,1,2],[12,2,7])
            .Sum("units","sales","amount").Role("day","dates").Independent("baseline","dates")
            .Link("sales","day","day")
            .Independent("period","dates").At("day",2);
        return extra ? data.Table("dates","id units",[1,100],[2,200]) : data.Table("dates","id",[1],[2]);
    }

    private static AnalysisQuery Read(string expression, bool extra = false) =>
        AnalysisQuery.Select(Calendar.Value, Readings(extra), expression);

    private static void Same(AnalysisQuery a, AnalysisQuery b)
    {
        Assert.Equal(a.Dax(), b.Dax());
        Assert.Equal(a.Mdx("Compare"), b.Mdx("Compare"));
    }

    [Fact]
    public void ForCapturesOnlyTheItemAndSubstitutionMovesTheReading()
    {
        Same(Read("repeatReading(units)"), Read("sum(units for d in days)"));
        Same(Read("sum(units by days)"), Read("sum(units[day: d] for d in days)"));
        Assert.NotEqual(Read("sum(units by days)").Dax(), Read("sum(units for d in days)").Dax());
    }

    [Theory]
    [InlineData("sum(units by days)")]
    [InlineData("sum(units for d in days)")]
    [InlineData("sum(units[day: d] for d in days)")]
    [InlineData("count(days where units > 5)")]
    public void AttributesCannotCaptureMeasureNames(string expression) =>
        Same(Read(expression), Read(expression, extra: true));

    [Theory]
    [InlineData("sum(units by days)", "sum(units by copy)")]
    [InlineData("sum(units by days)", "sum(units by passThrough)")]
    [InlineData("sum(units by none)", "sum(units by (pass(d) for d in none))")]
    [InlineData("count(days where units > 5)", "count(copy where units > 5)")]
    [InlineData("sum(units by day in days)", "sum(units by day in copy)")]
    [InlineData("position(ranked)", "position(replica)")]
    [InlineData("place(ranked)", "place(replica)")]
    public void IdentityPreservesTheMemberViewAndItsOrdering(string original,string mapped) =>
        Same(Read(original), Read(mapped));

    [Theory]
    [InlineData("left")]
    [InlineData("right")]
    public void ASharedDomainDoesNotChooseARelationship(string set)
    {
        foreach (var source in new[]{ $"sum(units by {set})", $"count({set} where units > 5)",
                     $"count(top 1 {set} by units with ties)", $"units[{set}]" })
            Assert.Contains("role", Assert.Throws<InvalidOperationException>(() => Read(source)).Message);
        Read($"sum(units for d in {set})");
        Read($"sum(units by day in {set})");
        Read($"sum(units by baseline in {set})");
    }

    [Fact]
    public void MemberCollectionsCannotAcquireRawKeysByUnion()
    {
        foreach (var set in new[] { "days union numbers", "numbers union days" })
            Assert.Contains("member", Assert.Throws<InvalidOperationException>(() => Read($"count({set})")).Message);
    }

    [Fact]
    public void SharedStorageDoesNotMakeTwoMemberTypesInterchangeable()
    {
        foreach (var expression in new[]{"count(days union selected period)", "sum(units by day in selected period)",
                     "sum(units[day: d] for d in selected period)", "units[day: selected period]"})
            Assert.Contains("domain",Assert.Throws<InvalidOperationException>(()=>Read(expression)).Message);
    }

    [Theory]
    [InlineData("day")]
    [InlineData("days")]
    public void OneCoordinateCannotVaryIndependentlyOfItself(string across)
    {
        var m = Parse($"""
            model Compare
            role day: Day
            input units: Number
            days = selected day
            show units by day across {across}
            """);
        Assert.Contains("distinct", Assert.Throws<InvalidOperationException>(() =>
            AnalysisQuery.Report(m, Readings())).Message);
    }

    [Fact]
    public void ARowFieldNeedsItsLocalNameAndAnOccurrenceHasACurrentPosition()
    {
        var model = Parse("""
            model Travel
            input stops: Stops
            input station: Station
            input arrival: Number
            input amount: Number
            journey = stops ordered by arrival
            """);
        var data = new AnalysisData().Table("stops","id arrival station amount",
            [11,30,"A",2],[12,10,"A",3],[13,20,"B",4]).Constant("amount",10);
        AnalysisQuery Select(string e) => AnalysisQuery.Select(model,data,e);
        Same(Select("sum(10 for s in journey)"), Select("sum(amount for s in journey)"));
        Same(Select("sum(stops.amount)"), Select("sum(s.amount for s in journey)"));
        Same(Select("sum(occurrence(station) for s in journey)"),
            Select("sum(occurrence(s.station) for s in journey)"));
    }
}
