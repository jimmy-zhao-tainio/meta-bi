namespace MetaAnalytics.DeploymentTests;

internal static class CrosswalkData
{
    internal const string InitialSql = """
        CREATE TABLE dbo.Legacy (
            LegacyKey int NOT NULL CONSTRAINT PK_MetaBiBy20_Legacy PRIMARY KEY,
            parent int NOT NULL, [identity] int NOT NULL,
            LegacyKey_Name AS CONVERT(nvarchar(32), LegacyKey),
            parent_Name AS CONVERT(nvarchar(32), parent),
            identity_Name AS CONVERT(nvarchar(32), [identity])
        );
        CREATE TABLE dbo.Proposed (
            ProposedKey int NOT NULL PRIMARY KEY, parent int NOT NULL, [identity] int NOT NULL,
            ProposedKey_Name AS CONVERT(nvarchar(32), ProposedKey),
            parent_Name AS CONVERT(nvarchar(32), parent),
            identity_Name AS CONVERT(nvarchar(32), [identity])
        );
        CREATE TABLE dbo.Transfers (
            id int NOT NULL PRIMARY KEY,
            origin int NOT NULL REFERENCES dbo.Legacy(LegacyKey),
            destination int NOT NULL REFERENCES dbo.Proposed(ProposedKey)
        );
        INSERT dbo.Legacy (LegacyKey,parent,[identity]) VALUES (1,0,100),(2,1,200),(3,2,300),(4,1,400);
        INSERT dbo.Proposed (ProposedKey,parent,[identity]) VALUES (8,0,100),(5,8,200),(7,8,300),(6,7,500);
        INSERT dbo.Transfers VALUES (1,2,7);
        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Legacy TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Proposed TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Transfers TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Legacy', N'PK') IS NULL
            THROW 51001, 'Missing crosswalk fixture key.', 1;
        UPDATE dbo.Proposed SET parent = 5 WHERE ProposedKey = 7;
        UPDATE dbo.Proposed SET [identity] = 400 WHERE ProposedKey = 6;
        """;

    // Match on the stable identity. Unit 400 has no match until refresh.
    // The proposed fork 8 -> (5,7 -> 6) then becomes a chain 8 -> 5 -> 7 -> 6.
    internal static readonly object?[][] Before =
    [
        [1,8,0,0,3,3],[2,5,1,1,1,0],[3,7,2,1,0,1]
    ];
    internal static readonly object?[][] After =
    [
        [1,8,0,0,3,3],[2,5,1,1,1,2],[3,7,2,2,0,1],[4,6,1,3,0,0]
    ];
}
