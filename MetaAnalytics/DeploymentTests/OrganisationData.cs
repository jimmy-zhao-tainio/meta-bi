namespace MetaAnalytics.DeploymentTests;

internal static class OrganisationData
{
    internal const string InitialSql = """
        CREATE TABLE dbo.Employee (
            EmployeeKey int NOT NULL CONSTRAINT PK_MetaBiBy20_Employee PRIMARY KEY,
            manager int NOT NULL,
            EmployeeKey_Name AS CONVERT(nvarchar(32), EmployeeKey),
            manager_Name AS CONVERT(nvarchar(32), manager)
        );
        CREATE TABLE dbo.Pay (
            id int NOT NULL PRIMARY KEY,
            employee int NOT NULL REFERENCES dbo.Employee(EmployeeKey),
            amount bigint NOT NULL
        );

        INSERT dbo.Employee (EmployeeKey,manager) VALUES
            (10,0),(20,10),(30,10),(40,30),(50,20),(60,50),(70,60),
            (80,0),(90,80),(100,90);
        INSERT dbo.Pay (id,employee,amount) VALUES
            (1,10,300),(2,20,90),(3,30,80),(4,40,0),(5,50,30),
            (6,50,15),(7,60,30),(8,80,400),(9,100,-12);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Employee TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Pay      TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Employee', N'PK') IS NULL
            THROW 51001, 'Missing organisation fixture key.', 1;
        UPDATE dbo.Employee SET manager = 90 WHERE EmployeeKey = 20;
        INSERT dbo.Employee (EmployeeKey,manager) VALUES (-110,90);
        UPDATE dbo.Pay SET amount = 18 WHERE id = 6;
        INSERT dbo.Pay (id,employee,amount) VALUES (10,-110,12);
        """;

    // Roots 10 and 80 have no peers. Employee 20's team earns 30 + 15 + 30.
    // Employee 40 earns zero, while 70 has no pay rows. Manager 90 has no pay either.
    internal static readonly object?[][] Before =
    [
        [10,6,0,0,245],
        [20,3,1,1,75],
        [30,1,1,1,0],
        [40,0,0,2,null],
        [50,2,0,2,30],
        [60,1,0,3,null],
        [70,0,0,4,null],
        [80,2,0,0,-12],
        [90,1,0,1,-12],
        [100,0,0,2,null]
    ];

    // Moving 20 also moves 50, 60 and 70. Under 90 the three direct reports
    // are -110, 20 and 100. Their combined pay is 12 + 90 - 12, plus 48 and 30 deeper down.
    internal static readonly object?[][] After =
    [
        [-110,0,2,2,null],
        [10,2,0,0,80],
        [20,3,2,2,78],
        [30,1,0,1,0],
        [40,0,0,2,null],
        [50,2,0,3,30],
        [60,1,0,4,null],
        [70,0,0,5,null],
        [80,7,0,0,168],
        [90,6,0,1,168],
        [100,0,2,2,null]
    ];

    // Employee, depth, manager key and pay, grandparent key, direct child
    // count and pay, grandchild count, sole direct child key.
    // The two children of 10 earn 90 + 80. The grandchildren are 40 and 50.
    // Both 60 and 80 have a single child with no payment. The child of 30 earns zero.
    internal static readonly object?[][] NavigationBefore =
    [
        [10,0,null,null,null,2,170,2,null],
        [20,1,10,300,null,1,45,1,50],
        [30,1,10,300,null,1,0,0,40],
        [40,2,30,80,10,0,null,0,null],
        [50,2,20,90,10,1,30,1,60],
        [60,3,50,45,20,1,null,0,70],
        [70,4,60,30,50,0,null,0,null],
        [80,0,null,null,null,1,null,1,90],
        [90,1,80,400,null,1,-12,0,100],
        [100,2,90,null,80,0,null,0,null]
    ];

    // Employee 80 now has three grandchildren but still just one child, 90.
    // Employee 90 has only one grandchild, 50, whose pay rose from 45 to 48.
    internal static readonly object?[][] NavigationAfter =
    [
        [-110,2,90,null,80,0,null,0,null],
        [10,0,null,null,null,1,80,1,30],
        [20,2,90,null,80,1,48,1,50],
        [30,1,10,300,null,1,0,0,40],
        [40,2,30,80,10,0,null,0,null],
        [50,3,20,90,90,1,30,1,60],
        [60,4,50,48,20,1,null,0,70],
        [70,5,60,30,50,0,null,0,null],
        [80,0,null,null,null,1,null,3,90],
        [90,1,80,400,null,3,90,1,null],
        [100,2,90,null,80,0,null,0,null]
    ];

    internal static readonly object?[][] TreeBefore =
    [
        [10,0,2], [20,1,1], [50,2,1], [60,3,1], [70,4,0], [30,1,1], [40,2,0],
        [80,0,1], [90,1,1], [100,2,0]
    ];

    internal static readonly object?[][] TreeAfter =
    [
        [10,0,1], [30,1,1], [40,2,0],
        [80,0,1], [90,1,3], [-110,2,0], [20,2,1], [50,3,1], [60,4,1], [70,5,0], [100,2,0]
    ];

    internal static readonly object?[][] Roots = [[10,300],[80,400]];

    // The top salaries open 80, 10 and 20. After the move, closed manager 90 hides 20 and its branch.
    internal static readonly object?[][] ExpandedBefore =
    [
        [10,0,2], [20,1,1], [50,2,1], [30,1,1],
        [80,0,1], [90,1,1]
    ];

    internal static readonly object?[][] ExpandedAfter =
    [
        [10,0,1], [30,1,1],
        [80,0,1], [90,1,3]
    ];
}
