namespace MetaAnalytics.DeploymentTests;

internal static class BalanceData
{
    private static DateTime D(int month, int day) => new(2024, month, day);

    // On Mar 25 the three amounts so far are -12, 15 and 50.
    // Summing separate daily minima would give 3 instead of -12.
    internal static object?[][] Rollup(bool changed) =>
    [
        [1,null,null,null],[2,0,changed ? 110 : 100,changed ? 150 : 140],
        [3,0,changed ? 110 : 100,changed ? 180 : 140],
        [4,40,changed ? 110 : 100,changed ? 150 : 140],
        [5,null,null,null],[6,-12,50,53],[7,-12,50,changed ? 48 : 53],[8,-12,-12,-12],
        [9,null,null,null],[10,-9,9,0]
    ];

    // Calendar boundaries can lie outside the trading days. In particular
    // neither the start nor the end of May has an entry in the dimension.
    internal static readonly object?[][] Calendar =
    [
        [1,D(2,1),D(2,29),D(1,26),29,4,3,2024,2,26,null],
        [2,D(2,1),D(2,29),D(1,28),29,4,1,2024,2,28,null],
        [3,D(2,1),D(2,29),D(1,29),29,4,0,2024,2,29,null],
        [4,D(2,1),D(2,29),D(1,27),29,4,2,2024,2,27,null],
        [5,D(3,1),D(3,31),D(2,1),31,4,30,2024,3,1,D(3,30)],
        [6,D(3,1),D(3,31),D(2,25),31,4,6,2024,3,25,D(3,30)],
        [7,D(3,1),D(3,31),D(2,29),31,4,0,2024,3,31,D(3,30)],
        [8,D(3,1),D(3,31),D(2,5),31,4,26,2024,3,5,D(3,30)],
        [9,D(4,1),D(4,30),D(3,30),30,1,0,2024,4,30,D(4,30)],
        [10,D(5,1),D(5,31),D(4,8),31,1,23,2024,5,8,D(5,30)]
    ];

    // The selection omits the zero observed on Feb 28. It still belongs
    // to the history of the Feb 29 row. April 30 has no observation.
    internal static object?[][] Selection(bool changed) =>
    [
        [3,D(2,27),D(4,30),changed ? 30 : 0],
        [4,D(2,27),D(4,30),changed ? 150 : 140],
        [6,D(2,27),D(4,30),65],
        [7,D(2,27),D(4,30),changed ? -5 : 65],
        [9,D(2,27),D(4,30),changed ? -5 : 65]
    ];

    internal const string InitialSql = """
        CREATE TABLE dbo.Account (
            AccountKey int NOT NULL PRIMARY KEY,
            AccountKey_Name AS CONVERT(nvarchar(32), AccountKey)
        );
        CREATE TABLE dbo.TradingDay (
            DayKey int NOT NULL PRIMARY KEY, traded date NOT NULL UNIQUE,
            DayKey_Name AS CONVERT(nvarchar(32), DayKey),
            traded_Name AS CONVERT(nvarchar(10), traded, 23)
        );
        CREATE TABLE dbo.Observations (
            id int NOT NULL CONSTRAINT PK_MetaBiBy20_Balances PRIMARY KEY,
            account int NOT NULL REFERENCES dbo.Account(AccountKey),
            [day] int NOT NULL REFERENCES dbo.TradingDay(DayKey),
            amount bigint NOT NULL, UNIQUE (account, [day])
        );

        INSERT dbo.Account (AccountKey) VALUES (1),(2),(3);
        INSERT dbo.TradingDay (DayKey,traded) VALUES
            (1,'2024-02-26'),(4,'2024-02-27'),(2,'2024-02-28'),(3,'2024-02-29'),
            (5,'2024-03-01'),(8,'2024-03-05'),(6,'2024-03-25'),(7,'2024-03-31'),
            (9,'2024-04-30'),(10,'2024-05-08');
        INSERT dbo.Observations (id,account,[day],amount) VALUES
            (1,1,4,100),(2,2,4,40),(3,2,2,0),(4,2,8,-12),
            (5,1,6,15),(6,3,6,50),(7,1,10,9),(8,2,10,-9);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Account      TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.TradingDay   TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Observations TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Balances', N'PK') IS NULL
            THROW 51001, 'Missing balances fixture key.', 1;
        UPDATE dbo.Observations SET amount = 110 WHERE id = 1;
        INSERT dbo.Observations (id,account,[day],amount) VALUES (9,2,3,30),(10,1,7,-5);
        """;

    // Day keys in calendar order for 2024. Feb 26/27/28/29 map to 1/4/2/3,
    // Mar 1/5/25/31 to 5/8/6/7, Apr 30 to 9 and May 8 to 10.
    // Columns are day, exact, monthLast, throughLast, carried, monthFirstKey and monthLastKey.
    // Account 3 starts on Mar 25. April has no reports, so the latest day's
    // 15 + 50 carries forward as 65. The individual balances sum to 15 - 12 + 50.
    internal static readonly object?[][] Before =
    [
        [1,null,null,null,null,null,null],
        [2,0,0,0,100,4,2],
        [3,null,0,0,100,4,2],
        [4,140,140,140,140,4,4],
        [5,null,null,0,100,null,null],
        [6,65,65,65,53,8,6],
        [7,null,65,65,53,8,6],
        [8,-12,-12,-12,88,8,8],
        [9,null,null,65,53,null,null],
        [10,0,0,0,50,10,10]
    ];

    // A Mar 31 report changes April's last daily total to -5 and its carried
    // balance to -5 - 12 + 50. The two May reports still cancel exactly.
    internal static readonly object?[][] After =
    [
        [1,null,null,null,null,null,null],
        [2,0,0,0,110,4,2],
        [3,30,30,30,140,4,3],
        [4,150,150,150,150,4,4],
        [5,null,null,30,140,null,null],
        [6,65,65,65,53,8,6],
        [7,-5,-5,-5,33,8,7],
        [8,-12,-12,-12,98,8,8],
        [9,null,null,-5,33,null,null],
        [10,0,0,0,50,10,10]
    ];
}
