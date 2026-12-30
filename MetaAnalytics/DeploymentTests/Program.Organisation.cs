using MetaAnalytics.Script;
using Microsoft.AnalysisServices.AdomdClient;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static async Task RunOrganisation()
    {
        await RunReports(["Organisation"], OrganisationData.InitialSql, OrganisationData.ChangeSql);
        var db = ReadDatabase();
        var catalog = db + "_Organisation";
        var parent = root;
        root = Path.Combine(parent, "Organisation");
        var original = Snapshot(catalog, "valid");
        try
        {
            // The refreshed branch ends five links below 80. Moving 80 under
            // 30 adds two more. Moving it under 70 makes a cycle instead.
            foreach (var (phase, manager) in new[] { ("depth",30), ("cycle",70), ("orphan",999) })
            {
                Fixture.Change(db, FormattableString.Invariant($"UPDATE dbo.Employee SET manager={manager} WHERE EmployeeKey=80;"));
                await Refresh(catalog, original, phase);
                foreach (var (ext, server) in new[] { ("dax",TabServer), ("mdx",CubeServer) })
                {
                    using var connection = new AdomdConnection($"Data Source={server};Initial Catalog={catalog};Integrated Security=SSPI");
                    connection.Open();
                    using var command = new AdomdCommand(File.ReadAllText(FileAt("request." + ext)),connection);
                    try
                    {
                        if (ext == "dax")
                        {
                            using var rows = command.ExecuteReader();
                            while (rows.Read()) _ = rows.GetValue(1);
                        }
                        else
                        {
                            var cells = command.ExecuteCellSet();
                            for (int i = 0; i < cells.Axes[1].Positions.Count; i++) _ = cells.Cells[1,i].Value;
                        }
                    }
                    catch (AdomdErrorResponseException error) when (
                        error.Message.Contains("Invalid hierarchy", StringComparison.OrdinalIgnoreCase) ||
                        error.Message.Contains("Invalid parent hierarchy", StringComparison.OrdinalIgnoreCase))
                    {
                        Log($"{ext} rejected {phase}.");
                        continue;
                    }
                    throw new InvalidDataException($"{ext} failed to reject {phase}.");
                }
            }
        }
        finally
        {
            Fixture.Change(db, "UPDATE dbo.Employee SET manager=0 WHERE EmployeeKey=80;");
            await Refresh(catalog, original, "restored");
            root = parent;
        }
        CheckReports(["Organisation"], "restored", db, true);
    }

    private static async Task PrepareOrganisation()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Organisation");
        await Prepare("Organisation", """
            module Organisation
            domain Employee(key EmployeeKey: Int32, manager: Int32)
            role employee: Employee
            source Pay(key id: Int32, employee: Employee, amount: Int64) by employee = employee
            salary = sum(Pay.amount)
            """, new ReportBindings([], []) { Hierarchies = [new("employee", 0, 6)] },
            members: new("employee", ["team","peers","management","payroll"])
            {
                Counts = ["team","peers","management"]
            });
        root = parent;
    }
}
