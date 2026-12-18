using System.Data;
using System.Runtime.CompilerServices;
using MetaDataQuality.Core.Application;
using MetaTransformScript;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.SqlServer;

/// <summary>Catalog identity and stored text are separate because sp_rename does not update the declaration.</summary>
public sealed record SqlModuleDefinition(string Schema, string Name, string ObjectType, string Definition,
    bool UsesAnsiNulls, bool UsesQuotedIdentifier);

/// <summary>Reads transform inputs and possible destinations directly from a configured source database.</summary>
public static class SqlSourceCatalog
{
    public static IReadOnlyList<string> LocalDatabases()
    {
        using var connection = new SqlConnection(SqlCheckSource.LocalConnection("master"));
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

    private static SqlConnection CreateConnection(SqlCheckSource source) =>
        new(new SqlConnectionStringBuilder(source.ConnectionString) { PersistSecurityInfo = false }.ConnectionString);

    private static SqlCommand PermissionCommand(SqlCheckSource source, SqlConnection connection)
    {
        if (!connection.Database.Equals(source.Database, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"Connected database does not match the configured database for {source.Key}.");
        return new SqlCommand("SELECT HAS_PERMS_BY_NAME(DB_NAME(), 'DATABASE', 'VIEW DEFINITION');", connection);
    }

    public static DestinationCatalog ReadDestinations(SqlCheckSource source)
    {
        using var connection = CreateConnection(source);
        connection.Open();
        using var command = PermissionCommand(source, connection);
        if (command.ExecuteScalar() is not 1)
            throw new InvalidOperationException($"Database-level VIEW DEFINITION is required to preview destinations in {source.Database}.");

        // Match the SQL module export for views and MetaSchema extraction for tables.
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

    public static async IAsyncEnumerable<SqlModuleDefinition> ReadModulesAsync(SqlCheckSource source,
        bool includeDataQualityViews = false, int timeoutSeconds = 120,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        await using var connection = CreateConnection(source);
        await connection.OpenAsync(cancellationToken);
        await using var command = PermissionCommand(source, connection);
        command.CommandTimeout = timeoutSeconds;
        if (await command.ExecuteScalarAsync(cancellationToken) is not 1)
            throw new InvalidOperationException($"Database-level VIEW DEFINITION is required for a complete {source.Key} export.");

        command.CommandText = """
            SELECT s.name, o.name, o.type, m.definition, m.uses_ansi_nulls, m.uses_quoted_identifier
            FROM sys.objects AS o
            INNER JOIN sys.schemas AS s ON s.schema_id = o.schema_id
            LEFT JOIN sys.sql_modules AS m ON m.object_id = o.object_id
            WHERE o.is_ms_shipped = 0 AND o.type IN ('V', 'FN', 'IF', 'TF')
              AND (@IncludeDq = 1 OR s.name <> N'dq')
            ORDER BY s.name, o.name, o.object_id;
            """;
        command.Parameters.Add("@IncludeDq", SqlDbType.Bit).Value = includeDataQualityViews;
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var schema = reader.GetString(0);
            var name = reader.GetString(1);
            if (reader.IsDBNull(3))
                throw new InvalidOperationException($"Definition unavailable for {source.Key} [{schema}].[{name}] (encrypted or inaccessible).");
            yield return new(schema, name, reader.GetString(2).Trim(), reader.GetString(3), reader.GetBoolean(4), reader.GetBoolean(5));
        }
    }
}
