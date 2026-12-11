/* MetaDataQuality operational store */
IF DB_ID(N'MetaDQ') IS NULL
BEGIN
    CREATE DATABASE [MetaDQ];
END
GO

EXEC [MetaDQ].sys.sp_executesql N'
IF OBJECT_ID(N''[dbo].[RunLog]'', N''U'') IS NULL
BEGIN
    CREATE TABLE [dbo].[RunLog]
    (
        [RunId] bigint IDENTITY(1,1) NOT NULL CONSTRAINT [PK_dbo_RunLog] PRIMARY KEY,
        [StartedAtUtc] datetime2(3) NOT NULL CONSTRAINT [DF_dbo_RunLog_StartedAtUtc] DEFAULT (SYSUTCDATETIME()),
        [CompletedAtUtc] datetime2(3) NULL,
        [SourceDatabaseName] sysname NOT NULL,
        [Status] nvarchar(32) NOT NULL,
        [ErrorMessage] nvarchar(4000) NULL
    );
END;

IF COL_LENGTH(N''dbo.RunLog'', N''SourceDatabaseName'') IS NULL
BEGIN
    ALTER TABLE [dbo].[RunLog] ADD [SourceDatabaseName] sysname NULL;
END;
IF COL_LENGTH(N''dbo.RunLog'', N''Status'') IS NULL
BEGIN
    ALTER TABLE [dbo].[RunLog] ADD [Status] nvarchar(32) NULL;
END;
IF COL_LENGTH(N''dbo.RunLog'', N''ErrorMessage'') IS NULL
BEGIN
    ALTER TABLE [dbo].[RunLog] ADD [ErrorMessage] nvarchar(4000) NULL;
END;
IF COL_LENGTH(N''dbo.RunLog'', N''TransformScriptId'') IS NULL
BEGIN
    ALTER TABLE [dbo].[RunLog] ADD [TransformScriptId] nvarchar(512) NULL, [TransformName] nvarchar(512) NULL;
END;
IF COL_LENGTH(N''dbo.RunLog'', N''RequestedCandidateId'') IS NULL
    ALTER TABLE dbo.RunLog ADD RequestedCandidateId nvarchar(256) COLLATE Latin1_General_100_BIN2 NULL;

IF OBJECT_ID(N''[dbo].[FindingLog]'', N''U'') IS NULL
BEGIN
    CREATE TABLE [dbo].[FindingLog]
    (
        [FindingId] bigint IDENTITY(1,1) NOT NULL CONSTRAINT [PK_dbo_FindingLog] PRIMARY KEY,
        [RunId] bigint NOT NULL,
        [DQView] nvarchar(128) NOT NULL,
        [Issue] nvarchar(128) NOT NULL,
        [FindingTitle] nvarchar(128) NULL,
        [FindingCategory] nvarchar(128) NULL,
        [OutputMode] nvarchar(64) NULL,
        [CandidateId] nvarchar(256) NULL,
        [CandidateKind] nvarchar(128) NULL,
        [Relationship] nvarchar(512) NOT NULL,
        [RelationshipLabel] nvarchar(512) NULL,
        [ReferencingObject] nvarchar(512) NULL,
        [ReferencedObject] nvarchar(512) NULL,
        [CheckedObject] nvarchar(512) NULL,
        [SuspectSide] nvarchar(512) NULL,
        [SuspectObject] nvarchar(512) NULL,
        [LookupObject] nvarchar(512) NULL,
        [RelatedObject] nvarchar(512) NULL,
        [CorpusRelationship] nvarchar(512) NULL,
        [CorpusRelationshipPattern] nvarchar(max) NULL,
        [DominantPattern] nvarchar(max) NULL,
        [OutlierPattern] nvarchar(max) NULL,
        [TransformViews] nvarchar(max) NOT NULL,
        [GeneratedView] nvarchar(512) NOT NULL,
        [RowsReturned] bigint NULL,
        [ResultRowCount] bigint NULL,
        [FindingGroupCount] bigint NULL,
        [TotalSuspectCount] bigint NULL,
        [SuspectRowCount] bigint NULL,
        [Explanation] nvarchar(max) NULL,
        [FindingExplanation] nvarchar(max) NULL,
        [EvidenceSummary] nvarchar(max) NULL,
        [EvidenceOccurrenceCount] bigint NULL,
        [OutlierOccurrenceCount] bigint NULL,
        [EvidenceTransformCount] bigint NULL,
        [OutlierTransformCount] bigint NULL,
        [EvidenceConsensusRatio] decimal(18,6) NULL,
        [DominantConsensusRatio] decimal(18,6) NULL,
        [EvidenceOutlierRatio] decimal(18,6) NULL,
        [OutlierRatio] decimal(18,6) NULL,
        [EvidenceQuality] nvarchar(16) NULL,
        [ConfidenceBand] nvarchar(16) NULL,
        [ConfidenceReason] nvarchar(max) NULL,
        [EvidenceDiversitySummary] nvarchar(max) NULL,
        [ConfidenceSummary] nvarchar(max) NULL,
        [DistinctTransformCount] bigint NULL,
        [DistinctSourceTransformCount] bigint NULL,
        [DistinctSourceObjectCount] bigint NULL,
        [DistinctRelationshipPatternCount] bigint NULL,
        [EffectiveTransformCount] bigint NULL,
        [RecommendedAction] nvarchar(128) NOT NULL,
        [RuntimeCountStatus] nvarchar(64) NULL,
        [ReviewQuery] nvarchar(max) NULL,
        [DetailQuery] nvarchar(max) NULL,
        [TransformViewQuery] nvarchar(max) NULL,
        [SupportingTransformQuery] nvarchar(max) NULL,
        [CapturedAtUtc] datetime2(3) NOT NULL CONSTRAINT [DF_dbo_FindingLog_CapturedAtUtc] DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT [FK_dbo_FindingLog_RunId] FOREIGN KEY ([RunId]) REFERENCES [dbo].[RunLog]([RunId])
    );
END;

IF COL_LENGTH(N''dbo.FindingLog'', N''Issue'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [Issue] nvarchar(128) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''FindingTitle'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [FindingTitle] nvarchar(128) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''FindingCategory'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [FindingCategory] nvarchar(128) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''ReviewQuery'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [ReviewQuery] nvarchar(max) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''DetailQuery'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [DetailQuery] nvarchar(max) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''TransformViewQuery'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [TransformViewQuery] nvarchar(max) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''SupportingTransformQuery'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [SupportingTransformQuery] nvarchar(max) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''OutputMode'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [OutputMode] nvarchar(64) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''CandidateId'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [CandidateId] nvarchar(256) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''CandidateKind'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [CandidateKind] nvarchar(128) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''RelationshipLabel'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [RelationshipLabel] nvarchar(512) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''ReferencingObject'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [ReferencingObject] nvarchar(512) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''ReferencedObject'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [ReferencedObject] nvarchar(512) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''CheckedObject'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [CheckedObject] nvarchar(512) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''SuspectSide'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [SuspectSide] nvarchar(512) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''SuspectObject'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [SuspectObject] nvarchar(512) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''LookupObject'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [LookupObject] nvarchar(512) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''RelatedObject'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [RelatedObject] nvarchar(512) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''CorpusRelationship'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [CorpusRelationship] nvarchar(512) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''CorpusRelationshipPattern'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [CorpusRelationshipPattern] nvarchar(max) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''DominantPattern'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [DominantPattern] nvarchar(max) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''OutlierPattern'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [OutlierPattern] nvarchar(max) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''ResultRowCount'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [ResultRowCount] bigint NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''FindingGroupCount'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [FindingGroupCount] bigint NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''SuspectRowCount'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [SuspectRowCount] bigint NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''Explanation'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [Explanation] nvarchar(max) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''FindingExplanation'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [FindingExplanation] nvarchar(max) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''EvidenceSummary'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [EvidenceSummary] nvarchar(max) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''EvidenceOccurrenceCount'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [EvidenceOccurrenceCount] bigint NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''OutlierOccurrenceCount'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [OutlierOccurrenceCount] bigint NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''EvidenceTransformCount'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [EvidenceTransformCount] bigint NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''OutlierTransformCount'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [OutlierTransformCount] bigint NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''EvidenceConsensusRatio'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [EvidenceConsensusRatio] decimal(18,6) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''DominantConsensusRatio'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [DominantConsensusRatio] decimal(18,6) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''EvidenceOutlierRatio'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [EvidenceOutlierRatio] decimal(18,6) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''OutlierRatio'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [OutlierRatio] decimal(18,6) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''EvidenceQuality'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [EvidenceQuality] nvarchar(16) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''ConfidenceBand'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [ConfidenceBand] nvarchar(16) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''ConfidenceReason'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [ConfidenceReason] nvarchar(max) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''EvidenceDiversitySummary'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [EvidenceDiversitySummary] nvarchar(max) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''ConfidenceSummary'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [ConfidenceSummary] nvarchar(max) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''DistinctTransformCount'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [DistinctTransformCount] bigint NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''DistinctSourceTransformCount'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [DistinctSourceTransformCount] bigint NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''DistinctSourceObjectCount'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [DistinctSourceObjectCount] bigint NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''DistinctRelationshipPatternCount'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [DistinctRelationshipPatternCount] bigint NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''EffectiveTransformCount'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [EffectiveTransformCount] bigint NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''RuntimeCountStatus'') IS NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ADD [RuntimeCountStatus] nvarchar(64) NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''RowsReturned'') IS NOT NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ALTER COLUMN [RowsReturned] bigint NULL;
END;
IF COL_LENGTH(N''dbo.FindingLog'', N''TotalSuspectCount'') IS NOT NULL
BEGIN
    ALTER TABLE [dbo].[FindingLog] ALTER COLUMN [TotalSuspectCount] bigint NULL;
END;

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE [name] = N''IX_dbo_FindingLog_RunId''
      AND [object_id] = OBJECT_ID(N''[dbo].[FindingLog]'')
)
BEGIN
    CREATE INDEX [IX_dbo_FindingLog_RunId] ON [dbo].[FindingLog]([RunId]);
END;
IF OBJECT_ID(N''dbo.RunCheck'', N''U'') IS NULL
BEGIN
    CREATE TABLE [dbo].[RunCheck]
    (
        [RunId] bigint NOT NULL REFERENCES [dbo].[RunLog]([RunId]),
        [CandidateId] nvarchar(256) NOT NULL,
        [SummaryView] sysname NOT NULL,
        [StartedAtUtc] datetime2(3) NULL,
        [CompletedAtUtc] datetime2(3) NULL,
        [ErrorMessage] nvarchar(4000) NULL,
        CONSTRAINT [PK_dbo_RunCheck] PRIMARY KEY ([RunId], [CandidateId])
    );
END;

IF OBJECT_ID(N''dbo.CheckSource'', N''U'') IS NULL
    CREATE TABLE dbo.CheckSource (SourceDatabaseName sysname NOT NULL PRIMARY KEY);
IF OBJECT_ID(N''dbo.CheckCatalog'', N''U'') IS NULL
    CREATE TABLE dbo.CheckCatalog (
        SourceDatabaseName sysname NOT NULL REFERENCES dbo.CheckSource(SourceDatabaseName),
        CandidateId nvarchar(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
        CheckName nvarchar(256) NOT NULL, SummaryView sysname NOT NULL,
        WithClause nvarchar(max) NOT NULL, SummaryBody nvarchar(max) NOT NULL, DetailSql nvarchar(max) NOT NULL,
        MatchProbe nvarchar(max) NULL, EvidenceQuery nvarchar(max) NULL, CheckHint nvarchar(max) NULL, PerInputRow bit NOT NULL,
        PRIMARY KEY (SourceDatabaseName, CandidateId));
IF OBJECT_ID(N''dbo.CheckTransform'', N''U'') IS NULL
    CREATE TABLE dbo.CheckTransform (
        SourceDatabaseName sysname NOT NULL, CandidateId nvarchar(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
        TransformScriptId nvarchar(512) COLLATE Latin1_General_100_BIN2 NOT NULL,
        [Transform] nvarchar(512) COLLATE Latin1_General_100_BIN2 NOT NULL,
        FOREIGN KEY (SourceDatabaseName,CandidateId) REFERENCES dbo.CheckCatalog(SourceDatabaseName,CandidateId),
        INDEX IX_CheckTransform CLUSTERED (SourceDatabaseName,CandidateId));
IF COL_LENGTH(N''dbo.RunCheck'', N''DetailSql'') IS NULL
    ALTER TABLE dbo.RunCheck ADD DetailSql nvarchar(max), MatchProbe nvarchar(max), EvidenceQuery nvarchar(max),
        PerInputRow bit, CheckName nvarchar(256), CheckHint nvarchar(max);

IF COL_LENGTH(N''dbo.RunCheck'', N''MeasurementSql'') IS NULL
    ALTER TABLE dbo.RunCheck ADD MeasurementSql nvarchar(max) NULL;

IF COL_LENGTH(N''dbo.CheckCatalog'', N''ReviewDefinitionHash'') IS NULL
    ALTER TABLE dbo.CheckCatalog ADD ReviewDefinitionHash binary(32) NULL;
IF COL_LENGTH(N''dbo.RunCheck'', N''ReviewDefinitionHash'') IS NULL
    ALTER TABLE dbo.RunCheck ADD ReviewDefinitionHash binary(32) NULL;

-- One check can measure more than one modeled comparison.
IF OBJECT_ID(N''dbo.CheckJoin'', N''U'') IS NULL
    CREATE TABLE dbo.CheckJoin (
        SourceDatabaseName sysname NOT NULL, CandidateId nvarchar(256) COLLATE Latin1_General_100_BIN2 NOT NULL, JoinNo int NOT NULL,
        LeftInput nvarchar(max) NOT NULL, RightInput nvarchar(max) NOT NULL, CheckedSide varchar(5) NOT NULL CHECK (CheckedSide IN (''Left'',''Right'')),
        JoinCondition nvarchar(max) NOT NULL, LeftKeysSql nvarchar(max) NOT NULL, RightKeysSql nvarchar(max) NOT NULL,
        PRIMARY KEY (SourceDatabaseName,CandidateId,JoinNo),
        FOREIGN KEY (SourceDatabaseName,CandidateId) REFERENCES dbo.CheckCatalog(SourceDatabaseName,CandidateId) ON DELETE CASCADE);
IF OBJECT_ID(N''dbo.RunCheckJoin'', N''U'') IS NULL
    CREATE TABLE dbo.RunCheckJoin (
        RunId bigint NOT NULL, CandidateId nvarchar(256) NOT NULL, JoinNo int NOT NULL,
        LeftInput nvarchar(max) NOT NULL, RightInput nvarchar(max) NOT NULL, CheckedSide varchar(5) NOT NULL CHECK (CheckedSide IN (''Left'',''Right'')),
        JoinCondition nvarchar(max) NOT NULL, LeftKeysSql nvarchar(max) NOT NULL, RightKeysSql nvarchar(max) NOT NULL,
        PRIMARY KEY (RunId,CandidateId,JoinNo),
        FOREIGN KEY (RunId,CandidateId) REFERENCES dbo.RunCheck(RunId,CandidateId) ON DELETE CASCADE);

IF OBJECT_ID(N''dbo.FindingReview'', N''U'') IS NULL
BEGIN
    CREATE TABLE [dbo].[FindingReview]
    (
        [RunId] bigint NOT NULL,
        [CandidateId] nvarchar(256) NOT NULL,
        [ReviewedBy] sysname NOT NULL,
        [ReviewedAtUtc] datetime2(3) NOT NULL CONSTRAINT [DF_dbo_FindingReview_ReviewedAtUtc] DEFAULT (SYSUTCDATETIME()),
        [Reason] nvarchar(1000) NULL,
        CONSTRAINT [PK_dbo_FindingReview] PRIMARY KEY ([RunId], [CandidateId]),
        CONSTRAINT [FK_dbo_FindingReview_RunCheck] FOREIGN KEY ([RunId], [CandidateId]) REFERENCES [dbo].[RunCheck] ([RunId], [CandidateId])
    );
END;

IF COL_LENGTH(N''dbo.FindingReview'', N''Disposition'') IS NULL
    ALTER TABLE dbo.FindingReview ADD Disposition nvarchar(40) NOT NULL
        CONSTRAINT DF_FindingReview_Disposition DEFAULT (N''Dismissed by reviewer'');

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N''dbo.FindingLog'') AND name = N''IX_dbo_FindingLog_RunId_CandidateId'')
    CREATE INDEX [IX_dbo_FindingLog_RunId_CandidateId] ON [dbo].[FindingLog] ([RunId], [CandidateId]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N''dbo.RunLog'') AND name = N''IX_dbo_RunLog_SourceDatabaseName_RunId'')
    CREATE INDEX [IX_dbo_RunLog_SourceDatabaseName_RunId] ON [dbo].[RunLog] ([SourceDatabaseName], [RunId] DESC);
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID(N''dbo.Assessment'', N''U'') IS NULL
BEGIN
    CREATE TABLE dbo.Assessment (
        AssessmentId bigint IDENTITY PRIMARY KEY, SourceDatabaseName sysname NOT NULL,
        RegisteredAtUtc datetime2(3) NOT NULL DEFAULT SYSUTCDATETIME(), PackHash binary(32) NOT NULL,
        BindingAnalysisId nvarchar(max) NULL, UNIQUE(SourceDatabaseName, PackHash), UNIQUE(SourceDatabaseName,AssessmentId));
    CREATE TABLE dbo.AssessmentTransform (
        AssessmentId bigint NOT NULL REFERENCES dbo.Assessment, TransformNo int NOT NULL,
        TransformScriptId nvarchar(max) COLLATE Latin1_General_100_BIN2 NOT NULL,
        [Transform] nvarchar(max) COLLATE Latin1_General_100_BIN2 NOT NULL, Outcome nvarchar(32) NULL
            CHECK(Outcome IN (N''Validated'',N''Binding failed'',N''Validation failed'',N''Outcome unavailable'')),
        PRIMARY KEY(AssessmentId,TransformNo));
    CREATE TABLE dbo.AssessmentFinding (
        AssessmentId bigint NOT NULL, FindingNo int NOT NULL, TransformNo int NOT NULL,
        ObservationId nvarchar(max) NOT NULL, FindingClass nvarchar(32) NOT NULL CHECK(FindingClass IN
            (N''Target contract violation'',N''Binding limitation'',N''Validation limitation'',N''Join comparison limitation'')), Category nvarchar(max) NOT NULL,
        DiagnosticCode nvarchar(max) NULL, SiteId nvarchar(max) NOT NULL, ScriptEntityId nvarchar(max) NULL,
        SchemaObjectId nvarchar(max) NULL, FieldId nvarchar(max) NULL, Explanation nvarchar(max) NOT NULL,
        ObservedValue nvarchar(max) NULL, ExpectedValue nvarchar(max) NULL,
        PRIMARY KEY(AssessmentId,FindingNo), FOREIGN KEY(AssessmentId,TransformNo) REFERENCES dbo.AssessmentTransform);
    CREATE TABLE dbo.AssessmentCandidate (
        AssessmentId bigint NOT NULL REFERENCES dbo.Assessment, CandidateNo int NOT NULL,
        CandidateId nvarchar(max) COLLATE Latin1_General_100_BIN2 NOT NULL, CheckName nvarchar(max) NOT NULL,
        Kind nvarchar(max) NULL, GenerationOutcome nvarchar(32) NOT NULL CHECK(GenerationOutcome IN
            (N''Generated measurement'',N''Generated pattern review'',N''Cannot generate'',N''Awaiting promotion'',N''No SQL produced'')), Reason nvarchar(max) NULL,
        Rationale nvarchar(max) NULL, Assumptions nvarchar(max) NULL, PRIMARY KEY(AssessmentId,CandidateNo));
    CREATE TABLE dbo.AssessmentPlacement (
        AssessmentId bigint NOT NULL, CandidateNo int NOT NULL, TransformNo int NOT NULL,
        PRIMARY KEY(AssessmentId,CandidateNo,TransformNo),
        FOREIGN KEY(AssessmentId,CandidateNo) REFERENCES dbo.AssessmentCandidate,
        FOREIGN KEY(AssessmentId,TransformNo) REFERENCES dbo.AssessmentTransform);
END;
IF COL_LENGTH(N''dbo.AssessmentCandidate'',N''ReviewDefinitionHash'') IS NULL
    ALTER TABLE dbo.AssessmentCandidate ADD ReviewDefinitionHash binary(32) NULL;
IF COL_LENGTH(N''dbo.CheckSource'',N''AssessmentId'') IS NULL
    ALTER TABLE dbo.CheckSource ADD AssessmentId bigint NULL, FOREIGN KEY(SourceDatabaseName,AssessmentId) REFERENCES dbo.Assessment(SourceDatabaseName,AssessmentId);
IF COL_LENGTH(N''dbo.RunLog'',N''AssessmentId'') IS NULL
    ALTER TABLE dbo.RunLog ADD AssessmentId bigint NULL, FOREIGN KEY(SourceDatabaseName,AssessmentId) REFERENCES dbo.Assessment(SourceDatabaseName,AssessmentId);
COMMIT;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.ConformanceFindings AS
SELECT a.SourceDatabaseName, a.RegisteredAtUtc, t.TransformScriptId,t.[Transform], f.*
FROM dbo.AssessmentFinding f JOIN dbo.AssessmentTransform t ON t.AssessmentId=f.AssessmentId AND t.TransformNo=f.TransformNo
JOIN dbo.Assessment a ON a.AssessmentId=f.AssessmentId;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.CandidateCoverage AS
SELECT a.SourceDatabaseName,c.*, p.TransformNo,t.TransformScriptId,t.[Transform]
FROM dbo.AssessmentCandidate c JOIN dbo.Assessment a ON a.AssessmentId=c.AssessmentId
LEFT JOIN dbo.AssessmentPlacement p ON p.AssessmentId=c.AssessmentId AND p.CandidateNo=c.CandidateNo
LEFT JOIN dbo.AssessmentTransform t ON t.AssessmentId=p.AssessmentId AND t.TransformNo=p.TransformNo;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW [dbo].[CheckReview] AS
SELECT r.[RunId], r.[SourceDatabaseName], r.AssessmentId, r.[Status] AS [RunStatus], c.[CandidateId], r.[TransformName],
       ROW_NUMBER() OVER (PARTITION BY c.[RunId] ORDER BY c.[CandidateId]) AS [CheckNo],
       f.[CandidateKind], f.[OutputMode],
       CASE f.[CandidateKind]
            WHEN N''JoinMultiplicityExplosion'' THEN N''Join may repeat rows''
            WHEN N''OutputDuplicateRisk'' THEN CASE WHEN f.FindingTitle = N''Repeated output key'' THEN f.FindingTitle ELSE N''Possible duplicate rows'' END
            WHEN N''OuterJoinNullExpansion'' THEN N''Missing matches in outer joins''
            ELSE f.[FindingTitle]
       END AS [FindingTitle],
       result.Outcome,
       CASE WHEN review.ReviewedAtUtc IS NOT NULL THEN review.Disposition
            WHEN result.Outcome IN (N''Transform pattern identified'',N''Suspect rows found'') THEN N''Awaiting review''
            ELSE N''Not applicable'' END AS ReviewDisposition,
       f.[CheckedRelationship], f.[Transforms], f.[FindingGroups], f.[SuspectRows],
       COALESCE(c.[ErrorMessage], f.[Explanation]) AS [Explanation],
       c.[CompletedAtUtc] AS [CheckedAtUtc], review.[ReviewedAtUtc], review.[ReviewedBy], review.[Reason] AS [ReviewReason]
FROM [dbo].[RunLog] AS r
JOIN [dbo].[RunCheck] AS c ON c.[RunId] = r.[RunId]
LEFT JOIN [dbo].[FindingReview] AS review ON review.[RunId] = c.[RunId] AND review.[CandidateId] = c.[CandidateId]
OUTER APPLY
(
    SELECT NULLIF(MAX(COALESCE(f.[FindingTitle], N'''')), N'''') AS [FindingTitle],
           NULLIF(MAX(COALESCE(f.[CandidateKind], N'''')), N'''') AS [CandidateKind],
           NULLIF(MAX(COALESCE(f.[OutputMode], N'''')), N'''') AS [OutputMode],
           CASE WHEN COUNT(DISTINCT COALESCE(f.[RelationshipLabel], N'''')) = 1
                THEN NULLIF(MAX(COALESCE(f.[RelationshipLabel], N'''')), N'''') END AS [CheckedRelationship],
           CASE WHEN COUNT(DISTINCT f.[TransformViews]) = 1 THEN MAX(f.[TransformViews]) END AS [Transforms],
           CASE WHEN MAX(CASE WHEN f.[FindingGroupCount] IS NULL THEN 0 ELSE 1 END) = 1
                THEN SUM(COALESCE(f.[FindingGroupCount], 0)) END AS [FindingGroups],
           CASE WHEN MAX(CASE WHEN f.[TotalSuspectCount] IS NULL THEN 0 ELSE 1 END) = 1
                THEN SUM(COALESCE(f.[TotalSuspectCount], 0)) END AS [SuspectRows],
           CASE WHEN COUNT(DISTINCT COALESCE(f.[FindingExplanation], N'''')) = 1
                THEN NULLIF(MAX(COALESCE(f.[FindingExplanation], N'''')), N'''')
                WHEN COUNT(DISTINCT COALESCE(f.[FindingExplanation], N'''')) > 1
                THEN N''Run MetaDQ.dbo.Findings for this RunId to see the individual explanations.''
           END AS [Explanation]
    FROM [dbo].[FindingLog] AS f
    WHERE f.[RunId] = c.[RunId] AND f.[CandidateId] = c.[CandidateId]
) AS f
CROSS APPLY (VALUES (CASE WHEN c.ErrorMessage IS NOT NULL THEN N''Execution error''
    WHEN c.CompletedAtUtc IS NULL AND r.Status <> N''Running'' THEN N''Run interrupted''
    WHEN c.CompletedAtUtc IS NULL AND c.StartedAtUtc IS NULL THEN N''Waiting to run''
    WHEN c.CompletedAtUtc IS NULL THEN N''Running''
    WHEN f.OutputMode=N''SemanticReviewFinding'' THEN N''Transform pattern identified''
    WHEN f.FindingGroups>0 THEN N''Suspect rows found''
    WHEN f.FindingGroups=0 THEN N''No suspect rows''
    ELSE N''Measurement unavailable'' END)) result(Outcome);
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.ReviewDetails AS
SELECT r.*, c.CheckName,
        CASE
            WHEN r.ReviewedAtUtc IS NOT NULL THEN CONCAT_WS(N'' '', CONCAT(r.ReviewDisposition,N''.''), r.ReviewReason COLLATE DATABASE_DEFAULT)
            WHEN r.Outcome = N''Execution error'' THEN N''The SQL check failed. Open the error before relying on it.''
            WHEN r.Outcome = N''Measurement unavailable'' THEN N''The saved check has no measurement or pattern evidence.''
            WHEN observation.Text IS NOT NULL THEN observation.Text
            ELSE CONCAT_WS(N'' '', N''Not yet checked.'', c.CheckHint)
        END AS [Why look], observation.Text AS [Saved observation]
FROM dbo.CheckReview r JOIN dbo.RunCheck c ON c.RunId=r.RunId AND c.CandidateId=r.CandidateId
CROSS APPLY (VALUES (CASE r.Outcome
    WHEN N''No suspect rows'' THEN N''The last run found no rows for this check.''
    WHEN N''Transform pattern identified'' THEN CONCAT_WS(N'' '', N''The transform differs from the common pattern.'', c.CheckHint)
    WHEN N''Suspect rows found'' THEN CONCAT_WS(N'' '',
        CASE
            WHEN r.CandidateKind IN (N''JoinOrphan'', N''OuterJoinNullExpansion'', N''ImpliedForeignKeyMissingReference'') AND r.SuspectRows IS NOT NULL THEN
                CONCAT(r.SuspectRows, CASE WHEN r.SuspectRows = 1 THEN N'' row had no match.'' ELSE N'' rows had no match.'' END)
            WHEN r.CandidateKind = N''JoinMultiplicityExplosion'' AND c.PerInputRow = 1 THEN
                CONCAT(r.FindingGroups, CASE WHEN r.FindingGroups = 1 THEN N'' input row matched'' ELSE N'' input rows matched'' END, N'' more than once.'')
            WHEN r.CandidateKind = N''OutputDuplicateRisk'' AND r.FindingTitle = N''Repeated output key'' THEN
                CONCAT(r.FindingGroups, CASE WHEN r.FindingGroups = 1 THEN N'' repeated output key across '' ELSE N'' repeated output keys across '' END, r.SuspectRows, N'' output rows.'')
            WHEN r.CandidateKind IN (N''JoinMultiplicityExplosion'', N''OutputDuplicateRisk'') AND r.SuspectRows IS NOT NULL THEN
                CONCAT(r.FindingGroups, CASE WHEN r.FindingGroups = 1 THEN N'' shared join key produced '' ELSE N'' shared join keys produced '' END,
                       r.SuspectRows, N'' joined rows.'')
            WHEN r.CandidateKind = N''ImpliedUniqueKeyViolation'' THEN CONCAT(r.FindingGroups, N'' lookup keys repeated.'')
            ELSE COALESCE(r.Explanation,N''The last run found evidence to review.'')
        END, c.CheckHint)
END)) observation(Text);
';
GO

-- An explicit review remains linked to its original measurement. Resolve it for
-- a later observation only when the check definition and placement agree.
EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER FUNCTION dbo.ApplicableFindingReview(
    @RunId bigint, @CandidateId nvarchar(256), @TransformScriptId nvarchar(512), @TransformName nvarchar(512))
RETURNS TABLE AS RETURN (
    SELECT TOP (1) review.RunId, review.ReviewedAtUtc, review.ReviewedBy, review.Reason,
           review.Disposition,
           originalResult.CheckNo
    FROM dbo.RunLog measured
    JOIN dbo.RunCheck currentCheck ON currentCheck.RunId=measured.RunId
    JOIN dbo.RunLog original ON original.SourceDatabaseName=measured.SourceDatabaseName
    JOIN dbo.FindingReview review ON review.RunId=original.RunId
    JOIN dbo.RunCheck reviewedCheck ON reviewedCheck.RunId=review.RunId AND reviewedCheck.CandidateId=review.CandidateId
    JOIN dbo.CheckReview originalResult ON originalResult.RunId=review.RunId AND originalResult.CandidateId=review.CandidateId
    WHERE measured.RunId=@RunId AND currentCheck.CandidateId COLLATE Latin1_General_100_BIN2=@CandidateId COLLATE Latin1_General_100_BIN2
      AND @TransformScriptId IS NOT NULL AND @TransformName IS NOT NULL
      AND original.TransformScriptId IS NOT NULL
      AND (
          ((measured.AssessmentId=original.AssessmentId OR (measured.AssessmentId IS NULL AND original.AssessmentId IS NULL))
           AND original.TransformScriptId=@TransformScriptId COLLATE Latin1_General_100_BIN2)
          OR
          (measured.AssessmentId<>original.AssessmentId
           AND original.TransformName COLLATE Latin1_General_100_BIN2=@TransformName COLLATE Latin1_General_100_BIN2
           AND EXISTS (
               SELECT 1 FROM dbo.CandidateCoverage p
               WHERE p.AssessmentId=measured.AssessmentId AND p.CandidateId=currentCheck.CandidateId COLLATE Latin1_General_100_BIN2
                 AND p.TransformScriptId=@TransformScriptId COLLATE Latin1_General_100_BIN2
                 AND p.[Transform]=@TransformName COLLATE Latin1_General_100_BIN2)
           AND EXISTS (
               SELECT 1 FROM dbo.CandidateCoverage p
               WHERE p.AssessmentId=original.AssessmentId AND p.CandidateId=review.CandidateId COLLATE Latin1_General_100_BIN2
                 AND p.TransformScriptId=original.TransformScriptId COLLATE Latin1_General_100_BIN2
                 AND p.[Transform]=@TransformName COLLATE Latin1_General_100_BIN2)
           AND NOT EXISTS (
               SELECT 1 FROM dbo.AssessmentTransform t
               WHERE t.[Transform]=@TransformName COLLATE Latin1_General_100_BIN2
                 AND ((t.AssessmentId=measured.AssessmentId AND t.TransformScriptId<>@TransformScriptId COLLATE Latin1_General_100_BIN2)
                   OR (t.AssessmentId=original.AssessmentId AND t.TransformScriptId<>original.TransformScriptId COLLATE Latin1_General_100_BIN2))))
      )
      AND (
          currentCheck.ReviewDefinitionHash=reviewedCheck.ReviewDefinitionHash
          OR ((currentCheck.ReviewDefinitionHash IS NULL OR reviewedCheck.ReviewDefinitionHash IS NULL)
              AND DATALENGTH(currentCheck.DetailSql)>0
              AND CONVERT(varbinary(max),currentCheck.DetailSql)=CONVERT(varbinary(max),reviewedCheck.DetailSql)
              AND currentCheck.PerInputRow=reviewedCheck.PerInputRow
              AND EXISTS (
                  SELECT 1 FROM dbo.FindingLog evidence
                  WHERE evidence.RunId=measured.RunId AND evidence.CandidateId=currentCheck.CandidateId
                    AND evidence.CandidateKind=originalResult.CandidateKind AND evidence.OutputMode=originalResult.OutputMode))
      )
      AND NOT EXISTS (
          SELECT 1 FROM dbo.AssessmentCandidate c
          JOIN dbo.AssessmentPlacement p ON p.AssessmentId=c.AssessmentId AND p.CandidateNo=c.CandidateNo
          JOIN dbo.AssessmentTransform t ON t.AssessmentId=p.AssessmentId AND t.TransformNo=p.TransformNo
          WHERE (c.AssessmentId=measured.AssessmentId AND t.TransformScriptId=@TransformScriptId COLLATE Latin1_General_100_BIN2
                 AND c.ReviewDefinitionHash=currentCheck.ReviewDefinitionHash AND c.CandidateId<>currentCheck.CandidateId COLLATE Latin1_General_100_BIN2)
             OR (c.AssessmentId=original.AssessmentId AND t.TransformScriptId=original.TransformScriptId COLLATE Latin1_General_100_BIN2
                 AND c.ReviewDefinitionHash=reviewedCheck.ReviewDefinitionHash AND c.CandidateId<>review.CandidateId COLLATE Latin1_General_100_BIN2))
    ORDER BY review.ReviewedAtUtc DESC, review.RunId DESC, review.CandidateId
);
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER PROCEDURE [dbo].[Run]
    @SourceDatabaseName sysname,
    @RunId bigint = NULL OUTPUT,
    @EmitResults bit = 1,
    @TransformScriptId nvarchar(512) = NULL,
    @Transform nvarchar(512) = NULL,
    @CandidateId nvarchar(256) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @@TRANCOUNT <> 0
        THROW 51000, N''Run must be called outside a transaction so each check outcome can be saved independently.'', 1;
    SET XACT_ABORT ON;

    IF NULLIF(LTRIM(RTRIM(@SourceDatabaseName)), N'''') IS NULL
    BEGIN
        THROW 51000, N''@SourceDatabaseName is required.'', 1;
    END;

    DECLARE @runIdLocal bigint;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @assessment bigint;
        -- Plan against the registered source. An unavailable source is a saved
        -- execution error for its checks, including when DB_ID now returns NULL.
        SELECT @assessment=AssessmentId,@SourceDatabaseName=SourceDatabaseName
        FROM dbo.CheckSource WITH (UPDLOCK,HOLDLOCK) WHERE SourceDatabaseName=@SourceDatabaseName;
        IF @@ROWCOUNT=0
            THROW 51000, N''No checks have been registered for this source in MetaDQ.'', 1;
        DECLARE @transformName nvarchar(512);
        IF @Transform IS NOT NULL AND @TransformScriptId IS NOT NULL AND @TransformName IS NOT NULL
            THROW 51000, N''Supply either the transform name or the script ID.'', 1;
        SET @Transform = COALESCE(@Transform, @TransformScriptId);
        IF @Transform IS NOT NULL
        BEGIN
            SELECT @TransformScriptId = MIN(TransformScriptId) FROM dbo.CheckTransform
            WHERE SourceDatabaseName=@SourceDatabaseName AND TransformScriptId=@Transform;
            IF @TransformScriptId IS NULL
                SELECT @TransformScriptId = CASE WHEN COUNT(DISTINCT TransformScriptId)=1 THEN MIN(TransformScriptId) END
                FROM dbo.CheckTransform WHERE SourceDatabaseName=@SourceDatabaseName AND [Transform]=@Transform;
            IF @TransformScriptId IS NULL
                THROW 51000, N''This transform is unknown or ambiguous. Supply its script ID.'', 1;
            SELECT @transformName=MIN([Transform]) FROM dbo.CheckTransform
            WHERE SourceDatabaseName=@SourceDatabaseName AND TransformScriptId=@TransformScriptId;
        END;
        INSERT INTO [dbo].[RunLog] ([SourceDatabaseName], [Status], [TransformScriptId], [TransformName], AssessmentId, RequestedCandidateId)
        VALUES (@SourceDatabaseName, N''Running'', @TransformScriptId, @transformName, @assessment, @CandidateId);
        SET @runIdLocal = SCOPE_IDENTITY();
        SET @RunId = @runIdLocal;

        DECLARE @context nvarchar(300) = N''USE '' + QUOTENAME(@SourceDatabaseName) + N'';'' + NCHAR(10);
        DECLARE @projection nvarchar(max) = N''SELECT
    [DQView], [Issue], [FindingTitle], [FindingCategory], [OutputMode], [CandidateId], [CandidateKind],
    [Relationship], [RelationshipLabel], [ReferencingObject], [ReferencedObject], [CheckedObject],
    [SuspectSide], [SuspectObject], [LookupObject], [RelatedObject], [CorpusRelationship],
    [CorpusRelationshipPattern], [DominantPattern], [OutlierPattern], [TransformViews], [RowsReturned],
    [ResultRowCount], [FindingGroupCount], [TotalSuspectCount], [SuspectRowCount], [Explanation],
    [FindingExplanation], [EvidenceSummary], [EvidenceOccurrenceCount], [OutlierOccurrenceCount],
    [EvidenceTransformCount], [OutlierTransformCount], [EvidenceConsensusRatio],
    [DominantConsensusRatio], [EvidenceOutlierRatio], [OutlierRatio], [EvidenceQuality],
    [ConfidenceBand], [ConfidenceReason], [EvidenceDiversitySummary], [ConfidenceSummary],
    [DistinctTransformCount], [DistinctSourceTransformCount], [DistinctSourceObjectCount],
    [DistinctRelationshipPatternCount], [EffectiveTransformCount], [RecommendedAction],
    [RuntimeCountStatus], [ReviewQuery], [TransformViewQuery], [SupportingTransformQuery]
FROM ('';

        INSERT dbo.RunCheck (RunId,CandidateId,SummaryView,DetailSql,MatchProbe,EvidenceQuery,PerInputRow,CheckName,CheckHint,ReviewDefinitionHash,MeasurementSql)
        SELECT @runIdLocal,c.CandidateId,c.SummaryView,c.DetailSql,c.MatchProbe,c.EvidenceQuery,c.PerInputRow,c.CheckName,c.CheckHint,c.ReviewDefinitionHash,
               @context + c.WithClause + NCHAR(10) + @projection + NCHAR(10) + c.SummaryBody + NCHAR(10)
               + N'') AS result WHERE [CandidateId] = N'' + CHAR(39) + REPLACE(c.CandidateId,CHAR(39),CHAR(39)+CHAR(39)) + CHAR(39) + N'';''
        FROM dbo.CheckCatalog c
        WHERE c.SourceDatabaseName=@SourceDatabaseName AND (@CandidateId IS NULL OR c.CandidateId=@CandidateId)
          AND (@TransformScriptId IS NULL OR EXISTS
            (SELECT 1 FROM dbo.CheckTransform t WHERE t.SourceDatabaseName=c.SourceDatabaseName
             AND t.CandidateId=c.CandidateId AND t.TransformScriptId=@TransformScriptId));
        IF @@ROWCOUNT=0 AND @CandidateId IS NOT NULL
            THROW 51000, N''The selected check is not registered in this scope.'', 1;
        INSERT dbo.RunCheckJoin(RunId,CandidateId,JoinNo,LeftInput,RightInput,CheckedSide,JoinCondition,LeftKeysSql,RightKeysSql)
        SELECT c.RunId,c.CandidateId,j.JoinNo,j.LeftInput,j.RightInput,j.CheckedSide,j.JoinCondition,j.LeftKeysSql,j.RightKeysSql
        FROM dbo.RunCheck c JOIN dbo.CheckJoin j ON j.CandidateId=c.CandidateId COLLATE Latin1_General_100_BIN2
        WHERE c.RunId=@runIdLocal AND j.SourceDatabaseName=@SourceDatabaseName;
        COMMIT TRANSACTION;

        -- The source batch returns the measurement. Persist its rows in MetaDQ separately.
        SELECT TOP (0)
            [DQView], [Issue], [FindingTitle], [FindingCategory], [OutputMode], [CandidateId],
            [CandidateKind], [Relationship], [RelationshipLabel], [ReferencingObject],
            [ReferencedObject], [CheckedObject], [SuspectSide], [SuspectObject], [LookupObject],
            [RelatedObject], [CorpusRelationship], [CorpusRelationshipPattern], [DominantPattern],
            [OutlierPattern], [TransformViews], [RowsReturned], [ResultRowCount], [FindingGroupCount],
            [TotalSuspectCount], [SuspectRowCount], [Explanation], [FindingExplanation],
            [EvidenceSummary], [EvidenceOccurrenceCount], [OutlierOccurrenceCount],
            [EvidenceTransformCount], [OutlierTransformCount], [EvidenceConsensusRatio],
            [DominantConsensusRatio], [EvidenceOutlierRatio], [OutlierRatio], [EvidenceQuality],
            [ConfidenceBand], [ConfidenceReason], [EvidenceDiversitySummary], [ConfidenceSummary],
            [DistinctTransformCount], [DistinctSourceTransformCount], [DistinctSourceObjectCount],
            [DistinctRelationshipPatternCount], [EffectiveTransformCount], [RecommendedAction],
            [RuntimeCountStatus], [ReviewQuery], [TransformViewQuery], [SupportingTransformQuery]
        INTO #measurement FROM dbo.FindingLog;

        DECLARE @measuredCandidateId nvarchar(256), @measurementSql nvarchar(max), @detail nvarchar(max);
        DECLARE check_cursor CURSOR LOCAL FAST_FORWARD FOR
            SELECT CandidateId,MeasurementSql,@context+DetailSql FROM dbo.RunCheck WHERE RunId=@runIdLocal ORDER BY CandidateId;

        OPEN check_cursor;
        FETCH NEXT FROM check_cursor INTO @measuredCandidateId, @measurementSql, @detail;
        WHILE @@FETCH_STATUS = 0
        BEGIN
            UPDATE [dbo].[RunCheck] SET [StartedAtUtc] = SYSUTCDATETIME()
            WHERE [RunId] = @runIdLocal AND [CandidateId] = @measuredCandidateId;

            BEGIN TRY
                BEGIN TRANSACTION;
                TRUNCATE TABLE #measurement;
                INSERT #measurement EXEC sys.sp_executesql @measurementSql;
                IF NOT EXISTS (SELECT 1 FROM #measurement)
                    THROW 51000, N''The check did not return its expected summary.'', 1;

                INSERT dbo.FindingLog (
                    [RunId], [DQView], [Issue], [FindingTitle], [FindingCategory], [OutputMode],
                    [CandidateId], [CandidateKind], [Relationship], [RelationshipLabel],
                    [ReferencingObject], [ReferencedObject], [CheckedObject], [SuspectSide],
                    [SuspectObject], [LookupObject], [RelatedObject], [CorpusRelationship],
                    [CorpusRelationshipPattern], [DominantPattern], [OutlierPattern], [TransformViews],
                    [GeneratedView], [RowsReturned], [ResultRowCount], [FindingGroupCount],
                    [TotalSuspectCount], [SuspectRowCount], [Explanation], [FindingExplanation],
                    [EvidenceSummary], [EvidenceOccurrenceCount], [OutlierOccurrenceCount],
                    [EvidenceTransformCount], [OutlierTransformCount], [EvidenceConsensusRatio],
                    [DominantConsensusRatio], [EvidenceOutlierRatio], [OutlierRatio], [EvidenceQuality],
                    [ConfidenceBand], [ConfidenceReason], [EvidenceDiversitySummary],
                    [ConfidenceSummary], [DistinctTransformCount], [DistinctSourceTransformCount],
                    [DistinctSourceObjectCount], [DistinctRelationshipPatternCount],
                    [EffectiveTransformCount], [RecommendedAction], [RuntimeCountStatus], [ReviewQuery],
                    [DetailQuery], [TransformViewQuery], [SupportingTransformQuery])
                SELECT
                    @runIdLocal, [DQView], [Issue], [FindingTitle], [FindingCategory], [OutputMode],
                    [CandidateId], [CandidateKind], [Relationship], [RelationshipLabel],
                    [ReferencingObject], [ReferencedObject], [CheckedObject], [SuspectSide],
                    [SuspectObject], [LookupObject], [RelatedObject], [CorpusRelationship],
                    [CorpusRelationshipPattern], [DominantPattern], [OutlierPattern], [TransformViews],
                    @measuredCandidateId, [RowsReturned], [ResultRowCount], [FindingGroupCount],
                    [TotalSuspectCount], [SuspectRowCount], [Explanation], [FindingExplanation],
                    [EvidenceSummary], [EvidenceOccurrenceCount], [OutlierOccurrenceCount],
                    [EvidenceTransformCount], [OutlierTransformCount], [EvidenceConsensusRatio],
                    [DominantConsensusRatio], [EvidenceOutlierRatio], [OutlierRatio], [EvidenceQuality],
                    [ConfidenceBand], [ConfidenceReason], [EvidenceDiversitySummary],
                    [ConfidenceSummary], [DistinctTransformCount], [DistinctSourceTransformCount],
                    [DistinctSourceObjectCount], [DistinctRelationshipPatternCount],
                    [EffectiveTransformCount], [RecommendedAction], [RuntimeCountStatus], CASE WHEN
                    [ReviewQuery] IS NOT NULL THEN @detail END, @detail, CASE WHEN
                    LEN([TransformViewQuery])>0 THEN @context+[TransformViewQuery] END, CASE WHEN
                    LEN([SupportingTransformQuery])>0 THEN @context+[SupportingTransformQuery] END
                FROM #measurement;

                UPDATE [dbo].[RunCheck] SET [CompletedAtUtc] = SYSUTCDATETIME()
                WHERE [RunId] = @runIdLocal AND [CandidateId] = @measuredCandidateId;
                COMMIT TRANSACTION;
            END TRY
            BEGIN CATCH
                IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
                UPDATE [dbo].[RunCheck]
                SET [CompletedAtUtc] = SYSUTCDATETIME(), [ErrorMessage] = ERROR_MESSAGE()
                WHERE [RunId] = @runIdLocal AND [CandidateId] = @measuredCandidateId;
            END CATCH;

            FETCH NEXT FROM check_cursor INTO @measuredCandidateId, @measurementSql, @detail;
        END;
        CLOSE check_cursor;
        DEALLOCATE check_cursor;

        UPDATE [dbo].[RunLog]
        SET [CompletedAtUtc] = SYSUTCDATETIME(),
            [Status] = CASE WHEN EXISTS (SELECT 1 FROM [dbo].[RunCheck] WHERE [RunId] = @runIdLocal AND [ErrorMessage] IS NOT NULL)
                            THEN N''CompletedWithErrors'' ELSE N''Completed'' END
        WHERE [RunId] = @runIdLocal;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        UPDATE [dbo].[RunLog]
        SET [CompletedAtUtc] = SYSUTCDATETIME(),
            [Status] = N''Failed'',
            [ErrorMessage] = ERROR_MESSAGE()
        WHERE [RunId] = @runIdLocal;
        THROW;
    END CATCH;

    IF @EmitResults = 0
        RETURN;

    SELECT
        r.[RunId],
        r.[SourceDatabaseName],
        r.[Status],
        SUM(CASE WHEN f.[RowsReturned] IS NULL THEN 0 ELSE f.[RowsReturned] END) AS [RowsReturned],
        SUM(CASE WHEN f.[RowsReturned] IS NULL THEN 0 ELSE f.[RowsReturned] END) AS [ResultRowCount],
        SUM(CASE WHEN f.[RowsReturned] IS NULL THEN 0 ELSE f.[RowsReturned] END) AS [FindingGroupCount],
        SUM(CASE WHEN f.[TotalSuspectCount] IS NULL THEN 0 ELSE f.[TotalSuspectCount] END) AS [TotalSuspectCount],
        SUM(CASE WHEN f.[TotalSuspectCount] IS NULL THEN 0 ELSE f.[TotalSuspectCount] END) AS [SuspectRowCount],
        (SELECT COUNT_BIG(*) FROM [dbo].[RunCheck] WHERE [RunId] = @runIdLocal AND [CompletedAtUtc] IS NOT NULL) AS [ChecksExecuted],
        (SELECT COUNT_BIG(*) FROM [dbo].[RunCheck] WHERE [RunId] = @runIdLocal AND [ErrorMessage] IS NOT NULL) AS [ChecksFailed],
        COUNT(f.[FindingId]) AS [FindingsExecuted],
        SUM(CASE WHEN f.[RowsReturned] IS NULL THEN 0 ELSE f.[RowsReturned] END) AS [RuntimeFindingGroupCount],
        SUM(CASE WHEN f.[TotalSuspectCount] IS NULL THEN 0 ELSE f.[TotalSuspectCount] END) AS [RuntimeSuspectRowCount]
    FROM [dbo].[RunLog] AS r
    LEFT JOIN [dbo].[FindingLog] AS f
      ON f.[RunId] = r.[RunId]
    WHERE r.[RunId] = @runIdLocal
    GROUP BY r.[RunId], r.[SourceDatabaseName], r.[Status];

    SELECT
        [DQView],
        [Issue],
        [FindingTitle],
        [FindingCategory],
        [OutputMode],
        [CandidateId],
        [CandidateKind],
        [Relationship],
        [RelationshipLabel],
        [ReferencingObject],
        [ReferencedObject],
        [CheckedObject],
        [SuspectSide],
        [SuspectObject],
        [LookupObject],
        [RelatedObject],
        [CorpusRelationship],
        [CorpusRelationshipPattern],
        [DominantPattern],
        [OutlierPattern],
        [RowsReturned],
        [ResultRowCount],
        [FindingGroupCount],
        [TotalSuspectCount],
        [SuspectRowCount],
        [Explanation],
        [FindingExplanation],
        [EvidenceSummary],
        [EvidenceOccurrenceCount],
        [OutlierOccurrenceCount],
        [EvidenceTransformCount],
        [OutlierTransformCount],
        [EvidenceConsensusRatio],
        [DominantConsensusRatio],
        [EvidenceOutlierRatio],
        [OutlierRatio],
        [EvidenceQuality],
        [ConfidenceBand],
        [ConfidenceReason],
        [EvidenceDiversitySummary],
        [ConfidenceSummary],
        [DistinctTransformCount],
        [DistinctSourceTransformCount],
        [DistinctSourceObjectCount],
        [DistinctRelationshipPatternCount],
        [EffectiveTransformCount],
        [RecommendedAction],
        [RuntimeCountStatus],
        [GeneratedView],
        [ReviewQuery],
        [DetailQuery],
        [TransformViewQuery],
        [SupportingTransformQuery]
    FROM [dbo].[FindingLog]
    WHERE [RunId] = @runIdLocal
      AND ([RowsReturned] > 0 OR [RowsReturned] IS NULL)
    ORDER BY CASE WHEN [RowsReturned] IS NULL THEN 1 ELSE 0 END, [RowsReturned] DESC, [DQView] ASC;
END;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER PROCEDURE [dbo].[Findings]
    @RunId bigint = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @RunId IS NULL
    BEGIN
        SELECT TOP (1) @RunId = [RunId]
        FROM [dbo].[RunLog]
        ORDER BY [RunId] DESC;
    END;

    IF @RunId IS NULL
    BEGIN
        SELECT
            CAST(NULL AS bigint) AS [RunId],
            CAST(NULL AS nvarchar(128)) AS [DQView],
            CAST(NULL AS nvarchar(128)) AS [Issue],
            CAST(NULL AS nvarchar(128)) AS [FindingTitle],
            CAST(NULL AS nvarchar(128)) AS [FindingCategory],
            CAST(NULL AS nvarchar(64)) AS [OutputMode],
            CAST(NULL AS nvarchar(256)) AS [CandidateId],
            CAST(NULL AS nvarchar(128)) AS [CandidateKind],
            CAST(NULL AS nvarchar(512)) AS [Relationship],
            CAST(NULL AS nvarchar(512)) AS [RelationshipLabel],
            CAST(NULL AS nvarchar(512)) AS [ReferencingObject],
            CAST(NULL AS nvarchar(512)) AS [ReferencedObject],
            CAST(NULL AS nvarchar(512)) AS [CheckedObject],
            CAST(NULL AS nvarchar(512)) AS [SuspectSide],
            CAST(NULL AS nvarchar(512)) AS [SuspectObject],
            CAST(NULL AS nvarchar(512)) AS [LookupObject],
            CAST(NULL AS nvarchar(512)) AS [RelatedObject],
            CAST(NULL AS nvarchar(512)) AS [CorpusRelationship],
            CAST(NULL AS nvarchar(max)) AS [CorpusRelationshipPattern],
            CAST(NULL AS nvarchar(max)) AS [DominantPattern],
            CAST(NULL AS nvarchar(max)) AS [OutlierPattern],
            CAST(NULL AS bigint) AS [RowsReturned],
            CAST(NULL AS bigint) AS [ResultRowCount],
            CAST(NULL AS bigint) AS [FindingGroupCount],
            CAST(NULL AS bigint) AS [TotalSuspectCount],
            CAST(NULL AS bigint) AS [SuspectRowCount],
            CAST(NULL AS nvarchar(max)) AS [Explanation],
            CAST(NULL AS nvarchar(max)) AS [FindingExplanation],
            CAST(NULL AS nvarchar(max)) AS [EvidenceSummary],
            CAST(NULL AS bigint) AS [EvidenceOccurrenceCount],
            CAST(NULL AS bigint) AS [OutlierOccurrenceCount],
            CAST(NULL AS bigint) AS [EvidenceTransformCount],
            CAST(NULL AS bigint) AS [OutlierTransformCount],
            CAST(NULL AS decimal(18,6)) AS [EvidenceConsensusRatio],
            CAST(NULL AS decimal(18,6)) AS [DominantConsensusRatio],
            CAST(NULL AS decimal(18,6)) AS [EvidenceOutlierRatio],
            CAST(NULL AS decimal(18,6)) AS [OutlierRatio],
            CAST(NULL AS nvarchar(16)) AS [EvidenceQuality],
            CAST(NULL AS nvarchar(16)) AS [ConfidenceBand],
            CAST(NULL AS nvarchar(max)) AS [ConfidenceReason],
            CAST(NULL AS nvarchar(max)) AS [EvidenceDiversitySummary],
            CAST(NULL AS nvarchar(max)) AS [ConfidenceSummary],
            CAST(NULL AS bigint) AS [DistinctTransformCount],
            CAST(NULL AS bigint) AS [DistinctSourceTransformCount],
            CAST(NULL AS bigint) AS [DistinctSourceObjectCount],
            CAST(NULL AS bigint) AS [DistinctRelationshipPatternCount],
            CAST(NULL AS bigint) AS [EffectiveTransformCount],
            CAST(NULL AS nvarchar(128)) AS [RecommendedAction],
            CAST(NULL AS nvarchar(64)) AS [RuntimeCountStatus],
            CAST(NULL AS nvarchar(512)) AS [GeneratedView],
            CAST(NULL AS nvarchar(max)) AS [ReviewQuery],
            CAST(NULL AS nvarchar(max)) AS [DetailQuery],
            CAST(NULL AS nvarchar(max)) AS [TransformViewQuery],
            CAST(NULL AS nvarchar(max)) AS [SupportingTransformQuery]
        WHERE 1 = 0;
        RETURN;
    END;

    SELECT
        [RunId],
        [DQView],
        [Issue],
        [FindingTitle],
        [FindingCategory],
        [OutputMode],
        [CandidateId],
        [CandidateKind],
        [Relationship],
        [RelationshipLabel],
        [ReferencingObject],
        [ReferencedObject],
        [CheckedObject],
        [SuspectSide],
        [SuspectObject],
        [LookupObject],
        [RelatedObject],
        [CorpusRelationship],
        [CorpusRelationshipPattern],
        [DominantPattern],
        [OutlierPattern],
        [RowsReturned],
        [ResultRowCount],
        [FindingGroupCount],
        [TotalSuspectCount],
        [SuspectRowCount],
        [Explanation],
        [FindingExplanation],
        [EvidenceSummary],
        [EvidenceOccurrenceCount],
        [OutlierOccurrenceCount],
        [EvidenceTransformCount],
        [OutlierTransformCount],
        [EvidenceConsensusRatio],
        [DominantConsensusRatio],
        [EvidenceOutlierRatio],
        [OutlierRatio],
        [EvidenceQuality],
        [ConfidenceBand],
        [ConfidenceReason],
        [EvidenceDiversitySummary],
        [ConfidenceSummary],
        [DistinctTransformCount],
        [DistinctSourceTransformCount],
        [DistinctSourceObjectCount],
        [DistinctRelationshipPatternCount],
        [EffectiveTransformCount],
        [RecommendedAction],
        [RuntimeCountStatus],
        [GeneratedView],
        [ReviewQuery],
        [DetailQuery],
        [TransformViewQuery],
        [SupportingTransformQuery]
    FROM [dbo].[FindingLog]
    WHERE [RunId] = @RunId
      AND ([RowsReturned] > 0 OR [RowsReturned] IS NULL)
    ORDER BY CASE WHEN [RowsReturned] IS NULL THEN 1 ELSE 0 END, [RowsReturned] DESC, [DQView] ASC;
END;
';
GO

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
