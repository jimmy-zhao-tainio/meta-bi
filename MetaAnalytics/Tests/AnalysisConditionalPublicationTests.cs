using Meta.Operations.Domain;
using MetaAnalytics.Core;
using MetaAnalytics.Script;

namespace MetaAnalytics.Tests;

public sealed class AnalysisConditionalPublicationTests
{
    private static InMemoryWorkspace Source(string definition, string request = "")
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        var script = new AnalyticsScriptService();
        script.ImportApplication(model, """
            model Trial
            stored {
                domain Regions(key RegionKey: Int64)
                role region: Regions
                domain Batches(key BatchKey: Int32)
                role batch: Batches
                source lines(key id: Int64, RegionKey: Regions, BatchKey: Batches, amount: Decimal)
                    by region = RegionKey, batch = BatchKey
                revenue = sum(lines.amount)
            }
            """, $"""
            model Trial
            input revenue: Number
            role region: Regions
            role batch: Batches
            selectedAmount = revenue[region: selected]
            result = {definition}
            {request}
            """);
        return new MetaAnalyticsWorkspaceBinding().Write(model, AnalyticsModels.LoadContract());
    }

    [Theory]
    [InlineData("if selectedAmount > 0 then revenue / selectedAmount else missing")]
    [InlineData("if selectedAmount > revenue then missing else selectedAmount")]
    [InlineData("if revenue > 0 then selectedAmount else 0")]
    [InlineData("selectedAmount > 0")]
    public void ShowingRelatedOrUnrelatedValuesPreservesTheMeasureGraph(string definition)
    {
        var standalone = AnalysisConversion.ForConversion(Source(definition));
        var model = new MetaAnalyticsWorkspaceBinding().Read(standalone);
        Assert.Contains(model.ConditionalMeasureList, c => c.Measure.Name == "result");
        foreach (var request in new[] { "show result by region", "show revenue by batch" })
        {
            var projection = AnalysisConversion.Project(Source(definition, request));
            Assert.Null(InMemoryWorkspaceComparer.FindDifference(standalone, projection.Measures));
            var column = Assert.Single(Assert.Single(projection.Reports).Columns);
            if (request == "show revenue by batch")
                Assert.Equal(model.MeasureList.Single(m => m.Name == "revenue").Id, Assert.IsType<MeasureColumn>(column).MeasureId);
            else
                Assert.Equal("result", column.Label);
        }
    }

    [Theory]
    [InlineData("selectedAmount > 0")]
    [InlineData("revenue > 0")]
    public void NamingThePredicateKeepsItUsableInABranch(string test)
    {
        var formula = $"{test}\nanswer = if result then revenue / selectedAmount else missing";
        var standalone = AnalysisConversion.ForConversion(Source(formula));
        var published = new MetaAnalyticsWorkspaceBinding().Read(standalone);
        Assert.Contains(published.ConditionalMeasureList, c => c.Measure.Name == "answer");
        var report = AnalysisConversion.Project(Source(formula, "show answer by region"));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(standalone, report.Measures));
        Assert.Single(Assert.Single(report.Reports).Columns);
    }

    [Theory]
    [InlineData("missing", true)]
    [InlineData("revenue[region: all]", false)]
    public void TheReportKeepsBothCoordinatesAndOnlyLiteralMissingCanOmitABranch(string alternative, bool publishable)
    {
        var projection = AnalysisConversion.Project(Source(
            $"if selectedAmount > 0 then revenue else {alternative}", "show result by region"));
        var model = new MetaAnalyticsWorkspaceBinding().Read(projection.Measures);
        Assert.Equal(publishable, model.ConditionalMeasureList.Any(c => c.Measure.Name == "result"));
        var revenue = model.MeasureList.Single(m => m.Name == "revenue");
        var report = Assert.Single(projection.Reports);
        var column = Assert.IsType<ExpressionColumn>(Assert.Single(report.Columns));
        var choice = Assert.IsType<MemberChoice>(column.Expression);
        var test = Assert.IsType<MemberFunction>(choice.Test);
        Assert.Equal(ScalarFunction.Greater, test.Function);
        Assert.Equal(new MemberInteger(0), test.Other);
        AssertScope(test.Operand, MemberScope.Selection);
        Assert.Equal(new MemberReading(revenue.Id, MemberScope.Current), choice.Yes);
        if (publishable) Assert.IsType<MemberEmpty>(choice.No);
        else AssertScope(choice.No, MemberScope.EntireDomain);

        void AssertScope(MemberExpression value, MemberScope expected)
        {
            var read = Assert.IsType<BoundReading>(value);
            Assert.Equal(revenue.Id, read.MeasureId);
            Assert.Equal(new ResetKey(report.KeyAttributeId, expected), Assert.Single(read.Coordinates));
        }
    }
}
