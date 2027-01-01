namespace MetaAnalytics.DeploymentTests;

internal static class FestivalData
{
    // Both references use the same physical catalogue. Multidimensional
    // reads the display name for a numeric key from its _Name column.
    internal const string InitialSql = """
        CREATE TABLE dbo.Movie (
            MovieID int NOT NULL PRIMARY KEY,
            Title nvarchar(96) NOT NULL,
            MovieID_Name AS Title
        );
        CREATE TABLE dbo.Screening (
            ScreeningID int NOT NULL CONSTRAINT PK_MetaBiBy20_Screening PRIMARY KEY,
            Feature int NOT NULL REFERENCES dbo.Movie(MovieID),
            Trailer int NOT NULL REFERENCES dbo.Movie(MovieID),
            Tickets bigint NOT NULL
        );
        INSERT dbo.Movie (MovieID, Title) VALUES
            (1,N'The Last Train to Paris'), (2,N'A Thief in the Orchestra'), (3,N'The Midnight Premiere');
        INSERT dbo.Screening VALUES (1,1,2,80), (2,2,3,4), (3,1,3,18), (4,2,1,30);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Movie TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Screening TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Screening', N'PK') IS NULL
            THROW 51001, 'Missing festival fixture key.', 1;
        UPDATE dbo.Screening SET Feature = 3, Trailer = 1, Tickets = 0 WHERE ScreeningID = 1;
        INSERT dbo.Screening VALUES (5,2,3,5);
        """;

    // Film 3 opens with no screenings as a feature. After refresh it has
    // a real zero, trailer 2 has no observations and (2,3) combines two.
    internal static object?[][] Features(bool changed) => changed
        ? [[1,18], [2,39], [3,0]]
        : [[1,98], [2,34], [3,null]];

    internal static object?[][] Trailers(bool changed) => changed
        ? [[1,30], [2,null], [3,27]]
        : [[1,30], [2,80], [3,22]];

    internal static object?[][] Matrix(bool changed) => changed
        ? [
            [1,1,null], [1,2,null], [1,3,18],
            [2,1,30],   [2,2,null], [2,3,9],
            [3,1,0],    [3,2,null], [3,3,null]
        ]
        : [
            [1,1,null], [1,2,80],   [1,3,18],
            [2,1,30],   [2,2,null], [2,3,4],
            [3,1,null], [3,2,null], [3,3,null]
        ];

    // Keep the feature fixed. Its total is empty for film 3 before
    // refresh and zero afterwards, so even the observed 0/0 is empty.
    internal static object?[][] Shares(bool changed) => changed
        ? [
            [1,1,null],   [1,2,null], [1,3,1],
            [2,1,30d/39], [2,2,null], [2,3,9d/39],
            [3,1,null],   [3,2,null], [3,3,null]
        ]
        : [
            [1,1,null],   [1,2,80d/98], [1,3,18d/98],
            [2,1,30d/34], [2,2,null],   [2,3,4d/34],
            [3,1,null],   [3,2,null],   [3,3,null]
        ];
}
