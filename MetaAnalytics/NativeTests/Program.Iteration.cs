using MetaAnalytics.Core;
using MetaAnalytics.Script.Analysis.Query;

namespace MetaAnalytics.NativeTests;

internal static partial class Program
{
    // Same authored report as the deployed fixture, using the finite input path.
    // Compare each cell with independent literals, including both axis keys.
    private static int CheckIteration()
    {
        var source = MetaAnalyticsModel.CreateEmpty();
        Script.ImportFile(source, Path.Combine(AppContext.BaseDirectory, "Iteration.mas"));
        var model = Binding.Read(Binding.Write(source, Contract.Value));
        static AnalysisData Days() => new AnalysisData().Table("days","id",[1],[2])
            .Role("day","days").Independent("baseline","days")
            .Link("observations","day","day")
            .Table("observations","id day amount",[11,1,2],[12,2,7]).Sum("units","observations","amount");
        var all = Days();
        var restricted = Days().Selected("day",2).Selected("baseline",1);
        foreach (bool mdx in new[]{ false, true })
        {
            using var engine = new Engine(mdx);
            var target = mdx ? "MDX" : "DAX";
            void Expect(string name, AnalysisQuery query, params object?[] expected) =>
                Program.Expect(engine, $"{target} {name}", query, expected);

            Expect("restriction", AnalysisQuery.Report(model, restricted), 2,2,7,7,9,2,7,7,9,7,9);
            Expect("visits", AnalysisQuery.Report(model, all, 1), 1,4,9,9,4,4,4, 2,14,9,9,14,14,14);
            Expect("matrix", AnalysisQuery.Report(model, all, 2),
                1,1,2,0,4, 1,2,7,5,4, 2,1,2,-5,14, 2,2,7,0,14);
            var unknown = new AnalysisData().Table("days","id",[0],[1],[2]).Role("day","days")
                .Table("observations","id recorded amount",[11,1,2],[12,2,7],[13,4,10],[14,null,5])
                .Link("observations","day","recorded",unknownMember: 0).Sum("units","observations","amount");
            Expect("unknown member", AnalysisQuery.Select(model,unknown,"units","sum(units by selected day)",
                "count(a)", "units[day: 0]", "sum(observations.recorded)"), 24,24,3,15,7);
            Console.WriteLine($"{target} finite iteration checks passed.");
        }
        return 0;
    }
}
