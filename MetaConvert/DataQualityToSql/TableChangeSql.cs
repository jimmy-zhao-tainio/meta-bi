using MetaDataQuality.Core.Rules;

namespace MetaConvert.DataQualityToSql;

public sealed partial class DataQualityToSqlConverter
{
    private static RuleSql CompileTableChange(TableRule rule, string source)
    {
        var fixedTable = rule.Expectation is FixedTable;
        var expectation = rule.Expectation is RowCountChange count
            ? CountExpectation(count, source)
            : $"All rows and columns in {source} must match the fixed baseline.";
        var history = $"""
            SELECT TOP (20) RunId, CheckedAtUtc, ReferenceRunId, ReferenceRows, ObservedRows,
                   IsEstimate, RowDelta, ChangePercent, ContentChanged, AlarmLevel
            FROM [MetaDQ].dbo.TableChanges
            WHERE SourceDatabaseName=DB_NAME() AND CandidateId={SqlString("BusinessRule." + rule.Id)}
              AND RuleObject COLLATE Latin1_General_100_BIN2={SqlString(source)}
              AND IsEstimate={(fixedTable ? 0 : 1)}
            ORDER BY RunId DESC;
            """;
        return new RuleSql(source, expectation, fixedTable ? FixedTableSql(source) : RowCountSql(source), history, history);
    }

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
    private static string FixedTableSql(string source) => $"""
        DECLARE @id int=OBJECT_ID({SqlString(source)}, N'U');
        IF @id IS NULL THROW 51000, N'Fixed table missing or inaccessible.', 1;
        IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id=@id AND
            (system_type_id NOT IN (36,40,41,42,43,48,52,56,58,59,60,61,62,104,106,108,122,127,165,167,173,175,189,231,239)
             OR encryption_type IS NOT NULL OR is_masked=1))
            THROW 51000, N'Fixed table contains an unsupported, masked or encrypted column.', 1;

        DECLARE @fields nvarchar(max), @definition nvarchar(max);
        SELECT @fields=STRING_AGG(
            CAST(N'ISNULL(CONVERT(binary(8), DATALENGTH(CONVERT(varbinary(max),' AS nvarchar(max))
            + QUOTENAME(name) + N'))) + CONVERT(varbinary(max),' + QUOTENAME(name) + N'), 0xFFFFFFFFFFFFFFFF)',
            N' + ') WITHIN GROUP (ORDER BY column_id),
            @definition=STRING_AGG(CONCAT(CAST(QUOTENAME(name) AS nvarchar(max)),N':',system_type_id,N':',
                max_length,N':',precision,N':',scale),N',') WITHIN GROUP (ORDER BY column_id)
        FROM sys.columns WHERE object_id=@id;
        DECLARE @sql nvarchar(max)=N'
            SELECT COUNT_BIG(*) AS ObservedRows,
                   HASHBYTES(''SHA2_256'', @definition + N''|'' + COALESCE(
                       STRING_AGG(CONVERT(varchar(max), RowHash, 2), '''') WITHIN GROUP (ORDER BY RowHash), '''')) AS ContentHash
            FROM (SELECT HASHBYTES(''SHA2_256'', ' + @fields + N') AS RowHash FROM ' + {SqlString(source)} + N') AS snapshot;';
        EXEC sys.sp_executesql @sql, N'@definition nvarchar(max)', @definition;
        """;
}
