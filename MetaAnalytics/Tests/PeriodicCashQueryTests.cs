using MetaAnalytics.Core;
using MetaAnalytics.Script;
using MetaAnalytics.Script.Analysis.Query;

namespace MetaAnalytics.Tests;

public sealed class PeriodicCashQueryTests
{
    private const string Analysis = """
        model Trial
        input payments: Payments
        flows = (p.day, p.amount) for p in payments
        yearly = presentValue(flows, rate: 6%, basis: actual/365)
        periodicValue = presentValue(flows, rate: 6%, basis: periodic)
        roots = solve r where presentValue(flows, r, basis: periodic) = 0
        yield = one(roots)
        """;

    private static MetaAnalyticsModel Model(string? declarations = null)
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        var scripts = new AnalyticsScriptService();
        if (declarations == null) scripts.ImportCode(model, Analysis);
        else scripts.ImportApplication(model, declarations, Analysis);
        return model;
    }

    [Fact]
    public void ThePeriodicClockIgnoresDatesButPreservesTheSuppliedOrder()
    {
        var model = Model();
        var day = new DateOnly(2024, 1, 1);
        AnalysisData Data(DateOnly second, int a = 40, int b = 72) =>
            new AnalysisData().Table("payments", "id day amount",
                [9, day, -100], [3, second, a], [8, day.AddDays(730), b]);
        AnalysisQuery Periods(AnalysisData data) =>
            AnalysisQuery.Select(model, data, "periodicValue", "count(roots)", "yield");

        var baseline = Data(day.AddDays(365));
        var changed = Data(day);
        var swapped = Data(day, 72, 40);
        var periodic = Periods(baseline);
        Assert.Equal(periodic.Dax(), Periods(changed).Dax());
        Assert.Equal(periodic.Mdx("Trial"), Periods(changed).Mdx("Trial"));
        Assert.NotEqual(periodic.Dax(), Periods(swapped).Dax());
        Assert.NotEqual(periodic.Mdx("Trial"), Periods(swapped).Mdx("Trial"));
        var dated = AnalysisQuery.Select(model, baseline, "yearly");
        var implicitBasis = AnalysisQuery.Select(model, baseline, "presentValue(flows, 6%)");
        Assert.Equal(dated.Dax(), implicitBasis.Dax());
        Assert.Equal(dated.Mdx("Trial"), implicitBasis.Mdx("Trial"));
        Assert.NotEqual(dated.Dax(), AnalysisQuery.Select(model, changed, "yearly").Dax());
        Assert.NotEqual(dated.Mdx("Trial"), AnalysisQuery.Select(model, changed, "yearly").Mdx("Trial"));
    }

    [Theory]
    [InlineData("presentValue(flows, 6%, basis: actual/360)")]
    [InlineData("presentValue(flows, 6%, basis: 1)")]
    [InlineData("presentValue(flows, 6%, basis: monthly)")]
    [InlineData("presentValue(flows, 6%, periods: periodic)")]
    [InlineData("count(solve r where presentValue(flows, r, basis: monthly) = 0)")]
    [InlineData("count(solve r where presentValue(flows, r, basis: periodic) = 1)")]
    public void RefuseUnsupportedDiscountOrSolutionAssumptions(string expression)
    {
        var data = new AnalysisData().Table("payments", "id day amount");
        var model = Model();
        Assert.Throws<InvalidOperationException>(() => AnalysisQuery.Select(model, data, expression));
    }

    [Fact]
    public void ACalculatedRankingCannotSilentlyRevertToStorageOrder()
    {
        var data = new AnalysisData().Table("payments", "id day amount",
            [2, new DateOnly(2024, 1, 1), -100], [1, new DateOnly(2025, 1, 1), 110]);
        var model = Model();
        var error = Assert.Throws<InvalidOperationException>(() => AnalysisQuery.Select(model, data,
            "presentValue((p.day, p.amount) for p in (payments ordered by id), 6%, basis: periodic)"));
        Assert.Contains("input order", error.Message);
    }

    [Fact]
    public void BothPeriodicReadingsRequireADeclaredOrderAndNeitherReadsDatesFromTheServer()
    {
        var model = Model("""
            model Trial
            stored {
                domain Payment(key id: Int32, day: Date, amount: Double)
                role entry: Payment
                source Posting(key keyId: Int32, payment: Payment) by entry = payment
                postings = count(Posting.keyId)
            }
            """);
        var source = new MetaAnalyticsWorkspaceBinding().Write(model, AnalyticsModels.LoadContract());
        var binding = new ReportBindings([], [])
        {
            Members = [new("payments","Payment")],
            Series = [new("payments", 4)]
        };
        SummaryItem[] summary = [new("yearly"), new("periodicValue"), new("roots", Count: true), new("yield")];
        var error = Assert.Throws<InvalidOperationException>(() =>
            AnalysisConversion.Project(source, binding, summary));
        Assert.Contains("input order", error.Message);
        binding = binding with { InputOrders = [new("payments","id")] };
        var report = Assert.Single(AnalysisConversion.Project(source, binding, summary).Reports);
        Assert.Equal(summary.Length, report.Columns.Count);
        foreach (bool mdx in new[] { false, true })
            for (int i = 0; i < summary.Length; i++)
            {
                var column = Assert.IsType<ExpressionColumn>(report.Columns[i]);
                var reading = Assert.IsType<SeriesReading>(column.Expression);
                var inputs = new List<SeriesCell>();
                int definitions = 0;
                _ = reading.Render(mdx, cell => { inputs.Add(cell); return $"cell{inputs.Count}"; },
                    _ => $"v{++definitions}");
                Assert.Equal(i == 0, inputs.Any(cell => cell.IsDate));
                Assert.Equal(new[] { 1, 2, 3, 4 }, inputs.Where(cell => !cell.IsDate && cell.AttributeId != null)
                    .Select(cell => cell.Index).Distinct().Order().ToArray());
            }
    }
}
