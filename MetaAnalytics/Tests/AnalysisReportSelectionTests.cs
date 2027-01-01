using MetaAnalytics.Core;
using MetaAnalytics.Script;

namespace MetaAnalytics.Tests;

public sealed class AnalysisReportSelectionTests
{
    private static MeasureReport Project(string body)
    {
        var m = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportCode(m, $$"""
            model Compare
            stored {
                domain Day(key DayID: Int32)
                role reading: Day
                source Observation(key id: Int32, taken: Day, amount: Int64) by reading = taken
                units = sum(Observation.amount)
            }
            role day: Day
            role baseline: Day
            input units: Number
            {{body}}
            """);
        var ws = new MetaAnalyticsWorkspaceBinding().Write(m, AnalyticsModels.LoadContract());
        return Assert.Single(AnalysisConversion.Project(ws, new([], [new("baseline","BaselineDays")])).Reports);
    }

    [Theory]
    [InlineData("days = selected day\nshow units by days")]
    [InlineData("show units by selected day")]
    public void ASelectionRetainsItsRole(string body)
    {
        var report = Project(body);
        Assert.Equal("day", report.Rows!.Name);
        Assert.Equal(Project("show units by day").KeyAttributeId, report.KeyAttributeId);
    }

    [Theory]
    [InlineData("days = selected day\nhigh = days where units > 5\nshow units by high")]
    [InlineData("show units by (selected day where units > 5)")]
    public void FilteringRetainsTheRoleAndPredicate(string body)
    {
        var report = Project(body);
        Assert.Equal("day", report.Rows!.Name);
        var cut = Assert.IsType<MatchingMembers>(report.RestrictRows);
        Assert.Equal(report.KeyAttributeId, Assert.IsType<SelectedMembers>(cut.Source).KeyId);
        Assert.Equal(Project("days = selected day\nhigh = days where units > 5\nshow units by day in high").RestrictRows, cut);
    }

    [Theory]
    [InlineData("other = selected baseline\nshow units by day across other")]
    [InlineData("show units by day across selected baseline")]
    [InlineData("days = selected day\nother = selected baseline\nshow units by days across other")]
    public void AcrossUsesTheOriginalIndependentRole(string body)
    {
        var report = Project(body);
        Assert.Equal("day", report.Rows!.Name);
        Assert.Equal("baseline", report.Across!.Name);
        Assert.NotEqual(report.KeyAttributeId, report.Across.KeyAttributeId);
    }

    [Fact]
    public void NestedSelectionKeepsItsOwnRole()
    {
        var report = Project("other = selected baseline\nshow units by day, other");
        Assert.Equal("baseline", Assert.Single(report.AdditionalRows).Name);
    }

    [Fact]
    public void RankingKeepsTheScoreAndTiePolicy()
    {
        var report = Project("leaders = top 2 day by units with ties\nshow units by leaders");
        var rank = Assert.IsType<ReportRanking>(report.RestrictRows);
        Assert.Equal(report.KeyAttributeId, rank.KeyId);
        Assert.Equal(2, rank.Count);
        Assert.True(rank.WithTies);
        Assert.Equal(Assert.IsType<MeasureColumn>(Assert.Single(report.Columns)).MeasureId, rank.ScoreId);
    }

    [Theory]
    [InlineData("show units by day across baseline in current(day)")]
    [InlineData("show units by day, baseline in current(day)")]
    public void ReassigningAnActiveParentKeepsItsCurrentMember(string body)
    {
        var report = Project(body);
        var axis = Assert.Single(report.Axes.Skip(1));
        var cut = Assert.IsType<MemberIntersection>(axis.Population);
        Assert.Equal(new SelectedMembers(axis.KeyAttributeId), cut.Left);
        Assert.Equal(new CurrentMembers(report.KeyAttributeId), Assert.IsType<TransferredMembers>(cut.Right).Source);
    }

    [Theory]
    [InlineData("high = selected day where units > 5\nshow units by baseline across high")]
    [InlineData("show units by baseline across (selected day where units > 5)")]
    public void AcrossRetainsFiltersOnItsCandidates(string body)
    {
        var report = Project(body);
        Assert.Equal("day", report.Across!.Name);
        var cut = Assert.IsType<MatchingMembers>(report.Across.Population);
        Assert.Equal(report.Across.KeyAttributeId, Assert.IsType<SelectedMembers>(cut.Source).KeyId);
    }

    [Theory]
    [InlineData("show units by day across days")]
    [InlineData("show units by day, days")]
    public void AliasesCannotRepeatARole(string show)
    {
        var error = Assert.Throws<InvalidOperationException>(() => Project("days = selected day\n" + show));
        Assert.Contains("distinct", error.Message);
    }

    [Fact]
    public void MixedSelectionRequiresAnExplicitRole()
    {
        const string pool = "pool = (selected day) union (selected baseline)\n";
        var error = Assert.Throws<InvalidOperationException>(() => Project(pool + "show units by pool"));
        Assert.Contains("role", error.Message);
        var report = Project(pool + "show units by day in pool");
        Assert.Equal("day", report.Rows!.Name);
        Assert.IsType<MemberIntersection>(report.RestrictRows);
    }
}
