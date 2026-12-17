using System.Data;

namespace MetaDataQuality.Tests;

public sealed partial class CurrentReportingSqlServerIntegrationTests
{
    [Fact]
    public async Task PublicationKeepsTheEntirePreviousAssessmentUntilItsReplacementSucceeds()
    {
        await Register("c1", "t1", "Orders", 5);
        await Execute($"""
            UPDATE dbo.CheckCatalog SET ReviewDefinitionHash=0x41;
            INSERT dbo.CheckTransform VALUES (N'{database}',N'c1',N't2',N'Invoices');
            INSERT dbo.AssessmentTransform(AssessmentId,TransformNo,TransformScriptId,[Transform])
            VALUES (1,1,N't1',N'Orders'),(1,2,N't2',N'Invoices');
            INSERT dbo.AssessmentCandidate(AssessmentId,CandidateNo,CandidateId,CheckName,GenerationOutcome,ReviewDefinitionHash)
            VALUES (1,1,N'c1',N'c1',N'Generated measurement',0x41);
            INSERT dbo.AssessmentPlacement VALUES (1,1,1),(1,1,2);
            INSERT dbo.AssessmentFinding(AssessmentId,FindingNo,TransformNo,ObservationId,FindingClass,Category,SiteId,Explanation)
            VALUES (1,1,1,N'a',N'Target contract violation',N'Length',N'field',N'Old contract');
            """);
        var first = Assert.Single((await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable());
        Assert.Equal("Old contract", first["Evidence"]);
        var pending = Assert.Single((await Query(GrafanaPanel(0).Sql)).Tables[0].AsEnumerable(),
            r => Equals(r["Population"], "Sources"));
        Assert.Equal("Pending", pending["PublicationStatus"]);
        Assert.Equal(false, pending["HasPublishedResults"]);
        await Measure();

        // The same relationship moves to c2. An unrelated check now owns c1.
        await Execute($"""
            INSERT dbo.Assessment(SourceDatabaseName,PackHash) VALUES (N'{database}',0x02);
            DELETE dbo.CheckTransform;
            DELETE dbo.CheckCatalog;
            DELETE dbo.TestMeasurement;
            INSERT dbo.AssessmentTransform(AssessmentId,TransformNo,TransformScriptId,[Transform])
            VALUES (2,1,N't1',N'Payments'),(2,2,N't2',N'Orders'),(2,3,N't3',N'Invoices');
            INSERT dbo.AssessmentCandidate(AssessmentId,CandidateNo,CandidateId,CheckName,GenerationOutcome,ReviewDefinitionHash)
            VALUES (2,1,N'c1',N'c1',N'Generated measurement',0x42),(2,2,N'c2',N'c2',N'Generated measurement',0x41);
            INSERT dbo.AssessmentPlacement VALUES (2,1,1),(2,2,2),(2,2,3);
            INSERT dbo.AssessmentFinding(AssessmentId,FindingNo,TransformNo,ObservationId,FindingClass,Category,SiteId,Explanation)
            VALUES (2,1,1,N'b',N'Target contract violation',N'Scale',N'field',N'New contract');
            """);
        await Register("c1", "t1", "Payments", 0);
        await Register("c2", "t2", "Orders", 17);
        await Execute($"""
            INSERT dbo.CheckTransform VALUES (N'{database}',N'c2',N't3',N'Invoices');
            UPDATE dbo.CheckCatalog SET ReviewDefinitionHash=CASE WHEN CandidateId=N'c1' THEN 0x42 ELSE 0x41 END;
            UPDATE dbo.CheckSource SET AssessmentId=2;
            """);
        await AssertPublished("Pending", "Length", "Old contract", 5, reviewed: false);
        await Execute($"""
            DECLARE @run bigint;
            EXEC dbo.StartCheckRun @SourceDatabaseName=N'{database}',@RunId=@run OUTPUT,@EmitPlan=0;
            EXEC dbo.ExecuteCheck @RunId=@run,@CandidateId=N'c2';
            EXEC dbo.MarkNoIssue @RunId=1,@CheckNo=1,@TransformScriptId=N't1',@Reason=N'Expected in Orders';
            """);
        await AssertPublished("Running", "Length", "Old contract", 5);

        await Execute("EXEC dbo.FinishCheckRun @RunId=2,@Interrupted=1,@EmitResults=0;");
        await AssertPublished("Failed", "Length", "Old contract", 5);
        await Execute("UPDATE dbo.CheckCatalog SET SummaryBody=N'SELECT * FROM dbo.Absent' WHERE CandidateId=N'c1';");
        await Measure();
        await AssertPublished("Incomplete", "Length", "Old contract", 5);
        await Execute("UPDATE dbo.CheckCatalog SET SummaryBody=N'SELECT * FROM dbo.TestMeasurement' WHERE CandidateId=N'c1';");
        await Measure();
        await AssertPublished(null, "Scale", "New contract", 17);

        async Task AssertPublished(string? notice, string category, string contract, int rows, bool reviewed = true)
        {
            var groups = (await Query(GrafanaPanel(0).Sql)).Tables[0].AsEnumerable().ToDictionary(r => (string)r["Population"]);
            var panel = groups["Sources"];
            Assert.Equal(notice, panel.Field<string>("PublicationStatus"));
            Assert.Equal(true, panel["HasPublishedResults"]);
            if (notice == "Running")
            {
                Assert.Equal(1, Convert.ToInt32(panel["FinishedChecks"]));
                Assert.Equal(2, Convert.ToInt32(panel["PlannedChecks"]));
            }
            Assert.Equal(category, groups["Structural"]["Label"]);
            Assert.Equal(2L, groups["Check findings"]["FindingCount"]);
            Assert.Equal(reviewed ? 1L : 2L, groups["Check findings"]["OpenCount"]);
            var ssms = await Query("EXEC dbo.Dashboard");
            Assert.Equal(notice ?? "Current", ssms.Tables[0].Rows[0]["Refresh"]);
            Assert.Equal(panel["FinishedChecks"], ssms.Tables[0].Rows[0]["Finished"]);
            Assert.Equal(panel["PlannedChecks"], ssms.Tables[0].Rows[0]["Planned"]);
            Assert.Equal(reviewed ? 2L : 3L, panel["TotalOpenFindings"]);
            Assert.Equal(panel["TotalOpenFindings"], ssms.Tables[0].Rows[0]["Open findings"]);
            var details = (await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable().ToArray();
            Assert.Equal(3, details.Length);
            Assert.Equal(contract, Assert.Single(details, r => Equals(r["ReviewStatus"], "Contract violation"))["Evidence"]);
            var runtime = details.Where(r => Equals(r["Finding"], "Missing references")).ToDictionary(r => (string)r["Transform"]);
            Assert.Equal(reviewed ? "Marked no issue" : "Awaiting review", runtime["Orders"]["ReviewStatus"]);
            if (reviewed) Assert.Equal("Expected in Orders", runtime["Orders"]["ReviewReason"]);
            Assert.Equal("Awaiting review", runtime["Invoices"]["ReviewStatus"]);
            if (notice == "Running")
            {
                var original = await CheckNotes((string)runtime["Orders"]["CheckSql"]);
                Assert.Equal("5 rows on the checked side had no match across the relationship.", original["Saved result"]);
                Assert.Equal("Expected in Orders", original["Review reason"]);
            }
            foreach (var (transform, finding) in runtime)
            {
                var saved = Assert.Single(ssms.Tables[1].AsEnumerable(),
                    r => Equals(r["Object"], transform) && Equals(r["Outcome"], "Suspect rows found"));
                Assert.Equal($"{rows} rows had no match.", finding["Evidence"]);
                Assert.Equal(finding["Evidence"], saved["Evidence"]);
                Assert.Equal(finding["CheckSql"], saved["Check SQL"]);
            }
        }
    }

    [Fact]
    public async Task OverlappingRefreshesPublishEachDatabaseIndependently()
    {
        var other = database + "_Other";
        await Register("c1", "t1", "Orders", 5);
        await Execute($"CREATE DATABASE [{other}]");
        try
        {
            await Execute($"""
                SELECT * INTO [{other}].dbo.TestMeasurement FROM dbo.TestMeasurement;
                INSERT dbo.Assessment(SourceDatabaseName,PackHash) VALUES (N'{other}',0x01),(N'{other}',0x02);
                INSERT dbo.CheckSource(SourceDatabaseName,AssessmentId) VALUES (N'{other}',2);
                INSERT dbo.AssessmentTransform(AssessmentId,TransformNo,TransformScriptId,[Transform])
                VALUES (1,1,N't1',N'Orders'),(2,1,N't1',N'Orders'),(3,1,N't1',N'Purchases');
                INSERT dbo.AssessmentCandidate(AssessmentId,CandidateNo,CandidateId,CheckName,GenerationOutcome)
                VALUES (1,1,N'c1',N'c1',N'Generated measurement'),(2,1,N'c1',N'c1',N'Generated measurement'),
                    (3,1,N'c1',N'c1',N'Generated measurement');
                INSERT dbo.AssessmentPlacement VALUES (1,1,1),(2,1,1),(3,1,1);
                INSERT dbo.CheckCatalog(SourceDatabaseName,CandidateId,CheckName,SummaryView,WithClause,SummaryBody,DetailSql,PerInputRow)
                SELECT N'{other}',CandidateId,CheckName,SummaryView,WithClause,SummaryBody,DetailSql,PerInputRow
                FROM dbo.CheckCatalog WHERE SourceDatabaseName=N'{database}';
                INSERT dbo.CheckTransform VALUES (N'{other}',N'c1',N't1',N'Orders');
                EXEC dbo.Run @SourceDatabaseName=N'{database}',@EmitResults=0;
                EXEC dbo.Run @SourceDatabaseName=N'{other}',@EmitResults=0;
                UPDATE dbo.TestMeasurement SET TotalSuspectCount=17;
                UPDATE dbo.CheckSource SET AssessmentId=3 WHERE SourceDatabaseName=N'{other}';
                UPDATE dbo.CheckTransform SET [Transform]=N'Purchases' WHERE SourceDatabaseName=N'{other}';
                UPDATE [{other}].dbo.TestMeasurement SET TransformViews=N'Purchases', TotalSuspectCount=41;
                DECLARE @a bigint, @b bigint;
                EXEC dbo.StartCheckRun @SourceDatabaseName=N'{database}',@RunId=@a OUTPUT,@EmitPlan=0;
                EXEC dbo.StartCheckRun @SourceDatabaseName=N'{other}',@RunId=@b OUTPUT,@EmitPlan=0;
                EXEC dbo.ExecuteCheck @RunId=@a,@CandidateId=N'c1';
                EXEC dbo.ExecuteCheck @RunId=@b,@CandidateId=N'c1';
                EXEC dbo.FinishCheckRun @RunId=@b,@EmitResults=0;
                """);
            var findings = (await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable().ToDictionary(r => (string)r["Source"]);
            Assert.Equal("5 rows had no match.", findings[database]["Evidence"]);
            Assert.Equal("Purchases", findings[other]["Transform"]);
            Assert.Equal("41 rows had no match.", findings[other]["Evidence"]);
            var states = (await Query("SELECT * FROM dbo.AssessmentPublication")).Tables[0].AsEnumerable()
                .ToDictionary(r => (string)r["SourceDatabaseName"], r => (string)r["PublicationStatus"]);
            Assert.Equal("Running", states[database]);
            Assert.Equal("Current", states[other]);
            await Execute("EXEC dbo.FinishCheckRun @RunId=3,@Interrupted=1,@EmitResults=0;");
            var retained = Assert.Single((await Query(GrafanaPanel(1).Sql)).Tables[0].AsEnumerable(), r => Equals(r["Source"], database));
            Assert.Equal("5 rows had no match.", retained["Evidence"]);
        }
        finally { await Execute($"DROP DATABASE [{other}]"); }
    }
}
