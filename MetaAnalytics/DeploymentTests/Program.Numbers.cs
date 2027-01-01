using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static async Task PrepareNumbers()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Numbers");
        await Prepare("Numbers", """
            model Numbers
            stored {
                domain Reading(key ReadingKey: Int32, code: Int32, maskBits: Int32, distance: Int32,
                    radixBase: Int32, units: Int32, picks: Double, degrees: Int32, ratio: Double)
                role sample: Reading
                source LogEntry(key id: Int32, reading: Reading) by sample = reading
                entries = count(LogEntry.id)
            }
            """, new ReportBindings([], []));
        root = parent;
    }
}
