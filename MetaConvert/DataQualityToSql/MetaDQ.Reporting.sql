-- One row per registered source. Scoped checks can update evidence within
-- the displayed assessment, but only a whole-source refresh can replace it.
EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.AssessmentPublication AS
SELECT s.SourceDatabaseName,s.AssessmentId AS RegisteredAssessmentId,
    s.PublishedRunId,p.AssessmentId AS PublishedAssessmentId,
    COALESCE(p.AssessmentId,s.AssessmentId) AS AssessmentId,
    CONVERT(bit,CASE WHEN p.RunId IS NOT NULL THEN 1 ELSE 0 END) AS HasPublishedResults,
    latest.RunId AS RefreshRunId,
    CASE WHEN latest.Status=N''Running'' THEN latest.AssessmentId END AS ExecutingAssessmentId,
    CASE WHEN latest.Status=N''Running'' THEN N''Running''
         WHEN latest.Status=N''Failed'' THEN N''Failed''
         WHEN latest.Status=N''CompletedWithErrors'' OR latest.SkippedChecks>0 THEN N''Incomplete''
         WHEN latest.RunId IS NULL AND (p.RunId IS NOT NULL OR EXISTS (
              SELECT 1 FROM dbo.CheckCatalog c WHERE c.SourceDatabaseName=s.SourceDatabaseName)) THEN N''Pending''
         ELSE N''Current'' END AS PublicationStatus,
    progress.FinishedChecks,progress.PlannedChecks
FROM dbo.CheckSource s WITH (HOLDLOCK)
LEFT JOIN dbo.RunLog p ON p.RunId=s.PublishedRunId AND p.SourceDatabaseName=s.SourceDatabaseName
OUTER APPLY (
    SELECT TOP (1) r.RunId,r.AssessmentId,r.Status,r.SkippedChecks FROM dbo.RunLog r
    WHERE r.SourceDatabaseName=s.SourceDatabaseName
      AND (r.AssessmentId=s.AssessmentId OR (r.AssessmentId IS NULL AND s.AssessmentId IS NULL))
      AND r.TransformScriptId IS NULL AND r.TransformName IS NULL AND r.RequestedCandidateId IS NULL
      AND r.SupersededAtFinish=0 AND r.RunId>=ISNULL(s.PublishedRunId,0)
    ORDER BY r.RunId DESC
) latest
CROSS APPLY (
    SELECT COUNT(k.CompletedAtUtc) AS FinishedChecks,COUNT(*) AS PlannedChecks
    FROM dbo.RunCheck k WHERE k.RunId=latest.RunId
) progress;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER FUNCTION dbo.CurrentCheckResults(@FinishedOnly bit)
RETURNS TABLE AS RETURN (
WITH placements AS (
    -- Execution and diagnostics follow registration. For publication the
    -- catalog is usable only while it describes the displayed assessment.
    SELECT c.SourceDatabaseName,s.RegisteredAssessmentId AS AssessmentId,c.CandidateId,CONVERT(nvarchar(max),t.TransformScriptId) AS TransformScriptId,
        t.[Transform],c.CheckName,c.CheckHint,1 AS Registered,
        CASE WHEN s.PublishedAssessmentId=s.RegisteredAssessmentId THEN s.PublishedRunId END AS PublishedRunId
    FROM dbo.CheckCatalog c
    JOIN dbo.AssessmentPublication s ON s.SourceDatabaseName=c.SourceDatabaseName
    LEFT JOIN dbo.CheckTransform t ON t.SourceDatabaseName=c.SourceDatabaseName AND t.CandidateId=c.CandidateId
    WHERE @FinishedOnly=0 OR s.PublishedAssessmentId IS NULL OR s.PublishedAssessmentId=s.RegisteredAssessmentId
    UNION ALL
    -- Candidate and transform numbers can both be reassigned on import.
    SELECT s.SourceDatabaseName,s.AssessmentId,c.CandidateId,c.TransformScriptId,c.[Transform],c.CheckName,NULL,0,s.PublishedRunId
    FROM dbo.AssessmentPublication s JOIN dbo.CandidateCoverage c ON c.AssessmentId=s.AssessmentId
    WHERE @FinishedOnly=1 AND s.PublishedAssessmentId<>s.RegisteredAssessmentId
      AND c.GenerationOutcome IN (N''Generated measurement'',N''Generated pattern review'')
), eligible AS (
    SELECT r.SourceDatabaseName,r.AssessmentId,r.CandidateId COLLATE Latin1_General_100_BIN2 AS CandidateId,
        r.RunId,r.Outcome,r.CheckNo,l.TransformScriptId COLLATE Latin1_General_100_BIN2 AS TransformScriptId,
        l.TransformName COLLATE Latin1_General_100_BIN2 AS TransformName
    FROM dbo.RunLog l JOIN dbo.CheckReview r ON r.RunId=l.RunId
    WHERE @FinishedOnly=0 OR (l.SupersededAtFinish=0 AND l.CompletedAtUtc IS NOT NULL AND l.Status IN (N''Completed'',N''CompletedWithErrors''))
), attempts AS (
    SELECT c.*,a.RunId,a.Outcome,a.CheckNo,a.TransformScriptId AS AttemptTransformId,
        CASE WHEN paused.RunId IS NOT NULL AND a.RunId IS NULL THEN 1 ELSE 0 END AS Skipped
    FROM placements c
    -- Reinstalling a pack can reuse an assessment. Ignore its attempts before
    -- the timeout that paused this check, but keep subsequent manual retries.
    LEFT JOIN dbo.RunCheckSkip paused ON paused.RunId=c.PublishedRunId AND paused.CandidateId=c.CandidateId
    LEFT JOIN eligible a ON a.SourceDatabaseName=c.SourceDatabaseName AND a.CandidateId=c.CandidateId
        AND (a.AssessmentId=c.AssessmentId OR (a.AssessmentId IS NULL AND c.AssessmentId IS NULL))
        AND (a.TransformScriptId=c.TransformScriptId OR (a.TransformScriptId IS NULL AND a.TransformName IS NULL))
        AND (paused.TimeoutRunId IS NULL OR a.RunId>=paused.TimeoutRunId)
), results AS (
    SELECT a.*,ROW_NUMBER() OVER (
            PARTITION BY SourceDatabaseName,AssessmentId,CandidateId,TransformScriptId
            ORDER BY RunId DESC) AS AttemptRank,
        -- A timeout ends the previous result. A failed manual retry must
        -- not revive an alarm or finding from before the timeout.
        FIRST_VALUE(CASE WHEN valid.Result=1 THEN RunId END) OVER (
            PARTITION BY SourceDatabaseName,AssessmentId,CandidateId,TransformScriptId
            ORDER BY CASE WHEN valid.Result=1 OR Outcome=N''Timed out'' THEN 1 ELSE 0 END DESC,RunId DESC) AS ResultRunId
    FROM attempts a
    CROSS APPLY (VALUES (CASE WHEN Outcome IN (N''No suspect rows'',N''Suspect rows found'',N''Transform pattern identified'',N''Table changed'',N''No rows to check'',N''Baseline recorded'',N''Within limits'',N''Unchanged'')
                              THEN 1 ELSE 0 END)) valid(Result)
)
SELECT a.SourceDatabaseName,a.TransformScriptId,
       CASE WHEN b.CandidateId IS NULL THEN COALESCE(a.[Transform],r.Transforms COLLATE Latin1_General_100_BIN2) END AS [Transform],
       COALESCE(r.FindingTitle,CASE WHEN b.CandidateId IS NULL THEN CASE kind.Kind
            WHEN N''JoinOrphan'' THEN N''Missing referenced rows''
            WHEN N''JoinMultiplicityExplosion'' THEN N''Join may repeat rows''
            WHEN N''OuterJoinNullExpansion'' THEN N''Missing matches in outer joins'' END END,
            r.CheckName,a.CheckName,latest.CheckName,a.CandidateId COLLATE DATABASE_DEFAULT) AS [Check],a.CandidateId,
       COALESCE(r.Outcome,CASE WHEN a.Skipped=1 OR a.Outcome=N''Timed out'' THEN N''Timed out''
                               WHEN a.RunId IS NULL THEN N''Not run'' ELSE N''Unknown'' END) AS Outcome,
       COALESCE(review.Disposition,r.ReviewDisposition,N''Not applicable'') AS ReviewDisposition,
       a.AssessmentId,r.RunId,
       COALESCE(CASE WHEN review.RunId IS NOT NULL THEN CONCAT_WS(N'' '', CONCAT(review.Disposition,N''.''), review.Reason) END,
           r.[Why look],CASE WHEN a.Skipped=1 THEN N''Skipped after a previous timeout.''
                                 WHEN a.Outcome=N''Timed out'' THEN latest.ErrorMessage
                                 WHEN a.RunId IS NOT NULL THEN N''No valid result has been saved.''
                                 ELSE CONCAT_WS(N'' '',N''Not yet checked.'',a.CheckHint) END) AS [Why look],r.CheckedAtUtc,
       COALESCE(commands.ResultSql,commands.AttemptSql,
                CASE WHEN a.Registered=1 THEN CONCAT(N''EXEC [MetaDQ].dbo.[Check] @SourceDatabaseName = N'',QUOTENAME(a.SourceDatabaseName,CHAR(39)),
                    N'', @Transform = N''+placement.QuotedId,
                    N'', @CandidateId = N'',CHAR(39),REPLACE(a.CandidateId COLLATE DATABASE_DEFAULT,CHAR(39),CHAR(39)+CHAR(39)),CHAR(39),
                    N'';'') END) AS [Next step],
       a.Outcome AS LatestAttemptOutcome,a.RunId AS LatestAttemptRunId,
       commands.AttemptSql AS LatestAttemptSql,r.[Saved observation] AS Evidence,
       CONVERT(nvarchar(66),NULL) AS PlacementNote,
       CASE WHEN review.RunId IS NULL THEN r.ReviewReason ELSE review.Reason END AS ReviewReason,
       CASE WHEN a.Skipped=1 OR paused.RunId IS NOT NULL OR a.Outcome=N''Timed out'' THEN 1 ELSE 0 END AS IsTimedOut,
       NULLIF(CONCAT_WS(N'' '',
           CASE WHEN a.RunId<>r.RunId THEN CONCAT(N''Latest attempt: '',a.Outcome,N'' (run '',a.RunId,
                N''). Showing the saved result from run '',r.RunId,N''.'') END,
           CASE WHEN paused.RunId IS NOT NULL THEN N''Automatic runs skip this check after a timeout. Open Check SQL and use Run again to retry.'' END
       ),N'''') AS AttemptNote,
       b.ObjectName AS RuleObject, b.Expectation, r.Thresholds,
       CASE WHEN COALESCE(review.Disposition,r.ReviewDisposition)=N''Awaiting review''
            THEN r.AlarmLevel END AS AlarmLevel
FROM results a
OUTER APPLY (SELECT TOP (1) p.Kind FROM dbo.AssessmentCandidate p
    WHERE p.AssessmentId=a.AssessmentId AND p.CandidateId=a.CandidateId) kind
LEFT JOIN dbo.AssessmentRule b ON b.AssessmentId=a.AssessmentId AND b.CandidateId=a.CandidateId
LEFT JOIN dbo.ReviewDetails r ON r.RunId=a.ResultRunId AND r.CandidateId COLLATE Latin1_General_100_BIN2=a.CandidateId
LEFT JOIN dbo.RunCheck latest ON latest.RunId=a.RunId AND latest.CandidateId COLLATE Latin1_General_100_BIN2=a.CandidateId
-- Scheduling follows the unchanged definition. Never use a previous assessment as placement evidence.
LEFT JOIN dbo.TimedOutChecks paused ON a.Registered=1 AND paused.SourceDatabaseName=a.SourceDatabaseName
    AND paused.CandidateId COLLATE Latin1_General_100_BIN2=a.CandidateId
    AND (@FinishedOnly=0 OR a.ResultRunId IS NULL)
OUTER APPLY (
    SELECT d.* FROM dbo.ApplicableFindingReview(r.RunId, a.CandidateId, a.TransformScriptId, a.[Transform]) d
    WHERE r.Outcome IN (N''Suspect rows found'', N''Transform pattern identified'',N''Table changed'')
) review
CROSS APPLY (VALUES (
    CHAR(39)+REPLACE(a.TransformScriptId COLLATE DATABASE_DEFAULT,CHAR(39),CHAR(39)+CHAR(39))+CHAR(39)
)) placement(QuotedId)
CROSS APPLY (VALUES (
    CASE WHEN r.CheckNo IS NOT NULL THEN CONCAT(N''EXEC [MetaDQ].dbo.[Check] @CheckNo = '',r.CheckNo,N'', @RunId = '',r.RunId,
        CASE WHEN r.TransformName IS NULL THEN N'', @TransformScriptId = N''+placement.QuotedId END,N'';'') END,
    CASE WHEN a.CheckNo IS NOT NULL THEN CONCAT(N''EXEC [MetaDQ].dbo.[Check] @CheckNo = '',a.CheckNo,N'', @RunId = '',a.RunId,
        CASE WHEN a.AttemptTransformId IS NULL THEN N'', @TransformScriptId = N''+placement.QuotedId END,N'';'') END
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

-- Whole-source statistics for the same assessment as the displayed findings.
EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.MonitoringScope AS
SELECT s.SourceDatabaseName,s.AssessmentId,recent.RunId,s.PublicationStatus,
    CASE WHEN a.BindingAnalysisId IS NULL THEN 0 ELSE 1 END AS HasAssessment
FROM dbo.AssessmentPublication s LEFT JOIN dbo.Assessment a ON a.AssessmentId=s.AssessmentId
OUTER APPLY (
    SELECT TOP (1) r.RunId FROM dbo.RunLog r
    WHERE r.SourceDatabaseName=s.SourceDatabaseName
      AND (r.AssessmentId=s.AssessmentId OR (r.AssessmentId IS NULL AND s.AssessmentId IS NULL))
      AND r.TransformScriptId IS NULL AND r.TransformName IS NULL AND r.RequestedCandidateId IS NULL
      AND r.SupersededAtFinish=0 AND r.CompletedAtUtc IS NOT NULL AND r.Status IN (''Completed'',''CompletedWithErrors'')
    ORDER BY r.RunId DESC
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
-- Keep one row per execution. Count the findings represented by that row separately.
SELECT c.RunId, c.Outcome,
    CASE WHEN reviews.Dismissed>0 AND reviews.AwaitingReview>0 THEN N''Mixed''
         WHEN reviews.Dismissed>0 THEN N''Dismissed by reviewer''
         ELSE c.ReviewDisposition END AS ReviewDisposition,
    c.FindingTitle, reviews.AwaitingReview, reviews.Dismissed
FROM dbo.CheckReview c
CROSS APPLY (
    SELECT COUNT_BIG(CASE WHEN decision.Disposition=N''Awaiting review'' THEN 1 END) AS AwaitingReview,
           COUNT_BIG(CASE WHEN decision.Disposition=N''Dismissed by reviewer'' THEN 1 END) AS Dismissed
    FROM dbo.RunFindingReviews(c.RunId,c.CandidateId) f
    CROSS APPLY (VALUES (COALESCE(f.Disposition,c.ReviewDisposition))) decision(Disposition)
    WHERE c.Outcome IN (N''Suspect rows found'',N''Table changed'')
) reviews
WHERE c.Outcome=''Timed out'' OR c.OutputMode=''RuntimeCheck'' OR
    (c.OutputMode IS NULL AND EXISTS (
        SELECT 1 FROM dbo.AssessmentCandidate a WHERE a.AssessmentId=c.AssessmentId
          AND a.CandidateId=c.CandidateId COLLATE Latin1_General_100_BIN2 AND a.GenerationOutcome=''Generated measurement''
    ));
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.MonitoringRun AS
SELECT r.RunId, r.SourceDatabaseName, r.CompletedAtUtc, r.Status,
    m.Executed, m.ClearResults, m.Suspect, m.Errors, m.Unavailable, m.AwaitingReview, m.Dismissed, m.TimedOut
FROM dbo.RunLog r
CROSS APPLY (
    SELECT COUNT_BIG(CASE WHEN c.Outcome IN (''No suspect rows'',''Baseline recorded'',''Within limits'',''Unchanged'',''Table changed'',''Suspect rows found'',''Execution error'',''Measurement unavailable'',''Timed out'') THEN 1 END) AS Executed,
        COUNT_BIG(CASE WHEN c.Outcome IN (''No suspect rows'',''Baseline recorded'',''Within limits'',''Unchanged'') THEN 1 END) AS ClearResults,
        COALESCE(SUM(c.AwaitingReview+c.Dismissed),0) AS Suspect,
        COUNT_BIG(CASE WHEN c.Outcome=''Execution error'' THEN 1 END) AS Errors,
        COUNT_BIG(CASE WHEN c.Outcome=''Timed out'' THEN 1 END) AS TimedOut,
        COUNT_BIG(CASE WHEN c.Outcome=''Measurement unavailable'' THEN 1 END) AS Unavailable,
        COALESCE(SUM(c.AwaitingReview),0) AS AwaitingReview, COALESCE(SUM(c.Dismissed),0) AS Dismissed
    FROM dbo.MonitoringMeasurement c WHERE c.RunId=r.RunId
) m
WHERE r.TransformScriptId IS NULL AND r.TransformName IS NULL AND r.RequestedCandidateId IS NULL
    AND r.CompletedAtUtc IS NOT NULL AND r.Status IN (''Completed'',''CompletedWithErrors'',''Failed'');
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.CurrentCheckFindings AS
SELECT * FROM dbo.CurrentCheckResults(1)
WHERE Outcome IN (N''Suspect rows found'',N''Transform pattern identified'',N''Table changed'');
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.MonitoringOverview AS
-- Execution totals describe the latest whole run. Findings include successful
-- manual checks and retained results from earlier attempts in this assessment.
SELECT MAX(a.RegisteredAtUtc) AS LatestAssessmentUtc, MAX(r.CompletedAtUtc) AS LatestMeasurementUtc,
    COUNT_BIG(*) AS Sources, COUNT_BIG(a.Assessed) AS AssessedSources, COUNT_BIG(r.RunId) AS MeasuredSources,
    SUM(a.Assessed) AS Assessed, 100.0*SUM(a.Validated)/NULLIF(SUM(a.Assessed),0) AS ValidatedPercent,
    SUM(a.Affected) AS Affected, SUM(a.Violations) AS Violations,
    SUM(a.BindingLimits) AS BindingLimits, SUM(a.ValidationLimits) AS ValidationLimits,
    SUM(a.JoinLimits) AS JoinLimits,
    SUM(a.Generated) AS Generated, SUM(a.CannotGenerate) AS CannotGenerate,
    SUM(r.Executed) AS Executed, SUM(r.ClearResults) AS ClearResults, SUM(f.Suspect) AS Suspect,
    SUM(r.Errors) AS Errors, SUM(r.Unavailable) AS Unavailable, SUM(r.TimedOut) AS TimedOut,
    SUM(f.AwaitingReview) AS AwaitingReview, SUM(f.Dismissed) AS Dismissed,
    COUNT_BIG(CASE WHEN s.PublicationStatus=''Failed'' THEN 1 END) AS FailedRuns,
    SUM(a.Validated) AS Validated
FROM dbo.MonitoringScope s
LEFT JOIN dbo.MonitoringAssessment a ON a.AssessmentId=s.AssessmentId
LEFT JOIN dbo.MonitoringRun r ON r.RunId=s.RunId
CROSS APPLY (
    SELECT COUNT_BIG(*) AS Suspect,
           COUNT_BIG(CASE WHEN c.ReviewDisposition=N''Awaiting review'' THEN 1 END) AS AwaitingReview,
           COUNT_BIG(CASE WHEN c.ReviewDisposition=N''Dismissed by reviewer'' THEN 1 END) AS Dismissed
    FROM dbo.CurrentCheckFindings c
    WHERE c.SourceDatabaseName=s.SourceDatabaseName AND c.Outcome IN (N''Suspect rows found'',N''Table changed'')
) f;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.SourceFindingDistribution AS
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
-- CurrentCheckFindings already has one row for each independently reviewable finding.
SELECT c.SourceDatabaseName,bucket.Disposition,bucket.Category,COUNT_BIG(*),NULL
FROM dbo.CurrentCheckFindings c
CROSS APPLY (VALUES (
    CASE WHEN c.ReviewDisposition=N''Dismissed by reviewer'' THEN N''Marked no issue'' ELSE c.ReviewDisposition END,
    CASE WHEN c.RuleObject IS NOT NULL THEN N''Business rules'' ELSE c.[Check] END
)) bucket(Disposition, Category)
GROUP BY c.SourceDatabaseName,bucket.Disposition,bucket.Category;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.MonitoringDistribution AS
SELECT Population,Category,SUM(Findings) AS Findings,FindingClass FROM dbo.SourceFindingDistribution
GROUP BY Population,Category,FindingClass
UNION ALL
SELECT ''Suspect'', c.[Check], COUNT_BIG(*), NULL
FROM dbo.CurrentCheckFindings c
WHERE c.Outcome IN (''Suspect rows found'',''Table changed'')
GROUP BY c.[Check]
UNION ALL
-- Count a candidate once, irrespective of how many transformations use it.
SELECT gap.Population, gap.Category, COUNT_BIG(*), NULL
FROM dbo.MonitoringScope s JOIN dbo.AssessmentCandidate c ON c.AssessmentId=s.AssessmentId
CROSS APPLY (VALUES (
    CASE c.GenerationOutcome WHEN ''Cannot generate'' THEN ''Unsupported''
         WHEN ''No SQL produced'' THEN ''Missing definition'' ELSE ''Excluded'' END,
    CASE WHEN c.GenerationOutcome=''Outside generation scope'' THEN c.GenerationOutcome
         WHEN NULLIF(c.Reason, N'''') IS NOT NULL THEN c.Reason
         ELSE N''No reason recorded.'' END
)) gap(Population, Category)
WHERE c.GenerationOutcome IN (''Cannot generate'', ''No SQL produced'', ''Outside generation scope'')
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
        c.Outcome, c.ReviewDisposition AS [Review decision], c.[Next step] AS [Check SQL],
        c.Evidence, c.TransformScriptId, c.CandidateId AS FindingId,
        c.AssessmentId, c.RunId, c.PlacementNote, c.ReviewReason, c.AttemptNote, c.IsTimedOut,
        c.RuleObject,c.Expectation,c.Thresholds,c.AlarmLevel,c.LatestAttemptOutcome
    FROM dbo.CurrentCheckFindings c
    UNION ALL
    SELECT f.[Transform], f.SourceDatabaseName, f.Category, f.FindingClass, NULL, NULL,
        f.Explanation, f.TransformScriptId, f.ObservationId COLLATE Latin1_General_100_BIN2,
        f.AssessmentId,NULL,NULL,NULL,NULL,0,NULL,NULL,NULL,NULL,NULL
    FROM dbo.ConformanceFindings f JOIN dbo.AssessmentPublication s
        ON s.SourceDatabaseName=f.SourceDatabaseName AND s.AssessmentId=f.AssessmentId
    WHERE f.FindingClass=N''Target contract violation'';
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.DashboardWorklist AS
SELECT f.*,CONVERT(nvarchar(max),NULL) AS CheckDescription
FROM dbo.CurrentFindings f
UNION ALL
SELECT c.[Transform],c.SourceDatabaseName,c.[Check],
    CASE WHEN c.Outcome=N''Unknown'' THEN c.LatestAttemptOutcome ELSE c.Outcome END,NULL,c.[Next step],c.Evidence,
    c.TransformScriptId,c.CandidateId,c.AssessmentId,c.RunId,NULL,NULL,c.AttemptNote,c.IsTimedOut,
    c.RuleObject,c.Expectation,c.Thresholds,c.AlarmLevel,c.LatestAttemptOutcome,c.[Why look]
FROM dbo.CurrentCheckResults(1) c
WHERE c.Outcome IN (N''Not run'',N''Timed out'') OR
    (c.Outcome IN (N''Unknown'',N''No suspect rows'',N''No rows to check'',N''Baseline recorded'',N''Within limits'',N''Unchanged'')
     AND (c.RuleObject IS NOT NULL OR c.IsTimedOut=1 OR c.LatestAttemptOutcome IN
         (N''Execution error'',N''Run interrupted'',N''Measurement unavailable'')));
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.MonitoringFindingLocations AS
SELECT f.[Source], f.[Transform], display.Label AS Finding,
       CASE WHEN f.RuleObject IS NOT NULL THEN CONCAT_WS(N'' '',f.Expectation,f.Thresholds)
            ELSE COALESCE(h.Meaning,f.CheckDescription) END AS Meaning,
       f.Evidence, f.AttemptNote, f.PlacementNote,
       CASE WHEN f.[Review decision] IS NULL AND f.IsTimedOut=1 THEN N''Timed out''
            WHEN f.Outcome=N''Not run'' THEN f.Outcome
            WHEN f.[Review decision] IS NULL AND f.LatestAttemptOutcome IN (N''Execution error'',N''Run interrupted'',N''Measurement unavailable'')
                THEN f.LatestAttemptOutcome
            WHEN f.RuleObject IS NOT NULL AND f.[Review decision] IS NULL THEN f.Outcome
            WHEN f.[Review decision]=N''Dismissed by reviewer'' THEN N''Marked no issue''
            ELSE COALESCE(f.[Review decision], N''Contract violation'') END AS ReviewStatus, f.ReviewReason,
       f.[Check SQL], f.Outcome, f.[Review decision] AS ReviewDecision, f.IsTimedOut,f.RuleObject,f.AlarmLevel,f.LatestAttemptOutcome
FROM dbo.DashboardWorklist f
CROSS APPLY (VALUES (CASE WHEN f.RuleObject IS NULL AND f.Finding=N''Missing referenced rows'' THEN N''Missing references'' ELSE f.Finding END)) display(Label)
LEFT JOIN dbo.FindingTypeHelp h ON h.Label=display.Label;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER FUNCTION dbo.DashboardSummary(@SourceDatabaseName sysname)
RETURNS TABLE AS RETURN (
WITH checks AS (
    SELECT SourceDatabaseName,AssessmentId,CandidateId,
        MAX(CASE WHEN RunId IS NULL THEN 1 ELSE 0 END) AS UnknownResult,
        MAX(CASE WHEN RunId IS NOT NULL THEN 1 ELSE 0 END) AS KnownResult,
        MAX(CASE WHEN LatestAttemptOutcome IN (N''Execution error'',N''Run interrupted'') THEN 1 ELSE 0 END) AS ExecutionError,
        MAX(CASE WHEN LatestAttemptOutcome=N''Measurement unavailable'' THEN 1 ELSE 0 END) AS Unavailable,
        MAX(IsTimedOut) AS TimedOut,MAX(AlarmLevel) AS AlarmLevel
    FROM dbo.CurrentCheckResults(1)
    GROUP BY SourceDatabaseName,AssessmentId,CandidateId
), coverage AS (
    SELECT c.SourceDatabaseName,SUM(CONVERT(bigint,UnknownResult)) AS UnknownCount,MAX(KnownResult) AS HasValidResult,
        COUNT_BIG(*) AS CheckCount,
        SUM(CONVERT(bigint,KnownResult)) AS MeasuredCount,
        SUM(CONVERT(bigint,ExecutionError)) AS ErrorCount,SUM(CONVERT(bigint,Unavailable)) AS UnavailableCount,
        SUM(CONVERT(bigint,TimedOut)) AS TimeoutCount,
        COUNT_BIG(CASE WHEN AlarmLevel=N''Critical'' THEN 1 END) AS CriticalCount,
        COUNT_BIG(CASE WHEN AlarmLevel=N''Warning'' THEN 1 END) AS WarningCount
    FROM checks c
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
           COALESCE(MAX(q.TimeoutCount),0) AS TimeoutCount,
           COALESCE(MAX(q.CriticalCount),0) AS CriticalCount,COALESCE(MAX(q.WarningCount),0) AS WarningCount,
           COALESCE(MAX(q.CheckCount),0) AS CheckCount,COALESCE(MAX(q.MeasuredCount),0) AS MeasuredCount,
           MAX(assessment.AssessedTransforms) AS AssessedTransforms
    FROM dbo.MonitoringScope s LEFT JOIN dbo.SourceFindingDistribution f ON f.SourceDatabaseName=s.SourceDatabaseName
    LEFT JOIN dbo.AssessmentHistory assessment ON assessment.AssessmentId=s.AssessmentId
    LEFT JOIN coverage q ON q.SourceDatabaseName=s.SourceDatabaseName
    LEFT JOIN dbo.RunLog emptyRun ON emptyRun.RunId=s.RunId AND emptyRun.Status=N''Completed'' AND emptyRun.SkippedChecks=0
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
           SUM(CASE WHEN Population=''Sources'' THEN TimeoutCount END) OVER () AS TimedOutChecks,
           SUM(CASE WHEN Population=''Sources'' THEN CriticalCount END) OVER () AS CriticalAlarms,
           SUM(CASE WHEN Population=''Sources'' THEN WarningCount END) OVER () AS WarningAlarms,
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
       c.TotalOpenFindings,c.OpenFindingCount,COALESCE(c.TimedOutChecks,0) AS TimedOutChecks,c.TimeoutCount,
       COALESCE(c.CriticalAlarms,0) AS CriticalAlarms,COALESCE(c.WarningAlarms,0) AS WarningAlarms,
       c.CriticalCount,c.WarningCount,p.PublicationStatus,p.FinishedChecks,p.PlannedChecks,p.HasPublishedResults
FROM (VALUES(1)) emptyScope(n) LEFT JOIN counts c ON 1=1
LEFT JOIN dbo.AssessmentPublication p ON p.SourceDatabaseName=c.SourceDatabaseName AND c.Population=N''Sources''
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
    WHERE @SourceDatabaseName IS NULL OR s.SourceDatabaseName=@SourceDatabaseName;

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
        c.AwaitingReview AS [Awaiting review], c.Dismissed AS [Marked no issue],
        c.Errors AS [Checks with execution errors], c.Timeouts AS [Timed out checks]
    FROM #sources s CROSS APPLY (
        SELECT COUNT_BIG(*) Assessed,
            SUM(ContractViolations) Violations,COUNT_BIG(CASE WHEN ContractViolations>0 THEN 1 END) WithViolations,
            SUM(Limitations) Limitations,COUNT_BIG(CASE WHEN Limitations>0 THEN 1 END) Limited
        FROM #transforms WHERE AssessmentId=s.AssessmentId
    ) t CROSS APPLY (
        SELECT COUNT(DISTINCT CandidateId) Checks,COUNT_BIG(TransformScriptId) Placements,
            COUNT_BIG(CASE WHEN ReviewDisposition=N''Awaiting review'' THEN 1 END) AwaitingReview,
            COUNT_BIG(CASE WHEN ReviewDisposition=N''Dismissed by reviewer'' THEN 1 END) Dismissed,
            COUNT(DISTINCT CASE WHEN LatestAttemptOutcome IN (N''Execution error'',N''Run interrupted'') THEN CandidateId END) Errors,
            COUNT(DISTINCT CASE WHEN IsTimedOut=1 THEN CandidateId END) Timeouts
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
        LatestAttemptRunId AS [Latest attempt run],LatestAttemptSql AS [Latest attempt SQL],PlacementNote AS [Placement note],
        AttemptNote AS [Latest attempt note]
    FROM #checks ORDER BY CASE WHEN IsTimedOut=1 OR LatestAttemptOutcome IN (N''Execution error'',N''Run interrupted'') THEN 0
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
    @Help bit = 0,
    @Details bit = 0
AS
BEGIN
    SET NOCOUNT ON;
    IF @Help=1
    BEGIN
        SELECT [SQL],[What it does] FROM (VALUES
            (1,N''EXEC [MetaDQ].dbo.Dashboard;'',N''Copy Check SQL to open a result or run one pending check. A SQL error keeps the previous result. A timeout pauses the check and ends its active alarm.''),
            (2,N''EXEC [MetaDQ].dbo.Dashboard @Details=1;'',N''Include reviews, coverage and categories. For a transform, include its diagnostics.''),
            (2,N''EXEC [MetaDQ].dbo.Diagnostics @SourceDatabaseName=N''''Source'''';'',N''Show diagnostic summaries, transformations, observations and checks. @Transform filters by ID or name.''),
            (3,N''EXEC [MetaDQ].dbo.[Check] @SourceDatabaseName=N''''Source'''', @Transform=N''''Transform'''', @CandidateId=N''''Candidate'''';'',N''Use Show SQL for saved queries. Investigate requests evidence. Run again retries one check, including a timeout.''),
            (4,N''SELECT * FROM [MetaDQ].dbo.ConformanceFindings;'',N''Historical observations, including the diagnostic, site and expected and observed evidence.''),
            (5,N''SELECT * FROM [MetaDQ].dbo.CheckReview;'',N''Results and review history by run and check. Use Check SQL in the dashboard for individual check evidence.''),
            (6,N''SELECT * FROM [MetaDQ].dbo.RuleMeasurements;'',N''Business rule history and alarm thresholds.''),
            (7,N''SELECT * FROM [MetaDQ].dbo.TableChanges ORDER BY RunId DESC;'',N''Compare table counts and content with their saved references.'')
        ) h(n,[SQL],[What it does]) ORDER BY n;
        RETURN;
    END;
    -- Capture the individual findings and their totals from the same
    -- registrations, completed measurements and review decisions.
    SET XACT_ABORT ON;
    SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
    BEGIN TRANSACTION;
    SELECT f.*, 0 AS DisplayOrder
    INTO #worklist FROM dbo.CurrentFindings f
    WHERE (@SourceDatabaseName IS NULL OR [Source]=@SourceDatabaseName)
        AND (@Transform IS NULL OR TransformScriptId=@Transform OR ([Transform]=@Transform AND PlacementNote IS NULL));

    -- Add pending and clean checks from the same assessment as the findings.
    INSERT #worklist ([Source],[Transform],Finding,Outcome,[Check SQL],Evidence,TransformScriptId,
        FindingId,AssessmentId,RunId,AttemptNote,IsTimedOut,RuleObject,Expectation,Thresholds,AlarmLevel,LatestAttemptOutcome,DisplayOrder)
    SELECT c.SourceDatabaseName,c.[Transform],c.[Check],
        CASE WHEN c.Outcome=N''Unknown'' THEN COALESCE(c.LatestAttemptOutcome,c.Outcome) ELSE c.Outcome END,
        c.[Next step],
        CASE WHEN c.LatestAttemptRunId IS NOT NULL THEN COALESCE(c.Evidence,attempt.ErrorMessage,c.[Why look]) END,c.TransformScriptId,
        c.CandidateId,c.AssessmentId,COALESCE(c.RunId,c.LatestAttemptRunId),
        c.AttemptNote,c.IsTimedOut,c.RuleObject,c.Expectation,c.Thresholds,c.AlarmLevel,c.LatestAttemptOutcome,
        CASE WHEN c.IsTimedOut=1 THEN 1 WHEN c.Outcome=N''Not run'' THEN 2
             WHEN c.Outcome IN (N''No suspect rows'',N''No rows to check'',N''Baseline recorded'',N''Within limits'',N''Unchanged'') THEN 3 ELSE 1 END
    FROM dbo.CurrentCheckResults(1) c
    LEFT JOIN dbo.RunCheck attempt ON attempt.RunId=c.LatestAttemptRunId
        AND attempt.CandidateId COLLATE Latin1_General_100_BIN2=c.CandidateId
    WHERE (@SourceDatabaseName IS NULL OR c.SourceDatabaseName=@SourceDatabaseName)
        AND (@Transform IS NULL OR c.TransformScriptId=@Transform OR c.[Transform]=@Transform)
        AND c.Outcome NOT IN (N''Suspect rows found'',N''Transform pattern identified'',N''Table changed'');

    IF @Transform IS NULL
        SELECT * INTO #summary FROM dbo.DashboardSummary(@SourceDatabaseName);
    ELSE
        SELECT p.SourceDatabaseName AS [Source],p.PublicationStatus,p.FinishedChecks,p.PlannedChecks
        INTO #transformChecks FROM dbo.AssessmentPublication p
        WHERE p.SourceDatabaseName=@SourceDatabaseName OR (@SourceDatabaseName IS NULL AND EXISTS (
            SELECT 1 FROM #worklist w WHERE w.[Source]=p.SourceDatabaseName));
    COMMIT TRANSACTION;

    IF @Transform IS NULL
    BEGIN
        SELECT status.* INTO #status
        FROM (
            SELECT TOP (1) 0 AS sortOrder,
                CASE WHEN @SourceDatabaseName IS NULL THEN N''All sources'' ELSE N''Database'' END AS Scope,
                @SourceDatabaseName AS [Source],TotalChecks AS [Checks],MeasuredChecks AS [Checks with results],TotalOpenFindings AS [Open findings],
                TotalAssessedTransforms AS [Transformations assessed],SourcesWithoutTransformCount AS [Sources with unknown transform total],
                OpenChecks AS [Awaiting review],
                ContractFindings AS [Contract violations],BindingFindings AS [Binding diagnostics],
                OtherLimits AS [Other analysis limits],DismissedChecks AS [Marked no issue],
                ExecutionErrors AS [Checks with execution errors],
                UnavailableChecks AS [Checks with unavailable results],TimedOutChecks AS [Timed out checks],
                CriticalAlarms AS [Critical alarms],WarningAlarms AS [Warnings],
                NULL AS [Refresh],NULL AS [Finished],NULL AS [Planned]
            FROM #summary WHERE SourceCount<>1 AND (@SourceDatabaseName IS NULL OR SourceCount>0)
            UNION ALL
            SELECT 1,N''Database'',SourceDatabaseName,CheckCount,MeasuredCount,OpenFindingCount,AssessedTransforms,
                CONVERT(bigint,CASE WHEN AssessedTransforms IS NULL THEN 1 ELSE 0 END),
                OpenCount,ContractCount,BindingCount,
                OtherLimitCount,DismissedCount,ErrorCount,UnavailableCount,TimeoutCount,CriticalCount,WarningCount,
                PublicationStatus,FinishedChecks,PlannedChecks
            FROM #summary WHERE Population=N''Sources''
        ) status;

        IF @Details=0
            SELECT COALESCE([Source],Scope) AS [Source],[Checks],[Checks with results],[Open findings],
                [Awaiting review],[Marked no issue],[Contract violations],
                [Critical alarms],[Warnings],[Checks with execution errors] AS [Errors],[Timed out checks] AS [Timed out],
                [Checks with unavailable results] AS [Unavailable],[Binding diagnostics]+[Other analysis limits] AS [Coverage limits],
                [Transformations assessed] AS [Transforms],[Refresh],[Finished],[Planned]
            FROM #status ORDER BY sortOrder,[Source];
        ELSE
        BEGIN
            SELECT Scope,[Source],[Checks],[Checks with results],[Open findings],[Awaiting review],
                [Critical alarms],[Warnings],[Checks with execution errors],[Timed out checks],[Checks with unavailable results],
                [Marked no issue],[Transformations assessed],[Sources with unknown transform total],
                [Contract violations],[Binding diagnostics],[Other analysis limits],[Refresh],[Finished],[Planned]
            FROM #status ORDER BY sortOrder,[Source];

        SELECT SourceDatabaseName AS [Source],CASE Population WHEN N''Structural'' THEN N''Target contract violations''
                    WHEN N''Limitations'' THEN N''Coverage diagnostics'' WHEN N''Check findings'' THEN N''Findings by check'' ELSE Population END AS [Section],
            Label AS [Category], COALESCE(FindingCount,CoverageCount) AS [Count],
            CASE WHEN Population=N''Check findings'' THEN OpenCount END AS [Awaiting review],
            CASE WHEN Population=N''Check findings'' THEN DismissedCount END AS [Marked no issue]
        FROM #summary WHERE Population<>N''Sources''
        ORDER BY SourceDatabaseName, CASE Population WHEN N''Check findings'' THEN 1 WHEN N''Structural'' THEN 2 ELSE 3 END, [Count] DESC, Label;
        END;
    END
    ELSE
    BEGIN
        WITH scoped AS (
            SELECT [Source],0 AS Checks,0 AS Violations,0 AS AwaitingReview,0 AS Dismissed,0 AS Pending,
                   0 AS Timeouts,0 AS Errors,0 AS Measured,PublicationStatus,FinishedChecks,PlannedChecks FROM #transformChecks
            UNION ALL
            SELECT [Source],COUNT_BIG(DISTINCT CASE WHEN Outcome<>N''Target contract violation'' THEN FindingId END),
                COUNT_BIG(CASE WHEN Outcome=N''Target contract violation'' THEN 1 END),
                COUNT_BIG(CASE WHEN [Review decision]=N''Awaiting review'' THEN 1 END),
                COUNT_BIG(CASE WHEN [Review decision]=N''Dismissed by reviewer'' THEN 1 END),
                COUNT_BIG(CASE WHEN Outcome=N''Not run'' THEN 1 END),
                COUNT_BIG(DISTINCT CASE WHEN IsTimedOut=1 THEN FindingId END),
                COUNT_BIG(DISTINCT CASE WHEN LatestAttemptOutcome IN (N''Execution error'',N''Run interrupted'') THEN FindingId END),
                COUNT_BIG(DISTINCT CASE WHEN Outcome IN (N''No suspect rows'',N''Suspect rows found'',N''Transform pattern identified'')
                    THEN FindingId END),NULL,NULL,NULL
            FROM #worklist GROUP BY [Source],AssessmentId
        )
        SELECT @Transform AS [Transformation filter],[Source],
            COALESCE(MAX(Checks),0) AS [Checks],COALESCE(SUM(Measured),0) AS [Checks with results],
            COALESCE(SUM(Violations+AwaitingReview),0) AS [Open findings],
            COALESCE(SUM(AwaitingReview),0) AS [Awaiting review],COALESCE(SUM(Dismissed),0) AS [Marked no issue],
            COALESCE(SUM(Violations),0) AS [Contract violations],
            COALESCE(SUM(Violations+AwaitingReview+Dismissed),0) AS [Findings],COALESCE(SUM(Pending),0) AS [Not run],
            COALESCE(SUM(Errors),0) AS [Errors],COALESCE(SUM(Timeouts),0) AS [Timed out],
            MAX(PublicationStatus) AS [Refresh],MAX(FinishedChecks) AS [Finished],MAX(PlannedChecks) AS [Planned]
        FROM scoped
        GROUP BY GROUPING SETS (([Source]),())
        HAVING GROUPING([Source])=0 OR (@SourceDatabaseName IS NULL AND COUNT_BIG(*)=0)
        ORDER BY [Source];
    END;

    SELECT [Source],CASE WHEN IsTimedOut=1 THEN N''Timed out''
                WHEN LatestAttemptOutcome IN (N''Execution error'',N''Run interrupted'',N''Measurement unavailable'',N''Running'',N''Waiting to run'')
                THEN LatestAttemptOutcome WHEN RunId IS NOT NULL THEN CONCAT(N''Run '',RunId) END AS [Latest attempt],
        AlarmLevel AS [Alarm],COALESCE(RuleObject,[Transform] COLLATE DATABASE_DEFAULT) AS [Object],
        Finding AS [Check], Outcome,[Review decision], ReviewReason AS [Review reason], Evidence,[Check SQL],
        AttemptNote AS [Latest attempt note]
    FROM #worklist ORDER BY CASE WHEN IsTimedOut=1 OR LatestAttemptOutcome IN
        (N''Execution error'',N''Run interrupted'',N''Measurement unavailable'') THEN -1 ELSE DisplayOrder END,
        CASE AlarmLevel WHEN N''Critical'' THEN 0 WHEN N''Warning'' THEN 1 ELSE 2 END,
        [Transform], [Source], TransformScriptId, Finding, Outcome, FindingId, AssessmentId, RunId;

    IF @Transform IS NOT NULL AND @Details=1
        EXEC dbo.Diagnostics @SourceDatabaseName=@SourceDatabaseName, @Transform=@Transform;
END;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
-- Current membership is independent of the check assessment. A retired
-- table retains its history but no longer participates in current rankings.
CREATE OR ALTER VIEW dbo.MonitoredTables AS
SELECT m.SourceDatabaseName,m.TableId,m.SchemaName,m.TableName,
       QUOTENAME(m.SchemaName)+N''.''+QUOTENAME(m.TableName) AS QualifiedName
FROM dbo.MonitoredTable m JOIN dbo.CheckSource s ON s.SourceDatabaseName=m.SourceDatabaseName
WHERE m.Active=1;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.TableCountHistory AS
SELECT m.SourceDatabaseName,m.TableId,m.SchemaName,m.TableName,
       c.RunId,r.StartedAtUtc AS ObservedAtUtc,c.EstimatedRows
FROM dbo.TableRowCount c JOIN dbo.MonitoredTable m ON m.TableId=c.TableId
JOIN dbo.RunLog r ON r.RunId=c.RunId AND r.SourceDatabaseName=m.SourceDatabaseName
WHERE r.CompletedAtUtc IS NOT NULL;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
-- Dashboard rankings use the last completed observation of each UTC day in the window.
-- A missing day or NULL count breaks the comparison. Zero is a real observation.
CREATE OR ALTER FUNCTION dbo.TableCountRanking(
    @Source sysname,@FromUtc datetime2(3),@ToUtc datetime2(3),
    @RankBy nvarchar(32),@Limit int,@TableId bigint)
RETURNS TABLE AS RETURN (
WITH observations AS (
    SELECT h.TableId,h.RunId,h.ObservedAtUtc,h.EstimatedRows,
        CASE WHEN @RankBy IN (N''Rows'',N''Drops'',N''Increases'',N''Swings'') THEN
            ROW_NUMBER() OVER (PARTITION BY h.TableId,CONVERT(date,h.ObservedAtUtc)
                ORDER BY h.ObservedAtUtc DESC,h.RunId DESC) END AS DailyRank
    FROM dbo.TableCountHistory h
    WHERE (@Source IS NULL OR h.SourceDatabaseName=@Source) AND h.ObservedAtUtc BETWEEN @FromUtc AND @ToUtc
        AND (@TableId IS NULL OR h.TableId=@TableId)
        -- Seven daily changes need the final count from each of eight UTC dates.
        AND (@RankBy IS NULL OR @RankBy<>N''Swings'' OR h.ObservedAtUtc>=DATEADD(day,-7,CONVERT(date,@ToUtc)))
), samples AS (
    SELECT TableId,RunId,ObservedAtUtc,EstimatedRows,
        CASE WHEN DailyRank IS NOT NULL AND DATEDIFF(day,
                  LEAD(ObservedAtUtc) OVER (PARTITION BY TableId ORDER BY ObservedAtUtc DESC,RunId DESC),ObservedAtUtc)<>1
             THEN NULL ELSE LEAD(EstimatedRows) OVER (PARTITION BY TableId ORDER BY ObservedAtUtc DESC,RunId DESC) END AS PreviousRows,
        FIRST_VALUE(RunId) OVER (PARTITION BY TableId ORDER BY ObservedAtUtc DESC,RunId DESC) AS LastRun
    FROM observations
    WHERE DailyRank=1 OR DailyRank IS NULL
), changes AS (
    SELECT *,EstimatedRows-PreviousRows AS Delta,
        -- Center the counts before STDEV to preserve small changes in very large tables.
        EstimatedRows-MIN(EstimatedRows) OVER (PARTITION BY TableId) AS RelativeRows
    FROM samples
), stats AS (
    SELECT TableId,COUNT(EstimatedRows) AS Samples,COUNT(*)-COUNT(EstimatedRows) AS Gaps,
        MAX(ObservedAtUtc) AS ObservedAtUtc,
        MAX(CASE WHEN RunId=LastRun THEN EstimatedRows END) AS EstimatedRows,
        MAX(CASE WHEN RunId=LastRun THEN Delta END) AS RowDelta,
        MAX(CASE WHEN RunId=LastRun THEN PreviousRows END) AS PreviousRows,
        STDEV(RelativeRows) AS CountDeviation,STDEV(Delta) AS ChangeDeviation,
        -- Compare the last change with earlier adjacent changes for this table.
        -- STDEV is NULL until there are two prior deltas. Gaps never count as zero.
        AVG(CASE WHEN RunId<>LastRun THEN CONVERT(float,Delta) END) AS PriorMean,
        STDEV(CASE WHEN RunId<>LastRun THEN Delta END) AS PriorSpread
    FROM changes GROUP BY TableId
), metrics AS (
    SELECT s.*,m.QualifiedName,
        CONVERT(decimal(28,6),CONVERT(decimal(28,6),s.RowDelta)*100/NULLIF(s.PreviousRows,0)) AS ChangePercent
    FROM dbo.MonitoredTables m JOIN stats s ON s.TableId=m.TableId
    WHERE @Source IS NULL OR m.SourceDatabaseName=@Source
), ranked AS (
    SELECT TableId,Samples,Gaps,ObservedAtUtc,EstimatedRows,RowDelta,PreviousRows,
        CountDeviation,ChangeDeviation,QualifiedName,ChangePercent,ROW_NUMBER() OVER (ORDER BY
        -- Prioritize departures from normal movement. Fill the remaining places
        -- by size, including tables with only two observations.
        CASE WHEN @RankBy=N''Drops'' AND RowDelta<PriorMean-3*PriorSpread THEN PriorMean-RowDelta
             WHEN @RankBy=N''Increases'' AND RowDelta>PriorMean+3*PriorSpread THEN RowDelta-PriorMean END DESC,
        CASE WHEN @RankBy=N''Gaps'' THEN Gaps END DESC,
        CASE WHEN @RankBy=N''Rows'' THEN EstimatedRows
             WHEN @RankBy IN (N''Growth'',N''Increases'') THEN RowDelta
             WHEN @RankBy IN (N''Decline'',N''Drops'') THEN -RowDelta END DESC,
        CASE WHEN @RankBy=N''Percent'' THEN ABS(ChangePercent) END DESC,
        CASE WHEN @RankBy=N''StdDev'' THEN CountDeviation
             WHEN @RankBy IN (N''Volatility'',N''Swings'') THEN ChangeDeviation END DESC,
        QualifiedName,TableId) AS Position
    FROM metrics
    WHERE @TableId IS NOT NULL OR (@RankBy=N''Gaps'' AND Gaps>0) OR (EstimatedRows IS NOT NULL AND (
        @RankBy=N''Rows'' OR (@RankBy IN (N''Growth'',N''Increases'') AND RowDelta>0)
        OR (@RankBy IN (N''Decline'',N''Drops'') AND RowDelta<0)
        OR (@RankBy=N''Swings'' AND ChangeDeviation>0)
        OR (@RankBy=N''Percent'' AND ChangePercent IS NOT NULL)
        OR (@RankBy=N''StdDev'' AND CountDeviation IS NOT NULL)
        OR (@RankBy=N''Volatility'' AND ChangeDeviation IS NOT NULL)))
)
SELECT * FROM ranked WHERE Position<=@Limit
);
';
GO
