namespace MetaAnalytics.DeploymentTests;

internal static class Contexts
{
    internal const string InitialSql = """
        CREATE TABLE dbo.Rider (
            RiderKey int NOT NULL CONSTRAINT PK_MetaBiBy20_Rider PRIMARY KEY,
            bib int NOT NULL UNIQUE, FeedPosition int NOT NULL UNIQUE,
            RiderKey_Name AS CONVERT(nvarchar(32), RiderKey) PERSISTED NOT NULL,
            bib_Name AS CONVERT(nvarchar(32), bib) PERSISTED NOT NULL,
            FeedPosition_Name AS CONVERT(nvarchar(32), FeedPosition) PERSISTED NOT NULL
        );
        CREATE TABLE dbo.Race (RaceKey int NOT NULL PRIMARY KEY, RaceKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Results (
            id int NOT NULL PRIMARY KEY, rider int NOT NULL REFERENCES dbo.Rider(RiderKey),
            race int NOT NULL REFERENCES dbo.Race(RaceKey), elapsed bigint NOT NULL,
            UNIQUE (rider, race)
        );
        INSERT dbo.Rider (RiderKey,bib,FeedPosition) VALUES
            (1,32,110),(2,14,230),(3,25,640),(4,8,350),(5,12,520),(6,13,460);
        INSERT dbo.Race VALUES (1,N'1'),(2,N'2');
        INSERT dbo.Results VALUES
            (1,1,1,12),(2,2,1,15),(3,3,1,11),(4,4,1,10),(5,5,1,12),(6,6,1,19),
            (7,1,2,23),(8,2,2,21),(9,3,2,28),(10,4,2,32),(11,5,2,25),(12,6,2,21);

        CREATE TABLE dbo.[Day] (
            DayKey int NOT NULL PRIMARY KEY, FiscalYear int NOT NULL, [Quarter] int NOT NULL,
            [Week] int NOT NULL, [Weekday] int NOT NULL,
            DayKey_Name AS CONVERT(nvarchar(32), DayKey) PERSISTED NOT NULL,
            FiscalYear_Name AS CONVERT(nvarchar(32), FiscalYear) PERSISTED NOT NULL,
            Quarter_Name AS CONVERT(nvarchar(32), [Quarter]) PERSISTED NOT NULL,
            Week_Name AS CONVERT(nvarchar(32), [Week]) PERSISTED NOT NULL,
            Weekday_Name AS CONVERT(nvarchar(32), [Weekday]) PERSISTED NOT NULL,
            UNIQUE (FiscalYear, [Week], [Weekday])
        );
        CREATE TABLE dbo.Sales (
            id int NOT NULL PRIMARY KEY, [day] int NOT NULL REFERENCES dbo.[Day](DayKey), amount bigint NOT NULL
        );
        INSERT dbo.[Day] (DayKey,FiscalYear,[Quarter],[Week],[Weekday]) VALUES
            (1,1,101,1,1),(2,1,101,1,2),(3,1,101,2,1),(4,1,101,2,2),
            (5,1,102,14,2),(6,1,102,14,3),
            (7,3,301,1,1),(8,3,301,2,2),(9,3,301,2,4),
            (10,3,302,14,1),(11,3,302,14,2),(12,3,302,14,3);
        INSERT dbo.Sales VALUES
            (1,1,8),(2,2,100),(3,3,200),(4,4,12),(5,5,16),(6,6,24),
            (7,7,10),(8,8,10),(9,9,5),(10,10,6),(11,11,8),(12,12,26),(13,8,5);

        CREATE TABLE dbo.[Version] (VersionKey int NOT NULL PRIMARY KEY, VersionKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Unit (UnitKey int NOT NULL PRIMARY KEY, UnitKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Actuals (
            id int NOT NULL PRIMARY KEY, unit int NOT NULL REFERENCES dbo.Unit(UnitKey), amount bigint NOT NULL
        );
        CREATE TABLE dbo.Plans (
            id int NOT NULL PRIMARY KEY, [version] int NOT NULL REFERENCES dbo.[Version](VersionKey), amount bigint NOT NULL
        );
        CREATE TABLE dbo.Rates (
            id int NOT NULL PRIMARY KEY, unit int NOT NULL REFERENCES dbo.Unit(UnitKey), rate float NOT NULL
        );
        INSERT dbo.[Version] VALUES (1,N'1'),(2,N'2'),(3,N'3');
        INSERT dbo.Unit VALUES (1,N'1');
        INSERT dbo.Actuals VALUES (1,1,102),(2,1,48);
        INSERT dbo.Plans VALUES (1,1,70),(2,1,50),(3,2,135),(4,3,999);
        INSERT dbo.Rates VALUES (1,1,1.25);

        IF USER_ID(N'NT SERVICE\MSOLAP$TABULAR') IS NULL
            CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        IF USER_ID(N'NT SERVICE\MSOLAP$MULTI') IS NULL
            CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Rider     TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Race      TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Results   TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.[Day]     TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Sales     TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.[Version] TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Unit      TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Actuals   TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Plans     TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Rates     TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Rider', N'PK') IS NULL
            THROW 51001, 'Missing contexts fixture key.', 1;
        UPDATE dbo.Results SET elapsed = 9 WHERE id = 6;
        UPDATE dbo.Results SET elapsed = 23 WHERE id = 10;
        UPDATE dbo.Rider SET FeedPosition = 100 WHERE RiderKey = 4;
        DELETE FROM dbo.Results WHERE id = 12;

        UPDATE dbo.Sales SET amount = 201 WHERE id = 3;
        UPDATE dbo.Sales SET amount = 8 WHERE id = 4;
        UPDATE dbo.Sales SET amount = 20 WHERE id = 5;
        UPDATE dbo.Sales SET amount = 12 WHERE id = 7;
        UPDATE dbo.Sales SET amount = 19 WHERE id = 12;

        UPDATE dbo.Actuals SET amount = 38 WHERE id = 2;
        UPDATE dbo.Plans SET amount = 80 WHERE id = 2;
        UPDATE dbo.Plans SET amount = 128 WHERE id = 3;
        UPDATE dbo.Plans SET amount = 165 WHERE id = 4;
        UPDATE dbo.Rates SET rate = 0.875 WHERE id = 1;
        """;

    // Rider order: 4,3,5,1,2,6 and 6,2,1,5,3,4. Bib 12 beats bib 32 for third
    // in race 1 despite rider 1's earlier feed position. Rider 5 sees 10,11,12,12,15.
    internal static readonly object?[][] RaceBefore =
    [
        [1,1,12,0,12,0,5,69d/5],    [1,2,23,1,21,2,5,118d/5],
        [2,1,15,0,12,3,4,58d/4],    [2,2,21,1,21,0,4,90d/4],
        [3,1,11,1,10,1,4,45d/4],    [3,2,28,0,25,3,4,108d/4],
        [4,1,10,1,null,null,3,11],  [4,2,32,0,28,4,3,85d/3],
        [5,1,12,1,11,1,5,12],       [5,2,25,0,23,2,5,129d/5],
        [6,1,19,0,15,4,3,46d/3],    [6,2,21,1,null,null,3,65d/3]
    ];

    // Corrected order: 6,4,3,5,1,2 and 2,4,1,5,3,6. Rider 6 has no second
    // result. The last window contains three riders but only two times, 25 and 28.
    internal static readonly object?[][] RaceAfter =
    [
        [1,1,12,0,12,0,4,50d/4],    [1,2,23,1,23,0,5,24],
        [2,1,15,0,12,3,3,13],       [2,2,21,1,null,null,3,67d/3],
        [3,1,11,1,10,1,5,54d/5],    [3,2,28,0,25,3,4,76d/3],
        [4,1,10,1,9,1,4,42d/4],     [4,2,23,1,21,2,4,23],
        [5,1,12,0,11,1,5,12],       [5,2,25,0,23,2,5,99d/4],
        [6,1,9,1,null,null,3,10],   [6,2,null,0,28,null,3,53d/2]
    ];

    // Fiscal year 1 immediately precedes year 3 in the calendar.
    // Day 8 reaches (1,1) and (2,2), so only days 1 and 4 contribute to prior.
    // Days 2 and 3 supply the crossed pairs. Day 10 starts a new quarter without a match.
    internal static readonly object?[][] ComparableBefore =
    [
        [1,8,null,null],[2,108,null,null],[3,308,null,null],[4,320,null,null],
        [5,16,null,null],[6,40,null,null],
        [7,10,8,.25],[8,25,20,.25],[9,30,20,.5],
        [10,6,null,null],[11,14,16,-.125],[12,40,40,0]
    ];
    internal static readonly object?[][] ComparableAfter =
    [
        [1,8,null,null],[2,108,null,null],[3,309,null,null],[4,317,null,null],
        [5,20,null,null],[6,44,null,null],
        [7,12,8,.5],[8,27,16,11d/16],[9,32,16,1],
        [10,6,null,null],[11,14,20,-.3],[12,33,44,-.25]
    ];

    // Actuals move from 102 + 48 to 102 + 38. The two bindings select versions
    // (1,2) and (2,3). Each uses the same actuals and the same rate for adjusted.
    internal static readonly object?[][] RevisionsBefore = [[150,120,135,30,15,187.5]];
    internal static readonly object?[][] RevisionsAfter = [[140,150,128,-10,-22,122.5]];
    internal static readonly object?[][] ReassignedBefore = [[150,135,999,15,864,187.5]];
    internal static readonly object?[][] ReassignedAfter = [[140,128,165,12,37,122.5]];
}
