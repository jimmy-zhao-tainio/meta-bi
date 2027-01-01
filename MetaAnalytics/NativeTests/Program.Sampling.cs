using D = MetaAnalytics.Script.Analysis.Query.AnalysisData;

namespace MetaAnalytics.NativeTests;

internal static partial class Program
{
    private static (string, Action) Sampling() => ("Sampling", () =>
    {
        var customers = Enumerable.Range(1, 502).Select(i => new object?[] { i, i % 2 }).ToArray();
        var data = new D().Table("customers", "id region", customers).Role("customer", "customers")
            .Table("regions", "id", [0], [1]).Role("region", "regions")
            .Link("customers", "region", "region")
            .Table("visits", "id person", [1,"a"], [2,"b"], [3,"a"], [4,"c"]).Formula("visitor", "visits.person");
        // Following just the last priority through the seed-42 swaps gives
        // position 89 among odd IDs and position 81 among even IDs.
        Check(data, ["count(survey)", "177 in survey", "162 in survey", "178 in survey", "reach"], 500,0,0,1,3);
    });
}
