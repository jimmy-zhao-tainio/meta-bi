namespace MetaAnalytics.DeploymentTests;

internal static class Annual
{
    internal const string InitialSql = """
        CREATE TABLE dbo.[Year] (YearKey int NOT NULL PRIMARY KEY, YearKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Sales (
            id int NOT NULL CONSTRAINT PK_MetaBiBy20_AnnualSales PRIMARY KEY,
            YearKey int NOT NULL REFERENCES dbo.[Year](YearKey),
            RevenueAmount bigint NOT NULL,
            ProfitAmount bigint NOT NULL
        );
        INSERT dbo.[Year] VALUES (2024,N'2024'),(2025,N'2025');
        INSERT dbo.Sales VALUES (1,2024,100,20),(2,2025,150,45);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.[Year] TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Sales  TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_AnnualSales', N'PK') IS NULL
            THROW 51001, 'Missing annual fixture sales key.', 1;
        UPDATE dbo.Sales SET RevenueAmount = 40, ProfitAmount = 2 WHERE id = 1;
        UPDATE dbo.Sales SET RevenueAmount = 200, ProfitAmount = 50 WHERE id = 2;
        INSERT dbo.[Year] VALUES (2027,N'2027'),(2028,N'2028'),(2029,N'2029'),(2030,N'2030');
        INSERT dbo.Sales VALUES
            (3,2024,60,18),(4,2027,200,0),(5,2028,100,25),(6,2029,0,5),(7,2030,80,20);
        """;

    internal static readonly (int Year, double Revenue, double Profit, double? Margin,
        double? MarginChange, double? IncrementalMargin, double? PriorRevenue, double? RevenueChange,
        double? RevenueGrowth, double? PriorProfit, double? ProfitChange, double? ProfitGrowth)[] Before =
    [
        (2024, 100, 20, .20, null, null, null, null, null, null, null, null),
        (2025, 150, 45, .30,  .10,  .50,  100,   50,  .50,   20,   25, 1.25)
    ];

    // The prior member of 2027 is 2025. A missing ratio does not erase its operands.
    internal static readonly (int Year, double Revenue, double Profit, double? Margin,
        double? MarginChange, double? IncrementalMargin, double? PriorRevenue, double? RevenueChange,
        double? RevenueGrowth, double? PriorProfit, double? ProfitChange, double? ProfitGrowth)[] After =
    [
        (2024, 100, 20,  .20, null,   null, null, null, null, null, null, null),
        (2025, 200, 50,  .25,  .05,    .30,  100,  100,    1,   20,   30,  1.5),
        (2027, 200,  0,    0, -.25,   null,  200,    0,    0,   50,  -50,   -1),
        (2028, 100, 25,  .25,  .25,   -.25,  200, -100,  -.5,    0,   25, null),
        (2029,   0,  5, null, null,    .20,  100, -100,   -1,   25,  -20,  -.8),
        (2030,  80, 20,  .25, null,  .1875,    0,   80, null,    5,   15,    3)
    ];
}
