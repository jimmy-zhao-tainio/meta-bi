using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static readonly string[] ContextExamples = ["Race", "Revisions", "Comparable"];

    private static async Task PrepareContexts()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Race");
        await Prepare("Race", """
            model Race
            stored {
                domain Rider(key RiderKey: Int32, bib: Int32, FeedPosition: Int32)
                domain Race(key RaceKey: Int32)
                role rider: Rider
                role race: Race
                source Results(key id: Int32, rider: Rider, race: Race, elapsed: Int64)
                    by rider = rider, race = race
                time = sum(Results.elapsed)
            }
            """, new ReportBindings([new("bib","rider","bib")], [])
            {
                InputOrders = [new("rider","FeedPosition")]
            }, members: new("rider", ["time","podium","ahead","gap","neighbours","localPace"], "race")
            {
                Counts = ["neighbours"]
            });

        root = Path.Combine(parent, "Revisions");
        var versions = new ReportBindings([], [])
        {
            ModelMeasures = [new("Finance","revenue","revenue"), new("Planning","revenue","planned")],
            Keys = [new("approved","version",1), new("latest","version",2)]
        };
        await Prepare("Revisions", """
            model Revisions
            stored {
                domain Unit(key UnitKey: Int32)
                domain Version(key VersionKey: Int32)
                role business: Unit
                role version: Version
                source Actuals(key id: Int32, unit: Unit, amount: Int64) by business = unit
                source Plans(key id: Int32, version: Version, amount: Int64) by version = version
                source Rates(key id: Int32, unit: Unit, rate: Double) by business = unit
                revenue = sum(Actuals.amount)
                planned = sum(Plans.amount)
                exchangeRate = sum(Rates.rate)
            }
            """, versions, summary: [new("actual"),new("budget"),new("forecast"),new("variance"),new("revision"),new("adjusted")],
            alternate: versions with { Keys = [new("approved","version",2), new("latest","version",3)] });

        root = Path.Combine(parent, "Comparable");
        await Prepare("Comparable", """
            model Comparable
            stored {
                domain Day(key DayKey: Int32, FiscalYear: Int32, Quarter: Int32, Week: Int32, Weekday: Int32)
                role day: Day
                source Sales(key id: Int32, day: Day, amount: Int64) by day = day
                revenue = sum(Sales.amount)
            }
            """, new ReportBindings([new("week","day","Week"),new("weekday","day","Weekday")], [])
            {
                CalendarLevels = [new("fiscal","Year","day","FiscalYear"),new("fiscal","Quarter","day","Quarter")]
            }, members: new("day", ["current","prior","growth"]));
        root = parent;
    }
}
