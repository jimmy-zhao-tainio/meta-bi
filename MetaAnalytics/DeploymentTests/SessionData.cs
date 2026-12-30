namespace MetaAnalytics.DeploymentTests;

internal static class SessionData
{
    internal const string InitialSql = """
        CREATE TABLE dbo.[Day] (PeriodKey int NOT NULL PRIMARY KEY, PeriodKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Region (RegionKey int NOT NULL PRIMARY KEY, RegionKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Currency (CurrencyKey int NOT NULL PRIMARY KEY, CurrencyKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Sales (
            id int NOT NULL PRIMARY KEY,
            [period] int NOT NULL REFERENCES dbo.[Day](PeriodKey),
            region int NOT NULL REFERENCES dbo.Region(RegionKey),
            amount bigint NOT NULL
        );
        CREATE TABLE dbo.Quotes (
            id int NOT NULL CONSTRAINT PK_MetaBiBy20_Quotes PRIMARY KEY,
            [period] int NOT NULL REFERENCES dbo.[Day](PeriodKey),
            currency int NOT NULL REFERENCES dbo.Currency(CurrencyKey),
            factor float NOT NULL,
            UNIQUE ([period], currency)
        );

        INSERT dbo.[Day] VALUES (11,N'11'),(12,N'12');
        INSERT dbo.Region VALUES (1,N'1'),(2,N'2'),(3,N'3');
        INSERT dbo.Currency VALUES (1,N'SEK'),(2,N'EUR');
        INSERT dbo.Sales (id,[period],region,amount) VALUES
            (1,12,1,2),(2,12,2,80),(3,12,3,7),(4,12,1,5),(5,12,3,-3),
            (6,11,1,20),(7,11,2,11),(8,11,3,6),(9,11,2,4);
        INSERT dbo.Quotes (id,[period],currency,factor) VALUES
            (1,11,1,10),(2,11,2,1.25),(3,12,1,11),(4,12,2,0.875);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.[Day] TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Region   TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Currency TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Sales    TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Quotes   TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Quotes', N'PK') IS NULL
            THROW 51001, 'Missing session fixture key.', 1;
        UPDATE dbo.Sales SET amount = 8 WHERE id = 1;
        UPDATE dbo.Quotes SET factor = 10.5 WHERE [period] = 12 AND currency = 1;
        DELETE FROM dbo.Quotes WHERE [period] = 11 AND currency = 2;
        """;

    // Day 12 has 2 + 5 and 7 - 3 in the selected regions. After refresh
    // region 1 has 8 + 5 and the new SEK rate applies to both regions.
    internal static readonly object?[][] Before = [[1,77],[3,44]];
    internal static readonly object?[][] After = [[1,136.5],[3,42]];

    // Day 11 has 11 + 4 and 6. Removing its EUR quote leaves both regions
    // on the axis even though neither amount can be converted.
    internal static readonly object?[][] AlternateBefore = [[2,18.75],[3,7.5]];
    internal static readonly object?[][] AlternateAfter = [[2,null],[3,null]];
}
