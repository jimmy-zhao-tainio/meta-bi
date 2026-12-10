-- Run in SSMS against the instance hosting the existing MetaDQ database.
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
            (1,N''EXEC [MetaDQ].dbo.Dashboard;'',N''Check and finding counts, findings and all registered check placements. Explain a saved attempt or measure a pending placement.''),
            (2,N''EXEC [MetaDQ].dbo.Diagnostics @SourceDatabaseName=N''''Source'''';'',N''Show diagnostic summaries, every assessed transformation, observation and check candidate. @Transform filters by ID or name.''),
            (3,N''EXEC [MetaDQ].dbo.Measure @SourceDatabaseName=N''''Source'''';'',N''Measure the current checks. Use the Measure SQL from a pending row to run just that check at its placement.''),
            (4,N''SELECT * FROM [MetaDQ].dbo.ConformanceFindings;'',N''Historical observations, including the diagnostic, site and expected and observed evidence.''),
            (5,N''SELECT * FROM [MetaDQ].dbo.CheckReview;'',N''Measurement and review history by run and check. Use Explain SQL in the dashboard for individual check evidence.'')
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
            SELECT Label AS [Source],FindingCount AS [DQ findings],MeasuredCount AS [Checks measured],
                CheckCount AS [Checks],OpenCount AS [Checks awaiting review] FROM #summary
            WHERE Population=N''Sources'' ORDER BY FindingCount DESC, Label;

        SELECT status.Scope,status.[Source],status.[DQ findings],status.[Checks measured],status.[Checks],status.[Checks awaiting review],
            status.[Transformations assessed],status.[Sources with unknown transform total],
            status.[Contract violations],status.[Binding diagnostics],status.[Other analysis limits],
            status.[Marked no issue],status.[Checks with execution errors],status.[Checks with unavailable measurements]
        FROM (
            SELECT TOP (1) 0 AS sortOrder,
                CASE WHEN @SourceDatabaseName IS NULL THEN N''All sources'' ELSE N''Database'' END AS Scope,
                @SourceDatabaseName AS [Source],TotalChecks AS [Checks],MeasuredChecks AS [Checks measured],TotalFindings AS [DQ findings],
                TotalAssessedTransforms AS [Transformations assessed],SourcesWithoutTransformCount AS [Sources with unknown transform total],
                OpenChecks AS [Checks awaiting review],
                ContractFindings AS [Contract violations],BindingFindings AS [Binding diagnostics],
                OtherLimits AS [Other analysis limits],DismissedChecks AS [Marked no issue],
                ExecutionErrors AS [Checks with execution errors],
                UnavailableChecks AS [Checks with unavailable measurements]
            FROM #summary WHERE SourceCount<>1
            UNION ALL
            SELECT 1,N''Database'',SourceDatabaseName,CheckCount,MeasuredCount,FindingCount,AssessedTransforms,
                CONVERT(bigint,CASE WHEN AssessedTransforms IS NULL THEN 1 ELSE 0 END),
                OpenCount,ContractCount,BindingCount,
                OtherLimitCount,DismissedCount,ErrorCount,UnavailableCount
            FROM #summary WHERE Population=N''Sources''
        ) status
        ORDER BY status.sortOrder,status.[Source];

        SELECT SourceDatabaseName AS [Source],CASE Population WHEN N''Structural'' THEN N''Target contract violations''
                    WHEN N''Limitations'' THEN N''Coverage diagnostics'' ELSE Population END AS [Section],
            Label AS [Category], COALESCE(FindingCount,CoverageCount) AS [Count],
            CASE WHEN Population=N''Check findings'' THEN OpenCount END AS [Awaiting review],
            CASE WHEN Population=N''Check findings'' THEN DismissedCount END AS [Marked no issue]
        FROM #summary WHERE Population<>N''Sources''
        ORDER BY SourceDatabaseName, CASE Population WHEN N''Check findings'' THEN 1 WHEN N''Structural'' THEN 2 ELSE 3 END, [Count] DESC, Label;
    END
    ELSE
        SELECT @Transform AS [Transformation filter],COALESCE([Source],@SourceDatabaseName) AS [Source],
            COALESCE(MAX(Checks),0) AS [Checks],COUNT_BIG(CASE WHEN DisplayOrder=0 THEN 1 END) AS [Finding placements],
            COUNT_BIG(CASE WHEN DisplayOrder=2 THEN 1 END) AS [Check placements not run]
        FROM (SELECT [Source],Checks,NULL AS DisplayOrder FROM #transformChecks
              UNION ALL SELECT [Source],NULL,DisplayOrder FROM #worklist) scoped
        GROUP BY GROUPING SETS (([Source]),())
        HAVING GROUPING([Source])=0 OR COUNT_BIG(*)=0
        ORDER BY [Source];

    SELECT [Source], [Transform], Finding, Outcome, [Review decision], [Explain SQL], Evidence,
        AttemptNote AS [Latest attempt note],PlacementNote AS [Placement note],[Measure SQL]
    FROM #worklist ORDER BY DisplayOrder,
        [Transform], [Source], TransformScriptId, Finding, Outcome, FindingId, AssessmentId, RunId;

    IF @Transform IS NOT NULL
        EXEC dbo.Diagnostics @SourceDatabaseName=@SourceDatabaseName, @Transform=@Transform;
END;
';
GO
