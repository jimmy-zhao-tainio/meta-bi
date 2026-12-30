namespace MetaAnalytics.DeploymentTests;

internal static class StatisticsData
{
    internal const string InitialSql = """
        CREATE TABLE dbo.[Day] (
            DayKey int NOT NULL CONSTRAINT PK_MetaBiBy20_Day PRIMARY KEY,
            DayKey_Name nvarchar(32) NOT NULL
        );
        CREATE TABLE dbo.Climate (
            id int NOT NULL PRIMARY KEY, [day] int NOT NULL REFERENCES dbo.[Day](DayKey), degrees bigint NOT NULL
        );
        CREATE TABLE dbo.Consumption (
            id int NOT NULL PRIMARY KEY, [day] int NOT NULL REFERENCES dbo.[Day](DayKey), quantity bigint NOT NULL
        );
        INSERT dbo.[Day] VALUES (1,N'1'),(2,N'2'),(3,N'3'),(4,N'4'),(5,N'5'),(6,N'6');
        INSERT dbo.Climate VALUES (1,1,10),(2,2,10),(3,3,10),(4,4,10),(5,5,42);
        INSERT dbo.Consumption VALUES (1,1,0),(2,2,5),(3,3,7),(4,4,12),(5,6,205);

        CREATE TABLE dbo.Shipment (ShipmentKey int NOT NULL PRIMARY KEY, ShipmentKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Shipping (
            id int NOT NULL PRIMARY KEY, shipment int NOT NULL REFERENCES dbo.Shipment(ShipmentKey), elapsed bigint NOT NULL
        );
        CREATE TABLE dbo.Limits (
            id int NOT NULL PRIMARY KEY, shipment int NOT NULL REFERENCES dbo.Shipment(ShipmentKey), duration bigint NOT NULL
        );
        INSERT dbo.Shipment VALUES (1,N'1'),(2,N'2'),(3,N'3'),(4,N'4'),(5,N'5');
        INSERT dbo.Shipping VALUES (1,1,4),(2,2,2),(3,4,6);
        INSERT dbo.Limits VALUES (1,5,6);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.[Day]       TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Climate     TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Consumption TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Shipment    TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Shipping    TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Limits      TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string VaryPredictorSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Day', N'PK') IS NULL
            THROW 51001, 'Missing statistics fixture key.', 1;
        UPDATE dbo.Climate SET degrees = 0 WHERE [day] = 1;
        UPDATE dbo.Climate SET degrees = 20 WHERE [day] = 3;
        UPDATE dbo.Climate SET degrees = 30 WHERE [day] = 4;
        UPDATE dbo.Consumption SET quantity = 10 WHERE [day] IN (1,2,3,4);
        """;

    internal const string VaryResponseSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Day', N'PK') IS NULL
            THROW 51001, 'Missing statistics fixture key.', 1;
        UPDATE dbo.Consumption SET quantity = 0 WHERE [day] = 1;
        UPDATE dbo.Consumption SET quantity = 5 WHERE [day] = 2;
        UPDATE dbo.Consumption SET quantity = 7 WHERE [day] = 3;
        UPDATE dbo.Consumption SET quantity = 12 WHERE [day] = 4;
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Day', N'PK') IS NULL
            THROW 51001, 'Missing statistics fixture key.', 1;
        UPDATE dbo.Climate SET degrees = 40 WHERE [day] = 5;
        UPDATE dbo.Consumption SET quantity = 16 WHERE [day] = 1;
        UPDATE dbo.Consumption SET quantity = 14 WHERE [day] = 2;
        UPDATE dbo.Consumption SET quantity = 10 WHERE [day] = 3;
        UPDATE dbo.Consumption SET quantity = 5 WHERE [day] = 4;
        INSERT dbo.Consumption VALUES (6,5,0);

        UPDATE dbo.Shipping SET elapsed = 14 WHERE shipment = 1;
        UPDATE dbo.Shipping SET elapsed = 6 WHERE shipment = 2;
        INSERT dbo.Shipping VALUES (4,3,18);
        UPDATE dbo.Limits SET duration = 5 WHERE id = 1;
        """;

    // Day 5 has no consumption and day 6 has no temperature. On the four complete
    // days the temperature is constant, so there is no unique fitted line.
    internal static readonly object?[][] FlatPredictor =
    [
        [1,null,null,null,null],[2,null,null,null,null],[3,null,null,null,null],
        [4,null,null,null,null],[5,null,null,null,null],[6,null,null,null,null]
    ];

    // Once temperature varies, constant consumption gives a horizontal line at 10.
    // The response variance is zero, so R² remains undefined.
    internal static readonly object?[][] FlatResponse =
    [
        [1,0,null,10,0],[2,0,null,10,0],[3,0,null,10,0],
        [4,0,null,10,0],[5,0,null,10,null],[6,0,null,10,null]
    ];

    // The pair (0,0) counts. About (15,6), centred sums xx,xy,yy are 500,190,74.
    // The line is 0.3 + 0.38x and predicts 9.8 at 25.
    internal static readonly object?[][] RegressionBefore =
    [
        [1,.38,361d/370,9.8,-.3],[2,.38,361d/370,9.8,.9],[3,.38,361d/370,9.8,-.9],
        [4,.38,361d/370,9.8,.3],[5,.38,361d/370,9.8,null],[6,.38,361d/370,9.8,null]
    ];

    // Day 5 adds (40,0). About (20,9), centred sums are 1000,-410,172.
    // The line is 17.2 - 0.41x and predicts 6.95 at 25.
    internal static readonly object?[][] RegressionAfter =
    [
        [1,-.41,1681d/1720,6.95,-1.2],[2,-.41,1681d/1720,6.95,.9],[3,-.41,1681d/1720,6.95,1],
        [4,-.41,1681d/1720,6.95,.1],[5,-.41,1681d/1720,6.95,-.8],[6,-.41,1681d/1720,6.95,null]
    ];

    // Times 2,4,6 give a mean of 4 and a standard error of 2/sqrt(3).
    // Times 6,6,14,18 give a mean of 11 and a standard error of 3.
    // Bounds use z(.975) = 1.959963984540054. Promises 6 and 5 give z = 1 and -1.
    internal static readonly object?[][] UncertaintyBefore =
        [[4,5.8,2,1.7368285318476566,6.263171468152343,.15865525393145705]];
    internal static readonly object?[][] UncertaintyAfter =
        [[10,17.4,6,5.120108046379838,16.879891953620163,.8413447460685429]];
}
