using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static async Task PrepareCrosswalk()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Crosswalk");
        await Prepare("Crosswalk", """
            model Crosswalk
            stored {
                domain Legacy(key LegacyKey: Int32, parent: Int32, identity: Int32)
                domain Proposed(key ProposedKey: Int32, parent: Int32, identity: Int32)
                role former: Legacy
                role currentUnit: Proposed
                source Transfers(key id: Int32, origin: Legacy, destination: Proposed)
                    by former = origin, currentUnit = destination
                entries = count(Transfers.id)
            }
            """, new ReportBindings([], []) { Hierarchies = [new("former", 0, 4), new("currentUnit", 0, 4)] });
        root = parent;
    }
}
