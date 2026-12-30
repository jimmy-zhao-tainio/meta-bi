namespace MetaAnalytics.DeploymentTests;

internal static class RegionalData
{
    internal const string InitialSql = """
        CREATE TABLE dbo.Region (RegionKey int NOT NULL PRIMARY KEY, RegionKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Shop (
            ShopKey int NOT NULL PRIMARY KEY, ShopKey_Name nvarchar(32) NOT NULL,
            feed int NOT NULL UNIQUE, feed_Name AS CONVERT(nvarchar(32), feed)
        );
        CREATE TABLE dbo.[Year] (YearKey int NOT NULL PRIMARY KEY, YearKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.[Quarter] (QuarterKey int NOT NULL PRIMARY KEY, QuarterKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Sales (
            id int NOT NULL CONSTRAINT PK_MetaBiBy20_Regional PRIMARY KEY,
            region int NOT NULL REFERENCES dbo.Region(RegionKey),
            shop int NOT NULL REFERENCES dbo.Shop(ShopKey),
            yr int NOT NULL REFERENCES dbo.[Year](YearKey),
            qtr int NOT NULL REFERENCES dbo.[Quarter](QuarterKey),
            turnover bigint NOT NULL, earnings bigint NOT NULL
        );

        INSERT dbo.Region VALUES (1,N'1'),(2,N'2');
        INSERT dbo.Shop (ShopKey,ShopKey_Name,feed) VALUES (1,N'1',30),(2,N'2',10),(3,N'3',20);
        INSERT dbo.[Year] VALUES (2019,N'2019'),(2020,N'2020'),(2025,N'2025'),(2026,N'2026');
        INSERT dbo.[Quarter] VALUES (1,N'1'),(2,N'2');
        INSERT dbo.Sales (id,region,shop,yr,qtr,turnover,earnings) VALUES
            (1,1,1,2020,1,20,3),(2,1,2,2020,1,50,5),(3,1,3,2020,1,80,-8),(4,1,1,2020,1,30,7),
            (5,1,2,2020,2,30,-3),(6,1,3,2020,2,10,-2),
            (7,1,1,2025,1,20,4),(8,1,2,2025,1,50,5),(9,1,3,2025,1,10,-1),
            (10,2,1,2020,1,60,9),(11,2,2,2020,1,20,3),(12,2,3,2020,1,40,8),
            (13,2,1,2025,1,20,8),(14,2,2,2025,1,30,0),
            (15,1,1,2019,1,1000,500),(16,2,3,2026,2,800,100);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Region    TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Shop      TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.[Year]    TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.[Quarter] TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Sales     TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Regional', N'PK') IS NULL
            THROW 51001, 'Missing regional fixture key.', 1;
        UPDATE dbo.Sales SET turnover = 50, earnings = 15 WHERE id = 3;
        UPDATE dbo.Sales SET turnover = 35, earnings = -3 WHERE id = 10;
        INSERT dbo.Sales (id,region,shop,yr,qtr,turnover,earnings) VALUES
            (17,2,2,2020,2,15,5),(18,1,1,2025,1,50,1),
            (19,2,1,2025,2,12,2),(20,2,3,2025,2,12,4);
        """;

    // In region 1, shops 2 and 1 tie at 50 in 2020 Q1. Shop 3 loses 8 on 80,
    // so the subtotal earns 5 + 10 - 8 on 180. Both shops in Q2 lose money.
    // The zero-margin 30 in region 2 contributes to the 2025 Q1 total.
    internal static readonly object?[][] Before =
    [
        [1,2,2020,1,50,5,.1],[1,1,2020,1,50,10,.2],
        [1,2,2025,1,50,5,.1],[1,1,2025,1,20,4,.2],
        [1,null,2020,1,180,7,7d/180],
        [1,null,2020,2,40,-5,-.125],
        [1,null,2025,1,80,8,.1],
        [1,null,2025,2,null,null,null],

        [2,1,2020,1,60,9,.15],[2,3,2020,1,40,8,.2],[2,2,2020,1,20,3,.15],
        [2,1,2025,1,20,8,.4],
        [2,null,2020,1,120,20,1d/6],
        [2,null,2020,2,null,null,null],
        [2,null,2025,1,50,8,.16],
        [2,null,2025,2,null,null,null],

        [null,null,2020,1,300,27,.09],
        [null,null,2020,2,40,-5,-.125],
        [null,null,2025,1,130,16,16d/130],
        [null,null,2025,2,null,null,null]
    ];

    // All three shops now tie in region 1 in 2020 Q1. Feed order is 2,3,1.
    // Region 2's new Q2 profit offsets region 1's loss exactly. The new 2025 Q2
    // sales leave region 1 empty while region 2 and the grand total have a margin.
    internal static readonly object?[][] After =
    [
        [1,2,2020,1,50,5,.1],[1,3,2020,1,50,15,.3],[1,1,2020,1,50,10,.2],
        [1,1,2025,1,70,5,5d/70],[1,2,2025,1,50,5,.1],
        [1,null,2020,1,150,30,.2],
        [1,null,2020,2,40,-5,-.125],
        [1,null,2025,1,130,9,9d/130],
        [1,null,2025,2,null,null,null],

        [2,3,2020,1,40,8,.2],[2,2,2020,1,20,3,.15],
        [2,2,2020,2,15,5,1d/3],
        [2,1,2025,1,20,8,.4],
        [2,3,2025,2,12,4,1d/3],[2,1,2025,2,12,2,1d/6],
        [2,null,2020,1,95,8,8d/95],
        [2,null,2020,2,15,5,1d/3],
        [2,null,2025,1,50,8,.16],
        [2,null,2025,2,24,6,.25],

        [null,null,2020,1,245,38,38d/245],
        [null,null,2020,2,55,0,0],
        [null,null,2025,1,180,17,17d/180],
        [null,null,2025,2,24,6,.25]
    ];
}
