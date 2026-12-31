namespace MetaAnalytics.DeploymentTests;

internal static class TransitData
{
    // The independently deployed estimator is one-nearest-neighbour regression.
    // Neighbours at the same squared distance are averaged. The estimator has no
    // access to journey keys, observed travel times or either report's answers.
    internal const string InitialSql = """
        CREATE TABLE dbo.Journey (JourneyKey int NOT NULL PRIMARY KEY,
            JourneyKey_Name AS CONVERT(nvarchar(32),JourneyKey));
        CREATE TABLE dbo.Leg (id int NOT NULL PRIMARY KEY, trip int NOT NULL REFERENCES dbo.Journey,
            km bigint NOT NULL, minutes bigint NOT NULL);
        CREATE TABLE dbo.Estimates (trip int NOT NULL PRIMARY KEY REFERENCES dbo.Journey,
            forecast bigint NOT NULL);
        INSERT dbo.Journey VALUES (1),(2),(3),(4);
        INSERT dbo.Leg VALUES (1,1,9,15),
            (2,2,2,8),(3,2,5,10),(4,2,4,10),
            (5,3,8,14),(6,3,12,16),
            (7,4,3,12),(8,4,7,8);

        EXEC(N'CREATE SCHEMA Forecasting AUTHORIZATION dbo');
        CREATE TABLE Forecasting.Training (
            id int NOT NULL CONSTRAINT PK_MetaBiBy20_Training PRIMARY KEY,
            km int NOT NULL, stops int NOT NULL, minutes int NOT NULL
        );
        INSERT Forecasting.Training VALUES (1,10,1,14),(2,10,3,24),(3,20,2,32);
        EXEC(N'CREATE FUNCTION Forecasting.Travel(@length int,@stops int)
            RETURNS TABLE AS RETURN (
            SELECT AVG(CONVERT(decimal(18,6),minutes)) AS forecast
            FROM (
                SELECT TOP (1) WITH TIES minutes
                FROM Forecasting.Training
                ORDER BY SQUARE(km - @length) + SQUARE(stops - @stops)
            ) neighbours)');

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Journey TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Leg TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Estimates TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.Leg', N'U') IS NULL OR OBJECT_ID(N'Forecasting.PK_MetaBiBy20_Training', N'PK') IS NULL
            THROW 51001, 'Missing transit fixture.', 1;
        UPDATE Forecasting.Training SET minutes = 30 WHERE id = 2;
        """;

    internal static readonly object?[][] Features =
    [
        [1,9,1], [2,11,3], [3,20,2], [4,10,2]
    ];

    // Trips 1 and 2 sit one kilometre from training cases 1 and 2. Trip 3
    // coincides with case 3. Trip 4 is halfway between cases 1 and 2.
    // Changing only case 2 adds six minutes to one prediction and three to
    // the tied prediction. Mean signed error falls by nine quarters.
    internal static readonly object?[][] Before =
    [
        [1,15,14,1,1], [2,28,24,4,1], [3,30,32,-2,1], [4,20,19,1,1]
    ];
    internal static readonly object?[][] After =
    [
        [1,15,14,1,-1.25], [2,28,30,-2,-1.25], [3,30,32,-2,-1.25], [4,20,22,-2,-1.25]
    ];
}
