using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static readonly string[] StatisticalExamples = ["Regression", "Uncertainty"];

    private static async Task PrepareStatistics()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Regression");
        await Prepare("Regression", """
            model Regression
            stored {
                domain Day(key DayKey: Int32)
                role day: Day
                source Climate(key id: Int32, day: Day, degrees: Int64) by day = day
                source Consumption(key id: Int32, day: Day, quantity: Int64) by day = day
                temperature = sum(Climate.degrees)
                consumption = sum(Consumption.quantity)
            }
            """, members: new("day", ["sensitivity","explained","expected","residual"]));

        root = Path.Combine(parent, "Uncertainty");
        await Prepare("Uncertainty", """
            model Uncertainty
            stored {
                domain Shipment(key ShipmentKey: Int32)
                role shipment: Shipment
                source Shipping(key id: Int32, shipment: Shipment, elapsed: Int64) by shipment = shipment
                source Limits(key id: Int32, shipment: Shipment, duration: Int64) by shipment = shipment
                deliveryTime = sum(Shipping.elapsed)
                promised = sum(Limits.duration)
            }
            """, summary: [new("typical"),new("slow"),new("spread"),new("interval.lower"),new("interval.upper"),new("lateRisk")]);
        root = parent;
    }
}
