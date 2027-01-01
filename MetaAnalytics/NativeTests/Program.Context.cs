using MetaAnalytics.Script.Analysis.Query;
using D = MetaAnalytics.Script.Analysis.Query.AnalysisData;

namespace MetaAnalytics.NativeTests;

internal static partial class Program
{
    // Staff 20 manages 50 directly and 60 through 50. Neither the manager's
    // own pay nor that of a sibling contributes to the team's payroll.
    private static (string, Action) Organisation() => ("Organisation", () =>
    {
        D Staff(int? parent) => new D()
            .Table("staff", "id manager", [60,50], [10,parent], [50,20], [20,10], [30,10])
            .Role("employee","staff").At("employee",20);
        foreach (var (parent, error) in new[] { (60,"Circular hierarchy"), (99,"Unknown parent") })
        {
            try { AnalysisQuery.Select(Model(), Staff(parent), "count(team)"); }
            catch (InvalidOperationException ex) when (ex.Message.StartsWith(error, StringComparison.Ordinal)) { continue; }
            throw new InvalidOperationException($"Expected '{error}' before execution.");
        }
        Check(Staff(null)
            .Link("pay","employee","employee")
            .Table("pay","id employee salary", [1,20,90], [2,50,45], [3,60,30], [4,30,80]).Sum("salary","pay"),
            ["count(team)","30 in peers","20 in peers","10 in management","payroll"], 2,1,0,1,75);
    });

    // The earlier year contains an extra weekday. Its revenue must not enter
    // the comparison merely because it lies between the two matching days.
    private static (string, Action) Comparable() => ("Comparable", () => Check(new D()
        .Table("dates","id Year Quarter week weekday",
            [1,2024,202401,1,1], [2,2024,202401,1,2], [3,2024,202401,1,3],
            [7,2025,202501,1,1], [8,2025,202501,1,3], [9,2025,202501,1,4])
        .Role("day","dates").Calendar("fiscal","day").At("day",8)
        .Property("week","day").Property("weekday","day")
        .Table("sales","id day revenue", [1,1,8], [2,2,100], [3,3,12], [4,7,10], [5,8,15], [6,9,90])
        .Link("sales","day","day")
        .Sum("revenue","sales"), ["current","prior","growth"], 25,20,0.25));

    private static (string, Action) Labels() => ("Labels", () =>
    {
        D AtDate(DateOnly date) => new D()
            .Table("people","id surname born", [1,"  de  Leon  ",new DateOnly(2008,2,29)])
            .Role("customer","people").At("customer",1).Constant("today",date)
            .Table("countries","code", ["SE"], ["NO"]).Role("country","countries").At("country","SE")
            .Table("permitted","code", ["SE"]).Constant("suspended",false)
            .Constant("quantity",3).Constant("price",4.125);
        Check(AtDate(new DateOnly(2026,2,28)), ["age","eligible"], 17,0);
        Check(AtDate(new DateOnly(2026,3,1)), ["age","amount","eligible","label"], 18,12.38,1,"DE  LEON (18)");
    });

    private static (string, Action) Session() => ("Session", () =>
    {
        // The observed instant crosses midnight at the supplied offset in minutes.
        var data = new D().Constant("session.now","2026-12-30T23:15:00Z").Constant("session.timezone",60)
            .Constant("session.culture","sv-SE").Constant("session.user.currency","SEK")
            .Members("session.user.regions","Region","W","E")
            .Table("dates","id", [11], [12]).Role("day","dates").At("day",12)
            .Table("regions","code", ["E"], ["N"], ["W"]).Role("region","regions")
            .Table("sales","id day region revenue", [1,12,"E",7], [2,12,"N",80], [3,12,"W",4], [4,11,"E",20])
            .Link("sales","day","day").Link("sales","region","region").Link("rates","day","day")
            .Sum("revenue","sales")
            .Table("rates","id day currency rate", [1,11,"SEK",10], [2,12,"EUR",1], [3,12,"SEK",11]);
        Check(data, ["today","currency","language"], new DateOnly(2026,12,31).DayNumber,"SEK","sv-SE");
        Report(data, ["E",77, "W",44]);
    });
}
