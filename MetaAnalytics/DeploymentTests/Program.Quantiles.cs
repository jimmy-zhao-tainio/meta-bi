using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static async Task PrepareQuantiles()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Quantiles");
        await Prepare("Quantiles", """
            model Quantiles
            stored {
                domain Variate(key DrawKey: Int32, u: Double, centre: Double, spread: Double)
                role draw: Variate
                source Ledger(key id: Int32, item: Variate) by draw = item
                draws = count(Ledger.id)
            }
            """, new ReportBindings([], []));
        root = parent;
    }
}
