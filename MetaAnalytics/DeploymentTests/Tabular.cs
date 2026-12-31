using System.Data.Common;
using Meta.Integration;
using MetaAnalytics.Script;
using Meta.Operations.Domain;
using MetaTabular;
using MetaTabular.Core;
using MetaTabular.Core.Deploy;

namespace MetaAnalytics.DeploymentTests;

internal static class Tabular
{
    internal static async Task<MetaTabularDeployResult> DeployAsync(MetaTabularModel model,
        string server, string database, string sqlServer, string sqlDatabase, string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(database);
        ArgumentException.ThrowIfNullOrWhiteSpace(sqlServer);
        ArgumentException.ThrowIfNullOrWhiteSpace(sqlDatabase);
        var id = Guid.NewGuid().ToString("N");
        var reference = "META_ANALYTICS_SQL_" + id;
        Prepare(model, path, reference);

        return await DeployPreparedAsync(path, reference, server, database, sqlServer, sqlDatabase);
    }

    internal static async Task<MetaTabularDeployResult> DeployPreparedAsync(string path, string reference,
        string server, string database, string sqlServer, string sqlDatabase, bool process = true)
    {
        // The deploy service resolves the source by environment variable and
        // stores the provider connection on the new database for later refreshes.
        var connection = new DbConnectionStringBuilder
        {
            ["Data Source"] = sqlServer,
            ["Initial Catalog"] = sqlDatabase,
            ["Integrated Security"] = "SSPI",
            ["TrustServerCertificate"] = true
        };
        Environment.SetEnvironmentVariable(reference, connection.ConnectionString);
        try
        {
            return await new MetaTabularDeployService().DeployAsync(new MetaTabularDeployRequest
            {
                WorkspacePath = path, Server = server, DatabaseName = database,
                DropExisting = false, Process = process
            });
        }
        finally { Environment.SetEnvironmentVariable(reference, null); }
    }

    internal static Task<MetaTabularProcessResult> ProcessAsync(string server, string database) =>
        new MetaTabularProcessService().ProcessAsync(new MetaTabularProcessRequest
        {
            Server = server, DatabaseName = database, RefreshType = "Full"
        });

    // Keep the converter result intact. The SQL fixture supplies a dbo table
    // for each modeled table, with the same physical column names.
    internal static void Prepare(MetaTabularModel model, string path, string connectionReference, SqlServerApplication? application = null)
    {
        var binding = new MetaTabularWorkspaceBinding();
        var contract = TabularModels.LoadContract();
        var original = binding.Write(model, contract);
        var copy = binding.Read(original);
        if (copy.TabularDataSourceList.Count != 0 || copy.TabularPartitionList.Count != 0)
            throw new InvalidOperationException("The generated Tabular model already has a source or partition.");
        var source = new TabularDataSource
        {
            Id = "fixture:sql", Name = "Fixture SQL", TabularModel = copy.TabularModelList.Single(),
            Provider = "System.Data.SqlClient", ConnectionReference = connectionReference
        };
        copy.TabularDataSourceList.Add(source);
        foreach (var table in copy.TabularTableList)
        {
            var columns = copy.TabularColumnList
                .Where(c => c.TabularTable == table && string.IsNullOrWhiteSpace(c.Expression))
                .Select(c => string.IsNullOrWhiteSpace(c.SourceName) ? c.Name : c.SourceName).ToArray();
            if (columns.Length == 0) throw new InvalidOperationException($"No SQL columns on '{table.Name}'.");
            copy.TabularPartitionList.Add(new TabularPartition
            {
                Id = table.Id + ":import", Name = table.Name + " Import", Ordinal = "10", Mode = "Import",
                TabularDataSource = source, TabularTable = table,
                Expression = application?.Partition("dbo", table.Name, columns)
                    ?? $"SELECT {string.Join(", ", columns.Select(Quote))} FROM [dbo].{Quote(table.Name)}"
            });
        }

        TypedWorkspaceModelMapper.Create(copy, contract, binding, path, "xml");
        var reloaded = TypedWorkspaceModelMapper.Load(path, binding, searchUpward: false);
        reloaded.TabularPartitionList.Clear();
        reloaded.TabularDataSourceList.Clear();
        var difference = InMemoryWorkspaceComparer.FindDifference(original, binding.Write(reloaded, contract));
        if (difference != null)
            throw new InvalidOperationException($"Prepared workspace changed the converted model. {difference}");

        static string Quote(string name) => "[" + name.Replace("]", "]]") + "]";
    }
}
