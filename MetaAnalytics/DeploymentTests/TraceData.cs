namespace MetaAnalytics.DeploymentTests;

internal static class TraceData
{
    internal const string InitialSql = """
        CREATE TABLE dbo.Station (
            StationKey int NOT NULL CONSTRAINT PK_MetaBiBy20_Station PRIMARY KEY,
            height int NOT NULL,
            StationKey_Name AS CONVERT(nvarchar(32), StationKey),
            height_Name AS CONVERT(nvarchar(32), height)
        );
        CREATE TABLE dbo.Observations (
            id int NOT NULL PRIMARY KEY, origin int NOT NULL REFERENCES dbo.Station(StationKey),
            quantity bigint NOT NULL
        );
        INSERT dbo.Station (StationKey, height) VALUES (1,8),(2,-5),(3,7),(4,12),(5,22);
        INSERT dbo.Observations VALUES (1,1,6),(2,2,12),(3,3,18),(4,4,36),(5,5,999);
        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Station TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Observations TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Station', N'PK') IS NULL
            THROW 51001, 'Missing trace fixture key.', 1;
        INSERT dbo.Station (StationKey, height) VALUES (6,0);
        INSERT dbo.Observations VALUES (6,6,24);
        UPDATE dbo.Observations SET quantity = 30 WHERE origin = 2;
        UPDATE dbo.Observations SET quantity = 234 WHERE origin = 5;
        """;

    // The consumer requests 4,2,1,6,3 and 3,2,6,4,1. Station 6 arrives
    // on refresh. Station 5 alone stays off screen. Even-sized displays keep
    // the earlier of the two middle points. End windows only have two values.
    private const string A = "4:12,2:-5,1:8,3:7";
    private const string B = "3:7,2:-5,4:12,1:8";
    private const string C = "4:12,2:-5,1:8,6:0,3:7";
    private const string D = "3:7,2:-5,6:0,4:12,1:8";
    internal static readonly object?[][] Before =
    [
        [4,1,null,24,1,A,999],[2,2,36,18,1,A,999],[1,3,12,12,0,A,999],[3,4,6,12,1,A,999]
    ];
    internal static readonly object?[][] OtherBefore =
    [
        [3,1,null,15,1,B,999],[2,2,18,22,1,B,999],[4,3,12,18,0,B,999],[1,4,36,21,1,B,999]
    ];
    internal static readonly object?[][] After =
    [
        [4,1,null,33,1,C,234],[2,2,36,24,0,C,234],[1,3,30,20,1,C,234],[6,4,6,16,0,C,234],[3,5,24,21,1,C,234]
    ];
    internal static readonly object?[][] OtherAfter =
    [
        [3,1,null,24,1,D,234],[2,2,18,24,0,D,234],[6,3,30,30,1,D,234],[4,4,24,22,0,D,234],[1,5,36,21,1,D,234]
    ];
}
