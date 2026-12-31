namespace MetaAnalytics.DeploymentTests;

internal static class RoutingData
{
    // One unrelated log entry. The analyst matches labels, independently of past assignments.
    internal const string InitialSql = """
        CREATE TABLE dbo.Ticket (
            TicketKey int NOT NULL CONSTRAINT PK_MetaBiBy20_Ticket PRIMARY KEY,
            wanted nvarchar(32) NOT NULL,
            TicketKey_Name AS CONVERT(nvarchar(32), TicketKey), wanted_Name AS wanted
        );
        CREATE TABLE dbo.Desk (
            DeskKey int NOT NULL PRIMARY KEY, label nvarchar(32) NOT NULL, standby int NOT NULL,
            DeskKey_Name AS CONVERT(nvarchar(32), DeskKey), label_Name AS label,
            standby_Name AS CONVERT(nvarchar(32), standby)
        );
        CREATE TABLE dbo.Logbook (
            id int NOT NULL PRIMARY KEY,
            inquiry int NOT NULL REFERENCES dbo.Ticket(TicketKey),
            handled int NOT NULL REFERENCES dbo.Desk(DeskKey)
        );
        INSERT dbo.Ticket (TicketKey, wanted) VALUES
            (1,'Alpha'), (2,'Delta'), (3,'Beta'), (4,'Alpha'), (5,'Omega');
        INSERT dbo.Desk (DeskKey, label, standby) VALUES
            (10,'Alpha',0), (20,'Beta',0), (30,'Beta',0), (40,'General',1);
        INSERT dbo.Logbook (id, inquiry, handled) VALUES (1,1,20);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Ticket TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Desk TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Logbook TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Ticket', N'PK') IS NULL
            THROW 51001, 'Missing routing fixture key.', 1;
        UPDATE dbo.Desk SET label = 'Beta' WHERE DeskKey = 10;
        UPDATE dbo.Desk SET label = 'Delta' WHERE DeskKey = 20;
        UPDATE dbo.Desk SET label = 'Gamma' WHERE DeskKey = 30;
        UPDATE dbo.Desk SET label = 'Alpha', standby = 0 WHERE DeskKey = 40;
        INSERT dbo.Desk (DeskKey, label, standby) VALUES (25,'General',1), (50,'Alpha',0);
        """;

    // One output per ticket. Ambiguity stays unresolved. Only absence selects the reserve.
    internal static readonly object?[][] Before =
    [
        [1,1,10,10],[2,0,null,40],[3,2,null,null],[4,1,10,10],[5,0,null,40]
    ];
    internal static readonly object?[][] After =
    [
        [1,2,null,null],[2,1,20,20],[3,1,10,10],[4,2,null,null],[5,0,null,25]
    ];

    // All matching pairs. Two tickets request Alpha, each retaining every match.
    internal static readonly object?[][] PairsBefore =
    [
        [1,10,"Alpha"],[3,20,"Beta"],[3,30,"Beta"],[4,10,"Alpha"]
    ];
    internal static readonly object?[][] PairsAfter =
    [
        [1,40,"Alpha"],[1,50,"Alpha"],[2,20,"Delta"],[3,10,"Beta"],[4,40,"Alpha"],[4,50,"Alpha"]
    ];
}
