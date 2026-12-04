using System.Data;
using System.Text.Json;
using System.Text.RegularExpressions;
using MetaBi.Tests.Common;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Tests;

public sealed class GrafanaReportingTests
{
    [Fact, Trait("Category", "Integration")]
    public async Task ImportedPanelQueriesReconcileAndDrillIntoSavedEvidenceWithOnlySelectOnViews()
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
            await Exec("""
                INSERT dbo.Assessment(SourceDatabaseName, PackHash, BindingAnalysisId)
                VALUES ('Example',0x01,'first'),('Example',0x02,NULL),('Other',0x03,'other');
                INSERT dbo.AssessmentTransform VALUES
                (1,1,'t1','Example transform','Validation failed'),(1,2,'t2','Second transform','Validated');
                INSERT dbo.AssessmentFinding(AssessmentId,FindingNo,TransformNo,ObservationId,FindingClass,Category,
                    SiteId,FieldId,Explanation,ObservedValue,ExpectedValue)
                VALUES (1,1,1,'f1','Target contract violation','Data type mismatch','site1',N'Fält 1','first','text','int'),
                    (1,2,1,'f2','Target contract violation','Data type mismatch','site2',N'Fält 2','second','date','int'),
                    (1,3,1,'f3','Join comparison limitation','Join comparison unavailable','site3',NULL,'third',NULL,NULL);
                INSERT dbo.AssessmentCandidate(AssessmentId,CandidateNo,CandidateId,CheckName,GenerationOutcome)
                VALUES (1,1,'check','Check','Generated measurement'),(1,2,'skip','Skipped','Cannot generate');
                INSERT dbo.AssessmentPlacement VALUES(1,1,1),(1,1,2),(1,2,1);
                INSERT dbo.RunLog(SourceDatabaseName,AssessmentId,Status) VALUES('Example',1,'Completed'),('Example',2,'Completed');
                INSERT dbo.RunCheck(RunId,CandidateId,SummaryView,StartedAtUtc,CompletedAtUtc,MeasurementSql,DetailSql)
                VALUES (1,'check','r',SYSUTCDATETIME(),SYSUTCDATETIME(),N'  SELECT N''Månad'';  ',N'SELECT 2;'),
                       (2,'check','r',SYSUTCDATETIME(),SYSUTCDATETIME(),N'SELECT 99;',NULL);
                INSERT dbo.FindingLog(RunId,CandidateId,FindingGroupCount,TotalSuspectCount,OutputMode,
                    DQView,Issue,Relationship,TransformViews,GeneratedView,RecommendedAction)
                VALUES (1,'check',1,5,'RuntimeCheck','r','issue','join','t1','r','review'),
                       (2,'check',0,0,'RuntimeCheck','r','issue','join','t1','r','review');
                CREATE USER DashboardReader WITHOUT LOGIN;
                """);
            foreach (var view in new[] { "AssessmentHistory", "MeasurementRuns", "MeasurementEvidence", "CheckReview",
                "ReviewDetails", "TransformationCoverage", "ConformanceFindings", "CandidateCoverage" })
                await Exec($"GRANT SELECT ON dbo.{view} TO DashboardReader");
            await Exec("EXECUTE AS USER = 'DashboardReader';");
            var results = new Dictionary<(string Board, int Panel), DataTable>();
            var variables = new Dictionary<string, string>
            {
                ["assessment"]="1", ["run"]="1", ["check"]="1", ["review"]="Awaiting review",
                ["category"]="Data type mismatch", ["transform"]="0"
            };
            async Task<DataTable> Query(string sql)
            {
                sql = Regex.Replace(sql, @"\$\{(\w+):sqlstring\}", m => "'" + variables[m.Groups[1].Value].Replace("'", "''") + "'");
                sql = Regex.Replace(sql, @"\$__timeFilter\(([\w.]+)\)", "$1 BETWEEN '20000101' AND '20990101'");
                await using var cmd = new SqlCommand(sql, connection);
                await using var reader = await cmd.ExecuteReaderAsync();
                var table = new DataTable();
                table.Load(reader);
                return table;
            }
            var denied = await Assert.ThrowsAsync<SqlException>(() => Query("SELECT MeasurementSql FROM dbo.RunCheck"));
            Assert.Equal(229, denied.Number);
            var dashboards = Path.Combine(CliTestRunner.FindRepositoryRoot(), "MetaDataQuality", "Grafana");
            foreach (var path in Directory.GetFiles(dashboards, "*.json"))
            {
                using var doc = JsonDocument.Parse(await File.ReadAllBytesAsync(path));
                var board = doc.RootElement;
                foreach (var v in board.GetProperty("templating").GetProperty("list").EnumerateArray())
                    if (v.GetProperty("type").GetString() == "query")
                        Assert.NotEmpty((await Query(v.GetProperty("query").GetString()!)).Rows.Cast<DataRow>());
                foreach (var panel in board.GetProperty("panels").EnumerateArray())
                {
                    var target = Assert.Single(panel.GetProperty("targets").EnumerateArray());
                    results.Add((Path.GetFileNameWithoutExtension(path), panel.GetProperty("id").GetInt32()),
                        await Query(target.GetProperty("rawSql").GetString()!));
                }
            }
            Assert.Equal(new long[] { 2, 2, 1, 1 }, Enumerable.Range(1,4).Select(n => (long)results[("overview",n)].Rows[0][0]));
            var category = Assert.Single(results[("structural",1)].AsEnumerable());
            Assert.Equal(2L, category["Findings"]);
            Assert.Equal(1, category["Affected transformations"]);
            var details = results[("structural",2)].AsEnumerable().ToArray();
            Assert.Equal(new[] { ("Fält 1","text","int"), ("Fält 2","date","int") },
                details.Select(r => ((string)r["Target field"], (string)r["Observed"], (string)r["Expected"])));
            var generated = Assert.Single(results[("coverage",2)].AsEnumerable(), r => (string)r[0]=="Generated measurement");
            Assert.Equal(1,generated["Unique candidates"]);
            Assert.Equal(2L,generated["Placements"]);
            Assert.Single(results[("coverage",4)].AsEnumerable());
            Assert.Single(results[("coverage",5)].AsEnumerable());
            var evidence = results[("data",3)].AsEnumerable().ToDictionary(r => (string)r[0],r => (string)r[1]);
            Assert.Equal("  SELECT N'Månad';  ", evidence["Executed measurement SQL"]);
            Assert.Equal("SELECT 2;", evidence["Check detail SQL"]);
            Assert.Equal("Suspect rows found", evidence["Outcome"]);
            var history = results[("history",2)].AsEnumerable().ToArray();
            Assert.Equal(new long[] { 2,1 }, history.Select(r => (long)r["Assessment"]));
            Assert.True(history[0].IsNull("Contract violations"));
            await Exec("REVERT;");
        }
        finally
        {
            await connection.CloseAsync();
            await connection.OpenAsync();
            await Exec($"DROP DATABASE [{db}]");
        }
    }
}
