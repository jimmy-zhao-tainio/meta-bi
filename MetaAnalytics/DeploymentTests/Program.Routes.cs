using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static readonly string[] RouteExamples = ["Airports", "Addresses", "Unserved", "Adjusted"];
    private static readonly string[] UnservedLabels =
    [
        "count(possible)", "count(served)", "count(unserved)", "potential",
        "count(crossBorder)", "count(both)", "count(either)", "overlapDemand", "combinedDemand", "exclusiveDemand",
        "perRoute", "perRequest", "difference", "emptyCount", "emptyMean"
    ];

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
        await Prepare("Airports", $$"""
            model Airports
            stored {
            {{flightBindings}}
                passengers = sum(Flights.people)
            }
            """, endpoints);

        var addresses = new ReportBindings([], [])
        {
            Facts = [new("order", "Orders")],
            Routes = [new("country", "order", "billingAddress", "billingAddress"),
                      new("country", "order", "deliveryAddress", "deliveryAddress")]
        };
        root = Path.Combine(parent, "Addresses");
        await Prepare("Addresses", """
            model Addresses
            stored {
                domain Country(key CountryKey: Int32)
                domain DeliveryCountry(key CountryKey: Int32)
                role billing: Country
                role shipping: DeliveryCountry
                source Orders(key id: Int32, billingAddress: Country, deliveryAddress: DeliveryCountry, amount: Int64)
                    by billing = billingAddress, shipping = deliveryAddress
                revenue = sum(Orders.amount)
            }
            """, addresses);

        root = Path.Combine(parent, "Adjusted");
        await Prepare("Addresses", """
            model Addresses
            stored {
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
            }
            """, addresses);

        root = Path.Combine(parent, "Unserved");
        await Prepare("Unserved", $$"""
            model Unserved
            stored {
            {{flightBindings}}
                source Requests(key id: Int32, origin: Airport, destination: ArrivalAirport, amount: Int64)
                    by departure = origin, arrival = destination
                demand = sum(Requests.amount)
                requestCount = count(Requests.id)
                requestMean = demand / requestCount
            }
            """, endpoints with { Facts = [new("flights", "Flights"), new("requests", "Requests")] },
            [new("possible", Count: true), new("served", Count: true), new("unserved", Count: true), new("potential"),
                new("crossBorder", Count: true), new("both", Count: true), new("either", Count: true),
                new("overlapDemand"), new("combinedDemand"), new("exclusiveDemand"),
                new("perRoute"), new("perRequest"), new("difference"), new("emptyCount"), new("emptyMean")],
            additionalReports: """
                input requests: Requests
                requested = distinct (origin, destination) in requests
                crossBorder = requested where origin.country != destination.country
                both = served intersect crossBorder
                either = served union crossBorder
                overlapDemand = demand[both]
                combinedDemand = demand[either]
                exclusiveDemand = demand[either except both]
                perRoute = combinedDemand / count(either)
                perRequest = requestMean[either]
                difference = perRoute - perRequest
                emptyRoutes = served except served
                emptyCount = requestCount[emptyRoutes]
                emptyMean = requestMean[emptyRoutes]
                """);
        root = parent;
    }
}
