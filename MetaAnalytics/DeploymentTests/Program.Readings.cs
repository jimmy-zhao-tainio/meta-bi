using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static readonly string[] ReadingExamples = ["Grain", "Missing", "Totals"];

    private static async Task PrepareReadings()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Grain");
        await Prepare("Grain", """
            model Grain
            stored {
                domain Ticket(key OrderKey: Int32)
                domain Customer(key CustomerKey: Int32)
                domain Day(key DayKey: Int32)
                domain LineDetail(key LineKey: Int32)
                role receipt: Ticket
                role account: Customer
                role posted: Day
                role detail: LineDetail
                source Lines(key id: LineDetail, orderId: Ticket, customer: Customer, day: Day, quantity: Int64, price: Int64)
                    by receipt = orderId, account = customer, posted = day, detail = id
            }
            """, new ReportBindings([], [])
            {
                Facts = [new("sales", "Lines")],
                Members = [new("order", "Ticket")]
            }, summary: [new("revenue"), new("perOrder"), new("perCustomer"), new("perDay")]);

        root = Path.Combine(parent, "Missing");
        await Prepare("Missing", """
            model Missing
            stored {
                domain Day(key DayKey: Int32)
                role booked: Day
                source Orders(key id: Int32, day: Day, amount: Int64?) by booked = day
            }
            """, new ReportBindings([], []) { Facts = [new("orders", "Orders")] },
            summary: [new("sales"), new("reported"), new("complete")]);

        root = Path.Combine(parent, "Totals");
        await Prepare("Totals", """
            model Totals
            stored {
                domain Warehouse(key WarehouseKey: Int32)
                domain Product(key ProductKey: Int32)
                domain Day(key DayKey: Int32)
                domain Shop(key ShopKey: Int32)
                role location: Warehouse
                role item: Product
                role recorded: Day
                role store: Shop
                source Inventory(key id: Int32, warehouse: Warehouse, product: Product, day: Day, quantity: Int64)
                    by location = warehouse, item = product, recorded = day
                source Trading(key id: Int32, shop: Shop, profit: Int64, revenue: Int64) by store = shop
                margin = sum(Trading.profit) / sum(Trading.revenue)
            }
            """, new ReportBindings([], [])
            {
                Facts = [new("inventory", "Inventory")],
                InputOrders = [new("day", "DayKey")]
            }, summary: [new("stock"), new("overall"), new("typical")]);
        root = parent;
    }
}
