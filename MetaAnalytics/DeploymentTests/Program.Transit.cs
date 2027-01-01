using System.Data;
using System.Globalization;
using Meta.Integration;
using MetaAnalytics.Script;
using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.Data.SqlClient;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static ReportBindings TransitBindings() => new([], [])
    {
        Predictors = [new("timetable", "journey", "minutesEstimate", ["length","stops"])]
    };

    private static async Task PrepareTransit()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Transit");
        await Prepare("Transit", """
            model Transit
            stored {
                domain Journey(key JourneyKey: Int32)
                role journey: Journey
                source Leg(key id: Int32, trip: Journey, km: Int64, minutes: Int64) by journey = trip
                source Estimates(key trip: Journey, forecast: Int64) by journey = trip
                distance = sum(Leg.km)
                calls = count(Leg.id)
                elapsed = sum(Leg.minutes)
                minutesEstimate = sum(Estimates.forecast)
            }
            """, TransitBindings());
        root = parent;
    }

    private static async Task RunTransit()
    {
        var parent = root;
        var folder = FileAt("Transit");
        var source = await TypedWorkspaceModelMapper.LoadStateAsync(Path.Combine(folder, "Analytics"));
        var features = AnalysisConversion.Project(source, TransitBindings()).Reports.Single(r => r.Prediction != null);
        var target = features.Prediction!;
        if (target is not { Input: "timetable", Table: "Estimates", KeyColumn: "trip", ValueColumn: "forecast" }
            || !target.Features.SequenceEqual(new[] { "length", "stops" }))
            throw new InvalidDataException("Unexpected predictor interface.");

        var db = CreateFixture(TransitData.InitialSql, TransitData.ChangeSql);
        var catalog = db + "_Transit";
        root = folder;
        await Deploy(catalog, db);
        var original = Snapshot(catalog, "deployed");
        root = parent;
        var first = ScoreAndLoad("before");
        root = folder;
        await Refresh(catalog, original, "before");
        root = parent;
        CheckReports(["Transit"], "before", db, false);

        Fixture.Change(db, TransitData.ChangeSql);
        var second = ScoreAndLoad("after");
        if (!first.SequenceEqual(second)) throw new InvalidDataException("Feature rows changed during retraining.");
        CheckReports(["Transit"], "unrefreshed", db, false);
        root = folder;
        await Refresh(catalog, original);
        root = parent;
        CheckReports(["Transit"], "after", db, true);

        string[] ScoreAndLoad(string phase)
        {
            using var sql = Fixture.OpenFixture(db);
            using var tx = sql.BeginTransaction(IsolationLevel.Serializable);
            var (daxRows, dax) = Submit(true);
            var (mdxRows, mdx) = Submit(false);
            if (!daxRows.SequenceEqual(mdxRows) || !dax.SequenceEqual(mdx))
                throw new InvalidDataException("The independent requests or scores disagree.");
            // Publish one shared snapshot only after both complete batches agree.
            using var load = new SqlCommand("DELETE FROM dbo.Estimates", sql, tx);
            load.ExecuteNonQuery();
            load.CommandText = "INSERT dbo.Estimates (trip,forecast) VALUES (@trip,@minutes)";
            load.Parameters.Add("@trip", SqlDbType.Int);
            load.Parameters.Add("@minutes", SqlDbType.BigInt);
            foreach (var estimate in dax)
            {
                load.Parameters["@trip"].Value = checked((int)estimate.Key);
                load.Parameters["@minutes"].Value = Whole(estimate.Value);
                load.ExecuteNonQuery();
            }
            tx.Commit();
            return daxRows;

            (string[], IReadOnlyList<PredictedValue>) Submit(bool tabular)
            {
                var ext = tabular ? "dax" : "mdx";
                var server = tabular ? TabServer : CubeServer;
                using var connection = new AdomdConnection($"Data Source={server};Initial Catalog={catalog};Integrated Security=SSPI");
                connection.Open();
                using var query = new AdomdCommand(File.ReadAllText(Path.Combine(folder, $"features.{ext}")), connection);
                List<FeatureRow> observations = [];
                ReadRows(query, tabular, target.Features.Count + 1, row =>
                    observations.Add(new(Whole(row[0]), row.Skip(1).Select(v => (decimal)Whole(v)).ToArray())));
                var submitted = observations.Select(r => string.Join("\t", r.Values.Prepend(r.Key)
                    .Select(x => x.ToString(CultureInfo.InvariantCulture)))).ToArray();
                var scores = target.Score(observations, Predict);
                File.WriteAllLines(FileAt($"{phase}-{ext}-inputs.tsv"), submitted);
                File.WriteAllLines(FileAt($"{phase}-{ext}-scores.tsv"),
                    scores.Select(x => FormattableString.Invariant($"{x.Key}\t{x.Value}")));
                return (submitted, scores);
            }

            IEnumerable<PredictedValue> Predict(IReadOnlyList<FeatureRow> batch)
            {
                using var request = new SqlCommand(
                    "SELECT forecast FROM Forecasting.Travel(@length,@stops)", sql, tx);
                request.Parameters.Add("@length", SqlDbType.Int);
                request.Parameters.Add("@stops", SqlDbType.Int);
                foreach (var item in batch.Reverse())
                {
                    request.Parameters["@length"].Value = Whole(item.Values[0]);
                    request.Parameters["@stops"].Value = Whole(item.Values[1]);
                    yield return new(item.Key, Whole(request.ExecuteScalar()));
                }
            }
        }

        static int Whole(object? value)
        {
            if (value is not (int or long or decimal or double))
                throw new InvalidDataException("This predictor requires complete numeric inputs and outputs.");
            var n = Convert.ToDecimal(value, CultureInfo.InvariantCulture);
            if (n != decimal.Truncate(n)) throw new InvalidDataException("Unexpected fractional value.");
            return checked((int)n);
        }
    }
}
