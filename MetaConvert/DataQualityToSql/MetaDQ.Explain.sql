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

-- A whole-source measurement can have a separate decision for each saved
-- transformation. A scoped run or a rule contributes just one result.
EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER FUNCTION dbo.RunFindingReviews(@RunId bigint, @CandidateId nvarchar(256))
RETURNS TABLE AS RETURN (
    SELECT t.TransformScriptId, COALESCE(t.[Transform], l.TransformName COLLATE Latin1_General_100_BIN2) AS [Transform],
           d.Disposition, d.Reason
    FROM dbo.RunLog l
    LEFT JOIN dbo.CandidateCoverage t ON t.AssessmentId=l.AssessmentId
        AND t.CandidateId=@CandidateId COLLATE Latin1_General_100_BIN2
        AND l.TransformScriptId IS NULL AND l.TransformName IS NULL
    OUTER APPLY dbo.ApplicableFindingReview(l.RunId, @CandidateId,
        COALESCE(t.TransformScriptId, l.TransformScriptId COLLATE Latin1_General_100_BIN2),
        COALESCE(t.[Transform], l.TransformName COLLATE Latin1_General_100_BIN2)) d
    WHERE l.RunId=@RunId
);
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER PROCEDURE [dbo].[Check]
    @SourceDatabaseName sysname = NULL,
    @Transform nvarchar(512) = NULL,
    @IncludeClean bit = 0,
    @RunId bigint = NULL OUTPUT,
    @CandidateId nvarchar(256) = NULL,
    @CheckNo bigint = NULL,
    @TransformScriptId nvarchar(512) = NULL,
    @Run bit = 0,
    @Investigate bit = 0,
    @ShowSql bit = 0
AS
BEGIN
    SET NOCOUNT ON;

    SET @Run=ISNULL(@Run,0);
    IF @ShowSql=1 AND @RunId IS NULL
        THROW 51000, N''Open a saved result with @RunId and @CheckNo to show its SQL.'', 1;
    IF @Investigate=1 SET @ShowSql=1;
    DECLARE @LatestAttemptRunId bigint, @LatestAttemptOutcome nvarchar(64), @RetrySql nvarchar(max), @Held bit=0,
            @CurrentOutcome nvarchar(64);
    IF @CheckNo IS NOT NULL OR @RunId IS NOT NULL
    BEGIN
        IF @CheckNo IS NULL OR @RunId IS NULL OR @SourceDatabaseName IS NOT NULL OR @Transform IS NOT NULL
            OR @CandidateId IS NOT NULL OR @Run=1
            THROW 51000, N''Open a saved check with @RunId and @CheckNo. To run it again, use Run again.'', 1;
    END
    ELSE
    BEGIN
        IF @SourceDatabaseName IS NULL OR @TransformScriptId IS NOT NULL
            THROW 51000, N''Select a source with @SourceDatabaseName and optionally a transform with @Transform.'', 1;

        -- Source and transform batches always run. A single check opens its saved
        -- result unless it has never run or an explicit rerun was requested.
        IF @CandidateId IS NULL
        BEGIN
            IF @Run=1 OR @Investigate=1
                THROW 51000, N''Select one check with @CandidateId to rerun or investigate it.'', 1;
            EXEC dbo.Run @SourceDatabaseName=@SourceDatabaseName, @RunId=@RunId OUTPUT, @EmitResults=0, @Transform=@Transform;
            SELECT COALESCE(f.[Transform] COLLATE DATABASE_DEFAULT, r.TransformName, r.Transforms) AS [Transform], COALESCE(r.FindingTitle,r.CheckName) AS [Check],
                   r.[Why look],
                   CONCAT(N''EXEC [MetaDQ].dbo.[Check] @CheckNo = '',r.CheckNo,N'', @RunId = '',r.RunId,
                       N'', @TransformScriptId = N''+CHAR(39)+REPLACE(f.TransformScriptId,CHAR(39),CHAR(39)+CHAR(39))+CHAR(39),
                       N'';'') AS [Next step], r.Outcome,
                   COALESCE(f.Disposition,r.ReviewDisposition) AS [Review decision], COALESCE(f.Reason,r.ReviewReason) AS [Review reason]
            FROM dbo.ReviewDetails r
            OUTER APPLY (
                SELECT * FROM dbo.RunFindingReviews(r.RunId,r.CandidateId)
                WHERE r.Outcome IN (N''Suspect rows found'',N''Transform pattern identified'',N''Table changed'')
            ) f
            WHERE r.RunId=@RunId AND (@IncludeClean=1 OR r.Outcome NOT IN (N''No suspect rows'',N''Baseline recorded'',N''Within limits'',N''Unchanged''))
            ORDER BY [Transform], [Check], r.CandidateId;
            RETURN;
        END;

        IF @Transform IS NOT NULL
        BEGIN
            SELECT @TransformScriptId=MIN(TransformScriptId) FROM dbo.CheckTransform
            WHERE SourceDatabaseName=@SourceDatabaseName AND TransformScriptId=@Transform;
            IF @TransformScriptId IS NULL
                SELECT @TransformScriptId=CASE WHEN COUNT(DISTINCT TransformScriptId)=1 THEN MIN(TransformScriptId) END
                FROM dbo.CheckTransform WHERE SourceDatabaseName=@SourceDatabaseName AND [Transform]=@Transform;
            IF @TransformScriptId IS NULL
                THROW 51000, N''This transform is unknown or ambiguous. Supply its script ID.'', 1;
        END;

        IF @Run=0
        BEGIN
            SELECT @RunId=COALESCE(r.RunId,r.LatestAttemptRunId), @CurrentOutcome=r.Outcome,
                   @LatestAttemptRunId=r.LatestAttemptRunId, @LatestAttemptOutcome=r.LatestAttemptOutcome
            FROM dbo.CurrentCheckResults(0) r
            WHERE r.SourceDatabaseName=@SourceDatabaseName AND r.CandidateId=@CandidateId
              AND (@TransformScriptId IS NULL OR r.TransformScriptId=@TransformScriptId);
            DECLARE @Placements int=@@ROWCOUNT;
            IF @Placements>1
                THROW 51000, N''This check is used by multiple transformations. Select one with @Transform.'', 1;
            IF @Placements=0
                THROW 51000, N''The selected check is not registered in this scope.'', 1;
            IF @RunId IS NULL AND EXISTS (SELECT 1 FROM dbo.TimedOutChecks
                WHERE SourceDatabaseName=@SourceDatabaseName AND CandidateId=@CandidateId)
                SET @Held=1;
        END;

        IF @RunId IS NULL AND @Held=0
        BEGIN
            EXEC dbo.Run @SourceDatabaseName=@SourceDatabaseName, @RunId=@RunId OUTPUT, @EmitResults=0,
                @Transform=@TransformScriptId, @CandidateId=@CandidateId, @RetryTimedOut=@Run;
        END;
        SELECT @CheckNo=CheckNo FROM dbo.CheckReview WHERE RunId=@RunId AND CandidateId=@CandidateId;
    END;
    DECLARE @SourceDatabase sysname = (SELECT SourceDatabaseName FROM dbo.RunLog WHERE RunId=@RunId);

    DECLARE @Kind nvarchar(128), @Mode nvarchar(64), @Outcome nvarchar(64),
            @Title nvarchar(256), @Relationship nvarchar(512), @Transforms nvarchar(max),
            @MeasurementSql nvarchar(max), @DetailSql nvarchar(max), @Error nvarchar(max),
            @Probe nvarchar(max), @EvidenceQuery nvarchar(max), @ShowSample bit = 0,
            @Groups bigint, @Rows bigint, @PerInputRow bit,
            @ScopedTransform nvarchar(512), @PlacementId nvarchar(512), @PlacementName nvarchar(512), @AssessmentId bigint,
            @PlacementNo int, @ReviewTransformScriptId nvarchar(512), @CanReview bit=0,
            @ReviewedBy sysname, @ReviewReason nvarchar(1000), @ReviewDisposition nvarchar(40),
            @ReviewRunId bigint, @ReviewCheckNo bigint,
            @RuleObject nvarchar(517), @RuleAlarm nvarchar(20), @Expectation nvarchar(max),
            @Thresholds nvarchar(256), @RuleObservation nvarchar(max), @IsEstimate bit;

    SELECT @Kind = r.[CandidateKind], @Mode = r.[OutputMode], @Outcome = r.[Outcome],
           @Title = COALESCE(r.[FindingTitle], c.[CheckName], r.[CandidateId]),
           @Relationship = r.[CheckedRelationship], @Transforms = COALESCE(r.[TransformName], r.[Transforms]),
           @MeasurementSql = c.MeasurementSql, @DetailSql = c.DetailSql, @Probe = c.MatchProbe,
           @EvidenceQuery = c.EvidenceQuery, @CandidateId = r.CandidateId,
           @Groups = r.[FindingGroups], @Rows = r.[SuspectRows], @PerInputRow = c.[PerInputRow],
           @ScopedTransform = r.[TransformName], @ReviewedBy = r.[ReviewedBy], @ReviewReason = r.[ReviewReason],
           @ReviewDisposition = r.[ReviewDisposition], @AssessmentId = r.AssessmentId,
           @RuleObject=r.RuleObject, @RuleAlarm=r.AlarmLevel, @Expectation=r.Expectation,
           @Thresholds=r.Thresholds, @RuleObservation=r.[Saved observation],@IsEstimate=r.IsEstimate,
           @CanReview = CASE WHEN r.RunStatus IN (N''Completed'', N''CompletedWithErrors'')
                              AND r.Outcome IN (N''Suspect rows found'', N''Transform pattern identified'', N''Table changed'') THEN 1 ELSE 0 END,
           @Error = CASE WHEN r.[Outcome] IN (N''Execution error'', N''Timed out'') THEN r.[Explanation] END
    FROM [MetaDQ].[dbo].[ReviewDetails] AS r
    JOIN dbo.RunCheck AS c ON c.RunId=r.RunId AND c.CandidateId=r.CandidateId
    WHERE r.[RunId] = @RunId AND r.[SourceDatabaseName] = @SourceDatabase AND r.[CheckNo] = @CheckNo;

    IF @Held=1
        SELECT @SourceDatabase=c.SourceDatabaseName, @AssessmentId=s.AssessmentId,
               @Title=c.CheckName, @Outcome=@CurrentOutcome, @Transforms=@Transform
        FROM dbo.CheckCatalog c JOIN dbo.CheckSource s ON s.SourceDatabaseName=c.SourceDatabaseName
        WHERE c.SourceDatabaseName=@SourceDatabaseName AND c.CandidateId=@CandidateId;

    IF @Outcome IS NULL
        THROW 51000, N''Check not found for this run and database. Copy the command from MetaDQ.dbo.Dashboard.'', 1;

    DECLARE @JoinCount int, @Checked nvarchar(max), @Compared nvarchar(max);
    SELECT @JoinCount=COUNT(*),
           @Checked=MAX(CASE CheckedSide WHEN ''Left'' THEN LeftInput ELSE RightInput END),
           @Compared=MAX(CASE CheckedSide WHEN ''Left'' THEN RightInput ELSE LeftInput END)
    FROM dbo.RunCheckJoin WHERE RunId=@RunId AND CandidateId=@CandidateId;

    SELECT @PlacementId=TransformScriptId, @PlacementName=TransformName FROM dbo.RunLog WHERE RunId=@RunId;
    IF @PlacementId IS NOT NULL AND @TransformScriptId IS NOT NULL
        AND @PlacementId COLLATE Latin1_General_100_BIN2<>@TransformScriptId
        THROW 51000, N''This transform was not checked in the selected run.'', 1;
    IF @PlacementId IS NULL AND @ScopedTransform IS NULL
    BEGIN
        -- Only a unique recorded placement can authorize a new decision.
        SELECT @PlacementNo=MIN(p.TransformNo), @PlacementId=MIN(p.TransformScriptId), @PlacementName=MIN(p.[Transform])
        FROM dbo.CandidateCoverage p
        WHERE p.AssessmentId=@AssessmentId AND p.CandidateId=@CandidateId COLLATE Latin1_General_100_BIN2
          AND (@TransformScriptId IS NULL OR p.TransformScriptId=@TransformScriptId)
        HAVING COUNT(*)=1;
        IF @PlacementId IS NULL AND @TransformScriptId IS NOT NULL AND NOT EXISTS (
            SELECT 1 FROM dbo.CandidateCoverage WHERE AssessmentId=@AssessmentId AND CandidateId=@CandidateId COLLATE Latin1_General_100_BIN2)
            SELECT @PlacementId=t.TransformScriptId, @PlacementName=t.[Transform] FROM dbo.CheckTransform t
            JOIN dbo.CheckSource s ON s.SourceDatabaseName=t.SourceDatabaseName
            WHERE t.SourceDatabaseName=@SourceDatabase
              AND (s.AssessmentId=@AssessmentId OR (s.AssessmentId IS NULL AND @AssessmentId IS NULL))
              AND t.CandidateId=@CandidateId COLLATE Latin1_General_100_BIN2
              AND t.TransformScriptId=@TransformScriptId;
        IF @PlacementId IS NULL AND @TransformScriptId IS NOT NULL
            THROW 51000, N''The selected transformation cannot be identified for this check.'', 1;
        SET @Transforms=COALESCE(@PlacementName,@Transforms);
    END;

    -- A saved command can still be the current result after a newer attempt
    -- failed. Keep that warning scoped to the same result and placement.
    DECLARE @failedAttempt nvarchar(max);
    IF @RunId IS NOT NULL AND @Run=0
        SELECT @LatestAttemptRunId=r.LatestAttemptRunId, @LatestAttemptOutcome=r.LatestAttemptOutcome,
            @failedAttempt=CASE WHEN r.LatestAttemptRunId<>@RunId AND r.LatestAttemptOutcome IN
                (N''Execution error'',N''Timed out'',N''Run interrupted'',N''Measurement unavailable'') THEN r.LatestAttemptSql END
        FROM dbo.CurrentCheckResults(0) r
        WHERE r.SourceDatabaseName=@SourceDatabase AND r.CandidateId=@CandidateId AND r.RunId=@RunId
          AND (r.TransformScriptId=@PlacementId OR (r.TransformScriptId IS NULL AND @PlacementId IS NULL));

    IF @failedAttempt IS NOT NULL
        SELECT @Error=ErrorMessage FROM dbo.RunCheck WHERE RunId=@LatestAttemptRunId AND CandidateId=@CandidateId;

    IF @ReviewedBy IS NULL AND @Outcome IN (N''Suspect rows found'', N''Transform pattern identified'', N''Table changed'')
    BEGIN
        SELECT @ReviewedBy=d.ReviewedBy, @ReviewReason=d.Reason, @ReviewDisposition=d.Disposition,
               @ReviewRunId=d.RunId, @ReviewCheckNo=d.CheckNo, @ReviewTransformScriptId=d.ReviewTransformScriptId
        FROM dbo.ApplicableFindingReview(@RunId,@CandidateId,@PlacementId,@PlacementName) d;
    END;

    DECLARE @PlacementSql nvarchar(max)=N''N''+CHAR(39)+REPLACE(@PlacementId,CHAR(39),CHAR(39)+CHAR(39))+CHAR(39);
    DECLARE @RetryPlacementId nvarchar(512)=@PlacementId, @RetryCandidateId nvarchar(256)=@CandidateId;
    IF @Outcome=N''Timed out''
        SELECT @RetryCandidateId=h.CandidateId, @RetryPlacementId=(
            SELECT MIN(t.TransformScriptId) FROM dbo.CheckTransform t
            WHERE t.SourceDatabaseName=h.SourceDatabaseName AND t.CandidateId=h.CandidateId AND t.[Transform]=@PlacementName
            HAVING COUNT(DISTINCT t.TransformScriptId)=1)
        FROM dbo.TimedOutChecks h
        JOIN dbo.CheckSource s ON s.SourceDatabaseName=h.SourceDatabaseName
        WHERE h.RunId=@RunId AND h.CheckNo=@CheckNo AND s.AssessmentId<>@AssessmentId;
    IF EXISTS (SELECT 1 FROM dbo.CheckSource s JOIN dbo.CheckCatalog c ON c.SourceDatabaseName=s.SourceDatabaseName
        WHERE s.SourceDatabaseName=@SourceDatabase AND c.CandidateId=@RetryCandidateId
          AND (s.AssessmentId=@AssessmentId OR (s.AssessmentId IS NULL AND @AssessmentId IS NULL)
              OR EXISTS (SELECT 1 FROM dbo.TimedOutChecks h WHERE h.RunId=@RunId AND h.CheckNo=@CheckNo AND h.CandidateId=c.CandidateId))
          AND (@PlacementId IS NULL OR EXISTS (SELECT 1 FROM dbo.CheckTransform t
              WHERE t.SourceDatabaseName=s.SourceDatabaseName AND t.CandidateId=c.CandidateId AND t.TransformScriptId=@RetryPlacementId)))
        SET @RetrySql=CONCAT(N''EXEC [MetaDQ].dbo.[Check] @SourceDatabaseName = N'',QUOTENAME(@SourceDatabase,CHAR(39)),
            N'', @Transform = N''+CHAR(39)+REPLACE(@RetryPlacementId,CHAR(39),CHAR(39)+CHAR(39))+CHAR(39),
            N'', @CandidateId = N'',CHAR(39),REPLACE(@RetryCandidateId,CHAR(39),CHAR(39)+CHAR(39)),CHAR(39),N'', @Run = 1;'');

    DECLARE @Observed nvarchar(max), @Decision nvarchar(max), @Current nvarchar(max), @EvidenceError nvarchar(max);
    DECLARE @Matched bigint, @Repeated bigint, @Maximum bigint;
    DECLARE @Parameters nvarchar(256) = N''@Matched bigint OUTPUT, @Repeated bigint OUTPUT, @Maximum bigint OUTPUT'';
    DECLARE @context nvarchar(300) = N''USE '' + QUOTENAME(@SourceDatabase) + N'';'' + NCHAR(10);
    SET @DetailSql = @context + @DetailSql;
    SET @Probe = @context + @Probe;

    IF @Investigate=1 AND @Probe IS NOT NULL AND @Outcome IN (N''Suspect rows found'', N''No suspect rows'')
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
    ELSE IF @Outcome IN (N''Table changed'',N''Baseline recorded'',N''Within limits'',N''Unchanged'')
    BEGIN
        SET @ShowSample=1;
        SET @Decision=CASE WHEN @Outcome=N''Table changed'' AND @IsEstimate=0 AND @ReviewedBy IS NULL
            THEN N''Verify the change with the table owner. Dismissing the finding clears the alarm and keeps the baseline.'' END;
    END
    ELSE IF @Outcome = N''No suspect rows''
        SET @Observed = N''This check found zero suspect groups in the saved run.'';
    ELSE IF @Outcome = N''Execution error''
        SET @Decision = N''Correct the SQL error, then use Run again.'';
    ELSE IF @Outcome = N''Timed out'' OR @Held=1
        SET @Decision = N''This check timed out. Automatic runs skip it until you explicitly run it again.'';

    IF @RuleObject IS NOT NULL
        SELECT @Observed=@RuleObservation, @Transforms=NULL;

    IF @JoinCount > 0 AND @Outcome=N''Suspect rows found''
    BEGIN
        IF @Kind IN (N''JoinOrphan'', N''ImpliedForeignKeyMissingReference'', N''OuterJoinNullExpansion'')
        BEGIN
            SET @Observed = CASE WHEN @JoinCount=1 THEN CONCAT(@Rows, CASE WHEN @Rows=1 THEN N'' row in '' ELSE N'' rows in '' END,
                @Checked, CASE WHEN @Rows=1 THEN N'' has'' ELSE N'' have'' END, N'' no matching row in '',@Compared,N''.'')
                ELSE CONCAT(@Rows,CASE WHEN @Rows=1 THEN N'' unmatched row occurrence across '' ELSE N'' unmatched row occurrences across '' END,
                    @JoinCount,N'' join comparisons.'') END;
            SET @Decision = CASE WHEN @Kind=N''ImpliedForeignKeyMissingReference'' THEN
                N''The checked input holds the inferred reference. Compare its keys with the lookup to investigate missing lookup references.''
                WHEN @Kind=N''OuterJoinNullExpansion'' THEN
                N''The outer join keeps the checked rows. Review whether a match in the other input is required.''
                WHEN @JoinCount=1 THEN CONCAT(N''If '',@Checked,N'' is the lookup, these keys are unreferenced by '',@Compared,
                    N''. If '',@Compared,N'' is the lookup, the checked rows have missing lookup references.'')
                ELSE N''For each comparison, a checked lookup row is unreferenced by the other input. A checked referencing row is missing its lookup match.'' END;
        END
        ELSE IF @JoinCount=1 AND @Kind=N''JoinMultiplicityExplosion'' AND @PerInputRow=1
            SET @Observed=CONCAT(@Groups, CASE WHEN @Groups=1 THEN N'' row in '' ELSE N'' rows in '' END,@Checked,
                N'' matched more than one row in '',@Compared,N'', producing '',@Rows,N'' joined rows.'');
        ELSE IF @JoinCount=1 AND @Kind=N''ImpliedUniqueKeyViolation''
            SET @Observed=CONCAT(@Groups,N'' repeated lookup key groups in '',@Checked,N''.'');
    END;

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
    ELSE IF @Investigate=1 AND @Outcome = N''Suspect rows found'' AND @Mode = N''RuntimeCheck'' AND @DetailSql IS NOT NULL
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

    ;WITH explanation AS (
    SELECT [Position], 0 AS JoinNo, [Topic], [WhatToKnow]
    FROM (VALUES
        (0, N''Check'', CONVERT(nvarchar(max), @Title)),
        (1, N''Outcome'', @Outcome),
        (2, N''Saved result'', COALESCE(@Observed, CASE WHEN @Outcome IN (N''Execution error'',N''Timed out'',N''Run interrupted'',N''Measurement unavailable'') THEN N''Unknown'' END)),
        (3, N''Latest attempt'', CASE WHEN @LatestAttemptRunId<>@RunId THEN @LatestAttemptOutcome END),
        (4, N''Failed attempt'', @failedAttempt),
        (4, N''Transform'', @Transforms),
        (5, N''Relationship'', @Relationship),
        (6, N''What the data shows now'', @Current),
        (7, N''What to do'', @Decision),
        (3, N''SQL error'', @Error),
        (9, N''Match check error'', @EvidenceError),
        (32, N''Saved check query'', @MeasurementSql),
        (11, N''Review'', CASE WHEN @ReviewedBy IS NOT NULL THEN CONCAT(@ReviewDisposition, N'' ('', @ReviewedBy, N'')'') END),
        (12, N''Review reason'', @ReviewReason),
        (13, N''Review decision'', CASE WHEN @RuleObject IS NULL AND @ScopedTransform IS NULL AND @PlacementNo IS NULL AND @ReviewedBy IS NULL AND @CanReview=1
            THEN N''Choose a transformation in Dashboard and copy its Check SQL to review this finding.'' END),
        (14, N''Dismiss finding'', CASE WHEN (@RuleObject IS NOT NULL OR @ScopedTransform IS NOT NULL OR @PlacementNo IS NOT NULL) AND @ReviewedBy IS NULL AND @CanReview=1 THEN
            CONCAT(N''EXEC [MetaDQ].dbo.MarkNoIssue @RunId = '', @RunId,
                   N'', @CheckNo = '', @CheckNo,
                   CASE WHEN @PlacementNo IS NOT NULL THEN N'', @TransformScriptId = ''+@PlacementSql END,N'';'') END),
        (15, N''Saved check definition'', CASE WHEN @RunId IS NOT NULL AND @MeasurementSql IS NULL THEN N''The exact check SQL was not captured for this historical run.'' END),
        (31, N''Check detail query'', CASE WHEN @DetailSql<>@EvidenceQuery OR @EvidenceQuery IS NULL THEN @DetailSql END),
        (30, N''Evidence query'', @EvidenceQuery),
        (33, N''Match probe query'', CASE WHEN @Probe IS NOT NULL THEN
            CONVERT(nvarchar(max),N''DECLARE @Matched bigint, @Repeated bigint, @Maximum bigint;'') + NCHAR(10) + @Probe
            + NCHAR(10) + N'';SELECT @Matched AS Matched, @Repeated AS Repeated, @Maximum AS MaximumMatches;'' END),
        (19, N''Original review evidence'', CASE WHEN @ReviewRunId<>@RunId THEN
            CONCAT(N''EXEC [MetaDQ].dbo.[Check] @CheckNo = '', @ReviewCheckNo, N'', @RunId = '', @ReviewRunId,
                   N'', @TransformScriptId = N''+CHAR(39)+REPLACE(@ReviewTransformScriptId,CHAR(39),CHAR(39)+CHAR(39))+CHAR(39),N'';'') END),
        (10, N''Investigate'', CASE WHEN @Investigate=0 AND (@Probe IS NOT NULL OR @EvidenceQuery IS NOT NULL)
            AND @Outcome IN (N''Suspect rows found'', N''Transform pattern identified'', N''Table changed'', N''Baseline recorded'',N''Within limits'',N''Unchanged'', N''No suspect rows'') THEN
            CONCAT(N''EXEC [MetaDQ].dbo.[Check] @CheckNo = '', @CheckNo, N'', @RunId = '', @RunId,
                   CASE WHEN @ScopedTransform IS NULL THEN N'', @TransformScriptId = ''+@PlacementSql END,N'', @Investigate = 1;'') END),
        (13, N''Run again'', @RetrySql),
        (16, N''Show SQL'', CASE WHEN @ShowSql=0 AND @RunId IS NOT NULL THEN
            CONCAT(N''EXEC [MetaDQ].dbo.[Check] @CheckNo = '', @CheckNo, N'', @RunId = '', @RunId,
                   CASE WHEN @ScopedTransform IS NULL THEN N'', @TransformScriptId = ''+@PlacementSql END,N'', @ShowSql = 1;'') END),
        (4, N''Expected'', @Expectation),
        (5, N''Thresholds'', @Thresholds),
        (6, CASE WHEN @failedAttempt IS NULL AND @ReviewDisposition=N''Awaiting review'' THEN N''Alarm'' ELSE N''Saved alarm'' END, @RuleAlarm)
    ) AS notes([Position], [Topic], [WhatToKnow])
    UNION ALL
    SELECT info.Position,j.JoinNo,
        CASE WHEN @JoinCount=1 THEN info.Topic ELSE CONCAT(info.Topic,N'' ('',j.JoinNo,N'')'') END,info.WhatToKnow
    FROM dbo.RunCheckJoin j
    CROSS APPLY (VALUES
        (19,N''Checked input'',CASE j.CheckedSide WHEN ''Left'' THEN j.LeftInput + N'' (left)'' ELSE j.RightInput + N'' (right)'' END),
        (20,N''Compared input'',CASE j.CheckedSide WHEN ''Left'' THEN j.RightInput + N'' (right)'' ELSE j.LeftInput + N'' (left)'' END),
        (21,N''Join condition'',j.JoinCondition),
        (34,N''Left input keys'',@context+j.LeftKeysSql),
        (35,N''Right input keys'',@context+j.RightKeysSql)
    ) info(Position,Topic,WhatToKnow)
    WHERE j.RunId=@RunId AND j.CandidateId=@CandidateId
    )
    SELECT [Topic],[WhatToKnow] FROM explanation
    WHERE NULLIF([WhatToKnow], N'''') IS NOT NULL
      AND (@ShowSql=1 OR [Position]<30)
    ORDER BY CASE WHEN [Position]>=30 THEN 2 WHEN JoinNo>0 THEN 1 ELSE 0 END,JoinNo,[Position],[Topic];

    IF @Investigate=1 AND @ShowSample=1 AND @EvidenceQuery IS NOT NULL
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
    @Reason nvarchar(1000) = NULL,
    @TransformScriptId nvarchar(512) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CandidateId nvarchar(256), @AssessmentId bigint, @TransformNo int, @ScopedId nvarchar(512), @ScopedName nvarchar(512);
    SELECT @CandidateId=r.CandidateId, @AssessmentId=r.AssessmentId,
           @ScopedId=l.TransformScriptId, @ScopedName=l.TransformName
    FROM dbo.CheckReview r JOIN dbo.RunLog l ON l.RunId=r.RunId
    WHERE r.RunId=@RunId AND r.CheckNo=@CheckNo
      AND r.RunStatus IN (N''Completed'', N''CompletedWithErrors'')
      AND r.Outcome IN (N''Suspect rows found'', N''Transform pattern identified'', N''Table changed'');

    IF @CandidateId IS NULL
        THROW 51000, N''No reviewable finding was found. Use the Dismiss finding command from [MetaDQ].dbo.[Check].'', 1;

    IF EXISTS (SELECT 1 FROM dbo.AssessmentRule WHERE AssessmentId=@AssessmentId AND CandidateId=@CandidateId)
    BEGIN
        IF @TransformScriptId IS NOT NULL
            THROW 51000, N''A business rule applies to its source database.'', 1;
    END
    ELSE IF @ScopedId IS NULL AND @ScopedName IS NULL
    BEGIN
        SELECT @TransformNo=MIN(TransformNo) FROM dbo.CandidateCoverage
        WHERE AssessmentId=@AssessmentId AND CandidateId=@CandidateId COLLATE Latin1_General_100_BIN2
          AND TransformScriptId=@TransformScriptId
        HAVING COUNT(*)=1;
        IF @TransformNo IS NULL
            THROW 51000, N''Select one transformation for this finding with @TransformScriptId.'', 1;
    END
    ELSE IF @TransformScriptId IS NOT NULL AND (@ScopedId IS NULL OR @ScopedId COLLATE Latin1_General_100_BIN2<>@TransformScriptId)
        THROW 51000, N''This transform was not checked in the selected run.'', 1;

    INSERT INTO dbo.FindingReview (RunId, CandidateId, TransformNo, ReviewedBy, Reason)
    SELECT @RunId, @CandidateId, @TransformNo, ORIGINAL_LOGIN(), NULLIF(TRIM(@Reason), N'''')
    WHERE NOT EXISTS
    (
        SELECT 1 FROM [MetaDQ].[dbo].[FindingReview] WITH (UPDLOCK, HOLDLOCK)
        WHERE [RunId] = @RunId AND [CandidateId] = @CandidateId
          AND (TransformNo=@TransformNo OR (TransformNo IS NULL AND @TransformNo IS NULL))
    );

    SELECT [Disposition] AS [Review], [ReviewedBy], [Reason]
    FROM [MetaDQ].[dbo].[FindingReview]
    WHERE [RunId] = @RunId AND [CandidateId] = @CandidateId
      AND (TransformNo=@TransformNo OR (TransformNo IS NULL AND @TransformNo IS NULL));
END;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'DROP PROCEDURE IF EXISTS [dbo].[Explain];';
GO
