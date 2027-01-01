using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static async Task PrepareLabels()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Labels");
        await Prepare("Labels", """
            model Labels
            stored {
                domain Customer(key CustomerKey: Int32, surname: Text, born: Date, Suspended: Boolean)
                domain Country(key CountryKey: Int32)
                role customer: Customer
                role country: Country
                source Purchase(key id: Int32, customer: Customer, country: Country, units: Int64, unitPrice: Double)
                    by customer = customer, country = country
                quantity = sum(Purchase.units)
                price = sum(Purchase.unitPrice)
            }
            """, new ReportBindings([new("suspended","customer","Suspended")], [])
            {
                Today = new(2026, 3, 1),
                KeySets = [new("permitted", "country", [1,3])]
            }, members: new("customer", ["name","age","amount","eligible","label"], "country"));
        root = parent;
    }
}
