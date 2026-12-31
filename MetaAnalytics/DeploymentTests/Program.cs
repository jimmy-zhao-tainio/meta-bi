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

    private static async Task Prepare(string analysis = "Concentration", string? bindingModule = null, ReportBindings? bindings = null,
        IReadOnlyList<SummaryItem>? summary = null, MemberRequest? members = null, ReportBindings? alternate = null,
        IReadOnlyList<string>? publicationAxes = null, string? additionalReports = null)
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        Directory.CreateDirectory(root);
        var source = MetaAnalyticsModel.CreateEmpty();
        var script = new AnalyticsScriptService();
        foreach (var file in new[]{"Bindings.mas",analysis + ".mas"})
        {
            if (file == "Bindings.mas" && bindingModule != null)
                File.WriteAllText(FileAt(file), bindingModule);
            else
                File.Copy(Path.Combine(AppContext.BaseDirectory,file),FileAt(file));
        }
        // A relational binding can supply only keys and attributes. The
        // analysis supplies the calculations, so import them as one module.
        var text = File.ReadAllText(FileAt("Bindings.mas")) + "\n" + File.ReadAllText(FileAt(analysis + ".mas"));
        if (additionalReports != null)
        {
            File.WriteAllText(FileAt("Reports.mas"), additionalReports);
            text += "\n" + additionalReports;
        }
        script.ImportCode(source, text);
        var binding = new MetaAnalyticsWorkspaceBinding();
        var original = binding.Write(source, AnalyticsModels.LoadContract());
        await WorkspaceSurface.CreateAsync(original, FileAt("Analytics"), "xml");
        var persisted = await TypedWorkspaceModelMapper.LoadStateAsync(FileAt("Analytics"));
        if (InMemoryWorkspaceComparer.FindDifference(original, persisted) is { } difference)
            throw new InvalidOperationException(difference);
        var roundTrip = binding.Read(persisted);
        File.WriteAllText(FileAt("RoundTrip.mas"),script.ExportCode(roundTrip));
        Log("Reloaded analysis and model bindings.");
        var projection = AnalysisConversion.Project(persisted, bindings, summary, members, publicationAxes);
        var derived = projection.Measures;
        await WorkspaceSurface.CreateAsync(derived,FileAt("Measures"),"xml");
        Log("Projected " + binding.Read(derived).RoleReadingList.Count + " role readings.");
        var tabular = AnalyticsToTabularConverter.Convert(derived);
        await WorkspaceSurface.CreateAsync(tabular, FileAt("Tabular"),"xml");
        var t = new MetaTabularWorkspaceBinding().Read(tabular);
        File.WriteAllLines(FileAt("Measures.dax"),t.TabularMeasureList.Select(x => $"{x.Name} = {x.Expression}"));
        Log("Tabular Weave complete.");
        var multi = AnalyticsToMultiDimensionalConverter.Convert(derived);
        await WorkspaceSurface.CreateAsync(multi,FileAt("Multi"),"xml");
        var m = new MetaMultiDimensionalWorkspaceBinding().Read(multi);
        File.WriteAllLines(FileAt("Measures.mdx"), m.NamedSetList.Select(x => $"{x.Name} = {x.Expression}")
            .Concat(m.MdxCalculationList.Select(x=>x.Expression)));
        Log("Multidimensional Weave complete.");
        if (bindingModule != null || additionalReports != null)
            PrepareQueries(analysis, binding.Read(derived), projection.Reports, t, m);
        if (alternate != null)
        {
            var other = AnalysisConversion.Project(persisted, alternate, summary, members);
            if (InMemoryWorkspaceComparer.FindDifference(derived, other.Measures) is { } mismatch)
                throw new InvalidOperationException(mismatch);
            var request = OtherReports(analysis, other.Reports, t, m, "alternate-summary").Single();
            File.WriteAllText(FileAt("alternate.dax"), TabularReport.Write(t, request));
            File.WriteAllText(FileAt("alternate.mdx"), CubeReport.Write(m, request));
        }
    }

    private static async Task<int> Main(string[] args)
    {
        try
        {
            if (args.Length != 2) throw new ArgumentException("Supply prepare or run and a run directory.");
            root = Path.GetFullPath(args[1]);
            switch (args[0])
            {
                case "prepare": await Prepare(additionalReports: """
                    rounded = round(typicalMarket, 2)
                    prior = rounded[year: previous(year)]
                    earlier = prior[year: previous(year)]
                    show typicalMarket, trend, rounded, prior, earlier by year
                    """); break;
                case "prepare-composition": await PrepareComposition(); break;
                case "run-composition": await RunReports(CompositionExamples,
                    Portfolio.InitialSql + "\n" + Contexts.InitialSql, Portfolio.ChangeSql + "\n" + Contexts.ChangeSql); break;
                case "check-composition": CheckReports(CompositionExamples, "recheck-after", ReadDatabase(), true); break;
                case "run": await RunLive(); break;
                case "prepare-annual": await PrepareAnnual(); break;
                case "run-annual": await RunReports(AnnualExamples, Annual.InitialSql, Annual.ChangeSql); break;
                case "check-annual": CheckReports(AnnualExamples, "recheck-after", ReadDatabase(), true); break;
                case "prepare-seasonal": await PrepareSeasonal(); break;
                case "run-seasonal": await RunReports(SeasonalExamples, Seasonal.InitialSql, Seasonal.ChangeSql); break;
                case "check-seasonal": CheckReports(SeasonalExamples, "recheck-after", ReadDatabase(), true); break;
                case "prepare-routes": await PrepareRoutes(); break;
                case "run-routes": await RunReports(RouteExamples, Routes.InitialSql, Routes.ChangeSql); break;
                case "check-routes": CheckReports(RouteExamples, "recheck-after", ReadDatabase(), true); break;
                case "prepare-portfolio": await PreparePortfolio(); break;
                case "run-portfolio": await RunReports(PortfolioExamples, Portfolio.InitialSql, Portfolio.ChangeSql,
                    new InitialVariant("Performance", Portfolio.PerformanceInitial, Portfolio.ReorderSql)); break;
                case "check-portfolio": CheckReports(PortfolioExamples, "recheck-after", ReadDatabase(), true); break;
                case "prepare-readings": await PrepareReadings(); break;
                case "run-readings": await RunReports(ReadingExamples, Readings.InitialSql, Readings.MutationSql,
                    new InitialVariant("Missing", Readings.MissingEmpty, Readings.UnknownSql, "empty", "unknown"),
                    new InitialVariant("Missing", Readings.MissingUnknown, Readings.PopulateSql, "all-null", "populate")); break;
                case "check-readings": CheckReports(ReadingExamples, "recheck-after", ReadDatabase(), true); break;
                case "prepare-proposal": await PrepareProposal(); break;
                case "prepare-labels": await PrepareLabels(); break;
                case "prepare-session": await PrepareSession(); break;
                case "prepare-regional": await PrepareRegional(); break;
                case "prepare-organisation": await PrepareOrganisation(); break;
                case "prepare-cash": await PrepareCash(); break;
                case "prepare-balances": await PrepareBalances(); break;
                case "prepare-terms": await PrepareTerms(); break;
                case "prepare-transit": await PrepareTransit(); break;
                case "run-transit": await RunTransit(); break;
                case "check-transit": CheckReports(["Transit"], "recheck-after", ReadDatabase(), true); break;
                case "run-terms": await RunReports(["Terms"], TermsData.InitialSql, TermsData.ChangeSql); break;
                case "check-terms": CheckReports(["Terms"], "recheck-after", ReadDatabase(), true); break;
                case "prepare-cataloguefacts": await PrepareCatalogueFacts(); break;
                case "run-cataloguefacts": await RunCatalogueFacts(); break;
                case "check-cataloguefacts": CheckReports(["CatalogueFacts"], "recheck-after", ReadDatabase(), true); break;
                case "prepare-crosswalk": await PrepareCrosswalk(); break;
                case "run-crosswalk": await RunReports(["Crosswalk"], CrosswalkData.InitialSql, CrosswalkData.ChangeSql); break;
                case "check-crosswalk": CheckReports(["Crosswalk"], "recheck-after", ReadDatabase(), true); break;
                case "prepare-scorecard": await PrepareScorecard(); break;
                case "run-scorecard": await RunReports(["Scorecard"], ScorecardData.InitialSql, ScorecardData.ChangeSql); break;
                case "check-scorecard": CheckReports(["Scorecard"], "recheck-after", ReadDatabase(), true); break;
                case "prepare-trace": await PrepareTrace(); break;
                case "run-trace": await RunReports(["Trace"], TraceData.InitialSql, TraceData.ChangeSql); break;
                case "check-trace": CheckReports(["Trace"], "recheck-after", ReadDatabase(), true); break;
                case "prepare-quantiles": await PrepareQuantiles(); break;
                case "run-quantiles": await RunReports(["Quantiles"], QuantileData.InitialSql, QuantileData.ChangeSql); break;
                case "check-quantiles": CheckReports(["Quantiles"], "recheck-after", ReadDatabase(), true); break;
                case "prepare-numbers": await PrepareNumbers(); break;
                case "run-numbers": await RunReports(["Numbers"], NumbersData.InitialSql, NumbersData.ChangeSql); break;
                case "check-numbers": CheckReports(["Numbers"], "recheck-after", ReadDatabase(), true); break;
                case "prepare-codes": await PrepareCodes(); break;
                case "run-codes": await RunReports(["Codes"], CodesData.InitialSql, CodesData.ChangeSql); break;
                case "check-codes": CheckReports(["Codes"], "recheck-after", ReadDatabase(), true); break;
                case "prepare-routing": await PrepareRouting(); break;
                case "run-routing": await RunReports(["Routing"], RoutingData.InitialSql, RoutingData.ChangeSql); break;
                case "check-routing": CheckReports(["Routing"], "recheck-after", ReadDatabase(), true); break;
                case "run-balances": await RunReports(["Balances"], BalanceData.InitialSql, BalanceData.ChangeSql); break;
                case "check-balances": CheckReports(["Balances"], "recheck-after", ReadDatabase(), true); break;
                case "prepare-catalogue": await PrepareCatalogue(); break;
                case "prepare-sampling": await PrepareSampling(); break;
                case "run-sampling": await RunSampling(); break;
                case "check-sampling": CheckReports(["Sampling"], "recheck-after", ReadDatabase(), true); break;
                case "run-catalogue": await RunReports(["Catalogue"], CatalogueData.InitialSql, CatalogueData.ChangeSql); break;
                case "check-catalogue": CheckReports(["Catalogue"], "recheck-after", ReadDatabase(), true); break;
                case "run-cash": await RunReports(["CashFlows"], CashFlowsData.InitialSql, CashFlowsData.ChangeSql,
                    new InitialVariant("CashFlows", CashFlowsData.TwoRoots, CashFlowsData.ToRepeatSql, "two", "repeat"),
                    new InitialVariant("CashFlows", CashFlowsData.RepeatRoot, CashFlowsData.ToNegativeSql, "repeated", "negative"),
                    new InitialVariant("CashFlows", CashFlowsData.Negative, CashFlowsData.ToInitialSql, "loss", "initial")); break;
                case "check-cash": CheckReports(["CashFlows"], "recheck-after", ReadDatabase(), true); break;
                case "run-organisation": await RunOrganisation(); break;
                case "check-organisation": CheckReports(["Organisation"], "recheck-after", ReadDatabase(), true); break;
                case "run-regional": await RunReports(["Regional"], RegionalData.InitialSql, RegionalData.ChangeSql); break;
                case "check-regional": CheckReports(["Regional"], "recheck-after", ReadDatabase(), true); break;
                case "run-session": await RunReports(["Session"], SessionData.InitialSql, SessionData.ChangeSql); break;
                case "check-session": CheckReports(["Session"], "recheck-after", ReadDatabase(), true); break;
                case "run-labels": await RunReports(["Labels"], LabelsData.InitialSql, LabelsData.ChangeSql); break;
                case "check-labels": CheckReports(["Labels"], "recheck-after", ReadDatabase(), true); break;
                case "run-proposal": await RunReports(["Expansion"], ProposalData.InitialSql, ProposalData.ChangeSql); break;
                case "check-proposal": CheckReports(["Expansion"], "recheck-after", ReadDatabase(), true); break;
                case "prepare-detail": await PrepareDetail(); break;
                case "run-detail": await RunReports(["Invoice"], InvoiceData.InitialSql, InvoiceData.ChangeSql); break;
                case "check-detail": CheckReports(["Invoice"], "recheck-after", ReadDatabase(), true); break;
                case "prepare-statistics": await PrepareStatistics(); break;
                case "run-statistics": await RunReports(StatisticalExamples, StatisticsData.InitialSql, StatisticsData.ChangeSql,
                    new InitialVariant("Regression", StatisticsData.FlatPredictor, StatisticsData.VaryPredictorSql, "flat-x", "vary-x"),
                    new InitialVariant("Regression", StatisticsData.FlatResponse, StatisticsData.VaryResponseSql, "flat-y", "vary-y")); break;
                case "check-statistics": CheckReports(StatisticalExamples, "recheck-after", ReadDatabase(), true); break;
                case "prepare-contexts": await PrepareContexts(); break;
                case "run-contexts": await RunReports(ContextExamples, Contexts.InitialSql, Contexts.ChangeSql); break;
                case "check-contexts": CheckReports(ContextExamples, "recheck-after", ReadDatabase(), true); break;
                case "prepare-sequences": await PrepareSequences(); break;
                case "run-sequences": await RunReports(SequenceExamples, Sequences.InitialSql, Sequences.ChangeSql,
                    new InitialVariant("Observations", Sequences.NoObservation, Sequences.ApproveSql, "no-reading", "approve")); break;
                case "check-sequences": CheckReports(SequenceExamples, "recheck-after", ReadDatabase(), true); break;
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
