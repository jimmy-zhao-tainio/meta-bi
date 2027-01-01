using MetaAnalytics.Core;
using MetaAnalytics.Script;
using MetaAnalytics.Script.Analysis.Query;

namespace MetaAnalytics.Tests;

public sealed class FrameQueryTests
{
    private static MetaAnalyticsModel Model(string body)
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportCode(model, $"""
            model Trial
            role shop: Shop
            role region: Region
            input revenue: Number
            input orders: Orders
            input invoices: Invoices
            {body}
            """);
        return model;
    }

    private static AnalysisData Data() => new AnalysisData()
        .Table("shops", "id", [1], [2]).Role("shop", "shops")
        .Table("regions", "id", [3]).Role("region", "regions")
        .Table("orders", "id shop revenue", [1, 1, 10], [2, 2, 30]).Sum("revenue", "orders")
        .Link("orders", "shop", "shop")
        .Table("invoices", "id issuer");

    // Compare the entire finite projection. Native evaluation happens separately.
    private static void SameCells(AnalysisQuery expected, AnalysisQuery actual)
    {
        Assert.Equal(expected.Dax(), actual.Dax());
        Assert.Equal(expected.Mdx("Trial"), actual.Mdx("Trial"));
    }

    [Fact]
    public void NamedArgumentsUseTheDeclaredBindingModeAcrossCalls()
    {
        var model = Model("""
            move(measure x) = x[shop: 2]
            hold(value x) = move(x)
            compare(measure x, Value y) = { fixed: hold(y), fresh: move(x) }
            answer = compare(y: revenue + 1, x: revenue)
            """);
        var data = Data().At("shop", 1);
        SameCells(AnalysisQuery.Select(model, data, "revenue + 1", "revenue[shop: 2]"),
            AnalysisQuery.Select(model, data, "answer"));
    }

    [Fact]
    public void IterationKeepsTheCapturedAmountAndMembershipEvenWhenNamesOverlap()
    {
        var model = Model("""
            repeat(value revenue) = sum(revenue by shop)
            refresh(measure revenue) = sum(revenue by shop)
            visit(value shop) = sum(1 by shop)
            reread(set shops) = one(shops)[shop: 2]
            keepMembers(shops: Value) = reread(shops)
            """);
        var data = Data().At("shop", 1);
        SameCells(AnalysisQuery.Select(model, data,
                "sum(revenue[shop: 1] by shop)", "sum(revenue by shop)",
                "sum(1 by (selected shop where shop = 1))",
                "one(selected shop where shop = 1)", "one(selected shop where shop = 2)"),
            AnalysisQuery.Select(model, data,
                "repeat(revenue)", "refresh(revenue)", "visit(current(shop))",
                "keepMembers(current(shop))", "reread(current(shop))"));
    }

    [Theory]
    [InlineData("take")]
    [InlineData("take(1)")]
    [InlineData("take(1, 2, 3)")]
    [InlineData("take(x: 1, x: 2)")]
    [InlineData("take(y: 1, 2)")]
    [InlineData("take(z: 1, y: 2)")]
    [InlineData("take(unknown, 2)")]
    [InlineData("take({ amount: 1 }, 2)")]
    [InlineData("take(orders, 2)")]
    [InlineData("take(\"text\", 2)")]
    [InlineData("take(if revenue > 0 then 1 else text(2), 2)")]
    public void DirectCallsValidateEvenUnusedCapturedArguments(string expression)
    {
        var model = Model("take(value x, measure y) = y");
        Assert.Throws<InvalidOperationException>(() => AnalysisQuery.Select(model, Data(), expression));
    }

    [Fact]
    public void AnExplicitSetIsARestrictionEvenWhenItContainsEveryMember()
    {
        var model = Model("""
            direct = filtered(shop)
            propagated = filtered(orders)
            whole = selected shop
            """);
        var baseline = Data();
        SameCells(AnalysisQuery.Select(model, baseline, "false", "true", "true", "true", "false"),
            AnalysisQuery.Select(model, baseline, "direct", "direct[shop: whole]", "direct[whole]",
                "propagated[shop: 1]", "propagated[region: 3]"));

        foreach (var data in new[] { Data().Selected("shop", 1, 2), Data().Selected("shop") })
            SameCells(AnalysisQuery.Select(model, data, "true", "true", "false", "false", "true"),
                AnalysisQuery.Select(model, data, "direct", "propagated", "direct[shop: all]",
                    "propagated[shop: all]", "propagated[shop: selected][shop: all]"));
    }

    [Fact]
    public void FactFiltersFollowTheActiveRouteWithoutRequiringRows()
    {
        var model = Model("restricted = filtered(invoices)");
        var data = Data().At("shop", 1);
        SameCells(AnalysisQuery.Select(model, data, "false", "true"),
            AnalysisQuery.Select(model, data, "restricted", "restricted[shop via invoices.issuer]"));
        data.Link("invoices", "shop", "issuer");
        SameCells(AnalysisQuery.Select(model, data, "true", "false", "false"),
            AnalysisQuery.Select(model, data, "restricted", "restricted[shop: all]", "restricted[shop: selected]"));
    }

    [Fact]
    public void DetailAndIterationRestrictTheRoleButTheTotalIsUnfiltered()
    {
        var model = Model("show filtered(shop), filtered(orders) by shop total");
        var data = Data();
        SameCells(AnalysisQuery.Select(model, data,
                "true", "1", "true", "true", "true", "2", "true", "true", "true", "missing", "false", "false"),
            AnalysisQuery.Report(model, data));
        SameCells(AnalysisQuery.Select(model, data, "sum(true by shop)"),
            AnalysisQuery.Select(model, data, "sum(filtered(orders) by shop)"));
    }

    [Fact]
    public void AnAuthoredFilteredFunctionKeepsItsMeaning()
    {
        var model = Model("filtered(value x) = x + 1\nanswer = filtered(7)");
        var data = Data();
        SameCells(AnalysisQuery.Select(model, data, "7 + 1"), AnalysisQuery.Select(model, data, "answer"));
    }

    [Theory]
    [InlineData("filtered()")]
    [InlineData("filtered(role: shop)")]
    [InlineData("filtered(shop, orders)")]
    [InlineData("filtered(revenue)")]
    [InlineData("filtered(shops)")]
    [InlineData("filtered(1)")]
    public void FilterObservationRequiresARoleOrExplicitFactInput(string expression)
    {
        Assert.Throws<InvalidOperationException>(() => AnalysisQuery.Select(Model("x = 0"), Data(), expression));
    }
}
