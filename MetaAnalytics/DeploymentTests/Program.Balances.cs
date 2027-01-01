using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static async Task PrepareBalances()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Balances");
        await Prepare("Balances", """
            model Balances
            stored {
                domain Account(key AccountKey: Int32)
                domain TradingDay(key DayKey: Int32, traded: Date)
                role account: Account
                role day: TradingDay
                source Observations(key id: Int32, account: Account, day: TradingDay, amount: Int64)
                    by account = account, day = day
                balance = sum(Observations.amount)
                least = min(Observations.amount)
                greatest = max(Observations.amount)
            }
            """, new ReportBindings([], []));
        root = parent;
    }
}
