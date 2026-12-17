using MetaDataQuality.Core.Rules;

namespace MetaConvert.DataQualityToSql;

public sealed partial class DataQualityToSqlConverter
{
    private static RuleSql CompileTableChange(TableRule rule, string source)
    {
        var id = "BusinessRule." + rule.Id;
        var (expectation, measurement, hash) = rule.Expectation switch
        {
            FixedTable table => (FixedExpectation(table, source), FixedTableSql(source, table.IgnoredColumns),
                HashReviewDefinition([nameof(FixedTable), id, source, .. table.IgnoredColumns])),
            RowCountChange count => (CountExpectation(count, source), RowCountSql(source),
                HashReviewDefinition([nameof(RowCountChange), id, source])),
            _ => throw new InvalidOperationException("Unsupported table comparison.")
        };
        var history = $"""
            SELECT TOP (20) RunId, CheckedAtUtc, ReferenceRunId, ReferenceRows, ObservedRows,
                   IsEstimate, RowDelta, ChangePercent, ContentChanged, AlarmLevel
            FROM [MetaDQ].dbo.TableChanges AS t
            WHERE SourceDatabaseName=DB_NAME() AND CandidateId={SqlString(id)}
              AND RuleObject COLLATE Latin1_General_100_BIN2={SqlString(source)}
              AND EXISTS (SELECT 1 FROM [MetaDQ].dbo.RunCheck AS c
                          WHERE c.RunId=t.RunId AND c.CandidateId=t.CandidateId AND c.ReviewDefinitionHash={SqlHash(hash)})
            ORDER BY RunId DESC;
            """;
        return new RuleSql(source, expectation, measurement, history, history, hash);
    }

    private static string FixedExpectation(FixedTable table, string source) =>
        table.IgnoredColumns.Count == 0 ? $"All rows and columns in {source} must match the fixed baseline."
            : $"Every row in {source} must match the fixed baseline, excluding {string.Join(", ", table.IgnoredColumns.Select(QuoteIdentifier))}.";

    private static string CountExpectation(RowCountChange count, string source)
    {
        var reference = count.Reference switch
        {
            CountReference.PreviousRefresh => "the previous successful whole-source count",
            CountReference.PreviousRun => "the previous successful count, including manual checks",
            CountReference.InitialCount => "the initial count",
            _ => throw new InvalidOperationException("Unknown row-count reference.")
        };
        var direction = count.CheckGrowth && count.CheckShrinkage ? "growth and shrinkage"
            : count.CheckGrowth ? "growth" : "shrinkage";
        return $"Monitor {direction} in {source} using estimated rows compared with {reference}.";
    }

    // Count each partition of the heap or clustered index exactly once. An
    // absent, unsupported or invisible table must never look like an empty one.
    private static string RowCountSql(string source) => $"""
        SELECT SUM(p.[rows]) AS ObservedRows, CAST(NULL AS binary(32)) AS ContentHash
        FROM sys.tables t JOIN sys.partitions p ON p.object_id=t.object_id
        WHERE t.object_id=OBJECT_ID({SqlString(source)}, N'U') AND p.index_id IN (0,1)
          AND t.is_memory_optimized=0 AND t.is_external=0
        GROUP BY t.object_id;
        """;

    // Frame each binary value with its length (-1 for NULL), then sort the
    // row digests. This preserves duplicates without requiring a stable key.
    private static string FixedTableSql(string source, IReadOnlyList<string> ignored)
    {
        var exclusions = ignored.Count == 0 ? "" : $"""
            INSERT @ignored SELECT column_id FROM sys.columns
            WHERE object_id=@id AND name IN ({string.Join(", ", ignored.Select(SqlString))});
            IF @@ROWCOUNT <> {ignored.Count}
                THROW 51000, N'An ignored column is missing or specified more than once. Check the names on the fixed-table rule.', 1;
            """;
        return $"""
            DECLARE @id int=OBJECT_ID({SqlString(source)}, N'U');
            IF @id IS NULL THROW 51000, N'Fixed table missing or inaccessible.', 1;
            DECLARE @ignored TABLE (column_id int PRIMARY KEY);
            {exclusions}

            DECLARE @fields nvarchar(max), @definition nvarchar(max), @unsupported int;
            SELECT @unsupported=MAX(CASE WHEN system_type_id NOT IN
                (36,40,41,42,43,48,52,56,58,59,60,61,62,104,106,108,122,127,165,167,173,175,189,231,239)
                OR encryption_type IS NOT NULL OR is_masked=1 THEN 1 ELSE 0 END),
                @fields=STRING_AGG(
                    CAST(N'ISNULL(CONVERT(binary(8), DATALENGTH(CONVERT(varbinary(max),' AS nvarchar(max))
                    + QUOTENAME(name) + N'))) + CONVERT(varbinary(max),' + QUOTENAME(name) + N'), 0xFFFFFFFFFFFFFFFF)',
                    N' + ') WITHIN GROUP (ORDER BY column_id),
                @definition=STRING_AGG(CONCAT(CAST(QUOTENAME(name) AS nvarchar(max)),N':',system_type_id,N':',
                    max_length,N':',precision,N':',scale),N',') WITHIN GROUP (ORDER BY column_id)
            FROM sys.columns WHERE object_id=@id AND column_id NOT IN (SELECT column_id FROM @ignored);
            IF @fields IS NULL THROW 51000, N'Keep at least one column in the fixed-table comparison.', 1;
            IF @unsupported=1 THROW 51000, N'Fixed table contains an unsupported, masked or encrypted column.', 1;
            DECLARE @sql nvarchar(max)=N'
                SELECT COUNT_BIG(*) AS ObservedRows,
                       HASHBYTES(''SHA2_256'', @definition + N''|'' + COALESCE(
                           STRING_AGG(CONVERT(varchar(max), RowHash, 2), '''') WITHIN GROUP (ORDER BY RowHash), '''')) AS ContentHash
                FROM (SELECT HASHBYTES(''SHA2_256'', ' + @fields + N') AS RowHash FROM ' + {SqlString(source)} + N') AS snapshot;';
            EXEC sys.sp_executesql @sql, N'@definition nvarchar(max)', @definition;
            """;
    }
}
