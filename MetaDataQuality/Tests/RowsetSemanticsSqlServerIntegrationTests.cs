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

    [Fact]
    public async Task PatternReviewsReachOnlyTheTransformationsThatDepartFromTheUsualJoinOrFilter()
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            // Three LEFT joins in two views make the lookup optional. A fourth goes the other way.
            var views = Enumerable.Range(1, 30).Select(i =>
            {
                var from = i == 30 ? "dbo.AllowedCodes a LEFT JOIN dbo.SourceRows s"
                    : $"dbo.SourceRows s {(i <= 27 ? "INNER" : "LEFT")} JOIN dbo.AllowedCodes a";
                var select = $"SELECT s.RowId FROM {from} ON s.Code = a.Code WHERE s.Population = 1";
                return $"CREATE VIEW dbo.Regular{i} AS {select}{(i == 28 ? " UNION ALL " + select : "")};";
            }).Concat(Enumerable.Range(1, 7).Select(i =>
                $"CREATE VIEW dbo.Extra{i} AS SELECT s.RowId FROM dbo.SourceRows s INNER JOIN dbo.AllowedCodes a " +
                $"ON s.Code = a.Code AND s.RowId = a.Code{(i == 7 ? " WHERE s.Population = 1" : "")};"))
              .Concat(Enumerable.Range(1, 9).Select(i =>
                $"CREATE VIEW dbo.Optional{i} AS SELECT s.RowId FROM dbo.SourceRows s " +
                $"{(i == 9 ? "INNER" : "LEFT")} JOIN dbo.IncomingCodes r ON s.Code = r.Code;"));

            var scripts = new MetaTransformScriptSqlService().ImportFromSqlCode(string.Join("\nGO\n", views));
            var model = new MetaDataQualityCandidateDiscoveryService().Discover(scripts);
            var inner = Assert.Single(model.InnerJoinAgainstUsuallyOptionalRelationshipList).DataQualityCandidate;
            var left = Assert.Single(model.LeftJoinAgainstUsuallyMandatoryRelationshipList).DataQualityCandidate;
            var filter = Assert.Single(model.MissingCommonFilterList).DataQualityCandidate;
            CheckScope.Only(model, inner, left, filter);

            var store = await InstallCatalogAsync(Materialize(model, root), connection);
            await ExecuteAsync(connection, $"EXEC [{store}].dbo.Run @SourceDatabaseName=N'{connection.Database}', @EmitResults=0;");
            var expected = new[] { (inner.Id, "dbo.Optional9"), (left.Id, "dbo.Regular28"), (left.Id, "dbo.Regular29") }
                .Concat(Enumerable.Range(1, 6).Select(i => (filter.Id, $"dbo.Extra{i}")))
                .Order().ToArray();

            await AssertCheckScopeAsync(connection, store, "Generated pattern review", expected,
                _ => "Transform pattern identified");
            await using var command = new SqlCommand($"""
                SELECT CandidateId, TransformViews, OutlierOccurrenceCount, OutlierTransformCount,
                       EvidenceOccurrenceCount, EvidenceTransformCount FROM [{store}].dbo.FindingLog;
                """, connection);
            await using var reader = await command.ExecuteReaderAsync();
            var evidence = new Dictionary<string, (string Names, long Occurrences, long Transforms)>();
            while (await reader.ReadAsync())
            {
                evidence.Add(reader.GetString(0), (reader.GetString(1), reader.GetInt64(2), reader.GetInt64(3)));
                if (reader.GetString(0) == filter.Id)
                    Assert.Equal((1L, 7L), (reader.GetInt64(4), reader.GetInt64(5)));
            }
            Assert.Equal(3, evidence.Count);
            Assert.Equal(("dbo.Optional9", 1L, 1L), evidence[inner.Id]);
            Assert.Equal(("dbo.Regular28, dbo.Regular29", 3L, 2L), evidence[left.Id]);
            Assert.Equal(("dbo.Extra1, dbo.Extra2, dbo.Extra3, dbo.Extra4, dbo.Extra5, dbo.Extra6", 6L, 6L), evidence[filter.Id]);
        });
    }

    [Fact]
    public async Task ExplainDistinguishesMissingInvoiceReferencesFromUnusedAccounts()
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            await ExecuteAsync(connection, """
                CREATE TABLE dbo.Account (AccountId int);
                CREATE TABLE dbo.Invoice (AccountId int);
                INSERT dbo.Account VALUES (1),(2);
                INSERT dbo.Invoice VALUES (1),(3),(3);
                """);
            var model = DataQualityToSqlWeaveWitnessTests.CreateWitnessModel();
            var check = Assert.Single(model.ImpliedForeignKeyMissingReferenceList).DataQualityCandidate;
            var unique = Assert.Single(model.ImpliedUniqueKeyViolationList).DataQualityCandidate;
            CheckScope.Only(model, check, unique);

            var store = await InstallCatalogAsync(Materialize(model, root), connection);
            await ExecuteAsync(connection, $"EXEC [{store}].dbo.Run @SourceDatabaseName=N'{connection.Database}', @EmitResults=0;");
            await AssertCheckScopeAsync(connection, store, "Generated measurement",
                [(check.Id, "dbo.v_account_invoices_a"), (check.Id, "dbo.v_account_invoices_b"),
                 (unique.Id, "dbo.v_account_invoices_a"), (unique.Id, "dbo.v_account_invoices_b")],
                id => id == check.Id ? "Suspect rows found" : "No suspect rows");
            var notes = new Dictionary<string, string>();
            await using (var command = new SqlCommand($"EXEC [{store}].dbo.[Check] @RunId=1,@CheckNo=1,@ShowSql=1;", connection))
            await using (var reader = await command.ExecuteReaderAsync())
                while (await reader.ReadAsync()) notes.Add(reader.GetString(0), reader.GetString(1));

            // Both selected invoice-to-account comparisons count the same two invoice rows.
            // The reversed comparison would instead count one unused account.
            Assert.Equal("4 unmatched row occurrences across 2 join comparisons.", notes["Saved result"]);
            Assert.Contains("inferred reference", notes["What to do"]);
            foreach (var comparison in new[] { 1, 2 })
            {
                Assert.Equal("[dbo].[Invoice] (right)", notes[$"Checked input ({comparison})"]);
                Assert.Equal("[dbo].[Account] (left)", notes[$"Compared input ({comparison})"]);
                Assert.Equal("[dbo].[Account].[AccountId] = [dbo].[Invoice].[AccountId]", notes[$"Join condition ({comparison})"]);
                Assert.Equal(new[] { 1, 2 }, await ReadIntsAsync(connection, notes[$"Left input keys ({comparison})"]));
                Assert.Equal(new[] { 1, 3 }, await ReadIntsAsync(connection, notes[$"Right input keys ({comparison})"]));
            }
        });
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ExplainReturnsTypedCompositeKeysFromEachBoundJoinInput(bool useCtes)
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            await ExecuteAsync(connection, """
                DELETE dbo.IncomingCodes;
                DELETE dbo.SourceRows;
                INSERT dbo.IncomingCodes VALUES (1,10),(1,10),(2,20),(9,90);
                INSERT dbo.SourceRows VALUES (101,'10',1),(102,'20',3),(103,'99',3),(104,'10',1),(105,'30',4);
                """);
            const string left = "SELECT RowId, Code FROM dbo.IncomingCodes WHERE RowId <= 2";
            const string right = "SELECT Population AS KeyId, CAST(Code AS int) AS Code FROM dbo.SourceRows WHERE Population <= 3";
            const string predicate = "l.RowId = r.KeyId AND l.Code = r.Code";
            var sql = useCtes
                ? $"WITH Allowed AS ({left}), Incoming AS ({right}) SELECT l.RowId FROM Allowed l JOIN Incoming r ON {predicate};"
                : $"SELECT l.RowId FROM ({left}) l JOIN ({right}) r ON {predicate};";
            var model = await DiscoverAsync(root, sql);
            var candidate = Assert.Single(model.JoinOrphanList).DataQualityCandidate;
            CheckScope.Only(model, candidate);
            var store = await InstallCatalogAsync(Materialize(model, root), connection);
            await ExecuteAsync(connection, $"EXEC [{store}].dbo.Run @SourceDatabaseName=N'{connection.Database}', @EmitResults=0;");
            var notes = new Dictionary<string, string>();
            await using (var command = new SqlCommand($"EXEC [{store}].dbo.[Check] @RunId=1,@CheckNo=1,@Investigate=1;", connection))
            await using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync()) notes.Add(reader.GetString(0), reader.GetString(1));
                Assert.True(await reader.NextResultAsync()); // Existing evidence sample.
                Assert.False(await reader.NextResultAsync()); // Key lists are opt-in.
            }
            Assert.Equal("2 rows in r have no matching row in l.", notes["Saved result"]);
            Assert.Equal("r (right)", notes["Checked input"]);
            Assert.Equal("l (left)", notes["Compared input"]);
            Assert.Contains("[l].[RowId] = [r].[KeyId]", notes["Join condition"]);
            Assert.Contains("[l].[Code] = [r].[Code]", notes["Join condition"]);
            Assert.Contains("unreferenced by l", notes["What to do"]);
            Assert.Contains("missing lookup references", notes["What to do"]);
            async Task<(int, int)[]> ReadKeys(string topic)
            {
                using var command = new SqlCommand(notes[topic], connection);
                await using var reader = await command.ExecuteReaderAsync();
                Assert.Equal(2, reader.FieldCount);
                var keys = new List<(int, int)>();
                while (await reader.ReadAsync()) keys.Add((reader.GetInt32(0), reader.GetInt32(1)));
                return keys.ToArray();
            }
            Assert.Equal(new[] { (1, 10), (2, 20) }, await ReadKeys("Left input keys"));
            Assert.Equal(new[] { (1, 10), (3, 20), (3, 99) }, await ReadKeys("Right input keys"));
        });
    }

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
            Assert.Empty(model.OutputDuplicateRiskList);
            Assert.Contains(model.JoinMultiplicityExplosionList, row => candidates.Contains(row.DataQualityCandidate));
            CheckScope.Only(model, orphan);
            var view = await RegisterSingleCheckAsync(Materialize(model, root), connection);
            Assert.Equal(new[] { ($"i.{outputColumn}=9", 1L) }, await ReadDetailsAsync(connection, view));
            var store = connection.Database + "_Review";
            await ExecuteAsync(connection, $"EXEC [{store}].dbo.Run @SourceDatabaseName=N'{connection.Database}', @EmitResults=0;");
            await using var saved = new SqlCommand($"SELECT MeasurementSql FROM [{store}].dbo.RunCheck;", connection);
            var measurement = Assert.IsType<string>(await saved.ExecuteScalarAsync());
            Assert.StartsWith($"USE [{connection.Database}];\nWITH ", measurement, StringComparison.OrdinalIgnoreCase);
            await using var replay = new SqlCommand(measurement, connection);
            await using var result = await replay.ExecuteReaderAsync();
            Assert.True(await result.ReadAsync());
            Assert.Equal(1L, result.GetInt64(result.GetOrdinal("TotalSuspectCount")));
            Assert.Equal(orphan.Id, result.GetString(result.GetOrdinal("CandidateId")));
            Assert.False(await result.ReadAsync());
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
            CheckScope.Only(model, orphan.DataQualityCandidate);
            var artifact = Materialize(model, root);
            var deployedView = await RegisterSingleCheckAsync(artifact, connection, schemaName);
            await using var command = new SqlCommand(deployedView.Detail, connection);
            await using var reader = await command.ExecuteReaderAsync();
            Assert.True(await reader.ReadAsync());
            Assert.Equal("Code=9", reader.GetString(reader.GetOrdinal("KeyValues")));
            Assert.False(await reader.ReadAsync());
        });
    }

    [Fact]
    public async Task SchemaQualifiedSelfJoinKeepsBothOccurrencesThroughValidationAndMeasurement()
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            const string sql = """
                SELECT dbo.SourceRows.RowId
                FROM dbo.SourceRows
                JOIN dbo.SourceRows AS parent ON parent.RowId = dbo.SourceRows.Population;
                """;
            Assert.Equal(new[] { 1, 2 }, await ReadIntsAsync(connection, sql));

            var model = await DiscoverAsync(root, sql);
            var saved = TransformBindingModels.LoadWorkspace(Path.Combine(root, "binding"));
            var references = saved.ColumnReferenceList.Select(r => (r.TableSource.ExposedName, r.Column.Name))
                .OrderBy(r => r.ExposedName, StringComparer.Ordinal).ThenBy(r => r.Name, StringComparer.Ordinal);
            Assert.Equal(new[] { ("SourceRows", "Population"), ("SourceRows", "RowId"), ("parent", "RowId") }, references);
            Assert.All(saved.ColumnReferenceList, reference => Assert.Same(reference.TableSource.Rowset, reference.Column.Rowset));

            var orphan = Assert.Single(model.JoinOrphanList).DataQualityCandidate;
            CheckScope.Only(model, orphan);
            var check = await RegisterSingleCheckAsync(Materialize(model, root), connection);
            Assert.Equal(new[] { ("RowId=11", 1L), ("RowId=12", 1L), ("RowId=13", 1L) }, await ReadDetailsAsync(connection, check));
        });
    }

    [Fact]
    public async Task CaseVariedSelfJoinsKeepTheirThreeBoundOccurrences()
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            const string sql = """
                WITH tree AS (
                    SELECT DISTINCT a.RowId
                    FROM dbo.SourceRows a
                    LEFT JOIN dbo.SourceRows b ON a.Population = b.RowID
                    LEFT JOIN dbo.SourceRows c ON a.Code = c.RowID
                    LEFT JOIN dbo.SourceRows d ON a.RowId = d.RowID
                )
                SELECT t.RowId FROM tree t;
                """;
            Assert.Equal(new[] { 1, 2, 11, 12, 13 }, await ReadIntsAsync(connection, sql));
            var model = await DiscoverAsync(root, sql);
            Assert.Equal(3, model.JoinPatternOccurrenceList.Count);
            Assert.All(model.JoinPatternOccurrenceList, row => Assert.Null(row.JoinPattern.UnsupportedReason));
            Assert.Equal(3, model.JoinOrphanList.Count);
            Assert.Equal(3, model.JoinMultiplicityExplosionList.Count);
            Assert.Equal(3, model.OuterJoinNullExpansionList.Count);
            var checks = model.JoinOrphanList.Select(row => row.DataQualityCandidate)
                .Concat(model.JoinMultiplicityExplosionList.Select(row => row.DataQualityCandidate))
                .Concat(model.OuterJoinNullExpansionList.Select(row => row.DataQualityCandidate)).ToArray();
            Assert.Equal(9, checks.Length);
            CheckScope.Only(model, checks);
            var artifact = Materialize(model, root);
            Assert.Equal(9, artifact.CandidateViewCount);
            var store = await InstallCatalogAsync(artifact, connection);
            await ExecuteAsync(connection, $"EXEC [{store}].dbo.Run @SourceDatabaseName=N'{connection.Database}', @EmitResults=0;");
            var completed = await ReadIntsAsync(connection, $"""
                SELECT COUNT(*) FROM [{store}].dbo.RunCheck
                WHERE CompletedAtUtc IS NOT NULL AND ErrorMessage IS NULL;
                """);
            Assert.Equal(new[] { 9 }, completed);
        }, caseSensitive: false);
    }

    [Theory]
    [InlineData(false, false, "cODE")]
    [InlineData(false, true, "cODE")]
    [InlineData(true, false, "cODE")]
    [InlineData(true, true, "cODE")]
    [InlineData(true, false, "Code")]
    [InlineData(true, true, "Code")]
    public async Task BoundJoinChecksRetainTheAuthoredColumnSpelling(bool caseSensitive, bool filteredCte, string spelling)
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            var population = filteredCte ? "WITH eligible AS (SELECT Code FROM dbo.AllowedCodes WHERE Code = 1)" : "";
            var source = filteredCte ? "eligible" : "dbo.AllowedCodes";
            var sql = $"{population} SELECT i.RowId FROM {source} a JOIN dbo.IncomingCodes i ON a.{spelling} = i.Code;";
            var model = await DiscoverAsync(root, sql);
            Assert.Null(Assert.Single(model.JoinPatternOccurrenceList).JoinPattern.UnsupportedReason);
            Assert.Equal(filteredCte ? 0 : 1, model.PhysicalJoinComparisonList.Count);
            var orphan = Assert.Single(model.JoinOrphanList).DataQualityCandidate;
            CheckScope.Only(model, orphan);
            var check = await RegisterSingleCheckAsync(Materialize(model, root), connection);

            if (caseSensitive && spelling != "Code")
            {
                var originalError = await Assert.ThrowsAsync<SqlException>(() => ReadIntsAsync(connection, sql));
                Assert.Equal(207, originalError.Number);
                var checkError = await Assert.ThrowsAsync<SqlException>(() => ReadDetailsAsync(connection, check));
                Assert.Equal(originalError.Number, checkError.Number);
                return;
            }

            Assert.Equal(filteredCte ? new[] { 11 } : new[] { 11, 12 }, await ReadIntsAsync(connection, sql));
            Assert.Equal(filteredCte ? new[] { ("i.Code=2", 1L), ("i.Code=9", 1L) } : new[] { ("Code=9", 1L) },
                await ReadDetailsAsync(connection, check));
        }, caseSensitive);
    }

    [Fact]
    public async Task ExplicitCollationKeepsItsOwnComparisonAndMatchCounts()
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            await ExecuteAsync(connection, """
                DELETE dbo.SourceRows;
                INSERT dbo.SourceRows VALUES (1, 'a', 1), (2, 'A', 1);
                """);
            const string plain = "SELECT a.RowId FROM dbo.SourceRows a JOIN dbo.SourceRows b ON a.Code = b.Code";
            const string binary = "SELECT a.RowId FROM dbo.SourceRows a JOIN dbo.SourceRows b ON a.Code COLLATE Latin1_General_100_BIN2 = b.Code";
            Assert.Equal(new[] { 1, 1, 2, 2 }, await ReadIntsAsync(connection, plain));
            Assert.Equal(new[] { 1, 2 }, await ReadIntsAsync(connection, binary));

            var model = await DiscoverAsync(root, $"{plain} UNION ALL {binary};");
            Assert.Equal(2, model.JoinPatternList.Count);
            Assert.Single(model.PhysicalJoinComparisonList);
            var comparison = Assert.Single(model.RowsetJoinComparisonList);
            Assert.Contains("Latin1_General_100_BIN2", comparison.JoinConditionSql);
            var checks = model.DataQualityCandidateJoinPatternLinkList
                .Where(link => link.JoinPattern == comparison.JoinPatternOccurrence.JoinPattern)
                .Select(link => link.DataQualityCandidate).ToHashSet();
            var fanout = Assert.Single(model.JoinMultiplicityExplosionList, row => checks.Contains(row.DataQualityCandidate));
            CheckScope.Only(model, fanout.DataQualityCandidate);
            var check = await RegisterSingleCheckAsync(Materialize(model, root), connection);
            Assert.Contains("Latin1_General_100_BIN2", check.Detail);
            Assert.Empty(await ReadDetailsAsync(connection, check));
        }, caseSensitive: false);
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
            CheckScope.Only(model, candidate);
            var view = await RegisterSingleCheckAsync(Materialize(model, root), connection);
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
            CheckScope.Only(model, candidate);
            var view = await RegisterSingleCheckAsync(Materialize(model, root), connection);
            Assert.Equal(fanout ? new[] { ("a.Code=1", 2L) } : new[] { ("a.Code=2", 1L), ("a.Code=<NULL>", 1L) },
                await ReadDetailsAsync(connection, view));
        });
    }

    [Theory]
    [InlineData("EXISTS", "ExistsPredicate")]
    [InlineData("s.RowId IN", "InPredicate")]
    [InlineData("s.RowId = ANY", "SubqueryComparisonPredicate")]
    public async Task PredicateSubqueryKeepsTheInnerJoinSeparateFromTheOuterFilter(string test, string path)
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            var sql = $"""
                SELECT s.RowId FROM dbo.SourceRows s
                WHERE s.Population = 3 AND {test} (
                    SELECT i.RowId FROM dbo.AllowedCodes a JOIN dbo.IncomingCodes i ON a.Code = i.Code
                    WHERE i.RowId = s.RowId
                );
                """;
            Assert.Equal(new[] { 11, 12 }, await ReadIntsAsync(connection, sql));
            var model = await DiscoverAsync(root, sql);
            var occurrence = Assert.Single(model.JoinPatternOccurrenceList);
            Assert.Equal($"MainQuery > Where > BooleanRight > {path} > From", occurrence.ScopePath);
            Assert.Single(model.PhysicalJoinComparisonList);
            Assert.Empty(model.FilterPredicateObservationList);
            Assert.Empty(model.CompleteOccurrenceFilterScopeList);

            var orphan = Assert.Single(model.JoinOrphanList).DataQualityCandidate;
            CheckScope.Only(model, orphan);
            var check = await RegisterSingleCheckAsync(Materialize(model, root), connection);
            Assert.Equal(new[] { ("Code=9", 1L) }, await ReadDetailsAsync(connection, check));
        });
    }

    [Fact]
    public async Task DiscoveryTakesJoinEvidenceOnlyFromCtesUsedByTheBoundStatement()
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            const string sql = """
                WITH Unused AS (
                    SELECT s.RowId FROM dbo.SourceRows s JOIN dbo.IncomingCodes i ON i.RowId = s.RowId
                ), Used AS (
                    SELECT i.RowId FROM dbo.AllowedCodes a JOIN dbo.IncomingCodes i ON a.Code = i.Code
                ), Projected AS (SELECT RowId FROM Used)
                SELECT RowId FROM Projected;
                """;
            var model = await DiscoverAsync(root, sql);
            Assert.Equal("Used", Assert.Single(model.JoinPatternOccurrenceList).CteName);
            Assert.Single(model.PhysicalJoinComparisonList);
            Assert.DoesNotContain(model.JoinPatternList, pattern => pattern.UnsupportedReason is not null);
        });
    }

    [Theory]
    [InlineData("PIVOT (MAX(Value) FOR Kind IN ([1], [2])) AS p", "Pivot")]
    [InlineData("UNPIVOT (Amount FOR Label IN (Kind, Value)) AS p", "Unpivot")]
    public async Task DiscoveryFollowsJoinsInsideReshapedInputs(string operation, string scope)
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            var sql = $"""
                SELECT p.RowId FROM (
                    SELECT i.RowId, a.Code AS Kind, i.Code AS Value
                    FROM dbo.AllowedCodes a JOIN dbo.IncomingCodes i ON a.Code = i.Code
                ) AS src {operation};
                """;
            var model = await DiscoverAsync(root, sql);
            var join = Assert.Single(model.JoinPatternOccurrenceList);
            Assert.Equal($"MainQuery > From > {scope} > DerivedQuery:src > From", join.ScopePath);
            var orphan = Assert.Single(model.JoinOrphanList).DataQualityCandidate;
            CheckScope.Only(model, orphan);
            var check = await RegisterSingleCheckAsync(Materialize(model, root), connection);
            Assert.Equal(new[] { ("Code=9", 1L) }, await ReadDetailsAsync(connection, check));
        });
    }

    [Fact]
    public async Task PredicateSubqueryScansBothInOperandsAndSkipsUnusedExistsValues()
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            const string sql = """
                SELECT s.RowId FROM dbo.SourceRows s
                WHERE (SELECT COUNT(*) FROM dbo.AllowedCodes a JOIN dbo.IncomingCodes i ON i.Code = a.Code)
                    IN (0, (SELECT COUNT(*) FROM dbo.SourceRows t JOIN dbo.AllowedCodes b ON t.Population = b.Code))
                AND EXISTS (
                    SELECT (SELECT COUNT(*) FROM dbo.SourceRows u JOIN dbo.IncomingCodes j ON u.RowId = j.RowId)
                    FROM dbo.AllowedCodes c WHERE c.Code = s.Population
                );
                """;
            Assert.Equal(new[] { 1, 2 }, await ReadIntsAsync(connection, sql));
            var model = await DiscoverAsync(root, sql);
            Assert.Equal(
                [
                    "MainQuery > Where > BooleanLeft > InExpression > ScalarSubquery > From",
                    "MainQuery > Where > BooleanLeft > InValue > ScalarSubquery > From"
                ],
                model.JoinPatternOccurrenceList.Select(row => row.ScopePath).Order(StringComparer.Ordinal));
        });
    }

    [Fact]
    public async Task PredicateSubqueryWithOuterReferenceInJoinCannotReplayAPartialCondition()
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            const string sql = """
                SELECT s.RowId FROM dbo.SourceRows s
                WHERE NOT EXISTS (
                    SELECT 1 FROM dbo.AllowedCodes a JOIN dbo.IncomingCodes i
                        ON a.Code = i.Code AND i.RowId = s.RowId
                );
                """;
            Assert.Equal(new[] { 1, 2, 13 }, await ReadIntsAsync(connection, sql));
            var model = await DiscoverAsync(root, sql);
            var occurrence = Assert.Single(model.JoinPatternOccurrenceList);
            Assert.Equal("MainQuery > Where > BooleanNot > ExistsPredicate > From", occurrence.ScopePath);
            Assert.Contains("outside the two immediate inputs", occurrence.JoinPattern.UnsupportedReason);
            Assert.Empty(model.DataQualityCandidateList);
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
            CheckScope.Only(model, orphan);
            var view = await RegisterSingleCheckAsync(Materialize(model, root), connection);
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
            CheckScope.Only(model, orphan);
            var view = await RegisterSingleCheckAsync(Materialize(model, root), connection);
            Assert.Equal(new[] { ("i.Code=1", 1L), ("i.Code=2", 1L), ("i.Code=9", 1L) },
                await ReadDetailsAsync(connection, view));
        });
    }

    [Theory]
    [InlineData("CURRENT_TIMESTAMP", "the clock")]
    [InlineData("SESSION_CONTEXT(N'BatchId')", "the calling session")]
    [InlineData("NEWID()", "a newly generated value")]
    [InlineData("DATEPART(weekday, CONVERT(date, '20260101', 112))", "first day of the week")]
    public async Task BlockedJoinDeploysOneCoverageDiagnosticAndNoCandidates(string expression, string reason)
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            var model = await DiscoverAsync(root, $"""
                SELECT a.Code AS RowId FROM dbo.AllowedCodes a
                LEFT JOIN dbo.IncomingCodes i ON a.Code = i.Code AND {expression} IS NOT NULL;
                """);
            Assert.Empty(model.PhysicalJoinComparisonList);
            Assert.Empty(model.RowsetJoinComparisonList);
            var join = Assert.Single(model.JoinPatternOccurrenceList);
            Assert.Contains(reason, join.JoinPattern.UnsupportedReason);
            Assert.Empty(model.DataQualityCandidateList);
            Assert.Empty(model.DataQualityCandidateJoinPatternLinkList);

            var artifact = Materialize(model, root);
            Assert.Equal(0, artifact.CandidateViewCount);
            var store = await InstallCatalogAsync(artifact, connection);
            await using var verify = new SqlCommand($"""
                SELECT FindingClass, SiteId, Explanation FROM [{store}].dbo.AssessmentFinding;
                SELECT (SELECT COUNT(*) FROM [{store}].dbo.AssessmentCandidate),
                       (SELECT COUNT(*) FROM [{store}].dbo.CheckCatalog);
                SELECT TotalFindings, OtherLimits, CoverageCount FROM [{store}].dbo.DashboardSummary(NULL) WHERE Population=N'Limitations';
                SELECT COUNT(*) FROM [{store}].dbo.CurrentFindings;
                """, connection);
            await using var reader = await verify.ExecuteReaderAsync();
            Assert.True(await reader.ReadAsync());
            Assert.Equal("Join comparison limitation", reader.GetString(0));
            Assert.Equal(join.QualifiedJoinId, reader.GetString(1));
            Assert.Equal(join.JoinPattern.UnsupportedReason, reader.GetString(2));
            Assert.False(await reader.ReadAsync());
            Assert.True(await reader.NextResultAsync());
            Assert.True(await reader.ReadAsync());
            Assert.Equal(0, reader.GetInt32(0));
            Assert.Equal(0, reader.GetInt32(1));
            Assert.True(await reader.NextResultAsync());
            Assert.True(await reader.ReadAsync());
            Assert.Equal(0L, reader.GetInt64(0));
            Assert.Equal(1L, reader.GetInt64(1));
            Assert.Equal(1L, reader.GetInt64(2));
            Assert.False(await reader.ReadAsync());
            Assert.True(await reader.NextResultAsync());
            Assert.True(await reader.ReadAsync());
            Assert.Equal(0, reader.GetInt32(0));
        });
    }

    [Theory]
    [InlineData("ForcedUniqueness", 3)]
    [InlineData("NonDeterministicRowSelection", 2)]
    public async Task RankedFirstChecksUseOnlyEligibleRowsAndTiesAtTheWinningPosition(string kind, long expected)
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            await ExecuteAsync(connection, """
                INSERT dbo.SourceRows VALUES (21,'2',3),(22,'2',3),(23,'2',2),(24,'1',2),(25,'1',1),(26,'1',1);
                """);
            var model = await DiscoverAsync(root, """
                WITH ranked AS (SELECT s.RowId, ROW_NUMBER() OVER (PARTITION BY s.Code ORDER BY s.Population DESC) AS pick
                    FROM dbo.SourceRows s WHERE s.RowId >= 13)
                SELECT r.RowId FROM ranked r WHERE 1 = r.pick;
                """);
            Assert.Same(Assert.Single(model.RowReductionList), Assert.Single(model.RankedRowReductionList).RowReduction);
            var reduction = Assert.Single(new MetaDataQualityInspectionService().Inspect(model).RowReductions);
            Assert.Equal(model.DataQualityCandidateList.Select(c => c.Id).Order(StringComparer.Ordinal), reduction.CandidateIds);
            var candidate = Assert.Single(model.DataQualityCandidateList, c => c.Name.StartsWith(kind + ":", StringComparison.Ordinal));
            CheckScope.Only(model, candidate);
            var view = await RegisterSingleCheckAsync(Materialize(model, root), connection);
            var rows = await ReadDetailsAsync(connection, view);
            Assert.Contains(("Code=2", expected), rows);
            if (kind == "ForcedUniqueness") Assert.Equal(new[] { ("Code=1", 3L), ("Code=2", 3L) }, rows);
            else Assert.Single(rows);
        });
    }

    [Theory]
    [InlineData("rank", "p.SortValue DESC", 2, 4)]
    [InlineData("joined", "p.SortValue DESC", 2, 4)]
    [InlineData("rank", "(SELECT NULL)", 3, 7)]
    [InlineData("apply", "p.SortValue DESC", 2, 4)]
    [InlineData("scalar", "p.SortValue DESC", 2, 4)]
    [InlineData("apply", "", 3, 7)]
    [InlineData("rank", "NEWID(), p.RowId", 3, 7)]
    [InlineData("apply", "p.SortValue DESC, NEWID(), p.RowId", 2, 4)]
    [InlineData("rank", "p.SortValue DESC, p.RowId", 1, 2)]
    public async Task MeasuresArbitraryWinnersInThePreparedCtePopulation(string form, string ordering, int groups, int contenders)
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            await ExecuteAsync(connection, """
                INSERT dbo.AllowedCodes VALUES (4),(4);
                INSERT dbo.SourceRows VALUES (101,'01',6),(102,'1',6),(103,'1',9),
                    (104,'2',5),(105,'2',4),(106,'2',4),(107,'9',8),(108,'9',8),(109,'4',3);
                """);
            const string inputs = """
                WITH eligible AS (
                    SELECT s.RowId, CAST(s.Code AS int) AS PickKey, s.Population AS SortValue
                    FROM dbo.SourceRows s WHERE s.RowId >= 100 AND s.RowId <> 103
                ), prepared AS (
                    SELECT e.RowId, e.PickKey, e.SortValue FROM eligible e JOIN dbo.AllowedCodes a ON e.PickKey = a.Code
                )
                """;
            var lookup = "SELECT TOP (1) p.RowId FROM prepared p WHERE p.PickKey = d.PickKey" +
                (ordering.Length == 0 ? "" : $" ORDER BY {ordering}");
            var rankInput = form == "joined" ? "eligible p JOIN dbo.AllowedCodes a ON p.PickKey=a.Code WHERE a.Code<>9 AND p.RowId>=100" : "prepared p";
            var selection = form is "rank" or "joined"
                ? $", ranked AS (SELECT p.RowId, ROW_NUMBER() OVER (PARTITION BY p.PickKey ORDER BY {ordering}) AS rn FROM {rankInput}) SELECT r.RowId FROM ranked r WHERE r.rn=1"
                : ", driving AS (SELECT DISTINCT q.PickKey FROM prepared q) " + (form == "apply"
                    ? $"SELECT v.RowId FROM driving d CROSS APPLY ({lookup}) v"
                    : $"SELECT ({lookup}) AS RowId FROM driving d");
            var model = await DiscoverAsync(root, inputs + selection, nullableTarget: form == "scalar");
            var candidate = Assert.Single(model.NonDeterministicRowSelectionList).DataQualityCandidate;
            CheckScope.Only(model, candidate);
            var view = await RegisterSingleCheckAsync(Materialize(model, root), connection);
            var rows = await ReadDetailsAsync(connection, view);
            (string, long)[] expectedRows = groups switch
            {
                3 => [("PickKey=1", 2), ("PickKey=2", 3), ("PickKey=4", 2)],
                2 => [("PickKey=1", 2), ("PickKey=4", 2)],
                1 => [("PickKey=4", 2)],
                _ => throw new ArgumentOutOfRangeException(nameof(groups))
            };
            Assert.Equal(expectedRows, rows);
            var summary = view.Summary;
            await using var command = new SqlCommand(summary, connection);
            await using var reader = await command.ExecuteReaderAsync();
            Assert.True(await reader.ReadAsync());
            Assert.Equal((long)groups, reader.GetInt64(reader.GetOrdinal("FindingGroupCount")));
            Assert.Equal((long)contenders, reader.GetInt64(reader.GetOrdinal("TotalSuspectCount")));
        });
    }

    [Theory]
    [InlineData("", "(all rows)", 5)]
    [InlineData("PARTITION BY s.Population", "Population=3", 3)]
    public async Task ReachableRankedCteCanSelectFromOneGroupOrSeveral(string partition, string expectedKey, long count)
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            var model = await DiscoverAsync(root, $"""
                WITH ranked AS (SELECT s.RowId, ROW_NUMBER() OVER ({partition} ORDER BY (SELECT NULL)) AS rn FROM dbo.SourceRows s),
                     picked AS (SELECT r.RowId FROM ranked r WHERE r.rn=1)
                SELECT p.RowId FROM picked p;
                """);
            var tie = Assert.Single(model.NonDeterministicRowSelectionList).DataQualityCandidate;
            CheckScope.Only(model, tie);
            var rows = await ReadDetailsAsync(connection, await RegisterSingleCheckAsync(Materialize(model, root), connection));
            Assert.Equal(new[] { (expectedKey, count) }, rows);
        });
    }

    [Theory]
    [InlineData("(SELECT NULL)", false, "")]
    [InlineData("s.Population", false, "")]
    [InlineData("s.Population", true, "")]
    [InlineData("s.Population", true, "JOIN dbo.AllowedCodes b ON b.Code = a.Code")]
    public async Task RankOneOnTheLookupSideOfAJoinCanTieAcrossTheEntirePartition(string ordering, bool parenthesized, string nextJoin)
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            await ExecuteAsync(connection, "INSERT dbo.AllowedCodes VALUES (3);");
            var join = $"""
                dbo.AllowedCodes a LEFT JOIN
                (SELECT s.Population, ROW_NUMBER() OVER (PARTITION BY s.Population ORDER BY {ordering}) AS rn
                 FROM dbo.SourceRows s) d ON d.Population = a.Code {nextJoin} AND d.rn = 1
                """;
            if (parenthesized) join = $"({join})";
            var model = await DiscoverAsync(root, $"SELECT a.Code AS RowId FROM {join};");
            var tie = Assert.Single(model.NonDeterministicRowSelectionList).DataQualityCandidate;
            CheckScope.Only(model, tie);
            var rows = await ReadDetailsAsync(connection, await RegisterSingleCheckAsync(Materialize(model, root), connection));
            Assert.Equal(new[] { ("Population=3", 3L) }, rows);
        });
    }

    [Theory]
    [InlineData("scalar")]
    [InlineData("CROSS APPLY")]
    [InlineData("OUTER APPLY")]
    public async Task TopOneChecksOnlyTheCorrelatedDrivingKeys(string form)
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            await ExecuteAsync(connection, "INSERT dbo.AllowedCodes VALUES (1); INSERT dbo.SourceRows VALUES (21,'01',1),(21,'1',1),(31,'9',9),(31,'9',9);");
            const string subquery = "SELECT TOP (1) s.RowId FROM dbo.SourceRows s WHERE s.Code=a.Code ORDER BY s.RowId DESC";
            var model = await DiscoverAsync(root, form == "scalar"
                ? $"SELECT ({subquery}) AS RowId FROM dbo.AllowedCodes a WHERE a.Code=1;"
                : $"SELECT d.RowId FROM dbo.AllowedCodes a {form} ({subquery}) AS d WHERE a.Code=1;", nullableTarget: true);
            Assert.Same(Assert.Single(model.RowReductionList), Assert.Single(model.CorrelatedTopRowReductionList).RowReduction);
            var tie = Assert.Single(model.NonDeterministicRowSelectionList).DataQualityCandidate;
            CheckScope.Only(model, tie);
            var view = await RegisterSingleCheckAsync(Materialize(model, root), connection);
            var rows = await ReadDetailsAsync(connection, view);
            Assert.Equal(new[] { ("Code=1", 2L) }, rows);
            var summary = view.Summary;
            await using var command = new SqlCommand(summary, connection);
            await using var reader = await command.ExecuteReaderAsync();
            Assert.True(await reader.ReadAsync());
            Assert.Equal(1L, reader.GetInt64(reader.GetOrdinal("ResultRowCount")));
            Assert.Equal(2L, reader.GetInt64(reader.GetOrdinal("TotalSuspectCount")));
            Assert.Equal("Observed", reader.GetString(reader.GetOrdinal("EvidenceQuality")));
            Assert.True(reader.IsDBNull(reader.GetOrdinal("ConfidenceBand")));
            Assert.False(await reader.ReadAsync());
        });
    }

    [Theory]
    [InlineData("MIN")]
    [InlineData("MAX")]
    public async Task GroupedExtremaReportDisagreeingValuesIncludingMixedNulls(string aggregate)
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            await ExecuteAsync(connection, """
                ALTER TABLE dbo.SourceRows ALTER COLUMN RowId int NULL;
                INSERT dbo.SourceRows VALUES (1,'x',1),(NULL,'x',2),(NULL,'x',4),(NULL,'x',4);
                """);
            var model = await DiscoverAsync(root, $"SELECT {aggregate}(s.RowId) AS RowId FROM dbo.SourceRows s GROUP BY s.Population;",
                nullableTarget: true, nullableSourceRowId: true);
            Assert.Same(Assert.Single(model.RowReductionList), Assert.Single(model.GroupedExtremaReductionList).RowReduction);
            Assert.Empty(model.NonDeterministicRowSelectionList);
            var conflict = Assert.Single(model.ConflictingDiscardedValuesList).DataQualityCandidate;
            CheckScope.Only(model, conflict);
            var rows = await ReadDetailsAsync(connection, await RegisterSingleCheckAsync(Materialize(model, root), connection));
            Assert.Equal(new[] { ("Population=2", 2L), ("Population=3", 3L) }, rows);
        });
    }

    [Theory]
    [InlineData("WITH r AS (SELECT s.RowId, ROW_NUMBER() OVER (PARTITION BY s.Code ORDER BY s.RowId) AS rn FROM dbo.SourceRows s) SELECT r.RowId FROM r WHERE r.rn=1 OR r.RowId>5;")]
    [InlineData("WITH r AS (SELECT s.RowId, RANK() OVER (PARTITION BY s.Code ORDER BY s.RowId) AS rn FROM dbo.SourceRows s) SELECT r.RowId FROM r WHERE r.rn=1;")]
    [InlineData("WITH r AS (SELECT s.RowId, ROW_NUMBER() OVER (PARTITION BY s.Code ORDER BY s.RowId) AS rn FROM dbo.SourceRows s) SELECT r.RowId FROM r LEFT JOIN dbo.AllowedCodes a ON r.rn=1 AND a.Code=r.RowId;")]
    [InlineData("WITH r AS (SELECT s.RowId, ROW_NUMBER() OVER (PARTITION BY s.Code ORDER BY s.RowId) AS rn FROM dbo.SourceRows s) SELECT r.RowId FROM r WHERE NOT EXISTS (SELECT 1 FROM dbo.AllowedCodes a WHERE r.rn=1);")]
    [InlineData("SELECT (SELECT TOP (1) s.RowId FROM dbo.SourceRows s ORDER BY s.RowId) AS RowId FROM dbo.AllowedCodes a;")]
    [InlineData("SELECT (SELECT TOP (1) WITH TIES s.RowId FROM dbo.SourceRows s WHERE s.Population=a.Code ORDER BY s.RowId) AS RowId FROM dbo.AllowedCodes a;")]
    [InlineData("SELECT SUM(s.RowId) AS RowId FROM dbo.SourceRows s GROUP BY s.Code;")]
    [InlineData("WITH unused AS (SELECT MIN(s.RowId) AS RowId FROM dbo.SourceRows s GROUP BY s.Population), used AS (SELECT s.RowId FROM dbo.SourceRows s) SELECT u.RowId FROM used u;")]
    [InlineData("WITH prepared AS (SELECT s.RowId, s.Code FROM dbo.SourceRows s WHERE SESSION_CONTEXT(N'BatchId') IS NOT NULL), ranked AS (SELECT p.RowId, ROW_NUMBER() OVER (PARTITION BY p.Code ORDER BY p.RowId) AS rn FROM prepared p) SELECT r.RowId FROM ranked r WHERE r.rn=1;")]
    public async Task SimilarSyntaxDoesNotEstablishSingleRowSelection(string sql)
    {
        await WithSqlServerAsync(async (_, root) =>
        {
            var model = await DiscoverAsync(root, sql, nullableTarget: true);
            Assert.Empty(model.RowReductionList);
        });
    }

    [Theory]
    [InlineData(false, 3, 3)]
    [InlineData(true, 2, 2)]
    public async Task ProjectedRightDetailMeasuresEachInputUsingTheWholePredicate(bool composite, int inputs, long matches)
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            await ExecuteAsync(connection, """
                DELETE dbo.IncomingCodes;
                DELETE dbo.SourceRows;
                INSERT dbo.IncomingCodes VALUES (7,1),(7,1),(8,1),(9,2),(10,2);
                INSERT dbo.SourceRows VALUES (51,'1',7),(52,'1',7),(53,'1',8),(54,'2',9);
                """);
            var predicate = composite ? "i.Code = s.Code AND s.Population = i.RowId" : "i.Code = s.Code";
            var model = await DiscoverAsync(root, $"SELECT s.RowId FROM dbo.IncomingCodes i JOIN dbo.SourceRows s ON {predicate};");
            var check = Assert.Single(model.JoinMultiplicityExplosionList).DataQualityCandidate;
            Assert.Single(model.JoinPatternOccurrenceSignalList, row => row.SignalKind == CandidateKinds.JoinMultiplicityExplosion);
            CheckScope.Only(model, check);
            var queries = await RegisterSingleCheckAsync(Materialize(model, root), connection);
            var details = await ReadDetailsAsync(connection, queries);
            Assert.Equal(inputs, details.Length);
            Assert.All(details, row => Assert.Equal(matches, row.Item2));
            Assert.Single(details.Select(row => row.Item1).Distinct());
            await using var summary = new SqlCommand(queries.Summary, connection);
            await using var reader = await summary.ExecuteReaderAsync();
            Assert.True(await reader.ReadAsync());
            Assert.Equal((long)inputs, reader.GetInt64(reader.GetOrdinal("FindingGroupCount")));
            Assert.Equal(inputs * matches, reader.GetInt64(reader.GetOrdinal("TotalSuspectCount")));
        });
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task OutputDuplicatesUseTheCompleteMappedPrimaryKeyOfTheFinalView(bool composite, bool generatedKeyPart)
    {
        await WithSqlServerAsync(async (connection, root) =>
        {
            await ExecuteAsync(connection, "DELETE dbo.IncomingCodes; INSERT dbo.IncomingCodes VALUES (1,7),(1,7),(2,7),(3,7),(3,7);");
            const string sql = "CREATE VIEW dbo.[Load.Rows] AS SELECT RowId, Code FROM dbo.IncomingCodes WHERE RowId < 3;";
            await ExecuteAsync(connection, sql);
            var model = await DiscoverAsync(root, sql, target: "dbo.KeyedTarget", configureSchema: schema =>
            {
                AddTable(schema, schema.SchemaList.Single(), "KeyedTarget", ("RowId", "int"), ("Code", "int"), ("GeneratedId", "int"));
                var table = schema.TableList.Single(t => t.Id == "KeyedTarget");
                var fields = schema.FieldList.Where(f => f.SchemaObject == table.SchemaObject).ToDictionary(f => f.Name);
                fields["GeneratedId"].IsIdentity = "true";
                var key = new Key { Id = "key", Name = "PK_Target", Table = table };
                schema.KeyList.Add(key);
                schema.PrimaryKeyList.Add(new() { Id = key.Id, Key = key });
                var columns = composite ? new[] { "Code", generatedKeyPart ? "GeneratedId" : "RowId" } : ["Code"];
                foreach (var (name, index) in columns.Select((name, index) => (name, index)))
                    schema.KeyFieldList.Add(new() { Id = name, Key = key, Field = fields[name], Ordinal = (index + 1).ToString() });
            });
            if (generatedKeyPart)
            {
                Assert.Empty(model.OutputDuplicateRiskList);
                return;
            }
            var check = Assert.Single(model.OutputDuplicateRiskList).DataQualityCandidate;
            CheckScope.Only(model, check);
            var queries = await RegisterSingleCheckAsync(Materialize(model, root), connection);
            Assert.Equal(new[] { composite ? ("Code=7; RowId=1", 2L) : ("Code=7", 3L) }, await ReadDetailsAsync(connection, queries));
            var store = connection.Database + "_Review";
            await ExecuteAsync(connection, $"EXEC [{store}].dbo.Run @SourceDatabaseName=N'{connection.Database}', @EmitResults=0;");
            await using var saved = new SqlCommand($"""
                SELECT r.FindingTitle,r.FindingGroups,r.SuspectRows,p.[Transform]
                FROM [{store}].dbo.CheckReview r JOIN [{store}].dbo.CandidateCoverage p
                  ON p.AssessmentId=r.AssessmentId AND p.CandidateId=r.CandidateId COLLATE Latin1_General_100_BIN2;
                """, connection);
            await using var reader = await saved.ExecuteReaderAsync();
            Assert.True(await reader.ReadAsync());
            Assert.Equal("Repeated output key", reader.GetString(0));
            Assert.Equal(1L, reader.GetInt64(1));
            Assert.Equal(composite ? 2L : 3L, reader.GetInt64(2));
            Assert.Equal(Assert.Single(model.ViewOutputPrimaryKeyList).TransformScriptName, reader.GetString(3));
            Assert.False(await reader.ReadAsync());
        });
    }

    private static async Task<(string, long)[]> ReadDetailsAsync(SqlConnection connection, CheckQueries view)
    {
        await using var command = new SqlCommand(view.Detail, connection);
        await using var reader = await command.ExecuteReaderAsync();
        var rows = new List<(string, long)>();
        while (await reader.ReadAsync()) rows.Add((reader.GetString(reader.GetOrdinal("KeyValues")), reader.GetInt64(reader.GetOrdinal("SuspectCount"))));
        return rows.OrderBy(row => row.Item1, StringComparer.Ordinal).ToArray();
    }

    private static async Task<global::MetaDataQuality.MetaDataQualityModel> DiscoverAsync(
        string root, string sql, string sourceSchemaName = "dbo", bool nullableTarget = false, bool nullableSourceRowId = false,
        string target = "dbo.TargetRows", Action<MetaSchemaModel>? configureSchema = null)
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
        if (nullableTarget) schema.FieldList.Single(f => f.SchemaObject.Name == "TargetRows").IsNullable = "true";
        if (nullableSourceRowId) schema.FieldList.Single(f => f.SchemaObject.Name == "SourceRows" && f.Name == "RowId").IsNullable = "true";
        configureSchema?.Invoke(schema);

        var schemaPath = Path.Combine(root, "schema");
        var transformPath = Path.Combine(root, "transform");
        var bindingPath = Path.Combine(root, "binding");
        TypedWorkspaceModelMapper.Create(schema, MetaSchemaModels.CreateMetaSchemaModel(),
            new MetaSchemaWorkspaceBinding(), schemaPath, "xml");
        await new MetaTransformScriptSqlService().ImportFromSqlCodeToXmlWorkspaceAsync(
            sql, target, transformPath, "dbo.v_fixture");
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
        var workspace = Path.Combine(root, "checks");
        SaveQuality(model, workspace);
        return new DataQualityToSqlConverter().Convert(workspace, Path.Combine(root, "sql"));
    }

    private sealed record CheckQueries(string Detail, string Summary);

    private static async Task<CheckQueries> RegisterSingleCheckAsync(
        DataQualityToSqlResult artifact, SqlConnection connection, string? expectedPhysicalSchema = null)
    {
        Assert.Equal(1, artifact.CandidateViewCount);
        var check = Assert.Single(Directory.EnumerateFiles(artifact.OutputPath, "*.sql"),
            file => Path.GetFileName(file) is not ("MetaDQ.Operational.sql" or "MetaDQ.Catalog.sql"));
        var sql = await File.ReadAllTextAsync(check);
        if (expectedPhysicalSchema is not null)
        {
            Assert.Contains($"[{expectedPhysicalSchema}].[AllowedCodes]", sql, StringComparison.Ordinal);
            Assert.Contains($"[{expectedPhysicalSchema}].[IncomingCodes]", sql, StringComparison.Ordinal);
            Assert.DoesNotContain("[Fixture].", sql, StringComparison.Ordinal);
        }
        var store = await InstallCatalogAsync(artifact, connection);
        await using var catalog = new SqlCommand($"SELECT WithClause + CHAR(10) + SummaryBody, DetailSql FROM [{store}].dbo.CheckCatalog;", connection);
        await using var reader = await catalog.ExecuteReaderAsync();
        Assert.True(await reader.ReadAsync());
        Assert.Equal(sql, reader.GetString(1));
        return new CheckQueries(sql, reader.GetString(0));
    }

    private static async Task AssertCheckScopeAsync(SqlConnection connection, string store, string generation,
        (string, string)[] expected, Func<string, string> expectedOutcome)
    {
        await using var command = new SqlCommand($"""
            SELECT CandidateId, [Transform] FROM [{store}].dbo.CheckTransform;
            SELECT c.CandidateId, t.[Transform] FROM [{store}].dbo.AssessmentPlacement p
            JOIN [{store}].dbo.AssessmentCandidate c ON c.AssessmentId=p.AssessmentId AND c.CandidateNo=p.CandidateNo
            JOIN [{store}].dbo.AssessmentTransform t ON t.AssessmentId=p.AssessmentId AND t.TransformNo=p.TransformNo
            WHERE c.GenerationOutcome=@generation;
            SELECT CandidateId, [Transform], Outcome FROM [{store}].dbo.DashboardChecks;
            """, connection);
        command.Parameters.AddWithValue("@generation", generation);
        await using var reader = await command.ExecuteReaderAsync();
        for (var i = 0; i < 3; i++)
        {
            if (i > 0) Assert.True(await reader.NextResultAsync());
            var actual = new List<(string, string)>();
            while (await reader.ReadAsync())
            {
                var id = reader.GetString(0);
                actual.Add((id, reader.GetString(1)));
                if (i == 2) Assert.Equal(expectedOutcome(id), reader.GetString(2));
            }
            Assert.Equal(expected, actual.Order());
        }
    }

    private static async Task<string> InstallCatalogAsync(DataQualityToSqlResult artifact, SqlConnection connection)
    {
        var store = connection.Database + "_Review";
        foreach (var file in new[] { "MetaDQ.Operational.sql", "MetaDQ.Catalog.sql" })
        {
            var install = (await File.ReadAllTextAsync(Path.Combine(artifact.OutputPath, file)))
                .Replace("[MetaDQ]", $"[{store}]", StringComparison.Ordinal)
                .Replace("N'MetaDQ'", $"N'{store}'", StringComparison.Ordinal);
            foreach (var batch in Regex.Split(install, @"(?m)^GO\s*$").Where(b => !string.IsNullOrWhiteSpace(b)))
                await ExecuteAsync(connection, batch);
        }
        return store;
    }

    private static async Task WithSqlServerAsync(Func<SqlConnection, string, Task> test, bool? caseSensitive = null)
    {
        var suffix = Guid.NewGuid().ToString("N");
        var root = Path.Combine(Path.GetTempPath(), "MetaDataQuality.Tests", suffix);
        var database = "DqRowsets_" + suffix;
        await using var master = new SqlConnection($"{Server};Database=master");
        await master.OpenAsync();
        var collation = caseSensitive switch
        {
            true => " COLLATE Latin1_General_100_CS_AS",
            false => " COLLATE Latin1_General_100_CI_AS",
            null => "",
        };
        await ExecuteAsync(master, $"CREATE DATABASE [{database}]{collation};");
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
            await ExecuteAsync(master, $"DROP DATABASE [{database}]; IF DB_ID(N'{database}_Review') IS NOT NULL DROP DATABASE [{database}_Review];");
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
