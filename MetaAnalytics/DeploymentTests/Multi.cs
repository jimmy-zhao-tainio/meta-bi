using System.Data.Common;
using Meta.Integration;
using MetaAnalytics.Script;
using Meta.Operations.Domain;
using MetaMultiDimensional;
using MetaMultiDimensional.Core;
using MetaMultiDimensional.Core.Deploy;
using Amo = Microsoft.AnalysisServices;

namespace MetaAnalytics.DeploymentTests;

internal static class Multi
{
    internal static async Task DeployAsync(
        string workspace, string server, string database, string sqlServer, string sqlDatabase)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(database);
        ArgumentException.ThrowIfNullOrWhiteSpace(sqlServer);
        ArgumentException.ThrowIfNullOrWhiteSpace(sqlDatabase);
        var reference = $"META_ANALYTICS_MULTI_{Guid.NewGuid():N}";
        var target = Path.TrimEndingDirectorySeparator(Path.GetFullPath(workspace)) + "-deployment";
        await PrepareAsync(workspace, target, reference);
        await DeployPreparedAsync(target, reference, server, database, sqlServer, sqlDatabase);
    }

    internal static async Task DeployPreparedAsync(string target, string reference, string server, string database,
        string sqlServer, string sqlDatabase, bool process = true)
    {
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
            await new MetaMultiDimensionalDeployService().DeployAsync(new()
            {
                WorkspacePath = target,
                Server = server,
                DatabaseName = database,
                DropExisting = false,
                Process = process
            });
        }
        finally
        {
            Environment.SetEnvironmentVariable(reference, null);
        }
    }

    // The Weave owns the calculations. Bind physical sources and partitions
    // in a separate deployment workspace.
    internal static async Task PrepareAsync(string workspace, string target, string reference, SqlServerApplication? application = null)
    {
        var binding = new MetaMultiDimensionalWorkspaceBinding();
        var converted = await TypedWorkspaceModelMapper.LoadStateAsync(workspace);
        var model = binding.Read(converted);
        var source = model.MultiDimensionalDataSourceList.SingleOrDefault();
        var originalReference = source?.ConnectionReference;
        var added = source == null;
        if (source == null)
        {
            source = new MultiDimensionalDataSource
            {
                Id = "fixture:sql", Name = "Fixture SQL", Provider = "SqlServer",
                MultiDimensionalDatabase = model.MultiDimensionalDatabaseList.Single()
            };
            model.MultiDimensionalDataSourceList.Add(source);
        }
        source.ConnectionReference = reference;
        var aliases = new Dictionary<string, (string? Original, string Physical)>();
        if (application != null)
            foreach (var dimension in model.DimensionList)
            {
                var physical = application.Projection.SourceTable(dimension.Name);
                if (physical == dimension.Name) continue;
                aliases.Add(dimension.Id, (dimension.SourceName, physical));
                dimension.SourceName = physical;
            }
        if (model.MeasureGroupList.Count == 0 || model.PartitionList.Count != 0)
            throw new InvalidOperationException("Expected unpartitioned measure groups.");
        foreach (var group in model.MeasureGroupList)
        {
            var keys = model.DimensionUsageList.Where(u => u.MeasureGroup == group).Select(u => u.FactKeySourceName ??
                u.GranularityAttribute?.SourceName ?? u.GranularityAttribute?.Name ??
                throw new InvalidOperationException($"Missing fact key for '{u.Id}'."));
            var amounts = model.MeasureList.Where(m => m.MeasureGroup == group).Select(m => m.SourceName ?? m.Name);
            var columns = keys.Concat(amounts).Distinct().ToArray();
            model.PartitionList.Add(new Partition
            {
                Id = group.Id + ":import", Name = group.Name, Ordinal = "1",
                MeasureGroup = group, MultiDimensionalDataSource = source,
                SourceExpression = application?.Partition("dbo", group.SourceName ?? group.Name, columns)
                    ?? $"SELECT {string.Join(", ", columns.Select(Quote))} FROM [dbo].{Quote(group.SourceName ?? group.Name)}"
            });
        }
        await WorkspaceSurface.CreateAsync(binding.Write(model, converted.Model), target, "xml");
        var saved = TypedWorkspaceModelMapper.Load(target, binding, searchUpward: false);
        foreach (var (id, names) in aliases)
        {
            var dimension = saved.DimensionList.Single(d => d.Id == id);
            if (dimension.SourceName != names.Physical)
                throw new InvalidOperationException($"Dimension '{dimension.Name}' lost its physical table.");
            dimension.SourceName = names.Original;
        }
        saved.PartitionList.Clear();
        if (added) saved.MultiDimensionalDataSourceList.Clear();
        else saved.MultiDimensionalDataSourceList.Single().ConnectionReference = originalReference;
        var difference = InMemoryWorkspaceComparer.FindDifference(converted, binding.Write(saved, converted.Model));
        if (difference != null)
            throw new InvalidOperationException($"Prepared workspace changed the converted model. {difference}");

        static string Quote(string name) => "[" + name.Replace("]", "]]") + "]";
    }

    internal static void Refresh(string server, string database)
    {
        using var instance = new Amo.Server();
        instance.Connect(new DbConnectionStringBuilder { ["Data Source"] = server }.ConnectionString);
        var deployed = instance.Databases.FindByName(database)
            ?? throw new InvalidOperationException($"Missing deployed cube database '{database}'.");
        deployed.Process(Amo.ProcessType.ProcessFull);
    }
}
