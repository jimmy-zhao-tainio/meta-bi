using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static async Task PrepareRegional()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Regional");
        await Prepare("Regional", """
            module Regional
            domain Region(key RegionKey: Int32)
            domain Shop(key ShopKey: Int32, feed: Int32)
            domain Year(key YearKey: Int32)
            domain Quarter(key QuarterKey: Int32)
            role region: Region
            role shop: Shop
            role year: Year
            role quarter: Quarter
            source Sales(key id: Int32, region: Region, shop: Shop, yr: Year, qtr: Quarter, turnover: Int64, earnings: Int64)
                by region = region, shop = shop, year = yr, quarter = qtr
            revenue = sum(Sales.turnover)
            profit = sum(Sales.earnings)
            margin = profit / revenue
            """, new ReportBindings([], []) { InputOrders = [new("shop", "feed")] });
        root = parent;
    }
}
