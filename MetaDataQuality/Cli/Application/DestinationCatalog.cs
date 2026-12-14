using System.Text.RegularExpressions;
using MetaTransformScript;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Cli.Application;

internal sealed class DestinationMapper(IReadOnlyList<TargetMapping> mappings)
{
    private readonly (Regex Regex, string Replacement)[] rules =
        mappings.Select(mapping => (mapping.CreateRegex(), mapping.Replacement)).ToArray();

    public string? Resolve(string view) => Resolve(view, out _);

    public string? Resolve(string view, out int? mappingIndex)
    {
        for (var index = 0; index < rules.Length; index++)
        {
            var (regex, replacement) = rules[index];
            if (!regex.IsMatch(view))
                continue;
            var target = regex.Replace(view, replacement, 1);
            if (string.IsNullOrWhiteSpace(target))
                throw new InvalidOperationException($"The destination mapping for {view} produced an empty table name.");
            mappingIndex = index;
            return target;
        }
        mappingIndex = null;
        return null;
    }
}

internal sealed record DestinationMatch(string View, string? Target, bool Found, int? MappingIndex);

internal sealed record DestinationPreview(IReadOnlyList<DestinationMatch> Matches)
{
    public int Views => Matches.Count;
    public int Matched => Matches.Count(match => match.Target is not null);
    public int Found => Matches.Count(match => match.Found);
    public int Missing => Matched - Found;
    public int Unmapped => Views - Matched;
}

internal sealed record DestinationCatalog(IReadOnlyList<string> Views, IReadOnlyList<string> Tables)
{
    public static DestinationCatalog Read(QualitySystem system)
    {
        try
        {
            var connection = new SqlConnectionStringBuilder(ApplicationTools.Connection(system)) { PersistSecurityInfo = false };
            using var db = new SqlConnection(connection.ConnectionString);
            db.Open();
            if (!db.Database.Equals(connection.InitialCatalog, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"Connected database does not match the configured database for {system.Key}.");

            using var command = db.CreateCommand();
            command.CommandText = "SELECT HAS_PERMS_BY_NAME(DB_NAME(), 'DATABASE', 'VIEW DEFINITION');";
            if (command.ExecuteScalar() is not 1)
                throw new InvalidOperationException($"Database-level VIEW DEFINITION is required to preview destinations in {system.SystemName}.");

            // Mirror the normal SQL module export for views and MetaSchema extraction for tables.
            command.CommandText = """
                SELECT s.name, o.name, o.type
                FROM sys.objects AS o
                JOIN sys.schemas AS s ON s.schema_id = o.schema_id
                WHERE o.is_ms_shipped = 0 AND
                    ((o.type = 'V' AND s.name <> N'dq') OR
                     (o.type = 'U' AND s.name NOT IN (N'sys', N'INFORMATION_SCHEMA') AND o.name <> N'sysdiagrams'))
                ORDER BY s.name, o.name;
                """;
            using var reader = command.ExecuteReader();
            var views = new List<string>();
            var tables = new List<string>();
            while (reader.Read())
            {
                var schema = reader.GetString(0);
                var name = reader.GetString(1);
                if (reader.GetString(2).Trim() == "V")
                    views.Add($"{schema}.{name}");
                else
                    tables.Add(TransformScriptSqlIdentifier.FormatParts([schema, name]));
            }
            return new DestinationCatalog(views, tables);
        }
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Could not read views and tables in {system.SystemName}. Check SQL Server access.", ex);
        }
    }

    public DestinationPreview Preview(IReadOnlyList<TargetMapping> mappings)
    {
        var mapper = new DestinationMapper(mappings);
        var names = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

        // Binding resolves unqualified names only when unique across tables and views.
        void Register(string name, bool table)
        {
            if (!names.TryAdd(name, table))
                names[name] = false;
        }

        void Index(string name, bool table)
        {
            if (!TransformScriptSqlIdentifier.TryParseParts(name, out var parts))
                return;
            Register(TransformScriptSqlIdentifier.FormatParts(parts), table);
            if (parts.Count > 1)
                Register(TransformScriptSqlIdentifier.FormatParts([parts[^1]]), table);
        }

        foreach (var name in Tables)
            Index(name, true);
        foreach (var name in Views)
            Index(name, false);

        var matches = new List<DestinationMatch>(Views.Count);
        foreach (var view in Views)
        {
            var target = mapper.Resolve(view, out var mappingIndex);
            var found = TransformScriptSqlIdentifier.TryParseParts(target, out var parts)
                && names.GetValueOrDefault(TransformScriptSqlIdentifier.FormatParts(parts));
            matches.Add(new DestinationMatch(view, target, found, mappingIndex));
        }
        return new DestinationPreview(matches);
    }
}
