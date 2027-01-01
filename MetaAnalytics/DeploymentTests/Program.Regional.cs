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
            model Regional
            stored {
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
            }
            """, new ReportBindings([], []) { InputOrders = [new("shop", "feed")], Facts = [new("salesRows","Sales")] },
            additionalReports: """
            regionTotal = revenue[shop: all]
            shopTotal = revenue[region: all]
            leaders = top 1 shop by revenue with ties
            strongest = top 1 region by revenue with ties
            pair = revenue[region: strongest, shop: leaders]
            flipped = revenue[shop: leaders, region: strongest]
            shopFirst = revenue[region: strongest][shop: leaders]
            regionFirst = revenue[shop: leaders][region: strongest]
            front = top 2 shop by revenue with ties
            fromOne = revenue[shop: front][region: strongest][shop: leaders]
            fromTwo = revenue[shop: front][region: strongest][shop: front]
            peak = top 1 year by revenue with ties
            peakFirst = revenue[year: peak][shop: leaders, region: strongest]
            peakFlipped = revenue[year: peak][region: strongest, shop: leaders]
            rounded = round(regionTotal, 2)
            best = top 1 year by margin with ties
            inBest(measure m) = m[year: best][shop: front, region: strongest]
            amountAtBest = inBest(revenue)
            bestMargin = inBest(margin)
            show revenue, regionTotal, shopTotal, pair, flipped, shopFirst, regionFirst, fromOne, fromTwo, peakFirst, peakFlipped, rounded, amountAtBest, bestMargin by region across shop
            show revenue, regionTotal, shopTotal, pair, flipped, shopFirst, regionFirst, fromOne, fromTwo, peakFirst, peakFlipped, rounded, amountAtBest, bestMargin by shop across region
            """ + "\n" + File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "RegionalRankings.mas.inc")));
        root = parent;
    }
}
