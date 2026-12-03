namespace MetaTransformScript.Sql;

/// <summary>In these SQL calls the first argument names a unit and is outside column scope.</summary>
public static class SqlServerDatePart
{
    public static bool IsFunction(string? name) => name?.ToUpperInvariant() is
        "DATEADD" or "DATEDIFF" or "DATEDIFF_BIG" or "DATENAME" or "DATEPART" or "DATETRUNC" or "EXTRACT";

    private static readonly HashSet<string> Keywords = new(StringComparer.OrdinalIgnoreCase)
    {
        "YEAR", "YY", "YYYY", "QUARTER", "QQ", "Q", "MONTH", "MM", "M",
        "DAYOFYEAR", "DY", "Y", "DAY", "DD", "D", "WEEK", "WK", "WW",
        "WEEKDAY", "DW", "W", "HOUR", "HH", "MINUTE", "MI", "N",
        "SECOND", "SS", "S", "MILLISECOND", "MS", "MICROSECOND", "MCS",
        "NANOSECOND", "NS", "TZOFFSET", "TZ", "ISO_WEEK", "ISOWK", "ISOWW",
    };

    public static bool IsKeyword(string? name) => name is not null && Keywords.Contains(name);
}
