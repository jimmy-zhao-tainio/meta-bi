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

    // Both snapshots have the same winning region keys by shop, [1,1,2].
    // A choice made before entering the shops repeats one key three times.
    // A choice made at each visit reads all three keys, totalling four.
    // Ranking by the already chosen region key gives every shop the same
    // score. All three are tied for first, regardless of which region won.
    internal static readonly object?[][] ChosenKeys =
    [
        [1, 3, 4, 3], [2, 3, 4, 3], [3, 6, 4, 3]
    ];

    // Include all years, even the years outside the main report's time range.
    // Region 1 earns [1070,130,100], region 2 [80,50,840]. Shop 3 wins in
    // region 2 but shops 3 and 1 together earn more in region 1 (1170 vs 920).
    // Columns after the totals: simultaneous in both orders, shop first,
    // region first, then shop -> region -> two shops starting with one or two.
    // Pick the best year at the simultaneous pair in both orders,
    // and round the regional total. For (1,3), the pair is (2,1) and
    // 2020 beats 2025 by 60 to 20, then by only 35 to 32 after refresh.
    // Last two columns rank years by combined margin for the two leading
    // shops in the winning region. At (1,3), 2025 wins with 8/50 over
    // 12/80 in 2020. After refresh the same year earns 10/62.
    // At (2,3) in 2025, the two shops now earn 10/32 and 4/12.
    // Recompute the ratio at the chosen members to get 14/44.
    internal static readonly object?[][] ChoicesBefore =
    [
        [1,1,1070,1300,1150,1070,1070,1070,1070,1200,1200,1000,1000,1300,1000,0.5],
        [1,2,130,1300,180,1070,1070,1070,1070,1200,1200,1000,1000,1300,1000,0.5],
        [1,3,100,1300,940,80,80,1070,840,1200,1200,60,60,1300,50,8d/50],
        [2,1,80,970,1150,100,100,840,1070,920,1200,90,90,970,1000,0.5],
        [2,2,50,970,180,100,100,840,1070,920,1200,90,90,970,1000,0.5],
        [2,3,840,970,940,840,840,840,840,920,1200,800,800,970,20,8d/20]
    ];

    // The rows become [1120,130,70] and [67,65,852]. Starting in region 2,
    // shop 3 chooses region 2, worth 852+67. Shops 3 and 1 still choose
    // region 1 (1190 vs 919), whose own top two are worth 1120+130.
    internal static readonly object?[][] ChoicesAfter =
    [
        [1,1,1120,1320,1187,1120,1120,1120,1120,1250,1250,1000,1000,1320,1000,0.5],
        [1,2,130,1320,195,1120,1120,1120,1120,1250,1250,1000,1000,1320,1000,0.5],
        [1,3,70,1320,922,67,67,1120,852,1250,1250,35,35,1320,62,10d/62],
        [2,1,67,984,1187,70,70,852,1120,919,1250,60,60,984,1000,0.5],
        [2,2,65,984,195,70,70,852,1120,919,1250,60,60,984,1000,0.5],
        [2,3,852,984,922,852,852,852,852,919,1250,800,800,984,44,14d/44]
    ];

    // Locking shop 1 gives (1070 + 80) / 2. Reranking in region 2 picks shop 3 and gives (1070 + 840) / 2.
    internal static readonly object?[][] CaptureBefore =
    [
        [1,1,1070,0,0,0,575,955,0],
        [1,2,130,1,0,0,575,955,940],
        [1,3,100,2,0,1,575,955,1000],
        [2,1,80,1,0,0,470,955,760],
        [2,2,50,2,0,1,470,955,820],
        [2,3,840,0,0,0,470,955,0]
    ];

    internal static readonly object?[][] CaptureAfter =
    [
        [1,1,1120,0,0,0,593.5,986,0],
        [1,2,130,1,0,0,593.5,986,990],
        [1,3,70,2,0,1,593.5,986,1110],
        [2,1,67,1,0,0,461,986,785],
        [2,2,65,2,0,1,461,986,789],
        [2,3,852,0,0,0,461,986,0]
    ];

    // Share of each shop's revenue earned in the region, retaining the year.
    // Region 1 in 2020 earns 50/110, 80/100, 90/130. Shop 2 wins, although
    // shop 3 has higher revenue. Rounding gives 0,1,1. Feed order is 2,3,1.
    // A shop with no revenue stays missing, even in an ascending ranking.
    // In a year with no sales in this region all three scores tie at missing.
    // Those three members have a count but no single identity.
    internal static readonly object?[][] RankingsBefore =
    [
        [1,2019,1000,1000,500,1000,1000,1000,1,1],
        [1,2020,80,50,2,170,80,50,2,2],
        [1,2025,10,20,-1,80,50,50,3,3],
        [1,2026,null,null,null,null,null,null,3,null],
        [2,2019,null,null,null,null,null,null,3,null],
        [2,2020,60,20,9,60,60,20,1,1],
        [2,2025,20,30,8,20,20,30,1,1],
        [2,2026,800,800,100,800,800,800,1,3]
    ];

    // In 2020 all three shops now round to 1 in region 1 and 0 in region 2.
    // In 2025 region 2 the shares are 32/102, 30/80, 12/22.
    internal static readonly object?[][] RankingsAfter =
    [
        [1,2019,1000,1000,500,1000,1000,1000,1,1],
        [1,2020,80,50,2,190,80,80,3,2],
        [1,2025,70,10,5,120,50,10,2,1],
        [1,2026,null,null,null,null,null,null,3,null],
        [2,2019,null,null,null,null,null,null,3,null],
        [2,2020,35,35,-3,110,35,35,3,1],
        [2,2025,12,32,4,12,12,30,1,3],
        [2,2026,800,800,100,800,800,800,1,3]
    ];

    // In region 1, shops 2 and 1 tie at 50 in 2020 Q1. Shop 3 loses 8 on 80,
    // so the subtotal earns 5 + 10 - 8 on 180. Both shops in Q2 lose money.
    // The zero-margin 30 in region 2 contributes to the 2025 Q1 total.
    // At 2025 shop 1 both regions win before the refresh. Their shop
    // totals are 40, 80 and 10. Averaging the three totals gives 130/3,
    // while choosing a winner in each shop gives (40 + 50 + 10)/3.
    // Empty scores tie too. A missing predecessor blanks the whole reading.
    internal static readonly object?[][] StagesBefore =
    [
        [2019,1,1000,1000,null,null], [2019,2,1000,1000,null,null], [2019,3,1000,1000,null,null],
        [2020,1,40,230d/3,null,1000], [2020,2,220d/3,230d/3,1000,1000], [2020,3,220d/3,230d/3,1000,1000],
        [2025,1,130d/3,100d/3,340d/3,40], [2025,2,80d/3,100d/3,220d/3,220d/3], [2025,3,80d/3,100d/3,220d/3,220d/3],
        [2026,1,800,800,130d/3,130d/3], [2026,2,800,800,130d/3,80d/3], [2026,3,800,800,25,80d/3]
    ];

    internal static readonly object?[][] StagesAfter =
    [
        [2019,1,1000,1000,null,null], [2019,2,1000,1000,null,null], [2019,3,1000,1000,null,null],
        [2020,1,190d/3,190d/3,1000,1000], [2020,2,190d/3,190d/3,1000,1000], [2020,3,190d/3,190d/3,1000,1000],
        [2025,1,130d/3,44,190d/3,190d/3], [2025,2,130d/3,44,190d/3,190d/3], [2025,3,74d/3,44,110d/3,190d/3],
        [2026,1,800,800,68,130d/3], [2026,2,800,800,68,130d/3], [2026,3,800,800,74d/3,74d/3]
    ];

    // Break ties by feed (2,3,1). In 2025 shop 1 sees both regions
    // before refresh. The next higher shop earns 80 there, 50 in its
    // own winning region. After refresh shop 3 chooses region 2 alone.
    internal static readonly object?[][] AheadBefore =
    [
        [2019,1,null,null], [2019,2,1000,1000], [2019,3,null,null],
        [2020,1,null,80], [2020,2,90,90], [2020,3,null,null],
        [2025,1,80,50], [2025,2,null,null], [2025,3,20,40],
        [2026,1,null,null], [2026,2,800,800], [2026,3,null,null]
    ];
    internal static readonly object?[][] AheadAfter =
    [
        [2019,1,null,null], [2019,2,1000,1000], [2019,3,null,null],
        [2020,1,60,60], [2020,2,null,null], [2020,3,80,80],
        [2025,1,null,null], [2025,2,70,70], [2025,3,30,50],
        [2026,1,null,null], [2026,2,800,800], [2026,3,null,null]
    ];

    // At 2025 shop 1, the tied regions sold 50 and 60 in 2020.
    // At 2026 shop 3, region 2 wins with no sales in 2025 until refresh.
    internal static readonly object?[][] PredecessorBefore =
    [
        [2019,1,null,null], [2019,2,null,null], [2019,3,null,null],
        [2020,1,null,1000], [2020,2,null,null], [2020,3,null,null],
        [2025,1,110,60], [2025,2,80,80], [2025,3,90,90],
        [2026,1,40,40], [2026,2,80,50], [2026,3,null,10]
    ];
    internal static readonly object?[][] PredecessorAfter =
    [
        [2019,1,null,null], [2019,2,null,null], [2019,3,null,null],
        [2020,1,1000,1000], [2020,2,null,null], [2020,3,null,null],
        [2025,1,50,50], [2025,2,80,80], [2025,3,40,60],
        [2026,1,102,70], [2026,2,80,50], [2026,3,12,12]
    ];

    // The new Q2 records fill the 2025 gap and cancel the 2020 loss.
    // A reported zero in 2020 Q2 must never enter this list.
    internal static readonly object?[][] GapsBefore = [[2019,2,null],[2025,2,null],[2026,1,null]];
    internal static readonly object?[][] GapsAfter = [[2019,2,null],[2026,1,null]];

    // Both sides of the comparison change. In 2025 Q1 earnings rise from
    // 16 to 17, yet the quarter drops out because the hurdle rises from 13 to 18.
    internal static readonly object?[][] HurdleBefore = [[2019,1,500,100],[2025,1,16,13],[2026,2,100,80]];
    internal static readonly object?[][] HurdleAfter = [[2019,1,500,100],[2020,1,38,24.5],[2025,2,6,2.4],[2026,2,100,80]];

    // The second region has just one visible child in Q1. Its subtotal
    // includes the other shops. Even columns with no facts retain their grain.
    internal static readonly object?[][] LevelsBefore =
    [
        [1,2,2025,1,50,2,1,null,1,1],[1,1,2025,1,20,2,1,null,1,1],
        [1,null,2025,1,80,1,1,8,3,1],[1,null,2025,2,null,1,1,null,3,1],
        [2,1,2025,1,20,2,1,null,1,2],
        [2,null,2025,1,50,1,1,8,3,2],[2,null,2025,2,null,1,1,null,3,2],
        [null,null,2025,1,130,0,1,16,3,null],[null,null,2025,2,null,0,1,null,3,null]
    ];

    internal static readonly object?[][] LevelsAfter =
    [
        [1,1,2025,1,70,2,1,null,1,1],[1,2,2025,1,50,2,1,null,1,1],
        [1,null,2025,1,130,1,1,9,3,1],[1,null,2025,2,null,1,1,null,3,1],
        [2,1,2025,1,20,2,1,null,1,2],[2,3,2025,2,12,2,1,null,1,2],[2,1,2025,2,12,2,1,null,1,2],
        [2,null,2025,1,50,1,1,8,3,2],[2,null,2025,2,24,1,1,6,3,2],
        [null,null,2025,1,180,0,1,17,3,null],[null,null,2025,2,24,0,1,6,3,null]
    ];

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
