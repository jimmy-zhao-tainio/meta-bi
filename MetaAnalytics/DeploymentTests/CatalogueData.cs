namespace MetaAnalytics.DeploymentTests;

internal static class CatalogueData
{
    internal const string InitialSql = """
        CREATE TABLE dbo.[Measure] (
            MeasureKey int NOT NULL CONSTRAINT PK_MetaBiBy20_Measure PRIMARY KEY,
            title nvarchar(64) NOT NULL, formula nvarchar(128) NOT NULL,
            unit nvarchar(16) NOT NULL, feed int NOT NULL UNIQUE,
            MeasureKey_Name AS CONVERT(nvarchar(32), MeasureKey),
            title_Name AS title, formula_Name AS formula, unit_Name AS unit,
            feed_Name AS CONVERT(nvarchar(32), feed)
        );
        CREATE TABLE dbo.Consumer (
            ConsumerKey int NOT NULL PRIMARY KEY, isReport bit NOT NULL,
            ConsumerKey_Name AS CONVERT(nvarchar(32), ConsumerKey),
            isReport_Name AS CONVERT(nvarchar(32), isReport)
        );
        CREATE TABLE dbo.Links (
            id int NOT NULL PRIMARY KEY,
            consumer int NOT NULL REFERENCES dbo.Consumer(ConsumerKey),
            dependency int NOT NULL REFERENCES dbo.[Measure](MeasureKey),
            UNIQUE (consumer, dependency)
        );

        INSERT dbo.[Measure] (MeasureKey,title,formula,unit,feed) VALUES
            (1,N'Sales',N'sum(lines.amount)',N'EUR',50),
            (2,N'Units',N'sum(lines.qty)',N'ea',10),
            (3,N'Unit value',N'Sales / Units',N'EUR',60),
            (4,N'Unit cost',N'sum(lines.cost) / Units',N'EUR',20),
            (5,N'Contribution',N'Unit value - Unit cost',N'EUR',40),
            (6,N'Target',N'Baseline + 5',N'EUR',80),
            (7,N'Baseline',N'Target * 0.9',N'EUR',70),
            (8,N'Old price',N'min(lines.price)',N'USD',30);
        INSERT dbo.Consumer (ConsumerKey,isReport) VALUES
            (1,0),(2,0),(3,0),(4,0),(5,0),(6,0),(7,0),(8,0),(10,1),(11,1);
        INSERT dbo.Links (id,consumer,dependency) VALUES
            (1,10,5),(2,11,3),(3,5,3),(4,5,4),(5,3,1),(6,3,2),(7,4,2),(8,6,7),(9,7,6);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.[Measure] TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Consumer  TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Links     TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Measure', N'PK') IS NULL
            THROW 51001, 'Missing catalogue fixture key.', 1;
        UPDATE dbo.Links SET dependency = 6 WHERE consumer = 11 AND dependency = 3;
        INSERT dbo.Links (id,consumer,dependency) VALUES (10,4,1);
        UPDATE dbo.[Measure] SET formula = N'(sum(lines.cost) - Sales * 0.02) / Units' WHERE MeasureKey = 4;
        UPDATE dbo.[Measure] SET feed = 15 WHERE MeasureKey = 3;
        UPDATE dbo.[Measure] SET unit = N'EUR' WHERE MeasureKey = 8;
        """;

    // Report 10 reaches Units through both Unit value and Unit cost.
    // Unit cost comes first in the feed. Neither report reaches the Target/Baseline cycle.
    internal static readonly object?[][] Before =
    [
        [1,"Sales","sum(lines.amount)","EUR",null],
        [3,"Unit value","Sales / Units","EUR","Units, Sales"],
        [4,"Unit cost","sum(lines.cost) / Units","EUR","Units"],
        [5,"Contribution","Unit value - Unit cost","EUR","Unit cost, Unit value"],
        [6,"Target","Baseline + 5","EUR","Baseline"],
        [7,"Baseline","Target * 0.9","EUR","Target"]
    ];
    internal static readonly object?[][] UnusedBefore = [[6,"Target"],[7,"Baseline"],[8,"Old price"]];

    // Report 11 now uses Target. Changing Old price to EUR admits it to the
    // financial report while it remains unreachable from either report consumer.
    internal static readonly object?[][] After =
    [
        [1,"Sales","sum(lines.amount)","EUR",null],
        [3,"Unit value","Sales / Units","EUR","Units, Sales"],
        [4,"Unit cost","(sum(lines.cost) - Sales * 0.02) / Units","EUR","Units, Sales"],
        [5,"Contribution","Unit value - Unit cost","EUR","Unit value, Unit cost"],
        [6,"Target","Baseline + 5","EUR","Baseline"],
        [7,"Baseline","Target * 0.9","EUR","Target"],
        [8,"Old price","min(lines.price)","EUR",null]
    ];
    internal static readonly object?[][] UnusedAfter = [[8,"Old price"]];
}
