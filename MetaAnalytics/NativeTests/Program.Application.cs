using MetaAnalytics.Core;
using MetaAnalytics.Script.Analysis.Query;

namespace MetaAnalytics.NativeTests;

internal static partial class Program
{
    private static int CheckApplication()
    {
        static MetaAnalyticsModel Travel(string application)
        {
            var source = MetaAnalyticsModel.CreateEmpty();
            Script.ImportCode(source, $$"""
                model Travel
                stored {
                    domain Airport(key AirportID: Int32)
                    source Flight(key id: Int32, Origin: Int32, Destination: Int32, Passengers: Int64)
                    passengers = sum(Flight.Passengers)
                }

                role airport: Airport
                input passengers: Number
                show passengers by airport
                apply airport {{application}}
                """);
            var saved = Binding.Read(Binding.Write(source, Contract.Value));
            var copy = MetaAnalyticsModel.CreateEmpty();
            Script.ImportCode(copy, Script.ExportCode(saved));
            return Binding.Read(Binding.Write(copy, Contract.Value));
        }

        static AnalysisData Flights(int first) => new AnalysisData()
            .Table("Airport","AirportID",[1],[2])
            .Table("Flight","id Origin Destination Passengers",[1,1,2,first],[2,2,1,10]);
        var origin = Travel("via Flight.Origin");
        var destination = Travel("via Flight.Destination");
        var independent = Travel("independent");
        var unknown = Travel("via Flight.Origin unknown 0");
        var equal = Flights(10);
        var changed = Flights(13);
        var unmatched = new AnalysisData().Table("Airport","AirportID",[0],[1],[2])
            .Table("Flight","id Origin Destination Passengers",[1,1,2,13],[2,2,1,10],[3,4,2,9],[4,null,1,5]);

        // The two directions agree on the first input. No host role, link or
        // measure is supplied when the observations change underneath them.
        foreach (bool mdx in new[]{ false, true })
        {
            using var engine = new Engine(mdx);
            var target = mdx ? "MDX" : "DAX";
            void Expect(string name, AnalysisQuery query, params object?[] expected) =>
                Program.Expect(engine, $"{target} {name}", query, expected);

            Expect("origin", AnalysisQuery.Report(origin,equal), 1,10,2,10);
            Expect("destination", AnalysisQuery.Report(destination,equal), 1,10,2,10);
            Expect("changed origin", AnalysisQuery.Report(origin,changed), 1,13,2,10);
            Expect("changed destination", AnalysisQuery.Report(destination,changed), 1,10,2,13);
            Expect("independent", AnalysisQuery.Report(independent,changed), 1,23,2,23);
            Expect("selection", AnalysisQuery.Report(destination,Flights(13).Selected("airport",2)), 2,13);
            Expect("coordinate", AnalysisQuery.Select(origin,Flights(13).At("airport",1),
                "passengers","passengers[airport via Flight.Destination]"), 13,10);
            Expect("unknown", AnalysisQuery.Report(unknown,unmatched), 0,14,1,13,2,10);
            Expect("original keys", AnalysisQuery.Select(unknown,unmatched,"passengers",
                "sum(passengers by selected airport)","count(selected airport)","sum(Flight.Origin)"), 37,37,3,7);

            // Only the catalogue changes. Reuse both round-tripped models
            // through resolution, full coverage and a subsequent deletion.
            void Catalogue(string stage, int[] keys, int? missing, params object?[] expected)
            {
                var rows = new AnalysisData()
                    .Table("Airport","AirportID",keys.Select(k => new object?[]{k}).ToArray())
                    .Table("Flight","id Origin Destination Passengers",[1,41,0,10],[2,42,0,7]);
                Expect(stage, AnalysisQuery.Report(unknown,rows), expected);
                Expect(stage + " totals and raw keys", AnalysisQuery.Select(unknown,rows,
                    "passengers","sum(passengers by selected airport)","min(Flight.Origin)","max(Flight.Origin)"),
                    17,17,41,42);
                if (missing == null)
                {
                    Expect(stage + " strict", AnalysisQuery.Report(origin,rows), expected);
                    return;
                }
                try { AnalysisQuery.Report(origin,rows); }
                catch (InvalidOperationException e) when (e.Message.Contains("Flight.Origin") &&
                    e.Message.Contains($"references '{missing}'")) { return; }
                throw new InvalidDataException($"{target} {stage} strict accepted missing origin {missing}.");
            }

            Catalogue("unknown only", [0], 41, 0,17);
            Catalogue("add 41", [0,41], 42, 0,7, 41,10);
            Catalogue("add 42", [0,41,42], null, 0,null, 41,10, 42,7);
            Catalogue("remove 41", [0,42], 41, 0,10, 42,7);
            Console.WriteLine($"{target} finite application checks passed.");
        }
        return 0;
    }
}
