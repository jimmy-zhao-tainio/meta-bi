using MetaAnalytics.Core;
using MetaAnalytics.Script;
using MetaAnalytics.Script.Analysis.Query;

namespace MetaAnalytics.Tests;

public sealed class GroupedQueryTests
{
    private static MetaAnalyticsModel Model(string report)
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportCode(model, $"""
            analysis Trial
            role region: Region
            role shop: Shop
            role year: Year
            role product: Product
            atShop = grouped(shop)
            flag = if atShop then 9 else 4
            {report}
            """);
        return model;
    }

    private static AnalysisData Data() => new AnalysisData()
        .Table("regions", "id", [2]).Role("region", "regions")
        .Table("shops", "id", [7]).Role("shop", "shops")
        .Table("years", "id", [2026]).Role("year", "years")
        .Table("products", "id", [1], [3]).Role("product", "products");

    private static void SameCells(AnalysisQuery expected, AnalysisQuery actual)
    {
        Assert.Equal(expected.Dax(), actual.Dax());
        Assert.Equal(expected.Mdx("Trial"), actual.Mdx("Trial"));
    }

    [Fact]
    public void SubtotalsDropOnlyTheRolledUpRolesEvenForASingleton()
    {
        var model = Model("""
            cleared = flag[shop: all]
            show grouped(region), atShop, grouped(year), grouped(product), cleared
                by region, shop across year subtotal region total
            """);
        var data = Data().At("shop", 7).At("product", 3);
        // The wire row starts with its inclusion flag, then the three keys.
        SameCells(AnalysisQuery.Select(model, data,
            "true", "2",       "7",       "2026", "true",  "true",  "true", "false", "9",
            "true", "2",       "missing", "2026", "true",  "false", "true", "false", "4",
            "true", "missing", "missing", "2026", "false", "false", "true", "false", "4"),
            AnalysisQuery.Report(model, data));
    }

    [Fact]
    public void SortingAndIteratingRetainTheDisplayedAxes()
    {
        var model = Model("""
            items = if grouped(product) then 1 else flag
            nested = sum(items by product)
            show nested, grouped(year) by shop across year order shop by shop desc
            show sum(9 by product), true by shop across year order shop by shop desc
            """);
        var data = Data();
        SameCells(AnalysisQuery.Report(model, data, 1), AnalysisQuery.Report(model, data));
    }

    [Fact]
    public void ASelectionCoordinateOrIteratorCannotIntroduceAReportGroup()
    {
        var model = Model("show flag by shop");
        var data = Data().Selected("shop", 7).At("shop", 7);
        SameCells(AnalysisQuery.Select(model, data, "false", "sum(4 by shop)"),
            AnalysisQuery.Select(model, data, "atShop", "sum(flag by shop)"));
    }

    [Fact]
    public void AnUnboundRoleIsDifferentFromAnUngroupedRole()
    {
        var model = Model("show flag by region");
        var data = new AnalysisData().Table("regions", "id", [2]).Role("region", "regions");
        var error = Assert.Throws<InvalidOperationException>(() => AnalysisQuery.Report(model, data));
        Assert.Contains("Missing role 'shop'", error.Message);
    }
}
