using System.Globalization;
using MetaAnalytics.Script;
using MetaConvert.AnalyticsToMultiDimensional;
using MetaConvert.AnalyticsToTabular;
using Microsoft.AnalysisServices.AdomdClient;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static readonly string[] AnnualExamples = ["Change", "Comparison"];
    private static readonly string[] Changes = ["year", "margin", "marginChange", "incrementalMargin"];
    private static readonly string[] Comparisons = ["year", "sales.current", "sales.previous", "sales.change",
        "sales.growth", "earnings.current", "earnings.previous", "earnings.change", "earnings.growth"];

    private static async Task PrepareAnnual()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        var body = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Annual.mas.inc"));
        foreach (var name in AnnualExamples)
        {
            root = Path.Combine(parent, name);
            await Prepare(name, $"model {name}\n\n{body}");
        }
        root = parent;
    }

    private static readonly string[] SeasonalExamples = ["Leaders", "Defending"];

    private static async Task PrepareSeasonal()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Leaders");
        await Prepare("Leaders", """
            model Leaders
            stored {
                domain Rider(key RiderId: Int32, DisplayName: Text, team: Text, age: Int32)
                role rider: Rider
                source Standings(key id: Int32, RiderId: Rider, Score: Int64) by rider = RiderId
                points = sum(Standings.Score)
            }
            """, new ReportBindings([new("name","rider","DisplayName"), new("team","rider","team"), new("age","rider","age")], []));
        root = Path.Combine(parent, "Defending");
        await Prepare("Defending", """
            model Defending
            stored {
                domain Rider(key RiderId: Int32)
                domain Season(key SeasonId: Int32)
                role rider: Rider
                role season: Season
                source Results(key id: Int32, RiderId: Rider, SeasonId: Season, Score: Int64)
                    by rider = RiderId, season = SeasonId
                points = sum(Results.Score)
            }
            """, new ReportBindings([], [new("contest","CalendarCopy")]));
        root = parent;
    }

    private static string[] Labels(string name) => name switch
    {
        "Concentration" => ["year", "typicalMarket", "trend", "rounded", "prior", "earlier"],
        "Change" => Changes,
        "Incidents" => ["together.size","overall.size","apart.size","together.total","overall.typical","share","apart.total","control","caption","fourth","eighth","adjusted"],
        "Outlook" => ["sales.middle","sales.downside","outlook.above","outlook.below","outlook.check","collapsed"],
        "Standing" => ["rider","race","bib","time","result.ahead","result.gap","result.doubled","result.size","result.typical","result.difference","result.typicalGap","result.raceGap"],
        "Standing-competition" => ["rider","race","clockPlace","clockPosition","fieldPlace","fieldPosition","firstTime","lastOfTwo","rankAhead","raceMeanPlace"],
        "Standing-cut" => ["rider","race","qualifies","seated","reserve"],
        "Standing-slots" => ["race","firstTime","lastOfTwo","lastPlace","pastEnd"],
        "Comparison" => Comparisons,
        "Leaders" => ["rider", "name", "team", "age"],
        "Defending" => ["contest", "season", "performance"],
        "Origin" or "Destination" or "Independent" or "Strict" or "Fallback" => ["airport", "passengers"],
        "Festival" => ["Screening.Feature", "sold"],
        "Festival-trailer" => ["Screening.Trailer", "sold"],
        "Festival-matrix" => ["Screening.Feature", "Screening.Trailer", "sold"],
        "Festival-share" => ["Screening.Feature", "Screening.Trailer", "share"],
        "Iteration" => ["day", "count(c)", "days", "baselines", "transferred", "count(reversed)",
            "otherDays", "otherBaselines", "otherTransferred", "restrictTo(c)", "visitAll(c)"],
        "Iteration-visits" => ["day", "x", "moved", "analytical", "copied", "daysFirst", "emptyFirst"],
        "Iteration-matrix" => ["baseline", "day", "units", "difference", "x[day: baseline]"],
        "Airports" => ["origin", "destination", "domestic"],
        "Addresses" or "Adjusted" => ["country", "invoiced", "delivered"],
        "Unserved" => UnservedLabels,
        "Buyers" => ["buyers", "sameOrder", "eitherOrder"],
        "Shares" => ["shop", "local", "market", "world", "marketShare", "globalShare"],
        "Shares-current" => ["shop","identity","peers","width","inside","centre","remaining","chosen","available","exclusive","check"],
        "Shares-eligible" or "Shares-winner" => ["shop", "local", "market", "world", "winning"],
        "Shares-balanced" or "Shares-empty" => ["shop", "local", "balance", "combined", "control", "reduced", "rounded"],
        "Shares-outside" => ["shop", "local", "market", "one(middle)", "outerAmount", "outerMean", "count(covered)",
            "allCovered", "marketRate", "outerRate", "typicalRate"],
        "Performance" => ["shop", "performance.volume", "performance.revenue", "performance.profit", "performance.margin"],
        "Grain" => ["revenue", "perOrder", "perCustomer", "perDay"],
        "Missing" => ["sales", "reported", "complete"],
        "Totals" => ["stock", "overall", "typical"],
        "Visits" => ["visits", "stations", "secondStop", "count(revisited)"],
        "Visits-members" => ["stops", "revisited"],
        "Sampling" => ["count(survey)", "reach"],
        "Sampling-members" => ["customer", "survey"],
        "Observations" => ["temperature", "pressure", "age", "readingKey"],
        "Race" => ["rider", "race", "time", "podium", "ahead", "gap", "neighbours", "localPace"],
        "Comparable" => ["day", "current", "prior", "growth"],
        "Expansion" => ["year", "region", "profit", "profit[expansion]", "profit[expansion] - profit"],
        "Expansion-proposal" => ["year", "region", "price", "volume"],
        "Labels" => ["customer", "country", "name", "age", "amount", "eligible", "label"],
        "Session" => ["region", "localRevenue"],
        "Regional" => ["region", "shop", "year", "quarter", "revenue", "profit", "margin"],
        "Regional-choices" => ["region", "shop", "revenue", "regionTotal", "shopTotal", "pair", "flipped",
            "shopFirst", "regionFirst", "fromOne", "fromTwo", "peakFirst", "peakFlipped", "rounded",
            "amountAtBest", "bestMargin"],
        "Regional-transposed" => ["shop","region",..Labels("Regional-choices").Skip(2)],
        "Regional-rankings" => ["region", "year", "atFirst", "atLast", "earned", "inBand", "exactHigh", "exactLow",
            "count(highestBand)", "one(first)"],
        "Regional-stages" => ["year", "shop", "fixedWinner", "perShop", "currentWinnerThen", "priorWinnerThen"],
        "Regional-subset" => ["shop", "fixedWinner", "perShop"],
        "Regional-ahead" => ["year", "shop", "aheadFixed", "aheadLocal"],
        "Regional-predecessor" => ["year", "shop", "lastForCurrent", "lastForPrior"],
        "Regional-levels" => ["region","shop","year","quarter","revenue","depth","periodCell","summaryProfit","scopeSize","regionKey"],
        "Regional-gaps" => ["year","quarter","profit"],
        "Regional-hurdle" => ["year","quarter","profit","hurdle"],
        "Regional-capture" => ["region","shop","revenue","better","again","chains","locked","reranked","excess"],
        "Regional-filters" => ["region","shop","onlyShop","flows","noShop","noRegion","cleared","forced"],
        "Regional-implicit" or "Regional-explicit" => ["shop","onlyShop","requested","displayed"],
        "Regional-restricted" => ["shop","revenue","better","repeated","moved","halfway","others","locked","reranked"],
        "Regional-absent" => ["year","quarter","observed.amount","observed.chance","onlyShop","flows"],
        "Regional-chosen" => ["shop","fixedKeys","visitedKeys","peerCount"],
        "Organisation" => ["employee", "team", "peers", "management", "payroll"],
        "Organisation-tree" or "Organisation-expanded" => ["employee","depth","childCount"],
        "Organisation-roots" => ["employee","salary"],
        "Organisation-navigation" => ["employee","depth","managerKey","managerPay","grandparentKey","childCount","childPay","grandchildCount","onlyChildKey"],
        "CashFlows" => ["value", "count(returns)", "yield", "periodValue", "count(periodReturns)", "periodYield"],
        "Balances" => ["day","exact","monthLast","throughLast","carried","monthFirstKey","monthLastKey"],
        "Balances-calendar" => ["day","opens","closes","prior","civilDays","listedDays","remaining","yearNumber","monthNumber","dayNumber","review"],
        "Balances-selection" => ["day","earliest","latest","throughLast"],
        "Balances-rollup" => ["day","low","high","combined"],
        "Terms" => ["deal","accrued","depreciation","payment","price","decimalQuote","annualRate"],
        "Terms-growth" => ["deal","periodRate","horizon","typical","logRate","root"],
        "Transit" => ["journey","elapsed","expected","delay","bias"],
        "Transit-features" => ["journey","length","stops"],
        "CatalogueFacts" => ["asset","grantee","tableName","roleName","catalogueRows","encoding","compressed","directRead","directWrite","readers"],
        "Crosswalk" => ["former","currentUnit","oldDepth","newDepth","oldScope","newScope"],
        "Scorecard" => ["site","hits","attainment","width","headings","total","base","names","aboveMean","reported","definitions"],
        "Scorecard-edits" => ["site","affected","increases","net","check","control"],
        "Trace" => ["point","slot","previousValue","localMean","keepPoint","path","offScreen"],
        "Trace-other" => ["point","slot","previousValue","localMean","keepPoint","path","offScreen"],
        "Quantiles" => ["draw","uniform","standard","outcome","upper"],
        "Numbers" => ["sample","flags","moved","odd","hex","digits","combinations","sine","cosine","hyperbolic"],
        "Codes" => ["entry","parsed","equalNumber","fallback","literal","folded","offset","initial","symbol","failed","absent"],
        "Codes-diagnostic" => ["entry","check.value","check.absent","check.failed","recovered"],
        "Routing" => ["ticket","available","uniqueDesk","assigned"],
        "Routing-pairs" => ["ticket","desk","name"],
        "Catalogue" => ["measure", "name", "definition", "unit", "dependencies"],
        "Catalogue-unused" => ["measure", "name"],
        "Session-summary" or "Session-alternate-summary" => ["today", "currency", "language"],
        "Invoice" => ["region", "shop", "revenue"],
        "Invoice-iteration" => ["region", "shop", "repeated", "average", "shares", "typicalShare"],
        "Invoice-detail" or "Invoice-other" or "Invoice-empty" => ["lines", "invoice", "customer", "product", "quantity", "price", "amount"],
        "Regression" => ["day", "sensitivity", "explained", "expected", "residual"],
        "Uncertainty" => ["typical", "slow", "spread", "interval.lower", "interval.upper", "lateRisk"],
        "Revisions" => ["actual", "budget", "forecast", "variance", "revision", "adjusted"],
        _ => throw new ArgumentOutOfRangeException(nameof(name))
    };

    private static IReadOnlyList<MeasureReport> OtherReports(string name, IReadOnlyList<MeasureReport> reports,
        MetaTabular.MetaTabularModel tab, MetaMultiDimensional.MetaMultiDimensionalModel cube, string file)
    {
        if (reports.Count == 1 || !reports.Any(r => r.Name == "summary" && r.Rows == null)
            || !reports.Any(r => r.Rows != null && r.Name != "members")) return reports;
        var summary = reports.Single(r => r.Name == "summary");
        if (!summary.Columns.Select(c => c.Label).SequenceEqual(Labels(name + "-" + file)))
            throw new InvalidDataException("Unexpected summary fields.");
        File.WriteAllText(FileAt(file + ".dax"), TabularReport.Write(tab, summary));
        File.WriteAllText(FileAt(file + ".mdx"), CubeReport.Write(cube, summary));
        return reports.Where(r => r != summary).ToArray();
    }

    private static void PrepareQueries(string name, MetaAnalyticsModel measures,
        IReadOnlyList<MeasureReport> reports, MetaTabular.MetaTabularModel tab, MetaMultiDimensional.MetaMultiDimensionalModel cube)
    {
        reports = OtherReports(name, reports, tab, cube, "summary");
        void WriteReport(string file, MeasureReport report)
        {
            var labels = report.Axes.Select(a => a.Name).Concat(report.Columns.Select(c => c.Label));
            if (!labels.SequenceEqual(Labels(name + "-" + file)))
                throw new InvalidDataException($"Unexpected layout for {name}-{file}.");
            File.WriteAllText(FileAt(file + ".dax"), TabularReport.Write(tab, report));
            File.WriteAllText(FileAt(file + ".mdx"), CubeReport.Write(cube, report));
        }
        if (name == "Transit")
        {
            WriteReport("features", reports.Single(r => r.Prediction != null));
            reports = reports.Where(r => r.Prediction == null).ToArray();
        }
        if (name == "Routing")
        {
            WriteReport("pairs", reports[1]);
            reports = [reports[0]];
        }
        if (name == "Festival")
        {
            if (reports.Count != 4) throw new InvalidDataException("Expected both film roles, sales and shares.");
            WriteReport("trailer", reports[1]);
            WriteReport("matrix", reports[2]);
            WriteReport("share", reports[3]);
            reports = [reports[0]];
        }
        if (name == "Iteration")
        {
            WriteReport("visits", reports[1]);
            WriteReport("matrix", reports[2]);
            reports = [reports[0]];
        }
        if (name == "Scorecard")
        {
            WriteReport("edits", reports[1]);
            reports = [reports[0]];
        }
        if (name == "Invoice")
        {
            WriteReport("iteration", reports[1]);
            reports = [reports[0]];
        }
        if (name == "Codes")
        {
            WriteReport("diagnostic", reports[1]);
            reports = [reports[0]];
        }
        if (name == "Trace")
        {
            WriteReport("other", reports[0].WithDisplay(3,2,6,4,1));
            reports = [reports[0].WithDisplay(4,2,1,6,3)];
        }
        if (name == "Terms")
        {
            WriteReport("growth", reports[1]);
            reports = [reports[0]];
        }
        if (name == "Balances")
        {
            WriteReport("calendar", reports[1]);
            WriteReport("selection", reports[2] with { SelectedKeys = [3,4,6,7,9] });
            WriteReport("rollup", reports[3]);
            reports = [reports[0]];
        }
        if (name == "Organisation")
        {
            WriteReport("navigation", reports[0]);
            WriteReport("tree", reports[1]);
            WriteReport("expanded", reports[2]);
            WriteReport("roots", reports[3]);
            reports = [reports.Single(r => r.Name == "members")];
        }
        if (name == "Standing")
        {
            WriteReport("competition", reports[1]);
            WriteReport("cut", reports[2]);
            WriteReport("slots", reports[3]);
            reports = [reports[0]];
        }
        if (name == "Regional")
        {
            WriteReport("choices", reports[1]);
            WriteReport("transposed", reports[2]);
            WriteReport("rankings", reports[3]);
            WriteReport("stages", reports[4]);
            WriteReport("subset", reports[5] with { SelectedKeys = [2,3] });
            WriteReport("ahead", reports[6]);
            WriteReport("predecessor", reports[7]);
            WriteReport("levels", reports[8]);
            WriteReport("gaps", reports[9]);
            WriteReport("hurdle", reports[10]);
            WriteReport("capture", reports[11]);
            WriteReport("filters", reports[12]);
            WriteReport("implicit", reports[13]);
            WriteReport("explicit", reports[13] with { SelectedKeys = [1,2,3] });
            WriteReport("restricted", reports[14] with { SelectedKeys = [2,3] });
            WriteReport("absent", reports[15]);
            WriteReport("chosen", reports[16]);
            reports = [reports[0]];
        }
        if (name == "Shares")
        {
            WriteReport("eligible", reports[0] with { SelectedKeys = [1,2] });
            WriteReport("winner", reports[1] with { SelectedKeys = [1,2] });
            WriteReport("balanced", reports[2] with { SelectedKeys = [1,2] });
            WriteReport("empty", reports[2] with { SelectedKeys = [] });
            WriteReport("outside", reports[3] with { SelectedKeys = [1,2,3] });
            WriteReport("current", reports[4] with { SelectedKeys = [1,2,3] });
            reports = [reports.Single(r => r.Name == "members")];
        }
        if (name == "Catalogue")
        {
            var unused = reports[1];
            if (!unused.Axes.Select(a => a.Name).Concat(unused.Columns.Select(c => c.Label)).SequenceEqual(Labels(name + "-unused")))
                throw new InvalidDataException("Unexpected secondary report fields.");
            File.WriteAllText(FileAt("unused.dax"), TabularReport.Write(tab, unused));
            File.WriteAllText(FileAt("unused.mdx"), CubeReport.Write(cube, unused));
            reports = [reports[0]];
        }
        if (name == "Expansion")
        {
            var proposal = reports.Single(r => r.Destination != null);
            if (proposal.Destination != new PublicationTarget("Planning", "proposal") ||
                !proposal.Axes.Select(a => a.Name).Concat(proposal.Columns.Select(c => c.Label)).SequenceEqual(Labels(name + "-proposal")))
                throw new InvalidDataException("Unexpected publication target or fields.");
            File.WriteAllText(FileAt("proposal.dax"), TabularReport.Write(tab, proposal));
            File.WriteAllText(FileAt("proposal.mdx"), CubeReport.Write(cube, proposal));
            reports = reports.Where(r => r.Destination == null).ToArray();
        }
        if (reports.Count > 1)
        {
            var detail = reports.Single(r => r.Name == "members");
            if (!new[] { detail.Axis }.Concat(detail.Columns.Select(c => c.Label)).SequenceEqual(Labels(name + "-members")))
                throw new InvalidDataException("Unexpected member layout.");
            File.WriteAllText(FileAt("members.dax"), TabularReport.Write(tab, detail));
            File.WriteAllText(FileAt("members.mdx"), CubeReport.Write(cube, detail));
            reports = reports.Where(r => r != detail).ToArray();
        }
        // Change defines measures only. The client requests them by year.
        // The other requests come from show or an explicit client summary.
        var request = name == "Change" && reports.Count == 0
            ? new MeasureReport("annual", "year",
                measures.AttributeList.Single(a => a.Table.Name == "Year" && a.IsKey == "true").Id,
                Changes.Skip(1).Select(label => new MeasureColumn(label,
                    measures.MeasureList.Single(m => m.Name == label).Id)).ToArray())
            : reports.Single();
        var columns = request.Axes.Select(a => a.Name).Concat(request.Columns.Select(c => c.Label)).ToArray();
        if (!columns.SequenceEqual(Labels(name)))
            throw new InvalidDataException("Unexpected report layout " + string.Join(", ", columns));
        File.WriteAllLines(FileAt("columns.txt"), columns);
        if (name == "Invoice")
        {
            foreach (var (file, region, shop) in new[] { ("detail",1,1), ("other",2,1), ("empty",2,2) })
            {
                var drill = request.Drill("revenue", region, shop);
                if (!drill.Axes.Select(a => a.Name).Concat(drill.Columns.Select(c => c.Label)).SequenceEqual(Labels(name + "-" + file)))
                    throw new InvalidDataException("Unexpected detail layout.");
                File.WriteAllText(FileAt(file + ".dax"), TabularReport.Write(tab, drill));
                File.WriteAllText(FileAt(file + ".mdx"), CubeReport.Write(cube, drill));
            }
        }
        if (name == "Shares")
        {
            var other = request with { SelectedKeys = [2,6] };
            File.WriteAllText(FileAt("alternate.dax"), TabularReport.Write(tab, other));
            File.WriteAllText(FileAt("alternate.mdx"), CubeReport.Write(cube, other));
            request = request with { SelectedKeys = [1,2,3] };
        }
        File.WriteAllText(FileAt("request.dax"), TabularReport.Write(tab, request));
        File.WriteAllText(FileAt("request.mdx"), CubeReport.Write(cube, request));
    }

    private static object?[][] ExpectedRows(string name, bool changed)
    {
        if (name == "Leaders") return changed ? Seasonal.LeadersAfter : Seasonal.LeadersBefore;
        if (name == "Defending") return changed ? Seasonal.DefendingAfter : Seasonal.DefendingBefore;
        if (ApplicationExamples.Contains(name) || PolicyExamples.Contains(name)) return ApplicationData.Expected(name, changed);
        if (name == "Festival") return FestivalData.Features(changed);
        if (name == "Festival-trailer") return FestivalData.Trailers(changed);
        if (name == "Festival-matrix") return FestivalData.Matrix(changed);
        if (name == "Festival-share") return FestivalData.Shares(changed);
        if (name == "Iteration") return IterationData.Members(changed);
        if (name == "Iteration-alternate") return IterationData.Selected(changed);
        if (name == "Iteration-visits") return IterationData.Visits(changed);
        if (name == "Iteration-matrix") return IterationData.Matrix(changed);
        if (name == "Airports") return changed ? Routes.AirportsAfter : Routes.AirportsBefore;
        if (name == "Addresses") return changed ? Routes.AddressesAfter : Routes.AddressesBefore;
        if (name == "Adjusted") return changed ? Routes.AdjustedAfter : Routes.AdjustedBefore;
        if (name == "Unserved") return changed ? Routes.UnservedAfter : Routes.UnservedBefore;
        if (name == "Buyers") return changed ? Portfolio.BuyersAfter : Portfolio.BuyersBefore;
        if (name == "Shares") return changed ? Portfolio.SharesAfter : Portfolio.SharesBefore;
        if (name == "Shares-alternate") return changed ? Portfolio.AlternateAfter : Portfolio.AlternateBefore;
        if (name == "Shares-eligible") return changed ? Portfolio.EligibleAfter : Portfolio.EligibleBefore;
        if (name == "Shares-winner") return changed ? [Portfolio.EligibleAfter[0]] : [Portfolio.EligibleBefore[1]];
        if (name == "Shares-balanced") return changed ? Portfolio.BalancedAfter : Portfolio.BalancedBefore;
        if (name == "Shares-empty") return [];
        if (name == "Shares-outside") return changed ? Portfolio.OutsideAfter : Portfolio.OutsideBefore;
        if (name == "Shares-current") return changed ? Portfolio.CurrentAfter : Portfolio.CurrentBefore;
        if (name == "Performance") return changed ? Portfolio.PerformanceAfter : Portfolio.PerformanceBefore;
        if (name == "Grain") return changed ? Readings.GrainAfter : Readings.GrainBefore;
        if (name == "Missing") return changed ? Readings.MissingAfter : Readings.MissingBefore;
        if (name == "Totals") return changed ? Readings.TotalsAfter : Readings.TotalsBefore;
        if (name == "Visits") return changed ? Sequences.VisitsAfter : Sequences.VisitsBefore;
        if (name == "Sampling") return changed ? SamplingData.SummaryAfter : SamplingData.SummaryBefore;
        if (name == "Sampling-members") return changed ? SamplingData.MembersAfter : SamplingData.MembersBefore;
        if (name == "Visits-members") return changed ? Sequences.RepeatsAfter : Sequences.RepeatsBefore;
        if (name == "Observations") return changed ? Sequences.ObservationsAfter : Sequences.ObservationsBefore;
        if (name == "Race") return changed ? Contexts.RaceAfter : Contexts.RaceBefore;
        if (name == "Comparable") return changed ? Contexts.ComparableAfter : Contexts.ComparableBefore;
        if (name == "Regression") return changed ? StatisticsData.RegressionAfter : StatisticsData.RegressionBefore;
        if (name == "Expansion") return changed ? ProposalData.After : ProposalData.Before;
        if (name == "Labels") return changed ? LabelsData.After : LabelsData.Before;
        if (name == "Session") return changed ? SessionData.After : SessionData.Before;
        if (name == "Regional") return changed ? RegionalData.After : RegionalData.Before;
        if (name == "Regional-chosen") return RegionalData.ChosenKeys;
        if (name == "Regional-choices") return changed ? RegionalData.ChoicesAfter : RegionalData.ChoicesBefore;
        if (name == "Regional-rankings") return changed ? RegionalData.RankingsAfter : RegionalData.RankingsBefore;
        if (name == "Regional-stages") return changed ? RegionalData.StagesAfter : RegionalData.StagesBefore;
        if (name == "Regional-ahead") return changed ? RegionalData.AheadAfter : RegionalData.AheadBefore;
        if (name == "Regional-predecessor") return changed ? RegionalData.PredecessorAfter : RegionalData.PredecessorBefore;
        if (name == "Regional-levels") return changed ? RegionalData.LevelsAfter : RegionalData.LevelsBefore;
        if (name == "Regional-gaps") return changed ? RegionalData.GapsAfter : RegionalData.GapsBefore;
        if (name == "Regional-hurdle") return changed ? RegionalData.HurdleAfter : RegionalData.HurdleBefore;
        if (name == "Regional-capture") return changed ? RegionalData.CaptureAfter : RegionalData.CaptureBefore;
        if (name == "Regional-filters") return
        [
            [1,1,1,1,1,1,0,1],[1,2,1,1,1,1,0,1],[1,3,1,1,1,1,0,1],[1,null,0,1,1,0,0,1],
            [2,1,1,1,1,1,0,1],[2,2,1,1,1,1,0,1],[2,3,1,1,1,1,0,1],[2,null,0,1,1,0,0,1],
            [null,null,0,0,0,0,0,1]
        ];
        if (name == "Regional-implicit") return [[1,1,0,1],[2,1,0,1],[3,1,0,1]];
        if (name == "Regional-explicit") return [[1,1,1,1],[2,1,1,1],[3,1,1,1]];
        if (name == "Regional-absent") return
        [
            [2019,1,1000,0.5,0,1],[2019,2,null,null,0,1],
            [2020,1,changed ? 245 : 300,0.5,0,1],[2020,2,changed ? 55 : 40,0.5,0,1],
            [2025,1,changed ? 180 : 130,0.5,0,1],changed ? [2025,2,24,0.5,0,1] : [2025,2,null,null,0,1],
            [2026,1,null,null,0,1],[2026,2,800,0.5,0,1]
        ];
        // Exclude the overall leader. Shop 3 wins the selected pair, but region 1 prefers shop 2.
        if (name == "Regional-restricted") return changed
            ? [[2,195,1,390,1117,195,1844,461,491],[3,922,0,1844,1117,195,390,461,491]]
            : [[2,180,1,360,1120,180,1880,470,485],[3,940,0,1880,1120,180,360,470,485]];
        if (name == "Regional-subset") return changed ? [[2,100,491],[3,458.5,491]] : [[2,115,485],[3,445,485]];
        if (name == "Regional-transposed")
            return ExpectedRows("Regional-choices", changed).OrderBy(row => row[1]).ThenBy(row => row[0])
                .Select(row => (object?[])[row[1],row[0],..row.Skip(2)]).ToArray();
        if (name == "Organisation") return changed ? OrganisationData.After : OrganisationData.Before;
        if (name == "Organisation-tree") return changed ? OrganisationData.TreeAfter : OrganisationData.TreeBefore;
        if (name == "Organisation-expanded") return changed ? OrganisationData.ExpandedAfter : OrganisationData.ExpandedBefore;
        if (name == "Organisation-roots") return OrganisationData.Roots;
        if (name == "Organisation-navigation") return changed ? OrganisationData.NavigationAfter : OrganisationData.NavigationBefore;
        if (name == "CashFlows") return changed ? CashFlowsData.After : CashFlowsData.Before;
        if (name == "Balances") return changed ? BalanceData.After : BalanceData.Before;
        if (name == "Balances-calendar") return BalanceData.Calendar;
        if (name == "Balances-selection") return BalanceData.Selection(changed);
        if (name == "Balances-rollup") return BalanceData.Rollup(changed);
        if (name == "Terms") return changed ? TermsData.After : TermsData.Before;
        if (name == "Terms-growth") return TermsData.Growth(changed);
        if (name == "Transit") return changed ? TransitData.After : TransitData.Before;
        if (name == "Transit-features") return TransitData.Features;
        if (name == "CatalogueFacts") return changed ? CatalogueFactsData.After : CatalogueFactsData.Before;
        if (name == "Crosswalk") return changed ? CrosswalkData.After : CrosswalkData.Before;
        if (name == "Scorecard") return changed ? ScorecardData.After : ScorecardData.Before;
        if (name == "Scorecard-edits") return changed ? ScorecardData.EditsAfter : ScorecardData.EditsBefore;
        if (name == "Trace") return changed ? TraceData.After : TraceData.Before;
        if (name == "Trace-other") return changed ? TraceData.OtherAfter : TraceData.OtherBefore;
        if (name == "Quantiles") return changed ? QuantileData.After : QuantileData.Before;
        if (name == "Numbers") return changed ? NumbersData.After : NumbersData.Before;
        if (name == "Codes") return changed ? CodesData.After : CodesData.Before;
        if (name == "Codes-diagnostic") return changed ? CodesData.DiagnosticAfter : CodesData.DiagnosticBefore;
        if (name == "Routing") return changed ? RoutingData.After : RoutingData.Before;
        if (name == "Routing-pairs") return changed ? RoutingData.PairsAfter : RoutingData.PairsBefore;
        if (name == "Catalogue") return changed ? CatalogueData.After : CatalogueData.Before;
        if (name == "Incidents") return changed ? CompositionData.IncidentAfter : CompositionData.IncidentBefore;
        if (name == "Outlook") return changed ? CompositionData.OutlookAfter : CompositionData.OutlookBefore;
        if (name == "Standing") return changed ? CompositionData.StandingAfter : CompositionData.StandingBefore;
        if (name == "Standing-competition") return changed ? CompositionData.CompetitionAfter : CompositionData.CompetitionBefore;
        if (name == "Standing-cut") return changed ? CompositionData.CutAfter : CompositionData.CutBefore;
        if (name == "Standing-slots") return changed ? CompositionData.SlotsAfter : CompositionData.SlotsBefore;
        if (name == "Catalogue-unused") return changed ? CatalogueData.UnusedAfter : CatalogueData.UnusedBefore;
        if (name == "Session-alternate") return changed ? SessionData.AlternateAfter : SessionData.AlternateBefore;
        if (name == "Session-summary") return [[new DateTime(2026,12,31),"SEK","sv-SE"]];
        if (name == "Session-alternate-summary") return [[new DateTime(2026,12,30),"EUR","fr-CA"]];
        if (name == "Expansion-proposal") return changed ? ProposalData.ProposalAfter : ProposalData.ProposalBefore;
        if (name == "Invoice") return changed ? InvoiceData.After : InvoiceData.Before;
        if (name == "Invoice-iteration") return changed ? InvoiceData.IterationAfter : InvoiceData.IterationBefore;
        if (name == "Invoice-detail") return changed ? InvoiceData.DetailAfter : InvoiceData.DetailBefore;
        if (name == "Invoice-other") return changed ? InvoiceData.OtherAfter : InvoiceData.OtherBefore;
        if (name == "Invoice-empty") return [];
        if (name == "Uncertainty") return changed ? StatisticsData.UncertaintyAfter : StatisticsData.UncertaintyBefore;
        if (name == "Revisions") return changed ? Contexts.RevisionsAfter : Contexts.RevisionsBefore;
        if (name == "Revisions-alternate") return changed ? Contexts.ReassignedAfter : Contexts.ReassignedBefore;
        if (name is not ("Change" or "Comparison")) throw new ArgumentOutOfRangeException(nameof(name));
        return (changed ? Annual.After : Annual.Before).Select(item => name == "Change"
            ? new object?[] {item.Year, item.Margin, item.MarginChange, item.IncrementalMargin}
            : new object?[] {item.Year, item.Revenue, item.PriorRevenue, item.RevenueChange, item.RevenueGrowth,
                item.Profit, item.PriorProfit, item.ProfitChange, item.ProfitGrowth}).ToArray();
    }

    private sealed record InitialVariant(string Example, object?[][] Rows, string Change,
        string Initial = "original-order", string Action = "reorder");

    private static async Task RunReports(string[] examples, string initialSql, string mutation, params InitialVariant[] variants)
    {
        var parent = root;
        string db = CreateFixture(initialSql, mutation);
        Dictionary<string,string> originals = [];
        foreach (var name in examples)
        {
            root = Path.Combine(parent, name);
            var catalog = db + "_" + name;
            if (ApplicationExamples.Contains(name) || name == "Festival") await DeployApplication(catalog, db);
            else await Deploy(catalog, db);
            originals[name] = Snapshot(catalog, "before");
        }
        root = parent;
        foreach (var variant in variants)
        {
            File.WriteAllText(FileAt(variant.Action + ".sql"), variant.Change);
            CheckReports([variant.Example], variant.Initial, db, false, variant.Rows);
            Fixture.Change(db, variant.Change);
            CheckReports([variant.Example], variant.Action + "-stale", db, false, variant.Rows);
            root = Path.Combine(parent, variant.Example);
            await Refresh(db + "_" + variant.Example, originals[variant.Example], variant.Action + "-refreshed");
            root = parent;
        }
        CheckReports(examples, "before", db, false);
        Log("Changing the shared data.");
        Fixture.Change(db, mutation);
        CheckReports(examples, "unrefreshed", db, false);
        foreach (var name in examples)
        {
            root = Path.Combine(parent, name);
            await Refresh(db + "_" + name, originals[name]);
        }
        root = parent;
        CheckReports(examples, "after", db, true);
    }

    private static void CheckReports(string[] examples, string phase, string db, bool changed, object?[][]? variant = null)
    {
        using var output = new StreamWriter(FileAt(phase + ".tsv"));
        output.WriteLine("example\ttarget\trow\tcolumn\texpected\tactual\ttype\tstatus");
        int failures = 0, count = 0;
        foreach (var name in examples)
        foreach (var request in name switch
        {
            "Revisions" => new[] { "request", "alternate" },
            "Balances" => new[] { "request", "calendar", "selection", "rollup" },
            "Terms" => new[] { "request", "growth" },
            "Transit" => new[] { "request", "features" },
            "Trace" => new[] { "request", "other" },
            "Scorecard" => new[] { "request", "edits" },
            "Codes" => new[] { "request", "diagnostic" },
            "Routing" => new[] { "request", "pairs" },
            "Festival" => new[] { "request", "trailer", "matrix", "share" },
            "Iteration" => new[] { "request", "alternate", "visits", "matrix" },
            "Shares" => new[] { "request", "alternate", "eligible", "winner", "balanced", "empty", "outside", "current" },
            "Regional" => new[] { "request", "choices", "transposed", "rankings", "stages", "subset", "ahead", "predecessor", "levels", "gaps", "hurdle",
                "capture", "filters", "implicit", "explicit", "restricted", "absent", "chosen" },
            "Standing" => new[] { "request", "competition", "cut", "slots" },
            "Organisation" => new[] { "request", "navigation", "tree", "expanded", "roots" },
            "Session" => new[] { "request", "alternate", "summary", "alternate-summary" },
            "Catalogue" => new[] { "request", "unused" },
            "Visits" or "Sampling" => new[] { "request", "members" },
            "Expansion" => new[] { "request", "proposal" },
            "Invoice" => new[] { "request", "detail", "other", "empty", "iteration" },
            _ => new[] { "request" }
        })
        foreach (var dax in new[]{true, false})
        {
            var ext = dax ? "dax" : "mdx";
            string example = request == "request" ? name : name + "-" + request;
            var standalone = name == "Concentration";
            var sql = File.ReadAllText(FileAt(standalone ? $"{request}.{ext}" : $"{name}/{request}.{ext}"));
            var labels = Labels(request == "alternate" ? name : example);
            var source = variant ?? ExpectedRows(example, changed);
            if (source.Any(r => r.Length != labels.Length))
                throw new InvalidDataException($"Reference row width does not match the columns for {example}.");
            var server = dax ? TabServer : CubeServer;
            try
            {
                var catalog = standalone ? db : db + "_" + name;
                using var connection = new AdomdConnection($"Data Source={server};Initial Catalog={catalog};Integrated Security=SSPI");
                connection.Open();
                using var command = new AdomdCommand(sql,connection) { CommandTimeout = 45 };
                int row = 0;
                void Compare(object?[] actual)
                {
                    if (row >= source.Length || actual.Length != labels.Length)
                        throw new InvalidDataException("Unexpected report shape.");
                    var expected = source[row++];
                    for (int i=0; i<labels.Length; i++)
                    {
                        var value = actual[i];
                        bool ok = expected[i] switch
                        {
                            null => value is null or DBNull,
                            DateTime day => value is DateTime actualDate && actualDate == day,
                            string text => value is string actualText && actualText == text,
                            var number => value is double or float or decimal or long or int or short &&
                                Math.Abs(Convert.ToDouble(value,CultureInfo.InvariantCulture) -
                                         Convert.ToDouble(number,CultureInfo.InvariantCulture)) <= 1e-10
                        };
                        string wanted = expected[i] == null ? "empty" : Convert.ToString(expected[i],CultureInfo.InvariantCulture)!;
                        string? found = value is null or DBNull ? "empty" : Convert.ToString(value,CultureInfo.InvariantCulture);
                        output.WriteLine($"{example}\t{ext}\t{row}\t{labels[i]}\t{wanted}\t{found}\t{value?.GetType().Name}\t{(ok?"pass":"FAIL")}");
                        if (!ok) failures++;
                        count++;
                    }
                }
                ReadRows(command, dax, labels.Length, Compare);
                if (row != source.Length) throw new InvalidDataException("Missing report row.");
                // A successfully verified empty query must leave evidence too.
                // Row zero is a shape check and does not count as a returned cell.
                if (row == 0)
                    output.WriteLine($"{example}\t{ext}\t0\trows\t{source.Length}\t{row}\tRowCount\tpass");
            }
            catch (Exception ex)
            {
                File.WriteAllText(FileAt($"{phase}-{example}-{ext}.error.txt"), ex.ToString());
                failures++;
            }
        }
        Log($"{phase} checked {count} report cells, {failures} failures.");
        if (failures != 0) throw new InvalidDataException($"Inspect {phase}.tsv and errors.");
    }

    private static void ReadRows(AdomdCommand command, bool dax, int width, Action<object?[]> accept)
    {
        if (dax)
        {
            using var reader = command.ExecuteReader();
            if (reader.FieldCount != width) throw new InvalidDataException("Unexpected report width.");
            while (reader.Read()) accept(Enumerable.Range(0, width).Select(reader.GetValue).ToArray());
            return;
        }
        var set = command.ExecuteCellSet();
        if (set.Axes.Count is not (1 or 2) || set.Axes[0].Positions.Count != width)
            throw new InvalidDataException("Unexpected cube axes.");
        if (set.Axes.Count == 1)
            accept(Enumerable.Range(0, width).Select(i => set.Cells[i].Value).ToArray());
        else
            for (int row = 0; row < set.Axes[1].Positions.Count; row++)
                accept(Enumerable.Range(0, width).Select(i => set.Cells[i, row].Value).ToArray());
    }
}
