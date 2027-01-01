using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static async Task PrepareTerms()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Terms");
        await Prepare("Terms", """
            model Terms
            stored {
                domain Agreement(key AgreementKey: Int32, principal: Double, residual: Double, periods: Int32,
                    rate: Double, frequency: Int32, coupon: Double, quote: Double, opened: Date, settled: Date)
                role deal: Agreement
                source Ledger(key id: Int32, contract: Agreement) by deal = contract
                contracts = count(Ledger.id)
            }
            """, new ReportBindings([], []));
        root = parent;
    }
}
