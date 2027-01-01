using MetaAnalytics.Core;
using MetaAnalytics.Script;

namespace MetaAnalytics.Tests;

public sealed class AnalysisIterationTests
{
    private static MeasureReport Project(string body, ReportBindings? bindings = null)
    {
        var m = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportCode(m, $$"""
            model Compare
            stored {
                domain Day(key DayID: Int32)
                role reading: Day
                source Observation(key id: Int32, posted: Day, amount: Int64) by reading = posted
                units = sum(Observation.amount)
            }
            role day: Day
            input units: Number
            {{body}}
            """);
        var workspace = new MetaAnalyticsWorkspaceBinding().Write(m, AnalyticsModels.LoadContract());
        return Assert.Single(AnalysisConversion.Project(workspace, bindings ?? new([], [])).Reports);
    }

    [Fact]
    public void LocalTraversalKeepsTheOuterReadingUntilExplicitlyMoved()
    {
        var report = Project("""
            fixedReading = sum(units for d in selected day)
            moved = sum(units[day: d] for d in selected day)
            analytical = sum(units by selected day)
            show fixedReading, moved, analytical by day
            """);
        MemberExpression Column(int n) => Assert.IsType<ExpressionColumn>(report.Columns[n]).Expression;
        var capture = Assert.IsType<LetValue>(Column(0));
        var mapped = Assert.IsType<SetReading>(capture.Body);
        Assert.Equal(SetOperation.Sum, mapped.Operation);
        Assert.Equal(new SelectedMembers(report.KeyAttributeId), mapped.Source);
        Assert.Same(capture.Slot, Assert.IsType<LocalValue>(mapped.Operand).Slot);
        var moved = Assert.IsType<SetReading>(Column(1));
        Assert.Equal(capture.Argument, moved.Operand);
        Assert.Equal(Column(2), moved);
    }

    [Fact]
    public void IdentityMappingPreservesTheMemberViewButDoesNotMoveTheOuterReading()
    {
        var report = Project("""
            days = selected day
            copy = d for d in days
            original = sum(units by days)
            reused = sum(units by copy)
            repeated = sum(units for d in copy)
            show original, reused, repeated by day
            """);
        MemberExpression Column(int n) => Assert.IsType<ExpressionColumn>(report.Columns[n]).Expression;
        var original = Assert.IsType<SetReading>(Column(0));
        Assert.Equal(original, Column(1));
        var capture = Assert.IsType<LetValue>(Column(2));
        Assert.Equal(original.Source, Assert.IsType<SetReading>(capture.Body).Source);
        Assert.Equal(original.Operand, capture.Argument);
    }

    [Fact]
    public void OnlyTheExplicitlyMovedOperandFollowsTheLocalMember()
    {
        var report = Project("""
            changed = sum(units - units[day: d] for d in selected day)
            show changed by day
            """);
        var capture = Assert.IsType<LetValue>(Assert.IsType<ExpressionColumn>(Assert.Single(report.Columns)).Expression);
        var difference = Assert.IsType<MemberArithmetic>(Assert.IsType<SetReading>(capture.Body).Operand);
        Assert.Same(capture.Slot, Assert.IsType<LocalValue>(difference.Left).Slot);
        Assert.Equal(capture.Argument, difference.Right);
    }

    [Theory]
    [InlineData("show units[day: baseline] by day", "axis")]
    [InlineData("show units by day across day", "distinct")]
    [InlineData("show units[day: baseline] by baseline across baseline", "distinct")]
    public void SubstitutionRequiresItsOwnCoordinateAndReportAxesMustDiffer(string report, string diagnostic)
    {
        var error = Assert.Throws<InvalidOperationException>(() =>
            Project("role baseline: Day\n" + report, new([], [new("baseline", "BaselineDays")])));
        Assert.Contains(diagnostic, error.Message);
    }

    [Fact]
    public void ExplicitSubstitutionReachesTheEnclosingReadingBeforeTraversal()
    {
        var report = Project("""
            role baseline: Day
            x = sum(units for d in selected day)
            show x[day: baseline] by baseline across day
            """, new([], [new("baseline", "BaselineDays")]));
        var capture = Assert.IsType<LetValue>(Assert.IsType<ExpressionColumn>(Assert.Single(report.Columns)).Expression);
        var reference = Assert.IsType<BoundReading>(capture.Argument);
        Assert.Equal(new ReferenceKey(report.Across!.KeyAttributeId, report.KeyAttributeId),
            Assert.Single(reference.Coordinates));
        var body = Assert.IsType<SetReading>(capture.Body);
        Assert.Equal(new SelectedMembers(report.Across.KeyAttributeId), body.Source);
        Assert.Same(capture.Slot, Assert.IsType<LocalValue>(body.Operand).Slot);
    }

    [Theory]
    [InlineData("units")]
    [InlineData("units + units[day: all]")]
    public void ASourceWithoutAPathDoesNotImplicitlyBecomeIndependent(string reading)
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportCode(model, $$"""
            model Compare
            stored {
                domain Day(key DayID: Int32)
                domain Region(key RegionID: Int32)
                role reading: Day
                role salesRegion: Region
                source Observation(key id: Int32, posted: Day, amount: Int64) by reading = posted
                source Forecast(key id: Int32, place: Region) by salesRegion = place
                units = sum(Observation.amount)
            }
            role day: Day
            role region: Region
            show {{reading}} by day across region
            """);
        var workspace = new MetaAnalyticsWorkspaceBinding().Write(model, AnalyticsModels.LoadContract());
        var error = Assert.Throws<InvalidOperationException>(() => AnalysisConversion.Project(workspace));
        Assert.Contains("direct path", error.Message);
    }

    [Fact]
    public void ADisconnectedComparisonCanAlsoDisplayItsUnchangedControl()
    {
        var report = Project("""
            role baseline: Day
            compare(measure x) = x - x[day: baseline]
            show units, compare(units) by baseline across day
            """, new([], [new("baseline", "BaselineDays")]));
        var measure = Assert.IsType<MeasureColumn>(report.Columns[0]);
        var difference = Assert.IsType<MemberArithmetic>(Assert.IsType<ExpressionColumn>(report.Columns[1]).Expression);
        Assert.Equal(measure.MeasureId, Assert.IsType<MemberReading>(difference.Left).MeasureId);
        var reference = Assert.IsType<BoundReading>(difference.Right);
        Assert.Equal(measure.MeasureId, reference.MeasureId);
        Assert.Equal(new ReferenceKey(report.Across!.KeyAttributeId, report.KeyAttributeId),
            Assert.Single(reference.Coordinates));
    }
}
