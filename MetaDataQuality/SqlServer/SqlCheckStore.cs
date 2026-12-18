using System.Data;
using MetaDataQuality.Core.Application;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.SqlServer;

/// <summary>A configured source and the connection used to verify it.</summary>
public sealed class SqlCheckSource
{
    public string Key { get; }
    public string Database { get; }
    internal string ConnectionString { get; }

    public string GetConnectionString() => ConnectionString;

    internal static string LocalConnection(string database) => new SqlConnectionStringBuilder
    {
        DataSource = ".",
        InitialCatalog = database,
        IntegratedSecurity = true,
        TrustServerCertificate = true
    }.ConnectionString;

    public static string DatabaseName(QualitySystem system) =>
        system.ExpectedDatabase ?? FromSystem(system).Database;

    public static SqlCheckSource FromSystem(QualitySystem system)
    {
        if (system.LocalWindowsAuthentication)
            return new SqlCheckSource(system.Key, LocalConnection(system.ExpectedDatabase!));
        if (system.ConnectionEnv is not { Length: > 0 } variable)
            throw new InvalidOperationException($"Configure a connection environment variable for {system.Key}.");
        var value = Environment.GetEnvironmentVariable(variable);
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException($"Set {variable} for {system.Key}.");
        var source = new SqlCheckSource(system.Key, value);
        if (system.ExpectedDatabase is { } expected && !source.Database.Equals(expected, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"Check the configured source database for {system.Key}.");
        return source;
    }

    public SqlCheckSource(string key, string connectionString, string? expectedDatabase = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        Key = key;
        try
        {
            var builder = new SqlConnectionStringBuilder(connectionString);
            Database = expectedDatabase ?? builder.InitialCatalog;
            ConnectionString = builder.ConnectionString;
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException)
        {
            throw new InvalidOperationException($"Invalid SQL Server connection string for {key}.");
        }
        if (string.IsNullOrWhiteSpace(Database) || Database.Length > 128)
            throw new InvalidOperationException($"Check the configured source database for {key}.");
    }
}

/// <summary>Sources verified on one SQL Server instance, in the supplied order.</summary>
public sealed class SqlCheckStore
{
    public IReadOnlyList<SqlCheckSource> Sources { get; }

    private SqlCheckStore(List<SqlCheckSource> sources) => Sources = sources.AsReadOnly();

    /// <summary>The shared store uses the first source's connection and credentials.</summary>
    public string GetConnectionString() =>
        new SqlConnectionStringBuilder(Sources[0].ConnectionString) { InitialCatalog = "MetaDQ" }.ConnectionString;

    public static void ValidateDeploymentSql(string path, string source)
    {
        if (!File.Exists(path))
            throw new InvalidOperationException($"Generate {path} before deploying.");
        using var lines = File.ReadLines(path).GetEnumerator();
        if (lines.MoveNext() && lines.Current == "/* MetaDQ central deployment v2 */")
        {
            var declaration = $"DECLARE @source sysname = DB_NAME(DB_ID(N'{source.Replace("'", "''")}'));";
            while (lines.MoveNext())
                if (lines.Current == declaration)
                    return;
        }
        throw new InvalidOperationException($"Regenerate {path} for the configured source {source} before deploying.");
    }

    /// <summary>Create the shared check store database if needed. Does not deploy checks.</summary>
    public async Task EnsureDatabaseAsync(CancellationToken cancellationToken = default)
    {
        var master = new SqlConnectionStringBuilder(Sources[0].ConnectionString) { InitialCatalog = "master" };
        await using var connection = new SqlConnection(master.ConnectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "IF DB_ID(N'MetaDQ') IS NULL EXEC(N'CREATE DATABASE [MetaDQ]');";
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <summary>Verify the source databases without creating or changing the check store.</summary>
    public static async Task<SqlCheckStore> ResolveAsync(IEnumerable<SqlCheckSource> sources,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sources);
        string? server = null;
        var targetKeys = new Dictionary<int, string>();
        var verified = new List<SqlCheckSource>();
        foreach (var source in sources)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await using var connection = new SqlConnection(source.ConnectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT CONVERT(nvarchar(128),SERVERPROPERTY('ServerName')), CONVERT(int, DB_ID())
                WHERE DB_ID()>4 AND DB_ID()<>ISNULL(DB_ID(N'MetaDQ'),0) AND DB_ID(@expected)=DB_ID();
                """;
            command.Parameters.Add("@expected", SqlDbType.NVarChar, 128).Value = source.Database;
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken) || reader.IsDBNull(0))
                throw new InvalidOperationException($"Check the configured source database for {source.Key}.");
            var instance = reader.GetString(0);
            if (server is not null && !string.Equals(server, instance, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Check sources must be on the same SQL Server instance.");
            server = instance;
            var databaseId = reader.GetInt32(1);
            if (!targetKeys.TryAdd(databaseId, source.Key))
                throw new InvalidOperationException($"{targetKeys[databaseId]} and {source.Key} both target {source.Database}. Enable check generation for only one of them.");
            verified.Add(source);
        }
        if (verified.Count == 0)
            throw new ArgumentException("At least one source database is required.", nameof(sources));
        return new SqlCheckStore(verified);
    }
}
