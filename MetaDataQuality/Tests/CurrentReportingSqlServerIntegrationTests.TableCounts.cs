using System.Data;
using System.Text.Json;
using System.Text.RegularExpressions;
using Meta.Integration;
using MetaBi.Tests.Common;
using MetaConvert.DataQualityToSql;
using MetaDataQuality.Core.Rules;
using MetaSchema;
using MetaSchema.Core;

namespace MetaDataQuality.Tests;

public sealed partial class CurrentReportingSqlServerIntegrationTests
{
    private async Task DeployTables(string[] tables, params BusinessRule[] rules)
    {
        var temp = Directory.CreateTempSubdirectory("DqCounts-");
        try
        {
            var schemaPath = Path.Combine(temp.FullName, "Schema");
            var rulesPath = Path.Combine(temp.FullName, "Rules");
            var pack = Path.Combine(temp.FullName, "counts.sql");
            var source = new MetaSchema.System { Id = "system", Name = "Binding alias" };
            var dbo = new Schema { Id = "schema", Name = "dbo", System = source };
            var view = new SchemaObject { Id = "report", Schema = dbo, Name = "Report" };
            var model = new MetaSchemaModel
            {
                SystemList = [source], SchemaList = [dbo], SchemaObjectList = [view],
                ViewList = [new View { Id = "view", SchemaObject = view }]
            };
            foreach (var name in tables)
            {
                var id = $"object-{model.TableList.Count}";
                var item = new SchemaObject { Id = id, Schema = dbo, Name = name };
                model.SchemaObjectList.Add(item);
                model.TableList.Add(new Table { Id = "table-" + id, SchemaObject = item });
            }
            TypedWorkspaceModelMapper.Create(model, MetaSchemaModels.CreateMetaSchemaModel(),
                new MetaSchemaWorkspaceBinding(), schemaPath, "xml");
            if (rules.Length > 0)
                new RuleSet(database, rules).Save(rulesPath, Path.Combine(AppContext.BaseDirectory, "DataQuality", "MetaDataQualityRule"));
            var result = new DataQualityToSqlConverter().Convert(null, pack, null, database,
                rules.Length == 0 ? null : rulesPath, schemaPath);
            Assert.Equal(rules.Length, result.CandidateViewCount);
            var sql = await File.ReadAllTextAsync(pack);
            var registration = sql[sql.IndexOf("DECLARE @source sysname", StringComparison.Ordinal)..];
            await Execute(Regex.Split(registration, @"(?m)^GO\s*$")[0].Replace("[MetaDQ]", $"[{database}]", StringComparison.Ordinal));
        }
        finally { temp.Delete(true); }
    }

    [Fact]
    public async Task TableCountsFollowTheSavedSchemaWithoutAddingChecksOrRevivingRetiredHistory()
    {
        await Execute("""
            CREATE TABLE dbo.Events (Id int);
            CREATE INDEX IX_Events ON dbo.Events (Id);
            INSERT dbo.Events VALUES(1),(2),(3);
            CREATE TABLE dbo.[Ägarens 'pris]]lista] (Id int);
            CREATE TABLE dbo.OutOfScope (Id int);
            """);
        const string prices = "Ägarens 'pris]lista";
        await DeployTables(["Events", prices]);
        await Measure();
        var counts = (await Query("SELECT * FROM dbo.TableCountHistory")).Tables[0].AsEnumerable()
            .ToDictionary(r => (string)r["TableName"]);
        Assert.Equal(2, counts.Count);
        Assert.Equal(3L, counts["Events"]["EstimatedRows"]);
        Assert.Equal(0L, counts[prices]["EstimatedRows"]);
        var dashboard = await Query("EXEC dbo.Dashboard;");
        Assert.Equal(0L, dashboard.Tables[0].Rows[0]["Checks"]);
        Assert.Empty(dashboard.Tables[1].Rows);

        await DeployTables([prices, "OutOfScope"]);
        await DeployTables(["Events", prices, "OutOfScope"]);
        var current = (await Query("SELECT * FROM dbo.MonitoredTables")).Tables[0].AsEnumerable()
            .ToDictionary(r => (string)r["TableName"]);
        Assert.Equal(counts[prices]["TableId"], current[prices]["TableId"]);
        Assert.NotEqual(counts["Events"]["TableId"], current["Events"]["TableId"]);
        await Measure();
        Assert.Equal(5, (await Query("SELECT * FROM dbo.TableCountHistory")).Tables[0].Rows.Count);
        await DeployTables([]);
        Assert.Empty((await Query("SELECT * FROM dbo.MonitoredTables")).Tables[0].Rows);
        Assert.Equal(5, (await Query("SELECT * FROM dbo.TableCountHistory")).Tables[0].Rows.Count);
    }

    [Fact]
    public async Task TableCountsDashboardUsesCurrentTablesAndFinalCountsOnConsecutiveDays()
    {
        await Execute($"""
            INSERT dbo.MonitoredTable(SourceDatabaseName,SchemaName,TableName,Active)
            SELECT N'{database}',N'dbo',t,1 FROM (VALUES(N'Increasing'),(N'Decreasing'),(N'Flat'),(N'Gap'),(N'From zero'),(N'Dropped'),(N'Variable')) v(t);
            INSERT dbo.RunLog(SourceDatabaseName,Status,StartedAtUtc,CompletedAtUtc)
            VALUES (N'{database}',N'Completed','20260101','20260101'),(N'{database}',N'Completed','20260102','20260102'),
                   (N'{database}',N'CompletedWithErrors','20260103','20260103'),(N'{database}',N'Completed','20260104','20260104');
            INSERT dbo.TableRowCount(RunId,TableId,EstimatedRows)
            SELECT r.RunId,t.TableId,CASE t.TableName
                WHEN N'Increasing' THEN r.RunId*10
                WHEN N'Decreasing' THEN 4*(5-r.RunId)
                WHEN N'Dropped' THEN CASE WHEN r.RunId=4 THEN 18 ELSE 20 END
                WHEN N'Variable' THEN 11-r.RunId%2
                WHEN N'Flat' THEN 9000000000
                WHEN N'Gap' THEN CASE WHEN r.RunId<>3 THEN 100 END
                WHEN N'From zero' THEN CASE WHEN r.RunId=4 THEN 3 ELSE 0 END END
            FROM dbo.MonitoredTable t CROSS JOIN dbo.RunLog r;

            -- Run 30 reverses both trends. Only the final observation per date should appear.
            SET IDENTITY_INSERT dbo.RunLog ON;
            INSERT dbo.RunLog(RunId,SourceDatabaseName,Status,StartedAtUtc,CompletedAtUtc)
            SELECT id,N'{database}',N'Completed',observed,observed FROM (VALUES
                (28,'2026-01-05T12:00:00'),(29,'2026-01-05T12:00:00'),(30,'2026-01-06T08:00:00'),
                (31,'2026-01-06T12:00:00'),(32,'2026-01-08T12:00:00')) v(id,observed);
            SET IDENTITY_INSERT dbo.RunLog OFF;
            INSERT dbo.TableRowCount(RunId,TableId,EstimatedRows)
            SELECT id,t.TableId,CASE t.TableName WHEN N'Increasing' THEN rising ELSE falling END
            FROM dbo.MonitoredTable t CROSS JOIN (VALUES
                (28,999,999),(29,100,100),(30,300,0),(31,120,80),(32,140,60)) v(id,rising,falling)
            WHERE t.TableName IN (N'Increasing',N'Decreasing');
            CREATE USER TableReader WITHOUT LOGIN;
            GRANT SELECT ON dbo.MonitoredTables TO TableReader;
            GRANT SELECT ON dbo.TableCountHistory TO TableReader;
            GRANT SELECT ON dbo.TableCountRanking TO TableReader;
            """);

        var path = Path.Combine(CliTestRunner.FindRepositoryRoot(), "MetaDataQuality", "Grafana", "table-monitoring.json");
        using var doc = JsonDocument.Parse(await File.ReadAllBytesAsync(path));
        var board = doc.RootElement;
        var panels = board.GetProperty("panels").EnumerateArray()
            .Where(p => p.GetProperty("type").GetString() == "timeseries")
            .ToDictionary(p => p.GetProperty("repeat").GetString()!,
                p => p.GetProperty("targets")[0].GetProperty("rawSql").GetString()!);
        var variables = board.GetProperty("templating").GetProperty("list").EnumerateArray().ToArray();
        var limit = Assert.Single(variables, v => v.GetProperty("hide").GetInt32() == 0);
        Assert.Equal("limit", limit.GetProperty("name").GetString());
        Assert.Equal("5", limit.GetProperty("current").GetProperty("value").GetString());
        Assert.Equal(new[] { "5", "10", "20" },
            limit.GetProperty("options").EnumerateArray().Select(v => v.GetProperty("value").GetString()));
        var lists = variables.Where(v => v.GetProperty("hide").GetInt32() == 2)
            .ToDictionary(v => v.GetProperty("name").GetString()!, v => v.GetProperty("query").GetString()!);
        Assert.Equal(new[] { "drops", "increases", "rows", "swings" }, lists.Keys.Order());
        Assert.Equal(lists.Keys.Order(), panels.Keys.Order());

        async Task<DataTable> Read(string query, string rank = "Rows", int top = 5, string from = "20260101", string to = "20260104")
        {
            var sql = query.Replace("${database:sqlstring}", $"'{database}'").Replace("${rank:sqlstring}", $"'{rank}'")
                .Replace("${limit:sqlstring}", $"'{top}'")
                .Replace("$__timeFrom()", $"'{from}'").Replace("$__timeTo()", $"'{to}'")
                .Replace("$__timeFilter(h.ObservedAtUtc)", $"h.ObservedAtUtc BETWEEN '{from}' AND '{to}'");
            return (await Query(sql)).Tables[0];
        }

        await Execute("EXECUTE AS USER = 'TableReader';");
        try
        {
            foreach (var (group, table, expected) in new (string, string, long?[])[]
            {
                ("rows", "Flat", [9000000000L, 9000000000L, 9000000000L, 9000000000L]),
                ("drops", "Dropped", [20, 20, 20, 18]),
                ("increases", "From zero", [0, 0, 0, 3]),
                ("swings", "From zero", [0, 0, 0, 3])
            })
            {
                var ranked = await Read(lists[group]);
                Assert.Equal(group switch { "rows" => 5, "drops" => 2, _ => 3 }, ranked.Rows.Count);
                Assert.Equal(table, ranked.Rows[0]["__text"]);
                var query = panels[group].Replace("${" + group + ":sqlstring}", $"'{ranked.Rows[0]["__value"]}'");
                var history = await Read(query);
                Assert.Equal(new[] { "time", "value", "metric" }, history.Columns.Cast<DataColumn>().Select(c => c.ColumnName));
                Assert.Equal($"{database}.[dbo].[{table}]", history.Rows[0]["metric"]);
                Assert.Equal(expected, history.AsEnumerable().Select(r => r.Field<long?>("value")));
            }
            Assert.Equal(7, (await Read(lists["rows"], top: 10)).Rows.Count);
            Assert.Equal(5, (await Read(lists["rows"], top: 999)).Rows.Count);
            var gap = Assert.Single((await Read(lists["rows"])).AsEnumerable(),
                row => Equals(row["__text"], "Gap"));
            var gapQuery = panels["rows"].Replace("${rows:sqlstring}", $"'{gap["__value"]}'");
            Assert.Equal(new long?[] { 100, 100, null, 100 }, (await Read(gapQuery)).AsEnumerable().Select(r => r.Field<long?>("value")));

            const string ranking = """
                SELECT QualifiedName, Samples, CountDeviation, ChangePercent, Gaps
                FROM dbo.TableCountRanking(N${database:sqlstring}, $__timeFrom(), $__timeTo(),
                    N${rank:sqlstring}, TRY_CONVERT(int,${limit:sqlstring}), NULL)
                ORDER BY Position
                """;
            foreach (var (rank, first) in new[]
            {
                ("Rows", "Flat"), ("Growth", "Increasing"), ("Decline", "Decreasing"), ("Percent", "Decreasing"),
                ("StdDev", "Increasing"), ("Volatility", "From zero"), ("Gaps", "Gap")
            })
            {
                var row = Assert.Single((await Read(ranking, rank, 1)).AsEnumerable());
                Assert.Equal($"[dbo].[{first}]", row["QualifiedName"]);
                if (rank == "Gaps") Assert.Equal(1, row["Gaps"]);
            }
            var growth = (await Read(ranking, "Growth", from: "20260103")).Rows;
            Assert.Equal(3, growth.Count);
            Assert.Equal(2, growth[0]["Samples"]);
            Assert.Equal(Math.Sqrt(50), (double)growth[0]["CountDeviation"], 8);
            Assert.True(growth[1].IsNull("ChangePercent"));
            Assert.Equal("[dbo].[Variable]", growth[2]["QualifiedName"]);

            foreach (var (group, table, count) in new[] { ("drops", "Decreasing", 80L), ("increases", "Increasing", 120L) })
            {
                var ranked = Assert.Single((await Read(lists[group], from: "20260105", to: "20260107")).AsEnumerable());
                Assert.Equal(table, ranked["__text"]);
                var chart = panels[group].Replace("${" + group + ":sqlstring}", $"'{ranked["__value"]}'");
                var history = await Read(chart, from: "20260105", to: "20260107");
                Assert.Equal(new[] { 100L, count }, history.AsEnumerable().Select(r => r.Field<long>("value")));
                Assert.Equal(new DateTime(2026, 1, 6, 12, 0, 0), history.Rows[1]["time"]);
                // No observations on Jan 7. Do not rank Jan 8 against Jan 6.
                Assert.Empty((await Read(lists[group], from: "20260105", to: "20260109")).Rows);
            }
        }
        finally { await Execute("REVERT;"); }
        await Execute("DELETE dbo.CheckSource;");
        foreach (var query in lists.Values) Assert.Empty((await Read(query)).Rows);
        Assert.Equal(38, (await Query("SELECT * FROM dbo.TableCountHistory")).Tables[0].Rows.Count);
    }

    [Fact]
    public async Task TableCountsShareThePlannedObservationWithRulesButManualRetriesDoNotCreateSamples()
    {
        await Execute("CREATE TABLE dbo.Events (Id int); INSERT dbo.Events VALUES(1),(2),(3);");
        var volume = new TableRule("volume", "Volume", new Population("dbo", "Events"), new RowCountChange());
        await DeployTables(["Events"], volume);
        await Execute($"""
            DECLARE @run bigint;
            EXEC dbo.StartCheckRun N'{database}', @run OUTPUT, @EmitPlan=0;
            INSERT dbo.Events VALUES(4);
            EXEC dbo.ExecuteCheck @run, N'BusinessRule.volume';
            EXEC dbo.FinishCheckRun @run;
            """);
        Assert.Equal(3L, (await Query("SELECT ObservedRows FROM dbo.TableChanges")).Tables[0].Rows[0][0]);
        await DeployTables(["Events", "Missing"], volume);
        var saved = Assert.Single((await Query("EXEC dbo.Dashboard")).Tables[1].AsEnumerable());
        Assert.Equal("Baseline recorded", saved["Outcome"]);
        var notes = await CheckNotes((string)saved["Check SQL"]);
        await CheckNotes(notes["Run again"]);
        Assert.Equal(4L, (await Query("SELECT ObservedRows FROM dbo.TableChanges WHERE RunId=2")).Tables[0].Rows[0][0]);
        Assert.Single((await Query("SELECT * FROM dbo.TableCountHistory")).Tables[0].AsEnumerable());
        await Measure();
        Assert.True((await Query("SELECT EstimatedRows FROM dbo.TableCountHistory WHERE TableName='Missing'")).Tables[0].Rows[0].IsNull(0));
        Assert.Equal("CompletedWithErrors", (await Query("SELECT Status FROM dbo.RunLog WHERE RunId=3")).Tables[0].Rows[0][0]);
        var summary = (await Query("EXEC dbo.Dashboard")).Tables[0].Rows[0];
        Assert.Equal(1L, summary["Checks"]);
        Assert.Equal(0L, summary["Errors"]);
        Assert.Equal(1L, summary["Open findings"]);
    }
}
