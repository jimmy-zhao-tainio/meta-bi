using Meta.Operations.Domain;
using MetaAnalytics.Core;
using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static readonly string[] ApplicationExamples = ["Origin", "Destination", "Independent"];

    private static readonly string[] PolicyExamples = ["Strict", "Fallback"];
    private const string TabReference = "META_ANALYTICS_SQL_APPLICATION";
    private const string CubeReference = "META_ANALYTICS_MULTI_APPLICATION";

    private static async Task<InMemoryWorkspace> ReimportApplication(string file)
    {
        var script = new AnalyticsScriptService();
        var source = MetaAnalyticsModel.CreateEmpty();
        script.ImportFile(source, FileAt(file));
        var persisted = await PersistAnalysis(source, "Analytics");
        script.ExportFile(new MetaAnalyticsWorkspaceBinding().Read(persisted), FileAt("RoundTrip.mas"));
        var copy = MetaAnalyticsModel.CreateEmpty();
        script.ImportFile(copy, FileAt("RoundTrip.mas"));
        var reopened = await PersistAnalysis(copy, "Reimported");
        if (InMemoryWorkspaceComparer.FindDifference(persisted, reopened) is { } difference)
            throw new InvalidOperationException($"{file} changed on reimport. {difference}");
        return reopened;
    }

    private static async Task PrepareApplicationTargets(string name, InMemoryWorkspace source)
    {
        var original = source.Clone();
        var sql = AnalysisConversion.ProjectSqlServer(source);
        var (table, _) = await PrepareTargets(name, sql.Projection, withReports: true);
        Tabular.Prepare(table, FileAt("Tabular-deployment"), TabReference, sql);
        await Multi.PrepareAsync(FileAt("Multi"), FileAt("Multi-deployment"), CubeReference, sql);
        if (InMemoryWorkspaceComparer.FindDifference(original, source) is { } difference)
            throw new InvalidOperationException($"Projection changed the source model. {difference}");
    }

    private static async Task PrepareFestival()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Festival");
        Directory.CreateDirectory(root);
        File.Copy(Path.Combine(AppContext.BaseDirectory, "Festival.mas"), FileAt("Festival.mas"));
        var source = await ReimportApplication("Festival.mas");
        var tables = new MetaAnalyticsWorkspaceBinding().Read(source).TableList.Select(t => t.Name);
        if (!tables.Order(StringComparer.Ordinal).SequenceEqual(["Movie", "Screening"]))
            throw new InvalidDataException("Expected one movie catalogue and one screening source.");
        await PrepareApplicationTargets("Festival", source);
        root = parent;
    }

    private static async Task PrepareApplications(bool policies = false)
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        var scripts = new AnalyticsScriptService();
        foreach (var name in policies ? PolicyExamples : ApplicationExamples.Append("Unresolved"))
        {
            root = Path.Combine(parent, name);
            Directory.CreateDirectory(root);
            var application = name switch
            {
                "Origin" or "Strict" => "apply airport via Flight.Origin",
                "Fallback" => "apply airport via Flight.Origin unknown 0",
                "Destination" => "apply airport via Flight.Destination",
                "Independent" => "apply airport independent",
                "Unresolved" => "apply airport unresolved",
                _ => throw new ArgumentOutOfRangeException(nameof(name))
            };
            var model = MetaAnalyticsModel.CreateEmpty();
            scripts.ImportFile(model, Path.Combine(AppContext.BaseDirectory, "Travel.mas"));
            if (name != "Unresolved") scripts.ImportCode(model, "model Travel\n" + application);
            scripts.ExportFile(model, FileAt("Travel.mas"));
            var reopened = await ReimportApplication("Travel.mas");
            if (File.ReadLines(FileAt("RoundTrip.mas")).Last(line => !string.IsNullOrWhiteSpace(line)) != application)
                throw new InvalidDataException($"The exported script lost '{application}'.");
            Log($"Reloaded {application} through two workspaces and a script.");

            // Only the reimported graph supplies the application to projection.
            if (name == "Unresolved")
            {
                try { AnalysisConversion.Project(reopened); }
                catch (InvalidOperationException ex) when (ex.Message.Contains("unresolved", StringComparison.OrdinalIgnoreCase))
                {
                    Log("Projection rejected the unresolved application. " + ex.Message);
                    continue;
                }
                throw new InvalidOperationException("Projection accepted an unresolved airport.");
            }
            await PrepareApplicationTargets(name, reopened);
        }
        root = parent;
    }

    private static async Task DeployApplication(string catalog, string db, bool process = true)
    {
        await Tabular.DeployPreparedAsync(FileAt("Tabular-deployment"), TabReference, TabServer, catalog, "localhost", db, process);
        await Multi.DeployPreparedAsync(FileAt("Multi-deployment"), CubeReference, CubeServer, catalog, "localhost", db, process);
    }

    private static async Task RunPolicies()
    {
        var parent = root;
        var db = CreateFixture(ApplicationData.PolicySql, ApplicationData.OrphanSql);
        var originals = new Dictionary<string, string>();
        foreach (var name in PolicyExamples)
        {
            root = Path.Combine(parent, name);
            await DeployApplication(db + "_" + name, db);
            originals[name] = Snapshot(db + "_" + name, "before");
        }
        root = parent;
        CheckReports(PolicyExamples, "before", db, false);
        Fixture.Change(db, ApplicationData.OrphanSql);
        CheckReports(PolicyExamples, "unrefreshed", db, false);
        root = Path.Combine(parent, "Fallback");
        await Refresh(db + "_Fallback", originals["Fallback"]);
        root = Path.Combine(parent, "Strict");
        await RequireStrictRejection(db + "_Strict", originals["Strict"], "after");
        root = parent;
        // Failed processing must preserve the previous valid snapshot.
        CheckReports(PolicyExamples, "after", db, true);
    }

    private static async Task RequireStrictRejection(string strict, string original, string phase)
    {
        await RejectOrphan("Tabular", () => Tabular.ProcessAsync(TabServer, strict));
        await RejectOrphan("Multidimensional", () =>
        {
            Multi.Refresh(CubeServer, strict);
            return Task.CompletedTask;
        });
        if (Snapshot(strict, phase) != original)
            throw new InvalidOperationException("Failed processing changed the strict definitions.");

        static async Task RejectOrphan(string engine, Func<Task> process)
        {
            try { await process(); }
            catch (Exception ex) when (ex.ToString().Contains("Unresolved analytical reference.", StringComparison.Ordinal))
            {
                Log(engine + " rejected the unresolved reference during refresh.");
                return;
            }
            throw new InvalidOperationException(engine + " accepted an unresolved reference.");
        }
    }
}
