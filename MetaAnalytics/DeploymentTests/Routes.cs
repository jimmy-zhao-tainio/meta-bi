namespace MetaAnalytics.DeploymentTests;

internal static class Routes
{
    internal const string InitialSql = """
        CREATE TABLE dbo.Airport (
            PortKey int NOT NULL PRIMARY KEY, PortKey_Name nvarchar(32) NOT NULL,
            country int NOT NULL, country_Name nvarchar(32) NOT NULL
        );
        EXEC(N'CREATE VIEW dbo.ArrivalAirport AS SELECT PortKey, PortKey_Name, country, country_Name FROM dbo.Airport');
        CREATE TABLE dbo.Flights (
            id int NOT NULL CONSTRAINT PK_MetaBiBy20_Flights PRIMARY KEY,
            origin int NOT NULL REFERENCES dbo.Airport(PortKey),
            destination int NOT NULL REFERENCES dbo.Airport(PortKey),
            people bigint NOT NULL
        );
        CREATE TABLE dbo.Requests (
            id int NOT NULL PRIMARY KEY,
            origin int NOT NULL REFERENCES dbo.Airport(PortKey),
            destination int NOT NULL REFERENCES dbo.Airport(PortKey),
            amount bigint NOT NULL
        );
        CREATE TABLE dbo.Country (CountryKey int NOT NULL PRIMARY KEY, CountryKey_Name nvarchar(32) NOT NULL);
        EXEC(N'CREATE VIEW dbo.DeliveryCountry AS SELECT CountryKey, CountryKey_Name FROM dbo.Country');
        EXEC(N'CREATE VIEW dbo.BillingCountry AS SELECT CountryKey, CountryKey_Name FROM dbo.Country');
        CREATE TABLE dbo.Adjustments (
            id int NOT NULL PRIMARY KEY, region int NOT NULL REFERENCES dbo.Country(CountryKey),
            billingAddress int NOT NULL, deliveryAddress int NOT NULL, amount bigint NOT NULL
        );
        CREATE TABLE dbo.Orders (
            id int NOT NULL PRIMARY KEY,
            billingAddress int NOT NULL REFERENCES dbo.Country(CountryKey),
            deliveryAddress int NOT NULL REFERENCES dbo.Country(CountryKey),
            amount bigint NOT NULL
        );

        INSERT dbo.Airport VALUES (1,N'1',10,N'SE'),(2,N'2',10,N'SE'),(3,N'3',20,N'NO');
        INSERT dbo.Flights VALUES (1,1,2,12),(2,1,2,19),(3,2,1,0),(4,1,3,8),(5,3,3,9);
        INSERT dbo.Requests VALUES
            (1,1,2,100),(2,2,1,50),(3,1,3,13),(4,2,3,5),(5,3,1,7),
            (6,3,2,8),(7,3,2,3),(8,1,1,40),(9,3,3,25);
        INSERT dbo.Country VALUES (10,N'10'),(20,N'20'),(30,N'30'),(40,N'40');
        INSERT dbo.Orders VALUES (1,10,20,60),(2,20,20,40),(3,30,10,0);
        INSERT dbo.Adjustments VALUES (1,10,20,20,7),(2,20,10,10,2),(3,30,20,10,3),(4,40,30,20,-1);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Airport         TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.ArrivalAirport  TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Flights         TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Requests        TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Country         TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.BillingCountry  TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Adjustments     TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.DeliveryCountry TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Orders          TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Flights', N'PK') IS NULL
            THROW 51001, 'Missing routes fixture key.', 1;
        INSERT dbo.Airport VALUES (4,N'4',20,N'NO');
        UPDATE dbo.Flights SET origin = 3, destination = 1 WHERE id = 4;
        INSERT dbo.Flights VALUES (6,2,3,11),(7,3,4,22),(8,4,1,6);
        INSERT dbo.Requests VALUES (10,3,4,70),(11,4,3,17),(12,2,4,19),(13,4,1,88);
        UPDATE dbo.Orders SET billingAddress = 20, deliveryAddress = 10 WHERE id = 1;
        UPDATE dbo.Adjustments SET amount = 9 WHERE region = 10;
        INSERT dbo.Orders VALUES (4,10,30,15),(5,40,20,25);
        """;

    internal static readonly object?[][] AirportsBefore =
    [
        [1,1,null], [1,2,31],   [1,3,null],
        [2,1,0],    [2,2,null], [2,3,null],
        [3,1,null], [3,2,null], [3,3,9]
    ];

    internal static readonly object?[][] AirportsAfter =
    [
        [1,1,null], [1,2,31],   [1,3,null], [1,4,null],
        [2,1,0],    [2,2,null], [2,3,null], [2,4,null],
        [3,1,null], [3,2,null], [3,3,9],    [3,4,22],
        [4,1,null], [4,2,null], [4,3,null], [4,4,null]
    ];

    internal static readonly object?[][] AddressesBefore =
        [[10,60,0], [20,40,100], [30,0,null], [40,null,null]];
    internal static readonly object?[][] AddressesAfter =
        [[10,15,60], [20,100,65], [30,0,15], [40,25,null]];

    // The adjustment follows region in both columns. Missing plus a number is missing.
    internal static readonly object?[][] AdjustedBefore =
        [[10,67,7], [20,42,102], [30,3,null], [40,null,null]];
    internal static readonly object?[][] AdjustedAfter =
        [[10,24,69], [20,102,67], [30,3,18], [40,24,null]];

    // Both 2->1 (zero people) and 3->3 are served. Only off-diagonal pairs are possible.
    // Demand before: 2->3 (5), 3->1 (7), 3->2 (8 + 3).
    // Of four requested cross-border pairs only 1->3 (13) is served.
    // The six exclusive pairs contribute 100 + 50 + 25 + 5 + 7 + 11.
    // Two requests on 3->2. Eight individual requests, seven routes.
    internal static readonly object?[][] UnservedBefore = [[6,4,3,23, 4,1,7, 13,211,198, 211d/7,211d/8,211d/56,0,null]];
    // Demand after: 1->3 (13), 2->4 (19), 3->2 (8 + 3), 4->3 (17). No requests for 1->4 or 4->2.
    // Of six requested cross-border pairs, 3->1, 2->3 and 4->1 overlap (7 + 5 + 88).
    // The other seven contribute 100 + 50 + 25 + 70 + 13 + 19 + 11.
    internal static readonly object?[][] UnservedAfter = [[12,7,6,60, 6,3,10, 100,388,288, 388d/10,388d/11,388d/110,0,null]];
}
