using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static async Task PrepareScorecard()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Scorecard");
        await Prepare("Scorecard", """
            model Scorecard
            stored {
                domain Depot(key DepotKey: Int32, receivingGoal: Int32, shippingGoal: Int32)
                role site: Depot
                source Transfer(key id: Int32, location: Depot, arrivals: Int64, departures: Int64) by site = location
                received = sum(Transfer.arrivals)
                shipped = sum(Transfer.departures)
                throughput = received + shipped
                independent = sum(Transfer.arrivals) + sum(Transfer.departures)
            }
            """, new ReportBindings([], []));
        root = parent;
    }
}
