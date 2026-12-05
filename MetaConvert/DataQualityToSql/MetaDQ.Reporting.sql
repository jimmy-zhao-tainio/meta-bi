EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER FUNCTION dbo.CurrentCheckResults(@FinishedOnly bit)
RETURNS TABLE AS RETURN (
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
      AND (@FinishedOnly=0 OR (r.CompletedAtUtc IS NOT NULL AND r.Status IN (''Completed'',''CompletedWithErrors'',''Failed'')))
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
        AND l.CompletedAtUtc IS NOT NULL AND l.Status IN (N''Completed'',N''CompletedWithErrors'',N''Failed''))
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
    TransformScriptId, TransformName, ErrorMessage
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
      AND r.TransformScriptId IS NULL AND r.TransformName IS NULL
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
WHERE r.TransformScriptId IS NULL AND r.TransformName IS NULL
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
    GROUP BY c.SourceDatabaseName,c.CandidateId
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
        c.[Why look] AS Evidence, c.TransformScriptId, c.CandidateId AS FindingId
    FROM dbo.CurrentCheckFindings c
    UNION ALL
    SELECT f.[Transform], f.SourceDatabaseName, f.Category, f.FindingClass, NULL, NULL,
        f.Explanation, f.TransformScriptId, f.ObservationId COLLATE Latin1_General_100_BIN2
    FROM dbo.ConformanceFindings f JOIN dbo.CheckSource s
        ON s.SourceDatabaseName=f.SourceDatabaseName AND s.AssessmentId=f.AssessmentId;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.MonitoringFindingLocations AS
SELECT f.[Source], f.[Transform], display.Label AS Finding, COALESCE(h.Meaning,f.Evidence) AS Meaning
FROM dbo.CurrentFindings f
CROSS APPLY (VALUES (CASE f.Finding WHEN N''Missing referenced rows'' THEN N''Missing references'' ELSE f.Finding END)) display(Label)
LEFT JOIN dbo.FindingTypeHelp h ON h.Label=display.Label;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER FUNCTION dbo.DashboardSummary(@SourceDatabaseName sysname)
RETURNS TABLE AS RETURN (
WITH categories AS (
    SELECT s.SourceDatabaseName,
           CASE WHEN GROUPING(buckets.Section)=1 THEN ''Sources'' ELSE buckets.Section END AS Population,
           CASE WHEN GROUPING(buckets.Section)=1 THEN s.SourceDatabaseName ELSE names.Label END AS Label,
           CASE WHEN COUNT_BIG(f.Findings)>0 OR MAX(s.HasAssessment)=1 OR COUNT_BIG(s.RunId)>0
                THEN COALESCE(SUM(f.Findings),0) END AS FindingCount,
           SUM(CASE WHEN f.Population=''Structural'' THEN f.Findings ELSE 0 END) AS ContractCount,
           SUM(CASE WHEN f.FindingClass=''Binding limitation'' THEN f.Findings ELSE 0 END) AS BindingCount,
           SUM(CASE WHEN f.FindingClass=''Binding limitation'' THEN 0 WHEN f.Population=''Limitations'' THEN f.Findings ELSE 0 END) AS OtherLimitCount,
           SUM(CASE WHEN f.Population=''Awaiting review'' THEN f.Findings ELSE 0 END) AS OpenCount,
           SUM(CASE WHEN f.Population=''Marked no issue'' THEN f.Findings ELSE 0 END) AS DismissedCount,
           CONVERT(bigint, CASE WHEN COUNT_BIG(s.RunId)=0 THEN 1 ELSE 0 END) AS MissingRun
    FROM dbo.MonitoringScope s LEFT JOIN dbo.SourceFindingDistribution f ON f.SourceDatabaseName=s.SourceDatabaseName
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
    SELECT categories.*,
           COUNT_BIG(CASE WHEN Population=''Sources'' THEN 1 END) OVER () AS SourceCount,
           SUM(CASE WHEN Population=''Sources'' THEN FindingCount END) OVER () AS TotalFindings,
           SUM(CASE WHEN Population=''Sources'' THEN ContractCount END) OVER () AS ContractFindings,
           SUM(CASE WHEN Population=''Sources'' THEN BindingCount END) OVER () AS BindingFindings,
           SUM(CASE WHEN Population=''Sources'' THEN OtherLimitCount END) OVER () AS OtherLimits,
           SUM(CASE WHEN Population=''Sources'' THEN OpenCount END) OVER () AS OpenChecks,
           SUM(CASE WHEN Population=''Sources'' THEN DismissedCount END) OVER () AS DismissedChecks,
           SUM(CASE WHEN Population=''Sources'' THEN MissingRun END) OVER () AS SourcesWithoutMeasurement
    FROM categories
)
SELECT c.TotalFindings, COALESCE(c.ContractFindings,0) AS ContractFindings,
       COALESCE(c.BindingFindings,0) AS BindingFindings, COALESCE(c.OtherLimits,0) AS OtherLimits,
       COALESCE(c.OpenChecks,0) AS OpenChecks, COALESCE(c.DismissedChecks,0) AS DismissedChecks,
       COALESCE(c.OpenChecks+c.DismissedChecks,0) AS FlaggedChecks,
       COALESCE(c.SourcesWithoutMeasurement,0) AS SourcesWithoutMeasurement,
       COALESCE(c.BindingFindings+c.OtherLimits,0) AS Limitations,
       COALESCE(c.SourceCount,0) AS SourceCount, c.Population, c.Label, c.FindingCount, c.OpenCount, c.DismissedCount,
       100.0*c.FindingCount / NULLIF(MAX(c.FindingCount) OVER (PARTITION BY c.Population),0) AS CategoryPercent,
       c.SourceDatabaseName,c.ContractCount,c.BindingCount,c.OtherLimitCount,c.MissingRun,
       ROW_NUMBER() OVER (PARTITION BY c.Population,c.SourceDatabaseName ORDER BY c.FindingCount DESC,c.Label) AS SourceCategoryRow, h.Meaning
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
            (1,N''EXEC [MetaDQ].dbo.Dashboard;'',N''Totals by source when comparing sources, overall and per-source status, categories by source and findings by transformation with Explain commands.''),
            (2,N''EXEC [MetaDQ].dbo.Diagnostics @SourceDatabaseName=N''''Source'''';'',N''Show diagnostic summaries, every assessed transformation, observation and check candidate. @Transform filters by ID or name.''),
            (3,N''EXEC [MetaDQ].dbo.Measure @SourceDatabaseName=N''''Source'''';'',N''Measure the current checks. Add @Transform to measure one transformation.''),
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
    SELECT * INTO #worklist FROM dbo.CurrentFindings
    WHERE (@SourceDatabaseName IS NULL OR [Source]=@SourceDatabaseName)
        AND (@Transform IS NULL OR TransformScriptId=@Transform OR [Transform]=@Transform);

    IF @Transform IS NULL
        SELECT * INTO #summary FROM dbo.DashboardSummary(@SourceDatabaseName);
    COMMIT TRANSACTION;

    IF @Transform IS NULL
    BEGIN
        IF EXISTS (SELECT 1 FROM #summary WHERE SourceCount>1)
            SELECT Label AS [Source],FindingCount AS [DQ findings] FROM #summary
            WHERE Population=N''Sources'' ORDER BY FindingCount DESC, Label;

        SELECT status.Scope,status.[Source],status.[DQ findings],status.[Checks awaiting review],
            status.[Contract violations],status.[Binding diagnostics],status.[Other analysis limits],
            status.[Marked no issue],status.[Sources without a whole-source run]
        FROM (
            SELECT TOP (1) 0 AS sortOrder,
                CASE WHEN @SourceDatabaseName IS NULL THEN N''All sources'' ELSE N''Database'' END AS Scope,
                @SourceDatabaseName AS [Source],TotalFindings AS [DQ findings],OpenChecks AS [Checks awaiting review],
                ContractFindings AS [Contract violations],BindingFindings AS [Binding diagnostics],
                OtherLimits AS [Other analysis limits],DismissedChecks AS [Marked no issue],
                SourcesWithoutMeasurement AS [Sources without a whole-source run]
            FROM #summary WHERE SourceCount<>1
            UNION ALL
            SELECT 1,N''Database'',SourceDatabaseName,FindingCount,OpenCount,ContractCount,BindingCount,
                OtherLimitCount,DismissedCount,MissingRun
            FROM #summary WHERE Population=N''Sources''
        ) status
        ORDER BY status.sortOrder,status.[Source];

        SELECT SourceDatabaseName AS [Source],CASE Population WHEN N''Structural'' THEN N''Target contract violations''
                    WHEN N''Limitations'' THEN N''Binding and analysis limitations'' ELSE Population END AS [Section],
            Label AS [Category], FindingCount AS [Findings],
            CASE WHEN Population=N''Check findings'' THEN OpenCount END AS [Awaiting review],
            CASE WHEN Population=N''Check findings'' THEN DismissedCount END AS [Marked no issue]
        FROM #summary WHERE Population<>N''Sources''
        ORDER BY SourceDatabaseName, CASE Population WHEN N''Check findings'' THEN 1 WHEN N''Structural'' THEN 2 ELSE 3 END, FindingCount DESC, Label;
    END
    ELSE
        SELECT @Transform AS [Transformation filter],COALESCE([Source],@SourceDatabaseName) AS [Source],
            COUNT_BIG(*) AS [Finding placements]
        FROM #worklist GROUP BY GROUPING SETS (([Source]),())
        HAVING GROUPING([Source])=0 OR COUNT_BIG(*)=0
        ORDER BY [Source];

    SELECT [Source], [Transform], Finding, Outcome, [Review decision], [Explain SQL], Evidence
    FROM #worklist ORDER BY [Transform], [Source], TransformScriptId, Finding, Outcome, FindingId;

    IF @Transform IS NOT NULL
        EXEC dbo.Diagnostics @SourceDatabaseName=@SourceDatabaseName, @Transform=@Transform;
END;
';
GO
