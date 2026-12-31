using System.Data;
using Microsoft.Data.SqlClient;

namespace MetaAnalytics.DeploymentTests;

internal static class Fixture
{
    public static void Create(string database, string sql = InitialSql)
    {
        Validate(database);
        // CREATE DATABASE fails on a collision. Never adopt an existing catalog.
        using (var server = Open("master"))
        using (var create = new SqlCommand($"CREATE DATABASE [{database}]", server))
            create.ExecuteNonQuery();
        Apply(database, sql);
    }

    public static void Change(string database, string sql = ChangeSql)
    {
        Validate(database);
        Apply(database, sql);
    }

    private static void Validate(string database)
    {
        if (!database.StartsWith("MetaBiBy20", StringComparison.Ordinal) || database.Length > 128 ||
            database.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not ('_' or '-')))
            throw new ArgumentException("Expected a local MetaBiBy20 fixture name.", nameof(database));
    }

    internal static SqlConnection OpenFixture(string database)
    {
        Validate(database);
        return Open(database);
    }

    private static SqlConnection Open(string database)
    {
        var connection = new SqlConnection(new SqlConnectionStringBuilder
        {
            DataSource = "localhost", InitialCatalog = database,
            IntegratedSecurity = true, TrustServerCertificate = true
        }.ConnectionString);
        try { connection.Open(); return connection; }
        catch { connection.Dispose(); throw; }
    }

    private static void Apply(string database, string sql)
    {
        using var connection = Open(database);
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.Parameters.Add("@fixture", SqlDbType.NVarChar, 128).Value = database;
        command.CommandText = """
            SET XACT_ABORT ON;
            IF DB_NAME() <> @fixture THROW 51000, 'Unexpected fixture catalog.', 1;
            """ + Environment.NewLine + sql;
        command.ExecuteNonQuery();
        transaction.Commit();
    }

    internal const string InitialSql = """
        CREATE TABLE dbo.Product (ProductKey int NOT NULL PRIMARY KEY, ProductKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Market  (MarketKey int NOT NULL PRIMARY KEY, MarketKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.[Year]  (YearKey int NOT NULL PRIMARY KEY, YearKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Sales (
            SalesKey int NOT NULL CONSTRAINT PK_MetaBiBy20_Sales PRIMARY KEY,
            ProductKey int NOT NULL REFERENCES dbo.Product(ProductKey),
            MarketKey int NOT NULL REFERENCES dbo.Market(MarketKey),
            YearKey int NOT NULL REFERENCES dbo.[Year](YearKey),
            RevenueAmount bigint NOT NULL
        );

        INSERT dbo.Product VALUES (1,N'P1'),(2,N'P2'),(3,N'P3'),(4,N'P4'),(5,N'P5'),(6,N'P6');
        INSERT dbo.Market VALUES (1,N'M1'),(2,N'M2');
        INSERT dbo.[Year] VALUES (2023,N'2023'),(2024,N'2024');

        INSERT dbo.Sales (SalesKey, YearKey, MarketKey, ProductKey, RevenueAmount) VALUES
            ( 1,2023,1,1,3),( 2,2023,1,2,3),( 3,2023,1,3,3),
            ( 4,2023,1,4,3),( 5,2023,1,5,3),( 6,2023,1,6,3),
            ( 7,2023,2,1,3),( 8,2023,2,2,3),( 9,2023,2,3,3),
            (10,2023,2,4,3),(11,2023,2,5,1),(12,2023,2,5,2),(13,2023,2,6,3),
            (14,2024,1,1,1),(15,2024,1,1,2),(16,2024,1,2,3),(17,2024,1,3,3),
            (18,2024,1,4,3),(19,2024,1,5,3),(20,2024,1,6,1),
            (21,2024,2,1,3),(22,2024,2,2,3),(23,2024,2,3,3),
            (24,2024,2,4,3),(25,2024,2,5,3),(26,2024,2,6,3);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Product TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Market  TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.[Year]  TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Sales   TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Sales', N'PK') IS NULL
            THROW 51001, 'Missing fixture sales key.', 1;

        INSERT dbo.Product VALUES (7,N'P7'),(8,N'P8');
        INSERT dbo.Market VALUES (3,N'M3'),(4,N'M4'),(5,N'M5');
        INSERT dbo.[Year] VALUES (2026,N'2026'),(2027,N'2027');

        UPDATE s SET RevenueAmount = correction.amount
        FROM dbo.Sales AS s
        JOIN (VALUES (1,6,9),(1,2,2),(2,1,2)) AS correction(market,product,amount)
          ON s.MarketKey = correction.market AND s.ProductKey = correction.product
        WHERE s.YearKey = 2024;
        IF @@ROWCOUNT <> 3 THROW 51002, 'Unexpected original sales rows.', 1;

        INSERT dbo.Sales (SalesKey, YearKey, MarketKey, ProductKey, RevenueAmount) VALUES
            (27,2026,1,1,1),(28,2026,1,2,8),(29,2026,1,3,2),(30,2026,1,4,7),
            (31,2026,1,5,5),(32,2026,1,6,3),(33,2026,1,7,4),(34,2026,1,7,5),(35,2026,1,8,3),
            (36,2026,2,3,4),(37,2026,2,6,1),(38,2026,2,8,2),
            (39,2026,3,1,10),(40,2026,3,2,7),(41,2026,3,3,6),(42,2026,3,4,5),
            (43,2026,3,5,4),(44,2026,3,6,3),(45,2026,3,7,2),(46,2026,3,8,1),
            (47,2026,4,2,0),(48,2026,4,8,0),
            (49,2027,1,1,11),(50,2027,1,2,8),(51,2027,1,3,6),(52,2027,1,4,4),(53,2027,1,5,-2),
            (54,2027,2,1,11),(55,2027,2,2,8),(56,2027,2,3,6),(57,2027,2,4,4),(58,2027,2,5,-2),(59,2027,2,6,-2),
            (60,2027,3,1,11),(61,2027,3,2,8),(62,2027,3,3,6),(63,2027,3,4,4),(64,2027,3,5,-2),(65,2027,3,6,-3);
        """;
}
