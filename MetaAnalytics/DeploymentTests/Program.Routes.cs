using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static readonly string[] RouteExamples = ["Airports", "Addresses", "Unserved", "Adjusted"];

    private static async Task PrepareRoutes()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        const string flightBindings = """
            domain Airport(key PortKey: Int32, country: Int32)
            domain ArrivalAirport(key PortKey: Int32, country: Int32)
            role departure: Airport
            role arrival: ArrivalAirport
            source Flights(key id: Int32, origin: Airport, destination: ArrivalAirport, people: Int64)
                by departure = origin, arrival = destination
            """;
        var endpoints = new ReportBindings([], []) { RelatedRoles = [new("destination", "ArrivalAirport")] };

        var parent = root;
        root = Path.Combine(parent, "Airports");
        await Prepare("Airports", $"""
            module Airports
            {flightBindings}
            passengers = sum(Flights.people)
            """, endpoints);

        var addresses = new ReportBindings([], [])
        {
            Facts = [new("order", "Orders")],
            Routes = [new("country", "order", "billingAddress", "billingAddress"),
                      new("country", "order", "deliveryAddress", "deliveryAddress")]
        };
        root = Path.Combine(parent, "Addresses");
        await Prepare("Addresses", """
            module Addresses
            domain Country(key CountryKey: Int32)
            domain DeliveryCountry(key CountryKey: Int32)
            role billing: Country
            role shipping: DeliveryCountry
            source Orders(key id: Int32, billingAddress: Country, deliveryAddress: DeliveryCountry, amount: Int64)
                by billing = billingAddress, shipping = deliveryAddress
            revenue = sum(Orders.amount)
            """, addresses);

        root = Path.Combine(parent, "Adjusted");
        await Prepare("Addresses", """
            module Addresses
            domain Country(key CountryKey: Int32)
            domain BillingCountry(key CountryKey: Int32)
            domain DeliveryCountry(key CountryKey: Int32)
            role region: Country
            role billing: BillingCountry
            role shipping: DeliveryCountry
            source Orders(key id: Int32, billingAddress: BillingCountry, deliveryAddress: DeliveryCountry, amount: Int64)
                by billing = billingAddress, shipping = deliveryAddress
            source Adjustments(key id: Int32, region: Country, billingAddress: Int32, deliveryAddress: Int32, amount: Int64)
                by region = region
            baseSales = sum(Orders.amount)
            adjustment = sum(Adjustments.amount)
            revenue = baseSales + adjustment
            """, addresses);

        root = Path.Combine(parent, "Unserved");
        await Prepare("Unserved", $"""
            module Unserved
            {flightBindings}
            source Requests(key id: Int32, origin: Airport, destination: ArrivalAirport, amount: Int64)
                by departure = origin, arrival = destination
            demand = sum(Requests.amount)
            """, endpoints with { Facts = [new("flights", "Flights")] },
            [new("possible", Count: true), new("served", Count: true), new("unserved", Count: true), new("potential")]);
        root = parent;
    }
}
