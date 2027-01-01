using MetaAnalytics.Core;
using MetaAnalytics.Script;
using MetaAnalytics.Script.Analysis.Query;
using D = MetaAnalytics.Script.Analysis.Query.AnalysisData;

namespace MetaAnalytics.NativeTests;

internal static partial class Program
{
    private static readonly AnalyticsScriptService Script = new();
    private static readonly MetaAnalyticsWorkspaceBinding Binding = new();
    private static readonly Lazy<Meta.Operations.Domain.GenericModel> Contract = new(AnalyticsModels.LoadContract);
    private static readonly Dictionary<string, MetaAnalyticsModel> Models = [];
    private static string current = "";

    private static string SourceFile() => Path.Combine(AppContext.BaseDirectory, "Examples", current + ".mas");

    private static MetaAnalyticsModel Model()
    {
        if (Models.TryGetValue(current, out var model)) return model;
        var source = MetaAnalyticsModel.CreateEmpty();
        Script.ImportFile(source, SourceFile());
        return Models[current] = Binding.Read(Binding.Write(source, Contract.Value));
    }

    private static void Check(D data, string[] fields, params object?[] expected) =>
        Prepare(data, "Select\n" + string.Join("\n", fields), AnalysisQuery.Select(Model(), data, fields), expected);

    private static void Report(D data, object?[] expected, int index = 0) =>
        Prepare(data, $"Report {index}", AnalysisQuery.Report(Model(), data, index), expected);

    private static string Format(object?[] row) => string.Join(" | ", row.Select(v => v ?? "<missing>"));
    private static bool Same(object? expected, object? actual)
    {
        if (expected is null || actual is null || expected is string || actual is string) return Equals(expected, actual);
        var reference = Convert.ToDouble(expected);
        return Math.Abs(reference - Convert.ToDouble(actual)) <= 1e-7 * Math.Max(1, Math.Abs(reference));
    }

    private static IEnumerable<(string, Action)> Cases()
    {
        // 1. Both tied leaders qualify, including the later row.
        yield return ("Leaders", () => Report(new D()
            .Table("people", "id name team age", [1,"Ada","Blue",24], [2,"Bo","Red",31], [3,"Cy","Blue",29])
            .Role("rider","people").Property("name","rider").Property("team","rider").Property("age","rider")
            .Link("scores","rider","rider")
            .Table("scores","id rider points",[1,1,7],[2,1,5],[3,2,11],[4,3,12]).Sum("points","scores"),
            [1,"Ada","Blue",24, 3,"Cy","Blue",29]));

        // 2. Winner selection uses contest. The observed points use season.
        yield return ("Defending", () => Report(new D()
            .Table("people","id", [1],[2]).Role("rider","people")
            .Table("years","id", [2024],[2025]).Role("season","years").Independent("contest","years")
            .Table("scores","id rider season points",[1,1,2024,10],[2,2,2024,4],[3,1,2025,3],[4,2,2025,8])
            .Link("scores","rider","rider").Link("scores","season","season")
            .Sum("points","scores"), [2024,2024,10, 2024,2025,3, 2025,2024,4, 2025,2025,8]));

        // 3. Two roles can share one domain. A foreign trip is missing, never a domestic zero.
        yield return ("Airports", () => Report(new D()
            .Table("ports","code country",["A","SE"],["B","SE"],["C","NO"])
            .Role("origin","ports").Role("destination","ports")
            .Table("trips","id origin destination passengers",[1,"A","B",31],[2,"A","C",8],[3,"B","A",17])
            .Link("trips","origin","origin").Link("trips","destination","destination")
            .Sum("passengers","trips"),
            ["A","A",null,"A","B",31,"A","C",null,"B","A",17,"B","B",null,"B","C",null,
             "C","A",null,"C","B",null,"C","C",null]));

        // 4. Route the same additive value through two independent keys.
        yield return ("Addresses", () =>
        {
            D Orders() => new D()
            .Table("countries","code",["NO"],["SE"]).Role("country","countries")
            .Table("order","id billingAddress deliveryAddress revenue",[1,"NO","SE",60],[2,"SE","SE",40]);
            Report(Orders().Sum("revenue","order"), ["NO",60,null,"SE",40,100]);
            // Routing order through billing must not reroute the unrelated adjustment.
            Report(Orders().Table("extras","id country billingAddress deliveryAddress amount",[1,"NO","SE","SE",7],[2,"SE","NO","NO",2])
                .Link("extras","country","country")
                .Sum("baseSales","order","revenue").Sum("adjustment","extras","amount")
                .Formula("revenue","baseSales + adjustment"),["NO",67,null,"SE",42,102]);
        });

        // 5. Buyer 1 had two different incidents. Buyer 2 had both on one order.
        yield return ("Buyers", () => Check(new D()
            .Table("buyers","buyer",[1],[2],[3])
            .Table("orders","id buyer delivered promised damage",[1,1,Day(6),Day(5),0],[2,1,Day(4),Day(5),1],
                [3,2,Day(6),Day(5),2],[4,3,Day(4),Day(5),0]),
            ["count(sameOrder)","count(eitherOrder)","1 in sameOrder","1 in eitherOrder","2 in sameOrder"],1,2,0,1,1));

        // 6. The cell, the selected two shops, and the complete market have different scopes.
        yield return ("Shares", () => Check(new D()
            .Table("shops","id",[1],[2],[3]).Role("shop","shops").At("shop",1).Selected("shop",1,2)
            .Link("sales","shop","shop")
            .Table("sales","id shop revenue",[1,1,20],[2,2,30],[3,3,50]).Sum("revenue","sales"),
            ["local","market","world","marketShare","globalShare"],20,50,100,.4,.2));

        // 7. A-B appears twice. The absent ordered pairs are A-C, B-A, C-B.
        yield return ("Unserved", () => Check(new D()
            .Table("airports","id",["A"],["B"],["C"]).Role("origin","airports").Role("destination","airports")
            .Table("flights","id origin destination",[1,"A","B"],[2,"A","B"],[3,"B","C"],[4,"C","A"])
            .Link("flights","origin","origin").Link("flights","destination","destination")
            .Link("requests","origin","origin").Link("requests","destination","destination")
            .Table("requests","id origin destination demand",[1,"A","B",100],[2,"A","C",5],[3,"B","A",7],
                [4,"C","B",11],[5,"A","A",40]).Sum("demand","requests"),
            ["count(possible)","count(served)","count(unserved)","potential"],6,3,3,23));

        // 8. Input order differs from arrival order. Only the second A is a repeat.
        yield return ("Visits", () => Check(new D()
            .Table("stops","id arrival station",[11,30,"A"],[12,10,"A"],[13,20,"B"]),
            ["visits","stations","secondStop","count(revisited)","11 in revisited"],3,2,"B",1,1));

        // 9. Two lines in order 1, two orders for customer 1, all on the same day.
        yield return ("Grain", () => Check(new D()
            .Table("orders","id",[1],[2],[3]).Role("order","orders")
            .Table("people","id",[1],[2]).Role("customer","people")
            .Table("dates","id",[1]).Role("day","dates")
            .Link("sales","order","order").Link("sales","customer","customer").Link("sales","day","day")
            .Table("sales","id order customer day quantity price",
                [1,1,1,1,2,5],[2,1,1,1,1,20],[3,2,1,1,1,40],[4,3,2,1,5,10]),
            ["revenue","perOrder","perCustomer","perDay"],120,40,60,120));

        // 10. Last known daily total ignores the final empty day. Overall margin
        // is the ratio of the two totals, typical is the mean of the two ratios.
        yield return ("Totals", () => Check(new D()
            .Table("sites","id",[1],[2]).Role("warehouse","sites")
            .Table("products","id",[1],[2]).Role("product","products")
            .Table("days","id",[1],[2],[3]).Role("day","days")
            .Table("inventory","id warehouse product day quantity",[1,1,1,1,45],[2,2,1,2,4],[3,1,1,2,8],[4,1,2,2,3])
            .Link("inventory","warehouse","warehouse").Link("inventory","product","product").Link("inventory","day","day")
            .Table("shops","id",[1],[2],[3]).Role("shop","shops").Selected("shop",1,2)
            .Table("sales","id shop profit revenue",[1,1,2,10],[2,2,36,90],[3,3,50,50])
            .Link("sales","shop","shop")
            .Sum("profit","sales").Sum("revenue","sales").Formula("margin","profit / revenue"),
            ["stock","overall","typical"],15,.38,.30));
        yield return Organisation();
        yield return Comparable();

        // 13. Select one whole observation. Later reports and unapproved samples are unavailable.
        static DateOnly Day(int n) => new(2025,1,n);
        yield return ("Observations", () => Check(new D().Constant("asOf",Day(10))
            .Table("samples","id taken reported approved temperature pressure",
                [1,Day(5),Day(6),true,25,1020],[2,Day(9),Day(11),true,27,990],
                [3,Day(7),Day(9),true,21,1009],[4,Day(8),Day(8),false,30,950]),
            ["temperature","pressure","age"],21,1009,3));

        // 14. Tied times split by bib. Rider 3 sits fourth, with a clipped window from second to fifth.
        yield return ("Race", () => Check(new D()
            .Table("events","id",[1],[2]).Role("race","events").At("race",1)
            .Table("fieldData","id bib",[1,12],[2,10],[3,21],[4,5],[5,11]).Role("rider","fieldData")
            .At("rider",3).Property("bib","rider")
            .Table("results","id rider race time",[1,1,1,12],[2,2,1,12],[3,3,1,15],[4,4,1,10],[5,5,1,17],[6,1,2,8])
            .Link("results","rider","rider").Link("results","race","race")
            .Sum("time","results"),
            ["position(field)","count(podium)","3 in podium","ahead","gap","localPace","field[2].bib","field[3].bib",
                "place(field)","time[at(field,1)]","time[at(field,99)]"],
            4,3,0,12,3,14,10,12,4,10,null));

        // 15. Empty, incomplete, and genuinely zero are distinct observations.
        yield return ("Missing", () =>
        {
            string[] results = ["sales","reported","complete"];
            Check(new D().Table("orders","id amount"), results, 0,null,1);
            Check(new D().Table("orders","id amount",[1,4],[2,null]),results,null,4,0);
            Check(new D().Table("orders","id amount",[1,4],[2,-4]),results,0,0,1);
        });
        yield return Labels();

        // 17. Record fields are evaluated in declaration order. The sixth
        // shop ties the fifth. Without WITH TIES, input order breaks the tie.
        yield return ("Performance", () =>
        {
            var data = new D()
            .Table("shops","id",[1],[2],[3],[4],[5],[6]).Role("shop","shops")
            .Link("lines","shop","shop")
            .Table("lines","id shop quantity amount cost",[1,1,1,20,2],[2,2,2,20,4],
                [3,3,3,20,6],[4,4,4,20,8],[5,5,5,20,10],[6,6,6,20,10]).Sum("cost","lines");
            Report(data, [1,1,20,18,.9, 2,2,20,16,.8, 3,3,20,14,.7, 4,4,20,12,.6, 5,5,20,10,.5]);
            const string extra = "show cost by shop in best order shop by cost desc";
            var extended = MetaAnalyticsModel.CreateEmpty();
            Script.ImportCode(extended,File.ReadAllText(SourceFile()) + "\n" + extra + "\n");
            Prepare(data, "Report 1 after appending\n" + extra,
                AnalysisQuery.Report(Binding.Read(Binding.Write(extended,Contract.Value)),data,1),
                [5,10,4,8,3,6,2,4,1,2]);
        });

        // 18-19. With no predecessor the changes are missing. The margin
        // goes from 20% to 30%, while 25 of the additional 50 is profit.
        static D Comparisons() => new D()
            .Table("years","id",[2024],[2025]).Role("year","years")
            .Table("sales","id year revenue profit",[1,2024,100,20],[2,2025,150,45])
            .Link("sales","year","year")
            .Sum("revenue","sales").Sum("profit","sales");
        yield return ("Comparison", () =>
        {
            Report(Comparisons(), [2024,100,null,null,null,20,null,null,null, 2025,150,100,50,.5,45,20,25,1.25]);
            // The input neighbour is 2019. The preceding key is 2020,
            // absent from the selection but still in the ordered domain.
            D Sparse() => new D()
                .Table("years","id",[2019],[2025],[2020]).Role("year","years")
                .Table("sales","id year revenue profit",[1,2019,90,4],[2,2020,80,10],[3,2025,60,15])
                .Link("sales","year","year")
                .Sum("revenue","sales").Sum("profit","sales");
            Report(Sparse().Selected("year",2025), [2025,60,80,-20,-.25,15,10,5,.5]);
            Check(Sparse().At("year",2025).Selected("year",2025),
                ["sales.previous", "sales.previous[year: previous(year)]", "earnings.previous[year: previous(year)]"],
                80,90,4);
        });
        yield return ("Change", () => Check(Comparisons().At("year",2025),
            ["margin","marginChange","incrementalMargin"],.3,.1,.5));

        // 20. Both markets have six equal products in year 1, all admitted by ties.
        // In year 2 market A's sixth falls to 1 of 16. B still admits all six.
        yield return ("Concentration", () =>
        {
            var sales = (from y in new[]{1,2} from m in new[]{"A","B"} from p in Enumerable.Range(1,6)
                         select new object?[]{ $"{y}{m}{p}",y,m,p,y==2 && m=="A" && p==6 ? 1 : 3 }).ToArray();
            var data = new D().Table("years","id",[1],[2]).Role("year","years").At("year",2)
                .Table("markets","id",["A"],["B"]).Role("market","markets")
                .Table("products","id",[1],[2],[3],[4],[5],[6]).Role("product","products")
                .Link("sales","year","year").Link("sales","market","market").Link("sales","product","product")
                .Table("sales","id year market product revenue",sales).Sum("revenue","sales");
            Check(data, ["trend"],-1d/32);
            Check(data.Selected("market","A"), ["trend"],-1d/16);
        });

        yield return ("Regional", () =>
        {
            // The loss at X disappears from detail but remains in the regional
            // subtotal. The 2019 amount participates in neither total nor order.
            var data = new D().Table("regions","id",["N"],["S"]).Role("region","regions")
                .Table("shops","id",["A"],["B"],["X"]).Role("shop","shops")
                .Table("years","id",[2019],[2025]).Role("year","years")
                .Table("quarters","id",[1]).Role("quarter","quarters")
                .Table("sales","id region shop year quarter revenue profit",
                    [1,"N","A",2025,1,20,4],[2,"N","B",2025,1,50,5],[3,"N","X",2025,1,10,-1],
                    [4,"S","A",2025,1,20,8],[5,"N","A",2019,1,150,100])
                .Link("sales","region","region").Link("sales","shop","shop")
                .Link("sales","year","year").Link("sales","quarter","quarter")
                .Sum("revenue","sales").Sum("profit","sales").Formula("margin","profit / revenue");
            Report(data, ["N","B",2025,1,50,5,.1, "N","A",2025,1,20,4,.2, "N",null,2025,1,80,8,.1,
                "S","A",2025,1,20,8,.4, "S",null,2025,1,20,8,.4, null,null,2025,1,100,16,.16]);
        });
        yield return Uncertainty();
        yield return Regression();
        yield return Sampling();
        yield return CashFlows();

        // 26. The report only mentions margin directly. Its two underlying
        // measures are used, including the one expressed in units.
        yield return ("Catalogue", () =>
        {
            var data = new D().Table("catalogue","id name definition unit",
                [1,"Sales","sum(lines.amount)","EUR"],[2,"Units","sum(lines.qty)","ea"],
                [3,"Unit value","Sales / Units","EUR"],[4,"Old price","min(lines.price)","EUR"])
                .Table("reports","id",[10]).Table("links","id consumer dependency",[1,10,3],[2,3,1],[3,3,2])
                .Role("measure","catalogue").Formula("measures","selected measure")
                .Dependencies("links",nodeRole: "measure",label: "name").Constant("currency","EUR");
            Report(data, [1,"Sales","sum(lines.amount)","EUR",null, 3,"Unit value","Sales / Units","EUR","Sales, Units",
                4,"Old price","min(lines.price)","EUR",null]);
            Report(data, [4,"Old price"],1);
        });
        yield return Session();

        // 28. Approved is a snapshot, not an alias for the latest revision.
        yield return ("Revisions", () => Check(new D()
            .Table("versions","id",["v1"],["v2"],["draft"]).Role("version","versions")
            .Constant("approved","v1").Constant("latest","v2")
            .Table("actuals","id amount",[1,102],[2,48]).Sum("Finance.revenue","actuals","amount")
            .Table("plan","id version amount",[1,"v1",120],[2,"v2",135],[3,"draft",999])
            .Link("plan","version","version")
            .Sum("Planning.revenue","plan","amount").Formula("revenue","Finance.revenue").Constant("exchangeRate",1.25),
            ["actual","budget","forecast","variance","revision","adjusted"],150,120,135,30,15,187.5));

        // 29. Two lines share an invoice. Drilling into N / A preserves both
        // occurrences and excludes the other region's line.
        yield return ("Invoice", () =>
        {
            var data = new D().Table("regions","id",["N"],["S"]).Role("region","regions")
                .Table("shops","id",["A"]).Role("shop","shops")
                .Link("lines","region","region").Link("lines","shop","shop")
                .Table("lines","id invoice customer product quantity price amount region shop",
                    [1,70,"Al","X",2,4,8,"N","A"],[2,70,"Al","Y",3,6,18,"N","A"],[3,71,"Bo","X",9,4,36,"S","A"]);
            Report(data, ["N","A",26,"S","A",36]);
            data.At("region","N").At("shop","A");
            Prepare(data,"Drill revenue 0",AnalysisQuery.Drill(Model(),data,"revenue"),
                [70,"Al","X",2,4,8,70,"Al","Y",3,6,18]);
        });

        // 30. Both assignments read originals. Costs stay fixed. A proposal
        // is a separate named result and must not mutate the source inputs.
        yield return ("Expansion", () =>
        {
            var data = new D().Table("years","id",[2025]).Role("year","years")
                .Table("regions","id",["E"],["W"]).Role("region","regions")
                .Table("budget","id year region price volume",[1,2025,"E",20,10],[2,2025,"W",10,50])
                .Link("budget","year","year").Link("budget","region","region")
                .Sum("price","budget").Sum("volume","budget").Formula("profit","(price - 5) * volume");
            Report(data,[2025,"E",150,179.2,29.2, 2025,"W",250,308,58]);
            data.At("year",2025).At("region","E");
            var proposal = AnalysisQuery.Publication(Model(),data);
            if (proposal.Destination != "Planning.proposal" ||
                !proposal.Query.Columns.SequenceEqual(new[]{"price","volume"})) throw new Exception("Wrong destination or assignments.");
            Prepare(data,"Publication 0 to " + proposal.Destination,proposal.Query,[21,11.2]);
            Check(data,["price","volume","profit","original(profit)[expansion]","profit[expansion]"],20,10,150,150,179.2);
        });
    }
}
