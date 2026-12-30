namespace MetaAnalytics.DeploymentTests;

internal static class ProposalData
{
    internal const string InitialSql = """
        CREATE TABLE dbo.[Year] (YearKey int NOT NULL PRIMARY KEY, YearKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Region (RegionKey int NOT NULL PRIMARY KEY, RegionKey_Name nvarchar(32) NOT NULL);
        CREATE TABLE dbo.Budget (
            id int NOT NULL CONSTRAINT PK_MetaBiBy20_Budget PRIMARY KEY,
            [year] int NOT NULL REFERENCES dbo.[Year](YearKey),
            region int NOT NULL REFERENCES dbo.Region(RegionKey),
            unitPrice bigint NOT NULL, units bigint NOT NULL, unitCost bigint NOT NULL,
            UNIQUE ([year], region)
        );
        INSERT dbo.[Year] VALUES (2025,N'2025'),(2026,N'2026');
        INSERT dbo.Region VALUES (1,N'1'),(2,N'2');
        INSERT dbo.Budget (id,[year],region,unitPrice,units,unitCost) VALUES
            (1,2025,1,20,10,5),(2,2025,2,13,7,13),
            (3,2026,1,9,15,16),(4,2026,2,23,18,8);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.[Year] TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Region TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Budget TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Budget', N'PK') IS NULL
            THROW 51001, 'Missing proposal fixture key.', 1;
        UPDATE dbo.Budget SET unitCost = 11 WHERE id = 1;
        UPDATE dbo.Budget SET units = 17 WHERE id = 2;
        UPDATE dbo.Budget SET unitPrice = 17 WHERE id = 3;
        INSERT dbo.[Year] VALUES (2027,N'2027');
        INSERT dbo.Budget (id,[year],region,unitPrice,units,unitCost) VALUES
            (5,2027,1,40,19,41),(6,2027,2,14,0,9);
        """;

    // At break-even in 2025, region 2 gains 0.65 per proposed unit.
    // In 2026 region 1 loses 6.55 on each of 16.8 units, deepening its loss.
    internal static readonly object?[][] Before =
    [
        [2025,1,150,179.2,29.2],      [2025,2,0,5.096,5.096],
        [2026,1,-105,-110.04,-5.04],  [2026,2,270,325.584,55.584]
    ];
    internal static readonly object?[][] ProposalBefore =
    [
        [2025,1,21,11.2],   [2025,2,13.65,7.84],
        [2026,1,9.45,16.8], [2026,2,24.15,20.16]
    ];

    // The cost correction changes profit at (2025,1) without changing the proposal.
    // In 2027 the price increase turns a loss into a gain in region 1. Region 2 sells zero units.
    internal static readonly object?[][] After =
    [
        [2025,1,90,112,22],        [2025,2,0,12.376,12.376],
        [2026,1,15,31.08,16.08],   [2026,2,270,325.584,55.584],
        [2027,1,-19,21.28,40.28],  [2027,2,0,0,0]
    ];
    internal static readonly object?[][] ProposalAfter =
    [
        [2025,1,21,11.2],    [2025,2,13.65,19.04],
        [2026,1,17.85,16.8], [2026,2,24.15,20.16],
        [2027,1,42,21.28],   [2027,2,14.7,0]
    ];
}
