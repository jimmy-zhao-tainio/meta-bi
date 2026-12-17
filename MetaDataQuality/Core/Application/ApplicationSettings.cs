using System.Text.RegularExpressions;
using Meta.Integration;

namespace MetaDataQuality.Core.Application;

public sealed record TargetMapping(string Pattern, string Replacement)
{
    public static TargetMapping ForSuffix(string suffix, string replacement = "")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(suffix);
        // Keep the capture separate from literal digits and dollar signs in the new suffix.
        var target = replacement.Length == 0 ? "$1" : "${1}" + replacement.Replace("$", "$$", StringComparison.Ordinal);
        return new TargetMapping("^(.+)" + Regex.Escape(suffix) + "$", target);
    }

    internal Regex CreateRegex() => new(Pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(2));
}

public sealed record QualitySystem(
    string Key,
    string SystemName,
    string? ExpectedDatabase,
    string? ConnectionEnv,
    string DefaultSchema,
    bool ImportTransforms,
    bool AllowEmptyTransforms,
    bool GenerateDataQuality,
    IReadOnlyList<string> SourceSystems,
    IReadOnlyList<TargetMapping> TargetMappings,
    IReadOnlyList<string> IgnoreTargetColumnsIfPresent,
    bool LocalWindowsAuthentication = false);

public sealed record ApplicationSettings(
    int DqParallelism,
    int DqCheckTimeoutSeconds,
    int DqDeployTimeoutSeconds,
    IReadOnlyList<QualitySystem> Systems)
{
    private static readonly HashSet<string> ReservedKeys = new(StringComparer.OrdinalIgnoreCase)
    {
        "Corpus", "TransformWS", "SchemaWS", "BindingWS", "DataQualityWS", "TestRuns", "Tests", "Rules"
    };

    private static bool IsValidSystemKey(string key) =>
        Regex.IsMatch(key, @"\A[A-Za-z][A-Za-z0-9_-]*\z") &&
        !Regex.IsMatch(key, @"\A(?:CON|PRN|AUX|NUL|COM[1-9]|LPT[1-9])\z", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant) &&
        !ReservedKeys.Contains(key);

    public static ApplicationSettings Load(string workspacePath)
        => TypedWorkspaceModelMapper.Load(workspacePath, new ApplicationSettingsBinding());

    internal void Save(string workspacePath)
        => TypedWorkspaceModelMapper.Save(this, workspacePath, new ApplicationSettingsBinding());

    public ApplicationSettings ForDatabases(IReadOnlyList<string> databases,
        IReadOnlyList<string> references, string? systemKey = null, string? connectionEnv = null,
        IReadOnlyList<TargetMapping>? mappings = null, IReadOnlyList<string>? ignoredColumns = null)
    {
        var names = databases.Concat(references).ToArray();
        if (names.Length > 1 && (connectionEnv is not null || systemKey is not null))
            throw new InvalidOperationException("A custom system key or connection variable requires a single database.");
        if (ignoredColumns is { Count: > 0 } && mappings is not { Count: > 0 })
            throw new InvalidOperationException("Configure a destination mapping before ignoring columns.");
        var reserved = new HashSet<string>(names, StringComparer.OrdinalIgnoreCase);
        if (reserved.Count != names.Length)
            throw new InvalidOperationException("Choose each database only once, either for checks or for reference.");
        if (connectionEnv is null && reserved.Overlaps(["master", "model", "msdb", "tempdb", "MetaDQ"]))
            throw new InvalidOperationException("Choose a user database other than the MetaDQ check store.");

        // Preserve usable database names as folder keys, even when a generated key would collide.
        var next = 1;
        string KeyFor(string name)
        {
            if (systemKey is not null)
                return systemKey;
            if (IsValidSystemKey(name))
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
            return new QualitySystem(keys[i], name, name, connectionEnv, "dbo",
                ImportTransforms: check, AllowEmptyTransforms: check, GenerateDataQuality: check, sources,
                check ? mappings ?? [] : [], check ? ignoredColumns ?? [] : [], LocalWindowsAuthentication: connectionEnv is null);
        }).ToArray();
        var settings = this with { Systems = systems };
        settings.Validate();
        return settings;
    }

    public QualitySystem FindImportSystem(string name)
    {
        bool Matches(string? value) => name.Equals(value, StringComparison.OrdinalIgnoreCase);
        var matches = Systems.Where(s => s.ImportTransforms &&
            (Matches(s.Key) || Matches(s.SystemName) || Matches(s.ExpectedDatabase))).ToArray();
        return matches.Length switch
        {
            1 => matches[0],
            0 => throw new InvalidOperationException($"'{name}' is not configured to import views."),
            _ => throw new InvalidOperationException($"'{name}' is ambiguous. Use a unique system key.")
        };
    }

    /// <summary>Returns the original settings if the ordered mappings and ignored columns are unchanged.</summary>
    public ApplicationSettings WithMappings(string systemKey, IReadOnlyList<TargetMapping> mappings,
        IReadOnlyList<string> ignoredColumns)
    {
        var system = Systems.SingleOrDefault(s => s.ImportTransforms && s.Key.Equals(systemKey, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException($"'{systemKey}' is not configured to import views.");
        if (mappings.Count == 0 && ignoredColumns.Count != 0)
            throw new InvalidOperationException("Configure a destination mapping before ignoring columns.");
        if (system.TargetMappings.SequenceEqual(mappings) && system.IgnoreTargetColumnsIfPresent.SequenceEqual(ignoredColumns))
            return this;

        var updated = system with { TargetMappings = mappings, IgnoreTargetColumnsIfPresent = ignoredColumns };
        var result = this with { Systems = Systems.Select(s => s.Key == system.Key ? updated : s).ToArray() };
        result.Validate();
        return result;
    }

    public void Save(string templateWorkspacePath, string destinationWorkspacePath)
    {
        var template = TypedWorkspaceModelMapper.LoadStateAsync(templateWorkspacePath).GetAwaiter().GetResult();
        TypedWorkspaceModelMapper.Create(this, template.Model, new ApplicationSettingsBinding(), destinationWorkspacePath, "xml");
    }

    public void Validate()
    {
        if (DqParallelism < 1)
            throw new InvalidOperationException("Parallelism must be a positive integer.");
        if (DqCheckTimeoutSeconds is < 1 or > 4294967)
            throw new InvalidOperationException("CheckTimeoutSeconds must be between 1 and 4294967.");
        if (DqDeployTimeoutSeconds < 0)
            throw new InvalidOperationException("DeployTimeoutSeconds must be a non-negative integer.");

        var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var system in Systems)
        {
            if (!IsValidSystemKey(system.Key) || !keys.Add(system.Key))
                throw new InvalidOperationException($"Invalid, duplicate or reserved system key '{system.Key}'.");
            if (string.IsNullOrWhiteSpace(system.SystemName) || !names.Add(system.SystemName))
                throw new InvalidOperationException($"Missing or duplicate SystemName for '{system.Key}'.");
            if (string.IsNullOrWhiteSpace(system.DefaultSchema))
                throw new InvalidOperationException($"Missing DefaultSchema for '{system.Key}'.");
            if (system.ExpectedDatabase is { } database && (string.IsNullOrWhiteSpace(database) || database.Length > 128))
                throw new InvalidOperationException($"ExpectedDatabase for '{system.Key}' must have 1 to 128 characters.");
            if (system.LocalWindowsAuthentication && (system.ExpectedDatabase is null || system.ConnectionEnv is not null))
                throw new InvalidOperationException($"Local Windows authentication for '{system.Key}' requires a database name and no connection variable.");
            if (system.ConnectionEnv is { } variable && (!Regex.IsMatch(variable, @"\A[A-Za-z_][A-Za-z0-9_]*\z") ||
                variable.StartsWith("META_DQ_SQL_", StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Use an environment variable name for '{system.Key}'. The META_DQ_SQL_ prefix is reserved.");
            if (!system.ImportTransforms && (system.GenerateDataQuality || system.AllowEmptyTransforms ||
                system.TargetMappings.Count != 0 || system.IgnoreTargetColumnsIfPresent.Count != 0 ||
                system.SourceSystems.Any(source => !keys.Comparer.Equals(source, system.Key))))
                throw new InvalidOperationException($"System '{system.Key}' must import transforms to configure sources, targets or checks.");
            var ignored = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var column in system.IgnoreTargetColumnsIfPresent)
                if (string.IsNullOrWhiteSpace(column) || column.Contains(',') || column != column.Trim() || !ignored.Add(column))
                    throw new InvalidOperationException($"Supply each ignored column for '{system.Key}' once, without commas or surrounding spaces.");
            foreach (var mapping in system.TargetMappings)
            {
                if (string.IsNullOrWhiteSpace(mapping.Pattern) || mapping.Replacement is null)
                    throw new InvalidOperationException($"A target mapping for '{system.Key}' requires a pattern and a replacement.");
                try
                {
                    _ = mapping.CreateRegex();
                }
                catch (ArgumentException ex)
                {
                    throw new InvalidOperationException($"Invalid target mapping regex for '{system.Key}'.", ex);
                }
            }
        }

        if (!Systems.Any(system => system.ImportTransforms))
            throw new InvalidOperationException("At least one system must import transforms.");
        foreach (var system in Systems)
        {
            var sources = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var source in system.SourceSystems)
            {
                if (!keys.Contains(source))
                    throw new InvalidOperationException($"Unknown source system '{source}' for '{system.Key}'.");
                if (!sources.Add(source))
                    throw new InvalidOperationException($"Duplicate source system '{source}' for '{system.Key}'.");
            }
        }
    }
}
