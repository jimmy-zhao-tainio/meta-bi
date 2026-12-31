namespace MetaAnalytics.DeploymentTests;

internal static class ApplicationData
{
    internal const string InitialSql = """
        CREATE TABLE dbo.Airport (AirportID int NOT NULL PRIMARY KEY, AirportID_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Flight (
            id int NOT NULL CONSTRAINT PK_MetaBiBy20_Flight PRIMARY KEY,
            Origin int NOT NULL REFERENCES dbo.Airport(AirportID),
            Destination int NOT NULL REFERENCES dbo.Airport(AirportID),
            PassengerCount bigint NOT NULL
        );
        INSERT dbo.Airport VALUES (1,N'A'),(2,N'B');
        INSERT dbo.Flight VALUES (1,1,2,10),(2,2,1,10);

        """ + "\n" + Grants;

    private const string Grants = """
        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Airport TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Flight TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    private const string PolicyTables = """
        CREATE TABLE dbo.Airport (AirportID int NOT NULL PRIMARY KEY, AirportID_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Flight (
            id int NOT NULL CONSTRAINT PK_MetaBiBy20_Flight PRIMARY KEY,
            Origin int NOT NULL, Destination int NOT NULL, PassengerCount bigint NOT NULL
        );
        """ + "\n" + Grants + "\n";

    internal const string PolicySql = PolicyTables + """
        INSERT dbo.Airport VALUES (0,N'Unknown'),(1,N'A'),(2,N'B');
        INSERT dbo.Flight VALUES (1,1,2,10),(2,2,1,10),(3,0,2,5),(4,1,2,3);
        """;

    internal const string ArrivalsSql = PolicyTables + """
        INSERT dbo.Airport VALUES (0,N'Unknown');
        INSERT dbo.Flight VALUES (1,41,0,10),(2,42,0,7);
        """;

    internal const string OrphanSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Flight', N'PK') IS NULL
            THROW 51001, 'Missing applications fixture key.', 1;
        UPDATE dbo.Flight SET Origin = 42 WHERE id = 1;
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Flight', N'PK') IS NULL
            THROW 51001, 'Missing applications fixture key.', 1;
        UPDATE dbo.Flight SET PassengerCount = 13 WHERE id = 1;
        """;

    // Both routes initially carry ten passengers. Only A-to-B gains three.
    internal static object?[][] Expected(string name, bool changed) => name switch
    {
        "Origin" => changed ? [[1,13],[2,10]] : [[1,10],[2,10]],
        "Destination" => changed ? [[1,10],[2,13]] : [[1,10],[2,10]],
        "Independent" => changed ? [[1,23],[2,23]] : [[1,20],[2,20]],
        "Strict" => [[0,5],[1,13],[2,10]],
        "Fallback" => changed ? [[0,15],[1,3],[2,10]] : [[0,5],[1,13],[2,10]],
        _ => throw new ArgumentOutOfRangeException(nameof(name))
    };
}
