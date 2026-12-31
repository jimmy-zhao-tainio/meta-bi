namespace MetaAnalytics.DeploymentTests;

internal static class ScorecardData
{
    internal const string InitialSql = """
        CREATE TABLE dbo.Depot (
            DepotKey int NOT NULL CONSTRAINT PK_MetaBiBy20_Depot PRIMARY KEY,
            receivingGoal int NOT NULL, shippingGoal int NOT NULL,
            DepotKey_Name AS CONVERT(nvarchar(32), DepotKey),
            receivingGoal_Name AS CONVERT(nvarchar(32), receivingGoal),
            shippingGoal_Name AS CONVERT(nvarchar(32), shippingGoal)
        );
        CREATE TABLE dbo.Transfer (
            id int NOT NULL PRIMARY KEY, location int NOT NULL REFERENCES dbo.Depot(DepotKey),
            arrivals bigint NOT NULL, departures bigint NOT NULL
        );
        INSERT dbo.Depot (DepotKey, receivingGoal, shippingGoal) VALUES (1,20,10),(2,40,20);
        INSERT dbo.Transfer VALUES (1,1,7,3),(2,1,13,2),(3,2,60,20);
        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Depot TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Transfer TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Depot', N'PK') IS NULL
            THROW 51001, 'Missing scorecard fixture key.', 1;
        INSERT dbo.Depot (DepotKey, receivingGoal, shippingGoal) VALUES (3,10,10);
        INSERT dbo.Transfer VALUES (4,3,5,0);
        UPDATE dbo.Transfer SET departures = 12 WHERE id = 2;
        UPDATE dbo.Depot SET receivingGoal = 80 WHERE DepotKey = 2;
        """;

    private const string Fields = "DepotKey,receivingGoal,shippingGoal";
    // Both assignments see the same original values. A depot with (20, 15)
    // becomes (15, 10), not (15, 7.5). In total half the receipts disappear.
    internal static readonly object?[][] EditsBefore =
    [
        [1,"received,shipped",1,-10,-10,0],[2,"received,shipped",1,-30,-30,0]
    ];
    internal static readonly object?[][] EditsAfter =
    [
        [1,"received,shipped",0,-10,-10,0],[2,"received,shipped",1,-30,-30,0],[3,"received,shipped",1,-2.5,-2.5,0]
    ];
    private const string Measures = "independent,received,shipped,throughput";
    private const string Definitions = "gap(measure), met(record), progress(record), signature(record)";
    // Before: two depots at 100/50 and 150/100 percent. Total activity
    // of 105 means 52.5 per depot. Both calculated measures agree outside the scenario.
    internal static readonly object?[][] Before =
    [
        [1,1,.75,3,Fields,4,2,Measures,-27.5,25,Definitions],
        [2,2,1.25,3,Fields,4,2,Measures,27.5,80,Definitions]
    ];
    // After: 100/150, 75/100, 50/0 percent. Activity averages 40 per depot.
    internal static readonly object?[][] After =
    [
        [1,2,1.25,3,Fields,4,2,Measures,-5,35,Definitions],
        [2,1,.875,3,Fields,4,2,Measures,40,80,Definitions],
        [3,0,.25,3,Fields,4,2,Measures,-35,5,Definitions]
    ];
}
