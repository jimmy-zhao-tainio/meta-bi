namespace MetaAnalytics.DeploymentTests;

internal static class CatalogueFactsData
{
    // Both models import the same SQL Server catalog snapshots. The fixture
    // owns all three objects and both empty roles. No login joins either role.
    internal const string InitialSql = """
        CREATE TABLE dbo.Journals (
            id int NOT NULL CONSTRAINT PK_MetaBiBy20_Journals PRIMARY KEY CLUSTERED,
            amount int NOT NULL
        );
        CREATE TABLE dbo.Vouchers (
            id int NOT NULL CONSTRAINT PK_MetaBiBy20_Vouchers PRIMARY KEY CLUSTERED WITH (DATA_COMPRESSION = ROW),
            amount int NOT NULL
        );
        CREATE TABLE dbo.Closings (id int NOT NULL PRIMARY KEY CLUSTERED, amount int NOT NULL);
        INSERT dbo.Journals VALUES (1,20),(2,30),(3,50);
        INSERT dbo.Vouchers VALUES (1,60),(2,40);
        INSERT dbo.Closings VALUES (1,100);

        CREATE ROLE LedgerAudit AUTHORIZATION dbo;
        CREATE ROLE LedgerReview AUTHORIZATION dbo;
        GRANT SELECT ON OBJECT::dbo.Journals TO LedgerAudit, LedgerReview;
        GRANT SELECT, UPDATE ON OBJECT::dbo.Vouchers TO LedgerAudit;
        DENY SELECT ON OBJECT::dbo.Closings TO LedgerAudit;
        GRANT UPDATE ON OBJECT::dbo.Closings TO LedgerReview;

        EXEC(N'CREATE VIEW dbo.CatalogueAsset AS
            SELECT k.AssetKey, t.object_id, t.name AS title,
                   p.rows AS partitionRows, p.data_compression_desc AS compression,
                   CONVERT(nvarchar(32), k.AssetKey) AS AssetKey_Name, t.name AS title_Name,
                   CONVERT(nvarchar(32), p.rows) AS partitionRows_Name, p.data_compression_desc AS compression_Name
            FROM (VALUES (1,N''Journals''), (2,N''Vouchers''), (3,N''Closings'')) k(AssetKey, title)
            JOIN sys.tables t ON t.schema_id = SCHEMA_ID(N''dbo'') AND t.name = k.title
            JOIN sys.indexes i ON i.object_id = t.object_id AND i.is_primary_key = 1 AND i.type = 1
            JOIN sys.partitions p ON p.object_id = i.object_id AND p.index_id = i.index_id AND p.partition_number = 1');
        EXEC(N'CREATE VIEW dbo.CatalogueRole AS
            SELECT k.RoleKey, r.principal_id, r.name AS title,
                   CONVERT(nvarchar(32), k.RoleKey) AS RoleKey_Name, r.name AS title_Name
            FROM (VALUES (1,N''LedgerAudit''), (2,N''LedgerReview'')) k(RoleKey, title)
            JOIN sys.database_principals r ON r.type = ''R'' AND r.name = k.title');

        -- Restrict the catalog to object-level entries for the named roles and tables.
        -- These surrogate keys only join rows within a single catalog snapshot.
        EXEC(N'CREATE VIEW dbo.PermissionEntry AS
            SELECT CONVERT(int, ROW_NUMBER() OVER (ORDER BY a.AssetKey, r.RoleKey, p.type)) AS id,
                   a.AssetKey AS resource, r.RoleKey AS recipient,
                   CONVERT(int, DENSE_RANK() OVER (ORDER BY p.type, p.state)) AS kind,
                   p.permission_name AS operation, p.state_desc AS decision
            FROM sys.database_permissions p
            JOIN dbo.CatalogueAsset a ON a.object_id = p.major_id
            JOIN dbo.CatalogueRole r ON r.principal_id = p.grantee_principal_id
            WHERE p.class = 1 AND p.minor_id = 0');
        EXEC(N'CREATE VIEW dbo.PermissionKind AS
            SELECT DISTINCT kind AS KindKey, operation, decision, CONVERT(nvarchar(32), kind) AS KindKey_Name,
                   operation AS operation_Name, decision AS decision_Name
            FROM dbo.PermissionEntry');

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT VIEW DEFINITION ON OBJECT::dbo.Journals TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT VIEW DEFINITION ON OBJECT::dbo.Vouchers TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT VIEW DEFINITION ON OBJECT::dbo.Closings TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT VIEW DEFINITION ON ROLE::LedgerAudit TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT VIEW DEFINITION ON ROLE::LedgerReview TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.CatalogueAsset TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.CatalogueRole TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.PermissionEntry TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.PermissionKind TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string RebuildSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Journals', N'PK') IS NULL
            THROW 51001, 'Missing journals fixture key.', 1;
        SELECT id, amount INTO #original FROM dbo.Journals;
        ALTER INDEX PK_MetaBiBy20_Journals ON dbo.Journals REBUILD WITH (DATA_COMPRESSION = PAGE);
        IF EXISTS (SELECT id, amount FROM #original EXCEPT SELECT id, amount FROM dbo.Journals)
           OR EXISTS (SELECT id, amount FROM dbo.Journals EXCEPT SELECT id, amount FROM #original)
            THROW 51002, 'The rebuild changed the journal entries.', 1;
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Vouchers', N'PK') IS NULL
            THROW 51001, 'Missing vouchers fixture key.', 1;
        REVOKE SELECT ON OBJECT::dbo.Vouchers FROM LedgerAudit;
        GRANT SELECT ON OBJECT::dbo.Vouchers TO LedgerReview;
        """;

    // Journals starts with two readers. Vouchers has one reader who can
    // also update. Neither the denial nor the update on Closings grants a read.
    internal static readonly object?[][] Uncompressed =
    [
        [1,1,"Journals","LedgerAudit",3,"NONE",0,1,0,2],
        [1,2,"Journals","LedgerReview",3,"NONE",0,1,0,2],
        [2,1,"Vouchers","LedgerAudit",2,"ROW",1,1,1,1],
        [2,2,"Vouchers","LedgerReview",2,"ROW",1,0,0,1],
        [3,1,"Closings","LedgerAudit",1,"NONE",0,0,0,0],
        [3,2,"Closings","LedgerReview",1,"NONE",0,0,1,0]
    ];

    // Only the reported compression mode changes after the index rebuild.
    internal static readonly object?[][] Before =
    [
        [1,1,"Journals","LedgerAudit",3,"PAGE",1,1,0,2],
        [1,2,"Journals","LedgerReview",3,"PAGE",1,1,0,2],
        ..Uncompressed.Skip(2)
    ];

    // The Vouchers read grant moves, the writer and reader count stay fixed.
    internal static readonly object?[][] After =
    [
        Before[0], Before[1],
        [2,1,"Vouchers","LedgerAudit",2,"ROW",1,0,1,1],
        [2,2,"Vouchers","LedgerReview",2,"ROW",1,1,0,1],
        Before[4], Before[5]
    ];
}
