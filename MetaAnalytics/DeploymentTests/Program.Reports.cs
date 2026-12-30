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
        var body = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Annual.mas"));
        foreach (var name in AnnualExamples)
        {
            root = Path.Combine(parent, name);
            await Prepare(name, $"module {name}\n\n{body}");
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
            module Leaders
            domain Rider(key RiderId: Int32, DisplayName: Text, team: Text, age: Int32)
            role rider: Rider
            source Standings(key id: Int32, RiderId: Rider, Score: Int64) by rider = RiderId
            points = sum(Standings.Score)
            """, new ReportBindings([new("name","rider","DisplayName"), new("team","rider","team"), new("age","rider","age")], []));
        root = Path.Combine(parent, "Defending");
        await Prepare("Defending", """
            module Defending
            domain Rider(key RiderId: Int32)
            domain Season(key SeasonId: Int32)
            role rider: Rider
            role season: Season
            source Results(key id: Int32, RiderId: Rider, SeasonId: Season, Score: Int64)
                by rider = RiderId, season = SeasonId
            points = sum(Results.Score)
            """, new ReportBindings([], [new("contest","CalendarCopy")]));
        root = parent;
    }

    private static string[] Labels(string name) => name switch
    {
        "Change" => Changes,
        "Incidents" => ["together.size","overall.size","apart.size","together.total","overall.typical","share","apart.total","control","caption","fourth","eighth","adjusted"],
        "Outlook" => ["sales.middle","sales.downside","outlook.above","outlook.below","outlook.check","collapsed"],
        "Standing" => ["rider","race","bib","time","result.ahead","result.gap","result.doubled","result.size","result.typical","result.difference","result.typicalGap","result.raceGap"],
        "Comparison" => Comparisons,
        "Leaders" => ["rider", "name", "team", "age"],
        "Defending" => ["contest", "season", "performance"],
        "Airports" => ["origin", "destination", "domestic"],
        "Addresses" or "Adjusted" => ["country", "invoiced", "delivered"],
        "Unserved" => ["count(possible)", "count(served)", "count(unserved)", "potential"],
        "Buyers" => ["buyers", "sameOrder", "eitherOrder"],
        "Shares" => ["shop", "local", "market", "world", "marketShare", "globalShare"],
        "Performance" => ["shop", "performance.volume", "performance.revenue", "performance.profit", "performance.margin"],
        "Grain" => ["revenue", "perOrder", "perCustomer", "perDay"],
        "Missing" => ["sales", "reported", "complete"],
        "Totals" => ["stock", "overall", "typical"],
        "Visits" => ["visits", "stations", "secondStop", "count(revisited)"],
        "Visits-members" => ["stops", "revisited"],
        "Sampling" => ["count(survey)", "reach"],
        "Sampling-members" => ["customer", "survey"],
        "Observations" => ["temperature", "pressure", "age"],
        "Race" => ["rider", "race", "time", "podium", "ahead", "gap", "neighbours", "localPace"],
        "Comparable" => ["day", "current", "prior", "growth"],
        "Expansion" => ["year", "region", "profit", "profit[expansion]", "profit[expansion] - profit"],
        "Expansion-proposal" => ["year", "region", "price", "volume"],
        "Labels" => ["customer", "country", "name", "age", "amount", "eligible", "label"],
        "Session" => ["region", "localRevenue"],
        "Regional" => ["region", "shop", "year", "quarter", "revenue", "profit", "margin"],
        "Organisation" => ["employee", "team", "peers", "management", "payroll"],
        "CashFlows" => ["value", "count(returns)", "yield"],
        "Catalogue" => ["measure", "name", "definition", "unit", "dependencies"],
        "Catalogue-unused" => ["measure", "name"],
        "Session-summary" or "Session-alternate-summary" => ["today", "currency", "language"],
        "Invoice" => ["region", "shop", "revenue"],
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
        if (name == "Airports") return changed ? Routes.AirportsAfter : Routes.AirportsBefore;
        if (name == "Addresses") return changed ? Routes.AddressesAfter : Routes.AddressesBefore;
        if (name == "Adjusted") return changed ? Routes.AdjustedAfter : Routes.AdjustedBefore;
        if (name == "Unserved") return changed ? Routes.UnservedAfter : Routes.UnservedBefore;
        if (name == "Buyers") return changed ? Portfolio.BuyersAfter : Portfolio.BuyersBefore;
        if (name == "Shares") return changed ? Portfolio.SharesAfter : Portfolio.SharesBefore;
        if (name == "Shares-alternate") return changed ? Portfolio.AlternateAfter : Portfolio.AlternateBefore;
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
        if (name == "Organisation") return changed ? OrganisationData.After : OrganisationData.Before;
        if (name == "CashFlows") return changed ? CashFlowsData.After : CashFlowsData.Before;
        if (name == "Catalogue") return changed ? CatalogueData.After : CatalogueData.Before;
        if (name == "Incidents") return changed ? CompositionData.IncidentAfter : CompositionData.IncidentBefore;
        if (name == "Outlook") return changed ? CompositionData.OutlookAfter : CompositionData.OutlookBefore;
        if (name == "Standing") return changed ? CompositionData.StandingAfter : CompositionData.StandingBefore;
        if (name == "Catalogue-unused") return changed ? CatalogueData.UnusedAfter : CatalogueData.UnusedBefore;
        if (name == "Session-alternate") return changed ? SessionData.AlternateAfter : SessionData.AlternateBefore;
        if (name == "Session-summary") return [[new DateTime(2026,12,31),"SEK","sv-SE"]];
        if (name == "Session-alternate-summary") return [[new DateTime(2026,12,30),"EUR","fr-CA"]];
        if (name == "Expansion-proposal") return changed ? ProposalData.ProposalAfter : ProposalData.ProposalBefore;
        if (name == "Invoice") return changed ? InvoiceData.After : InvoiceData.Before;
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
            await Deploy(catalog, db);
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
            "Shares" or "Revisions" => new[] { "request", "alternate" },
            "Session" => new[] { "request", "alternate", "summary", "alternate-summary" },
            "Catalogue" => new[] { "request", "unused" },
            "Visits" or "Sampling" => new[] { "request", "members" },
            "Expansion" => new[] { "request", "proposal" },
            "Invoice" => new[] { "request", "detail", "other", "empty" },
            _ => new[] { "request" }
        })
        foreach (var dax in new[]{true, false})
        {
            var ext = dax ? "dax" : "mdx";
            string example = request == "request" ? name : name + "-" + request;
            var sql = File.ReadAllText(FileAt($"{name}/{request}.{ext}"));
            var labels = Labels(request == "alternate" ? name : example);
            var source = variant ?? ExpectedRows(example, changed);
            var server = dax ? TabServer : CubeServer;
            try
            {
                using var connection = new AdomdConnection($"Data Source={server};Initial Catalog={db}_{name};Integrated Security=SSPI");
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
                if (dax)
                {
                    using var reader = command.ExecuteReader();
                    while (reader.Read()) Compare(Enumerable.Range(0,reader.FieldCount).Select(reader.GetValue).ToArray());
                }
                else
                {
                    var set = command.ExecuteCellSet();
                    if (set.Axes.Count is not (1 or 2) || set.Axes[0].Positions.Count != labels.Length)
                        throw new InvalidDataException("Unexpected cube axes.");
                    if (set.Axes.Count == 1)
                        Compare(Enumerable.Range(0,labels.Length).Select(i => set.Cells[i].Value).ToArray());
                    else
                        for (int r = 0; r < set.Axes[1].Positions.Count; r++)
                            Compare(Enumerable.Range(0,labels.Length).Select(i => set.Cells[i,r].Value).ToArray());
                }
                if (row != source.Length) throw new InvalidDataException("Missing report row.");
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
}
