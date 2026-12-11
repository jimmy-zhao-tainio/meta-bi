EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER FUNCTION dbo.CurrentCheckResults(@FinishedOnly bit)
RETURNS TABLE AS RETURN (
WITH eligible AS (
    SELECT r.SourceDatabaseName,r.AssessmentId,r.CandidateId COLLATE Latin1_General_100_BIN2 AS CandidateId,
        r.RunId,r.Outcome,r.CheckNo,l.TransformScriptId COLLATE Latin1_General_100_BIN2 AS TransformScriptId,
        l.TransformName COLLATE Latin1_General_100_BIN2 AS TransformName
    FROM dbo.RunLog l JOIN dbo.CheckReview r ON r.RunId=l.RunId
    WHERE @FinishedOnly=0 OR (l.CompletedAtUtc IS NOT NULL AND l.Status IN (N''Completed'',N''CompletedWithErrors'',N''Failed''))
), attempts AS (
    SELECT c.SourceDatabaseName,s.AssessmentId,c.CandidateId,t.TransformScriptId,t.[Transform],c.CheckName,c.CheckHint,
        a.RunId,a.Outcome,a.CheckNo,CONVERT(bit,0) AS PlacementUnknown,CONVERT(bigint,NULL) AS UnresolvedScopedRunId
    FROM dbo.CheckCatalog c
    JOIN dbo.CheckSource s ON s.SourceDatabaseName=c.SourceDatabaseName
    LEFT JOIN dbo.CheckTransform t ON t.SourceDatabaseName=c.SourceDatabaseName AND t.CandidateId=c.CandidateId
    LEFT JOIN eligible a ON a.SourceDatabaseName=c.SourceDatabaseName AND a.CandidateId=c.CandidateId
        AND (a.AssessmentId=s.AssessmentId OR (a.AssessmentId IS NULL AND s.AssessmentId IS NULL))
        AND (a.TransformScriptId=t.TransformScriptId OR (a.TransformScriptId IS NULL AND a.TransformName IS NULL))

    UNION ALL

    -- For saved history, use the transform ID recorded on a scoped run.
    -- Use saved candidate placements from the same assessment for a whole-source run.
    SELECT a.SourceDatabaseName,a.AssessmentId,a.CandidateId,placement.TransformScriptId,
        COALESCE(a.TransformName,p.[Transform],a.TransformScriptId),NULL,NULL,a.RunId,a.Outcome,a.CheckNo,
        CONVERT(bit,CASE WHEN placement.TransformScriptId IS NULL THEN 1 ELSE 0 END),
        CASE WHEN placement.TransformScriptId IS NULL AND a.TransformName IS NOT NULL THEN a.RunId END
    FROM eligible a
    OUTER APPLY (
        -- A legacy name identifies a placement only when the saved assessment resolves it uniquely.
        SELECT MIN(p.TransformScriptId) AS TransformScriptId
        FROM dbo.CandidateCoverage p
        WHERE a.TransformScriptId IS NULL AND p.AssessmentId=a.AssessmentId
            AND p.CandidateId=a.CandidateId AND p.[Transform]=a.TransformName
        HAVING COUNT(DISTINCT p.TransformScriptId)=1
    ) named
    OUTER APPLY (
        SELECT DISTINCT p.TransformScriptId,p.[Transform]
        FROM dbo.CandidateCoverage p
        WHERE p.AssessmentId=a.AssessmentId AND p.CandidateId=a.CandidateId AND p.TransformScriptId IS NOT NULL
            AND ((a.TransformScriptId IS NULL AND a.TransformName IS NULL)
                 OR p.TransformScriptId=COALESCE(a.TransformScriptId,named.TransformScriptId))
    ) p
    CROSS APPLY (VALUES (COALESCE(a.TransformScriptId,p.TransformScriptId))) placement(TransformScriptId)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.CheckSource s WHERE s.SourceDatabaseName=a.SourceDatabaseName)
), results AS (
    SELECT a.*,ROW_NUMBER() OVER (
            PARTITION BY SourceDatabaseName,AssessmentId,CandidateId,TransformScriptId,UnresolvedScopedRunId
            ORDER BY RunId DESC) AS AttemptRank,
        FIRST_VALUE(CASE WHEN valid.Result=1 THEN RunId END) OVER (
            PARTITION BY SourceDatabaseName,AssessmentId,CandidateId,TransformScriptId,UnresolvedScopedRunId
            ORDER BY valid.Result DESC,RunId DESC) AS ResultRunId
    FROM attempts a
    CROSS APPLY (VALUES (CASE WHEN Outcome IN (N''No suspect rows'',N''Suspect rows found'',N''Transform pattern identified'')
                              THEN 1 ELSE 0 END)) valid(Result)
)
SELECT a.SourceDatabaseName,a.TransformScriptId,
       COALESCE(a.[Transform],r.Transforms COLLATE Latin1_General_100_BIN2) AS [Transform],
       COALESCE(r.FindingTitle,r.CheckName,a.CheckName,latest.CheckName,a.CandidateId COLLATE DATABASE_DEFAULT) AS [Check],a.CandidateId,
       COALESCE(r.Outcome,CASE WHEN a.RunId IS NULL THEN N''Not run'' ELSE N''Unknown'' END) AS Outcome,
       COALESCE(review.Disposition,r.ReviewDisposition,N''Not applicable'') AS ReviewDisposition,
       a.AssessmentId,r.RunId,
       COALESCE(CASE WHEN review.RunId IS NOT NULL THEN CONCAT_WS(N'' '', CONCAT(review.Disposition,N''.''), review.Reason) END,
           r.[Why look],CASE WHEN a.RunId IS NOT NULL THEN N''No valid result has been saved.''
                                 ELSE CONCAT_WS(N'' '',N''Not yet checked.'',a.CheckHint) END) AS [Why look],r.CheckedAtUtc,
       COALESCE(commands.ResultSql,commands.AttemptSql,
                CONCAT(N''EXEC [MetaDQ].dbo.Measure @SourceDatabaseName = N'',QUOTENAME(a.SourceDatabaseName,CHAR(39)),
                    CASE WHEN a.TransformScriptId IS NOT NULL THEN N'', @Transform = N''+CHAR(39)+
                        REPLACE(a.TransformScriptId COLLATE DATABASE_DEFAULT,CHAR(39),CHAR(39)+CHAR(39))+CHAR(39) END,
                    N'', @CandidateId = N'',CHAR(39),REPLACE(a.CandidateId COLLATE DATABASE_DEFAULT,CHAR(39),CHAR(39)+CHAR(39)),CHAR(39),
                    N'', @IncludeClean = 1;'')) AS [Next step],
       a.Outcome AS LatestAttemptOutcome,a.RunId AS LatestAttemptRunId,
       commands.AttemptSql AS LatestAttemptSql,r.[Saved observation] AS Evidence,
       CASE WHEN a.PlacementUnknown=1 THEN N''The saved history does not identify this transformation placement.'' END AS PlacementNote,
       CASE WHEN review.RunId IS NULL THEN r.ReviewReason ELSE review.Reason END AS ReviewReason
FROM results a
LEFT JOIN dbo.ReviewDetails r ON r.RunId=a.ResultRunId AND r.CandidateId COLLATE Latin1_General_100_BIN2=a.CandidateId
LEFT JOIN dbo.RunCheck latest ON latest.RunId=a.RunId AND latest.CandidateId COLLATE Latin1_General_100_BIN2=a.CandidateId
OUTER APPLY (
    SELECT d.* FROM dbo.ApplicableFindingReview(r.RunId, a.CandidateId, a.TransformScriptId, a.[Transform]) d
    WHERE r.Outcome IN (N''Suspect rows found'', N''Transform pattern identified'')
) review
CROSS APPLY (VALUES (
    CASE WHEN r.CheckNo IS NOT NULL THEN CONCAT(N''EXEC [MetaDQ].dbo.Explain @CheckNo = '',r.CheckNo,N'', @RunId = '',r.RunId,
        CASE WHEN r.TransformName IS NULL AND review.RunId IS NOT NULL
             THEN N'', @TransformScriptId = N''+CHAR(39)+
                  REPLACE(a.TransformScriptId COLLATE DATABASE_DEFAULT,CHAR(39),CHAR(39)+CHAR(39))+CHAR(39) END,N'';'') END,
    CASE WHEN a.CheckNo IS NOT NULL THEN CONCAT(N''EXEC [MetaDQ].dbo.Explain @CheckNo = '',a.CheckNo,N'', @RunId = '',a.RunId,N'';'') END
)) commands(ResultSql,AttemptSql)
WHERE a.AttemptRank=1
);
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.DashboardChecks AS
SELECT * FROM dbo.CurrentCheckResults(0);
';
GO

-- Historical reporting surfaces. Every object is created inside MetaDQ.
EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.AssessmentHistory AS
SELECT a.AssessmentId, a.SourceDatabaseName, a.RegisteredAtUtc, a.BindingAnalysisId,
    CASE WHEN a.BindingAnalysisId IS NOT NULL THEN t.Assessed END AS AssessedTransforms,
    CASE WHEN a.BindingAnalysisId IS NOT NULL THEN COALESCE(t.ContractViolations,0) END AS ContractViolations,
    CASE WHEN a.BindingAnalysisId IS NOT NULL THEN t.AffectedTransforms END AS TransformsWithViolations,
    c.GeneratedMeasurements
FROM dbo.Assessment a
CROSS APPLY (
    SELECT COUNT_BIG(*) AS Assessed, SUM(t.ContractViolations) AS ContractViolations,
        COUNT_BIG(CASE WHEN t.ContractViolations > 0 THEN 1 END) AS AffectedTransforms
    FROM dbo.TransformationCoverage t WHERE t.AssessmentId=a.AssessmentId
) t
CROSS APPLY (
    SELECT COUNT_BIG(*) AS GeneratedMeasurements FROM dbo.AssessmentCandidate c
    WHERE c.AssessmentId=a.AssessmentId AND c.GenerationOutcome=N''Generated measurement''
) c;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.MeasurementRuns AS
SELECT RunId, AssessmentId, SourceDatabaseName, StartedAtUtc, CompletedAtUtc, Status,
    TransformScriptId, TransformName, ErrorMessage, RequestedCandidateId
FROM dbo.RunLog;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.MeasurementEvidence AS
SELECT r.AssessmentId, r.RunId, r.CheckNo, r.CandidateId, r.SourceDatabaseName,
    r.CheckName, r.FindingTitle, r.Outcome, r.ReviewDisposition, r.[Why look],
    r.Explanation, r.ReviewedAtUtc, r.ReviewedBy, r.ReviewReason,
    c.MeasurementSql, c.DetailSql, c.EvidenceQuery, c.MatchProbe
FROM dbo.ReviewDetails r
JOIN dbo.RunCheck c ON c.RunId=r.RunId AND c.CandidateId=r.CandidateId;
';
GO

-- Monitoring uses aggregate results from each active pack and matching whole-source runs.
EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.MonitoringScope AS
WITH sources AS (
    SELECT s.SourceDatabaseName,s.AssessmentId,1 AS Registered FROM dbo.CheckSource s
    UNION ALL
    SELECT DISTINCT l.SourceDatabaseName,NULL,0 FROM dbo.RunLog l
    WHERE NOT EXISTS (SELECT 1 FROM dbo.CheckSource s WHERE s.SourceDatabaseName=l.SourceDatabaseName)
)
SELECT s.SourceDatabaseName,s.AssessmentId,recent.RunId,
    CASE WHEN a.BindingAnalysisId IS NULL THEN 0 ELSE 1 END AS HasAssessment
FROM sources s LEFT JOIN dbo.Assessment a ON a.AssessmentId=s.AssessmentId
OUTER APPLY (
    SELECT TOP (1) r.RunId FROM dbo.RunLog r
    WHERE r.SourceDatabaseName=s.SourceDatabaseName
      AND (s.Registered=0 OR r.AssessmentId=s.AssessmentId OR (r.AssessmentId IS NULL AND s.AssessmentId IS NULL))
      AND r.TransformScriptId IS NULL AND r.TransformName IS NULL AND r.RequestedCandidateId IS NULL
      AND r.CompletedAtUtc IS NOT NULL AND r.Status IN (''Completed'',''CompletedWithErrors'',''Failed'')
    ORDER BY r.CompletedAtUtc DESC, r.RunId DESC
) recent;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.MonitoringAssessment AS
SELECT a.AssessmentId, a.SourceDatabaseName, a.RegisteredAtUtc, a.AssessedTransforms AS Assessed,
    CASE WHEN a.BindingAnalysisId IS NOT NULL THEN t.Validated END AS Validated,
    a.TransformsWithViolations AS Affected, a.ContractViolations AS Violations,
    CASE WHEN a.BindingAnalysisId IS NOT NULL THEN f.BindingLimits END AS BindingLimits,
    CASE WHEN a.BindingAnalysisId IS NOT NULL THEN f.ValidationLimits END AS ValidationLimits,
    CASE WHEN a.BindingAnalysisId IS NOT NULL THEN f.JoinLimits END AS JoinLimits,
    a.GeneratedMeasurements AS Generated, c.CannotGenerate
FROM dbo.AssessmentHistory a
CROSS APPLY (
    SELECT COUNT_BIG(*) AS Validated FROM dbo.AssessmentTransform t
    WHERE t.AssessmentId=a.AssessmentId AND t.Outcome=''Validated''
) t
CROSS APPLY (
    SELECT COUNT_BIG(CASE WHEN f.FindingClass=''Binding limitation'' THEN 1 END) AS BindingLimits,
        COUNT_BIG(CASE WHEN f.FindingClass=''Validation limitation'' THEN 1 END) AS ValidationLimits,
        COUNT_BIG(CASE WHEN f.FindingClass=''Join comparison limitation'' THEN 1 END) AS JoinLimits
    FROM dbo.AssessmentFinding f WHERE f.AssessmentId=a.AssessmentId
) f
CROSS APPLY (
    SELECT COUNT_BIG(*) AS CannotGenerate FROM dbo.AssessmentCandidate c
    WHERE c.AssessmentId=a.AssessmentId AND c.GenerationOutcome IN (''Cannot generate'',''No SQL produced'')
) c;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.MonitoringMeasurement AS
SELECT c.RunId, c.Outcome, c.ReviewDisposition, c.FindingTitle
FROM dbo.CheckReview c
WHERE c.OutputMode=''RuntimeCheck'' OR
    (c.OutputMode IS NULL AND EXISTS (
        SELECT 1 FROM dbo.AssessmentCandidate a WHERE a.AssessmentId=c.AssessmentId
          AND a.CandidateId=c.CandidateId COLLATE Latin1_General_100_BIN2 AND a.GenerationOutcome=''Generated measurement''
    ));
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.MonitoringRun AS
SELECT r.RunId, r.SourceDatabaseName, r.CompletedAtUtc, r.Status,
    m.Executed, m.ClearResults, m.Suspect, m.Errors, m.Unavailable, m.AwaitingReview, m.Dismissed
FROM dbo.RunLog r
CROSS APPLY (
    SELECT COUNT_BIG(CASE WHEN c.Outcome IN (''No suspect rows'',''Suspect rows found'',''Execution error'',''Measurement unavailable'') THEN 1 END) AS Executed,
        COUNT_BIG(CASE WHEN c.Outcome=''No suspect rows'' THEN 1 END) AS ClearResults,
        COUNT_BIG(CASE WHEN c.Outcome=''Suspect rows found'' THEN 1 END) AS Suspect,
        COUNT_BIG(CASE WHEN c.Outcome=''Execution error'' THEN 1 END) AS Errors,
        COUNT_BIG(CASE WHEN c.Outcome=''Measurement unavailable'' THEN 1 END) AS Unavailable,
        COUNT_BIG(CASE WHEN c.Outcome=''Suspect rows found'' AND c.ReviewDisposition=''Awaiting review'' THEN 1 END) AS AwaitingReview,
        COUNT_BIG(CASE WHEN c.Outcome=''Suspect rows found'' AND c.ReviewDisposition=''Dismissed by reviewer'' THEN 1 END) AS Dismissed
    FROM dbo.MonitoringMeasurement c WHERE c.RunId=r.RunId
) m
WHERE r.TransformScriptId IS NULL AND r.TransformName IS NULL AND r.RequestedCandidateId IS NULL
    AND r.CompletedAtUtc IS NOT NULL AND r.Status IN (''Completed'',''CompletedWithErrors'',''Failed'');
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.MonitoringOverview AS
SELECT MAX(a.RegisteredAtUtc) AS LatestAssessmentUtc, MAX(r.CompletedAtUtc) AS LatestMeasurementUtc,
    COUNT_BIG(*) AS Sources, COUNT_BIG(a.Assessed) AS AssessedSources, COUNT_BIG(r.RunId) AS MeasuredSources,
    SUM(a.Assessed) AS Assessed, 100.0*SUM(a.Validated)/NULLIF(SUM(a.Assessed),0) AS ValidatedPercent,
    SUM(a.Affected) AS Affected, SUM(a.Violations) AS Violations,
    SUM(a.BindingLimits) AS BindingLimits, SUM(a.ValidationLimits) AS ValidationLimits,
    SUM(a.JoinLimits) AS JoinLimits,
    SUM(a.Generated) AS Generated, SUM(a.CannotGenerate) AS CannotGenerate,
    SUM(r.Executed) AS Executed, SUM(r.ClearResults) AS ClearResults, SUM(r.Suspect) AS Suspect,
    SUM(r.Errors) AS Errors, SUM(r.Unavailable) AS Unavailable,
    SUM(r.AwaitingReview) AS AwaitingReview, SUM(r.Dismissed) AS Dismissed,
    COUNT_BIG(CASE WHEN r.Status=''Failed'' THEN 1 END) AS FailedRuns,
    SUM(a.Validated) AS Validated
FROM dbo.MonitoringScope s
LEFT JOIN dbo.MonitoringAssessment a ON a.AssessmentId=s.AssessmentId
LEFT JOIN dbo.MonitoringRun r ON r.RunId=s.RunId;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.CurrentCheckFindings AS
SELECT * FROM dbo.CurrentCheckResults(1)
WHERE Outcome IN (N''Suspect rows found'',N''Transform pattern identified'');
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.SourceFindingDistribution AS
WITH flagged AS (
    SELECT c.SourceDatabaseName,c.CandidateId,MAX(c.[Check]) AS Category,
        CASE WHEN MAX(CASE WHEN c.ReviewDisposition=N''Awaiting review'' THEN 1 ELSE 0 END)=1
             THEN N''Awaiting review'' ELSE N''Marked no issue'' END AS Disposition
    FROM dbo.CurrentCheckFindings c
    GROUP BY c.SourceDatabaseName,c.AssessmentId,c.CandidateId
)
SELECT s.SourceDatabaseName,bucket.Population,bucket.Category,COUNT_BIG(*) AS Findings,f.FindingClass
FROM dbo.MonitoringScope s
JOIN dbo.AssessmentFinding f ON f.AssessmentId=s.AssessmentId
CROSS APPLY (VALUES (
    CASE WHEN f.FindingClass=''Target contract violation'' THEN ''Structural'' ELSE ''Limitations'' END,
    CASE WHEN f.FindingClass=''Target contract violation'' THEN f.Category
         WHEN f.Category=''ColumnQualifierAmbiguous'' THEN N''Ambiguous column qualifier''
         WHEN f.Category=''UnsupportedColumnReferenceShape'' THEN N''Unsupported column reference''
         WHEN f.FindingClass=''Binding limitation'' THEN N''Other binding limitations''
         WHEN f.Category=''Write type unresolved'' THEN N''Unresolved output type''
         WHEN f.FindingClass=''Validation limitation'' THEN N''Other validation limitations''
         ELSE N''Join comparison unavailable'' END
)) bucket(Population, Category)
GROUP BY s.SourceDatabaseName,bucket.Population,bucket.Category,f.FindingClass
UNION ALL
SELECT SourceDatabaseName,Disposition,Category,COUNT_BIG(*),NULL FROM flagged GROUP BY SourceDatabaseName,Disposition,Category;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.MonitoringDistribution AS
SELECT Population,Category,SUM(Findings) AS Findings,FindingClass FROM dbo.SourceFindingDistribution
GROUP BY Population,Category,FindingClass
UNION ALL
SELECT ''Suspect'', COALESCE(c.FindingTitle,N''Other suspect measurements''), COUNT_BIG(*), NULL
FROM dbo.MonitoringScope s JOIN dbo.MonitoringMeasurement c ON c.RunId=s.RunId
WHERE c.Outcome=''Suspect rows found''
GROUP BY COALESCE(c.FindingTitle,N''Other suspect measurements'')
UNION ALL
-- Count a candidate once, irrespective of how many transformations use it.
SELECT gap.Population, gap.Category, COUNT_BIG(*), NULL
FROM dbo.MonitoringScope s JOIN dbo.AssessmentCandidate c ON c.AssessmentId=s.AssessmentId
CROSS APPLY (VALUES (
    CASE c.GenerationOutcome WHEN ''Cannot generate'' THEN ''Unsupported''
         WHEN ''No SQL produced'' THEN ''Missing definition'' ELSE ''Pending'' END,
    CASE WHEN c.GenerationOutcome=''Awaiting promotion'' THEN N''Awaiting promotion''
         WHEN NULLIF(c.Reason, N'''') IS NOT NULL THEN c.Reason
         ELSE N''No reason recorded.'' END
)) gap(Population, Category)
WHERE c.GenerationOutcome IN (''Cannot generate'', ''No SQL produced'', ''Awaiting promotion'')
GROUP BY gap.Population, gap.Category;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.FindingTypeHelp AS
SELECT * FROM (VALUES
    (N''Missing references'',N''A row on the checked side has no matching row on the other side under the join conditions. Review whether that row should have a match.''),
    (N''Missing matches in outer joins'',N''The outer join keeps a row even though its partner is missing. Columns from the unmatched side are returned as NULL.''),
    (N''Duplicate lookup key'',N''More than one lookup row has the same checked key. A row joining to that key can match more than once.''),
    (N''Join may repeat rows'',N''A row can match multiple rows on the other side of the join, increasing the number of result rows.''),
    (N''Minority join pattern'',N''This transformation joins a pair of inputs differently from the more common pattern in the assessed transformations.''),
    (N''Incomplete composite join'',N''This join uses only part of a column combination used to join the same inputs elsewhere.''),
    (N''Suspicious extra join predicate'',N''This join adds a condition beyond the usual conditions for these inputs. Check which matches it excludes.''),
    (N''Inner join against usually optional relationship'',N''This transformation requires a match where related transformations usually preserve unmatched rows.''),
    (N''Nullability mismatch'',N''The transformation can return NULL for a column whose target requires a value.''),
    (N''Data type'',N''The inferred SQL type of the output column differs from the declared target type.''),
    (N''Length'',N''The output type allows a longer value than the target column can hold.''),
    (N''Precision'',N''The output numeric type allows more digits than the target type.''),
    (N''Scale'',N''The output numeric type allows more fractional digits than the target type.''),
    (N''Unmapped column'',N''An output column has no corresponding target column in the write contract.''),
    (N''Column count'',N''The transformation supplies more write columns than the target accepts.''),
    (N''Ambiguous column qualifier'',N''The qualifier on a column reference could refer to more than one input.''),
    (N''Column reference shape'',N''The analyzer cannot resolve this form of column reference to a source column.''),
    (N''Unresolved output type'',N''The analyzer cannot establish the SQL type of an output expression.''),
    (N''Join comparison unavailable'',N''The analyzer lacks the evidence needed to compare the two join inputs.'')
) h(Label,Meaning);
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.CurrentFindings AS
    SELECT c.[Transform], c.SourceDatabaseName AS [Source], c.[Check] AS Finding,
        c.Outcome, c.ReviewDisposition AS [Review decision], c.[Next step] AS [Explain SQL],
        c.Evidence, c.TransformScriptId, c.CandidateId AS FindingId,
        c.AssessmentId, c.RunId, c.PlacementNote, c.ReviewReason,
        CASE WHEN c.LatestAttemptRunId<>c.RunId
             THEN CONCAT(N''Latest attempt: '',c.LatestAttemptOutcome,N'' (run '',c.LatestAttemptRunId,
                         N''). Showing the saved result from run '',c.RunId,N''.'') END AS AttemptNote
    FROM dbo.CurrentCheckFindings c
    UNION ALL
    SELECT f.[Transform], f.SourceDatabaseName, f.Category, f.FindingClass, NULL, NULL,
        f.Explanation, f.TransformScriptId, f.ObservationId COLLATE Latin1_General_100_BIN2,
        f.AssessmentId,NULL,NULL,NULL,NULL
    FROM dbo.ConformanceFindings f JOIN dbo.CheckSource s
        ON s.SourceDatabaseName=f.SourceDatabaseName AND s.AssessmentId=f.AssessmentId
    WHERE f.FindingClass=N''Target contract violation'';
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.DashboardWorklist AS
SELECT f.*,CONVERT(nvarchar(max),NULL) AS [Measure SQL],CONVERT(nvarchar(max),NULL) AS CheckDescription
FROM dbo.CurrentFindings f
UNION ALL
SELECT c.[Transform],c.SourceDatabaseName,c.[Check],c.Outcome,NULL,NULL,NULL,
    c.TransformScriptId,c.CandidateId,c.AssessmentId,NULL,NULL,NULL,NULL,c.[Next step],c.[Why look]
FROM dbo.DashboardChecks c WHERE c.Outcome=N''Not run'';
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
