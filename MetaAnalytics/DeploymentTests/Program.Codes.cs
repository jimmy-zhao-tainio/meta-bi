using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static async Task PrepareCodes()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Codes");
        await Prepare("Codes", """
            model Codes
            stored {
                domain Specimen(key SpecimenKey: Int32, digits: Text, expected: Int64,
                    token: Text, pattern: Text, point: Int32)
                role entry: Specimen
                source Entries(key id: Int32, item: Specimen) by entry = item
                samples = count(Entries.id)
            }
            """, new ReportBindings([], []));
        root = parent;
    }
}
