using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static async Task PrepareIteration()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Iteration");
        var bindings = new ReportBindings([], [new("baseline", "BaselineDays")]);
        await Prepare("Iteration", """
            model Iteration
            stored {
                domain Day(key DayKey: Int32)
                role day: Day
                source Observations(key id: Int32, recorded: Day, amount: Int64) by day = recorded
                units = sum(Observations.amount)
            }
            """, bindings, alternate: bindings with
        {
            RoleSelections = [new("day", [2]), new("baseline", [1])]
        });
        root = parent;
    }
}
