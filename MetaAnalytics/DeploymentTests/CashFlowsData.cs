namespace MetaAnalytics.DeploymentTests;

internal static class CashFlowsData
{
    internal const string InitialSql = """
        CREATE TABLE dbo.Payment (
            PaymentKey int NOT NULL CONSTRAINT PK_MetaBiBy20_Payment PRIMARY KEY,
            [date] date NOT NULL, amount float NOT NULL,
            PaymentKey_Name AS CONVERT(nvarchar(32), PaymentKey),
            date_Name AS CONVERT(nvarchar(10), [date], 23),
            amount_Name AS CONVERT(nvarchar(32), amount, 3)
        );
        CREATE TABLE dbo.Posting (
            id int NOT NULL PRIMARY KEY, payment int NOT NULL UNIQUE REFERENCES dbo.Payment(PaymentKey)
        );

        INSERT dbo.Payment (PaymentKey,[date],amount) VALUES
            (1,'2023-08-31',-100),(2,'2024-08-30',230),(3,'2025-08-30',-132);
        INSERT dbo.Posting (id,payment) VALUES (1,2),(2,3),(3,1);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Payment TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Posting TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ToRepeatSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Payment', N'PK') IS NULL
            THROW 51001, 'Missing cash flows fixture key.', 1;
        UPDATE dbo.Payment SET amount = 220 WHERE PaymentKey = 2;
        UPDATE dbo.Payment SET amount = -121 WHERE PaymentKey = 3;
        """;

    internal const string ToNegativeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Payment', N'PK') IS NULL
            THROW 51001, 'Missing cash flows fixture key.', 1;
        DELETE FROM dbo.Posting WHERE payment = 3;
        DELETE FROM dbo.Payment WHERE PaymentKey = 3;
        UPDATE dbo.Payment SET [date] = '2024-02-29', amount = 90 WHERE PaymentKey = 2;
        """;

    internal const string ToInitialSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Payment', N'PK') IS NULL
            THROW 51001, 'Missing cash flows fixture key.', 1;
        UPDATE dbo.Payment SET [date] = '2024-08-30', amount = 44 WHERE PaymentKey = 2;
        INSERT dbo.Payment (PaymentKey,[date],amount) VALUES (3,'2025-08-30',72.6);
        INSERT dbo.Posting (id,payment) VALUES (2,3);
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Payment', N'PK') IS NULL
            THROW 51001, 'Missing cash flows fixture key.', 1;
        UPDATE dbo.Payment SET amount = 22 WHERE PaymentKey = 2;
        UPDATE dbo.Payment SET amount = 36.3 WHERE PaymentKey = 3;
        INSERT dbo.Payment (PaymentKey,[date],amount) VALUES (4,'2027-08-30',73.205);
        INSERT dbo.Posting (id,payment) VALUES (4,4);
        """;

    // PaymentKey orders the flows. Each complete 365-day year discounts by 50/53 at 6%.
    // With x = 1 + rate, the first two equations factor as (x - 1.1)(x - 1.2)
    // and (x - 1.1)². Only the repeated root gives a unique positive rate.
    internal static readonly object?[][] TwoRoots = [[-1400d/2809,2,null, -1400d/2809,2,null]];
    internal static readonly object?[][] RepeatRoot = [[-400d/2809,1,.1, -400d/2809,1,.1]];

    // Leap day is 182 days after the outlay. Value is -100 + 90 / 1.06^(182/365).
    // The sole rate, 0.9^(365/182) - 1, is negative.
    // The periodic reading keeps either sign. One interval gives 90/100 - 1.
    internal static readonly object?[][] Negative = [[-12.57729454908781,1,null, -800d/53,1,-.1]];

    // At 10%, receipts in years 1 and 2 discount to 40 and 60. After refresh
    // the receipts in years 1, 2 and 4 discount to 20, 30 and 50 respectively.
    // The fourth entry falls in period 3, even though its date is four years
    // after the outlay. Its periodic equation is 100x^3 - 22x^2 - 36.3x - 73.205 = 0.
    internal static readonly object?[][] Before = [[17200d/2809,1,.1, 17200d/2809,1,.1]];
    internal static readonly object?[][] After = [[87164600d/7890481,1,.1, 2162575d/148877,1,.1233072910359523]];
}
