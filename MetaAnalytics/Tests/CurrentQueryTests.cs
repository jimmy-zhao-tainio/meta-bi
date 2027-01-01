using MetaAnalytics.Core;
using MetaAnalytics.Script;
using MetaAnalytics.Script.Analysis.Query;

namespace MetaAnalytics.Tests;

public sealed class CurrentQueryTests
{
    private static MetaAnalyticsModel Model()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportCode(model, """
            model Trial
            role shop: Shop
            here = one(current(shop))
            chosen = selected shop where shop = 2
            show here by shop total
            """);
        return model;
    }

    private static AnalysisData Data() => new AnalysisData()
        .Table("shops", "id", [1], [2], [3]).Role("shop", "shops")
        .Table("orders", "id shop", [7, 1]).Link("orders", "shop", "shop");

    private static void SameCells(AnalysisQuery expected, AnalysisQuery actual)
    {
        Assert.Equal(expected.Dax(), actual.Dax());
        Assert.Equal(expected.Mdx("Trial"), actual.Mdx("Trial"));
    }

    [Fact]
    public void DetailKeepsEvenMembersWithoutOrdersAndTheTotalReturnsToTheSelection()
    {
        var model = Model();
        var data = Data();
        SameCells(AnalysisQuery.Select(model, data,
            "true", "1", "one(selected shop where shop = 1)",
            "true", "2", "one(selected shop where shop = 2)",
            "true", "3", "one(selected shop where shop = 3)",
            "true", "missing", "one(selected shop)"),
            AnalysisQuery.Report(model, data));
    }

    [Fact]
    public void AReplacementCanReachBeyondTheOriginalSelectionWithoutChangingIt()
    {
        var model = Model();
        var data = Data().Selected("shop", 1).At("shop", 3);
        SameCells(AnalysisQuery.Select(model, Data(),
            "one(selected shop where shop = 3)",
            "one(selected shop where shop = 2)",
            "count(selected shop)",
            "one((selected shop where shop = 3) except (selected shop where shop = 1))"),
            AnalysisQuery.Select(model, data,
                "here", "here[shop: 2]", "count(current(shop))[shop: all]",
                "one(current(shop) except selected shop)"));
        SameCells(AnalysisQuery.Select(model, data, "one(selected shop)"),
            AnalysisQuery.Select(model, data, "here[shop: selected]"));
    }

    [Fact]
    public void SetFiltersReplaceTheCoordinateAndIteratorsSupplyTheirOwnMembers()
    {
        var model = Model();
        var data = Data().At("shop", 3);
        SameCells(AnalysisQuery.Select(model, data, "one(chosen)", "one(chosen)",
                "sum(one(selected shop where shop = member) for member in selected shop)"),
            AnalysisQuery.Select(model, data,
                "here[shop: chosen]", "here[chosen]", "sum(here by shop)[shop: chosen]"));
    }

    [Theory]
    [InlineData("current()")]
    [InlineData("current(shop, shop)")]
    [InlineData("current(role: shop)")]
    [InlineData("current(2)")]
    [InlineData("current(orders)")]
    public void DirectQueriesRequireOneBoundRole(string expression)
    {
        Assert.Throws<InvalidOperationException>(() => AnalysisQuery.Select(Model(), Data(), $"count({expression})"));
    }
}
