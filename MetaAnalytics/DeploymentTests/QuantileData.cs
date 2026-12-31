namespace MetaAnalytics.DeploymentTests;

internal static class QuantileData
{
    internal const string InitialSql = """
        CREATE TABLE dbo.Variate (
            DrawKey int NOT NULL CONSTRAINT PK_MetaBiBy20_Quantiles PRIMARY KEY,
            u float NOT NULL, centre float NOT NULL, spread float NOT NULL,
            DrawKey_Name AS CONVERT(nvarchar(32), DrawKey),
            u_Name AS CONVERT(nvarchar(32), u, 3),
            centre_Name AS CONVERT(nvarchar(32), centre, 3),
            spread_Name AS CONVERT(nvarchar(32), spread, 3)
        );
        CREATE TABLE dbo.Ledger (
            id int NOT NULL PRIMARY KEY, item int NOT NULL REFERENCES dbo.Variate(DrawKey)
        );
        INSERT dbo.Variate (DrawKey, u, centre, spread) VALUES
            (1, 0.5, 10, 2), (2, 0.025, 5, 2), (3, 0.8413447460685429, -3, 4),
            (4, 0.0013498980316300945, 10, 2), (5, 0, 10, 2), (6, 1, 10, 2),
            (7, 0.5, 10, 0);
        -- Park-Miller minimal standard, seed 1. Save the first two draws by key
        -- so a subsequent query can replay them without generating fresh values.
        DECLARE @state bigint = 1, @draw int = 9;
        WHILE @draw <= 10
        BEGIN
            SET @state = (16807 * @state) % 2147483647;
            INSERT dbo.Variate (DrawKey, u, centre, spread)
                VALUES (@draw, CONVERT(float, @state) / 2147483647, 1, 2);
            SET @draw += 1;
        END;
        INSERT dbo.Ledger (id, item) VALUES (1,4),(2,1),(3,2),(4,7),(5,5),(6,3),(7,6),(9,10),(10,9);

        CREATE USER [NT SERVICE\MSOLAP$TABULAR] FOR LOGIN [NT SERVICE\MSOLAP$TABULAR];
        CREATE USER [NT SERVICE\MSOLAP$MULTI] FOR LOGIN [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Variate TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        GRANT SELECT ON OBJECT::dbo.Ledger  TO [NT SERVICE\MSOLAP$TABULAR], [NT SERVICE\MSOLAP$MULTI];
        """;

    internal const string ChangeSql = """
        IF OBJECT_ID(N'dbo.PK_MetaBiBy20_Quantiles', N'PK') IS NULL
            THROW 51001, 'Missing quantile fixture key.', 1;
        UPDATE dbo.Variate SET u = 0.975 WHERE DrawKey = 2;
        UPDATE dbo.Variate SET centre = 7, spread = 0.5 WHERE DrawKey = 3;
        UPDATE dbo.Variate SET u = 0.9986501019683699 WHERE DrawKey = 4;
        UPDATE dbo.Variate SET spread = -1 WHERE DrawKey = 7;
        UPDATE dbo.Variate SET centre = 3, spread = 0.25 WHERE DrawKey = 10;
        INSERT dbo.Variate (DrawKey, u, centre, spread) VALUES (8, 0.000001, 0, 1);
        INSERT dbo.Ledger (id, item) VALUES (8, 8);
        """;

    // Independent normal table values. Draws 3 and 4 use the probabilities
    // at one and three standard deviations. Refresh changes the distribution
    // for the same draw in 3 and swaps tails for the same distribution in 4.
    private const double Z975 = 1.959963984540054;

    // Independent inverse values by bisection on [-5,5] with 50 decimal places.
    // Integrate exp(-t^2/2) term by term from 0 to z (192 terms), divide by
    // sqrt(2*pi) and add 1/2. Neither engine's quantile is used for the oracle.
    private const double U1 = 16807d / 2147483647, Z1 = -4.319296476408705;
    private const double U2 = 282475249d / 2147483647, Z2 = -1.119151349862364;

    internal static readonly object?[][] Before =
    [
        [1, .5, 0, 10, 10],
        [2, .025, -Z975, 5 - 2 * Z975, 5 + 2 * Z975],
        [3, .8413447460685429, 1, 1, -7],
        [4, .0013498980316300945, -3, 4, 16],
        [5, 0, null, null, null],
        [6, 1, null, null, null],
        [7, .5, 0, null, null],
        [9, U1, Z1, 1 + 2 * Z1, 1 - 2 * Z1],
        [10, U2, Z2, 1 + 2 * Z2, 1 - 2 * Z2]
    ];

    internal static readonly object?[][] After =
    [
        [1, .5, 0, 10, 10],
        [2, .975, Z975, 5 + 2 * Z975, 5 - 2 * Z975],
        [3, .8413447460685429, 1, 7.5, 6.5],
        [4, .9986501019683699, 3, 16, 4],
        [5, 0, null, null, null],
        [6, 1, null, null, null],
        [7, .5, 0, null, null],
        [8, .000001, -4.753424308822899, -4.753424308822899, 4.753424308822899],
        [9, U1, Z1, 1 + 2 * Z1, 1 - 2 * Z1],
        [10, U2, Z2, 3 + .25 * Z2, 3 - .25 * Z2]
    ];
}
