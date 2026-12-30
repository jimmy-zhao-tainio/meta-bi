using D = MetaAnalytics.Script.Analysis.Query.AnalysisData;

namespace MetaAnalytics.NativeTests;

internal static partial class Program
{
    private static (string, Action) Uncertainty() => ("Uncertainty", () =>
    {
        Check(new D().Table("shipments","id deliveryTime", [1,8],[2,2],[3,8],[4,2])
                .Role("shipment","shipments").Property("deliveryTime","shipment"),
            ["typical","slow"], 5, 8);
        Check(new D().Table("shipments","id deliveryTime", [1,2],[2,null])
                .Role("shipment","shipments").Property("deliveryTime","shipment"),
            ["typical","spread","interval.lower","interval.upper"], 2, null, null, null);

        // The three observations have mean 4 and sample variance 8 / 2.
        // The 95th percentile is nine tenths of the way from 4 to 6.
        // A promise of 6 sits one standard deviation above the mean.
        const double z975 = 1.959963984540054;
        var half = z975 * 2 / Math.Sqrt(3);
        Check(new D().Table("shipments", "id deliveryTime", [1,4],[2,2],[3,null],[4,6])
                .Role("shipment","shipments").Property("deliveryTime","shipment").Constant("promised",6),
            ["typical","slow","spread","interval","lateRisk"],
            4, 5.8, 2, 4 - half, 4 + half, 0.158655253931457);
    });

    private static (string, Action) Regression() => ("Regression", () =>
    {
        // Only the first three pairs are complete. About (2, 16/3) the
        // centred sums xx, xy and yy are 2, 4 and 26/3 respectively.
        Check(new D().Table("days","id temperature consumption",
                [1,1,3],[2,2,6],[3,3,7],[4,9,null],[5,null,70])
                .Role("day","days").Property("temperature","day").Property("consumption","day").At("day",2),
            ["sensitivity","fit.intercept","explained","expected","residual",
             "(regress temperature on consumption in observations).slope"],
            2, 4d/3, 12d/13, 50 + 4d/3, 2d/3, 6d/13);
    });

    private static (string, Action) CashFlows() => ("CashFlows", () =>
    {
        var start = new DateOnly(2023,8,1);
        // A unique negative rate exists before the positive-rate filter.
        Check(new D().Table("contract","id date amount", [1,start,-100],[2,start.AddDays(182),90]),
            ["one(returns)","yield"], Math.Pow(0.9,365d/182) - 1, null);
        // (1+r)^2 - 2.3(1+r) + 1.32 has two roots. Do not select either.
        Check(new D().Table("contract","id date amount",
                [1,start,-100],[2,start.AddDays(365),230],[3,start.AddDays(730),-132]),
            ["count(returns)","min(returns)","max(returns)","one(returns)","yield"], 2,0.1,0.2,null,null);
        // (1+r-1.1)(1+r+1.2) = 0. Only the positive discount factor is admissible.
        Check(new D().Table("contract","id date amount",
                [1,start,-100],[2,start.AddDays(365),-10],[3,start.AddDays(730),132]),
            ["count(returns)","yield"],1,0.1);
        // Repeated root. Multiplicity does not create a second distinct yield.
        Check(new D().Table("contract","id date amount",
                [1,start,-100],[2,start.AddDays(365),220],[3,start.AddDays(730),-121]),
            ["count(returns)","yield"],1,0.1);
        // Cross a leap day. At 10% the receipts discount to 40 and 60.
        Check(new D().Table("contract","id date amount",
                [1,start,-100],[2,start.AddDays(365),44],[3,start.AddDays(730),72.6]),
            ["value","yield"], -100 + 44/1.06 + 72.6/(1.06*1.06), 0.1);
    });
}
