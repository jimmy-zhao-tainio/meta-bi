using Meta.Integration;
using MetaDataType;
using MetaSchema;
using MetaTransform.Binding;
using MetaTransformScript;
using MetaTransformScript.Sql;
using Microsoft.Data.SqlClient;
using System.Data.Common;

[Trait("Category", "Integration")]
public sealed class TransformBindingExpressionTypeIntegrationTests
{
    // Expected contracts are SQL Server result types, independent of Binding.
    public static IEnumerable<object[]> Expressions()
    {
        yield return Case("SUM(s.Amount)", "decimal", null, 38, 2);
        yield return Case("AVG(s.Amount)", "decimal", null, 38, 6);
        yield return Case("AVG(s.Number)", "int");
        yield return Case("COUNT(*)", "int");
        yield return Case("COUNT_BIG(*)", "bigint");
        yield return Case("MIN(s.Amount)", "decimal", null, 7, 2);
        yield return Case("MAX(s.TextValue)", "nvarchar", 50);
        yield return Case("STDEV(s.Amount)", "float");
        yield return Case("s.Amount + s.Amount", "decimal", null, 8, 2);
        yield return Case("s.Amount - s.Amount", "decimal", null, 8, 2);
        yield return Case("s.Amount * s.Amount", "decimal", null, 15, 4);
        yield return Case("s.Amount / s.Amount", "decimal", null, 17, 10);
        yield return Case("s.Amount % s.Amount", "decimal", null, 7, 2);
        yield return Case("s.Amount + s.Number", "decimal", null, 13, 2);
        yield return Case("s.Amount + 1", "decimal", null, 8, 2);
        yield return Case("s.Amount + 1.0", "numeric", null, 8, 2);
        yield return Case("CONVERT(binary(2), 0x01) + CONVERT(binary(4), s.Number)", "binary", 6);
        yield return Case("CONVERT(varbinary(5000), s.Number) + CONVERT(binary(4000), 0x01)", "varbinary", 8000);
        yield return Case("CONVERT(binary(4), s.Number) + CONVERT(varbinary(max), s.TextValue)", "varbinary", -1);
        yield return Case("2147483648", "numeric", null, 10, 0);
        yield return Case(".25", "numeric", null, 2, 2);
        yield return Case("0.25", "numeric", null, 2, 2);
        yield return Case("-s.Amount", "decimal", null, 7, 2);
        yield return Case("SUM(s.Amount) / COUNT(*)", "decimal", null, 38, 6);
        yield return Case("CASE WHEN s.Number > 0 THEN s.Amount ELSE 0 END", "decimal", null, 7, 2);
        yield return Case("COALESCE(s.Amount, 0)", "decimal", null, 7, 2);
        yield return Case("COALESCE(NULL, s.Amount)", "decimal", null, 7, 2);
        yield return Case("NULLIF(s.Amount, 0)", "decimal", null, 7, 2);
        yield return Case("ISNULL(s.Amount, 0)", "decimal", null, 7, 2);
        yield return Case("ROUND(s.Amount, 1)", "decimal", null, 7, 2);
        yield return Case("SUBSTRING(s.TextValue, 1, 3)", "nvarchar", 3);
        yield return Case("s.TextValue + N'! '", "nvarchar", 52);
        yield return Case("CONCAT(s.TextValue, N'! ')", "nvarchar", 52);
        yield return Case("CONCAT('DHL', ',', 'BARIAN')", "varchar", 10);
        yield return Case("(SELECT MAX(t.Amount) FROM dbo.SourceRows t)", "decimal", null, 7, 2);
        yield return Case("CAST(s.Amount AS decimal(30,20)) * CAST(s.Amount AS decimal(30,20))", "decimal", null, 38, 17);
        yield return Case("CAST(s.Amount AS decimal(30,10)) * CAST(s.Amount AS decimal(30,10))", "decimal", null, 38, 6);
        yield return Case("CAST(s.Amount AS decimal(38,2)) + CAST(s.Amount AS decimal(38,2))", "decimal", null, 38, 2);
        yield return Case("SUM(s.Amount) - SUM(s.Amount)", "decimal", null, 38, 2);
        yield return Case("CAST(s.Amount AS decimal(38,37)) + CAST(s.Amount AS decimal(37,0))", "decimal", null, 38, 1);
        yield return Case("CAST(s.Amount AS decimal(38,38)) + CAST(s.Amount AS decimal(38,38))", "decimal", null, 38, 38);
        yield return Case("AVG(CAST(s.Amount AS numeric(7,2)))", "numeric", null, 38, 6);
        yield return Case("CASE WHEN s.Number > 0 THEN s.Amount ELSE s.Number END", "decimal", null, 12, 2);
        yield return Case("-CAST(s.Number AS tinyint)", "smallint");
        yield return Case("ROUND(CAST(s.Number AS real),1)", "float");
        yield return Case("ABS(CAST(s.Number AS real))", "float");
        yield return Case("ABS(CAST(s.Number AS smallmoney))", "money");
        yield return Case("CAST(s.TextValue AS varchar)", "varchar", 30);
        yield return Case("CAST(s.Amount AS decimal)", "decimal", null, 18, 0);
        yield return Case("CAST(s.Amount AS decimal(9))", "decimal", null, 9, 0);
        yield return Case("CAST(s.TextValue AS nvarchar(max))", "nvarchar", -1);
        yield return Case("SUBSTRING(CAST(s.TextValue AS nvarchar(max)),1,3)", "nvarchar", -1);
        yield return Case("CASE WHEN s.Number>0 THEN CAST(s.TextValue AS nchar(5)) ELSE CAST(s.TextValue AS varchar(4)) END", "nvarchar", 5);
        yield return Case("CASE WHEN s.Number>0 THEN CAST(s.TextValue AS char(3)) ELSE CAST(s.TextValue AS varchar(4)) END", "varchar", 4);
        yield return Case("COALESCE(CAST(s.TextValue AS nchar(5)),CAST(s.TextValue AS varchar(4)))", "nvarchar", 5);
        yield return Case("CASE WHEN s.Number>0 THEN CAST(s.TextValue AS nchar(5)) ELSE CAST(s.TextValue AS varchar(6000)) END", "nvarchar", 4000);
    }

    private static object[] Case(string sql, string type, int? length = null, int? precision = null, int? scale = null)
        => [sql, type, length!, precision!, scale!];

    [Fact]
    public void RemainingTypes_ResolveScalarContractsIndependentlyOfArgumentValidity()
    {
        const string sql = """
            SELECT IIF(s.Number = 1, FORMAT(s.Number, '00') + N'x', NULL) AS Label,
                   LEAD(DATETIMEFROMPARTS(2000,1,1,0,0,0,0)) OVER (ORDER BY s.Number) AS NextStamp,
                   LAG(s.TextValue,1,N'') OVER (ORDER BY s.Number) AS PreviousLabel,
                   s.OccurredAt + s.Number AS DaysLater, s.OccurredAt + '12:00' AS AtNoon,
                   CAST(s.OccurredAt AS date) + 1 AS InvalidDate, CAST(s.OccurredAt AS datetime2) + 1 AS InvalidStamp,
                   COALESCE(COALESCE(s.Number, YEAR(s.OccurredAt)), '-1') AS Code, NEWID() AS Token,
                   ISNULL(s.TextValue, dbo.Undeclared(s.Number)) AS Fallback,
                   ISNULL((NULL), s.Amount) AS Amount, ISNULL(NULL, dbo.Undeclared(s.Number)) AS UnknownValue,
                   REPLACE(CAST('a' AS varchar(5)), 'a', CAST(N'b' AS nvarchar(max))) AS Finite,
                   REPLACE(CAST('a' AS varchar(max)), N'a', 'b') AS Large
            FROM dbo.SourceRows s;
            """;
        using var fixture = new Fixture("", "int", sql: sql);
        var bound = fixture.Analyze();
        Assert.Empty(bound.Issues);
        var types = bound.TopLevelRowset!.Columns.Select(c => c.DataType).ToArray();
        string?[] expected = ["nvarchar", "datetime", "nvarchar", "datetime", "datetime", null, null,
            "int", "uniqueidentifier", "nvarchar", "decimal", null, "nvarchar", "nvarchar"];
        Assert.Equal(expected.Select(t => t is null ? null : fixture.TypeId(t)), types.Select(t => t?.MetaDataTypeId));
        Assert.Equal(4000, types[0]!.Length);
        Assert.True(types[0]!.IsNullable);
        Assert.True(types[1]!.IsNullable);
        Assert.Equal(50, types[2]!.Length);
        Assert.True(types[2]!.IsNullable);
        Assert.Null(types[9]!.IsNullable);
        Assert.Equal(2, types[10]!.Scale);
        Assert.Equal(4000, types[12]!.Length);
        Assert.Equal(-1, types[13]!.Length);
    }

    [Theory]
    [InlineData("MAX", "varchar", 25)]
    [InlineData("COUNT", "int", null)]
    public void RemainingTypes_ValuesAndPivotKeepGroupAndAggregateContracts(string aggregate, string result, int? length)
    {
        var sql = $"""
            SELECT p.GroupKey, p.A, p.B FROM
            (VALUES (1,'A',CAST(NULL AS varchar(25))), ('2','B','sample')) AS v(GroupKey,Kind,Cell)
            PIVOT ({aggregate}(Cell) FOR Kind IN ([A],[B])) AS p;
            """;
        using var fixture = new Fixture("", "int", sql: sql);
        var bound = fixture.Analyze();
        Assert.Empty(bound.Issues);
        var columns = Assert.Single(bound.Rowsets, r => r.DerivationKind == "Pivot").Columns;
        Assert.Equal(new[] { "GroupKey", "A", "B" }, columns.Select(c => c.Name));
        Assert.Equal(new[] { 0, 1, 2 }, columns.Select(c => c.Ordinal));
        Assert.Equal(3, columns.Select(c => c.Id).Distinct().Count());
        Assert.Equal(fixture.TypeId("int"), columns[0].DataType?.MetaDataTypeId);
        Assert.False(columns[0].DataType!.IsNullable);
        Assert.All(columns.Skip(1), c =>
        {
            Assert.Equal(fixture.TypeId(result), c.DataType?.MetaDataTypeId);
            Assert.Equal(length, c.DataType!.Length);
            Assert.True(c.DataType.IsNullable);
        });
    }

    [Fact]
    public void RemainingTypes_SavedFunctionContractsFlowThroughCorrelatedQueriesAndUnion()
    {
        const string sql = """
            SELECT (SELECT REPLACE(REPLACE(t.Token, CHAR(10), ''), 'x', dbo.Marker(s.Number))
                    FROM dbo.SampleParts(s.Number) AS t) AS Value
            FROM dbo.SourceRows AS s
            UNION ALL
            SELECT (SELECT MAX(v.Part) FROM (VALUES (dbo.Marker(s.Number)), ('abc'), (NULL)) AS v(Part))
            FROM dbo.SourceRows AS s;
            """;
        using var fixture = new Fixture("", "varchar", 8000, sql: sql, includeFunctions: true);
        var bound = fixture.Analyze();
        Assert.Empty(bound.Issues);
        var type = Assert.Single(bound.TopLevelRowset!.Columns).DataType;
        Assert.Equal(fixture.TypeId("varchar"), type?.MetaDataTypeId);
        Assert.Equal(8000, type!.Length);
        Assert.True(type.IsNullable);
        var values = Assert.Single(bound.Rowsets, r => r.DerivationKind == "InlineDerivedTable");
        Assert.Equal(12, Assert.Single(values.Columns).DataType?.Length);
        Assert.Single(fixture.Validate().Model.ValidationTargetColumnTypeExactList);
    }

    [Fact]
    public void OutputContract_CteNullFilterIsSpecificToTheAlias()
    {
        const string sql = """
            WITH c AS (SELECT v.n FROM (VALUES (CAST(NULL AS int)), (7)) AS v(n))
            SELECT a.n AS Filtered, b.n AS Unfiltered, a.*, b.*
            FROM c AS a CROSS JOIN c AS b WHERE a.n IS NOT NULL;
            """;
        using var fixture = new Fixture("", "int", sql: sql);
        var bound = fixture.Analyze();
        Assert.Empty(bound.Issues);
        var columns = bound.TopLevelRowset!.Columns;
        Assert.False(columns[0].DataType!.IsNullable);
        Assert.True(columns[1].DataType!.IsNullable);
        Assert.False(columns[2].DataType!.IsNullable);
        Assert.True(columns[3].DataType!.IsNullable);
    }

    [Theory]
    [InlineData("n")]
    [InlineData("v.n")]
    [InlineData("v.*")]
    public void OutputContract_CorrelatedColumnUsesNearestQueryScope(string reference)
    {
        var sql = $"""
            SELECT (SELECT (SELECT {reference}) FROM (VALUES (CAST('inner' AS varchar(9)))) AS v(n)) AS Value
            FROM (VALUES (1)) AS v(n);
            """;
        using var fixture = new Fixture("", "varchar", length: 9, sql: sql);
        Assert.Single(fixture.Validate().Model.ValidationTargetColumnTypeExactList);
    }

    [Fact]
    public void OutputContract_UnqualifiedStarCannotBorrowAnOuterFromClause()
    {
        using var fixture = new Fixture("", "int", sql: "SELECT (SELECT *) AS Value FROM (VALUES (1)) AS v(n);");
        Assert.Contains(fixture.Analyze().Issues, issue => issue.Code == "SelectStarRequiresLocalSource");
    }

    [Fact]
    public void OutputContract_DecimalMustFitOnBothSidesOfDecimalPoint()
    {
        using var overflow = new Fixture("CAST(99999 AS decimal(5,0))", "decimal", precision: 5, scale: 2);
        overflow.Validate(allowPartial: true);
        var saved = TransformBindingModels.LoadWorkspace(overflow.Output);
        var violation = Assert.Single(saved.TargetContractViolationList).AssessmentObservation;
        Assert.Equal("TargetColumnIntegralDigitsExceeded", violation.DiagnosticCode);
        Assert.Contains("decimal(5,0)", violation.Explanation);
        Assert.Contains("decimal(5,2)", violation.Explanation);
        Assert.Empty(saved.ValidationTargetColumnTypeExactList);

        using var fits = new Fixture("CAST(999 AS decimal(3,0))", "decimal", precision: 5, scale: 2);
        Assert.Single(fits.Validate().Model.ValidationTargetColumnTypeExactList);
    }

    [Fact]
    public void OutputContract_UnknownNullabilityProducesScopedCoverageForRequiredTarget()
    {
        const string expression = "ISNULL(CAST(NULL AS varchar(10)),LEFT(CAST(NULL AS varchar(10)),1))";
        using var required = new Fixture(expression, "varchar", length: 10, targetNullable: false);
        var type = Assert.Single(required.Analyze().TopLevelRowset!.Columns).DataType!;
        Assert.Equal(required.TypeId("varchar"), type.MetaDataTypeId);
        Assert.Null(type.IsNullable);
        Assert.Equal("TargetWriteNullabilityNotResolved",
            Assert.Throws<TransformBindingValidationException>(() => required.Validate()).Code);
        required.Validate(allowPartial: true);
        var saved = TransformBindingModels.LoadWorkspace(required.Output);
        var observation = Assert.Single(saved.ValidationLimitationList).AssessmentObservation;
        Assert.Equal("TargetWriteNullabilityNotResolved", observation.DiagnosticCode);
        Assert.NotNull(observation.MetaSchemaFieldId);
        Assert.NotNull(observation.MetaTransformScriptEntityId);
        Assert.Empty(saved.UnresolvedWriteTypeList);
        Assert.Empty(saved.TargetContractViolationList);
        Assert.Empty(saved.ValidationTargetColumnTypeExactList);

        using var optional = new Fixture(expression, "varchar", length: 10);
        Assert.Single(optional.Validate().Model.ValidationTargetColumnTypeExactList);

        using var narrow = new Fixture("", "varchar", length: 4, targetNullable: false,
            sql: $"INSERT INTO dbo.TargetRows (Value) VALUES ({expression});", importTarget: null);
        narrow.Validate(allowPartial: true);
        var write = TransformBindingModels.LoadWorkspace(narrow.Output);
        var limitation = Assert.Single(write.ValidationLimitationList).AssessmentObservation;
        var length = Assert.Single(write.TargetLengthExceededList);
        Assert.Equal("TargetWriteNullabilityNotResolved", limitation.DiagnosticCode);
        Assert.Equal(length.TargetContractViolation.AssessmentObservation.SiteId, limitation.SiteId);
        Assert.Equal(("10", "4"), (length.InferredLength, length.TargetLength));
    }

    [Theory]
    [InlineData("false", null)]
    [InlineData("true", "TargetColumnNullabilityConformanceMismatch")]
    [InlineData(null, "TargetWriteNullabilityNotResolved")]
    public void OutputContract_ViewUsesRecordedColumnNullability(string? nullable, string? error)
    {
        using var fixture = new Fixture("s.Number", "int", targetNullable: false, configureSource: source =>
        {
            var table = Assert.Single(source.TableList);
            source.TableList.Clear();
            source.ViewList.Add(new View { Id = table.Id, SchemaObject = table.SchemaObject });
            source.FieldList.Single(f => f.Name == "Number").IsNullable = nullable;
        });
        if (error is null)
            Assert.Single(fixture.Validate().Model.ValidationTargetColumnTypeExactList);
        else
            Assert.Equal(error, Assert.Throws<TransformBindingValidationException>(() => fixture.Validate()).Code);
    }

    [Fact]
    public void OutputContract_TemporalBranchesUsePrecedenceAndFractionalPrecision()
    {
        const string sql = """
            SELECT CAST(NULL AS date) AS d, CAST(NULL AS datetime2(2)) AS stamp,
                   CAST(NULL AS datetime) AS legacy, CAST(NULL AS time(4)) AS zoned
            UNION ALL
            SELECT CAST(NULL AS datetime), CAST(NULL AS datetime2(6)),
                   CAST(NULL AS datetime2(1)), CAST(NULL AS datetimeoffset(2));
            """;
        using var fixture = new Fixture("", "datetime", sql: sql);
        var bound = fixture.Analyze();
        Assert.Empty(bound.Issues);
        var types = bound.TopLevelRowset!.Columns.Select(c => c.DataType).ToArray();
        Assert.Equal(new[] { "datetime", "datetime2", "datetime2", "datetimeoffset" }.Select(fixture.TypeId),
            types.Select(t => t?.MetaDataTypeId));
        Assert.Equal(new int?[] { null, 6, 3, 4 }, types.Select(t => t!.Precision));
        using var incompatible = new Fixture("COALESCE(CAST(NULL AS time), CAST(NULL AS date))", "date");
        Assert.Null(Assert.Single(incompatible.Analyze().TopLevelRowset!.Columns).DataType);
    }

    [Fact]
    public void OutputContract_UnpivotPreservesInputAndGeneratedColumnContracts()
    {
        const string sql = """
            SELECT u.* FROM (SELECT s.Number AS id, s.TextValue AS x, CAST(NULL AS nvarchar(50)) AS y
                             FROM dbo.SourceRows AS s) AS v UNPIVOT (amount FOR label IN (x,y)) AS u;
            """;
        using var fixture = new Fixture("", "int", sql: sql, sourceNullable: false);
        var bound = fixture.Analyze();
        Assert.Empty(bound.Issues);
        var columns = bound.TopLevelRowset!.Columns;
        Assert.Equal(new[] { "id", "amount", "label" }, columns.Select(c => c.Name));
        Assert.Equal(new[] { "int", "nvarchar", "nvarchar" }.Select(fixture.TypeId), columns.Select(c => c.DataType?.MetaDataTypeId));
        Assert.Equal(new int?[] { null, 50, 128 }, columns.Select(c => c.DataType!.Length));
        Assert.False(columns[0].DataType!.IsNullable);
        Assert.True(columns[1].DataType!.IsNullable);
        Assert.True(columns[2].DataType!.IsNullable);
    }

    [Fact]
    public void OutputContract_UnpivotAcceptsSchemaColumnsAndRejectsConflictingWidths()
    {
        using var valid = new Fixture("", "int", sql:
            "SELECT cell AS Value FROM dbo.SourceRows UNPIVOT (cell FOR label IN (Number)) AS u;",
            sourceNullable: false, targetNullable: false);
        Assert.Single(valid.Validate().Model.ValidationTargetColumnTypeExactList);

        using var invalid = new Fixture("", "nvarchar", length: 50, sql:
            "SELECT cell AS Value FROM dbo.SourceRows UNPIVOT (cell FOR label IN (TextValue, RecordedText)) AS u;");
        var bound = invalid.Analyze();
        Assert.Contains(bound.Issues, issue => issue.Code == "UnpivotColumnTypeMismatch");
        Assert.Null(Assert.Single(bound.TopLevelRowset!.Columns).DataType);
    }

    [Theory]
    [InlineData("SELECT v.* FROM (VALUES (1, 2)) b(y,z) CROSS APPLY (SELECT u.* FROM (VALUES ('inside', b.z)) a(y,k) UNPIVOT (cell FOR label IN (b.y)) u) v")]
    [InlineData("WITH c AS (SELECT 1 AS y) SELECT u.* FROM (c AS a CROSS JOIN c AS b) UNPIVOT (cell FOR label IN (a.y)) u")]
    [InlineData("SELECT u.* FROM (VALUES (3)) b(y) CROSS APPLY (SELECT s.* FROM (VALUES ('inside')) a(x) UNPIVOT (y FOR label IN (b.y)) s) u")]
    [InlineData("SELECT u.* FROM (VALUES (3)) b(y) CROSS APPLY (SELECT s.* FROM (VALUES ('inside')) a(x) UNPIVOT (cell FOR y IN (b.y)) s) u")]
    public async Task UnpivotBinding_ConsumesOnlyTheResolvedColumnOccurrence(string sql)
    {
        await using var db = new SqlConnection("Server=.;Database=master;Integrated Security=true;TrustServerCertificate=true;Encrypt=false;Pooling=false");
        await db.OpenAsync();
        await using var cmd = new SqlCommand(sql, db);
        await using var reader = await cmd.ExecuteReaderAsync();
        Assert.True(await reader.ReadAsync());
        var native = reader.GetColumnSchema();

        using var fixture = new Fixture("", "int", sql: sql);
        var bound = fixture.Analyze();
        Assert.Empty(bound.Issues);
        var columns = bound.TopLevelRowset!.Columns;
        Assert.Equal(native.Select(c => c.ColumnName), columns.Select(c => c.Name));
        foreach (var (expected, actual) in native.Zip(columns))
        {
            var type = Assert.IsType<RuntimeColumnDataType>(actual.DataType);
            Assert.Equal(expected.ColumnOrdinal, actual.Ordinal);
            Assert.Equal(fixture.TypeId(expected.DataTypeName!), type.MetaDataTypeId);
            Assert.Equal(expected.DataType == typeof(string) ? expected.ColumnSize : null, type.Length);
            Assert.Equal(expected.AllowDBNull, type.IsNullable);
        }
    }

    [Theory]
    [InlineData("cell", "keep", "cell", "keep", 265)]
    [InlineData("keep", "label", "keep", "keep", 265)]
    [InlineData("x", "label", "x", "x", 265)]
    [InlineData("cell", "x", "cell", "x", 265)]
    [InlineData("both", "both", "keep", "both", 8156)]
    public async Task UnpivotBinding_NameCollisionIsOneScopedCoverageDiagnostic(
        string valueName, string labelName, string projectedName, string conflictingName, int sqlError)
    {
        var sql = $"SELECT u.{projectedName} AS Value FROM (VALUES (1, 2)) a(x,keep) UNPIVOT ({valueName} FOR {labelName} IN (a.x)) u";
        await using var db = new SqlConnection("Server=.;Database=master;Integrated Security=true;TrustServerCertificate=true;Encrypt=false;Pooling=false");
        await db.OpenAsync();
        await using var cmd = new SqlCommand(sql, db);
        var rejection = await Assert.ThrowsAsync<SqlException>(() => cmd.ExecuteScalarAsync());
        Assert.Contains(rejection.Errors.Cast<SqlError>(), error => error.Number == sqlError);

        using var fixture = new Fixture("", "int", sql: sql);
        fixture.Validate(allowPartial: true);
        var saved = TransformBindingModels.LoadWorkspace(fixture.Output);
        var observation = Assert.Single(saved.AssessmentObservationList);
        Assert.Same(observation, Assert.Single(saved.BindingLimitationList).AssessmentObservation);
        Assert.Equal("UnpivotOutputNameConflict", observation.DiagnosticCode);
        Assert.Contains($"'{conflictingName}'", observation.Explanation);
        var site = Assert.Single(fixture.LoadScript().UnpivotedTableReferenceList).TableReferenceWithAlias.TableReference.Id;
        Assert.Equal(site, observation.MetaTransformScriptEntityId);
        Assert.Empty(saved.TargetContractViolationList);
        Assert.Empty(saved.ValidationTargetColumnTypeExactList);
    }

    [Theory]
    [InlineData("SELECT COALESCE(CAST(NULL AS date), CAST(NULL AS time(4)), CAST(NULL AS datetime2(1))) AS Value")]
    [InlineData("SELECT v.n AS Value FROM (VALUES (CAST(NULL AS date)), (CAST(NULL AS time(4))), (CAST(NULL AS datetime2(1)))) AS v(n)")]
    [InlineData("SELECT CAST(NULL AS date) AS Value UNION ALL SELECT CAST(NULL AS time(4)) UNION ALL SELECT CAST(NULL AS datetime2(1))")]
    public async Task OutputContract_MultipleTemporalAlternativesAgreeWithSqlServer(string sql)
    {
        await using var db = new SqlConnection("Server=.;Database=master;Integrated Security=true;TrustServerCertificate=true;Encrypt=false;Pooling=false");
        await db.OpenAsync();
        await using var cmd = new SqlCommand("SELECT system_type_name FROM sys.dm_exec_describe_first_result_set(@sql, NULL, 0)", db);
        cmd.Parameters.AddWithValue("@sql", sql);
        Assert.Equal("datetime2(4)", await cmd.ExecuteScalarAsync());
        using var fixture = new Fixture("", "datetime2", precision: 4, sql: sql);
        var column = Assert.Single(fixture.Analyze().TopLevelRowset!.Columns);
        Assert.Equal(fixture.TypeId("datetime2"), column.DataType?.MetaDataTypeId);
        Assert.Equal(4, column.DataType!.Precision);
        Assert.Single(fixture.Validate().Model.ValidationTargetColumnTypeExactList);
    }

    [Fact]
    public void WriteNullability_NullTaggedBinaryPayloadCanBeHashedIntoARequiredField()
    {
        const string expression = """
            CONVERT(binary(32), HASHBYTES('SHA2_256',
                CASE WHEN s.TextValue IS NULL THEN CONVERT(varbinary(max), 0x00)
                     ELSE CONVERT(varbinary(max), 0x01)
                        + CONVERT(binary(4), DATALENGTH(CONVERT(varbinary(max), s.TextValue)))
                        + CONVERT(varbinary(max), s.TextValue) END))
            """;
        using var fixture = new Fixture(expression, "binary", length: 32, targetNullable: false);
        var type = Assert.Single(fixture.Analyze().TopLevelRowset!.Columns).DataType!;
        Assert.False(type.IsNullable);
        Assert.Single(fixture.Validate().Model.ValidationTargetColumnTypeExactList);
    }

    [Fact]
    public void WriteNullability_CaseFactsStayWithinTheBranchAndTheBoundOccurrence()
    {
        const string sql = """
            SELECT CASE WHEN a.Number IS NULL THEN 0 ELSE a.Number END AS Guarded,
                   CASE WHEN a.Number IS NOT NULL THEN a.Number ELSE 0 END AS Positive,
                   CASE WHEN a.Number IS NULL THEN 0 ELSE b.Number END AS OtherAlias,
                   CASE WHEN a.Number IS NULL AND a.Amount > 0 THEN 0 ELSE a.Number END AS NotGuaranteed,
                   CASE WHEN a.Number IS NOT NULL THEN a.Number END AS MissingElse,
                   CASE WHEN a.Number IS NULL THEN a.Number ELSE 0 END AS WrongBranch,
                   a.Number AS Outside
            FROM dbo.SourceRows a CROSS JOIN dbo.SourceRows b;
            """;
        using var fixture = new Fixture("", "int", sql: sql);
        var result = fixture.Analyze();
        Assert.Empty(result.Issues);
        Assert.Equal(new bool?[] { false, false, true, true, true, true, true },
            result.TopLevelRowset!.Columns.Select(c => c.DataType!.IsNullable));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void WriteNullability_DatePartUsesTheProjectedTemporalInput(bool filtered)
    {
        var sql = $"""
            SELECT CONVERT(int, DATEPART(quarter, d.EventDate)) AS Value
            FROM (SELECT DISTINCT CONVERT(date, s.OccurredAt) AS EventDate
                  FROM dbo.SourceRows s {(filtered ? "WHERE s.OccurredAt IS NOT NULL" : "")}) AS d;
            """;
        using var fixture = new Fixture("", "int", sql: sql, targetNullable: false);
        Assert.Equal(!filtered, Assert.Single(fixture.Analyze().TopLevelRowset!.Columns).DataType!.IsNullable);
        if (filtered)
            Assert.Single(fixture.Validate().Model.ValidationTargetColumnTypeExactList);
        else
            Assert.Equal("TargetColumnNullabilityConformanceMismatch",
                Assert.Throws<TransformBindingValidationException>(() => fixture.Validate()).Code);
    }

    [Fact]
    public void TemporalExpressions_PreservePrecedenceDatePartsAndFacets()
    {
        const string sql = """
            SELECT CASE WHEN s.Number = 1 THEN '20010101' ELSE DATEADD(day, 1, EOMONTH(s.OccurredAt)) END AS MonthEnd,
                   COALESCE(s.TextValue, DATEADD(second, 1, CAST(s.OccurredAt AS datetime2(4)))) AS Stamp,
                   DATEADD(day, 1, '20010101') AS Tomorrow,
                   DATEPART(hour, CONVERT(varchar, DATEADD(second, s.Number, '20010101'), 108)) AS HourNumber
            FROM dbo.SourceRows s;
            """;
        using var fixture = new Fixture("", "date", sql: sql);
        var bound = fixture.Analyze();
        Assert.Empty(bound.Issues);
        var types = bound.TopLevelRowset!.Columns.Select(c => c.DataType!).ToArray();
        Assert.Equal(new[] { "date", "datetime2", "datetime", "int" }.Select(fixture.TypeId), types.Select(t => t.MetaDataTypeId));
        Assert.Equal(4, types[1].Precision);
        Assert.All(types, t => Assert.True(t.IsNullable));
    }

    [Fact]
    public void XmlValue_UsesTheBoundReceiverAndDeclaredFacetsAcrossCtes()
    {
        const string sql = """
            WITH docs AS (SELECT CONVERT(xml, s.TextValue) AS Payload, s.TextValue FROM dbo.SourceRows s),
            extracted AS (SELECT Payload.value('(/item)[1]', 'varchar(50)') AS Label,
                                 d.Payload.value('(/item)[1]', 'decimal(12,3)') AS Amount, TextValue
                          FROM docs d)
            SELECT COALESCE(Label, CONVERT(varchar, TextValue)) AS Label, Amount,
                   dbo.value('(/item)[1]', 'varchar(50)') AS Other FROM extracted;
            """;
        using var fixture = new Fixture("", "varchar", sql: sql);
        var bound = fixture.Analyze();
        Assert.Empty(bound.Issues);
        var columns = bound.TopLevelRowset!.Columns;
        var label = Assert.IsType<RuntimeColumnDataType>(columns[0].DataType);
        Assert.Equal(fixture.TypeId("varchar"), label.MetaDataTypeId);
        Assert.Equal(50, label.Length);
        var amount = Assert.IsType<RuntimeColumnDataType>(columns[1].DataType);
        Assert.Equal(fixture.TypeId("decimal"), amount.MetaDataTypeId);
        Assert.Equal(12, amount.Precision);
        Assert.Equal(3, amount.Scale);
        Assert.True(amount.IsNullable);
        Assert.Null(columns[2].DataType);
    }

    [Fact]
    public void TryConversions_PropagateThroughApplyAndGroupingBeforeTargetValidation()
    {
        const string sql = """
            WITH stamps AS (
                SELECT a.Started, TRY_CAST(s.TextValue AS datetime) AS Ended FROM dbo.SourceRows s
                OUTER APPLY (SELECT TRY_CONVERT(datetime, LEFT(STUFF(s.TextValue, 4, 1, ' '), 23), 121) AS Started) a
            ), durations AS (
                SELECT COALESCE(DATEDIFF(minute, Started, Ended), NULL) AS Minutes FROM stamps
                GROUP BY Started, Ended
            )
            SELECT Minutes AS Value FROM durations;
            """;
        using var fixture = new Fixture("", "decimal", precision: 12, scale: 2, sql: sql, sourceNullable: false);
        var bound = fixture.Analyze();
        Assert.Empty(bound.Issues);
        var stamps = Assert.Single(bound.Rowsets, r => r.Columns.Count == 2 &&
            r.Columns[0].Name == "Started" && r.Columns[1].Name == "Ended" && r.DerivationKind == "Projection");
        Assert.All(stamps.Columns, c =>
        {
            Assert.Equal(fixture.TypeId("datetime"), c.DataType?.MetaDataTypeId);
            Assert.True(c.DataType!.IsNullable);
        });
        var duration = Assert.Single(bound.TopLevelRowset!.Columns).DataType;
        Assert.Equal(fixture.TypeId("int"), duration?.MetaDataTypeId);
        Assert.True(duration!.IsNullable);
        Assert.Equal("TargetColumnTypeConformanceMismatch", Assert.Throws<TransformBindingValidationException>(() => fixture.Validate()).Code);
    }

    [Theory]
    [MemberData(nameof(Expressions))]
    public void SavedWorkspaces_ResolveExactResultContractThroughSelectedCatalog(
        string expression, string type, int? length, int? precision, int? scale)
    {
        using var fixture = new Fixture(expression, type, length, precision, scale);
        var bound = fixture.Analyze();
        Assert.Empty(bound.Issues);
        var actual = Assert.Single(bound.TopLevelRowset!.Columns).DataType;
        Assert.NotNull(actual);
        Assert.Equal(fixture.TypeId(type), actual.MetaDataTypeId);
        Assert.Equal(length, actual.Length);
        Assert.Equal(precision, actual.Precision);
        Assert.Equal(scale, actual.Scale);
        var validated = fixture.Validate();
        Assert.Equal(0, validated.ErrorCount);
        Assert.Single(validated.Model.ValidationTargetColumnTypeExactList);
    }

    [Theory]
    [InlineData("dbo.UnknownFunction(s.Number)")]
    [InlineData("JSON_VALUE(s.TextValue, '$.value')")]
    public void UnresolvedOutputType_IsRejectedInsteadOfSilentlyValidated(string expression)
    {
        using var fixture = new Fixture(expression, "int");
        var error = Assert.Throws<TransformBindingValidationException>(() => fixture.Validate());
        Assert.Equal("TargetWriteValueTypeNotResolved", error.Code);
        Assert.Contains("Value", error.Message);
        Assert.Contains("TargetRows", error.Message);
        Assert.False(Directory.Exists(fixture.Output));
    }

    [Theory]
    [InlineData("WITH c AS (SELECT SUM(s.Amount) AS Value FROM dbo.SourceRows s) SELECT Value FROM c;", "decimal", null, 38, 2)]
    [InlineData("SELECT s.Amount AS Value FROM dbo.SourceRows s UNION ALL SELECT CAST(0 AS decimal(9,4)) FROM dbo.SourceRows t;", "decimal", null, 9, 4)]
    [InlineData("SELECT s.Amount AS Value FROM dbo.SourceRows s UNION ALL SELECT 0 FROM dbo.SourceRows t;", "decimal", null, 7, 2)]
    [InlineData("SELECT s.TextValue AS Value FROM dbo.SourceRows s UNION ALL SELECT CAST(N'x' AS nvarchar(20)) FROM dbo.SourceRows t;", "nvarchar", 50, null, null)]
    [InlineData("SELECT NULL AS Value FROM dbo.SourceRows s UNION ALL SELECT t.TextValue FROM dbo.SourceRows t;", "nvarchar", 50, null, null)]
    [InlineData("SELECT s.TextValue AS Value FROM dbo.SourceRows s UNION ALL SELECT CAST(t.TextValue AS date) FROM dbo.SourceRows t;", "date", null, null, null)]
    [InlineData("SELECT CAST(s.OccurredAt AS datetime2(3)) AS Value FROM dbo.SourceRows s UNION SELECT t.RecordedText FROM dbo.SourceRows t;", "datetime2", null, 3, null)]
    public void CteAndSetOperations_PreserveResultEvidence(string sql, string type, int? length, int? precision, int? scale)
    {
        using var fixture = new Fixture("", type, length, precision, scale, sql);
        var actual = Assert.Single(fixture.Analyze().TopLevelRowset!.Columns).DataType;
        Assert.NotNull(actual);
        Assert.Equal(fixture.TypeId(type), actual.MetaDataTypeId);
        Assert.Equal(length, actual.Length);
        Assert.Equal(precision, actual.Precision);
        Assert.Equal(scale, actual.Scale);
        Assert.Single(fixture.Validate().Model.ValidationTargetColumnTypeExactList);
    }

    [Theory]
    [InlineData("datetime", null)]
    [InlineData("nvarchar", "TargetColumnTypeConformanceMismatch")]
    public void UnionOfTimestampTextAndNull_BindsFromSourcesBeforeCheckingTarget(string targetType, string? expectedError)
    {
        const string sql = """
            WITH events AS (SELECT s.OccurredAt AS Value FROM dbo.SourceRows s)
            SELECT e.Value FROM events e
            UNION SELECT t.RecordedText FROM dbo.SourceRows t
            UNION SELECT NULL;
            """;
        using var fixture = new Fixture("", targetType, length: targetType == "nvarchar" ? 23 : null, sql: sql);
        var bound = fixture.Analyze();
        Assert.Empty(bound.Issues);
        var type = Assert.Single(bound.TopLevelRowset!.Columns).DataType;
        Assert.NotNull(type);
        Assert.Equal(fixture.TypeId("datetime"), type.MetaDataTypeId);
        Assert.True(type.IsNullable);
        Assert.Null(type.Length);
        if (expectedError is not null)
        {
            Assert.Equal(expectedError, Assert.Throws<TransformBindingValidationException>(() => fixture.Validate()).Code);
            return;
        }
        fixture.Validate();
        var saved = TransformBindingModels.LoadWorkspace(fixture.Output);
        var exact = Assert.Single(saved.ValidationTargetColumnTypeExactList);
        Assert.Equal(fixture.TypeId("datetime"), exact.SourceMetaDataTypeId);
        Assert.Equal(exact.SourceMetaDataTypeId, exact.TargetMetaDataTypeId);
    }

    [Theory]
    [InlineData(37, 2, "TargetColumnPrecisionConformanceMismatch")]
    [InlineData(38, 1, "TargetColumnScaleConformanceMismatch")]
    public void AggregateEvidence_RejectsInsufficientTargetFacets(int precision, int scale, string code)
    {
        using var fixture = new Fixture("SUM(s.Amount)", "decimal", precision: precision, scale: scale);
        var error = Assert.Throws<TransformBindingValidationException>(() => fixture.Validate());
        Assert.Equal(code, error.Code);
    }

    [Theory]
    [InlineData("CAST(SUM(s.Amount) AS decimal(38,2))")]
    [InlineData("CAST((SELECT MAX(t.Amount) FROM dbo.SourceRows t) AS decimal(38,2))")]
    [InlineData("ROUND(s.Amount, CAST(NULL AS int))")]
    public void ComputedExpressions_PreservePossibleNullResults(string expression)
    {
        using var fixture = new Fixture(expression, "decimal", precision: 38, scale: 2, sourceNullable: false, targetNullable: false);
        Assert.True(Assert.Single(fixture.Analyze().TopLevelRowset!.Columns).DataType!.IsNullable);
        Assert.Equal("TargetColumnNullabilityConformanceMismatch", Assert.Throws<TransformBindingValidationException>(() => fixture.Validate()).Code);
    }

    [Theory]
    [InlineData("INNER JOIN", "a", false)]
    [InlineData("INNER JOIN", "b", false)]
    [InlineData("LEFT JOIN", "a", false)]
    [InlineData("LEFT JOIN", "b", true)]
    [InlineData("RIGHT JOIN", "a", true)]
    [InlineData("RIGHT JOIN", "b", false)]
    [InlineData("FULL JOIN", "a", true)]
    [InlineData("FULL JOIN", "b", true)]
    public void JoinNullExtension_IsReflectedInDestinationValidation(string join, string side, bool nullable)
    {
        using var fixture = new Fixture("", "int", sql: $"SELECT {side}.Number AS Value FROM dbo.SourceRows a {join} dbo.SourceRows b ON a.Number=b.Number;", sourceNullable: false, targetNullable: false);
        Assert.Equal(nullable, Assert.Single(fixture.Analyze().TopLevelRowset!.Columns).DataType!.IsNullable);
        if (nullable)
            Assert.Equal("TargetColumnNullabilityConformanceMismatch", Assert.Throws<TransformBindingValidationException>(() => fixture.Validate()).Code);
        else
            Assert.Single(fixture.Validate().Model.ValidationTargetColumnTypeExactList);
    }

    [Theory]
    [InlineData("CROSS APPLY", false)]
    [InlineData("OUTER APPLY", true)]
    public void ApplyNullExtension_IsReflectedInDestinationValidation(string apply, bool nullable)
    {
        using var fixture = new Fixture("", "int", sql: $"SELECT b.Number AS Value FROM dbo.SourceRows a {apply} (SELECT t.Number FROM dbo.SourceRows t WHERE t.Number=a.Number) b;", sourceNullable: false, targetNullable: false);
        Assert.Equal(nullable, Assert.Single(fixture.Analyze().TopLevelRowset!.Columns).DataType!.IsNullable);
        if (nullable)
            Assert.Equal("TargetColumnNullabilityConformanceMismatch", Assert.Throws<TransformBindingValidationException>(() => fixture.Validate()).Code);
        else
            Assert.Single(fixture.Validate().Model.ValidationTargetColumnTypeExactList);
    }

    [Theory]
    [InlineData("s.Number", false)]
    [InlineData("ROLLUP(s.Number)", true)]
    [InlineData("CUBE(s.Number)", true)]
    [InlineData("GROUPING SETS ((s.Number), ())", true)]
    public void SubtotalGroupingKeys_CannotClaimTheSourceNotNullContract(string grouping, bool nullable)
    {
        using var fixture = new Fixture("", "int", sql: $"SELECT s.Number AS Value FROM dbo.SourceRows s GROUP BY {grouping};", sourceNullable: false, targetNullable: false);
        Assert.Equal(nullable, Assert.Single(fixture.Analyze().TopLevelRowset!.Columns).DataType!.IsNullable);
        if (nullable)
            Assert.Equal("TargetColumnNullabilityConformanceMismatch", Assert.Throws<TransformBindingValidationException>(() => fixture.Validate()).Code);
        else
            Assert.Single(fixture.Validate().Model.ValidationTargetColumnTypeExactList);
    }

    [Fact]
    public async Task ExpectedExpressionContracts_AgreeWithLiveSqlServerMetadata()
    {
        await using var connection = new SqlConnection("Server=.;Database=master;Integrated Security=true;TrustServerCertificate=true;Encrypt=false;Pooling=false");
        await connection.OpenAsync();
        var mismatches = new List<string>();
        foreach (var row in Expressions())
        {
            var sql = $"DECLARE @SourceRows TABLE(Amount decimal(7,2), Number int, TextValue nvarchar(50)); SELECT {((string)row[0]).Replace("dbo.SourceRows", "@SourceRows")} AS Value FROM @SourceRows s;";
            await using var command = new SqlCommand("SELECT system_type_name, error_message FROM sys.dm_exec_describe_first_result_set(@sql, NULL, 0)", connection);
            command.Parameters.AddWithValue("@sql", sql);
            await using var reader = await command.ExecuteReaderAsync();
            Assert.True(await reader.ReadAsync(), sql);
            Assert.True(reader.IsDBNull(1), reader.IsDBNull(1) ? sql : reader.GetString(1));
            var expected = row[2] is int n ? $"{row[1]}({(n == -1 ? "max" : n.ToString())})" : row[3] is int p ? $"{row[1]}({p},{row[4]})" : (string)row[1];
            if (expected != reader.GetString(0)) mismatches.Add($"{row[0]}: expected {expected}; SQL Server reports {reader.GetString(0)}");
        }
        Assert.True(mismatches.Count == 0, string.Join("\n", mismatches));
    }

    private sealed class Fixture : IDisposable
    {
        private readonly string root = Path.Combine(Path.GetTempPath(), "BindingExpressionTypes", Guid.NewGuid().ToString("N"));
        private readonly MetaDataTypeModel catalog = MetaDataTypeInstance.Create();
        public string Output => Path.Combine(root, "Binding");
        private string PathOf(string name) => Path.Combine(root, name);
        public string TypeId(string name) => catalog.DataTypeList.Single(t => t.Name == name && t.DataTypeSystem.Name == "SqlServer").Id;

        public Fixture(string expression, string type, int? length = null, int? precision = null, int? scale = null,
            string? sql = null, bool sourceNullable = true, bool targetNullable = true, bool includeFunctions = false,
            Action<MetaSchemaModel>? configureSource = null, string? importTarget = "dbo.TargetRows")
        {
            foreach (var t in catalog.DataTypeList) t.Id = "selected-" + Guid.NewGuid().ToString("N");
            catalog.DataTypeSystemList.Single(s => s.Name == "SqlServer").Id = "chosen-system";
            TypedWorkspaceModelMapper.Create(catalog, global::MetaDataType.Core.MetaDataTypeWorkspaceProvider.LoadContract(), new MetaDataTypeWorkspaceBinding(), PathOf("Catalog"), "xml");
            var source = Schema("SourceRows");
            AddField(source, "Amount", "decimal", null, 7, 2);
            AddField(source, "Number", "int");
            AddField(source, "TextValue", "nvarchar", 50);
            AddField(source, "OccurredAt", "datetime");
            AddField(source, "RecordedText", "nvarchar", 23);
            var target = Schema("TargetRows");
            AddField(target, "Value", type, length, precision, scale);
            foreach (var f in source.FieldList) f.IsNullable = sourceNullable ? "true" : "false";
            if (includeFunctions)
            {
                var schema = source.SchemaList.Single();
                var scalar = new SchemaObject { Id = "scalar", Name = "Marker", Schema = schema };
                var tvf = new SchemaObject { Id = "tvf", Name = "SampleParts", Schema = schema };
                source.SchemaObjectList.AddRange([scalar, tvf]);
                source.ScalarFunctionList.Add(new ScalarFunction { Id = scalar.Id, SchemaObject = scalar, ReturnMetaDataTypeId = TypeId("varchar"), ReturnLength = "12" });
                source.TableValuedFunctionList.Add(new TableValuedFunction { Id = tvf.Id, SchemaObject = tvf });
                var field = new Field { Id = "token", Name = "Token", SchemaObject = tvf, Ordinal = "1", MetaDataTypeId = TypeId("varchar"), IsNullable = "false" };
                source.FieldList.Add(field);
                source.FieldDataTypeDetailList.Add(new FieldDataTypeDetail { Id = "token-length", Field = field, Name = "Length", Value = "40" });
            }
            foreach (var f in target.FieldList) f.IsNullable = targetNullable ? "true" : "false";
            configureSource?.Invoke(source);
            MetaTransformScriptTestHelper.SaveXml(source, PathOf("Source"));
            MetaTransformScriptTestHelper.SaveXml(target, PathOf("Target"));
            new MetaTransformScriptSqlService().ImportFromSqlCodeToXmlWorkspaceAsync(
                sql ?? $"SELECT {expression} AS Value FROM dbo.SourceRows s;", importTarget, PathOf("Script"), "dbo.ExpressionType").GetAwaiter().GetResult();
        }

        public MetaTransformScriptModel LoadScript() =>
            TypedWorkspaceModelMapper.Load<MetaTransformScriptModel>(PathOf("Script"), new MetaTransformScriptWorkspaceBinding(), searchUpward: false);

        public TransformBindingResult Analyze()
        {
            var script = LoadScript();
            var source = TypedWorkspaceModelMapper.Load<MetaSchemaModel>(PathOf("Source"), new MetaSchemaWorkspaceBinding(), searchUpward: false);
            var selected = TypedWorkspaceModelMapper.Load<MetaDataTypeModel>(PathOf("Catalog"), new MetaDataTypeWorkspaceBinding(), searchUpward: false);
            return new TransformBindingService().BindTransform(script, script.TransformScriptList.Single(), source, selected);
        }

        public BindToWorkspaceResult Validate(bool allowPartial = false) => new TransformBindingWorkspaceService().BindValidatedToXmlWorkspace(
            PathOf("Script"), [PathOf("Source")], PathOf("Target"), "TestSystem", "dbo", Output,
            allowPartial: allowPartial, dataTypeWorkspacePath: PathOf("Catalog"));

        private static MetaSchemaModel Schema(string table)
        {
            var model = MetaSchemaModel.CreateEmpty();
            var system = new MetaSchema.System { Id = "system", Name = "TestSystem" };
            var schema = new Schema { Id = "schema", Name = "dbo", System = system };
            var obj = new SchemaObject { Id = table, Name = table, Schema = schema };
            model.SystemList.Add(system);
            model.SchemaList.Add(schema);
            model.SchemaObjectList.Add(obj);
            model.TableList.Add(new Table { Id = table, SchemaObject = obj });
            return model;
        }

        private void AddField(MetaSchemaModel model, string name, string type, int? length = null, int? precision = null, int? scale = null)
        {
            var field = new Field { Id = name, Name = name, Ordinal = (model.FieldList.Count + 1).ToString(), IsNullable = "true", MetaDataTypeId = TypeId(type), SchemaObject = model.SchemaObjectList.Single() };
            model.FieldList.Add(field);
            foreach (var (facet, value) in new[] { ("Length", length), ("Precision", precision), ("Scale", scale) })
                if (value.HasValue) model.FieldDataTypeDetailList.Add(new FieldDataTypeDetail { Id = name + facet, Field = field, Name = facet, Value = value.Value.ToString() });
        }

        public void Dispose() { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }
}
