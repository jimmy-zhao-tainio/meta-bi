using MetaDataQuality.Core.Application;
using MetaTransformScript;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Cli.Application;

internal static class DestinationCatalogReader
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
}
