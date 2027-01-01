using MetaAnalytics.Core;
using MetaAnalytics.Script;

namespace MetaAnalytics.Tests;

public sealed class AnalysisPopulationTests
{
    private static MeasureReport Project(string readings, string axis = "day", string definitions = "",
        params RoleSelection[] selections)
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
            a = selected day
            b = selected baseline
            c = a union b
            {{definitions}}
            show {{readings}} by {{axis}}
            """);
        var ws = new MetaAnalyticsWorkspaceBinding().Write(m, AnalyticsModels.LoadContract());
        return Assert.Single(AnalysisConversion.Project(ws, new([], [new("baseline","BaselineDays")])
            { RoleSelections = selections }).Reports);
    }

    [Fact]
    public void ASelectionMustNeverSilentlyDisappearFromTheReading()
    {
        var error = Assert.Throws<InvalidOperationException>(() =>
            Project("count(c), units", "baseline", selections: [new("day", [2])]));
        Assert.Contains("day", error.Message);
    }

    [Fact]
    public void ASharedPopulationCannotImplyACoordinate()
    {
        Assert.Contains("role", Assert.Throws<InvalidOperationException>(() => Project("sum(units by c)")).Message);
        Assert.Contains("role", Assert.Throws<InvalidOperationException>(() =>
            Project("bad(c)", definitions: "bad(value items) = sum(units by items)")).Message);
    }

    [Fact]
    public void SavingMembersRetainsTheUnionAndTheCallerChoosesTheTarget()
    {
        var report = Project("visitAll(c)", definitions:
            "visitAll(value pool) = sum(units[day:d] for d in pool)");
        var capture = Assert.IsType<LetMembers>(Assert.IsType<ExpressionColumn>(Assert.Single(report.Columns)).Expression);
        Assert.IsType<MemberUnion>(capture.Argument);
        var visit = Assert.IsType<SetReading>(capture.Body);
        var transfer = Assert.IsType<TransferredMembers>(visit.Source);
        Assert.Same(capture.Slot, Assert.IsType<LocalMembers>(transfer.Source).Slot);
        Assert.Equal(report.KeyAttributeId,transfer.KeyId);
    }

    [Fact]
    public void ReturningASetOfDaysThroughARecordDoesNotPickARole()
    {
        const string definitions = """
            keep(Day d) = d
            entries = {item: keep(d)} for d in c
            copy = entries.item
            """;
        var error = Assert.Throws<InvalidOperationException>(() => Project("sum(units by copy)", definitions: definitions));
        Assert.Contains("role", error.Message);
        var report = Project("sum(units by day in copy), sum(units[day:d] for d in copy)", definitions: definitions);
        var sets = report.Columns.Cast<ExpressionColumn>().Select(c => Assert.IsType<SetReading>(c.Expression).Source).ToArray();
        Assert.IsType<MemberUnion>(Assert.IsType<MemberIntersection>(sets[0]).Right);
        Assert.IsType<MemberUnion>(sets[1]);
    }

    [Fact]
    public void EitherCoordinateCanConsumeTheSameUnion()
    {
        var report = Project("count(c), sum(units by day in c), sum(units by baseline in c), sum(units[day:d] for d in c)");
        SetReading Reading(int i) => Assert.IsType<SetReading>(
            Assert.IsType<ExpressionColumn>(report.Columns[i]).Expression);
        Assert.IsType<MemberUnion>(Reading(0).Source);
        var day = Assert.IsType<MemberIntersection>(Reading(1).Source);
        var baseline = Assert.IsType<MemberIntersection>(Reading(2).Source);
        Assert.Equal(report.KeyAttributeId, day.KeyId);
        Assert.NotEqual(day.KeyId, baseline.KeyId);
        Assert.IsType<MemberUnion>(Reading(3).Source);
        Assert.Equal(day.KeyId, Reading(3).Source.KeyId);
    }
}
