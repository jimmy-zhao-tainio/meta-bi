using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static async Task PrepareSession()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Session");
        var instant = new DateTimeOffset(2026, 12, 30, 23, 15, 0, TimeSpan.Zero);
        ReportBindings Context(int period, int offset, string culture, string currency, int[] regions) =>
            new([], [])
            {
                Session = new("session", instant.ToOffset(TimeSpan.FromHours(offset)), culture, currency, "region", regions),
                ExchangeRate = new("exchangeRate", "day", period, "Currency",
                    new Dictionary<string,int> { ["SEK"] = 1, ["EUR"] = 2 })
            };

        await Prepare("Session", """
            model Session
            stored {
                domain Day(key PeriodKey: Int32)
                domain Region(key RegionKey: Int32)
                domain Currency(key CurrencyKey: Int32)
                role day: Day
                role region: Region
                role unit: Currency
                source Sales(key id: Int32, period: Day, region: Region, amount: Int64)
                    by day = period, region = region
                source Quotes(key id: Int32, period: Day, currency: Currency, factor: Double)
                    by day = period, unit = currency
                revenue = sum(Sales.amount)
                exchangeRate = sum(Quotes.factor)
            }
            """, Context(12, 1, "sv-SE", "SEK", [3,1]),
            summary: [new("today"), new("currency"), new("language")],
            alternate: Context(11, -5, "fr-CA", "EUR", [2,3]));
        root = parent;
    }
}
