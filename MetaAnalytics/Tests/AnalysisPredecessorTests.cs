using MetaAnalytics.Core;
using MetaAnalytics.Script;
using MetaAnalytics.Script.Analysis.Query;

namespace MetaAnalytics.Tests;

public sealed class AnalysisPredecessorTests
{
    private static MetaAnalyticsModel Model()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportCode(model, """
            model Trial
            role year: Period
            input revenue: Number
            prior = revenue[year: previous(year)]
            earlier = prior[year: previous(year)]
            totals = { amount: revenue, overall: revenue[year: all] }
            before = totals[year: previous(year)]
            show before by year
            """);
        return model;
    }

    private static AnalysisData Data(params object[] keys) => new AnalysisData()
        .Table("years", "id", keys.Select(key => new object?[] { key }).ToArray()).Role("year", "years")
        .Table("sales", "id year revenue", [1, 2019, 15], [2, 2020, 88], [3, 2025, 42])
        .Link("sales", "year", "year")
        .Sum("revenue", "sales");

    private static void SameCells(AnalysisQuery expected, AnalysisQuery actual)
    {
        Assert.Equal(expected.Dax(), actual.Dax());
        Assert.Equal(expected.Mdx("Trial"), actual.Mdx("Trial"));
    }

    [Fact]
    public void PreviousUsesTheWholeOrderedDomainEvenAcrossGapsAndOutsideTheSelection()
    {
        var model = Model();
        var data = Data(2019, 2025, 2020).At("year", 2025).Selected("year", 2025);
        SameCells(AnalysisQuery.Select(model, data, "2020", "2019"),
            AnalysisQuery.Select(model, data, "previous(year)", "previous(year)[year: previous(year)]"));
        SameCells(AnalysisQuery.Select(model, Data(2019, 2020, 2025).At("year", 2025), "prior", "earlier"),
            AnalysisQuery.Select(model, data, "prior", "earlier"));
    }

    [Fact]
    public void PreviousCanAddressAMemberWithoutSales()
    {
        var model = Model();
        var data = Data(2024, 2020, 2025, 2019).At("year", 2025)
            .Table("emptySales", "id year revenue").Link("emptySales", "year", "year")
            .Sum("noSales", "emptySales", "revenue");
        SameCells(AnalysisQuery.Select(model, data, "2024", "noSales"),
            AnalysisQuery.Select(model, data, "previous(year)", "prior"));
    }

    [Fact]
    public void ReportOrderingChangesTheAnchorExpressionButNotItsPredecessors()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportCode(model, """
            model Trial
            role year: Period
            prior = previous(year).caption
            show prior by year order year by year desc
            """);
        var data = new AnalysisData()
            .Table("years", "id caption", [2025, "latest"], [2019, "first"], [2020, "second"])
            .Role("year", "years");
        var report = AnalysisQuery.Report(model, data);
        foreach (var text in new[] { report.Dax(), report.Mdx("Trial") })
        {
            Assert.Contains("\"first\"", text);
            Assert.Contains("\"second\"", text);
            Assert.DoesNotContain("\"latest\"", text);
        }
    }

    [Fact]
    public void NoPredecessorBlanksTheWholeReadingEvenWhenItClearsTheYear()
    {
        var model = Model();
        var data = Data(2019, 2020, 2025).At("year", 2019);
        SameCells(AnalysisQuery.Select(model, data, "missing", "missing", "missing"),
            AnalysisQuery.Select(model, data, "previous(year)", "before"));
        var report = AnalysisQuery.Report(model, data);
        Assert.Equal(12, report.Columns.Count);
    }

    [Fact]
    public void AResetDoesNotSupplyASingleCurrentYear()
    {
        var data = Data(2019, 2020, 2025).At("year", 2025);
        var error = Assert.Throws<InvalidOperationException>(() =>
            AnalysisQuery.Select(Model(), data, "prior[year: all]"));
        Assert.Contains("one current member", error.Message);
    }

    [Fact]
    public void DateValuesAreNotOrderedIntegerIdentities()
    {
        var first = new DateOnly(2024, 1, 1);
        var data = new AnalysisData().Table("years", "id", [first], [first.AddDays(1)])
            .Role("year", "years").At("year", first.AddDays(1))
            .Link("sales", "year", "year")
            .Table("sales", "id year revenue", [1, first, 15]).Sum("revenue", "sales");
        var error = Assert.Throws<InvalidOperationException>(() => AnalysisQuery.Select(Model(), data, "prior"));
        Assert.Contains("ordered integer key", error.Message);
    }
}
