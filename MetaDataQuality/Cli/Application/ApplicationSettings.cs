using System.Text.RegularExpressions;
using Meta.Integration;

namespace MetaDataQuality.Cli.Application;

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

    internal static bool IsValidSystemKey(string key) =>
        Regex.IsMatch(key, @"\A[A-Za-z][A-Za-z0-9_-]*\z") &&
        !Regex.IsMatch(key, @"\A(?:CON|PRN|AUX|NUL|COM[1-9]|LPT[1-9])\z", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant) &&
        !ReservedKeys.Contains(key);

    public static ApplicationSettings Load(string workspacePath)
        => TypedWorkspaceModelMapper.Load(workspacePath, new ApplicationSettingsBinding());

    internal void Save(string workspacePath)
        => TypedWorkspaceModelMapper.Save(this, workspacePath, new ApplicationSettingsBinding());

    internal ApplicationSettings WithSystem(QualitySystem updated)
    {
        var result = this with { Systems = Systems.Select(s => s.Key == updated.Key ? updated : s).ToArray() };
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
