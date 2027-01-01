using MetaAnalytics.Core;
using MetaAnalytics.Script;

namespace MetaAnalytics.Tests;

public sealed class AnalysisDateScalarTests
{
    private static MeasureReport Project(string expression)
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportCode(model, $$"""
            model Clock
            stored {
                domain Dates(key Stamp: Date, Distance: Int32)
                role recorded: Dates
                source Events(key id: Int32, stamp: Dates, amount: Int64) by recorded = stamp
                volume = sum(Events.amount)
            }
            role day: Dates
            show {{expression}} by day
            """);
        var source = new MetaAnalyticsWorkspaceBinding().Write(model, AnalyticsModels.LoadContract());
        return Assert.Single(AnalysisConversion.Project(source, new ReportBindings([], [])).Reports);
    }

    [Fact]
    public void CalendarFunctionsComposeOnTheDayRoleWithoutChangingItsMeaning()
    {
        var report = Project("""
            year(day.Stamp), month(day.Stamp), day(day.Stamp),
            daysBetween(monthEnd(day.Stamp), monthStart(shiftMonths(day.Stamp, -1))),
            shiftMonths(day.Stamp, day.Distance)
            """);
        var key = new MemberAttribute(report.KeyAttributeId);
        CalendarScalar Read(int i) =>
            Assert.IsType<CalendarScalar>(Assert.IsType<ExpressionColumn>(report.Columns[i]).Expression);
        Assert.Equal(new CalendarScalar(CalendarFunction.Year, key), Read(0));
        Assert.Equal(new CalendarScalar(CalendarFunction.Month, key), Read(1));
        Assert.Equal(new CalendarScalar(CalendarFunction.Day, key), Read(2));
        var previous = new CalendarScalar(CalendarFunction.ShiftMonths, key, new MemberInteger(-1));
        Assert.Equal(new CalendarScalar(CalendarFunction.DaysBetween,
            new CalendarScalar(CalendarFunction.MonthEnd, key),
            new CalendarScalar(CalendarFunction.MonthStart, previous)), Read(3));
        Assert.Equal(CalendarFunction.ShiftMonths, Read(4).Function);
        Assert.NotEqual(key, Assert.IsType<MemberAttribute>(Read(4).Other));
    }

    [Fact]
    public void TheThirtiethCivilDayDoesNotRequireThirtyDimensionMembers()
    {
        var report = Project("at(monthStart(day.Stamp)..monthEnd(day.Stamp), 30)");
        var choice = Assert.IsType<MemberChoice>(Assert.IsType<ExpressionColumn>(Assert.Single(report.Columns)).Expression);
        var key = new MemberAttribute(report.KeyAttributeId);
        var start = new CalendarScalar(CalendarFunction.MonthStart, key);
        var end = new CalendarScalar(CalendarFunction.MonthEnd, key);
        var offset = new MemberInteger(29);
        Assert.Equal(new MemberChoice(new MemberFunction(ScalarFunction.LessOrEqual, offset,
            new CalendarScalar(CalendarFunction.DaysBetween, start, end)),
            new CalendarScalar(CalendarFunction.AddDays, start, offset), new MemberEmpty()), choice);
    }

    [Theory]
    [InlineData("at(day.Stamp..day.Stamp, 0)")]
    [InlineData("count(through(day.Distance))")]
    [InlineData("last(day.Stamp by selected day)")]
    [InlineData("year(day.Distance)")]
    [InlineData("monthEnd(year(day.Stamp))")]
    [InlineData("shiftMonths(day.Stamp, 1.5)")]
    [InlineData("shiftMonths(day.Stamp, day.Stamp)")]
    [InlineData("daysBetween(day.Stamp, 1)")]
    public void CalendarOperationsRequireTypedDatesAndExplicitOrder(string expression)
    {
        Assert.Throws<InvalidOperationException>(() => Project(expression));
    }
}
