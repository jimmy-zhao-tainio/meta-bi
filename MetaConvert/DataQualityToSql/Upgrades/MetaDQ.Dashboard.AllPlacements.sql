-- Run in SSMS against the instance hosting the existing MetaDQ database before importing the Grafana dashboard.
EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER PROCEDURE dbo.Measure
    @SourceDatabaseName sysname,
    @Transform nvarchar(512) = NULL,
    @IncludeClean bit = 0,
    @RunId bigint = NULL OUTPUT,
    @CandidateId nvarchar(256) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    EXEC dbo.Run @SourceDatabaseName=@SourceDatabaseName, @RunId=@RunId OUTPUT, @EmitResults=0,
        @Transform=@Transform, @CandidateId=@CandidateId;
    SELECT COALESCE(r.TransformName,r.Transforms) AS [Transform], COALESCE(r.FindingTitle,r.CheckName) AS [Check],
           r.[Why look],
           CONCAT(N''EXEC [MetaDQ].dbo.Explain @CheckNo = '',r.CheckNo,N'', @RunId = '',r.RunId,N'';'') AS [Next step], r.Outcome
    FROM dbo.ReviewDetails r
    WHERE r.RunId=@RunId AND (@IncludeClean=1 OR r.Outcome<>N''No suspect rows'')
    ORDER BY [Transform], [Check], r.CandidateId;
END;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER PROCEDURE [dbo].[Explain]
    @CheckNo bigint,
    @RunId bigint = NULL,
    @TransformScriptId nvarchar(512) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @RunId IS NULL
        SELECT @RunId = MAX(RunId) FROM dbo.RunLog;
    DECLARE @SourceDatabase sysname = (SELECT SourceDatabaseName FROM dbo.RunLog WHERE RunId=@RunId);

    DECLARE @Kind nvarchar(128), @Mode nvarchar(64), @Outcome nvarchar(64),
            @Title nvarchar(256), @Relationship nvarchar(512), @Transforms nvarchar(max),
            @MeasurementSql nvarchar(max), @DetailSql nvarchar(max), @Error nvarchar(max),
            @Probe nvarchar(max), @EvidenceQuery nvarchar(max), @ShowSample bit = 0,
            @CandidateId nvarchar(256), @Groups bigint, @Rows bigint, @PerInputRow bit,
            @ScopedTransform nvarchar(512), @PlacementId nvarchar(512), @PlacementName nvarchar(512), @AssessmentId bigint,
            @ReviewedBy sysname, @ReviewReason nvarchar(1000), @ReviewDisposition nvarchar(40),
            @ReviewRunId bigint, @ReviewCheckNo bigint;

    SELECT @Kind = r.[CandidateKind], @Mode = r.[OutputMode], @Outcome = r.[Outcome],
           @Title = COALESCE(r.[FindingTitle], c.[CheckName], r.[CandidateId]),
           @Relationship = r.[CheckedRelationship], @Transforms = COALESCE(r.[TransformName], r.[Transforms]),
           @MeasurementSql = c.MeasurementSql, @DetailSql = c.DetailSql, @Probe = c.MatchProbe,
           @EvidenceQuery = c.EvidenceQuery, @CandidateId = r.CandidateId,
           @Groups = r.[FindingGroups], @Rows = r.[SuspectRows], @PerInputRow = c.[PerInputRow],
           @ScopedTransform = r.[TransformName], @ReviewedBy = r.[ReviewedBy], @ReviewReason = r.[ReviewReason],
           @ReviewDisposition = r.[ReviewDisposition], @AssessmentId = r.AssessmentId,
           @Error = CASE WHEN r.[Outcome] = N''Execution error'' THEN r.[Explanation] END
    FROM [MetaDQ].[dbo].[CheckReview] AS r
    JOIN dbo.RunCheck AS c ON c.RunId=r.RunId AND c.CandidateId=r.CandidateId
    WHERE r.[RunId] = @RunId AND r.[SourceDatabaseName] = @SourceDatabase AND r.[CheckNo] = @CheckNo;

    IF @Outcome IS NULL
        THROW 51000, N''Check not found for this run and database. Copy the command from MetaDQ.dbo.Dashboard.'', 1;

    IF @ReviewedBy IS NULL AND @Outcome IN (N''Suspect rows found'', N''Transform pattern identified'')
    BEGIN
        SELECT @PlacementId=TransformScriptId, @PlacementName=TransformName FROM dbo.RunLog WHERE RunId=@RunId;
        IF @PlacementId IS NULL AND @ScopedTransform IS NULL AND @TransformScriptId IS NOT NULL
        BEGIN
            SET @PlacementId=@TransformScriptId;
            SELECT @PlacementName=p.[Transform] FROM dbo.CandidateCoverage p
            WHERE p.AssessmentId=@AssessmentId AND p.CandidateId=@CandidateId COLLATE Latin1_General_100_BIN2
              AND p.TransformScriptId=@PlacementId COLLATE Latin1_General_100_BIN2;
            IF @PlacementName IS NULL
                SELECT @PlacementName=t.[Transform] FROM dbo.CheckTransform t
                JOIN dbo.CheckSource s ON s.SourceDatabaseName=t.SourceDatabaseName
                WHERE t.SourceDatabaseName=@SourceDatabase
                  AND (s.AssessmentId=@AssessmentId OR (s.AssessmentId IS NULL AND @AssessmentId IS NULL))
                  AND t.CandidateId=@CandidateId COLLATE Latin1_General_100_BIN2
                  AND t.TransformScriptId=@PlacementId COLLATE Latin1_General_100_BIN2;
        END;
        SELECT @ReviewedBy=d.ReviewedBy, @ReviewReason=d.Reason, @ReviewDisposition=d.Disposition,
               @ReviewRunId=d.RunId, @ReviewCheckNo=d.CheckNo
        FROM dbo.ApplicableFindingReview(@RunId,@CandidateId,@PlacementId,@PlacementName) d;
    END;

    DECLARE @Observed nvarchar(max), @Decision nvarchar(max), @Current nvarchar(max), @EvidenceError nvarchar(max);
    DECLARE @Matched bigint, @Repeated bigint, @Maximum bigint;
    DECLARE @Parameters nvarchar(256) = N''@Matched bigint OUTPUT, @Repeated bigint OUTPUT, @Maximum bigint OUTPUT'';
    DECLARE @context nvarchar(300) = N''USE '' + QUOTENAME(@SourceDatabase) + N'';'' + NCHAR(10);
    SET @DetailSql = @context + @DetailSql;
    SET @Probe = @context + @Probe;

    IF @Probe IS NOT NULL AND @Outcome IN (N''Suspect rows found'', N''No suspect rows'')
    BEGIN
        BEGIN TRY
            EXEC sys.sp_executesql @Probe, @Parameters, @Matched OUTPUT, @Repeated OUTPUT, @Maximum OUTPUT;
        END TRY
        BEGIN CATCH
            SET @EvidenceError = ERROR_MESSAGE();
        END CATCH;
    END;

    IF @Outcome = N''Suspect rows found''
    BEGIN
        IF @Kind = N''JoinMultiplicityExplosion'' AND @PerInputRow = 1
        BEGIN
            SET @Observed = CONCAT(@Groups, CASE WHEN @Groups = 1 THEN N'' input row matched'' ELSE N'' input rows each matched'' END, N'' more than once, producing '', @Rows, N'' joined rows.'');
            SET @Decision = N''Review the number of matches per input row against the intended cardinality of this join.'';
        END
        ELSE IF @Kind = N''OutputDuplicateRisk'' AND @Title = N''Repeated output key''
        BEGIN
            SET @Observed = CONCAT(@Groups, N'' repeated output keys across '', @Rows, N'' output rows.'');
            SET @Decision = N''Review the final view rows sharing the mapped target primary key.'';
        END
        ELSE IF @Kind IN (N''JoinMultiplicityExplosion'', N''OutputDuplicateRisk'', N''ImpliedJoinFanoutRisk'', N''ImpliedOutputDuplicateRisk'')
        BEGIN
            SET @Observed = CONCAT(@Groups, N'' join-key groups returned by the saved check ('', @Rows, N'' joined rows in those groups).'');
            SET @Decision = N''Joined rows sharing a key can come from separate input rows. The saved check leaves the effect on individual rows and the output key unresolved.'';
        END
        ELSE IF @Kind IN (N''OuterJoinNullExpansion'', N''LeftJoinAgainstUsuallyMandatoryRelationship'')
        BEGIN
            SET @Observed = CONCAT(@Rows, N'' preserved rows had no match under the checked relationship.'');
            SET @Decision = N''Each returned row has no match on the opposite side. If the relationship is required, check the missing lookup row or the join key. If the relationship is optional, keep the preserved row.'';
        END
        ELSE IF @Kind IN (N''JoinOrphan'', N''ImpliedForeignKeyMissingReference'', N''InnerJoinAgainstUsuallyOptionalRelationship'')
        BEGIN
            SET @Observed = CONCAT(@Rows, N'' rows on the checked side had no match across the relationship.'');
            SET @Decision = CASE WHEN @Kind = N''JoinOrphan''
                THEN N''Each returned row has no match on the opposite side. If the row holds a required reference, reconcile its key with the other table. If it is a lookup row, it had no references on the other side.''
                WHEN @Kind = N''ImpliedForeignKeyMissingReference''
                THEN N''Use the keys below to reconcile the checked references with the lookup. Check whether the missing key should be loaded or whether the reference should change.''
                ELSE N''These checked keys have no lookup match. For rows the transform must keep, review the inner join or load the missing lookup before running it.''
                END;
        END
        ELSE IF @Kind = N''ImpliedUniqueKeyViolation''
        BEGIN
            SET @Observed = CONCAT(@Groups, N'' lookup key groups repeated in the checked table.'');
            SET @Decision = N''If this combination of key columns must be unique, resolve the repeated records for the displayed keys. If the records represent distinct business entities, include the distinguishing column in the join.'';
        END
        ELSE
            SET @Observed = CONCAT(@Groups, N'' results were saved by this check.'');
    END
    ELSE IF @Outcome = N''Transform pattern identified''
    BEGIN
        SET @Observed = N''The saved comparison found a relationship or filter written differently in these transforms.'';
        SET @Decision = CASE @Kind
            WHEN N''MissingCommonFilter'' THEN N''Compare the displayed filter conditions. Decide whether this transform should include the rows that the common filter excludes.''
            WHEN N''IncompleteCompositeJoin'' THEN N''Compare the displayed join conditions. Check whether the key column missing from the different condition is required to identify one match.''
            WHEN N''SuspiciousExtraJoinPredicate'' THEN N''Compare the displayed conditions. Check whether the additional condition should exclude rows from this transform.''
            WHEN N''MinorityColumnEquivalence'' THEN N''Compare the columns in the displayed conditions. Check which of those keys represents the relationship this transform needs.''
            ELSE N''Compare the common and different conditions below. Confirm which one represents the relationship for the listed transform before changing it.''
            END;
    END
    ELSE IF @Outcome = N''No suspect rows''
        SET @Observed = N''This check found zero suspect groups in the saved run.'';
    ELSE IF @Outcome = N''Execution error''
        SET @Decision = N''SQL Server stopped this check. Resolve the error below, then rerun the checks to obtain a result.'';

    IF @Repeated IS NOT NULL
    BEGIN
        SET @Current = CASE WHEN @Matched = 0
            THEN N''No input row matches on the modeled base-table keys now. This data cannot demonstrate how many matches a populated key would get.''
            WHEN @Repeated = 0
            THEN CONCAT(@Matched, N'' input rows matched; each had exactly one match on these base-table keys.'')
            ELSE CONCAT(@Repeated, N'' input rows matched more than one row on these base-table keys. The most matches for one input row was '', @Maximum, N''.'')
            END;
        SET @Decision = CASE WHEN @Matched = 0
            THEN N''If inputs should match in this relationship, check the join keys or the load of the matching table.''
            WHEN @Repeated = 0
            THEN N''No correction is indicated for reuse of these keys. This check covers the named base-table join. Output grain is a separate check.''
            ELSE N''For each key below, MatchesPerInputRow is the number of matches per input row. If each input should match once, correct the repeated lookup keys or qualify the join with the key column that distinguishes those rows.''
            END;
        IF @Repeated > 0 SET @ShowSample = 1;
    END
    ELSE IF @Outcome = N''Suspect rows found'' AND @Mode = N''RuntimeCheck'' AND @DetailSql IS NOT NULL
    BEGIN
        SET @Current = N''The sample uses current data. An empty grid means the evidence query found no matching issues now.'';
        SET @ShowSample = 1;
    END
    ELSE IF @Outcome = N''Suspect rows found'' AND @DetailSql IS NULL
        SET @Current = N''This run predates stored evidence queries. Rerun the registered checks for current evidence.'';
    ELSE IF @Outcome = N''Transform pattern identified''
    BEGIN
        SET @ShowSample = 1;
        SET @EvidenceQuery = N''SELECT TOP (20) [RelationshipLabel] AS [Relationship], [TransformViews] AS [Transforms],
       [DominantPattern] AS [Common condition], [OutlierPattern] AS [Different condition]
FROM [MetaDQ].[dbo].[FindingLog]
WHERE [RunId] = '' + CONVERT(nvarchar(20), @RunId) + N'' AND [CandidateId] = N''''''
       + REPLACE(@CandidateId, N'''''''', N'''''''''''') + N''''''
ORDER BY [RelationshipLabel], [OutlierPattern], [FindingId];'';
    END;

    IF @EvidenceQuery IS NOT NULL AND @Outcome <> N''Transform pattern identified''
        SET @EvidenceQuery = @context + @EvidenceQuery;

    SELECT [Topic], [WhatToKnow]
    FROM (VALUES
        (0, N''Check'', CONVERT(nvarchar(max), @Title)),
        (1, N''Outcome'', @Outcome),
        (2, N''Saved result'', COALESCE(@Observed, N''-'')),
        (3, N''Transform'', @Transforms),
        (4, N''Relationship'', @Relationship),
        (5, N''What the data shows now'', @Current),
        (6, N''What to do'', @Decision),
        (7, N''SQL error'', @Error),
        (8, N''Match check error'', @EvidenceError),
        (9, N''Saved check query'', @MeasurementSql),
        (10, N''Review'', CASE WHEN @ReviewedBy IS NOT NULL THEN CONCAT(@ReviewDisposition, N'' ('', @ReviewedBy, N'')'') END),
        (11, N''Review reason'', @ReviewReason),
        (12, N''Review decision'', CASE WHEN @ScopedTransform IS NULL AND @ReviewedBy IS NULL AND @Outcome IN (N''Suspect rows found'',N''Transform pattern identified'')
            THEN N''To record a decision for a single transform, run MetaDQ.dbo.Measure with its source and @Transform, then open its evidence.'' END),
        (13, N''Dismiss finding'', CASE WHEN @ScopedTransform IS NOT NULL AND @ReviewedBy IS NULL
                                      AND @Outcome IN (N''Suspect rows found'', N''Transform pattern identified'') THEN
            CONCAT(N''EXEC [MetaDQ].dbo.MarkNoIssue @RunId = '', @RunId,
                   N'', @CheckNo = '', @CheckNo, N'';'') END),
        (14, N''Saved check definition'', CASE WHEN @MeasurementSql IS NULL THEN N''The exact check SQL was not captured for this historical run.'' END),
        (15, N''Check detail query'', @DetailSql),
        (16, N''Evidence query'', @EvidenceQuery),
        (17, N''Match probe query'', CASE WHEN @Probe IS NOT NULL THEN
            CONVERT(nvarchar(max),N''DECLARE @Matched bigint, @Repeated bigint, @Maximum bigint;'') + NCHAR(10) + @Probe
            + NCHAR(10) + N'';SELECT @Matched AS Matched, @Repeated AS Repeated, @Maximum AS MaximumMatches;'' END),
        (18, N''Original review evidence'', CASE WHEN @ReviewRunId<>@RunId THEN
            CONCAT(N''EXEC [MetaDQ].dbo.Explain @CheckNo = '', @ReviewCheckNo, N'', @RunId = '', @ReviewRunId, N'';'') END)
    ) AS notes([Position], [Topic], [WhatToKnow])
    WHERE NULLIF([WhatToKnow], N'''') IS NOT NULL
    ORDER BY [Position];

    IF @ShowSample=1 AND @EvidenceQuery IS NOT NULL
    BEGIN TRY
        EXEC sys.sp_executesql @EvidenceQuery;
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS [Evidence error];
    END CATCH;

    -- Early packs logged references to generated views. Preserve those references
    -- even when the underlying view has since been replaced or removed.
    IF @MeasurementSql IS NULL AND @DetailSql IS NULL AND EXISTS (
        SELECT 1 FROM dbo.FindingLog WHERE RunId=@RunId AND CandidateId=@CandidateId
            AND (DetailQuery IS NOT NULL OR ReviewQuery IS NOT NULL))
        SELECT DISTINCT @context + DetailQuery AS [Historical detail reference],
                        @context + ReviewQuery AS [Historical review reference]
        FROM dbo.FindingLog WHERE RunId=@RunId AND CandidateId=@CandidateId
            AND (DetailQuery IS NOT NULL OR ReviewQuery IS NOT NULL);
END;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.MonitoringFindingLocations AS
SELECT f.[Source], f.[Transform], display.Label AS Finding, COALESCE(h.Meaning,f.CheckDescription) AS Meaning,
       f.Evidence, f.AttemptNote, f.PlacementNote,
       CASE WHEN f.Outcome=N''Not run'' THEN f.Outcome
            WHEN f.[Review decision]=N''Dismissed by reviewer'' THEN N''Marked no issue''
            ELSE COALESCE(f.[Review decision], N''Contract violation'') END AS ReviewStatus, f.ReviewReason, f.[Measure SQL], f.Outcome, f.[Review decision] AS ReviewDecision
FROM dbo.DashboardWorklist f
CROSS APPLY (VALUES (CASE f.Finding WHEN N''Missing referenced rows'' THEN N''Missing references'' ELSE f.Finding END)) display(Label)
LEFT JOIN dbo.FindingTypeHelp h ON h.Label=display.Label;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER PROCEDURE dbo.Diagnostics
    @SourceDatabaseName sysname = NULL,
    @Transform nvarchar(max) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    -- Pin the registration while copying its current check list. Totals and drill-down
    -- share these rows even when a run completes during result delivery.
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
    SELECT s.SourceDatabaseName,s.AssessmentId,a.BindingAnalysisId,a.RegisteredAtUtc
    INTO #sources FROM dbo.CheckSource s WITH (HOLDLOCK) LEFT JOIN dbo.Assessment a ON a.AssessmentId=s.AssessmentId
    WHERE @SourceDatabaseName IS NULL OR s.SourceDatabaseName=@SourceDatabaseName
    UNION ALL SELECT DISTINCT l.SourceDatabaseName,NULL,NULL,NULL FROM dbo.RunLog l
    WHERE (@SourceDatabaseName IS NULL OR l.SourceDatabaseName=@SourceDatabaseName)
      AND NOT EXISTS (SELECT 1 FROM dbo.CheckSource s WHERE s.SourceDatabaseName=l.SourceDatabaseName);

    SELECT t.* INTO #transforms FROM dbo.TransformationCoverage t JOIN #sources s ON s.AssessmentId=t.AssessmentId
    WHERE @Transform IS NULL OR t.TransformScriptId=@Transform OR t.[Transform]=@Transform;
    SELECT f.* INTO #findings FROM dbo.ConformanceFindings f JOIN #sources s ON s.AssessmentId=f.AssessmentId
    WHERE @Transform IS NULL OR f.TransformScriptId=@Transform OR f.[Transform]=@Transform;
    SELECT c.* INTO #candidates FROM dbo.CandidateCoverage c JOIN #sources s ON s.AssessmentId=c.AssessmentId
    WHERE @Transform IS NULL OR c.TransformScriptId=@Transform OR c.[Transform]=@Transform;
    SELECT c.* INTO #checks FROM dbo.DashboardChecks c JOIN #sources s ON s.SourceDatabaseName=c.SourceDatabaseName
        AND (s.AssessmentId=c.AssessmentId OR s.AssessmentId IS NULL)
    WHERE @Transform IS NULL OR c.TransformScriptId=@Transform OR (c.[Transform]=@Transform AND c.PlacementNote IS NULL);
    COMMIT TRANSACTION;

    SELECT s.SourceDatabaseName AS [Source],s.AssessmentId AS [Assessment],
        CASE WHEN s.BindingAnalysisId IS NULL THEN N''Unavailable'' ELSE N''Available'' END AS [Binding evidence],
        CASE WHEN s.BindingAnalysisId IS NOT NULL THEN t.Assessed END AS [Assessed],
        CASE WHEN s.BindingAnalysisId IS NOT NULL THEN COALESCE(t.Violations,0) END AS [Contract violations],
        CASE WHEN s.BindingAnalysisId IS NOT NULL THEN t.WithViolations END AS [Transforms with violations],
        CASE WHEN s.BindingAnalysisId IS NOT NULL THEN COALESCE(t.Limitations,0) END AS [Assessment limitations],
        CASE WHEN s.BindingAnalysisId IS NOT NULL THEN t.Limited END AS [Transforms with limitations],
        c.Checks AS [Checks],c.Placements AS [Check placements],
        c.OpenChecks AS [Checks awaiting review], c.Errors AS [Checks with execution errors]
    FROM #sources s CROSS APPLY (
        SELECT COUNT_BIG(*) Assessed,
            SUM(ContractViolations) Violations,COUNT_BIG(CASE WHEN ContractViolations>0 THEN 1 END) WithViolations,
            SUM(Limitations) Limitations,COUNT_BIG(CASE WHEN Limitations>0 THEN 1 END) Limited
        FROM #transforms WHERE AssessmentId=s.AssessmentId
    ) t CROSS APPLY (
        SELECT COUNT(DISTINCT CandidateId) Checks,COUNT_BIG(TransformScriptId) Placements,
            COUNT(DISTINCT CASE WHEN ReviewDisposition=N''Awaiting review'' THEN CandidateId END) OpenChecks,
            COUNT(DISTINCT CASE WHEN LatestAttemptOutcome IN (N''Execution error'',N''Run interrupted'') THEN CandidateId END) Errors
        FROM #checks WHERE SourceDatabaseName=s.SourceDatabaseName
    ) c
    WHERE @Transform IS NULL OR t.Assessed>0 OR c.Checks>0 OR EXISTS(SELECT 1 FROM #candidates g WHERE g.AssessmentId=s.AssessmentId)
        OR EXISTS(SELECT 1 FROM #findings f WHERE f.AssessmentId=s.AssessmentId)
    ORDER BY [Source];

    SELECT SourceDatabaseName AS [Source],Outcome AS [Transformation outcome],COUNT_BIG(*) AS [Transformations]
    FROM #transforms GROUP BY SourceDatabaseName,Outcome ORDER BY [Source],Outcome;

    SELECT SourceDatabaseName AS [Source],FindingClass AS [Finding class],Category,
        COUNT_BIG(*) AS [Findings],COUNT(DISTINCT TransformNo) AS [Affected transformations]
    FROM #findings GROUP BY SourceDatabaseName,FindingClass,Category ORDER BY [Source],[Finding class],Findings DESC,Category;

    SELECT SourceDatabaseName AS [Source],GenerationOutcome AS [Generation outcome],
        COUNT(DISTINCT CandidateNo) AS [Unique candidates],COUNT_BIG(TransformNo) AS [Transform placements]
    FROM #candidates GROUP BY SourceDatabaseName,GenerationOutcome ORDER BY [Source],[Generation outcome];

    SELECT SourceDatabaseName AS [Source],Outcome AS [Outcome],ReviewDisposition AS [Review decision],
        COUNT(DISTINCT CandidateId) AS [Distinct checks in group],COUNT_BIG(TransformScriptId) AS [Transform placements],
        COUNT_BIG(CASE WHEN TransformScriptId IS NULL THEN 1 END) AS [Without recorded placement]
    FROM #checks GROUP BY SourceDatabaseName,Outcome,ReviewDisposition ORDER BY [Source],[Outcome],[Review decision];

    SELECT SourceDatabaseName AS [Source],[Transform],[Check],Outcome,ReviewDisposition AS [Review decision],[Why look],
        CheckedAtUtc AS [Last result UTC],RunId,[Next step],LatestAttemptOutcome AS [Latest attempt],
        LatestAttemptRunId AS [Latest attempt run],LatestAttemptSql AS [Latest attempt SQL],PlacementNote AS [Placement note]
    FROM #checks ORDER BY CASE WHEN LatestAttemptOutcome IN (N''Execution error'',N''Run interrupted'') THEN 0
        WHEN ReviewDisposition=N''Awaiting review'' THEN 1 WHEN Outcome=N''Not run'' THEN 2 ELSE 3 END,
        SourceDatabaseName,[Transform],[Check],CandidateId,TransformScriptId;

    SELECT SourceDatabaseName AS [Source],[Transform],TransformScriptId,Outcome,ContractViolations,Limitations
    FROM #transforms ORDER BY [Source],[Transform],TransformScriptId;
    SELECT SourceDatabaseName AS [Source],[Transform],FindingClass,Category,DiagnosticCode,SchemaObjectId,
        FieldId,SiteId,Explanation,ObservedValue,ExpectedValue,ObservationId,ScriptEntityId,TransformScriptId
    FROM #findings ORDER BY [Source],[Transform],FindingClass,FindingNo;
    SELECT SourceDatabaseName AS [Source],[Transform],CandidateId,CheckName,Kind,GenerationOutcome,Reason,Rationale,Assumptions,TransformScriptId
    FROM #candidates ORDER BY [Source],GenerationOutcome,CandidateNo,TransformNo;
    SELECT s.SourceDatabaseName AS [Source],s.AssessmentId,s.RegisteredAtUtc,s.BindingAnalysisId,
        l.RunId,l.Status AS RunStatus,l.TransformName,l.StartedAtUtc,l.CompletedAtUtc,l.ErrorMessage
    FROM #sources s OUTER APPLY (SELECT TOP (1) r.* FROM dbo.RunLog r
        WHERE r.SourceDatabaseName=s.SourceDatabaseName AND (r.AssessmentId=s.AssessmentId OR s.AssessmentId IS NULL)
          AND (@Transform IS NULL OR r.TransformScriptId IS NULL OR r.TransformScriptId=@Transform OR r.TransformName=@Transform)
        ORDER BY r.RunId DESC) l ORDER BY [Source];
END;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER FUNCTION dbo.DashboardSummary(@SourceDatabaseName sysname)
RETURNS TABLE AS RETURN (
WITH checks AS (
    SELECT SourceDatabaseName,AssessmentId,CandidateId,
        MAX(CASE WHEN Outcome IN (N''Not run'',N''Unknown'') THEN 1 ELSE 0 END) AS UnknownResult,
        MAX(CASE WHEN Outcome NOT IN (N''Not run'',N''Unknown'') THEN 1 ELSE 0 END) AS KnownResult,
        MAX(CASE WHEN LatestAttemptOutcome IN (N''Execution error'',N''Run interrupted'') THEN 1 ELSE 0 END) AS ExecutionError,
        MAX(CASE WHEN LatestAttemptOutcome=N''Measurement unavailable'' THEN 1 ELSE 0 END) AS Unavailable
    FROM dbo.CurrentCheckResults(1)
    GROUP BY SourceDatabaseName,AssessmentId,CandidateId
), coverage AS (
    SELECT c.SourceDatabaseName,SUM(CONVERT(bigint,UnknownResult)) AS UnknownCount,MAX(KnownResult) AS HasValidResult,
        COUNT_BIG(s.SourceDatabaseName) AS CheckCount,
        SUM(CONVERT(bigint,CASE WHEN s.SourceDatabaseName IS NOT NULL THEN KnownResult ELSE 0 END)) AS MeasuredCount,
        SUM(CONVERT(bigint,ExecutionError)) AS ErrorCount,SUM(CONVERT(bigint,Unavailable)) AS UnavailableCount
    FROM checks c LEFT JOIN dbo.CheckSource s ON s.SourceDatabaseName=c.SourceDatabaseName
    GROUP BY c.SourceDatabaseName
), categories AS (
    SELECT s.SourceDatabaseName,
           CASE WHEN GROUPING(buckets.Section)=1 THEN ''Sources'' ELSE buckets.Section END AS Population,
           CASE WHEN GROUPING(buckets.Section)=1 THEN s.SourceDatabaseName ELSE names.Label END AS Label,
           CASE WHEN (GROUPING(buckets.Section)=1 OR buckets.Section<>N''Limitations'')
                     AND (COUNT_BIG(CASE WHEN f.Population<>N''Limitations'' THEN 1 END)>0
                          OR MAX(s.HasAssessment)=1 OR MAX(q.HasValidResult)=1 OR MAX(emptyRun.RunId) IS NOT NULL)
                THEN SUM(CASE WHEN f.Population<>N''Limitations'' THEN f.Findings ELSE 0 END) END AS FindingCount,
           CASE WHEN GROUPING(buckets.Section)=0 AND buckets.Section=N''Limitations''
                THEN SUM(f.Findings) END AS CoverageCount,
           SUM(CASE WHEN f.Population=''Structural'' THEN f.Findings ELSE 0 END) AS ContractCount,
           SUM(CASE WHEN f.FindingClass=''Binding limitation'' THEN f.Findings ELSE 0 END) AS BindingCount,
           SUM(CASE WHEN f.FindingClass=''Binding limitation'' THEN 0 WHEN f.Population=''Limitations'' THEN f.Findings ELSE 0 END) AS OtherLimitCount,
           SUM(CASE WHEN f.Population=''Awaiting review'' THEN f.Findings ELSE 0 END) AS OpenCount,
           SUM(CASE WHEN f.Population=''Marked no issue'' THEN f.Findings ELSE 0 END) AS DismissedCount,
           CONVERT(bigint, CASE WHEN COUNT_BIG(s.RunId)=0 THEN 1 ELSE 0 END) AS MissingRun,
           COALESCE(MAX(q.ErrorCount),0) AS ErrorCount,COALESCE(MAX(q.UnknownCount),0) AS UnknownCount,
           COALESCE(MAX(q.UnavailableCount),0) AS UnavailableCount,
           COALESCE(MAX(q.CheckCount),0) AS CheckCount,COALESCE(MAX(q.MeasuredCount),0) AS MeasuredCount,
           MAX(assessment.AssessedTransforms) AS AssessedTransforms
    FROM dbo.MonitoringScope s LEFT JOIN dbo.SourceFindingDistribution f ON f.SourceDatabaseName=s.SourceDatabaseName
    LEFT JOIN dbo.AssessmentHistory assessment ON assessment.AssessmentId=s.AssessmentId
    LEFT JOIN coverage q ON q.SourceDatabaseName=s.SourceDatabaseName
    LEFT JOIN dbo.RunLog emptyRun ON emptyRun.RunId=s.RunId AND emptyRun.Status=N''Completed''
        AND NOT EXISTS (SELECT 1 FROM dbo.RunCheck k WHERE k.RunId=emptyRun.RunId)
    CROSS APPLY (VALUES (CASE WHEN Population IN (''Awaiting review'', ''Marked no issue'')
                             THEN ''Check findings'' ELSE Population END)) buckets(Section)
    CROSS APPLY (VALUES (CASE buckets.Section
        WHEN ''Structural'' THEN CASE Category
            WHEN ''Data type mismatch'' THEN ''Data type''
            WHEN ''Length exceeds target'' THEN ''Length''
            WHEN ''Scale exceeds target'' THEN ''Scale''
            WHEN ''Precision exceeds target'' THEN ''Precision''
            WHEN ''Too many write columns'' THEN ''Column count''
            WHEN ''Unmapped write column'' THEN ''Unmapped column''
            ELSE Category END
        WHEN ''Limitations'' THEN CASE Category
            WHEN ''Unsupported column reference'' THEN ''Column reference shape''
            ELSE Category END
        WHEN ''Check findings'' THEN CASE Category
            WHEN ''Missing referenced rows'' THEN ''Missing references''
            ELSE Category END
        ELSE Category END)) names(Label)
    WHERE @SourceDatabaseName IS NULL OR s.SourceDatabaseName=@SourceDatabaseName
    GROUP BY GROUPING SETS ((s.SourceDatabaseName), (s.SourceDatabaseName,buckets.Section,names.Label))
    HAVING GROUPING(buckets.Section)=1 OR names.Label IS NOT NULL
), counts AS (
    -- Source subtotals are disjoint, including when two databases register the same candidate ID.
    SELECT categories.*,o.OpenFindingCount,
           COUNT_BIG(CASE WHEN Population=''Sources'' THEN 1 END) OVER () AS SourceCount,
           SUM(CASE WHEN Population=''Sources'' THEN FindingCount END) OVER () AS TotalFindings,
           SUM(CASE WHEN Population=''Sources'' THEN o.OpenFindingCount END) OVER () AS TotalOpenFindings,
           SUM(CASE WHEN Population=''Sources'' THEN CheckCount END) OVER () AS TotalChecks,
           SUM(CASE WHEN Population=''Sources'' THEN MeasuredCount END) OVER () AS MeasuredChecks,
           SUM(CASE WHEN Population=''Sources'' THEN ContractCount END) OVER () AS ContractFindings,
           SUM(CASE WHEN Population=''Sources'' THEN BindingCount END) OVER () AS BindingFindings,
           SUM(CASE WHEN Population=''Sources'' THEN OtherLimitCount END) OVER () AS OtherLimits,
           SUM(CASE WHEN Population=''Sources'' THEN OpenCount END) OVER () AS OpenChecks,
           SUM(CASE WHEN Population=''Sources'' THEN DismissedCount END) OVER () AS DismissedChecks,
           SUM(CASE WHEN Population=''Sources'' THEN MissingRun END) OVER () AS SourcesWithoutMeasurement,
           SUM(CASE WHEN Population=''Sources'' THEN ErrorCount END) OVER () AS ExecutionErrors,
           SUM(CASE WHEN Population=''Sources'' THEN UnknownCount END) OVER () AS UnknownChecks,
           SUM(CASE WHEN Population=''Sources'' THEN UnavailableCount END) OVER () AS UnavailableChecks,
           SUM(CASE WHEN Population=''Sources'' THEN AssessedTransforms END) OVER () AS TotalAssessedTransforms,
           COUNT_BIG(CASE WHEN Population=''Sources'' AND AssessedTransforms IS NULL THEN 1 END) OVER () AS SourcesWithoutTransformCount
    FROM categories
    CROSS APPLY (VALUES (CASE WHEN FindingCount IS NOT NULL THEN ContractCount + OpenCount END)) o(OpenFindingCount)
)
SELECT c.TotalFindings, COALESCE(c.ContractFindings,0) AS ContractFindings,
       COALESCE(c.BindingFindings,0) AS BindingFindings, COALESCE(c.OtherLimits,0) AS OtherLimits,
       COALESCE(c.OpenChecks,0) AS OpenChecks, COALESCE(c.DismissedChecks,0) AS DismissedChecks,
       COALESCE(c.OpenChecks+c.DismissedChecks,0) AS FlaggedChecks,
       COALESCE(c.SourcesWithoutMeasurement,0) AS SourcesWithoutMeasurement,
       COALESCE(c.BindingFindings+c.OtherLimits,0) AS Limitations,
       COALESCE(c.SourceCount,0) AS SourceCount, c.Population, c.Label, c.FindingCount, c.OpenCount, c.DismissedCount,
       100.0*COALESCE(c.FindingCount,c.CoverageCount)
           / NULLIF(MAX(COALESCE(c.FindingCount,c.CoverageCount)) OVER (PARTITION BY c.Population),0) AS CategoryPercent,
       c.SourceDatabaseName,c.ContractCount,c.BindingCount,c.OtherLimitCount,c.MissingRun,
       ROW_NUMBER() OVER (PARTITION BY c.Population,c.SourceDatabaseName ORDER BY COALESCE(c.FindingCount,c.CoverageCount) DESC,c.Label) AS SourceCategoryRow, h.Meaning,
       COALESCE(c.ExecutionErrors,0) AS ExecutionErrors,COALESCE(c.UnknownChecks,0) AS UnknownChecks,
       COALESCE(c.UnavailableChecks,0) AS UnavailableChecks,c.ErrorCount,c.UnknownCount,c.UnavailableCount,c.CoverageCount,
       c.AssessedTransforms,c.TotalAssessedTransforms,COALESCE(c.SourcesWithoutTransformCount,0) AS SourcesWithoutTransformCount,
       COALESCE(c.TotalChecks,0) AS TotalChecks,c.CheckCount,COALESCE(c.MeasuredChecks,0) AS MeasuredChecks,c.MeasuredCount,
       c.TotalOpenFindings,c.OpenFindingCount
FROM (VALUES(1)) emptyScope(n) LEFT JOIN counts c ON 1=1
LEFT JOIN dbo.FindingTypeHelp h ON h.Label=c.Label AND c.Population<>''Sources''
);
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER PROCEDURE dbo.Dashboard
    @SourceDatabaseName sysname = NULL,
    @Transform nvarchar(max) = NULL,
    @Help bit = 0
AS
BEGIN
    SET NOCOUNT ON;
    IF @Help=1
    BEGIN
        SELECT [SQL],[What it does] FROM (VALUES
            (1,N''EXEC [MetaDQ].dbo.Dashboard;'',N''Open findings count target contract violations and checks awaiting review. Each placement shows its outcome and review decision.''),
            (2,N''EXEC [MetaDQ].dbo.Diagnostics @SourceDatabaseName=N''''Source'''';'',N''Show diagnostic summaries, every assessed transformation, observation and check candidate. @Transform filters by ID or name.''),
            (3,N''EXEC [MetaDQ].dbo.Measure @SourceDatabaseName=N''''Source'''';'',N''Run all registered checks for a source. To run one check for one transformation, use the Run check command on its pending row.''),
            (4,N''SELECT * FROM [MetaDQ].dbo.ConformanceFindings;'',N''Historical observations, including the diagnostic, site and expected and observed evidence.''),
            (5,N''SELECT * FROM [MetaDQ].dbo.CheckReview;'',N''Results and review history by run and check. Use Explain SQL in the dashboard for individual check evidence.'')
        ) h(n,[SQL],[What it does]) ORDER BY n;
        RETURN;
    END;
    -- Capture the placements and the distinct-finding totals from the same
    -- registrations, completed measurements and review decisions.
    SET XACT_ABORT ON;
    SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
    BEGIN TRANSACTION;
    SELECT f.*, CONVERT(nvarchar(max),NULL) AS [Measure SQL], 0 AS DisplayOrder
    INTO #worklist FROM dbo.CurrentFindings f
    WHERE (@SourceDatabaseName IS NULL OR [Source]=@SourceDatabaseName)
        AND (@Transform IS NULL OR TransformScriptId=@Transform OR ([Transform]=@Transform AND PlacementNote IS NULL));

    -- Add each registered placement that has no published finding, including pending and clean checks.
    INSERT #worklist ([Source],[Transform],Finding,Outcome,[Explain SQL],[Measure SQL],Evidence,TransformScriptId,
        FindingId,AssessmentId,RunId,AttemptNote,DisplayOrder)
    SELECT c.SourceDatabaseName,c.[Transform],c.[Check],
        CASE WHEN c.Outcome=N''Unknown'' THEN COALESCE(c.LatestAttemptOutcome,c.Outcome)
             -- A flagged check in an unfinished run becomes a finding when its run completes.
             WHEN c.Outcome IN (N''Suspect rows found'',N''Transform pattern identified'') THEN N''Running''
             ELSE c.Outcome END,
        CASE WHEN c.LatestAttemptRunId IS NOT NULL THEN c.[Next step] END,
        CASE WHEN c.LatestAttemptRunId IS NULL THEN c.[Next step] END,
        CASE WHEN c.LatestAttemptRunId IS NOT NULL THEN COALESCE(c.Evidence,attempt.ErrorMessage,c.[Why look]) END,c.TransformScriptId,
        c.CandidateId,c.AssessmentId,COALESCE(c.RunId,c.LatestAttemptRunId),
        CASE WHEN c.LatestAttemptRunId<>c.RunId THEN CONCAT(N''Latest attempt: '',c.LatestAttemptOutcome,
             N'' (run '',c.LatestAttemptRunId,N''). Showing the saved result from run '',c.RunId,N''.'') END,
        CASE WHEN c.Outcome=N''Not run'' THEN 2
             WHEN c.Outcome=N''No suspect rows'' THEN 3 ELSE 1 END
    FROM dbo.DashboardChecks c
    JOIN dbo.CheckSource s ON s.SourceDatabaseName=c.SourceDatabaseName
    LEFT JOIN dbo.RunCheck attempt ON attempt.RunId=c.LatestAttemptRunId
        AND attempt.CandidateId COLLATE Latin1_General_100_BIN2=c.CandidateId
    WHERE (@SourceDatabaseName IS NULL OR c.SourceDatabaseName=@SourceDatabaseName)
        AND (@Transform IS NULL OR c.TransformScriptId=@Transform OR c.[Transform]=@Transform)
        AND NOT EXISTS (
            SELECT 1 FROM #worklist w
            WHERE w.[Source]=c.SourceDatabaseName AND w.FindingId=c.CandidateId
                AND (w.TransformScriptId=c.TransformScriptId OR (w.TransformScriptId IS NULL AND c.TransformScriptId IS NULL))
                AND w.Outcome IN (N''Suspect rows found'',N''Transform pattern identified''));

    IF @Transform IS NULL
        SELECT * INTO #summary FROM dbo.DashboardSummary(@SourceDatabaseName);
    ELSE
        SELECT SourceDatabaseName AS [Source],COUNT_BIG(DISTINCT CandidateId) AS Checks
        INTO #transformChecks FROM dbo.CheckTransform
        WHERE (@SourceDatabaseName IS NULL OR SourceDatabaseName=@SourceDatabaseName)
            AND (TransformScriptId=@Transform OR [Transform]=@Transform)
        GROUP BY SourceDatabaseName;
    COMMIT TRANSACTION;

    IF @Transform IS NULL
    BEGIN
        IF EXISTS (SELECT 1 FROM #summary WHERE SourceCount>1)
            SELECT Label AS [Source],CheckCount AS [Checks],MeasuredCount AS [Checks with results],
                OpenFindingCount AS [Open findings],OpenCount AS [Checks awaiting review] FROM #summary
            WHERE Population=N''Sources'' ORDER BY OpenFindingCount DESC, Label;

        SELECT status.Scope,status.[Source],status.[Checks],status.[Checks with results],status.[Open findings],status.[Checks awaiting review],
            status.[Transformations assessed],status.[Sources with unknown transform total],
            status.[Contract violations],status.[Binding diagnostics],status.[Other analysis limits],
            status.[Marked no issue],status.[Checks with execution errors],status.[Checks with unavailable results]
        FROM (
            SELECT TOP (1) 0 AS sortOrder,
                CASE WHEN @SourceDatabaseName IS NULL THEN N''All sources'' ELSE N''Database'' END AS Scope,
                @SourceDatabaseName AS [Source],TotalChecks AS [Checks],MeasuredChecks AS [Checks with results],TotalOpenFindings AS [Open findings],
                TotalAssessedTransforms AS [Transformations assessed],SourcesWithoutTransformCount AS [Sources with unknown transform total],
                OpenChecks AS [Checks awaiting review],
                ContractFindings AS [Contract violations],BindingFindings AS [Binding diagnostics],
                OtherLimits AS [Other analysis limits],DismissedChecks AS [Marked no issue],
                ExecutionErrors AS [Checks with execution errors],
                UnavailableChecks AS [Checks with unavailable results]
            FROM #summary WHERE SourceCount<>1
            UNION ALL
            SELECT 1,N''Database'',SourceDatabaseName,CheckCount,MeasuredCount,OpenFindingCount,AssessedTransforms,
                CONVERT(bigint,CASE WHEN AssessedTransforms IS NULL THEN 1 ELSE 0 END),
                OpenCount,ContractCount,BindingCount,
                OtherLimitCount,DismissedCount,ErrorCount,UnavailableCount
            FROM #summary WHERE Population=N''Sources''
        ) status
        ORDER BY status.sortOrder,status.[Source];

        SELECT SourceDatabaseName AS [Source],CASE Population WHEN N''Structural'' THEN N''Target contract violations''
                    WHEN N''Limitations'' THEN N''Coverage diagnostics'' WHEN N''Check findings'' THEN N''Flagged checks'' ELSE Population END AS [Section],
            Label AS [Category], COALESCE(FindingCount,CoverageCount) AS [Count],
            CASE WHEN Population=N''Check findings'' THEN OpenCount END AS [Awaiting review],
            CASE WHEN Population=N''Check findings'' THEN DismissedCount END AS [Marked no issue]
        FROM #summary WHERE Population<>N''Sources''
        ORDER BY SourceDatabaseName, CASE Population WHEN N''Check findings'' THEN 1 WHEN N''Structural'' THEN 2 ELSE 3 END, [Count] DESC, Label;
    END
    ELSE
    BEGIN
        WITH scoped AS (
            SELECT [Source],Checks,0 AS OpenFindings,0 AS FindingPlacements,0 AS PendingPlacements FROM #transformChecks
            UNION ALL
            SELECT [Source],NULL,
                COUNT_BIG(CASE WHEN Outcome=N''Target contract violation'' THEN 1 END)
                    + COUNT_BIG(DISTINCT CASE WHEN [Review decision]=N''Awaiting review'' THEN FindingId END),
                COUNT_BIG(CASE WHEN DisplayOrder=0 THEN 1 END),COUNT_BIG(CASE WHEN DisplayOrder=2 THEN 1 END)
            FROM #worklist GROUP BY [Source],AssessmentId
        )
        SELECT @Transform AS [Transformation filter],COALESCE([Source],@SourceDatabaseName) AS [Source],
            COALESCE(MAX(Checks),0) AS [Checks],COALESCE(SUM(OpenFindings),0) AS [Open findings],
            COALESCE(SUM(FindingPlacements),0) AS [Finding placements],COALESCE(SUM(PendingPlacements),0) AS [Check placements not run]
        FROM scoped
        GROUP BY GROUPING SETS (([Source]),())
        HAVING GROUPING([Source])=0 OR COUNT_BIG(*)=0
        ORDER BY [Source];
    END;

    SELECT [Source], [Transform], Finding AS [Check], Outcome, [Review decision], [Explain SQL], Evidence,
        AttemptNote AS [Latest attempt note],PlacementNote AS [Placement note],[Measure SQL] AS [Run check]
    FROM #worklist ORDER BY DisplayOrder,
        [Transform], [Source], TransformScriptId, Finding, Outcome, FindingId, AssessmentId, RunId;

    IF @Transform IS NOT NULL
        EXEC dbo.Diagnostics @SourceDatabaseName=@SourceDatabaseName, @Transform=@Transform;
END;
';
GO
