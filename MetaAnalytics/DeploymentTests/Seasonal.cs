namespace MetaAnalytics.DeploymentTests;

internal static class Seasonal
{
    internal const string InitialSql = """
        CREATE TABLE dbo.Rider (
            RiderId int NOT NULL PRIMARY KEY, RiderId_Name nvarchar(32) NOT NULL,
            DisplayName nvarchar(32) NOT NULL, team nvarchar(32) NOT NULL, age int NOT NULL,
            DisplayName_Name AS DisplayName, team_Name AS team, age_Name AS CONVERT(nvarchar(32), age)
        );
        CREATE TABLE dbo.Season (SeasonId int NOT NULL PRIMARY KEY, SeasonId_Name nvarchar(32) NOT NULL);
        EXEC(N'CREATE VIEW dbo.CalendarCopy AS SELECT SeasonId, SeasonId_Name FROM dbo.Season');
        CREATE TABLE dbo.Results (
            id int NOT NULL CONSTRAINT PK_MetaBiBy20_Results PRIMARY KEY,
            RiderId int NOT NULL REFERENCES dbo.Rider(RiderId),
            SeasonId int NOT NULL REFERENCES dbo.Season(SeasonId),
            Score bigint NOT NULL
        );
        CREATE TABLE dbo.Standings (
            id int NOT NULL PRIMARY KEY, RiderId int NOT NULL REFERENCES dbo.Rider(RiderId), Score bigint NOT NULL
        );
        INSERT dbo.Rider (RiderId,RiderId_Name,DisplayName,team,age) VALUES
            (1,N'1',N'Ada',N'Blue',24),(2,N'2',N'Bo',N'Red',31),(3,N'3',N'Cy',N'Blue',29);
        INSERT dbo.Season VALUES (2024,N'2024'),(2025,N'2025');
        INSERT dbo.Results VALUES (1,1,2024,10),(2,2,2024,4),(3,1,2025,3),(4,2,2025,8);
        INSERT dbo.Standings VALUES (1,1,7),(2,1,5),(3,2,11),(4,3,12);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Rider        TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Season       TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.CalendarCopy TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Results      TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Standings    TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Results', N'PK') IS NULL
            THROW 51001, 'Missing seasonal fixture key.', 1;
        UPDATE dbo.Rider SET DisplayName = N'Ben', team = N'Green', age = 32 WHERE RiderId = 2;
        INSERT dbo.Rider (RiderId,RiderId_Name,DisplayName,team,age) VALUES (4,N'4',N'Di',N'Red',25);
        INSERT dbo.Standings VALUES (5,2,5),(6,4,16);
        INSERT dbo.Season VALUES (2027,N'2027');
        INSERT dbo.Results VALUES (5,4,2024,6),(6,4,2025,4),
            (7,1,2027,6),(8,1,2027,7),(9,2,2027,9),(10,4,2027,13);
        """;

    internal static readonly object?[][] LeadersBefore = [[1,"Ada","Blue",24], [3,"Cy","Blue",29]];
    internal static readonly object?[][] LeadersAfter = [[2,"Ben","Green",32], [4,"Di","Red",25]];

    internal static readonly object?[][] DefendingBefore =
    [
        [2024,2024,10], [2024,2025,3],
        [2025,2024,4],  [2025,2025,8]
    ];

    // Riders 1 and 4 tie in 2027. Follow their combined score across every season.
    internal static readonly object?[][] DefendingAfter =
    [
        [2024,2024,10], [2024,2025,3], [2024,2027,13],
        [2025,2024,4],  [2025,2025,8], [2025,2027,9],
        [2027,2024,16], [2027,2025,7], [2027,2027,26]
    ];
}
