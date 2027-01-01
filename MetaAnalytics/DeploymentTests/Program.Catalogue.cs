using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static async Task PrepareCatalogue()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Catalogue");
        await Prepare("Catalogue", """
            model Catalogue
            stored {
                domain Measure(key MeasureKey: Int32, title: Text, formula: Text, unit: Text, feed: Int32)
                domain Consumer(key ConsumerKey: Int32, isReport: Boolean)
                role measure: Measure
                role caller: Consumer
                source Links(key id: Int32, consumer: Consumer, dependency: Measure)
                    by caller = consumer, measure = dependency
                linkCount = count(Links.id)
            }
            """, new ReportBindings([new("unit","measures","unit"), new("name","measures","title"),
                new("definition","measures","formula")], [])
            {
                Members = [new("measures","Measure")],
                Texts = [new("currency","EUR")],
                InputOrders = [new("measures","feed")],
                Dependencies = new("measures","reports","dependencies","Consumer","isReport","linkCount","title",8)
            });
        root = parent;
    }
}
