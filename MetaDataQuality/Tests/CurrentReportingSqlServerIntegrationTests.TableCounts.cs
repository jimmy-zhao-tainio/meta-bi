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
    public async Task TableCountsDashboardUsesOnlyCurrentTablesAndAdjacentWholeSourceSamples()
    {
        await Execute($"""
            INSERT dbo.MonitoredTable(SourceDatabaseName,SchemaName,TableName,Active)
            SELECT N'{database}',N'dbo',t,1 FROM (VALUES(N'Increasing'),(N'Decreasing'),(N'Flat'),(N'Gap'),(N'From zero')) v(t);
            INSERT dbo.RunLog(SourceDatabaseName,Status,StartedAtUtc,CompletedAtUtc)
            VALUES (N'{database}',N'Completed','20260101','20260101'),(N'{database}',N'Completed','20260102','20260102'),
                   (N'{database}',N'CompletedWithErrors','20260103','20260103'),(N'{database}',N'Completed','20260104','20260104');
            INSERT dbo.TableRowCount(RunId,TableId,EstimatedRows)
            SELECT r.RunId,t.TableId,CASE t.TableName
                WHEN N'Increasing' THEN r.RunId*10
                WHEN N'Decreasing' THEN 5-r.RunId
                WHEN N'Flat' THEN 9000000000
                WHEN N'Gap' THEN CASE WHEN r.RunId<>3 THEN 100 END
                WHEN N'From zero' THEN CASE WHEN r.RunId=4 THEN 3 ELSE 0 END END
            FROM dbo.MonitoredTable t CROSS JOIN dbo.RunLog r;
            CREATE USER TableReader WITHOUT LOGIN;
            GRANT SELECT ON dbo.MonitoredTables TO TableReader;
            GRANT SELECT ON dbo.TableCountHistory TO TableReader;
            GRANT SELECT ON dbo.TableCountRanking TO TableReader;
            GRANT SELECT ON dbo.MonitoringFindingLocations TO TableReader;
            """);

        var path = Path.Combine(CliTestRunner.FindRepositoryRoot(), "MetaDataQuality", "Grafana", "table-monitoring.json");
        using var doc = JsonDocument.Parse(await File.ReadAllBytesAsync(path));
        var board = doc.RootElement;
        var panels = board.GetProperty("panels").EnumerateArray()
            .Select(panel => panel.GetProperty("targets")[0].GetProperty("rawSql").GetString()!).ToArray();
        var variables = board.GetProperty("templating").GetProperty("list").EnumerateArray().ToArray();
        async Task<DataTable> Read(string query, string rank = "Rows", int top = 5, string table = "0", string from = "20260101")
        {
            var sql = query.Replace("${database:sqlstring}", $"'{database}'").Replace("${rank:sqlstring}", $"'{rank}'")
                .Replace("${table:sqlstring}", $"'{table}'").Replace("${limit:sqlstring}", $"'{top}'")
                .Replace("$__timeFrom()", $"'{from}'").Replace("$__timeTo()", "'20260104'")
                .Replace("$__timeFilter(h.ObservedAtUtc)", $"h.ObservedAtUtc BETWEEN '{from}' AND '20260104'");
            return (await Query(sql)).Tables[0];
        }

        await Execute("EXECUTE AS USER = 'TableReader';");
        try
        {
            Assert.Equal(database, (await Read(variables[0].GetProperty("query").GetString()!)).Rows[0][0]);
            var choices = await Read(variables[3].GetProperty("query").GetString()!);
            var gap = (string)Assert.Single(choices.AsEnumerable(), row => Equals(row["__text"], "[dbo].[Gap]"))["__value"];
            Assert.Equal(5, (await Read(panels[0])).Rows[0]["Counts recorded"]);
            Assert.Equal(4, (await Read(panels[1], top: 1)).Rows.Count);
            Assert.Equal(9000000000L, (await Read(panels[1], top: 1)).Rows[0]["value"]);
            var differences = (await Read(panels[2], table: gap)).AsEnumerable().Select(r => r["value"]);
            Assert.Equal(new object[] { DBNull.Value, 0L, DBNull.Value, DBNull.Value }, differences);
            var first = new[] { "Flat", "Increasing", "Decreasing", "Decreasing", "Increasing", "From zero", "Gap" };
            var options = variables[1].GetProperty("options").EnumerateArray().ToArray();
            Assert.Equal(first.Length, options.Length);
            for (var i = 0; i < first.Length; i++)
            {
                var row = Assert.Single((await Read(panels[3], options[i].GetProperty("value").GetString()!, 1)).AsEnumerable());
                Assert.Equal($"[dbo].[{first[i]}]", row["Table"]);
            }
            var growth = (await Read(panels[3], "Growth", from: "20260103")).Rows;
            Assert.Equal(2, growth.Count);
            Assert.Equal(2, growth[0]["Counts"]);
            Assert.Equal(Math.Sqrt(50), (double)growth[0]["Row std. dev."], 8);
            Assert.True(growth[1].IsNull("Change %"));
            Assert.Empty((await Read(panels[4])).Rows);
        }
        finally { await Execute("REVERT;"); }
        await Execute("DELETE dbo.CheckSource;");
        Assert.Empty((await Read(panels[3])).Rows);
        Assert.Equal(20, (await Query("SELECT * FROM dbo.TableCountHistory")).Tables[0].Rows.Count);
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
