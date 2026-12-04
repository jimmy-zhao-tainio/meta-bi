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
SELECT s.SourceDatabaseName, s.AssessmentId, recent.RunId
FROM dbo.CheckSource s
OUTER APPLY (
    SELECT TOP (1) r.RunId FROM dbo.RunLog r
    WHERE r.AssessmentId=s.AssessmentId AND r.SourceDatabaseName=s.SourceDatabaseName
      AND r.TransformScriptId IS NULL AND r.TransformName IS NULL
      AND r.CompletedAtUtc IS NOT NULL AND r.Status IN (''Completed'',''CompletedWithErrors'',''Failed'')
    ORDER BY r.CompletedAtUtc DESC, r.RunId DESC
) recent
WHERE s.AssessmentId IS NOT NULL;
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
WHERE r.AssessmentId IS NOT NULL AND r.TransformScriptId IS NULL AND r.TransformName IS NULL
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
    COUNT_BIG(CASE WHEN r.Status=''Failed'' THEN 1 END) AS FailedRuns
FROM dbo.MonitoringScope s
JOIN dbo.MonitoringAssessment a ON a.AssessmentId=s.AssessmentId
LEFT JOIN dbo.MonitoringRun r ON r.RunId=s.RunId;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.MonitoringDistribution AS
SELECT bucket.Population, bucket.Category, COUNT_BIG(*) AS Findings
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
GROUP BY bucket.Population,bucket.Category
UNION ALL
SELECT ''Suspect'', COALESCE(c.FindingTitle,N''Other suspect measurements''), COUNT_BIG(*)
FROM dbo.MonitoringScope s JOIN dbo.MonitoringMeasurement c ON c.RunId=s.RunId
WHERE c.Outcome=''Suspect rows found''
GROUP BY COALESCE(c.FindingTitle,N''Other suspect measurements'');
';
GO
