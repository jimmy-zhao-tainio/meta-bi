namespace MetaAnalytics.DeploymentTests;

internal static class NumbersData
{
    internal const string InitialSql = """
        CREATE TABLE dbo.Reading (
            ReadingKey int NOT NULL CONSTRAINT PK_MetaBiBy20_Numbers PRIMARY KEY,
            code int NOT NULL, maskBits int NOT NULL, distance int NOT NULL, radixBase int NOT NULL,
            units int NOT NULL, picks float NOT NULL, degrees int NOT NULL, ratio float NOT NULL,
            ReadingKey_Name AS CONVERT(nvarchar(32), ReadingKey),
            code_Name AS CONVERT(nvarchar(32), code),
            maskBits_Name AS CONVERT(nvarchar(32), maskBits),
            distance_Name AS CONVERT(nvarchar(32), distance),
            radixBase_Name AS CONVERT(nvarchar(32), radixBase),
            units_Name AS CONVERT(nvarchar(32), units),
            picks_Name AS CONVERT(nvarchar(32), picks, 3),
            degrees_Name AS CONVERT(nvarchar(32), degrees),
            ratio_Name AS CONVERT(nvarchar(32), ratio, 3)
        );
        CREATE TABLE dbo.LogEntry (
            id int NOT NULL PRIMARY KEY, reading int NOT NULL REFERENCES dbo.Reading(ReadingKey)
        );
        INSERT dbo.Reading (ReadingKey,code,maskBits,distance,radixBase,units,picks,degrees,ratio) VALUES
            (1,173,60,2,2,10,3,30,2),
            (2,240,255,-3,8,32,16,-90,0.5),
            (3,0,255,0,16,0,0,180,1),
            (4,-3,255,2,16,8,9,45,0),
            (5,7,7,0,3,5,2.5,0,3);
        INSERT dbo.LogEntry (id,reading) VALUES (1,2),(2,5),(3,4),(4,1),(5,3);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Reading TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.LogEntry TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Numbers', N'PK') IS NULL
            THROW 51001, 'Missing numbers fixture key.', 1;
        UPDATE dbo.Reading SET code = 255, maskBits = 129, distance = 1, radixBase = 16,
            picks = 7, degrees = 60, ratio = 4 WHERE ReadingKey = 1;
        UPDATE dbo.Reading SET code = 85, maskBits = 170, distance = -8, radixBase = 1,
            picks = 32, degrees = 270, ratio = 0.25 WHERE ReadingKey = 2;
        UPDATE dbo.Reading SET code = 256, maskBits = 16, distance = 1, radixBase = 2,
            units = 33, picks = 1, degrees = 0, ratio = -1 WHERE ReadingKey = 3;
        UPDATE dbo.Reading SET code = 31, maskBits = 31, distance = 9, radixBase = 2,
            picks = 2, degrees = 90, ratio = 3 WHERE ReadingKey = 4;
        UPDATE dbo.Reading SET code = 9, picks = 2, degrees = -30, ratio = 1 WHERE ReadingKey = 5;
        """;

    // Sample, masked byte, shifted byte, odd, original hex, shifted digits,
    // n choose k, sine, cosine, sinh(ln(ratio)). Angles use reference triangles.
    // AD & 3C = 2C, shifted twice gives B0. F0 shifted right three gives 36 octal.
    internal static readonly object?[][] Before =
    [
        [1,44,176,1,"AD","10110000",120,.5,Math.Sqrt(3)/2,.75],
        [2,240,30,0,"F0","36",601080390,-1,0,-.75],
        [3,0,0,0,"0","0",1,0,-1,0],
        [4,null,null,1,null,null,null,Math.Sqrt(2)/2,Math.Sqrt(2)/2,null],
        [5,7,7,1,"7","21",null,0,1,4d/3]
    ];

    // FF & 81 leaves the high and low bits. The high bit shifts out of the byte.
    // Choosing seven of ten items counts the same subsets as excluding three.
    internal static readonly object?[][] After =
    [
        [1,129,2,1,"FF","2",120,Math.Sqrt(3)/2,.5,1.875],
        [2,0,0,1,"55",null,1,-1,0,-1.875],
        [3,null,null,0,null,null,null,0,1,null],
        [4,31,null,1,"1F",null,28,1,0,4d/3],
        [5,1,1,1,"9","1",10,-.5,Math.Sqrt(3)/2,0]
    ];
}
