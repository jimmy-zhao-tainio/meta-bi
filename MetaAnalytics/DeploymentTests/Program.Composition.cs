using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static readonly string[] CompositionExamples = ["Incidents", "Outlook", "Standing"];

    private static async Task PrepareComposition()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Incidents");
        await Prepare("Incidents", """
            model Incidents
            stored {
                domain Buyer(key BuyerKey: Int32)
                domain OrderDetail(key OrderKey: Int32, delivered: Date, promised: Date, damage: Int32)
                role account: Buyer
                role detailRow: OrderDetail
                source Orders(key id: OrderDetail, buyer: Buyer, damage: Int32) by account = buyer, detailRow = id
                losses = sum(Orders.damage)
            }
            """, new ReportBindings([new("delivered","orders","delivered"), new("promised","orders","promised"),
                                      new("damage","orders","damage")], [])
            {
                Members = [new("orders","OrderDetail"), new("buyers","Buyer")],
                Facts = [new("orders","Orders")],
                InputOrders = [new("orders","OrderKey")]
            }, summary: [new("together.size"), new("overall.size"), new("apart.size"), new("together.total"),
                new("overall.typical"), new("share"), new("apart.total"), new("control"),
                new("caption"), new("fourth"), new("eighth"), new("adjusted")]);

        root = Path.Combine(parent, "Outlook");
        await Prepare("Outlook", """
            model Outlook
            stored {
                domain Shop(key ShopKey: Int32)
                role shop: Shop
                source Lines(key id: Int32, shop: Shop, amount: Int64) by shop = shop
                revenue = sum(Lines.amount)
            }
            """, summary: [new("sales.middle"), new("sales.downside"),
                new("outlook.above"), new("outlook.below"), new("outlook.check"), new("collapsed")]);

        root = Path.Combine(parent, "Standing");
        await Prepare("Standing", """
            model Standing
            stored {
                domain Rider(key RiderKey: Int32, bib: Int32, FeedPosition: Int32)
                domain Race(key RaceKey: Int32)
                role rider: Rider
                role race: Race
                source Results(key id: Int32, rider: Rider, race: Race, elapsed: Int64)
                    by rider = rider, race = race
                time = sum(Results.elapsed)
            }
            """, new ReportBindings([new("bib","rider","bib")], [])
            {
                InputOrders = [new("rider","FeedPosition")]
            });
        root = parent;
    }
}
