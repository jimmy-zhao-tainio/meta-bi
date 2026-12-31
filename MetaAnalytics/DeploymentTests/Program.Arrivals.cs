using Microsoft.AnalysisServices.AdomdClient;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    // Airport zero remains a real member, even when its measure is empty.
    // These are independently specified results, including the shape of the axis.
    private sealed record Arrival(string Name, string Sql, bool Complete, object?[][] Rows);
    private static readonly Arrival[] Arrivals =
    [
        new("neither", "", false, [[0,17]]),
        new("first", "INSERT dbo.Airport VALUES (41,N'A');", false, [[0,7],[41,10]]),
        new("both", "INSERT dbo.Airport VALUES (42,N'B');", true, [[0,null],[41,10],[42,7]]),
        new("removed", "DELETE FROM dbo.Airport WHERE AirportID = 41;", false, [[0,10],[42,7]])
    ];

    private static async Task RunArrivals()
    {
        var parent = root;
        var db = CreateFixture(ApplicationData.ArrivalsSql, string.Join("\n", Arrivals.Select(a => a.Sql)));
        var originals = new Dictionary<string, string>();
        // Deploy both policies before attempting to process either. Strict
        // starts without a valid snapshot and must recover on refresh alone.
        foreach (var name in PolicyExamples)
        {
            root = Path.Combine(parent, name);
            await DeployApplication(db + "_" + name, db, process: false);
            originals[name] = Snapshot(db + "_" + name, "deployed");
        }
        root = parent;

        Arrival? previous = null;
        Arrival? lastStrict = null;
        foreach (var current in Arrivals)
        {
            if (previous != null)
            {
                Fixture.Change(db, current.Sql);
                CheckReports(["Fallback"], current.Name + "-stale", db, false, previous.Rows);
            }
            CheckFlightSource(db, current);
            root = Path.Combine(parent, "Fallback");
            await Refresh(db + "_Fallback", originals["Fallback"], current.Name);
            root = Path.Combine(parent, "Strict");
            if (current.Complete)
            {
                await Refresh(db + "_Strict", originals["Strict"], current.Name);
                lastStrict = current;
            }
            else await RequireStrictRejection(db + "_Strict", originals["Strict"], current.Name);
            root = parent;
            CheckArrivalReport(db, "Fallback", current.Name, current);
            if (lastStrict != null)
                CheckArrivalReport(db, "Strict", current.Name, lastStrict);
            previous = current;
        }
    }

    private static void CheckArrivals(string db)
    {
        CheckFlightSource(db, Arrivals[^1]);
        CheckArrivalReport(db, "Fallback", "recheck", Arrivals[^1]);
        CheckArrivalReport(db, "Strict", "recheck", Arrivals.Last(a => a.Complete));
    }

    private static void CheckFlightSource(string db, Arrival current)
    {
        using var connection = Fixture.OpenFixture(db);
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT id, Origin, Destination, PassengerCount FROM dbo.Flight ORDER BY id;
            SELECT AirportID FROM dbo.Airport ORDER BY AirportID;
            """;
        using var reader = command.ExecuteReader();
        foreach (var (id, origin, passengers) in new[] { (1,41,10), (2,42,7) })
            if (!reader.Read() || reader.GetInt32(0) != id || reader.GetInt32(1) != origin ||
                reader.GetInt32(2) != 0 || reader.GetInt64(3) != passengers)
                throw new InvalidDataException("A flight changed during a catalogue-only refresh.");
        if (reader.Read() || !reader.NextResult()) throw new InvalidDataException("Unexpected flight count or missing catalogue.");
        foreach (var row in current.Rows)
            if (!reader.Read() || !reader.GetInt32(0).Equals(row[0]))
                throw new InvalidDataException($"Missing or unexpected member during {current.Name}.");
        if (reader.Read()) throw new InvalidDataException("Unexpected catalogue member.");
        Log($"Verified {current.Name} catalogue and unchanged flight rows.");
    }

    private static void CheckArrivalReport(string db, string name, string phase, Arrival expected)
    {
        CheckReports([name], phase + "-" + name, db, false, expected.Rows);
        // Independently ask the deployed measure for its ungrouped value.
        // Never reconstruct the total from the displayed member rows.
        foreach (var dax in new[] { true, false })
        {
            var server = dax ? TabServer : CubeServer;
            using var connection = new AdomdConnection($"Data Source={server};Initial Catalog={db}_{name};Integrated Security=SSPI");
            connection.Open();
            using var command = new AdomdCommand(dax
                ? "EVALUATE ROW(\"total\", [passengers])"
                : "SELECT {[Measures].[passengers]} ON 0 FROM [Travel]", connection);
            var totals = new List<object?>();
            ReadRows(command, dax, 1, row => totals.Add(row[0]));
            if (totals.Count != 1 || totals[0] is not (int or long or double or decimal) ||
                Convert.ToDecimal(totals[0]) != 17m)
                throw new InvalidDataException($"Expected 17 passengers for {phase} on {server} ({name}).");
            Log($"{phase} {name} {server} total {totals[0]}.");
        }
    }
}
