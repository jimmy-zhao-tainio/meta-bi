using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static async Task PrepareCash()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "CashFlows");
        await Prepare("CashFlows", """
            model CashFlows
            stored {
                domain Payment(key PaymentKey: Int32, date: Date, amount: Double)
                role entry: Payment
                source Posting(key id: Int32, payment: Payment) by entry = payment
                postings = count(Posting.id)
            }
            """, new ReportBindings([], [])
            {
                Members = [new("contract","Payment")],
                InputOrders = [new("contract","PaymentKey")],
                Series = [new("contract", 4)]
            }, summary: [
                new("value"), new("returns", Count: true), new("yield"),
                new("periodValue"), new("periodReturns", Count: true), new("periodYield")
            ], additionalReports: """
                periodValue = presentValue(flows, rate: 6%, basis: periodic)
                periodReturns = solve periodRate where presentValue(flows, periodRate, basis: periodic) = 0
                periodYield = one(periodReturns)
                """);
        root = parent;
    }
}
