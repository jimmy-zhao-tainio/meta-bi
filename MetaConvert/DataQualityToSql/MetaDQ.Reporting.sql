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
