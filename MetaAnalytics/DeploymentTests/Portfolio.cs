namespace MetaAnalytics.DeploymentTests;

internal static class Portfolio
{
    internal const string InitialSql = """
        CREATE TABLE dbo.Buyer (BuyerKey int NOT NULL PRIMARY KEY, BuyerKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Orders (
            id int NOT NULL PRIMARY KEY, buyer int NOT NULL REFERENCES dbo.Buyer(BuyerKey),
            delivered date NOT NULL, promised date NOT NULL, damage int NOT NULL
        );
        EXEC(N'CREATE VIEW dbo.OrderDetail AS
            SELECT id AS OrderKey, CONVERT(nvarchar(32), id) AS OrderKey_Name,
                   delivered, CONVERT(nvarchar(10), delivered, 23) AS delivered_Name,
                   promised, CONVERT(nvarchar(10), promised, 23) AS promised_Name,
                   damage, CONVERT(nvarchar(32), damage) AS damage_Name
            FROM dbo.Orders');

        CREATE TABLE dbo.Shop (
            ShopKey int NOT NULL PRIMARY KEY, ShopKey_Name nvarchar(32) NOT NULL,
            FeedPosition int NOT NULL UNIQUE, FeedPosition_Name AS CONVERT(nvarchar(32), FeedPosition)
        );
        CREATE TABLE dbo.Lines (
            id int NOT NULL CONSTRAINT PK_MetaBiBy20_Lines PRIMARY KEY,
            shop int NOT NULL REFERENCES dbo.Shop(ShopKey),
            quantity bigint NOT NULL, amount bigint NOT NULL, lineCost bigint NOT NULL
        );

        INSERT dbo.Buyer VALUES (1,N'1'),(2,N'2'),(3,N'3'),(4,N'4'),(5,N'5'),(6,N'6');
        INSERT dbo.Orders VALUES
            (1,1,'2025-01-06','2025-01-05',0),(2,1,'2025-01-04','2025-01-05',1),
            (3,2,'2025-02-01','2025-01-31',2),(4,2,'2025-02-01','2025-01-31',2),
            (5,3,'2025-01-09','2025-01-08',0),(6,4,'2025-01-10','2025-01-10',1),
            (7,6,'2025-01-03','2025-01-05',0);
        INSERT dbo.Shop (ShopKey,ShopKey_Name,FeedPosition) VALUES
            (1,N'1',10),(2,N'2',50),(3,N'3',30),(4,N'4',40),(5,N'5',45),(6,N'6',60);
        INSERT dbo.Lines VALUES
            (1,1,2,30,24),(2,1,4,50,16),(3,2,3,120,96),(4,3,8,200,50),
            (5,4,5,150,90),(6,5,4,100,80),(7,6,9,350,140);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Buyer       TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Orders      TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.OrderDetail TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Shop        TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Lines       TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ReorderSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Lines', N'PK') IS NULL
            THROW 51001, 'Missing portfolio fixture key.', 1;
        UPDATE dbo.Shop SET FeedPosition = 20 WHERE ShopKey = 2;
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Lines', N'PK') IS NULL
            THROW 51001, 'Missing portfolio fixture key.', 1;
        UPDATE dbo.Orders SET delivered = '2025-01-05' WHERE id = 1;
        UPDATE dbo.Orders SET delivered = '2025-01-11' WHERE id = 6;
        INSERT dbo.Orders VALUES (8,3,'2025-01-07','2025-01-08',1);
        INSERT dbo.Shop (ShopKey,ShopKey_Name,FeedPosition) VALUES (7,N'7',70);
        UPDATE dbo.Lines SET lineCost = 12 WHERE id = 3;
        INSERT dbo.Lines VALUES (8,1,3,100,95),(9,7,2,65,20),(10,7,5,85,10);
        """;

    // Buyer 1 has separate incidents, buyer 2 has two qualifying orders, buyer 5 has no orders.
    internal static readonly object?[][] BuyersBefore =
        [[1,0,1], [2,1,1], [3,0,0], [4,0,0], [5,0,0], [6,0,0]];
    internal static readonly object?[][] BuyersAfter =
        [[1,0,0], [2,1,1], [3,0,1], [4,1,1], [5,0,0], [6,0,0]];

    // Shops 1, 2 and 3 stay selected. Shop 7 contributes only to world.
    internal static readonly object?[][] SharesBefore =
        [[1,80,400,1000,.2,.08], [2,120,400,1000,.3,.12], [3,200,400,1000,.5,.2]];
    internal static readonly object?[][] SharesAfter =
        [[1,180,500,1250,.36,.144], [2,120,500,1250,.24,.096], [3,200,500,1250,.4,.16]];

    // At a row, here is the shop itself. On the outside pair there is no
    // single key. Iterating the same definition gives 1 + 3, then 2 + 3.
    internal static readonly object?[][] CurrentBefore =
    [
        [1,1,320,1,0,1,0,3,6,null,4],
        [2,2,280,1,1,1,0,3,6,null,4],
        [3,3,200,1,0,1,0,3,6,null,4]
    ];
    internal static readonly object?[][] CurrentAfter =
    [
        [1,1,320,1,1,1,0,3,7,null,5],
        [2,2,380,1,0,1,0,3,7,null,5],
        [3,3,300,1,0,1,0,3,7,null,5]
    ];

    // Neither of these shops changes revenue. Only the unrestricted denominator changes.
    internal static readonly object?[][] AlternateBefore =
        [[2,120,470,1000,12d/47,.12], [6,350,470,1000,35d/47,.35]];
    internal static readonly object?[][] AlternateAfter =
        [[2,120,470,1250,12d/47,.096], [6,350,470,1250,35d/47,.28]];

    // Shop 6 leads the whole market at 350 but only shops 1 and 2 qualify.
    // The winning shop changes after refresh. Hiding the runner-up leaves
    // the selected market intact.
    internal static readonly object?[][] EligibleBefore = [[1,80,200,1000,120], [2,120,200,1000,120]];
    internal static readonly object?[][] EligibleAfter = [[1,180,300,1250,180], [2,120,300,1250,180]];

    // With only two eligible shops, either local amount times the rest of
    // the selected market is their product. Using world instead breaks the tie.
    internal static readonly object?[][] BalancedBefore =
        [[1,80,9600,200,120,200,200], [2,120,9600,200,120,200,200]];
    internal static readonly object?[][] BalancedAfter =
        [[1,180,21600,300,180,300,300], [2,120,21600,300,180,300,300]];

    // Of the selected three the middle shop belongs to both pairs. It is
    // excluded from the displayed rows, but counted once in the union.
    // Costs of the three shops change from (40,96,50) to (135,12,50).
    // The final columns compare the pooled rate for all selected shops,
    // the pooled rate for the outside pair and the mean of their two rates.
    internal static readonly object?[][] OutsideBefore =
        [[1,80,400,2,280,140,3,400,186d/400,90d/280,.375],
         [3,200,400,2,280,140,3,400,186d/400,90d/280,.375]];
    internal static readonly object?[][] OutsideAfter =
        [[2,120,500,1,320,160,3,500,197d/500,62d/320,.175],
         [3,200,500,1,320,160,3,500,197d/500,62d/320,.175]];

    // Both shops score 20%. Shop 5 precedes shop 2 in the feed, then only
    // position changes. The rows below are displayed in shop key order.
    internal static readonly object?[][] PerformanceInitial =
    [
        [1,6,80,40,.5], [3,8,200,150,.75], [4,5,150,60,.4],
        [5,4,100,20,.2], [6,9,350,210,.6]
    ];

    internal static readonly object?[][] PerformanceBefore =
    [
        [1,6,80,40,.5], [2,3,120,24,.2], [3,8,200,150,.75],
        [4,5,150,60,.4], [6,9,350,210,.6]
    ];

    internal static readonly object?[][] PerformanceAfter =
    [
        [2,3,120,108,.9], [3,8,200,150,.75], [4,5,150,60,.4],
        [6,9,350,210,.6], [7,7,150,120,.8]
    ];
}
