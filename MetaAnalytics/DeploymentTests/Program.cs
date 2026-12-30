using Meta.Integration;
using Meta.Operations.Domain;
using MetaAnalytics.Core;
using MetaAnalytics.Script;
using MetaConvert.AnalyticsToMultiDimensional;
using MetaConvert.AnalyticsToTabular;
using MetaMultiDimensional;
using MetaTabular;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private const string TabServer = @"localhost\TABULAR";
    private const string CubeServer = @"localhost\MULTI";
    private static string root = "";
    private static string FileAt(string name) => Path.Combine(root,name);
    private static void Log(string text)
    {
        Console.WriteLine(text);
        File.AppendAllText(FileAt("run.log"), $"{DateTimeOffset.UtcNow:O} {text}\n");
    }

    private static async Task Prepare()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        Directory.CreateDirectory(root);
        var source = MetaAnalyticsModel.CreateEmpty();
        var script = new AnalyticsScriptService();
        foreach (var file in new[]{"Bindings.mas","Concentration.mas"})
        {
            File.Copy(Path.Combine(AppContext.BaseDirectory,file),FileAt(file));
            script.ImportFile(source,FileAt(file));
        }
        var binding = new MetaAnalyticsWorkspaceBinding();
        var original = binding.Write(source, AnalyticsModels.LoadContract());
        await WorkspaceSurface.CreateAsync(original, FileAt("Analytics"), "xml");
        var persisted = await TypedWorkspaceModelMapper.LoadStateAsync(FileAt("Analytics"));
        if (InMemoryWorkspaceComparer.FindDifference(original, persisted) is { } difference)
            throw new InvalidOperationException(difference);
        var roundTrip = binding.Read(persisted);
        File.WriteAllText(FileAt("RoundTrip.mas"),script.ExportCode(roundTrip));
        Log("Reloaded analysis and model bindings.");
        var derived = AnalysisConversion.ForConversion(persisted);
        await WorkspaceSurface.CreateAsync(derived,FileAt("Measures"),"xml");
        Log("Projected " + binding.Read(derived).RoleReadingList.Count + " role readings.");
        var tabular = AnalyticsToTabularConverter.Convert(persisted);
        await WorkspaceSurface.CreateAsync(tabular, FileAt("Tabular"),"xml");
        var t = new MetaTabularWorkspaceBinding().Read(tabular);
        File.WriteAllLines(FileAt("Measures.dax"),t.TabularMeasureList.Select(x => $"{x.Name} = {x.Expression}"));
        Log("Tabular Weave complete.");
        var multi = AnalyticsToMultiDimensionalConverter.Convert(persisted);
        await WorkspaceSurface.CreateAsync(multi,FileAt("Multi"),"xml");
        var m = new MetaMultiDimensionalWorkspaceBinding().Read(multi);
        File.WriteAllLines(FileAt("Measures.mdx"), m.NamedSetList.Select(x => $"{x.Name} = {x.Expression}")
            .Concat(m.MdxCalculationList.Select(x=>x.Expression)));
        Log("Multidimensional Weave complete.");
    }

    private static async Task<int> Main(string[] args)
    {
        try
        {
            if (args.Length != 2) throw new ArgumentException("Supply prepare or run and a run directory.");
            root = Path.GetFullPath(args[1]);
            switch (args[0])
            {
                case "prepare": await Prepare(); break;
                case "run": await RunLive(); break;
                case "check-before": Check("recheck-before", ReadDatabase(), Before); break;
                case "check-after": Check("recheck-after", ReadDatabase(), After); break;
                default: throw new ArgumentException("Unknown operation.");
            }
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
