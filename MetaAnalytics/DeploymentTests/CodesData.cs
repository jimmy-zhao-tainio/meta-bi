namespace MetaAnalytics.DeploymentTests;

internal static class CodesData
{
    internal const string InitialSql = """
        CREATE TABLE dbo.Specimen (
            SpecimenKey int NOT NULL CONSTRAINT PK_MetaBiBy20_Codes PRIMARY KEY,
            digits nvarchar(32) NOT NULL, expected bigint NOT NULL,
            token nvarchar(32) NOT NULL, pattern nvarchar(32) NOT NULL, point int NOT NULL,
            SpecimenKey_Name AS CONVERT(nvarchar(32), SpecimenKey),
            digits_Name AS digits, expected_Name AS CONVERT(nvarchar(32), expected),
            token_Name AS token, pattern_Name AS pattern, point_Name AS CONVERT(nvarchar(32), point)
        );
        CREATE TABLE dbo.Entries (
            id int NOT NULL PRIMARY KEY, item int NOT NULL REFERENCES dbo.Specimen(SpecimenKey)
        );
        INSERT dbo.Specimen (SpecimenKey,digits,expected,token,pattern,point) VALUES
            (1,N'0042',42,N'Alpha',N'alpha',53),
            (2,N'-17',17,N'CAB*?',N'*?',65),
            (3,N'12x',12,N'Q',N'Q',127),
            (4,N'+0',0,N'Ångström',N'ng',48),
            (5,N'123456789012345',123456789012345,N'aBc',N'B',35);
        INSERT dbo.Entries VALUES (1,1),(2,2),(3,3),(4,4),(5,5);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Specimen TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Entries  TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Codes', N'PK') IS NULL
            THROW 51001, 'Missing codes fixture key.', 1;
        UPDATE dbo.Specimen SET digits = N' 42', pattern = N'A?', point = 126 WHERE SpecimenKey = 1;
        UPDATE dbo.Specimen SET digits = N'+00017', pattern = N'cab*?', point = 57 WHERE SpecimenKey = 2;
        UPDATE dbo.Specimen SET digits = N'12', point = 39 WHERE SpecimenKey = 3;
        UPDATE dbo.Specimen SET digits = N'1.5', pattern = N'ström', point = 31 WHERE SpecimenKey = 4;
        UPDATE dbo.Specimen SET digits = N'1234567890123456', pattern = N'b' WHERE SpecimenKey = 5;
        """;

    // The character at 127 or 31 is missing. In the other rows "5", "0"
    // and "9" parse, while "A", "#", "~" and the apostrophe do not.
    internal static readonly object?[][] DiagnosticBefore =
    [
        [1,5,0,0,5],[2,null,0,1,-1],[3,null,1,0,null],[4,0,0,0,0],[5,null,0,1,-1]
    ];
    internal static readonly object?[][] DiagnosticAfter =
    [
        [1,null,0,1,-1],[2,9,0,0,9],[3,null,0,1,-1],[4,null,1,0,null],[5,null,0,1,-1]
    ];

    // same compares exactly. find ignores case but reads punctuation literally,
    // so "alpha" starts at 1 in "Alpha" and "*?" at 4 in "CAB*?".
    // A malformed integer takes the fallback, while an absent character (127 or 31)
    // stays absent through conversion.
    internal static readonly object?[][] Before =
    [
        [1,42,1,42,0,1,1,65,"5",0,5],
        [2,-17,0,-17,0,0,4,67,"A",0,-1],
        [3,null,null,-1,1,1,1,81,null,1,null],
        [4,0,1,0,0,0,2,null,"0",0,0],
        [5,123456789012345L,1,123456789012345L,0,0,2,97,"#",0,-1]
    ];

    internal static readonly object?[][] After =
    [
        [1,null,null,-1,0,0,null,65,"~",1,-1],
        [2,17,1,17,0,1,1,67,"9",0,9],
        [3,12,1,12,1,1,1,81,"'",0,-1],
        [4,null,null,-1,0,0,4,null,null,1,null],
        [5,null,null,-1,0,0,2,97,"#",1,-1]
    ];
}
