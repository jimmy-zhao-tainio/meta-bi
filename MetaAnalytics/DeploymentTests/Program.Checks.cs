using System.Globalization;
using Microsoft.AnalysisServices.AdomdClient;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    // Independent fractions from the source rows. No target expression or native
    // result participates in deriving these values. Null means an empty cell.
    private sealed record Probe(string Id, int Year, int[] Markets, int[] Products,
        int? ProductRow, params (string Name, double? Expected)[] Readings)
    {
        public int? MarketRow { get; init; }
    }

    private static readonly Probe[] Before =
    [
        new("first", 2023, [], [], null, ("revenue",36), ("typicalMarket",1), ("trend",null)),
        new("both", 2024, [], [], null, ("revenue",34), ("concentration",30d/34), ("typicalMarket",31d/32), ("trend",-1d/32)),
        new("strict", 2024, [1], [], null, ("revenue",16), ("concentration",15d/16), ("trend",-1d/16)),
        new("six-tied", 2024, [2], [], null, ("revenue",18), ("concentration",1), ("trend",0)),
        new("selection", 2024, [1,2], [2,3,4,5,6], null, ("revenue",28), ("typicalMarket",1), ("trend",0)),
        new("split", 2024, [1], [], 1, ("revenue",3), ("share",3d/16)),
        new("visible", 2024, [1], [2,3,4,5,6], 6, ("revenue",1), ("share",1d/13))
    ];

    private const double UpdatedMean = 351d/391;
    private static readonly Probe[] After =
    [
        Before[0],
        new("both", 2024, [], [], null, ("revenue",40), ("concentration",1), ("typicalMarket",UpdatedMean), ("trend",-40d/391)),
        new("strict", 2024, [1], [], null, ("revenue",23), ("concentration",21d/23), ("trend",-2d/23)),
        new("tie-broken", 2024, [2], [], null, ("revenue",17), ("concentration",15d/17), ("trend",-2d/17)),
        new("new-leader", 2024, [1], [], 6, ("revenue",9), ("share",9d/23)),
        new("exclude-leader", 2024, [1], [1,2,3,4,5], null, ("revenue",14), ("concentration",1), ("trend",0)),
        new("gap", 2026, [], [], null, ("revenue",83), ("typicalMarket",35d/38), ("trend",35d/38-UpdatedMean)),
        new("cutoff", 2026, [1], [], null, ("revenue",38), ("concentration",35d/38), ("trend",35d/38-21d/23)),
        new("new-product", 2026, [1], [], 7, ("revenue",9), ("share",9d/38)),
        new("small", 2026, [2], [], null, ("revenue",7), ("concentration",1), ("trend",2d/17)),
        new("new-market", 2026, [3], [], null, ("revenue",38), ("concentration",32d/38), ("trend",null)),
        new("zero", 2026, [4], [], null, ("revenue",0), ("concentration",null), ("typicalMarket",null), ("trend",null)),
        new("empty", 2026, [5], [], null, ("revenue",null), ("concentration",null), ("typicalMarket",null), ("trend",null)),
        new("subset", 2026, [1,2], [], null, ("revenue",45), ("typicalMarket",73d/76), ("trend",73d/76-UpdatedMean)),
        new("first-six", 2026, [1], [1,2,3,4,5,6], null, ("revenue",26), ("concentration",25d/26), ("trend",25d/26-21d/23)),
        new("noncontiguous", 2026, [1], [1,3,4,5,6,8], null, ("revenue",21), ("concentration",20d/21), ("trend",-1d/21)),
        new("outer-market", 2026, [1,2], [], null, ("revenue",7), ("concentration",1), ("typicalMarket",73d/76),
            ("trend",73d/76-UpdatedMean)) { MarketRow = 2 },
        new("signed", 2027, [1], [], null, ("revenue",27), ("concentration",1)),
        new("signed-tie", 2027, [2], [], null, ("revenue",25), ("concentration",1)),
        new("signed-cut", 2027, [3], [], null, ("revenue",24), ("concentration",27d/24))
    ];

    private static string Dax(Probe p)
    {
        var args = new List<string>();
        if (p.ProductRow.HasValue) args.Add("'Product'[ProductKey]");
        if (p.MarketRow.HasValue) args.Add("'Market'[MarketKey]");
        args.Add($"TREATAS({{{p.Year}}}, 'Year'[YearKey])");
        if (p.Markets.Length > 0) args.Add($"TREATAS({{{string.Join(",", p.Markets)}}}, 'Market'[MarketKey])");
        if (p.Products.Length > 0) args.Add($"TREATAS({{{string.Join(",", p.Products)}}}, 'Product'[ProductKey])");
        args.Add("\"keep\", 1"); // retain the row even if every measure is blank
        args.AddRange(p.Readings.Select(r => $"\"{r.Name}\", [{r.Name}]"));
        var result = $"SUMMARIZECOLUMNS(\n  {string.Join(",\n  ",args)}\n)";
        if (p.ProductRow.HasValue) result = $"FILTER({result}, 'Product'[ProductKey] = {p.ProductRow})";
        if (p.MarketRow.HasValue) result = $"FILTER({result}, 'Market'[MarketKey] = {p.MarketRow})";
        return $"EVALUATE {result}";
    }

    private static string Mdx(Probe p)
    {
        var axes = new List<string>();
        void Restrict(string dim, int[] keys)
        {
            if (keys.Length > 0)
                axes.Add("{" + string.Join(", ", keys.Select(k => $"[{dim}].[{dim}Key].&[{k}]")) + "} ON " + axes.Count);
        }
        Restrict("Market",p.Markets);
        Restrict("Product",p.Products);
        var cube = axes.Count == 0 ? "[Concentration]" : $"(SELECT {string.Join(", ", axes)} FROM [Concentration])";
        var row = p.ProductRow.HasValue ? $", {{[Product].[ProductKey].&[{p.ProductRow}]}} ON 1" : "";
        if (p.MarketRow.HasValue) row = $", {{[Market].[MarketKey].&[{p.MarketRow}]}} ON 1";
        return "SELECT {" + string.Join(", ",p.Readings.Select(r => $"[Measures].[{r.Name}]"))
            + $"}} ON 0{row}\nFROM {cube}\nWHERE ([Year].[YearKey].&[{p.Year}])";
    }

    private static object?[] Execute(AdomdConnection connection, string query, bool dax, int count)
    {
        using var command = new AdomdCommand(query,connection) { CommandTimeout = 45 };
        if (dax)
        {
            using var reader = command.ExecuteReader();
            if (!reader.Read() || reader.FieldCount < count) throw new InvalidDataException("Missing row.");
            var row = Enumerable.Range(reader.FieldCount-count,count).Select(i => reader.GetValue(i)).ToArray();
            if (reader.Read()) throw new InvalidDataException("Extra row.");
            return row;
        }
        var cells = command.ExecuteCellSet().Cells;
        if (cells.Count != count) throw new InvalidDataException("Unexpected number of cells.");
        return Enumerable.Range(0,count).Select(i => cells[i].Value).ToArray();
    }

    private static void Check(string phase, string db, Probe[] probes)
    {
        var directory = Directory.CreateDirectory(FileAt(phase)).FullName;
        using var results = new StreamWriter(Path.Combine(directory, "readings.tsv"));
        results.WriteLine("query\tmeasure\texpected\tactual\tnative type\tstatus");
        var failures = 0;
        var checkedCells = 0;
        foreach (var dax in new[]{true,false})
        {
            var server = dax ? TabServer : CubeServer;
            using var connection = new AdomdConnection($"Data Source={server};Initial Catalog={db};Integrated Security=SSPI");
            connection.Open();
            foreach (var probe in probes)
            {
                var query = dax ? Dax(probe) : Mdx(probe);
                var file = probe.Id + (dax ? ".dax" : ".mdx");
                File.WriteAllText(Path.Combine(directory,file),query);
                try
                {
                    var row = Execute(connection,query,dax,probe.Readings.Length);
                    for (int i=0; i<row.Length; i++)
                    {
                        var (name,expected) = probe.Readings[i];
                        var value = row[i];
                        var actual = value is null or DBNull ? "empty" : Convert.ToString(value,CultureInfo.InvariantCulture);
                        var ok = expected.HasValue ? value is double or float or decimal or long or int
                            && Math.Abs(Convert.ToDouble(value,CultureInfo.InvariantCulture) - expected.Value) <= 1e-10
                            : value is null or DBNull;
                        var wanted = expected?.ToString("R",CultureInfo.InvariantCulture) ?? "empty";
                        results.WriteLine($"{file}\t{name}\t{wanted}\t{actual}\t{value?.GetType().Name}\t{(ok ? "pass" : "FAIL")}");
                        checkedCells++;
                        if (!ok) failures++;
                    }
                }
                catch (Exception ex)
                {
                    File.WriteAllText(Path.Combine(directory,file+".error.txt"),ex.ToString());
                    results.WriteLine($"{file}\t\t\t\t\tERROR {ex.Message.ReplaceLineEndings(" ")}");
                    failures++;
                }
            }
        }
        Log($"{phase} checked {checkedCells} native cells, {failures} failures.");
        if (failures != 0) throw new InvalidDataException($"Inspect {directory}.");
        // The same calculations as authored report expressions. The 2026
        // predecessor is 2024. The three 2027 markets give (1+1+27/24)/3.
        object?[][] annual = probes == After
            ? [
                [2023, 1, null, 1, null, null],
                [2024, UpdatedMean, UpdatedMean-1, .90, 1, null],
                [2026, 35d/38, 35d/38-UpdatedMean, .92, .90, 1],
                [2027, 25d/24, 25d/24-35d/38, 1.04, .92, .90]
              ]
            : [
                [2023, 1, null, 1, null, null],
                [2024, 31d/32, -1d/32, .97, 1, null]
              ];
        CheckReports(["Concentration"], phase + "-report", db, probes == After, annual);
    }
}
