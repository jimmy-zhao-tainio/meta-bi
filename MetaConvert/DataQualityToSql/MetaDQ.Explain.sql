EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.DashboardChecks AS
SELECT c.SourceDatabaseName, t.TransformScriptId, COALESCE(t.[Transform],r.Transforms COLLATE Latin1_General_100_BIN2) AS [Transform],
       COALESCE(r.FindingTitle,c.CheckName) AS [Check], c.CandidateId,
       CASE WHEN r.ReviewedAtUtc IS NOT NULL THEN N''No issue'' ELSE COALESCE(r.Outcome,N''Not checked'') END AS Outcome,
       COALESCE(r.[Why look],CONCAT_WS(N'' '',N''Not yet checked.'',c.CheckHint)) AS [Why look], r.CheckedAtUtc,
       CASE WHEN r.CheckNo IS NOT NULL THEN CONCAT(N''EXEC [MetaDQ].dbo.Explain @CheckNo = '',r.CheckNo,N'', @RunId = '',r.RunId,N'';'')
            ELSE CONCAT(N''EXEC [MetaDQ].dbo.Measure @SourceDatabaseName = N'', QUOTENAME(c.SourceDatabaseName,CHAR(39)),
                        CASE WHEN t.TransformScriptId IS NOT NULL THEN N'', @Transform = N'' + CHAR(39) +
                             REPLACE(t.TransformScriptId COLLATE DATABASE_DEFAULT,CHAR(39),CHAR(39)+CHAR(39)) + CHAR(39) END,N'';'') END AS [Next step]
FROM dbo.CheckCatalog c
LEFT JOIN dbo.CheckTransform t ON t.SourceDatabaseName=c.SourceDatabaseName AND t.CandidateId=c.CandidateId
OUTER APPLY (
    SELECT TOP (1) r.RunId FROM dbo.RunLog r JOIN dbo.RunCheck k ON k.RunId=r.RunId
    WHERE r.SourceDatabaseName=c.SourceDatabaseName AND k.CandidateId COLLATE Latin1_General_100_BIN2=c.CandidateId
      AND (r.TransformScriptId IS NULL OR r.TransformScriptId COLLATE Latin1_General_100_BIN2=t.TransformScriptId)
      AND r.Status IN (N''Completed'',N''CompletedWithErrors'',N''Failed'')
    ORDER BY r.RunId DESC
) latest
LEFT JOIN dbo.ReviewDetails r ON r.RunId=latest.RunId AND r.CandidateId COLLATE Latin1_General_100_BIN2=c.CandidateId
UNION ALL
-- Existing installations can open saved outcomes before registering an updated pack.
SELECT r.SourceDatabaseName, NULL, COALESCE(r.TransformName,r.Transforms) COLLATE Latin1_General_100_BIN2,
       COALESCE(r.FindingTitle,r.CandidateId),r.CandidateId COLLATE Latin1_General_100_BIN2,
       CASE WHEN r.ReviewedAtUtc IS NOT NULL THEN N''No issue'' ELSE r.Outcome END,r.[Why look],r.CheckedAtUtc,
       CONCAT(N''EXEC [MetaDQ].dbo.Explain @CheckNo = '',r.CheckNo,N'', @RunId = '',r.RunId,N'';'')
FROM dbo.ReviewDetails r
WHERE NOT EXISTS (SELECT 1 FROM dbo.CheckSource s WHERE s.SourceDatabaseName=r.SourceDatabaseName)
  AND r.RunId=(SELECT MAX(l.RunId) FROM dbo.RunLog l JOIN dbo.RunCheck c ON c.RunId=l.RunId
      WHERE l.SourceDatabaseName=r.SourceDatabaseName AND c.CandidateId=r.CandidateId
        AND l.Status IN (N''Completed'',N''CompletedWithErrors'',N''Failed''));
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER PROCEDURE dbo.Dashboard
    @SourceDatabaseName sysname = NULL,
    @Transform nvarchar(512) = NULL,
    @Help bit = 0
AS
BEGIN
    SET NOCOUNT ON;
    IF @Help=1
    BEGIN
        SELECT [SQL], [What it does] FROM (VALUES
            (1,N''EXEC [MetaDQ].dbo.Dashboard;'',N''Show saved results across sources.''),
            (2,N''EXEC [MetaDQ].dbo.Dashboard @SourceDatabaseName = N''''Source'''';'',N''Focus on one source. Add @Transform to filter by name or script ID.''),
            (3,N''EXEC [MetaDQ].dbo.Measure @SourceDatabaseName = N''''Source'''';'',N''Measure every registered check for one source.''),
            (4,N''EXEC [MetaDQ].dbo.Measure @SourceDatabaseName = N''''Source'''', @Transform = N''''Transform'''';'',N''Measure one transform. Add @IncludeClean = 1 to see clean checks.''),
            (5,NULL,N''Copy Next step to inspect evidence or measure an unchecked transform. Measure one transform to record a review decision for it.'')
        ) h(n,[SQL],[What it does]) ORDER BY n;
        RETURN;
    END;
    SELECT * INTO #checks FROM dbo.DashboardChecks
    WHERE (@SourceDatabaseName IS NULL OR SourceDatabaseName=@SourceDatabaseName)
      AND (@Transform IS NULL OR TransformScriptId=@Transform OR [Transform]=@Transform);

    SELECT s.SourceDatabaseName AS [Source], COUNT(DISTINCT c.CandidateId) AS [Checks],
           COUNT_BIG(c.CandidateId) AS [Check placements],
           COUNT_BIG(CASE WHEN c.Outcome IN (N''Review affected rows'',N''Review transform pattern'') THEN 1 END) AS [Needs review],
           COUNT_BIG(CASE WHEN c.Outcome IN (N''Check failed'',N''Run interrupted'') THEN 1 END) AS [Errors],
           COUNT_BIG(CASE WHEN c.Outcome=N''Not checked'' THEN 1 END) AS [Not checked],
           COUNT_BIG(CASE WHEN c.Outcome=N''No issue'' THEN 1 END) AS [No issue],
           COUNT_BIG(CASE WHEN c.Outcome=N''No rows found'' THEN 1 END) AS [Clean],
           MAX(c.CheckedAtUtc) AS [Last checked UTC],
           CASE WHEN s.Registered=1 THEN CONCAT(N''EXEC [MetaDQ].dbo.Measure @SourceDatabaseName = N'',QUOTENAME(s.SourceDatabaseName,CHAR(39)),N'';'')
                ELSE N''Register the regenerated checks to measure this source.'' END AS [Measure source]
    FROM (SELECT SourceDatabaseName,1 AS Registered FROM dbo.CheckSource UNION ALL
          SELECT DISTINCT c.SourceDatabaseName,0 FROM #checks c WHERE NOT EXISTS
              (SELECT 1 FROM dbo.CheckSource reg WHERE reg.SourceDatabaseName=c.SourceDatabaseName)) s
    LEFT JOIN #checks c ON c.SourceDatabaseName=s.SourceDatabaseName
    WHERE (@SourceDatabaseName IS NULL OR s.SourceDatabaseName=@SourceDatabaseName)
      AND (@Transform IS NULL OR c.CandidateId IS NOT NULL)
    GROUP BY s.SourceDatabaseName,s.Registered ORDER BY s.SourceDatabaseName;

    SELECT SourceDatabaseName AS [Source],[Transform],[Check],Outcome,[Why look],[Next step]
    FROM #checks ORDER BY CASE Outcome WHEN N''Check failed'' THEN 0 WHEN N''Run interrupted'' THEN 0
        WHEN N''Review affected rows'' THEN 1 WHEN N''Review transform pattern'' THEN 2 WHEN N''Not checked'' THEN 3 ELSE 4 END,
        SourceDatabaseName,[Transform],[Check],CandidateId,TransformScriptId;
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
            @DetailSql nvarchar(max), @Error nvarchar(max), @Probe nvarchar(max), @EvidenceQuery nvarchar(max),
            @CandidateId nvarchar(256), @Groups bigint, @Rows bigint, @PerInputRow bit,
            @ScopedTransform nvarchar(512), @ReviewedBy sysname, @ReviewReason nvarchar(1000);

    SELECT @Kind = r.[CandidateKind], @Mode = r.[OutputMode], @Outcome = r.[Outcome],
           @Title = COALESCE(r.[FindingTitle], c.[CheckName], r.[CandidateId]),
           @Relationship = r.[CheckedRelationship], @Transforms = COALESCE(r.[TransformName], r.[Transforms]),
           @DetailSql = c.[DetailSql], @Probe = c.[MatchProbe], @EvidenceQuery = c.[EvidenceQuery], @CandidateId = r.[CandidateId],
           @Groups = r.[FindingGroups], @Rows = r.[SuspectRows], @PerInputRow = c.[PerInputRow],
           @ScopedTransform = r.[TransformName], @ReviewedBy = r.[ReviewedBy], @ReviewReason = r.[ReviewReason],
           @Error = CASE WHEN r.[Outcome] = N''Check failed'' THEN r.[Explanation] END
    FROM [MetaDQ].[dbo].[CheckReview] AS r
    JOIN dbo.RunCheck AS c ON c.RunId=r.RunId AND c.CandidateId=r.CandidateId
    WHERE r.[RunId] = @RunId AND r.[SourceDatabaseName] = @SourceDatabase AND r.[CheckNo] = @CheckNo;

    IF @Outcome IS NULL
        THROW 51000, N''Check not found for this run and database. Copy the command from MetaDQ.dbo.Dashboard.'', 1;

    DECLARE @Observed nvarchar(max), @Decision nvarchar(max), @Current nvarchar(max), @EvidenceError nvarchar(max);
    DECLARE @Matched bigint, @Repeated bigint, @Maximum bigint;
    DECLARE @Parameters nvarchar(256) = N''@Matched bigint OUTPUT, @Repeated bigint OUTPUT, @Maximum bigint OUTPUT'';

    IF @Probe IS NOT NULL AND @Outcome IN (N''Review affected rows'', N''No rows found'')
    BEGIN
        BEGIN TRY
            SET @Probe = N''USE '' + QUOTENAME(@SourceDatabase) + N'';'' + @Probe;
            EXEC sys.sp_executesql @Probe, @Parameters, @Matched OUTPUT, @Repeated OUTPUT, @Maximum OUTPUT;
        END TRY
        BEGIN CATCH
            SET @EvidenceError = ERROR_MESSAGE();
        END CATCH;
    END;

    IF @Outcome = N''Review affected rows''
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
    ELSE IF @Outcome = N''Review transform pattern''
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
    ELSE IF @Outcome = N''No rows found''
        SET @Observed = N''This check returned zero rows in the saved run.'';
    ELSE IF @Outcome = N''Check failed''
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
        IF @Repeated = 0
            SET @EvidenceQuery = NULL;
    END
    ELSE IF @Outcome = N''Review affected rows'' AND @Mode = N''RuntimeCheck'' AND @DetailSql IS NOT NULL
    BEGIN
        SET @Current = N''The sample uses current data. An empty grid means the evidence query found no matching issues now.'';
    END
    ELSE IF @Outcome = N''Review affected rows'' AND @DetailSql IS NULL
        SET @Current = N''This run predates stored evidence queries. Rerun the registered checks for current evidence.'';
    ELSE IF @Outcome = N''Review transform pattern''
        SET @EvidenceQuery = N''SELECT TOP (20) [RelationshipLabel] AS [Relationship], [TransformViews] AS [Transforms],
       [DominantPattern] AS [Common condition], [OutlierPattern] AS [Different condition]
FROM [MetaDQ].[dbo].[FindingLog]
WHERE [RunId] = '' + CONVERT(nvarchar(20), @RunId) + N'' AND [CandidateId] = N''''''
       + REPLACE(@CandidateId, N'''''''', N'''''''''''') + N''''''
ORDER BY [RelationshipLabel], [OutlierPattern], [FindingId];'';
    ELSE
        SET @EvidenceQuery = NULL;

    IF @EvidenceQuery IS NOT NULL AND @Outcome <> N''Review transform pattern''
        SET @EvidenceQuery = N''USE '' + QUOTENAME(@SourceDatabase) + N'';'' + NCHAR(10) + @EvidenceQuery;

    SELECT [Topic], [WhatToKnow]
    FROM (VALUES
        (1, N''Check'', CONVERT(nvarchar(max), @Title)),
        (2, N''Saved result'', COALESCE(@Observed, N''-'')),
        (3, N''Transform'', @Transforms),
        (4, N''Relationship'', @Relationship),
        (5, N''What the data shows now'', @Current),
        (6, N''What to do'', @Decision),
        (7, N''SQL error'', @Error),
        (8, N''Match check error'', @EvidenceError),
        (9, N''Evidence query'', @EvidenceQuery),
        (10, N''Review'', CASE WHEN @ReviewedBy IS NOT NULL THEN CONCAT(N''No issue ('', @ReviewedBy, N'')'') END),
        (11, N''Review reason'', @ReviewReason),
        (12, N''Review decision'', CASE WHEN @ScopedTransform IS NULL AND @Outcome IN (N''Review affected rows'',N''Review transform pattern'')
            THEN N''To record a decision for a single transform, run MetaDQ.dbo.Measure with its source and @Transform, then open its evidence.'' END),
        (13, N''Mark no issue'', CASE WHEN @ScopedTransform IS NOT NULL AND @ReviewedBy IS NULL
                                      AND @Outcome IN (N''Review affected rows'', N''Review transform pattern'') THEN
            CONCAT(N''EXEC [MetaDQ].dbo.MarkNoIssue @RunId = '', @RunId,
                   N'', @CheckNo = '', @CheckNo, N'';'') END)
    ) AS notes([Position], [Topic], [WhatToKnow])
    WHERE NULLIF([WhatToKnow], N'''') IS NOT NULL
    ORDER BY [Position];

    IF @EvidenceQuery IS NOT NULL
    BEGIN TRY
        EXEC sys.sp_executesql @EvidenceQuery;
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS [Evidence error];
    END CATCH;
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
      AND [Outcome] IN (N''Review affected rows'', N''Review transform pattern'');

    IF @CandidateId IS NULL
        THROW 51000, N''No reviewable finding was found. Use the Mark no issue command from MetaDQ.dbo.Explain.'', 1;

    INSERT INTO [MetaDQ].[dbo].[FindingReview] ([RunId], [CandidateId], [ReviewedBy], [Reason])
    SELECT @RunId, @CandidateId, ORIGINAL_LOGIN(), NULLIF(TRIM(@Reason), N'''')
    WHERE NOT EXISTS
    (
        SELECT 1 FROM [MetaDQ].[dbo].[FindingReview] WITH (UPDLOCK, HOLDLOCK)
        WHERE [RunId] = @RunId AND [CandidateId] = @CandidateId
    );

    SELECT N''No issue'' AS [Review], [ReviewedBy], [Reason]
    FROM [MetaDQ].[dbo].[FindingReview]
    WHERE [RunId] = @RunId AND [CandidateId] = @CandidateId;
END;
';
GO
