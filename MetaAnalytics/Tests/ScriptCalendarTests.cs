using Meta.Operations.Domain;
using MetaAnalytics.Script;
using MetaAnalytics.Core;

namespace MetaAnalytics.Tests;

public sealed class ScriptCalendarTests
{
    private readonly AnalyticsScriptService script = new();

    private const string Retail = """
        model Retail
        stored {
            domain Dates(key stamp: Date, fiscalMonth: Int32)
            role sold: Dates
            calendar `Fiscal year` on sold (Month = fiscalMonth, Day = stamp)
            source lines(d: Dates, quantity: Int64, amount: Decimal?) by sold = d
            units = sum(lines.quantity)
            sales = sum(known(lines.amount))

        """;

    [Fact]
    public void SeveralSourcesAndObservationsCanUseTheSameWindow()
    {
        var first = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(first, Retail + """
            averagePrice = proceeds / volume
            volume = units[toDate(`Fiscal year`.Month)]
            proceeds = sales[toDate(`Fiscal year`.Month)]
            opening = first(sales[toDate(`Fiscal year`.Month)])
            firstSale = first(known(sales[toDate(`Fiscal year`.Month)]))
            priorDay = sales[corresponding(`Fiscal year`.Month, -1)]
            """ + "\n}");

        var current = Assert.Single(first.CalendarToDateList);
        Assert.Equal("fiscalMonth", current.PeriodLevel.Attribute.Name);
        Assert.Equal("stamp", current.CalendarWindow.DayLevel.Attribute.Name);
        var prior = Assert.Single(first.CalendarPeriodList);
        Assert.Same(current.PeriodLevel, prior.PeriodLevel);
        Assert.Equal("-1", prior.Offset);
        Assert.Same(prior.CalendarDaySelection, Assert.Single(first.CorrespondingCalendarDayList).CalendarDaySelection);
        var price = Assert.Single(first.RatioMeasureList);
        CalendarMeasure Reading(Measure m) => Assert.Single(first.CalendarMeasureList, c => c.Measure == m);
        var revenue = Reading(price.NumeratorMeasure);
        var units = Reading(price.DenominatorMeasure);
        Assert.Equal("amount", revenue.SourceMeasure.SourceAttribute!.Name);
        Assert.Equal("quantity", units.SourceMeasure.SourceAttribute!.Name);
        Assert.Same(current.CalendarWindow, units.CalendarWindow);
        Assert.Same(units.CalendarWindow, revenue.CalendarWindow);
        Assert.Same(units.CalendarResult, Assert.Single(first.CalendarTotalList).CalendarResult);
        Assert.Same(revenue.CalendarResult, units.CalendarResult);
        Assert.Single(first.FirstCalendarDayList);
        Assert.Single(first.FirstPresentCalendarObservationList);

        var code = script.ExportCode(first);
        Assert.Contains("firstSale = first(known(sales[toDate(`Fiscal year`.Month)]))", code);
        var second = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(second, code);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(State(first), State(second)));
        Assert.Equal(code, script.ExportCode(second));
    }

    [Fact]
    public void CalendarScopeRetainsTheNamedRatioAndPublicCountAcrossAmendmentAndRoundTrip()
    {
        var first = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(first, Retail + """
            price = sales / units
            sizes = count(distinct(lines.quantity))
            """ + "\n}");
        script.ImportCode(first, """
            model Retail
            stored {
                monthPrice = price[toDate(`Fiscal year`.Month)]
                monthSizes = sizes[toDate(`Fiscal year`.Month)]
            }
            """);

        var price = Assert.Single(first.RatioMeasureList);
        var count = Assert.Single(first.MeasureArithmeticList);
        Assert.Equal("sizes", count.Measure.Name);
        Assert.Same(Assert.Single(first.TreatMissingOperandsAsZeroList).MissingOperandPolicy, count.MissingOperandPolicy);
        Assert.Equal(2, first.CalendarMeasureList.Count);
        var window = Assert.Single(first.CalendarToDateList).CalendarWindow;
        var link = Assert.Single(first.RelationshipList);
        Assert.All(first.CalendarMeasureList, c =>
        {
            Assert.Same(window, c.CalendarWindow);
            Assert.Same(link, c.Relationship);
        });
        Assert.Same(price.Measure, Assert.Single(first.CalendarMeasureList, c => c.Measure.Name == "monthPrice").SourceMeasure);
        Assert.Same(count.Measure, Assert.Single(first.CalendarMeasureList, c => c.Measure.Name == "monthSizes").SourceMeasure);

        var code = script.ExportCode(first);
        Assert.Contains("monthPrice = price[toDate(`Fiscal year`.Month)]", code);
        Assert.Contains("monthSizes = sizes[toDate(`Fiscal year`.Month)]", code);
        var second = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(second, code);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(State(first), State(second)));
    }

    [Fact]
    public void CalendarScopeRequiresTheSameFactTableAndAnActiveDayBinding()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(model, Retail + """
            source other(value: Decimal)
            price = sales / units
            otherPrice = sum(other.value) / sum(other.value)
            monthPrice = price[toDate(`Fiscal year`.Month)]
            """ + "\n}");
        var before = State(model);
        var error = Assert.Throws<InvalidOperationException>(() => script.ImportCode(model, """
            model Retail
            stored {
                invalid on other = price[toDate(`Fiscal year`.Month)]
            }
            """));
        Assert.Contains("same fact table", error.Message);
        var noPath = Assert.Throws<InvalidOperationException>(() => script.ImportCode(model, """
            model Retail
            stored {
                invalid = otherPrice[toDate(`Fiscal year`.Month)]
            }
            """));
        Assert.Contains("active regular key binding", noPath.Message);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(before, State(model)));

        Assert.Single(model.CalendarMeasureList).Measure.Table = Assert.Single(model.TableList, t => t.Name == "other");
        Assert.Throws<InvalidOperationException>(() => script.ExportCode(model));
    }

    [Theory]
    [InlineData("sales[toDate(absent.Month)]", "calendar")]
    [InlineData("sales[toDate(`Fiscal year`.Year)]", "level")]
    [InlineData("sales[toDate(`Fiscal year`.Day)]", "period")]
    [InlineData("sales[trailing(`Fiscal year`.Month, 5)]", "day")]
    [InlineData("sales[trailing(`Fiscal year`.Day, 0)]", "positive")]
    [InlineData("second[toDate(`Fiscal year`.Month)]", "cycle")]
    [InlineData("sales[period(`Fiscal year`.Month, -2147483648)]", "offset")]
    public void FailedAmendmentLeavesNoNewMeasureOrWindow(string body, string diagnostic)
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(model, Retail + "price = sales / units\n}");
        var before = State(model);
        var error = Assert.Throws<InvalidOperationException>(() => script.ImportCode(model,
            "model Retail\nstored {\nfirst = sales[trailing(`Fiscal year`.Day, 7)]\nsecond = " + body + "\n}"));
        Assert.Contains("line 4,", error.Message);
        Assert.Contains(diagnostic, error.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(before, State(model)));
    }

    [Fact]
    public void AuthorCanPublishACalendarBeforeTheFirstWindowIsDefined()
    {
        var first = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(first, Retail + "calendar = sales / units\n}");
        var code = script.ExportCode(first);
        Assert.Contains("calendar `Fiscal year` on dates (Month = fiscalMonth, Day = stamp)", code);
        Assert.Contains("calendar = sales / units", code);
        var saved = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(saved, code);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(State(first), State(saved)));
        script.ImportCode(saved, """
            model Retail
            stored {
                monthPrice = sales[toDate(`Fiscal year`.Month)] / units[toDate(`Fiscal year`.Month)]
            }
            """);
        Assert.Single(saved.CalendarWindowList);
        Assert.Contains("monthPrice = sales[toDate(`Fiscal year`.Month)] / units[toDate(`Fiscal year`.Month)]",
            script.ExportCode(saved));
    }

    [Theory]
    [InlineData("Month = fiscalMonth, Day = stamp", "Day = stamp, Month = fiscalMonth", "date key")]
    [InlineData("Month = fiscalMonth", "Month = month", "column")]
    [InlineData("fiscalMonth: Int32", "fiscalMonth: Text", "ordered")]
    public void InvalidLevelDeclarationsDoNotPublishPartOfACalendar(string from, string to, string diagnostic)
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        var error = Assert.Throws<InvalidOperationException>(() => script.ImportCode(model, Retail.Replace(from, to) + "}"));
        Assert.Contains(diagnostic, error.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Empty(model.AnalyticsModelList);
        Assert.Empty(model.HierarchyList);
    }

    [Fact]
    public void ExportRefusesAnAmbiguousWindow()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(model, Retail + "mtd = sales[toDate(`Fiscal year`.Month)]\n}");
        model.CalendarTrailingWindowList.Add(new()
            { Id = "ambiguous", CalendarWindow = Assert.Single(model.CalendarWindowList), DayCount = "7" });
        Assert.Throws<InvalidOperationException>(() => script.ExportCode(model));
    }

    private static InMemoryWorkspace State(MetaAnalyticsModel model) =>
        new MetaAnalyticsWorkspaceBinding().Write(model, AnalyticsModels.LoadContract());
}
