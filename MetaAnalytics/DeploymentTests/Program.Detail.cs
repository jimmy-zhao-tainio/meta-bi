using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static async Task PrepareDetail()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Invoice");
        await Prepare("Invoice", """
            model Invoice
            stored {
                domain Customer(key CustomerKey: Int32)
                domain Product(key ProductKey: Int32)
                domain Region(key RegionKey: Int32)
                domain Shop(key ShopKey: Int32)
                domain LineDetail(key LineKey: Int32, invoice: Int32, quantity: Int32, price: Int32, amount: Int64)
                role customer: Customer
                role product: Product
                role region: Region
                role shop: Shop
                role row: LineDetail
                source Lines(key id: LineDetail, customer: Customer, product: Product, region: Region, shop: Shop, amount: Int64)
                    by row = id, customer = customer, product = product, region = region, shop = shop
            }
            """, new ReportBindings([new("invoice","lines","invoice"), new("quantity","lines","quantity"),
                new("price","lines","price"), new("amount","lines","amount")], [])
            {
                Facts = [new("lines","Lines")],
                Members = [new("lines","LineDetail")]
            }, additionalReports: """
                repeated = sum(revenue for line in lines)
                average = mean(revenue for line in lines)
                shares = sum(line.amount / revenue for line in lines)
                typicalShare = mean(line.amount / revenue for line in lines)
                show repeated, average, shares, typicalShare by region, shop
                """);
        root = parent;
    }
}
