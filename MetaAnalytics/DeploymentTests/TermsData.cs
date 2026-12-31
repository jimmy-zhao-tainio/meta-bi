namespace MetaAnalytics.DeploymentTests;

internal static class TermsData
{
    internal const string InitialSql = """
        CREATE TABLE dbo.Agreement (
            AgreementKey int NOT NULL CONSTRAINT PK_MetaBiBy20_Terms PRIMARY KEY,
            principal float NOT NULL, residual float NOT NULL, periods int NOT NULL,
            rate float NOT NULL, frequency int NOT NULL, coupon float NOT NULL,
            quote float NOT NULL, opened date NOT NULL, settled date NOT NULL,
            AgreementKey_Name AS CONVERT(nvarchar(32), AgreementKey),
            principal_Name AS CONVERT(nvarchar(32), principal, 3),
            residual_Name AS CONVERT(nvarchar(32), residual, 3),
            periods_Name AS CONVERT(nvarchar(32), periods),
            rate_Name AS CONVERT(nvarchar(32), rate, 3),
            frequency_Name AS CONVERT(nvarchar(32), frequency),
            coupon_Name AS CONVERT(nvarchar(32), coupon, 3),
            quote_Name AS CONVERT(nvarchar(32), quote, 3),
            opened_Name AS CONVERT(nvarchar(10), opened, 23),
            settled_Name AS CONVERT(nvarchar(10), settled, 23)
        );
        CREATE TABLE dbo.Ledger (
            id int NOT NULL PRIMARY KEY, contract int NOT NULL REFERENCES dbo.Agreement(AgreementKey)
        );
        INSERT dbo.Agreement (AgreementKey,principal,residual,periods,rate,frequency,coupon,quote,opened,settled) VALUES
            (1,2541,141,2,0.10,2,121,101.16,'2024-01-01','2024-03-14'),
            (2,1377,177,3,0,2,81,98.31,'2023-12-31','2024-12-30');
        INSERT dbo.Ledger (id,contract) VALUES (1,2),(2,1);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Agreement TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Ledger    TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Terms', N'PK') IS NULL
            THROW 51001, 'Missing terms fixture key.', 1;
        UPDATE dbo.Agreement SET settled = '2024-05-26', coupon = 60.5, quote = 99.01 WHERE AgreementKey = 1;
        UPDATE dbo.Agreement SET periods = 2, rate = 0.125, frequency = 4 WHERE AgreementKey = 2;
        """;

    // The geometric centre of the annual factors is 1.1 at first and
    // 1.1 * (9/8)^2 after refresh. A unit growth factor carries no term information.
    internal static object?[][] Growth(bool changed) =>
    [
        [1,.10,2,changed ? .3921875 : .10,Math.Log(.10),null],
        changed ? [2,.125,2,.3921875,Math.Log(.125),null] : [2,0,null,.10,null,0]
    ];

    // Deal, accrued, depreciation, payment, price, decimal quote, effective annual rate.
    // Deal 1 accrues 20% for 73 days. At maturity, 1464.1 * (1.1 + 1) repays
    // 2541 * 1.21. Discounted coupons of 110 and 100 add to redemption worth 2100.
    // Deal 2 has three equal principal payments and three undiscounted coupons.
    internal static readonly object?[][] Before =
    [
        [1,101.64,1200,1464.1,2310,101.5,.21],
        [2,0,400,459,1620,98.96875,0]
    ];

    // Deal 1 now accrues for 146 days. Deal 2 accrues 50% for 365 days.
    // Its two cash flows discount by 8/9 and 64/81, giving 72 + 64 + 1088.
    // The first payment leaves 1377 * 9/8 - 820.125 = 729 for the final period.
    internal static readonly object?[][] After =
    [
        [1,203.28,1200,1464.1,2205,99.03125,.21],
        [2,688.5,600,820.125,1224,98.96875,2465d/4096]
    ];
}
