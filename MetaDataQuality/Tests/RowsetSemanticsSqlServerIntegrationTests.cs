using System.Text.RegularExpressions;
using Meta.Integration;
using MetaConvert.DataQualityToSql;
using MetaDataQuality.Core;
using MetaSchema;
using MetaSchema.Core;
using MetaTransform.Binding;
using MetaTransformScript.Sql;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Tests;

[Trait("Category", "Integration")]
public sealed class RowsetSemanticsSqlServerIntegrationTests
{
    private const string Server = "Server=.;Integrated Security=true;TrustServerCertificate=true;Encrypt=false;Pooling=false";

    [Theory]
    [InlineData("ProjectedCode", false)]
    [InlineData("Code", false)]
    [InlineData("ProjectedCode", true)]
    public async Task DifferentPopulationsOfSamePhysicalTableDoNotProducePhysicalChecks(string outputColumn, bool leftOuter)
    {
        var rowsets = $"""
            WITH Allowed AS
            (
                SELECT s.RowId, CAST(s.Code AS int) AS {outputColumn}
                FROM dbo.SourceRows s
                JOIN dbo.SourceRows anchor ON anchor.RowId = s.RowId
                WHERE s.Population = 1
                UNION ALL
                SELECT s.RowId, CAST(s.Code AS int) AS {outputColumn}
                FROM dbo.SourceRows s
                WHERE s.Population = 2
            ),
            Incoming AS
            (
                SELECT s.RowId, CAST(s.Code AS int) AS {outputColumn}
                FROM dbo.SourceRows s
                WHERE s.Population = 3
            )
            """;

        await WithSqlServerAsync(async (connection, root) =>
        {
            var projection = leftOuter ? "a.RowId" : "i.RowId";
            var joinType = leftOuter ? "LEFT OUTER JOIN" : "INNER JOIN";
            var transformSql = $"""
                {rowsets}
                SELECT {projection}
                FROM Allowed a
                {joinType} Incoming i ON a.{outputColumn} = i.{outputColumn};
                """;
            Assert.Equal(leftOuter ? new[] { 1, 2 } : new[] { 11, 12 }, await ReadIntsAsync(connection, transformSql));

            // Independently establish the rows that an orphan check would need to return.
            var expectedOrphans = await ReadIntsAsync(connection, $"""
                {rowsets}
                SELECT i.RowId
                FROM Incoming i
                WHERE NOT EXISTS (SELECT 1 FROM Allowed a WHERE a.{outputColumn} = i.{outputColumn});
                """);
            Assert.Equal(new[] { 13 }, expectedOrphans);

            var model = await DiscoverAsync(root, transformSql);
            var workspace = Path.Combine(root, "quality");
            SaveQuality(model, workspace);
            model = TypedWorkspaceModelMapper.Load(workspace,
                new global::MetaDataQuality.MetaDataQualityWorkspaceBinding(), searchUpward: false);
            var occurrence = Assert.Single(model.JoinPatternOccurrenceList, row => string.IsNullOrEmpty(row.CteId));
            Assert.False(string.IsNullOrEmpty(occurrence.QualifiedJoinId));
            Assert.Null(occurrence.JoinPattern.UnsupportedReason);
            Assert.Same(occurrence, Assert.Single(model.RowsetJoinComparisonList).JoinPatternOccurrence);
            Assert.DoesNotContain(model.PhysicalJoinComparisonList, comparison => comparison.JoinPattern == occurrence.JoinPattern);
            Assert.DoesNotContain(model.CorpusRelationshipPatternOccurrenceLinkList, link => link.JoinPatternOccurrence == occurrence);
            Assert.DoesNotContain(model.CorpusColumnEquivalenceOccurrenceLinkList, link => link.JoinPatternOccurrence == occurrence);
            var candidates = model.DataQualityCandidateJoinPatternLinkList
                .Where(link => link.JoinPattern == occurrence.JoinPattern).Select(link => link.DataQualityCandidate).ToHashSet();
            var orphan = Assert.Single(model.JoinOrphanList, row => candidates.Contains(row.DataQualityCandidate)).DataQualityCandidate;
            Assert.Equal(CandidateStatuses.NonExecutable, Assert.Single(model.OutputDuplicateRiskList,
                row => candidates.Contains(row.DataQualityCandidate)).DataQualityCandidate.Status);
            var promotion = new MetaDataQualityPromotionService().Promote(model, [orphan.Id], false, []);
            Assert.Equal(1, promotion.TotalPromotedCount);
            var view = await DeploySingleCheckAsync(Materialize(model, root), connection);
            Assert.Equal(new[] { ($"i.{outputColumn}=9", 1L) }, await ReadDetailsAsync(connection, view));
        });
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task PhysicalJoinStillGeneratesAnOrphanCheckWithTheUnmatchedKey(bool useBindingDefaultSchema)
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            var schemaName = useBindingDefaultSchema ? "quality_source" : "dbo";
            if (useBindingDefaultSchema)
            {
                await ExecuteAsync(connection, "CREATE SCHEMA quality_source;");
                await ExecuteAsync(connection, """
                    SELECT Code INTO quality_source.AllowedCodes FROM dbo.AllowedCodes;
                    SELECT RowId, Code INTO quality_source.IncomingCodes FROM dbo.IncomingCodes;
                    INSERT dbo.AllowedCodes VALUES (9);
                    """);
            }

            var sourcePrefix = useBindingDefaultSchema ? string.Empty : "dbo.";
            var model = await DiscoverAsync(root, $"""
                SELECT i.RowId
                FROM {sourcePrefix}AllowedCodes a
                JOIN {sourcePrefix}IncomingCodes i ON a.Code = i.Code;
                """, schemaName);

            var orphan = Assert.Single(model.JoinOrphanList);
            var proof = Assert.Single(model.PhysicalJoinComparisonList);
            var key = Assert.Single(model.JoinPatternKeyPartList, part => part.JoinPattern == proof.JoinPattern);
            Assert.Equal($"Fixture.{schemaName}.AllowedCodes", key.FirstJoinInputObjectName);
            Assert.Equal(new[] { schemaName, "AllowedCodes" }, model.JoinPatternKeyPartInputObjectIdentifierPartList
                .Where(part => part.JoinPatternKeyPart == key && part.InputSide == "First")
                .OrderBy(part => part.Ordinal, StringComparer.Ordinal).Select(part => part.Value));
            var promoted = new MetaDataQualityPromotionService().Promote(model, [orphan.DataQualityCandidate.Id], false, []);
            Assert.Equal(1, promoted.PromotedThisRunCount);
            var artifact = Materialize(model, root);
            var deployedView = await DeploySingleCheckAsync(artifact, connection, schemaName);
            await using var command = new SqlCommand($"SELECT [KeyValues] FROM {deployedView};", connection);
            await using var reader = await command.ExecuteReaderAsync();
            Assert.True(await reader.ReadAsync());
            Assert.Equal("Code=9", reader.GetString(0));
            Assert.False(await reader.ReadAsync());
        });
    }

    [Fact]
    public async Task AggregateOutputWithThePhysicalColumnNameHasItsOwnPopulation()
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            const string grouped = "(SELECT MAX(s.RowId) AS RowId FROM dbo.SourceRows s GROUP BY s.Population)";
            var transform = $"SELECT i.RowId FROM {grouped} g JOIN dbo.IncomingCodes i ON g.RowId = i.RowId;";
            Assert.Equal(new[] { 13 }, await ReadIntsAsync(connection, transform));
            Assert.Equal(new[] { 11, 12 }, await ReadIntsAsync(connection,
                $"SELECT i.RowId FROM dbo.IncomingCodes i WHERE NOT EXISTS (SELECT 1 FROM {grouped} g WHERE g.RowId = i.RowId);"));
            Assert.Empty(await ReadIntsAsync(connection,
                "SELECT i.RowId FROM dbo.IncomingCodes i WHERE NOT EXISTS (SELECT 1 FROM dbo.SourceRows s WHERE s.RowId = i.RowId);"));

            var model = await DiscoverAsync(root, transform);
            Assert.Empty(model.PhysicalJoinComparisonList);
            Assert.Empty(model.CorpusRelationshipList);
            var candidate = Assert.Single(model.JoinOrphanList).DataQualityCandidate;
            new MetaDataQualityPromotionService().Promote(model, [candidate.Id], false, []);
            var view = await DeploySingleCheckAsync(Materialize(model, root), connection);
            Assert.Equal(new[] { ("i.RowId=11", 1L), ("i.RowId=12", 1L) }, await ReadDetailsAsync(connection, view));
        });
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task JoinedInputRetainsItsNullExtendedRowsAndCountsActualMatches(bool fanout)
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            await ExecuteAsync(connection, "INSERT dbo.SourceRows VALUES (14, '01', 1), (15, '9', 1);");
            var model = await DiscoverAsync(root, """
                WITH Versions AS (SELECT CAST(s.Code AS int) AS Code, s.Population AS P FROM dbo.SourceRows s)
                SELECT i.RowId FROM dbo.IncomingCodes i
                LEFT JOIN dbo.AllowedCodes a ON a.Code = i.Code
                LEFT JOIN Versions v ON v.Code = a.Code AND v.P = 1;
                """);
            var pattern = Assert.Single(model.RowsetJoinComparisonList).JoinPatternOccurrence.JoinPattern;
            var links = model.DataQualityCandidateJoinPatternLinkList.Where(link => link.JoinPattern == pattern)
                .Select(link => link.DataQualityCandidate).ToHashSet();
            var candidate = fanout
                ? Assert.Single(model.JoinMultiplicityExplosionList, row => links.Contains(row.DataQualityCandidate)).DataQualityCandidate
                : Assert.Single(model.OuterJoinNullExpansionList, row => links.Contains(row.DataQualityCandidate)).DataQualityCandidate;
            new MetaDataQualityPromotionService().Promote(model, [candidate.Id], false, []);
            var view = await DeploySingleCheckAsync(Materialize(model, root), connection);
            Assert.Equal(fanout ? new[] { ("a.Code=1", 2L) } : new[] { ("a.Code=2", 1L), ("a.Code=<NULL>", 1L) },
                await ReadDetailsAsync(connection, view));
        });
    }

    [Fact]
    public async Task RangeJoinReplaysDependentCtesAndTheirColumnLists()
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            var model = await DiscoverAsync(root, """
                WITH Codes(LimitValue) AS (SELECT a.Code FROM dbo.AllowedCodes a),
                Limits AS (SELECT c.LimitValue AS BoundValue FROM Codes c)
                SELECT i.RowId FROM Limits l
                JOIN dbo.IncomingCodes i ON l.BoundValue > i.Code;
                """);
            Assert.Empty(model.PhysicalJoinComparisonList);
            var orphan = Assert.Single(model.JoinOrphanList).DataQualityCandidate;
            new MetaDataQualityPromotionService().Promote(model, [orphan.Id], false, []);
            var view = await DeploySingleCheckAsync(Materialize(model, root), connection);
            Assert.Equal(new[] { ("i.Code=2", 1L), ("i.Code=9", 1L) }, await ReadDetailsAsync(connection, view));
        });
    }

    [Fact]
    public async Task GeneratedCheckPreservesSqlFunctionsInCteAndJoinPredicate()
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            await ExecuteAsync(connection, """
                UPDATE dbo.SourceRows SET Code = 'x ' WHERE RowId = 1;
                INSERT dbo.IncomingCodes VALUES (14, 4);
                """);
            const string sql = """
                WITH Allowed AS (SELECT DATALENGTH(s.Code) AS NumBytes FROM dbo.SourceRows s WHERE s.Population = 1)
                SELECT i.RowId FROM Allowed a JOIN dbo.IncomingCodes i ON a.NumBytes = SQRT(i.Code)
                    AND DATEADD(day, i.Code, CONVERT(date, '20260101', 112)) >= CONVERT(date, '20260101', 112);
                """;
            // The trailing space counts. Only the row with Code=4 matches the two-byte value.
            Assert.Equal(new[] { 14 }, await ReadIntsAsync(connection, sql));
            var model = await DiscoverAsync(root, sql);
            var orphan = Assert.Single(model.JoinOrphanList).DataQualityCandidate;
            Assert.True(CandidateStatuses.IsPending(orphan), orphan.NonExecutableReason);
            new MetaDataQualityPromotionService().Promote(model, [orphan.Id], false, []);
            var view = await DeploySingleCheckAsync(Materialize(model, root), connection);
            Assert.Equal(new[] { ("i.Code=1", 1L), ("i.Code=2", 1L), ("i.Code=9", 1L) },
                await ReadDetailsAsync(connection, view));
        });
    }

    [Theory]
    [InlineData("CURRENT_TIMESTAMP", "the clock")]
    [InlineData("SESSION_CONTEXT(N'BatchId')", "the calling session")]
    [InlineData("NEWID()", "a newly generated value")]
    [InlineData("DATEPART(weekday, CONVERT(date, '20260101', 112))", "first day of the week")]
    public async Task JoinDependingOnExecutionContextExplainsWhySqlWasSkipped(string expression, string reason)
    {
        await WithSqlServerAsync(async (_, root) =>
        {
            var model = await DiscoverAsync(root, $"""
                SELECT i.RowId FROM dbo.AllowedCodes a
                JOIN dbo.IncomingCodes i ON a.Code = i.Code AND {expression} IS NOT NULL;
                """);
            Assert.Empty(model.PhysicalJoinComparisonList);
            Assert.Empty(model.RowsetJoinComparisonList);
            var orphan = Assert.Single(model.JoinOrphanList).DataQualityCandidate;
            Assert.Equal(CandidateStatuses.NonExecutable, orphan.Status);
            Assert.Contains(reason, orphan.NonExecutableReason);
        });
    }

    private static async Task<(string, long)[]> ReadDetailsAsync(SqlConnection connection, string view)
    {
        await using var command = new SqlCommand($"SELECT KeyValues, SuspectCount FROM {view};", connection);
        await using var reader = await command.ExecuteReaderAsync();
        var rows = new List<(string, long)>();
        while (await reader.ReadAsync()) rows.Add((reader.GetString(0), reader.GetInt64(1)));
        return rows.OrderBy(row => row.Item1, StringComparer.Ordinal).ToArray();
    }

    private static async Task<global::MetaDataQuality.MetaDataQualityModel> DiscoverAsync(
        string root, string sql, string sourceSchemaName = "dbo")
    {
        var schema = MetaSchemaModel.CreateEmpty();
        var system = new MetaSchema.System { Id = "system", Name = "Fixture" };
        var dbo = new Schema { Id = "dbo", Name = "dbo", System = system };
        schema.SystemList.Add(system);
        schema.SchemaList.Add(dbo);
        AddTable(schema, dbo, "SourceRows", ("RowId", "int"), ("Code", "varchar"), ("Population", "int"));
        var physicalSchema = dbo;
        if (sourceSchemaName != "dbo")
        {
            physicalSchema = new Schema { Id = sourceSchemaName, Name = sourceSchemaName, System = system };
            schema.SchemaList.Add(physicalSchema);
        }
        AddTable(schema, physicalSchema, "AllowedCodes", ("Code", "int"));
        AddTable(schema, physicalSchema, "IncomingCodes", ("RowId", "int"), ("Code", "int"));
        AddTable(schema, dbo, "TargetRows", ("RowId", "int"));

        var schemaPath = Path.Combine(root, "schema");
        var transformPath = Path.Combine(root, "transform");
        var bindingPath = Path.Combine(root, "binding");
        TypedWorkspaceModelMapper.Create(schema, MetaSchemaModels.CreateMetaSchemaModel(),
            new MetaSchemaWorkspaceBinding(), schemaPath, "xml");
        await new MetaTransformScriptSqlService().ImportFromSqlCodeToXmlWorkspaceAsync(
            sql, "dbo.TargetRows", transformPath, "dbo.v_fixture");
        var binding = new TransformBindingWorkspaceService().BindValidatedToXmlWorkspace(
            transformPath, [schemaPath], schemaPath, "Fixture", sourceSchemaName, bindingPath);
        Assert.Equal(0, binding.ErrorCount);
        Assert.Single(binding.Model.ValidationList);

        var quality = new MetaDataQualityCandidateDiscoveryService().DiscoverFromTransformWorkspace(transformPath, bindingPath);
        Assert.Equal(1, quality.AnalyzedTransformScriptCount);
        return quality.Model;
    }

    private static void AddTable(MetaSchemaModel schema, Schema dbo, string name, params (string Name, string Type)[] columns)
    {
        var table = new SchemaObject { Id = name, Name = name, Schema = dbo };
        schema.SchemaObjectList.Add(table);
        schema.TableList.Add(new Table { Id = name, SchemaObject = table });
        for (var index = 0; index < columns.Length; index++)
        {
            var column = columns[index];
            var field = new Field
            {
                Id = $"{name}.{column.Name}",
                Name = column.Name,
                Ordinal = index.ToString(),
                SchemaObject = table,
                MetaDataTypeId = "sqlserver:type:" + column.Type,
                IsNullable = "false",
            };
            schema.FieldList.Add(field);
            if (column.Type == "varchar")
                schema.FieldDataTypeDetailList.Add(new FieldDataTypeDetail
                {
                    Id = field.Id + ".length",
                    Name = "Length",
                    Value = "8",
                    Field = field,
                });
        }
    }

    private static void SaveQuality(global::MetaDataQuality.MetaDataQualityModel model, string workspace)
    {
        TypedWorkspaceModelMapper.Create(model, MetaDataQualityModels.LoadContract(),
            new global::MetaDataQuality.MetaDataQualityWorkspaceBinding(), workspace, "xml");
    }

    private static DataQualityToSqlResult Materialize(global::MetaDataQuality.MetaDataQualityModel model, string root)
    {
        var workspace = Path.Combine(root, "promoted");
        SaveQuality(model, workspace);
        return new DataQualityToSqlConverter().Convert(workspace, Path.Combine(root, "sql"));
    }

    private static async Task<string> DeploySingleCheckAsync(
        DataQualityToSqlResult artifact, SqlConnection connection, string? expectedPhysicalSchema = null)
    {
        Assert.Equal(1, artifact.CandidateViewCount);
        var check = Assert.Single(Directory.EnumerateFiles(artifact.OutputPath, "*.sql"),
            file => Path.GetFileName(file) is not ("MetaDQ.Operational.sql" or "v_DataQualityReview.sql"));
        var sql = await File.ReadAllTextAsync(check);
        if (expectedPhysicalSchema is not null)
        {
            Assert.Contains($"[{expectedPhysicalSchema}].[AllowedCodes]", sql, StringComparison.Ordinal);
            Assert.Contains($"[{expectedPhysicalSchema}].[IncomingCodes]", sql, StringComparison.Ordinal);
            Assert.DoesNotContain("[Fixture].", sql, StringComparison.Ordinal);
        }
        foreach (var batch in Regex.Split(sql, @"(?m)^GO\s*$").Where(batch => !string.IsNullOrWhiteSpace(batch)))
            await ExecuteAsync(connection, batch);

        var view = Regex.Match(sql, @"CREATE OR ALTER VIEW (\[dq\]\.\[[^\]]+\])");
        Assert.True(view.Success, sql);
        return view.Groups[1].Value;
    }

    private static async Task WithSqlServerAsync(Func<SqlConnection, string, Task> test)
    {
        var suffix = Guid.NewGuid().ToString("N");
        var root = Path.Combine(Path.GetTempPath(), "MetaDataQuality.Tests", suffix);
        var database = "DqRowsets_" + suffix;
        await using var master = new SqlConnection($"{Server};Database=master");
        await master.OpenAsync();
        await ExecuteAsync(master, $"CREATE DATABASE [{database}];");
        try
        {
            await using var source = new SqlConnection($"{Server};Database={database}");
            await source.OpenAsync();
            await ExecuteAsync(source, """
                CREATE TABLE dbo.SourceRows (RowId int NOT NULL, Code varchar(8) NOT NULL, Population int NOT NULL);
                INSERT dbo.SourceRows VALUES (1, '01', 1), (2, '02', 2), (11, '1', 3), (12, '2', 3), (13, '9', 3);
                CREATE TABLE dbo.AllowedCodes (Code int NOT NULL);
                INSERT dbo.AllowedCodes VALUES (1), (2);
                CREATE TABLE dbo.IncomingCodes (RowId int NOT NULL, Code int NOT NULL);
                INSERT dbo.IncomingCodes VALUES (11, 1), (12, 2), (13, 9);
                """);
            await test(source, root);
        }
        finally
        {
            await ExecuteAsync(master, $"DROP DATABASE [{database}];");
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }

    private static async Task ExecuteAsync(SqlConnection connection, string sql)
    {
        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private static async Task<int[]> ReadIntsAsync(SqlConnection connection, string sql)
    {
        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();
        var rows = new List<int>();
        while (await reader.ReadAsync())
            rows.Add(reader.GetInt32(0));
        return rows.Order().ToArray();
    }
}
