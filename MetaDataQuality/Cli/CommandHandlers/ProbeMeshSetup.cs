using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using Meta.Integration;
using Meta.Operations.Domain;
using MetaCli.Core;

internal static class ProbeMeshSetup
{
    private const string Recipe = "ViewProbe.Run.MetaMesh";

    public static async Task ConfigureAsync()
    {
        if (Console.IsInputRedirected)
            Console.InputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        var destination = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Ask("New probe directory")));
        if (Path.Exists(destination))
            throw new IOException($"Choose a new directory. '{destination}' already exists.");

        var system = ReadDatabase(Ask("Database containing the transform views"), "META_DQ_SQL");
        var schema = Ask("Schema containing the transform views", "dbo");
        var defaultSchema = Ask("Default schema for unqualified references", "dbo");
        var databases = new List<ProbeDatabase> { system };
        while (Ask("Additional source database (Enter to finish)", "") is { Length: > 0 } name)
        {
            if (databases.Any(db => db.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException($"Database '{name}' is already included.");
            var source = ReadDatabase(name, $"META_DQ_SOURCE_{databases.Count}");
            if (databases.Any(db => db.Environment.Equals(source.Environment, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException("Each database needs its own connection variable.");
            databases.Add(source);
        }

        Console.WriteLine("Standard view-to-target rules (first match wins):");
        var rules = ProbeRecipe.StandardRules();
        foreach (var rule in rules) Console.WriteLine($"  {rule.Source} -> {rule.Target}");
        switch (Ask("Target naming rules (standard/custom/none)", "standard").ToLowerInvariant())
        {
            case "standard": break;
            case "none": rules.Clear(); break;
            case "custom":
                rules.Clear();
                while (Ask("Source pattern, e.g. {schema}.{name}_LoadView (Enter to finish)", "") is { Length: > 0 } pattern)
                    rules.Add(new(pattern, Ask("Target pattern, e.g. {schema}.{name}")));
                break;
            default: throw new ArgumentException("Choose standard, custom or none.");
        }

        var site = await TypedWorkspaceModelMapper.LoadStateAsync(Path.Combine(AppContext.BaseDirectory, "Probe.MetaMesh"));
        var run = new InMemoryWorkspace(site.Model, new GenericInstance { ModelName = site.Instance.ModelName });
        var siteMesh = site.Instance.RecordsByEntity["Mesh"].Single();
        run.Instance.GetOrCreateEntityRecords("Mesh").Add(new GenericRecord
        {
            Id = siteMesh.Id, Values = { ["Name"] = $"{system.Name} DQ snapshot", ["RootPath"] = "." }
        });
        siteMesh.Values["Name"] = $"{system.Name} DQ probe";
        siteMesh.Values["Description"] = "Import a fresh SQL view snapshot or run the deployed checks.";
        ProbeRecipe.Configure(site.Instance, run.Instance, siteMesh.Id, databases, schema, defaultSchema, rules);

        var staging = destination + ".setup-" + Guid.NewGuid().ToString("N");
        try
        {
            await WorkspaceSurface.CreateAsync(site, staging, "xml");
            await WorkspaceSurface.CreateAsync(run, Path.Combine(staging, Recipe), "xml");
            Directory.Move(staging, destination);
        }
        finally
        {
            if (Directory.Exists(staging)) Directory.Delete(staging, recursive: true);
        }
        Console.WriteLine($"Configured {destination}");
        Console.WriteLine($"meta-mesh run --workspace \"{destination}\" --operation import --verbose");
    }

    public static async Task ImportAsync()
    {
        var recipePath = Path.GetFullPath(Recipe);
        if (!File.Exists(Path.Combine(recipePath, "workspace.meta")))
            throw new InvalidOperationException($"Run import from a configured probe. Missing '{recipePath}'.");
        var recipe = await TypedWorkspaceModelMapper.LoadStateAsync(recipePath);
        var stamp = DateTime.UtcNow.ToString("yyyyMMdd'T'HHmmssfff'Z'", System.Globalization.CultureInfo.InvariantCulture);
        var snapshot = Path.GetFullPath(Path.Combine("Snapshots", $"{stamp}-{Guid.NewGuid():N}"));
        var pending = Path.Combine(snapshot, "Collecting.MetaMesh");
        var destination = Path.Combine(snapshot, "Probe.MetaMesh");
        // Binding records the absolute locations of its inputs. Keep all data at its final path.
        recipe.Instance.RecordsByEntity["Mesh"].Single().Values["RootPath"] = "..";
        await WorkspaceSurface.CreateAsync(recipe, pending, "xml");
        var start = new ProcessStartInfo("meta-mesh") { UseShellExecute = false, WorkingDirectory = snapshot };
        foreach (var arg in new[] { "run", "--workspace", pending, "--operation", "collect", "--verbose" })
            start.ArgumentList.Add(arg);
        Console.WriteLine($"Collecting in {pending}");
        using var child = Process.Start(start) ?? throw new InvalidOperationException("Could not start meta-mesh.");
        await child.WaitForExitAsync();
        if (child.ExitCode != 0)
            throw new MetaCliExitException(child.ExitCode, $"Import failed. Partial evidence: {pending}");
        Directory.Move(pending, destination);
        Console.WriteLine($"Snapshot: {destination}");
        Console.WriteLine($"meta-mesh run --workspace \"{destination}\" --operation inspect --verbose");
        Console.WriteLine($"meta-mesh run --workspace \"{destination}\" --operation deploy --verbose");
    }

    private static ProbeDatabase ReadDatabase(string name, string defaultVariable)
    {
        var variable = Ask($"Connection environment variable for {name}", defaultVariable);
        if (!Regex.IsMatch(variable, @"\A[A-Za-z_][A-Za-z0-9_]*\z"))
            throw new ArgumentException("Enter the environment variable name, for example META_DQ_SQL.");
        return new(name, variable);
    }

    private static string Ask(string prompt, string? defaultValue = null)
    {
        Console.Write(defaultValue is { Length: > 0 } ? $"{prompt} [{defaultValue}]: " : $"{prompt}: ");
        var line = Console.ReadLine() ?? throw new EndOfStreamException("Setup ended before all answers were supplied.");
        var value = line.Trim();
        return value.Length > 0 ? value : defaultValue ?? throw new ArgumentException($"A value is required for '{prompt}'.");
    }
}
