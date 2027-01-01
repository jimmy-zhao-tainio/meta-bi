using MetaAnalytics.Core;
using MetaAnalytics.Script.Analysis.Query;

namespace MetaAnalytics.NativeTests;

internal static partial class Program
{
    private static int CheckTables()
    {
        static MetaAnalyticsModel Reload(string text)
        {
            var source = MetaAnalyticsModel.CreateEmpty();
            Script.ImportCode(source, text);
            var saved = Binding.Read(Binding.Write(source, Contract.Value));
            var copy = MetaAnalyticsModel.CreateEmpty();
            Script.ImportCode(copy, Script.ExportCode(saved));
            return Binding.Read(Binding.Write(copy, Contract.Value));
        }

        var festival = Reload(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Trailers.mas")));
        var refunds = Reload("""
            model Festival
            table Refund(key RefundID: Int32, Original: Screening, Returned: Int64)
            table Screening(key ScreeningID: Int32, Feature: Movie, Trailer: Movie, Tickets: Int64)
            table Movie(key MovieID: Int32, Title: String)
            sold = sum(Screening.Tickets)
            refunded = sum(Refund.Returned)
            show sold by Screening.Feature
            show refunded by Refund.Original
            """);
        var travel = Reload("""
            model Travel
            table Airport(key AirportID: Int32)
            table Flight(key FlightID: Int32, Origin: Airport, Passengers: Int64)
            passengers = sum(Flight.Passengers)
            show passengers by Flight.Origin
            """);
        static AnalysisData Sales() => new AnalysisData()
            .Table("Movie","MovieID Title",[1,"The Last Train to Paris"],[2,"A Thief in the Orchestra"],[3,"The Midnight Premiere"])
            .Table("Screening","ScreeningID Feature Trailer Tickets",[1,1,2,80],[2,2,3,4],[3,1,3,18],[4,2,1,30]);
        var data = Sales();
        var singleTrailer = Sales().Selected("Screening.Trailer",3);
        var twoChoices = Sales().Selected("Screening.Feature",1).Selected("Screening.Trailer",3);
        var returned = Sales().Table("Refund","RefundID Original Returned",[11,1,1],[12,2,2],[13,1,4],[14,4,0]);
        var flights = new AnalysisData()
            .Table("Airport","AirportID",[1],[2])
            .Table("Flight","FlightID Origin Passengers",[1,1,10],[2,2,7],[3,1,4]);

        foreach (bool mdx in new[]{ false, true })
        {
            using var engine = new Engine(mdx);
            var target = mdx ? "MDX" : "DAX";
            void Expect(string name, AnalysisQuery query, params object?[] expected) =>
                Program.Expect(engine, $"{target} {name}", query, expected);

            object?[] byFeature = [1,98, 2,34, 3,null];
            object?[] byTrailer = [1,30, 2,80, 3,22];
            Expect("feature", AnalysisQuery.Report(festival,data), byFeature);
            Expect("trailer", AnalysisQuery.Report(festival,data,1), byTrailer);
            Expect("feature and trailer", AnalysisQuery.Report(festival,data,2),
                1,1,null, 1,2,80,   1,3,18,
                2,1,30,   2,2,null, 2,3,4,
                3,1,null, 3,2,null, 3,3,null);
            Expect("audience share", AnalysisQuery.Report(festival,data,3),
                1,1,null,   1,2,80d/98, 1,3,18d/98,
                2,1,30d/34, 2,2,null,   2,3,4d/34,
                3,1,null,   3,2,null,   3,3,null);
            // Reset the trailer selection only. The denominator still varies by feature.
            Expect("share", AnalysisQuery.Report(festival,singleTrailer,3),
                1,3,18d/98, 2,3,4d/34, 3,3,null);
            Expect("selected features", AnalysisQuery.Report(festival,data,4), byFeature);
            Expect("m for m in films", AnalysisQuery.Report(festival,data,5), byFeature);
            Expect("same(m) for m in films", AnalysisQuery.Report(festival,data,6), byFeature);
            Expect("union by feature", AnalysisQuery.Report(festival,data,7), byFeature);
            Expect("union by trailer", AnalysisQuery.Report(festival,data,8), byTrailer);
            Expect("restricted feature", AnalysisQuery.Report(festival,twoChoices,7), 1,18);
            Expect("restricted trailer", AnalysisQuery.Report(festival,twoChoices,8), 3,18);
            Expect("screening as observation", AnalysisQuery.Report(refunds,returned), 1,98, 2,34, 3,null);
            Expect("screening as catalogue", AnalysisQuery.Report(refunds,returned,1), 1,5, 2,2, 3,null, 4,0);
            Expect("passengers", AnalysisQuery.Report(travel,flights), 1,14, 2,7);
            Console.WriteLine($"{target} finite table checks passed.");
        }
        return 0;
    }
}
