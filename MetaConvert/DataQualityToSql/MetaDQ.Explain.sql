EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.DashboardChecks AS
SELECT c.SourceDatabaseName, t.TransformScriptId, COALESCE(t.[Transform],r.Transforms COLLATE Latin1_General_100_BIN2) AS [Transform],
       COALESCE(r.FindingTitle,c.CheckName) AS [Check], c.CandidateId,
       COALESCE(r.Outcome,N''Not run'') AS Outcome, COALESCE(r.ReviewDisposition,N''Not applicable'') AS ReviewDisposition,
       s.AssessmentId, r.RunId,
       COALESCE(r.[Why look],CONCAT_WS(N'' '',N''Not yet checked.'',c.CheckHint)) AS [Why look], r.CheckedAtUtc,
       CASE WHEN r.CheckNo IS NOT NULL THEN CONCAT(N''EXEC [MetaDQ].dbo.Explain @CheckNo = '',r.CheckNo,N'', @RunId = '',r.RunId,N'';'')
            ELSE CONCAT(N''EXEC [MetaDQ].dbo.Measure @SourceDatabaseName = N'', QUOTENAME(c.SourceDatabaseName,CHAR(39)),
                        CASE WHEN t.TransformScriptId IS NOT NULL THEN N'', @Transform = N'' + CHAR(39) +
                             REPLACE(t.TransformScriptId COLLATE DATABASE_DEFAULT,CHAR(39),CHAR(39)+CHAR(39)) + CHAR(39) END,N'';'') END AS [Next step]
FROM dbo.CheckCatalog c
JOIN dbo.CheckSource s ON s.SourceDatabaseName=c.SourceDatabaseName
LEFT JOIN dbo.CheckTransform t ON t.SourceDatabaseName=c.SourceDatabaseName AND t.CandidateId=c.CandidateId
OUTER APPLY (
    SELECT TOP (1) r.RunId FROM dbo.RunLog r JOIN dbo.RunCheck k ON k.RunId=r.RunId
    WHERE r.SourceDatabaseName=c.SourceDatabaseName AND k.CandidateId COLLATE Latin1_General_100_BIN2=c.CandidateId
      AND (r.TransformScriptId IS NULL OR r.TransformScriptId COLLATE Latin1_General_100_BIN2=t.TransformScriptId)
      AND (r.AssessmentId=s.AssessmentId OR (r.AssessmentId IS NULL AND s.AssessmentId IS NULL))
    ORDER BY r.RunId DESC
) latest
LEFT JOIN dbo.ReviewDetails r ON r.RunId=latest.RunId AND r.CandidateId COLLATE Latin1_General_100_BIN2=c.CandidateId
UNION ALL
-- Existing installations can open saved outcomes before registering an updated pack.
SELECT r.SourceDatabaseName, NULL, COALESCE(r.TransformName,r.Transforms) COLLATE Latin1_General_100_BIN2,
       COALESCE(r.FindingTitle,r.CandidateId),r.CandidateId COLLATE Latin1_General_100_BIN2,
       r.Outcome,r.ReviewDisposition,l.AssessmentId,r.RunId,r.[Why look],r.CheckedAtUtc,
       CONCAT(N''EXEC [MetaDQ].dbo.Explain @CheckNo = '',r.CheckNo,N'', @RunId = '',r.RunId,N'';'')
FROM dbo.ReviewDetails r JOIN dbo.RunLog l ON l.RunId=r.RunId
WHERE NOT EXISTS (SELECT 1 FROM dbo.CheckSource s WHERE s.SourceDatabaseName=r.SourceDatabaseName)
  AND r.RunId=(SELECT MAX(l.RunId) FROM dbo.RunLog l JOIN dbo.RunCheck c ON c.RunId=l.RunId
      WHERE l.SourceDatabaseName=r.SourceDatabaseName AND c.CandidateId=r.CandidateId
        AND l.Status IN (N''Completed'',N''CompletedWithErrors'',N''Failed''));
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.TransformationCoverage AS
SELECT a.SourceDatabaseName,a.RegisteredAtUtc,t.AssessmentId,t.TransformNo,t.TransformScriptId,t.[Transform],t.Outcome,
       COUNT_BIG(CASE WHEN f.FindingClass=N''Target contract violation'' THEN 1 END) AS ContractViolations,
       COUNT_BIG(CASE WHEN f.FindingClass IN (N''Binding limitation'',N''Validation limitation'') THEN 1 END) AS Limitations
FROM dbo.AssessmentTransform t JOIN dbo.Assessment a ON a.AssessmentId=t.AssessmentId
LEFT JOIN dbo.AssessmentFinding f ON f.AssessmentId=t.AssessmentId AND f.TransformNo=t.TransformNo
WHERE t.Outcome IS NOT NULL
GROUP BY a.SourceDatabaseName,a.RegisteredAtUtc,t.AssessmentId,t.TransformNo,t.TransformScriptId,t.[Transform],t.Outcome;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER PROCEDURE dbo.Dashboard
    @SourceDatabaseName sysname = NULL,
    @Transform nvarchar(max) = NULL,
    @Help bit = 0,
    @Details bit = 0
AS
BEGIN
    SET NOCOUNT ON;
    IF @Help=1
    BEGIN
        SELECT [SQL],[What it does] FROM (VALUES
            (1,N''EXEC [MetaDQ].dbo.Dashboard;'',N''Assessment coverage, conformance, check generation and current measurements across sources.''),
            (2,N''EXEC [MetaDQ].dbo.Dashboard @SourceDatabaseName=N''''Source'''', @Details=1;'',N''Include every assessed transformation, observation and check candidate. @Transform filters by ID or name.''),
            (3,N''EXEC [MetaDQ].dbo.Measure @SourceDatabaseName=N''''Source'''';'',N''Measure the current checks. Add @Transform to measure one transformation.''),
            (4,N''SELECT * FROM [MetaDQ].dbo.ConformanceFindings;'',N''Historical observations, including the diagnostic, site and expected and observed evidence.''),
            (5,N''SELECT * FROM [MetaDQ].dbo.CheckReview;'',N''Measurement and review history by run and check. Use Next step in the dashboard for individual evidence.'')
        ) h(n,[SQL],[What it does]) ORDER BY n;
        RETURN;
    END;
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
    WHERE @Transform IS NULL OR c.TransformScriptId=@Transform OR c.[Transform]=@Transform;
    COMMIT TRANSACTION;

    SELECT s.SourceDatabaseName AS [Source],s.AssessmentId AS [Assessment],
        CASE WHEN s.BindingAnalysisId IS NULL THEN N''Unavailable'' ELSE N''Available'' END AS [Binding evidence],
        CASE WHEN s.BindingAnalysisId IS NOT NULL THEN t.Assessed END AS [Assessed],
        CASE WHEN s.BindingAnalysisId IS NOT NULL THEN COALESCE(t.Violations,0) END AS [Contract violations],
        CASE WHEN s.BindingAnalysisId IS NOT NULL THEN t.WithViolations END AS [Transforms with violations],
        CASE WHEN s.BindingAnalysisId IS NOT NULL THEN COALESCE(t.Limitations,0) END AS [Assessment limitations],
        CASE WHEN s.BindingAnalysisId IS NOT NULL THEN t.Limited END AS [Transforms with limitations],
        c.Checks AS [Checks],c.Placements AS [Check placements],
        c.OpenChecks AS [Checks needing review], c.Errors AS [Checks with execution errors]
    FROM #sources s CROSS APPLY (
        SELECT COUNT_BIG(*) Assessed,
            SUM(ContractViolations) Violations,COUNT_BIG(CASE WHEN ContractViolations>0 THEN 1 END) WithViolations,
            SUM(Limitations) Limitations,COUNT_BIG(CASE WHEN Limitations>0 THEN 1 END) Limited
        FROM #transforms WHERE AssessmentId=s.AssessmentId
    ) t CROSS APPLY (
        SELECT COUNT(DISTINCT CandidateId) Checks,COUNT_BIG(TransformScriptId) Placements,
            COUNT(DISTINCT CASE WHEN ReviewDisposition=N''Awaiting review'' THEN CandidateId END) OpenChecks,
            COUNT(DISTINCT CASE WHEN Outcome IN (N''Execution error'',N''Run interrupted'') THEN CandidateId END) Errors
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

    SELECT SourceDatabaseName AS [Source],Outcome AS [Measurement outcome],ReviewDisposition AS [Review decision],
        COUNT(DISTINCT CandidateId) AS [Distinct checks in group],COUNT_BIG(TransformScriptId) AS [Transform placements],
        COUNT_BIG(CASE WHEN TransformScriptId IS NULL THEN 1 END) AS [Without recorded placement]
    FROM #checks GROUP BY SourceDatabaseName,Outcome,ReviewDisposition ORDER BY [Source],[Measurement outcome],[Review decision];

    SELECT SourceDatabaseName AS [Source],[Transform],[Check],Outcome,ReviewDisposition AS [Review decision],[Why look],
        CheckedAtUtc AS [Last measured UTC],RunId,[Next step]
    FROM #checks ORDER BY CASE WHEN Outcome IN (N''Execution error'',N''Run interrupted'') THEN 0
        WHEN ReviewDisposition=N''Awaiting review'' THEN 1 WHEN Outcome=N''Not run'' THEN 2 ELSE 3 END,
        SourceDatabaseName,[Transform],[Check],CandidateId,TransformScriptId;

    IF @Details=1 OR @Transform IS NOT NULL
    BEGIN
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
END;
';
GO
EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER PROCEDURE [dbo].[Explain]
    @CheckNo bigint,
    @RunId bigint = NULL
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
            @ScopedTransform nvarchar(512), @ReviewedBy sysname, @ReviewReason nvarchar(1000);

    SELECT @Kind = r.[CandidateKind], @Mode = r.[OutputMode], @Outcome = r.[Outcome],
           @Title = COALESCE(r.[FindingTitle], c.[CheckName], r.[CandidateId]),
           @Relationship = r.[CheckedRelationship], @Transforms = COALESCE(r.[TransformName], r.[Transforms]),
           @MeasurementSql = c.MeasurementSql, @DetailSql = c.DetailSql, @Probe = c.MatchProbe,
           @EvidenceQuery = c.EvidenceQuery, @CandidateId = r.CandidateId,
           @Groups = r.[FindingGroups], @Rows = r.[SuspectRows], @PerInputRow = c.[PerInputRow],
           @ScopedTransform = r.[TransformName], @ReviewedBy = r.[ReviewedBy], @ReviewReason = r.[ReviewReason],
           @Error = CASE WHEN r.[Outcome] = N''Execution error'' THEN r.[Explanation] END
    FROM [MetaDQ].[dbo].[CheckReview] AS r
    JOIN dbo.RunCheck AS c ON c.RunId=r.RunId AND c.CandidateId=r.CandidateId
    WHERE r.[RunId] = @RunId AND r.[SourceDatabaseName] = @SourceDatabase AND r.[CheckNo] = @CheckNo;

    IF @Outcome IS NULL
        THROW 51000, N''Check not found for this run and database. Copy the command from MetaDQ.dbo.Dashboard.'', 1;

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
            SET @Observed = CONCAT(@Groups, N'' input rows each matched more than once, producing '', @Rows, N'' joined rows.'');
            SET @Decision = N''Review the number of matches per input row against the intended cardinality of this join.'';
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
        SET @Observed = N''This measurement found zero suspect groups in the saved run.'';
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
            THEN N''No correction is indicated for reuse of these keys. This measurement covers the named base-table join; output grain is a separate check.''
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
        (9, N''Measurement query'', @MeasurementSql),
        (10, N''Review'', CASE WHEN @ReviewedBy IS NOT NULL THEN CONCAT(N''Dismissed by reviewer ('', @ReviewedBy, N'')'') END),
        (11, N''Review reason'', @ReviewReason),
        (12, N''Review decision'', CASE WHEN @ScopedTransform IS NULL AND @Outcome IN (N''Suspect rows found'',N''Transform pattern identified'')
            THEN N''To record a decision for a single transform, run MetaDQ.dbo.Measure with its source and @Transform, then open its evidence.'' END),
        (13, N''Dismiss finding'', CASE WHEN @ScopedTransform IS NOT NULL AND @ReviewedBy IS NULL
                                      AND @Outcome IN (N''Suspect rows found'', N''Transform pattern identified'') THEN
            CONCAT(N''EXEC [MetaDQ].dbo.MarkNoIssue @RunId = '', @RunId,
                   N'', @CheckNo = '', @CheckNo, N'';'') END),
        (14, N''Measurement definition'', CASE WHEN @MeasurementSql IS NULL THEN N''The exact measurement SQL was not captured for this historical run.'' END),
        (15, N''Check detail query'', @DetailSql),
        (16, N''Evidence query'', @EvidenceQuery),
        (17, N''Match probe query'', CASE WHEN @Probe IS NOT NULL THEN
            CONVERT(nvarchar(max),N''DECLARE @Matched bigint, @Repeated bigint, @Maximum bigint;'') + NCHAR(10) + @Probe
            + NCHAR(10) + N'';SELECT @Matched AS Matched, @Repeated AS Repeated, @Maximum AS MaximumMatches;'' END)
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
CREATE OR ALTER PROCEDURE [dbo].[MarkNoIssue]
    @RunId bigint,
    @CheckNo bigint,
    @Reason nvarchar(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CandidateId nvarchar(256);
    SELECT @CandidateId = [CandidateId]
    FROM [MetaDQ].[dbo].[CheckReview]
    WHERE [RunId] = @RunId AND [CheckNo] = @CheckNo
      AND [TransformName] IS NOT NULL AND [RunStatus] IN (N''Completed'', N''CompletedWithErrors'')
      AND [Outcome] IN (N''Suspect rows found'', N''Transform pattern identified'');

    IF @CandidateId IS NULL
        THROW 51000, N''No reviewable finding was found. Use the Dismiss finding command from MetaDQ.dbo.Explain.'', 1;

    INSERT INTO [MetaDQ].[dbo].[FindingReview] ([RunId], [CandidateId], [ReviewedBy], [Reason])
    SELECT @RunId, @CandidateId, ORIGINAL_LOGIN(), NULLIF(TRIM(@Reason), N'''')
    WHERE NOT EXISTS
    (
        SELECT 1 FROM [MetaDQ].[dbo].[FindingReview] WITH (UPDLOCK, HOLDLOCK)
        WHERE [RunId] = @RunId AND [CandidateId] = @CandidateId
    );

    SELECT N''Dismissed by reviewer'' AS [Review], [ReviewedBy], [Reason]
    FROM [MetaDQ].[dbo].[FindingReview]
    WHERE [RunId] = @RunId AND [CandidateId] = @CandidateId;
END;
';
GO
