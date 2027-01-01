using MetaAnalytics.Script;
using Microsoft.AnalysisServices.AdomdClient;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static async Task RunSampling()
    {
        await RunReports(["Sampling"], SamplingData.InitialSql, SamplingData.ChangeSql);
        var db = ReadDatabase();
        var catalog = db + "_Sampling";
        var parent = root;
        root = Path.Combine(parent, "Sampling");
        var original = Snapshot(catalog, "valid");
        try
        {
            // Same total population, different allocation of members.
            Fixture.Change(db, "UPDATE dbo.Customer SET grp=0 WHERE CustomerKey=501;");
            await Refresh(catalog, original, "resized");
            foreach (var (ext, server) in new[] { ("dax",TabServer), ("mdx",CubeServer) })
            {
                foreach (var request in new[] { "request", "members" })
                {
                    // A server-side error can close the ADOMD connection.
                    using var connection = new AdomdConnection($"Data Source={server};Initial Catalog={catalog};Integrated Security=SSPI");
                    connection.Open();
                    using var command = new AdomdCommand(File.ReadAllText(FileAt($"{request}.{ext}")), connection);
                    try
                    {
                        if (ext == "dax")
                        {
                            using var rows = command.ExecuteReader();
                            while (rows.Read()) _ = rows.GetValue(request == "request" ? 0 : 1);
                        }
                        else
                        {
                            var cells = command.ExecuteCellSet();
                            _ = request == "request" ? cells.Cells[0].Value : cells.Cells[1,0].Value;
                        }
                    }
                    catch (AdomdErrorResponseException error) when (
                        error.Message.Contains("Sampling frame changed", StringComparison.OrdinalIgnoreCase))
                    {
                        Log($"{request}.{ext} rejected changed stratum sizes.");
                        continue;
                    }
                    throw new InvalidDataException($"{request}.{ext} accepted a different sampling frame.");
                }
            }
        }
        finally
        {
            Fixture.Change(db, "UPDATE dbo.Customer SET grp=1 WHERE CustomerKey=501;");
            await Refresh(catalog, original, "restored");
            root = parent;
        }
        CheckReports(["Sampling"], "restored", db, true);
    }

    private static async Task PrepareSampling()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Sampling");
        await Prepare("Sampling", """
            model Sampling
            stored {
                domain Customer(key CustomerKey: Int32, grp: Int32, feed: Int32)
                domain Region(key RegionKey: Int32)
                domain Visitor(key VisitorKey: Int32)
                role customer: Customer
                role region: Region
                role visitor: Visitor
                source Enrolment(key id: Customer, region: Region) by customer = id, region = region
                source Visits(key id: Int32, visitor: Visitor) by visitor = visitor
            }
            """, new ReportBindings([], [])
            {
                SampleFrames = [new("customer", "region", "grp", [251,251])],
                InputOrders = [new("customer", "feed")],
                ObservedRoles = [new("visitor", "Visits")]
            }, summary: [new("survey", Count: true), new("reach")],
            members: new("customer", ["survey"]));
        root = parent;
    }
}
