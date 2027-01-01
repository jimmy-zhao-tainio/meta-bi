namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static async Task PrepareProposal()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Expansion");
        await Prepare("Expansion", """
            model Expansion
            stored {
                domain Year(key YearKey: Int32)
                domain Region(key RegionKey: Int32)
                role year: Year
                role region: Region
                source Budget(key id: Int32, year: Year, region: Region, unitPrice: Int64, units: Int64, unitCost: Int64)
                    by year = year, region = region
                price = sum(Budget.unitPrice)
                volume = sum(Budget.units)
                cost = sum(Budget.unitCost)
                profit = (price - cost) * volume
            }
            """, publicationAxes: ["year", "region"]);
        root = parent;
    }
}
