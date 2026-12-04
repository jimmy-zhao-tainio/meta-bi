using System.Data;
using System.Text.Json;
using System.Text.RegularExpressions;
using MetaBi.Tests.Common;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Tests;

public sealed class GrafanaReportingTests
{
    [Fact, Trait("Category", "Integration")]
    public async Task MonitoringUsesActiveAssessmentsAndFinishedWholeSourceRunsWithOnlyAggregateViewAccess()
    {
        var db = "DqGrafana_" + Guid.NewGuid().ToString("N");
        await using var connection = new SqlConnection("Server=.;Database=master;Integrated Security=true;TrustServerCertificate=true;Encrypt=false;Pooling=false");
        await connection.OpenAsync();
        async Task Exec(string sql)
        {
            await using var command = new SqlCommand(sql, connection);
            await command.ExecuteNonQueryAsync();
        }
        await Exec($"CREATE DATABASE [{db}]");
        try
        {
            connection.ChangeDatabase(db);
            foreach (var file in new[] { "MetaDQ.Operational.sql", "MetaDQ.Explain.sql", "MetaDQ.Reporting.sql" })
            {
                var sql = (await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, file)))
                    .Replace("[MetaDQ]", $"[{db}]", StringComparison.Ordinal).Replace("N'MetaDQ'", $"N'{db}'", StringComparison.Ordinal);
                foreach (var batch in Regex.Split(sql, @"(?m)^GO\s*$").Where(b => !string.IsNullOrWhiteSpace(b))) await Exec(batch);
            }
            async Task<DataTable> Query(string sql)
            {
                sql = Regex.Replace(sql, @"\$__timeFilter\(([\w.]+)\)", "$1 BETWEEN '20000101' AND '20990101'");
                await using var command = new SqlCommand(sql, connection);
                await using var reader = await command.ExecuteReaderAsync();
                var table = new DataTable();
                table.Load(reader);
                return table;
            }

            var dashboards = Path.Combine(CliTestRunner.FindRepositoryRoot(), "MetaDataQuality", "Grafana");
            using var doc = JsonDocument.Parse(await File.ReadAllBytesAsync(Assert.Single(Directory.GetFiles(dashboards, "*.json"))));
            var board = doc.RootElement;
            Assert.Empty(board.GetProperty("templating").GetProperty("list").EnumerateArray());
            Assert.Empty(board.GetProperty("links").EnumerateArray());
            var panels = board.GetProperty("panels").EnumerateArray().Where(p => p.TryGetProperty("targets", out _)).ToArray();
            Assert.DoesNotContain(panels, p => p.GetProperty("type").GetString() == "table");
            Assert.DoesNotContain("viewPanel=", board.GetRawText());
            var empty = Assert.Single((await Query("SELECT * FROM dbo.MonitoringOverview")).AsEnumerable());
            Assert.True(empty.IsNull("Assessed"));
            Assert.True(empty.IsNull("Executed"));

            await Exec("""
                INSERT dbo.Assessment(SourceDatabaseName, PackHash, BindingAnalysisId, RegisteredAtUtc)
                VALUES ('Example',0x01,'original','20260101'),('Example',0x02,NULL,'20260202'),('Other',0x03,'other','20260203');
                INSERT dbo.CheckSource VALUES('Example',1),('Other',3);
                INSERT dbo.AssessmentTransform VALUES
                    (1,1,'t1','Transform one','Validation failed'),(1,2,'t2','Transform two','Validated'),
                    (3,1,'t1','Transform one','Validated');
                INSERT dbo.AssessmentFinding(AssessmentId,FindingNo,TransformNo,ObservationId,FindingClass,Category,
                    SiteId,FieldId,Explanation,ObservedValue,ExpectedValue)
                VALUES (1,1,1,'f1','Target contract violation','Data type mismatch','site1',N'Fält 1','first','text','int'),
                    (1,2,1,'f2','Target contract violation','Data type mismatch','site2',N'Fält 2','second','date','int'),
                    (1,3,1,'f3','Join comparison limitation','Join comparison unavailable','site3',NULL,'third',NULL,NULL),
                    (1,4,1,'f4','Validation limitation','Write type unresolved','site4',NULL,'fourth',NULL,NULL);
                INSERT dbo.AssessmentCandidate(AssessmentId,CandidateNo,CandidateId,CheckName,GenerationOutcome)
                VALUES (1,1,'check','Check','Generated measurement'),(1,2,'skip','Skipped','Cannot generate'),
                    (1,3,'error','Error','Generated measurement'),(1,4,'pattern','Pattern','Generated pattern review');
                INSERT dbo.AssessmentPlacement VALUES(1,1,1),(1,1,2),(1,2,1);
                INSERT dbo.RunLog(SourceDatabaseName,AssessmentId,Status,StartedAtUtc,CompletedAtUtc,TransformScriptId) VALUES
                    ('Example',1,'Completed','20260101','20260101',NULL),
                    ('Example',1,'CompletedWithErrors','20260103','20260103',NULL),
                    ('Example',1,'Completed','20260104','20260104','t1'),
                    ('Example',1,'Running','20260105',NULL,NULL);
                INSERT dbo.RunCheck(RunId,CandidateId,SummaryView,StartedAtUtc,CompletedAtUtc,MeasurementSql,ErrorMessage)
                VALUES (1,'check','r','20260101','20260101',N'  SELECT N''Månad'';  ',NULL),
                       (2,'check','r','20260103','20260103',N'SELECT 99;',NULL),
                       (2,'error','r','20260103','20260103',NULL,'test error'),
                       (2,'pattern','r','20260103','20260103',NULL,NULL);
                INSERT dbo.FindingLog(RunId,CandidateId,FindingGroupCount,TotalSuspectCount,OutputMode,
                    DQView,Issue,Relationship,TransformViews,GeneratedView,RecommendedAction,FindingTitle)
                VALUES (1,'check',0,0,'RuntimeCheck','r','issue','join','t1','r','review','Missing references'),
                       (2,'check',1,5,'RuntimeCheck','r','issue','join','t1','r','review','Missing references'),
                       (2,'pattern',1,1,'SemanticReviewFinding','r','issue','join','t1','r','review','Pattern');
                INSERT dbo.FindingReview(RunId,CandidateId,ReviewedBy,Reason) VALUES(2,'check','reviewer','Reviewed');
                CREATE USER DashboardReader WITHOUT LOGIN;
                """);
            var historicalSql = await Query("SELECT MeasurementSql FROM dbo.MeasurementEvidence WHERE RunId=1");
            Assert.Equal("  SELECT N'Månad';  ", historicalSql.Rows[0][0]);
            var categories = (await Query("SELECT Population, Category, Findings FROM dbo.MonitoringDistribution")).AsEnumerable();
            Assert.Equal(2L, Assert.Single(categories, r => (string)r["Category"] == "Data type mismatch")["Findings"]);
            Assert.Equal(1L, Assert.Single(categories, r => (string)r["Category"] == "Missing references")["Findings"]);
            Assert.Equal(2, categories.Count(r => (string)r["Population"] == "Limitations"));
            foreach (var view in new[] { "MonitoringOverview", "MonitoringAssessment", "MonitoringRun" })
                await Exec($"GRANT SELECT ON dbo.{view} TO DashboardReader");
            await Exec("EXECUTE AS USER = 'DashboardReader';");
            var denied = await Assert.ThrowsAsync<SqlException>(() => Query("SELECT * FROM dbo.MeasurementEvidence"));
            Assert.Equal(229, denied.Number);

            var results = new Dictionary<int, DataTable>();
            foreach (var panel in panels)
            {
                var target = Assert.Single(panel.GetProperty("targets").EnumerateArray());
                results.Add(panel.GetProperty("id").GetInt32(), await Query(target.GetProperty("rawSql").GetString()!));
            }
            var overview = Assert.Single((await Query("SELECT * FROM dbo.MonitoringOverview")).AsEnumerable());
            Assert.Equal(3L, overview["Assessed"]);
            Assert.InRange((decimal)overview["ValidatedPercent"], 66.66m, 66.67m);
            Assert.Equal(1L, overview["Affected"]);
            Assert.Equal(2L, overview["Violations"]);
            Assert.Equal(2L, overview["Sources"]);
            Assert.Equal(1L, overview["MeasuredSources"]);
            Assert.Equal(new DateTime(2026,1,3), overview["LatestMeasurementUtc"]);
            Assert.Equal(2L, overview["Generated"]);
            Assert.Equal(1L, overview["CannotGenerate"]);
            Assert.Equal(2L, overview["Executed"]);
            Assert.Equal(1L, overview["Errors"]);
            Assert.Equal(0L, overview["ClearResults"]);
            Assert.Equal(1L, overview["Suspect"]);
            Assert.Equal(1L, overview["Dismissed"]);
            Assert.Equal(0L, overview["AwaitingReview"]);
            Assert.Equal(new (string, long, string?)[]
            {
                ("Transforms with violations", 1, "suffix: of 3"),
                ("Checks generated", 2, "suffix: of 3"),
                ("Checks with suspect rows", 1, "suffix: of 2"),
                ("Execution errors", 1, null)
            }, results[1].AsEnumerable().Select(r => ((string)r["Indicator"], (long)r["Amount"], r.Field<string>("Unit"))));
            Assert.Contains("1/2 sources", (string)results[3].Rows[0]["Measurement run finished"]);
            var trend = results[11].AsEnumerable();
            Assert.Contains(trend, r => (string)r["metric"] == "Transforms with violations · Example" && r.IsNull("value"));
            Assert.Contains(trend, r => (string)r["metric"] == "Transforms with violations · Other" && (decimal)r["value"] == 0m);
            Assert.Equal(new decimal[] { 0m, 50m }, trend
                .Where(r => (string)r["metric"] == "Measurements with suspect rows · Example")
                .Select(r => (decimal)r["value"]));

            await Exec("REVERT; UPDATE dbo.CheckSource SET AssessmentId=2 WHERE SourceDatabaseName='Example';");
            var awaiting = Assert.Single((await Query("SELECT * FROM dbo.MonitoringOverview")).AsEnumerable());
            Assert.Equal(1L, awaiting["AssessedSources"]);
            Assert.Equal(0L, awaiting["MeasuredSources"]);
            Assert.True(awaiting.IsNull("Executed"));
            Assert.True(awaiting.IsNull("LatestMeasurementUtc"));
            Assert.Equal(0L, awaiting["Affected"]);
            var summarySql = panels.Single(p => p.GetProperty("id").GetInt32() == 1)
                .GetProperty("targets")[0].GetProperty("rawSql").GetString()!;
            var summary = (await Query(summarySql)).AsEnumerable().ToDictionary(r => (string)r["Indicator"]);
            Assert.Equal(0L, summary["Transforms with violations"]["Amount"]);
            Assert.Equal("suffix: of 1", summary["Transforms with violations"]["Unit"]);
            Assert.True(summary["Checks with suspect rows"].IsNull("Amount"));
            Assert.True(summary["Checks with suspect rows"].IsNull("Unit"));
        }
        finally
        {
            await connection.CloseAsync();
            await connection.OpenAsync();
            await Exec($"DROP DATABASE [{db}]");
        }
    }
}
