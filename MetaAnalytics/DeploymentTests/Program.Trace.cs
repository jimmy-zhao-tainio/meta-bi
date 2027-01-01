using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static async Task PrepareTrace()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Trace");
        await Prepare("Trace", """
            model Trace
            stored {
                domain Station(key StationKey: Int32, height: Int32)
                role point: Station
                source Observations(key id: Int32, origin: Station, quantity: Int64) by point = origin
                magnitude = sum(Observations.quantity)
            }
            """, new ReportBindings([], []));
        root = parent;
    }
}
