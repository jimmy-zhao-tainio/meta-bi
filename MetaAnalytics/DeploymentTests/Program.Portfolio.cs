using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static readonly string[] PortfolioExamples = ["Buyers", "Shares", "Performance"];

    private static async Task PreparePortfolio()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Buyers");
        await Prepare("Buyers", """
            model Buyers
            stored {
                domain Buyer(key BuyerKey: Int32)
                domain OrderDetail(key OrderKey: Int32, delivered: Date, promised: Date, damage: Int32)
                role account: Buyer
                role detailRow: OrderDetail
                source Orders(key id: OrderDetail, buyer: Buyer) by account = buyer, detailRow = id
            }
            """, new ReportBindings([new("delivered","orders","delivered"), new("promised","orders","promised"),
                                      new("damage","orders","damage")], [])
            {
                Members = [new("orders","OrderDetail"), new("buyers","Buyer")],
                Facts = [new("orders","Orders")]
            }, members: new("buyers", ["sameOrder", "eitherOrder"]));

        const string sales = """
                domain Shop(key ShopKey: Int32, FeedPosition: Int32)
                role store: Shop
                source Lines(key id: Int32, shop: Shop, quantity: Int64, amount: Int64, lineCost: Int64)
                    by store = shop
            """;
        root = Path.Combine(parent, "Shares");
        await Prepare("Shares", $$"""
            model Shares
            stored {
            {{sales}}
                revenue = sum(Lines.amount)
                cost = sum(Lines.lineCost)
            }
            """, members: new("shop", ["local","market","world","marketShare","globalShare"]),
            additionalReports: """
            leaders = top 1 shop by revenue with ties
            winning = revenue[shop: leaders]
            show local, market, world, winning by shop
            show local, market, world, winning by shop in leaders
            """ + "\n" + File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "MarketRankings.mas.inc")));

        root = Path.Combine(parent, "Performance");
        await Prepare("Performance", $$"""
            model Performance
            stored {
            {{sales}}
                cost = sum(Lines.lineCost)
            }
            """, new ReportBindings([], [])
            {
                Facts = [new("lines","Lines")],
                InputOrders = [new("shop","FeedPosition")]
            });
        root = parent;
    }
}
