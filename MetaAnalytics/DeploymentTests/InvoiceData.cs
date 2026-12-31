namespace MetaAnalytics.DeploymentTests;

internal static class InvoiceData
{
    internal const string InitialSql = """
        CREATE TABLE dbo.Region (RegionKey int NOT NULL PRIMARY KEY, RegionKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Shop (ShopKey int NOT NULL PRIMARY KEY, ShopKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Customer (CustomerKey int NOT NULL PRIMARY KEY, CustomerKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Product (ProductKey int NOT NULL PRIMARY KEY, ProductKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Lines (
            id int NOT NULL CONSTRAINT PK_MetaBiBy20_Lines PRIMARY KEY,
            invoice int NOT NULL,
            customer int NOT NULL REFERENCES dbo.Customer(CustomerKey),
            product int NOT NULL REFERENCES dbo.Product(ProductKey),
            region int NOT NULL REFERENCES dbo.Region(RegionKey),
            shop int NOT NULL REFERENCES dbo.Shop(ShopKey),
            quantity int NOT NULL, price int NOT NULL, amount bigint NOT NULL
        );
        EXEC(N'CREATE VIEW dbo.LineDetail AS
            SELECT id AS LineKey, invoice, quantity, price, amount,
                CONVERT(nvarchar(32), id) AS LineKey_Name,
                CONVERT(nvarchar(32), invoice) AS invoice_Name,
                CONVERT(nvarchar(32), quantity) AS quantity_Name,
                CONVERT(nvarchar(32), price) AS price_Name,
                CONVERT(nvarchar(32), amount) AS amount_Name
            FROM dbo.Lines');

        INSERT dbo.Region VALUES (1,N'1'),(2,N'2');
        INSERT dbo.Shop VALUES (1,N'1'),(2,N'2');
        INSERT dbo.Customer VALUES (1,N'1'),(2,N'2'),(3,N'3');
        INSERT dbo.Product VALUES (1,N'1'),(2,N'2'),(3,N'3');
        INSERT dbo.Lines (id,invoice,customer,product,region,shop,quantity,price,amount) VALUES
            (1,70,1,2,1,1, 2,4,8),
            (2,72,3,1,2,1, 9,4,36),
            (3,70,1,2,1,1, 2,4,8),
            (4,73,2,3,1,2, 4,5,20),
            (5,71,2,1,1,1, 3,6,17),
            (6,73,2,3,1,2,-4,5,-20);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Region     TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Shop       TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Customer   TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Product    TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Lines      TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.LineDetail TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Lines', N'PK') IS NULL
            THROW 51001, 'Missing invoice fixture key.', 1;
        UPDATE dbo.Lines SET region = 2 WHERE id = 5;
        UPDATE dbo.Lines SET quantity = 7, amount = 28 WHERE id = 2;
        INSERT dbo.Lines (id,invoice,customer,product,region,shop,quantity,price,amount) VALUES
            (7,74,3,2,1,1,2,7,14);
        """;

    // Invoice 70 contributes 8 twice. Line 5 contributes its recorded 17 even
    // after moving regions. At shop 2, region 1 has a full refund and region 2 has no lines.
    internal static readonly object?[][] Before = [[1,1,33],[1,2,0],[2,1,36],[2,2,null]];
    internal static readonly object?[][] After = [[1,1,30],[1,2,0],[2,1,45],[2,2,null]];

    // At (1,1) the three lines read the same total, 33 then 30. At (2,1)
    // one line becomes two. A refund leaves a zero denominator at (1,2).
    internal static readonly object?[][] IterationBefore =
        [[1,1,99,33,1,1d/3], [1,2,0,0,null,null], [2,1,36,36,1,1], [2,2,null,null,null,null]];
    internal static readonly object?[][] IterationAfter =
        [[1,1,90,30,1,1d/3], [1,2,0,0,null,null], [2,1,90,45,1,.5], [2,2,null,null,null,null]];

    internal static readonly object?[][] DetailBefore = [[1,70,1,2,2,4,8],[3,70,1,2,2,4,8],[5,71,2,1,3,6,17]];
    internal static readonly object?[][] DetailAfter = [[1,70,1,2,2,4,8],[3,70,1,2,2,4,8],[7,74,3,2,2,7,14]];
    internal static readonly object?[][] OtherBefore = [[2,72,3,1,9,4,36]];
    internal static readonly object?[][] OtherAfter = [[2,72,3,1,7,4,28],[5,71,2,1,3,6,17]];
}
