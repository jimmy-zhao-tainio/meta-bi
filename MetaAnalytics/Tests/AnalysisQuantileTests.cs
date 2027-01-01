using MetaAnalytics.Core;
using MetaAnalytics.Script;

namespace MetaAnalytics.Tests;

public sealed class AnalysisQuantileTests
{
    [Fact]
    public void ProbabilityAndDistributionRemainIndependentReadings()
    {
        var q = Assert.IsType<NormalQuantile>(Project("""
            curve = normal(draw.centre, draw.spread)
            answer = quantile(curve, draw.u)
            """));
        var ids = new[] { q.Centre, q.Spread, q.Probability }
            .Select(x => Assert.IsType<MemberAttribute>(x).AttributeId);
        Assert.Equal(3, ids.Distinct().Count());
    }

    [Fact]
    public void PercentagesAreFractionsOfTheLowerTail()
    {
        var q = Assert.IsType<NormalQuantile>(Project("answer = quantile(normal(0, 1), 95%)"));
        Assert.Equal(new MemberRatio(new MemberInteger(95), new MemberInteger(100)), q.Probability);
    }

    [Fact]
    public void QuantileIsStillAvailableAsAnAuthoredFunction()
    {
        var answer = Project("""
            quantile(measure x) = x
            answer = quantile(draw.u)
            """);
        Assert.IsType<MemberAttribute>(answer);
    }

    [Theory]
    [InlineData("quantile(draw.centre, draw.u)")]
    [InlineData("quantile(normal(0, 1), \"low\")")]
    [InlineData("quantile(normal(0, 1))")]
    public void RejectsWrongShape(string expression) =>
        Assert.Throws<InvalidOperationException>(() => Project($"answer = {expression}"));

    private static MemberExpression Project(string definitions)
    {
        var script = new AnalyticsScriptService();
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportApplication(model, """
            model Quantiles
            stored {
                domain Variate(key id: Int32, centre: Double, spread: Double, u: Double)
                role draw: Variate
                source Ledger(key id: Int32, item: Variate) by draw = item
                draws = count(Ledger.id)
            }
            """, $"""
            model Quantiles
            role draw: Variate
            {definitions}
            show answer by draw
            """);
        var input = new MetaAnalyticsWorkspaceBinding().Write(model, AnalyticsModels.LoadContract());
        var report = Assert.Single(AnalysisConversion.Project(input, new ReportBindings([], [])).Reports);
        return Assert.IsType<ExpressionColumn>(Assert.Single(report.Columns)).Expression;
    }
}
