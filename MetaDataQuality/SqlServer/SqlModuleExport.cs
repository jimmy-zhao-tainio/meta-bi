using System.Text;
using MetaDataQuality.Core.Application;

namespace MetaDataQuality.SqlServer;

public static class SqlModuleExport
{
    /// <summary>Refresh the application's SQL inputs after reading all configured transform sources successfully.</summary>
    public static async Task<int> SyncAsync(string root, ApplicationSettings settings, CancellationToken token = default,
        bool includeDataQualityViews = false, int timeoutSeconds = 120)
    {
        settings.Validate();
        root = Path.GetFullPath(root);
        var stage = Directory.CreateDirectory(Path.Combine(root, ".sync-" + Guid.NewGuid().ToString("N")));
        try
        {
            var count = 0;
            foreach (var system in settings.Systems.Where(s => s.ImportTransforms))
            {
                var source = SqlCheckSource.FromSystem(system);
                await using var output = new StreamWriter(Path.Combine(stage.FullName, $"{system.Key}-Views.txt"), false, Encoding.UTF8);
                output.WriteLine();
                var previous = count;
                await foreach (var module in SqlSourceCatalog.ReadModulesAsync(source, includeDataQualityViews, timeoutSeconds, token))
                {
                    var definition = SqlModules.NormalizeDefinition(module.Definition, module.Schema, module.Name, module.ObjectType);
                    output.WriteLine(module.UsesAnsiNulls ? "SET ANSI_NULLS ON" : "SET ANSI_NULLS OFF");
                    output.WriteLine("GO");
                    output.WriteLine(module.UsesQuotedIdentifier ? "SET QUOTED_IDENTIFIER ON" : "SET QUOTED_IDENTIFIER OFF");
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
            DataQualityApplication.RemoveOutput(root, stage.FullName);
        }
    }
}
