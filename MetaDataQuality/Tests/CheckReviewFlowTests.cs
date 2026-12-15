using System.Data;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Tests;

public sealed partial class CurrentReportingSqlServerIntegrationTests
{
    [Fact]
    public async Task WholeSourceResultSupportsSeparateDecisionsOnTheSavedPlacements()
    {
        await Register("shared", "t1", "Orders", 5);
        await Execute($"""
            INSERT dbo.CheckTransform VALUES (N'{database}',N'shared',N't''ö',N'Invoices');
            INSERT dbo.Assessment(SourceDatabaseName,PackHash) VALUES (N'{database}',0x02);
            INSERT dbo.AssessmentTransform(AssessmentId,TransformNo,TransformScriptId,[Transform])
            VALUES (1,1,N't1',N'Orders'), (1,2,N't''ö',N'Invoices'), (1,3,N'other',N'Unrelated'),
                   (2,1,N'newOrders',N'Orders'), (2,2,N'newInvoices',N'Invoices');
            INSERT dbo.AssessmentCandidate(AssessmentId,CandidateNo,CandidateId,CheckName,GenerationOutcome,ReviewDefinitionHash)
            SELECT AssessmentId,1,N'shared',N'shared',N'Generated measurement',0x42 FROM dbo.Assessment;
            INSERT dbo.AssessmentPlacement VALUES (1,1,1),(1,1,2),(2,1,1),(2,1,2);
            UPDATE dbo.CheckCatalog SET ReviewDefinitionHash=0x42;
            """);

        async Task AssertFindings(long open)
        {
            var panel = (await Query(GrafanaPanel(0).Sql)).Tables[0].AsEnumerable();
            var source = Assert.Single(panel, row => Equals(row["Population"], "Sources"));
            Assert.Equal(open, source["TotalOpenFindings"]);
            Assert.Equal(open, source["OpenFindingCount"]);
            Assert.Equal(2 - open, source["DismissedCount"]);
            var overview = (await Query("SELECT * FROM dbo.MonitoringOverview")).Tables[0].Rows[0];
            Assert.Equal(1L, overview["Executed"]);
            Assert.Equal(2L, overview["Suspect"]);
            Assert.Equal(open, overview["AwaitingReview"]);
            Assert.Equal(2 - open, overview["Dismissed"]);
            var dashboard = await Query($"EXEC dbo.Dashboard @SourceDatabaseName=N'{database}', @Details=1;");
            Assert.Equal(1L, dashboard.Tables[0].Rows[0]["Checks with results"]);
            Assert.Equal(open, dashboard.Tables[0].Rows[0]["Open findings"]);
            Assert.Equal(open, dashboard.Tables[0].Rows[0]["Awaiting review"]);
            Assert.Equal(2 - open, dashboard.Tables[0].Rows[0]["Marked no issue"]);
            Assert.Equal(2L, Assert.Single(dashboard.Tables[1].AsEnumerable())["Count"]);
            Assert.Equal(2, dashboard.Tables[2].Rows.Count);
            var diagnostics = (await Query("EXEC dbo.Diagnostics;")).Tables[0].Rows[0];
            Assert.Equal(open, diagnostics["Awaiting review"]);
            Assert.Equal(2 - open, diagnostics["Marked no issue"]);
        }

        var batch = (await Query($"EXEC dbo.[Check] @SourceDatabaseName=N'{database}';")).Tables[0]
            .AsEnumerable().ToDictionary(row => (string)row["Transform"], row => (string)row["Next step"]);
        await AssertFindings(2);
        const string saved = "EXEC dbo.[Check] @RunId=1,@CheckNo=1";
        const string invoices = saved + ",@TransformScriptId=N't''ö';";
        Assert.False((await CheckNotes(saved)).ContainsKey("Dismiss finding"));
        await Assert.ThrowsAsync<SqlException>(() => Execute("EXEC dbo.MarkNoIssue @RunId=1,@CheckNo=1;"));
        await Assert.ThrowsAsync<SqlException>(() => Execute("EXEC dbo.MarkNoIssue @RunId=1,@CheckNo=1,@TransformScriptId=N'other';"));
        var first = await CheckNotes(batch["Invoices"]);
        Assert.Equal("Invoices", first["Transform"]);
        var mark = first["Dismiss finding"].TrimEnd(';');
        await Execute(mark + ",@Reason=N'Förväntat';");
        await Execute(mark + ",@Reason=N'Retry';");
        Assert.Equal("Förväntat", (await CheckNotes(invoices))["Review reason"]);
        var current = (await Query("SELECT * FROM dbo.CurrentCheckResults(1)")).Tables[0].AsEnumerable()
            .ToDictionary(r => (string)r["Transform"]);
        Assert.Equal("Awaiting review", current["Orders"]["ReviewDisposition"]);
        Assert.Equal("Dismissed by reviewer", current["Invoices"]["ReviewDisposition"]);
        Assert.Equal("Suspect rows found", current["Invoices"]["Outcome"]);
        await AssertFindings(1);
        Assert.Equal("Mixed", (await Query("SELECT ReviewDisposition FROM dbo.MonitoringMeasurement")).Tables[0].Rows[0][0]);
        var orders = await CheckNotes(batch["Orders"]);
        await Execute(orders["Dismiss finding"].TrimEnd(';') + ",@Reason=N'Orders only';");
        await AssertFindings(0);
        Assert.Equal("Dismissed by reviewer", (await Query("SELECT ReviewDisposition FROM dbo.MonitoringMeasurement")).Tables[0].Rows[0][0]);
        Assert.Equal(1L, (await Query("SELECT COUNT_BIG(*) FROM dbo.RunLog")).Tables[0].Rows[0][0]);
        Assert.Equal(1L, (await Query("SELECT COUNT_BIG(*) FROM dbo.CheckReview")).Tables[0].Rows[0][0]);
        Assert.Equal(2L, (await Query("SELECT COUNT_BIG(*) FROM dbo.FindingReview")).Tables[0].Rows[0][0]);

        await Execute("""
            UPDATE dbo.CheckSource SET AssessmentId=2;
            UPDATE dbo.CheckTransform SET TransformScriptId=N'new'+[Transform];
            UPDATE dbo.TestMeasurement SET TotalSuspectCount=17;
            """);
        await Measure();
        await AssertFindings(0);
        var retained = (await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable().ToDictionary(row => (string)row["Transform"]);
        Assert.Equal("Förväntat", retained["Invoices"]["ReviewReason"]);
        Assert.Equal("Orders only", retained["Orders"]["ReviewReason"]);
        var later = await CheckNotes("EXEC dbo.[Check] @RunId=2,@CheckNo=1,@TransformScriptId=N'newInvoices';");
        Assert.Equal("Förväntat", later["Review reason"]);
        Assert.StartsWith("17 rows", later["Saved result"], StringComparison.Ordinal);
        var original = await CheckNotes(later["Original review evidence"]);
        Assert.Equal("Invoices", original["Transform"]);
        Assert.Equal(first["Saved result"], original["Saved result"]);
        Assert.Equal("Förväntat", original["Review reason"]);
    }

    [Fact]
    public async Task OneCheckRunsOnceAndRequiresExplicitInvestigationAndRerun()
    {
        await Register("single", "t1", "Orders", 5);
        await Execute("""
            CREATE TABLE dbo.LiveReads (Kind varchar(10));
            UPDATE dbo.CheckCatalog SET
                MatchProbe=N'INSERT dbo.LiveReads VALUES (''probe''); SELECT @Matched=1,@Repeated=1,@Maximum=2;',
                EvidenceQuery=N'INSERT dbo.LiveReads VALUES (''sample''); SELECT TotalSuspectCount FROM dbo.TestMeasurement;';
            """);
        var command = $"EXEC dbo.[Check] @SourceDatabaseName=N'{database}', @Transform=N'Orders', @CandidateId=N'single';";
        var first = await CheckNotes(command);
        Assert.Equal("Suspect rows found", first["Outcome"]);
        Assert.StartsWith("5 rows", first["Saved result"], StringComparison.Ordinal);
        await Execute("UPDATE dbo.TestMeasurement SET TotalSuspectCount=17;");
        var saved = await CheckNotes(command);
        Assert.Equal(first["Saved result"], saved["Saved result"]);
        Assert.Equal(0L, (await Query("SELECT COUNT_BIG(*) FROM dbo.LiveReads")).Tables[0].Rows[0][0]);
        var investigated = await Query(saved["Investigate"]);
        Assert.Equal(17L, investigated.Tables[1].Rows[0]["TotalSuspectCount"]);
        Assert.Equal(2L, (await Query("SELECT COUNT_BIG(*) FROM dbo.LiveReads")).Tables[0].Rows[0][0]);
        Assert.Equal(1L, (await Query("SELECT COUNT_BIG(*) FROM dbo.RunLog")).Tables[0].Rows[0][0]);
        var rerun = await CheckNotes(saved["Run again"]);
        Assert.StartsWith("17 rows", rerun["Saved result"], StringComparison.Ordinal);
        Assert.Equal(2L, (await Query("SELECT COUNT_BIG(*) FROM dbo.RunLog")).Tables[0].Rows[0][0]);
        Assert.Equal(2L, (await Query("SELECT COUNT_BIG(*) FROM dbo.LiveReads")).Tables[0].Rows[0][0]);
    }

    private async Task<Dictionary<string, string>> CheckNotes(string command)
    {
        var table = Assert.Single((await Query(command)).Tables.Cast<DataTable>());
        return table.AsEnumerable().ToDictionary(row => (string)row["Topic"], row => (string)row["WhatToKnow"]);
    }
}
