using MetaCli.Core;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Cli.Application;

internal static class ApplicationSetup
{
    internal const string Configuration = "DataQuality.MetaDataQualityApplication";
    internal const string Mesh = "DataQuality.MetaMesh";

    public static string? Create(MetaCliInvocation invocation, Action<string> info)
    {
        var templates = Path.Combine(AppContext.BaseDirectory, "DataQuality");
        var template = Path.Combine(templates, "MetaDataQualityApplication");
        var mesh = Path.Combine(templates, Mesh);
        if (!File.Exists(Path.Combine(template, "workspace.meta")) || !File.Exists(Path.Combine(mesh, "workspace.meta")))
            throw new InvalidOperationException("The installed MetaDataQuality application templates are missing.");

        var destination = invocation.Optional("application");
        var configuration = invocation.Optional("configuration");
        var databases = invocation.Values("database");
        var references = invocation.Values("reference");
        var key = invocation.Optional("key");
        var variable = invocation.Optional("connection-env");
        var suffix = invocation.Optional("target-view-suffix");
        var replacement = invocation.Optional("target-table-suffix");
        var ignored = invocation.Values("ignore-column");
        if (suffix is null && (replacement is not null || ignored.Count > 0))
            throw new InvalidOperationException("Supply --target-view-suffix with --target-table-suffix or --ignore-column.");
        if (databases.Count == 0 && (references.Count != 0 || key is not null || variable is not null || suffix is not null))
            throw new InvalidOperationException("Supply --database with --reference, --key, --connection-env or --target-view-suffix.");
        if (new[] { databases.Count != 0, configuration is not null, invocation.Flag("interactive") }.Count(x => x) > 1)
            throw new InvalidOperationException("Select only one of --database, --configuration and --interactive.");
        if (databases.Count + references.Count > 1 && (variable is not null || key is not null))
            throw new InvalidOperationException("Use --key and --connection-env for a single database. For custom connections across databases use --configuration.");

        ApplicationSettings settings;
        if (configuration is not null)
            settings = ApplicationSettings.Load(Path.GetFullPath(configuration));
        else if (databases.Count != 0)
            settings = Configure(ApplicationSettings.Load(template), databases, references, key, variable,
                suffix is null ? [] : [TargetMapping.ForSuffix(suffix, replacement ?? "")], ignored);
        else
        {
            if (Console.IsInputRedirected || Console.IsOutputRedirected)
            {
                var folder = destination is null ? "" : $" --application '{destination.Replace("'", "''")}'";
                throw new InvalidOperationException(
                    "This host cannot display the database selection prompt. Supply --database once for each database." +
                    Environment.NewLine + "Replace the example names with yours and run" +
                    Environment.NewLine + $"  meta-data-quality setup --database 'Sales' --database 'Reporting'{folder}");
            }

            info("Local SQL Server (.) with Windows authentication");
            var selection = Guided(LocalDatabases(), destination, ApplicationSettings.Load(template),
                DestinationCatalog.Read, info, DestinationEditor.ReadConsole);
            if (selection is null)
                return null;
            destination = selection.Value.Folder;
            settings = selection.Value.Settings;
        }

        settings.Validate();
        var site = Path.TrimEndingDirectorySeparator(Path.GetFullPath(destination ?? "DataQuality"));
        if (Path.Exists(site))
            throw new InvalidOperationException($"Choose a new folder. '{site}' already exists.");
        var stage = site + ".setup-" + Guid.NewGuid().ToString("N");
        Directory.CreateDirectory(stage);
        try
        {
            var workspace = Path.Combine(stage, Mesh);
            var instances = Directory.CreateDirectory(Path.Combine(workspace, "instances"));
            foreach (var name in new[] { "workspace.meta", "model.xml" })
                File.Copy(Path.Combine(mesh, name), Path.Combine(workspace, name));
            foreach (var file in Directory.EnumerateFiles(Path.Combine(mesh, "instances"), "*.xml"))
                File.Copy(file, Path.Combine(instances.FullName, Path.GetFileName(file)));
            File.Copy(Path.Combine(mesh, "application.gitignore"), Path.Combine(stage, ".gitignore"));
            Directory.CreateDirectory(Path.Combine(stage, "Rules"));
            settings.Save(template, Path.Combine(stage, Configuration));
            Directory.Move(stage, site);
        }
        finally
        {
            if (Directory.Exists(stage))
                Directory.Delete(stage, recursive: true);
        }
        if ((databases.Count > 0 || configuration is not null) && settings.Systems.All(system => system.TargetMappings.Count == 0))
            info("Destination validation is inactive. Use meta-data-quality mapping edit to configure it.");
        return site;
    }

    private static ApplicationSettings Configure(ApplicationSettings defaults, IReadOnlyList<string> databases,
        IReadOnlyList<string> references, string? key = null, string? variable = null,
        IReadOnlyList<TargetMapping>? mappings = null, IReadOnlyList<string>? ignored = null)
    {
        var names = databases.Concat(references).ToArray();
        var reserved = new HashSet<string>(names, StringComparer.OrdinalIgnoreCase);
        if (reserved.Count != names.Length)
            throw new InvalidOperationException("Choose each database only once, either for checks or for reference.");
        if (variable is null && reserved.Overlaps(["master", "model", "msdb", "tempdb", "MetaDQ"]))
            throw new InvalidOperationException("Choose a user database other than the MetaDQ check store.");

        // Preserve usable database names as folder keys, even when a generated key would collide.
        var next = 1;
        string KeyFor(string name)
        {
            if (key is not null)
                return key;
            if (ApplicationSettings.IsValidSystemKey(name))
                return name;
            string generated;
            do generated = $"System{next++}"; while (!reserved.Add(generated));
            return generated;
        }

        var keys = names.Select(KeyFor).ToArray();
        var systems = names.Select((name, i) =>
        {
            var check = i < databases.Count;
            string[] sources = check ? [keys[i], .. keys.Where(other => other != keys[i])] : [keys[i]];
            return new QualitySystem(keys[i], name, name, variable, "dbo",
                ImportTransforms: check, AllowEmptyTransforms: check, GenerateDataQuality: check, sources,
                check ? mappings ?? [] : [], check ? ignored ?? [] : [], LocalWindowsAuthentication: variable is null);
        }).ToArray();
        return defaults with { Systems = systems };
    }

    private static IReadOnlyList<string> LocalDatabases()
    {
        try
        {
            using var connection = new SqlConnection(ApplicationTools.LocalConnection("master"));
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT name FROM sys.databases
                WHERE database_id > 4 AND state = 0 AND name <> N'MetaDQ' AND HAS_DBACCESS(name) = 1
                ORDER BY name;
                """;
            using var reader = command.ExecuteReader();
            var databases = new List<string>();
            while (reader.Read())
                databases.Add(reader.GetString(0));
            return databases;
        }
        catch (SqlException ex)
        {
            throw new InvalidOperationException("Could not list databases on the local SQL Server. Check Windows access or use meta-data-quality setup --database <name> to configure it offline.", ex);
        }
    }

    internal static (string Folder, ApplicationSettings Settings)? Guided(
        IReadOnlyList<string> available, string? destination, ApplicationSettings defaults,
        Func<QualitySystem, DestinationCatalog> catalog, Action<string> info, Func<string?> read)
    {
        if (available.Count == 0)
            throw new InvalidOperationException("No user databases are available to this Windows account on the local SQL Server.");

        for (var i = 0; i < available.Count; i++)
            info($"  {i + 1,2}  {available[i]}");
        info("Enter database numbers separated by commas. Type q to cancel.");

        string? Ask(string question)
        {
            info(question);
            var answer = read()?.Trim();
            return string.Equals(answer, "q", StringComparison.OrdinalIgnoreCase) ? null : answer;
        }

        string[]? SelectDatabases()
        {
            while (Ask("Which databases should be included?") is { } input)
            {
                var selected = new List<string>();
                var choices = input.Split(',', StringSplitOptions.TrimEntries);
                foreach (var value in choices)
                {
                    if (!int.TryParse(value, out var number) || number < 1 || number > available.Count)
                    {
                        info($"Choose a number from 1 to {available.Count}.");
                        break;
                    }
                    var database = available[number - 1];
                    if (selected.Contains(database))
                    {
                        info($"{database} is already selected. Choose each database only once.");
                        break;
                    }
                    selected.Add(database);
                }
                if (selected.Count == choices.Length)
                    return selected.ToArray();
            }
            return null;
        }

        var databases = SelectDatabases();
        if (databases is null)
            return null;

        var settings = Configure(defaults, databases, []);
        var editor = new DestinationEditor(catalog, info, read);
        var configured = editor.Edit(settings, settings.Systems);
        if (configured is null)
            return null;

        while (destination is null)
        {
            var folder = Ask("New application folder [DataQuality]");
            if (folder is null)
                return null;
            folder = Path.GetFullPath(folder.Length == 0 ? "DataQuality" : folder);
            if (Path.Exists(folder))
                info($"'{folder}' already exists. Choose a new folder.");
            else
                destination = folder;
        }

        info($"Databases   {string.Join(", ", databases)}");
        info($"Folder      {Path.GetFullPath(destination)}");
        while (Ask("Create this application? [Y/n]") is { } answer)
        {
            switch (answer.ToLowerInvariant())
            {
                case "": case "y": case "yes": return (destination, configured);
                case "n": case "no": return null;
                default: info("Enter y or n."); break;
            }
        }
        return null;
    }
}
