namespace MetaAnalytics.DeploymentTests;

internal static class LabelsData
{
    internal const string InitialSql = """
        CREATE TABLE dbo.Customer (
            CustomerKey int NOT NULL CONSTRAINT PK_MetaBiBy20_Customer PRIMARY KEY,
            Surname nvarchar(64) NOT NULL, Born date NOT NULL, Suspended bit NOT NULL,
            CustomerKey_Name AS CONVERT(nvarchar(32), CustomerKey),
            Surname_Name AS Surname, Born_Name AS CONVERT(nvarchar(10), Born, 23),
            Suspended_Name AS CONVERT(nvarchar(32), Suspended)
        );
        CREATE TABLE dbo.Country (CountryKey int NOT NULL PRIMARY KEY, CountryKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Purchase (
            id int NOT NULL PRIMARY KEY,
            customer int NOT NULL REFERENCES dbo.Customer(CustomerKey),
            country int NOT NULL REFERENCES dbo.Country(CountryKey),
            units bigint NOT NULL, unitPrice float NOT NULL,
            UNIQUE (customer, country)
        );

        INSERT dbo.Customer (CustomerKey,Surname,Born,Suspended) VALUES
            (1,N'  de  Leon  ','2008-03-01',0),
            (2,N'  Åberg ','2008-03-02',0),
            (3,N'   O’connor  ','1990-08-25',1),
            (4,N' 李  tan ','2008-02-29',0);
        INSERT dbo.Country VALUES (1,N'1'),(2,N'2'),(3,N'3');
        INSERT dbo.Purchase (id,customer,country,units,unitPrice) VALUES
            (1,1,1,3,4.126), (2,1,2,4,2.013), (3,1,3,2,3.449),
            (4,2,1,0,9.101), (5,2,2,7,1.333), (6,2,3,1,4.125),
            (7,3,1,9,2.223), (8,3,2,2,6.982), (9,3,3,4,3.107),
            (10,4,1,3,9.114),(11,4,2,8,1.231),(12,4,3,6,4.101);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Customer TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Country  TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Purchase TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Customer', N'PK') IS NULL
            THROW 51001, 'Missing labels fixture key.', 1;
        UPDATE dbo.Customer SET Suspended = 1 WHERE CustomerKey = 1;
        UPDATE dbo.Customer SET Born = '2008-02-28' WHERE CustomerKey = 2;
        UPDATE dbo.Customer SET Suspended = 0 WHERE CustomerKey = 3;
        UPDATE dbo.Customer SET Surname = N' van  李  ', Born = '2008-12-01' WHERE CustomerKey = 4;
        UPDATE dbo.Purchase SET units = 4 WHERE id = 1;
        UPDATE dbo.Purchase SET units = 3, unitPrice = 1.119 WHERE id = 4;
        UPDATE dbo.Purchase SET units = -1 WHERE id = 6;
        UPDATE dbo.Purchase SET unitPrice = 4.003 WHERE id = 7;
        """;

    // On 1 March 2026 customers 1 and 4 turn 18. Customer 2 turns 18 tomorrow.
    // Customer 3 is suspended. Only countries 1 and 3 are permitted.
    internal static readonly object?[][] Before =
    [
        [1,1,"DE  LEON",18,12.38,1,"DE  LEON (18)"],
        [1,2,"DE  LEON",18,8.05,0,"DE  LEON (18)"],
        [1,3,"DE  LEON",18,6.90,1,"DE  LEON (18)"],
        [2,1,"ÅBERG",17,0,0,"ÅBERG (17)"],
        [2,2,"ÅBERG",17,9.33,0,"ÅBERG (17)"],
        [2,3,"ÅBERG",17,4.13,0,"ÅBERG (17)"],
        [3,1,"O’CONNOR",35,20.01,0,"O’CONNOR (35)"],
        [3,2,"O’CONNOR",35,13.96,0,"O’CONNOR (35)"],
        [3,3,"O’CONNOR",35,12.43,0,"O’CONNOR (35)"],
        [4,1,"李  TAN",18,27.34,1,"李  TAN (18)"],
        [4,2,"李  TAN",18,9.85,0,"李  TAN (18)"],
        [4,3,"李  TAN",18,24.61,1,"李  TAN (18)"]
    ];

    // The date corrections move customers 2 and 4 across the threshold in
    // opposite directions. Line 6 becomes a refund at the same half-cent price.
    internal static readonly object?[][] After =
    [
        [1,1,"DE  LEON",18,16.50,0,"DE  LEON (18)"],
        [1,2,"DE  LEON",18,8.05,0,"DE  LEON (18)"],
        [1,3,"DE  LEON",18,6.90,0,"DE  LEON (18)"],
        [2,1,"ÅBERG",18,3.36,1,"ÅBERG (18)"],
        [2,2,"ÅBERG",18,9.33,0,"ÅBERG (18)"],
        [2,3,"ÅBERG",18,-4.13,1,"ÅBERG (18)"],
        [3,1,"O’CONNOR",35,36.03,1,"O’CONNOR (35)"],
        [3,2,"O’CONNOR",35,13.96,0,"O’CONNOR (35)"],
        [3,3,"O’CONNOR",35,12.43,1,"O’CONNOR (35)"],
        [4,1,"VAN  李",17,27.34,0,"VAN  李 (17)"],
        [4,2,"VAN  李",17,9.85,0,"VAN  李 (17)"],
        [4,3,"VAN  李",17,24.61,0,"VAN  李 (17)"]
    ];
}
