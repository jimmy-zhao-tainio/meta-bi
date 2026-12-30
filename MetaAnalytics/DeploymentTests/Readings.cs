namespace MetaAnalytics.DeploymentTests;

internal static class Readings
{
    internal const string InitialSql = """
        CREATE TABLE dbo.Ticket (OrderKey int NOT NULL PRIMARY KEY, OrderKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Customer (CustomerKey int NOT NULL PRIMARY KEY, CustomerKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.[Day] (DayKey int NOT NULL PRIMARY KEY, DayKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Lines (
            id int NOT NULL CONSTRAINT PK_MetaBiBy20_Readings PRIMARY KEY,
            orderId int NOT NULL REFERENCES dbo.Ticket(OrderKey),
            customer int NOT NULL REFERENCES dbo.Customer(CustomerKey),
            [day] int NOT NULL REFERENCES dbo.[Day](DayKey),
            quantity bigint NOT NULL, price bigint NOT NULL
        );
        EXEC(N'CREATE VIEW dbo.LineDetail AS
            SELECT id AS LineKey, CONVERT(nvarchar(32), id) AS LineKey_Name FROM dbo.Lines');

        CREATE TABLE dbo.Orders (id int NOT NULL PRIMARY KEY, [day] int NOT NULL REFERENCES dbo.[Day](DayKey), amount bigint NULL);

        CREATE TABLE dbo.Warehouse (WarehouseKey int NOT NULL PRIMARY KEY, WarehouseKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Product (ProductKey int NOT NULL PRIMARY KEY, ProductKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Inventory (
            id int NOT NULL PRIMARY KEY,
            warehouse int NOT NULL REFERENCES dbo.Warehouse(WarehouseKey),
            product int NOT NULL REFERENCES dbo.Product(ProductKey),
            [day] int NOT NULL REFERENCES dbo.[Day](DayKey),
            quantity bigint NOT NULL
        );
        CREATE TABLE dbo.Shop (ShopKey int NOT NULL PRIMARY KEY, ShopKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Trading (
            id int NOT NULL PRIMARY KEY, shop int NOT NULL REFERENCES dbo.Shop(ShopKey),
            profit bigint NOT NULL, revenue bigint NOT NULL
        );

        INSERT dbo.Ticket VALUES (1,N'1'),(2,N'2'),(3,N'3'),(4,N'4'),(5,N'5');
        INSERT dbo.Customer VALUES (1,N'1'),(2,N'2'),(3,N'3'),(4,N'4');
        INSERT dbo.[Day] VALUES (1,N'1'),(2,N'2'),(3,N'3');
        INSERT dbo.Lines VALUES
            (1,1,1,1,2,5),(2,1,1,1,1,20),(3,2,1,1,1,40),(4,3,2,1,5,10);

        INSERT dbo.Warehouse VALUES (1,N'1'),(2,N'2');
        INSERT dbo.Product VALUES (1,N'1'),(2,N'2');
        INSERT dbo.Inventory VALUES (1,1,1,1,45),(2,2,1,2,4),(3,1,1,2,8),(4,1,2,2,3);
        INSERT dbo.Shop VALUES (1,N'1'),(2,N'2');
        INSERT dbo.Trading VALUES (1,1,2,10),(2,2,36,90);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Ticket     TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Customer   TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.[Day]      TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Lines      TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.LineDetail TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Orders     TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Warehouse  TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Product    TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Inventory  TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Shop       TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Trading    TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string UnknownSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Readings', N'PK') IS NULL
            THROW 51001, 'Missing readings fixture key.', 1;
        INSERT dbo.Orders VALUES (2,1,NULL);
        """;

    internal const string PopulateSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Readings', N'PK') IS NULL
            THROW 51001, 'Missing readings fixture key.', 1;
        INSERT dbo.Orders VALUES (1,2,4);
        """;

    internal const string MutationSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Readings', N'PK') IS NULL
            THROW 51001, 'Missing readings fixture key.', 1;
        UPDATE dbo.Lines SET quantity = 8 WHERE id = 4;
        INSERT dbo.Lines VALUES (5,4,3,2,1,0);
        DELETE FROM dbo.Orders WHERE id IN (1,2);
        INSERT dbo.Orders VALUES (1,2,4),(2,1,-4);
        INSERT dbo.Inventory VALUES (5,2,2,3,7);
        INSERT dbo.Trading VALUES (3,1,8,10);
        """;

    // Order totals 30, 40, 50 cover two buyers and one day. After the correction,
    // totals 30, 40, 80, 0 include the free order, its buyer and its day in each mean.
    internal static readonly object?[][] GrainBefore = [[120,40,60,120]];
    internal static readonly object?[][] GrainAfter = [[150,37.5,50,75]];

    // No rows, all unknown, partially known, then two known amounts that cancel.
    internal static readonly object?[][] MissingEmpty = [[0,null,1]];
    internal static readonly object?[][] MissingUnknown = [[null,null,0]];
    internal static readonly object?[][] MissingBefore = [[null,4,0]];
    internal static readonly object?[][] MissingAfter = [[0,0,1]];

    // Day 2 has 4 + 8 + 3 units. Day 3 starts empty and later reports 7.
    // Shop 1 moves from 2/10 to 10/20. Shop 2 stays at 36/90.
    internal static readonly object?[][] TotalsBefore = [[15,.38,.30]];
    internal static readonly object?[][] TotalsAfter = [[7,46d/110,.45]];
}
