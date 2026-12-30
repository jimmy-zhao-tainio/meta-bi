namespace MetaAnalytics.DeploymentTests;

internal static class SamplingData
{
    internal const string InitialSql = """
        CREATE TABLE dbo.Region (
            RegionKey int NOT NULL PRIMARY KEY, RegionKey_Name AS CONVERT(nvarchar(32), RegionKey)
        );
        CREATE TABLE dbo.Customer (
            CustomerKey int NOT NULL CONSTRAINT PK_MetaBiBy20_Sampling PRIMARY KEY,
            grp int NOT NULL REFERENCES dbo.Region(RegionKey), feed int NOT NULL UNIQUE,
            CustomerKey_Name AS CONVERT(nvarchar(32), CustomerKey),
            grp_Name AS CONVERT(nvarchar(32), grp), feed_Name AS CONVERT(nvarchar(32), feed)
        );
        EXEC(N'CREATE VIEW dbo.Enrolment AS SELECT CustomerKey AS id, CustomerKey_Name AS id_Name,
            grp AS region, grp_Name AS region_Name FROM dbo.Customer');
        CREATE TABLE dbo.Visitor (VisitorKey int NOT NULL PRIMARY KEY, VisitorKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Visits (
            id int NOT NULL PRIMARY KEY, visitor int NOT NULL REFERENCES dbo.Visitor(VisitorKey)
        );

        INSERT dbo.Region (RegionKey) VALUES (0),(1);
        WITH Customers AS (
            SELECT 1 AS i UNION ALL SELECT i + 1 FROM Customers WHERE i < 502
        )
        INSERT dbo.Customer (CustomerKey,grp,feed)
            SELECT i, i % 2, i FROM Customers OPTION (MAXRECURSION 502);
        INSERT dbo.Visitor VALUES (1,N'1'),(2,N'2'),(3,N'3'),(4,N'4'),(5,N'5');
        INSERT dbo.Visits (id,visitor) VALUES (1,1),(2,2),(3,1),(4,3);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Region   TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Customer TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Visitor  TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Visits   TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Enrolment TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Sampling', N'PK') IS NULL
            THROW 51001, 'Missing sampling fixture key.', 1;
        UPDATE dbo.Customer SET feed = -feed WHERE CustomerKey IN (162,177,178,179);
        UPDATE dbo.Customer SET feed = CASE CustomerKey
            WHEN 162 THEN 178 WHEN 178 THEN 162 WHEN 177 THEN 179 WHEN 179 THEN 177 END
            WHERE CustomerKey IN (162,177,178,179);
        INSERT dbo.Visits (id,visitor) VALUES (5,4);
        """;

    // Each group supplies 250 of 251 customers. Following the last priority through
    // the seed-42 swaps excludes slot 89 among odd IDs and slot 81 among even IDs.
    // These slots hold customers 179 and 178 after the feed changes.
    internal static readonly object?[][] MembersBefore = Enumerable.Range(1,502)
        .Select(id => new object?[] { id, id is 177 or 162 ? 0 : 1 }).ToArray();
    internal static readonly object?[][] MembersAfter = Enumerable.Range(1,502)
        .Select(id => new object?[] { id, id is 179 or 178 ? 0 : 1 }).ToArray();

    // Visitor 1 appears twice. Visitor 5 never visits.
    internal static readonly object?[][] SummaryBefore = [[500,3]];
    internal static readonly object?[][] SummaryAfter = [[500,4]];
}
