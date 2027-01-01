using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static readonly string[] SequenceExamples = ["Visits", "Observations"];

    private static async Task PrepareSequences()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Visits");
        await Prepare("Visits", """
            model Visits
            stored {
                domain StopDetail(key StopKey: Int32, arrival: Int32, station: Text, FeedPosition: Int32)
                role stopRow: StopDetail
                source Stops(key id: StopDetail) by stopRow = id
            }
            """, new ReportBindings([new("arrival","stops","arrival"), new("station","stops","station")], [])
            {
                Facts = [new("stops","Stops")],
                Members = [new("stops","StopDetail")],
                InputOrders = [new("stops","FeedPosition")]
            }, summary: [new("visits"), new("stations"), new("secondStop"), new("revisited", Count: true)],
            members: new("stops", ["revisited"]));

        root = Path.Combine(parent, "Observations");
        await Prepare("Observations", """
            model Observations
            stored {
                domain SampleDetail(key SampleKey: Int32, approved: Boolean, taken: Date, reported: Date,
                    temperature: Int32, pressure: Int32, FeedPosition: Int32)
                role sampleRow: SampleDetail
                source Samples(key id: SampleDetail) by sampleRow = id
            }
            """, new ReportBindings([], [])
            {
                Facts = [new("samples","Samples")],
                Members = [new("samples","SampleDetail")],
                InputOrders = [new("samples","FeedPosition")],
                Dates = [new("asOf", new DateOnly(2026,1,10))]
            }, summary: [new("temperature"), new("pressure"), new("age"), new("readingKey")],
            additionalReports: "readingKey = latest.SampleKey");
        root = parent;
    }
}
