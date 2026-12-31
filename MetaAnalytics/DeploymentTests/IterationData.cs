namespace MetaAnalytics.DeploymentTests;

internal static class IterationData
{
    internal const string InitialSql = """
        CREATE TABLE dbo.[Day] (DayKey int NOT NULL PRIMARY KEY, DayKey_Name nvarchar(32) NOT NULL);
        EXEC(N'CREATE VIEW dbo.BaselineDays AS SELECT DayKey, DayKey_Name FROM dbo.[Day]');
        CREATE TABLE dbo.Observations (
            id int NOT NULL CONSTRAINT PK_MetaBiBy20_Observations PRIMARY KEY,
            recorded int NOT NULL REFERENCES dbo.[Day](DayKey), amount bigint NOT NULL
        );
        INSERT dbo.[Day] VALUES (1,N'1'),(2,N'2');
        INSERT dbo.Observations VALUES (1,1,2),(2,2,7);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.[Day] TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.BaselineDays TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Observations TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Observations', N'PK') IS NULL
            THROW 51001, 'Missing iteration fixture key.', 1;
        UPDATE dbo.Observations SET amount = 8 WHERE id = 1;
        UPDATE dbo.Observations SET amount = 3 WHERE id = 2;
        """;

    // Both unions cover the same two identities. The day and baseline visits
    // intersect them with their own selections. Explicit transfer visits both.
    internal static object?[][] Members(bool changed) => changed
        ? [[1,2,11,16,11,2,11,16,11,11,11], [2,2,11,6,11,2,11,6,11,11,11]]
        : [[1,2,9,4,9,2,9,4,9,9,9], [2,2,9,14,9,2,9,14,9,9,9]];

    internal static object?[][] Selected(bool changed) => changed
        ? [[2,2,3,3,11,2,3,3,11,3,11]]
        : [[2,2,7,7,9,2,7,7,9,7,9]];

    internal static object?[][] Visits(bool changed) => changed
        ? [[1,16,11,11,16,16,16], [2,6,11,11,6,6,6]]
        : [[1,4,9,9,4,4,4], [2,14,9,9,14,14,14]];

    internal static object?[][] Matrix(bool changed) => changed
        ? [[1,1,8,0,16], [1,2,3,-5,16], [2,1,8,5,6], [2,2,3,0,6]]
        : [[1,1,2,0,4], [1,2,7,5,4], [2,1,2,-5,14], [2,2,7,0,14]];
}
