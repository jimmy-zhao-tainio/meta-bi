using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Cli.Application;

internal static partial class SqlModules
{
    private const string Catalog = """
        SELECT s.name, o.name, o.type, m.definition, m.uses_ansi_nulls, m.uses_quoted_identifier
        FROM sys.objects AS o
        INNER JOIN sys.schemas AS s ON s.schema_id = o.schema_id
        LEFT JOIN sys.sql_modules AS m ON m.object_id = o.object_id
        WHERE o.is_ms_shipped = 0 AND o.type IN ('V', 'FN', 'IF', 'TF')
          AND (@IncludeDq = 1 OR s.name <> N'dq')
        ORDER BY s.name, o.name, o.object_id;
        """;

    public static async Task<int> SyncAsync(string root, ApplicationSettings settings, CancellationToken token,
        bool includeDataQualityViews = false, int timeoutSeconds = 120)
    {
        var stage = Directory.CreateDirectory(Path.Combine(root, ".sync-" + Guid.NewGuid().ToString("N")));
        try
        {
            var count = 0;
            foreach (var system in settings.Systems.Where(s => s.ImportTransforms))
            {
                var connection = new SqlConnectionStringBuilder(ApplicationTools.Connection(system)) { PersistSecurityInfo = false };
                await using var db = new SqlConnection(connection.ConnectionString);
                await db.OpenAsync(token);
                if (!db.Database.Equals(connection.InitialCatalog, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException($"Connected database does not match the configured database for {system.Key}.");

                await using var command = db.CreateCommand();
                command.CommandTimeout = timeoutSeconds;
                command.CommandText = "SELECT HAS_PERMS_BY_NAME(DB_NAME(), 'DATABASE', 'VIEW DEFINITION');";
                if (await command.ExecuteScalarAsync(token) is not 1)
                    throw new InvalidOperationException($"Database-level VIEW DEFINITION is required for a complete {system.Key} export.");

                command.CommandText = Catalog;
                command.Parameters.Add("@IncludeDq", SqlDbType.Bit).Value = includeDataQualityViews;
                await using var reader = await command.ExecuteReaderAsync(token);
                await using var output = new StreamWriter(Path.Combine(stage.FullName, $"{system.Key}-Views.txt"), false, Encoding.UTF8);
                output.WriteLine();
                var previous = count;
                while (await reader.ReadAsync(token))
                {
                    var schema = reader.GetString(0);
                    var name = reader.GetString(1);
                    if (reader.IsDBNull(3))
                        throw new InvalidOperationException($"Definition unavailable for {system.Key} [{schema}].[{name}] (encrypted or inaccessible).");
                    var definition = NormalizeDefinition(reader.GetString(3), schema, name, reader.GetString(2).Trim());
                    output.WriteLine(reader.GetBoolean(4) ? "SET ANSI_NULLS ON" : "SET ANSI_NULLS OFF");
                    output.WriteLine("GO");
                    output.WriteLine(reader.GetBoolean(5) ? "SET QUOTED_IDENTIFIER ON" : "SET QUOTED_IDENTIFIER OFF");
                    output.WriteLine("GO");
                    output.WriteLine(definition);
                    output.WriteLine("GO");
                    output.WriteLine();
                    count++;
                }

                if (previous == count && !system.AllowEmptyTransforms)
                    throw new InvalidOperationException($"Required transform database {system.Key} contains no visible SQL views or functions.");
            }

            // Validate every source before replacing any export, including an optional empty one.
            token.ThrowIfCancellationRequested();
            foreach (var file in stage.GetFiles())
                File.Move(file.FullName, Path.Combine(root, file.Name), overwrite: true);
            return count;
        }
        finally
        {
            ApplicationTools.RemoveOutput(root, stage.FullName);
        }
    }

    internal static string NormalizeDefinition(string sql, string schema, string name, string objectType)
    {
        // sp_rename leaves the old name in sys.sql_modules. Rewrite only the declaration.
        static string Quote(string part) => "[" + part.Replace("]", "]]") + "]";
        var identifier = $"{Quote(schema)}.{Quote(name)}";
        var kind = objectType == "V" ? "VIEW" : "FUNCTION";
        var header = Header.Match(sql);
        if (!header.Success || !header.Groups["kind"].Value.Equals(kind, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"Cannot recognize SQL module header for {identifier}.");
        if (Separator.IsMatch(sql))
            throw new InvalidOperationException($"Standalone GO inside module {identifier}. The export cannot be split safely.");
        return $"{header.Groups["prefix"].Value}CREATE {kind} {identifier}{sql[header.Length..]}";
    }
}
