namespace MetaAnalytics.DeploymentTests;

internal static class Sequences
{
    internal const string InitialSql = """
        CREATE TABLE dbo.StopDetail (
            StopKey int NOT NULL CONSTRAINT PK_MetaBiBy20_StopDetail PRIMARY KEY,
            arrival int NOT NULL, station nvarchar(32) NOT NULL, FeedPosition int NOT NULL UNIQUE,
            StopKey_Name AS CONVERT(nvarchar(32), StopKey),
            arrival_Name AS CONVERT(nvarchar(32), arrival), station_Name AS station,
            FeedPosition_Name AS CONVERT(nvarchar(32), FeedPosition)
        );
        EXEC(N'CREATE VIEW dbo.Stops AS SELECT StopKey AS id FROM dbo.StopDetail');
        CREATE TABLE dbo.SampleDetail (
            SampleKey int NOT NULL PRIMARY KEY,
            approved bit NOT NULL, taken date NOT NULL, reported date NOT NULL,
            temperature int NOT NULL, pressure int NOT NULL, FeedPosition int NOT NULL UNIQUE,
            SampleKey_Name AS CONVERT(nvarchar(32), SampleKey),
            approved_Name AS CONVERT(nvarchar(32), approved),
            taken_Name AS CONVERT(nvarchar(10), taken, 23), reported_Name AS CONVERT(nvarchar(10), reported, 23),
            temperature_Name AS CONVERT(nvarchar(32), temperature), pressure_Name AS CONVERT(nvarchar(32), pressure),
            FeedPosition_Name AS CONVERT(nvarchar(32), FeedPosition)
        );
        EXEC(N'CREATE VIEW dbo.Samples AS SELECT SampleKey AS id FROM dbo.SampleDetail');

        INSERT dbo.StopDetail (StopKey,arrival,station,FeedPosition) VALUES
            (1,30,N'Harbor',10),(2,20,N'Park',50),(3,10,N'Harbor',40),
            (4,50,N'Harbor',20),(5,20,N'Mill',30),(6,40,N'Mill',60);
        INSERT dbo.SampleDetail (SampleKey,approved,taken,reported,temperature,pressure,FeedPosition) VALUES
            (1,0,'2026-01-05','2026-01-10',29,1024,60),
            (2,0,'2026-01-07','2026-01-08',21,1009,50),
            (3,0,'2026-01-07','2026-01-09',14,990,30),
            (4,1,'2026-01-09','2026-01-11',16,996,10),
            (5,0,'2026-01-08','2026-01-10',18,1002,40);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.StopDetail   TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Stops        TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.SampleDetail TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Samples      TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ApproveSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_StopDetail', N'PK') IS NULL
            THROW 51001, 'Missing sequences fixture key.', 1;
        UPDATE dbo.SampleDetail SET approved = 1 WHERE SampleKey IN (1,2,3);
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_StopDetail', N'PK') IS NULL
            THROW 51001, 'Missing sequences fixture key.', 1;
        UPDATE dbo.StopDetail SET FeedPosition = 25 WHERE StopKey = 2;
        INSERT dbo.StopDetail (StopKey,arrival,station,FeedPosition) VALUES
            (7,60,N'Dock',70),(8,70,N'Park',80);
        UPDATE dbo.SampleDetail SET approved = 1 WHERE SampleKey = 5;
        """;

    // Harbor, Mill, Park, Harbor, Mill, Harbor. Stops 1, 6 and 4 repeat.
    // Park moves ahead of Mill at arrival 20. Dock is new and Park repeats at 70.
    internal static readonly object?[][] VisitsBefore = [[6,3,"Mill",3]];
    internal static readonly object?[][] VisitsAfter = [[8,4,"Park",4]];
    internal static readonly object?[][] RepeatsBefore = [[1,1],[2,0],[3,0],[4,1],[5,0],[6,1]];
    internal static readonly object?[][] RepeatsAfter = [.. RepeatsBefore,[7,0],[8,1]];

    // On Jan 10 sample 4 is still unreported. Of the Jan 7 readings, sample 2
    // comes last in the feed. Approving sample 5 admits the Jan 8 reading reported on Jan 10.
    internal static readonly object?[][] NoObservation = [[null,null,null,null]];
    internal static readonly object?[][] ObservationsBefore = [[21,1009,3,2]];
    internal static readonly object?[][] ObservationsAfter = [[18,1002,2,5]];
}
