using MetaAnalytics.Core;
using MetaAnalytics.Script;

namespace MetaAnalytics.Tests;

public sealed class AnalysisFactIterationTests
{
    private static AnalysisProjection Project(string body)
    {
        var service = new AnalyticsScriptService();
        var model = MetaAnalyticsModel.CreateEmpty();
        service.ImportCode(model, $$"""
            module Totals
            domain Line(key id: Int32, ref: Int32)
            domain Site(key id: Int32)
            role detailRow: Line
            role branch: Site
            source Sales(key id: Line, store: Site, amount: Int64, cost: Int64)
                by detailRow = id, branch = store
            total = sum(Sales.amount)

            analysis Totals
            role site: Site
            input sales: Sales
            input reference: Number
            input total: Number
            {{body}}
            """);
        var reloaded = MetaAnalyticsModel.CreateEmpty();
        service.ImportCode(reloaded, service.ExportCode(model));
        var source = new MetaAnalyticsWorkspaceBinding().Write(reloaded, AnalyticsModels.LoadContract());
        var bindings = new ReportBindings([new("reference", "sales", "ref")], [])
        {
            Facts = [new("sales", "Sales")], Members = [new("sales", "Line")]
        };
        return AnalysisConversion.Project(source, bindings);
    }

    [Theory]
    [InlineData("{ reference, site }", "reference", "site")]
    [InlineData("{ number: entry.reference, outlet: entry.site }", "number", "outlet")]
    public void DetailCanNameTheOccurrenceAndItsRelatedMembers(string record, string number, string outlet)
    {
        var p = Project($$"""
            detail total = {{record}} for entry in sales
            show total by site drill through detail
            """);
        var report = Assert.Single(p.Reports);
        var columns = report.Drill("total", 3).Columns;
        var m = new MetaAnalyticsWorkspaceBinding().Read(p.Measures);
        var field = Assert.IsType<MemberColumn>(columns[0]);
        Assert.Equal(number, field.Label);
        Assert.Equal("ref", m.AttributeList.Single(a => a.Id == field.AttributeId).Name);
        Assert.Equal(new RelatedKeyColumn(outlet, report.KeyAttributeId, report.Details.Single().CountId), columns[1]);
    }

    [Fact]
    public void AQualifiedDetailMustReferToTheDeclaredOccurrence()
    {
        Assert.Throws<InvalidOperationException>(() => Project("""
            detail total = { number: sales.reference } for entry in sales
            show total by site drill through detail
            """));
    }

    [Fact]
    public void RepeatingAnOuterReadingUsesTheNumberOfOccurrencesAndStaysMissingOnEmptyInput()
    {
        var p = Project("""
            repeated = sum(total for entry in sales)
            average = mean(total for entry in sales)
            show repeated, average by site
            """);
        var m = new MetaAnalyticsWorkspaceBinding().Read(p.Measures);
        Assert.Empty(m.RoleReductionList);
        var repeated = m.ConditionalMeasureList.Single(c => c.Measure.Name == "repeated");
        Assert.Null(repeated.WhenFalse);
        var product = m.MeasureArithmeticList.Single(a => a.Measure == repeated.WhenTrue);
        Assert.Contains(m.MultiplicationList, op => op.ArithmeticOperation == product.ArithmeticOperation);
        Assert.Equal("total", product.RightMeasure.Name);
        Assert.Same(repeated.MeasureComparison!.LeftMeasure, product.LeftMeasure);
        var count = m.MeasureArithmeticList.Single(a => a.Measure == product.LeftMeasure);
        Assert.Equal("id", count.LeftMeasure.SourceAttribute!.Name);
        Assert.Same(count.LeftMeasure.AggregateFunction, Assert.Single(m.CountAggregateFunctionList).AggregateFunction);
        var average = m.ConditionalMeasureList.Single(c => c.Measure.Name == "average");
        Assert.Same(product.RightMeasure, average.WhenTrue);
        Assert.Null(average.WhenFalse);
    }

    [Theory]
    [InlineData("total")]
    [InlineData("sum(sales.amount)")]
    public void TheReportedTotalIsOutsideTheRowReductionEvenWhenItReadsTheSameColumn(string denominator)
    {
        var p = Project($$"""
            shares = sum(entry.amount / {{denominator}} for entry in sales)
            show shares by site
            """);
        var m = new MetaAnalyticsWorkspaceBinding().Read(p.Measures);
        var ratio = Assert.Single(m.RatioMeasureList);
        Assert.Equal("shares", ratio.Measure.Name);
        Assert.Equal("amount", ratio.DenominatorMeasure.SourceAttribute!.Name);
        if (denominator == "total") Assert.Equal("total", ratio.DenominatorMeasure.Name);
        var sum = Assert.Single(m.RoleReductionList).RoleReading;
        Assert.Same(sum.Measure, ratio.NumeratorMeasure);
        Assert.Equal("amount", sum.SourceMeasure.SourceAttribute!.Name);
    }

    [Theory]
    [InlineData("entry.amount / (entry.cost + total)")]
    [InlineData("(entry.amount over site sum)")]
    public void AnUnrepresentableMixedExpressionMustNeverReadTheOuterMeasureAtTheRow(string expression)
    {
        Assert.Throws<InvalidOperationException>(() => Project($$"""
            result = sum({{expression}} for entry in sales)
            show result by site
            """));
    }
}
