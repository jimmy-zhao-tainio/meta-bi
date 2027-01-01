using MetaAnalytics.Core;
using MetaAnalytics.Script;
using MetaAnalytics.Script.Analysis.Query;

namespace MetaAnalytics.Tests;

public sealed class AnalysisBindingScopeTests
{
    private static MetaAnalyticsModel Import(string body)
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportCode(model, "model Trial\n" + body);
        var binding = new MetaAnalyticsWorkspaceBinding();
        return binding.Read(binding.Write(model, AnalyticsModels.LoadContract()));
    }

    [Fact]
    public void AppendingADefinitionCannotChangeAnExistingReference()
    {
        var script = new AnalyticsScriptService();
        var model = Import("answer = missing");
        var before = script.ExportCode(model);
        Assert.Throws<InvalidOperationException>(() => script.ImportCode(model, "model Trial\nmissing = 42"));
        Assert.Equal(before, script.ExportCode(model));
        script.ImportCode(model, "model Trial\nother = 42");
        Assert.Same(Assert.Single(model.AnalysisIntrinsicList).AnalysisSymbol,
            Assert.Single(model.AnalysisReferenceList).AnalysisSymbol);
    }

    [Theory]
    [InlineData("top")]
    [InlineData("bottom")]
    public void AGrammarMarkerDoesNotDependOnTheDefinitionWithTheSameName(string rank)
    {
        var model = Import($"""
            role rider: Rider
            input points: Number
            leaders = {rank} 1 rider by points with ties
            ties = count(leaders)
            """);
        var symbol = Assert.Single(model.AnalysisIntrinsicList, i => i.AnalysisSymbol.Name == "ties").AnalysisSymbol;
        Assert.Same(symbol, Assert.Single(model.AnalysisReferenceList, r => r.AnalysisSymbol.Name == "ties").AnalysisSymbol);
        Assert.Contains("with ties", new AnalyticsScriptService().ExportCode(model));
    }

    [Fact]
    public void AggregationAndSamplingOptionsDoNotCaptureDefinitions()
    {
        var model = Import("""
            role shop: Shop
            input revenue: Number
            amount = revenue over shop sum
            sum = amount
            subset = sample 1 shop without replacement seed 12
            false = count(subset)
            """);
        foreach (var name in new[] { "sum", "false" })
        {
            var symbol = Assert.Single(model.AnalysisIntrinsicList, i => i.AnalysisSymbol.Name == name).AnalysisSymbol;
            Assert.Same(symbol, Assert.Single(model.AnalysisReferenceList, r => r.AnalysisSymbol.Name == name).AnalysisSymbol);
        }
    }

    private static AnalysisQuery Read(string body)
    {
        var model = Import("role shop: Shop\ninput revenue: Number\n" + body);
        var data = new AnalysisData().Table("shops", "id", [1], [2], [3]).Role("shop", "shops")
            .Table("orders", "id shop revenue", [1, 1, 20], [2, 2, 30], [3, 3, 50]).Sum("revenue", "orders")
            .Link("orders", "shop", "shop")
            .At("shop", 1).Selected("shop", 1, 2);
        return AnalysisQuery.Select(model, data, "answer");
    }

    // These are equivalences of the lowered expressions. Native values are checked separately.
    private static void SameExpression(AnalysisQuery expected, AnalysisQuery actual)
    {
        Assert.Equal(expected.Dax(), actual.Dax());
        Assert.Equal(expected.Mdx("Trial"), actual.Mdx("Trial"));
    }

    [Theory]
    [InlineData("all")]
    [InlineData("selected")]
    public void ASetParameterCanShareASpellingWithABuiltIn(string name)
    {
        AnalysisQuery Use(string parameter) => Read($"""
            use(set {parameter}) = revenue[shop: {parameter}]
            answer = use(top 1 shop by revenue with ties)
            """);
        SameExpression(Use("kept"), Use(name));
    }

    [Fact]
    public void ARecordFieldCanReevaluateItsSiblingAtAnotherCoordinate()
    {
        AnalysisQuery Fields(string source) => Read($$"""
            comparison(measure x) = {
                local: x
                market: {{source}}[shop: all]
            }
            answer = comparison(revenue)
            """);
        SameExpression(Fields("x"), Fields("local"));
    }

    [Fact]
    public void IterationReplacesAnEarlierFilterOnTheSameRole()
    {
        const string sum = "subtotal = sum(revenue by shop)\n";
        SameExpression(Read(sum + "answer = subtotal"), Read(sum + "answer = subtotal[shop: selected shop]"));
    }
}
