using Meta.Integration;
using MetaTabular;
using Amo = Microsoft.AnalysisServices;
using Tom = Microsoft.AnalysisServices.Tabular;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static string ReadDatabase()
    {
        var name = File.ReadAllText(FileAt("database.txt"));
        if (!name.StartsWith("MetaBiBy20_", StringComparison.Ordinal) ||
            name.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '_'))
            throw new InvalidDataException("Unexpected test database.");
        return name;
    }

    private static async Task RunLive()
    {
        var db = CreateFixture(Fixture.InitialSql, Fixture.ChangeSql);
        await Deploy(db, db);
        var original = Snapshot(db, "before");
        Check("before", db, Before);
        Log("Changing SQL data.");
        Fixture.Change(db);
        Check("unrefreshed", db, Before);
        await Refresh(db, original);
        Check("after", db, After);
    }

    private static string CreateFixture(string initial, string change)
    {
        var db = "MetaBiBy20_" + Guid.NewGuid().ToString("N");
        using (var stream = new StreamWriter(File.Open(FileAt("database.txt"), FileMode.CreateNew)))
            stream.Write(db);
        File.WriteAllText(FileAt("initial.sql"), initial);
        File.WriteAllText(FileAt("mutation.sql"), change);
        Log($"Creating relational fixture {db} on localhost.");
        Fixture.Create(db, initial);
        return db;
    }

    private static async Task Deploy(string db, string sql)
    {
        var tabular = new MetaTabularWorkspaceBinding().Read(
            await TypedWorkspaceModelMapper.LoadStateAsync(FileAt("Tabular")));
        Log($"Deploy and process {TabServer}.");
        await Tabular.DeployAsync(tabular, TabServer, db, "localhost", sql, FileAt("Tabular-deployment"));
        Log($"Deploy and process {CubeServer}.");
        await Multi.DeployAsync(FileAt("Multi"), CubeServer, db, "localhost", sql);
    }

    private static async Task Refresh(string db, string original, string phase = "after")
    {
        Log($"Refresh data on {TabServer}.");
        await Tabular.ProcessAsync(TabServer, db);
        Log($"Process full on {CubeServer}.");
        Multi.Refresh(CubeServer, db);
        var current = Snapshot(db, phase);
        if (original != current)
            throw new InvalidOperationException("The identities or deployed definitions changed.");
        Log("Unchanged deployed definitions and database identities verified.");
    }

    private static string Snapshot(string db, string phase)
    {
        using var tab = new Tom.Server();
        using var multi = new Amo.Server();
        tab.Connect($"Data Source={TabServer}");
        multi.Connect($"Data Source={CubeServer}");
        var tableDb = tab.Databases.FindByName(db) ?? throw new InvalidOperationException("Missing Tabular database.");
        var cubeDb = multi.Databases.FindByName(db) ?? throw new InvalidOperationException("Missing cube database.");
        var formulas = tableDb.Model.Tables.SelectMany(t => t.Measures.Select(m =>
            $"{t.Name}.{m.Name} = {m.Expression}")).OrderBy(x => x, StringComparer.Ordinal).ToArray();
        var commands = cubeDb.Cubes.Cast<Amo.Cube>().SelectMany(c => c.MdxScripts.Cast<Amo.MdxScript>())
            .SelectMany(x => x.Commands.Cast<Amo.Command>()).Select(x => x.Text).ToArray();
        if (formulas.Length == 0 || commands.Length == 0)
            throw new InvalidOperationException("Missing deployed definitions.");
        var snapshot = $"Tabular {tableDb.ID} {tableDb.CreatedTimestamp:O}\n" + string.Join("\n", formulas)
            + $"\nMultidimensional {cubeDb.ID} {cubeDb.CreatedTimestamp:O}\n" + string.Join("\n", commands);
        File.WriteAllText(FileAt(phase + "-definitions.txt"), snapshot);
        return snapshot;
    }
}
