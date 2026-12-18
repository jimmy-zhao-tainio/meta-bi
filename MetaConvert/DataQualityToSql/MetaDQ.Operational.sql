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
IF COL_LENGTH(N''dbo.RunCheck'', N''TimeoutSeconds'') IS NULL
    ALTER TABLE dbo.RunCheck ADD TimeoutSeconds int NULL CHECK (TimeoutSeconds > 0);
IF COL_LENGTH(N''dbo.RunLog'', N''SkippedChecks'') IS NULL
    ALTER TABLE dbo.RunLog ADD SkippedChecks int NOT NULL DEFAULT (0);

-- A paused check has no execution in this run. Keep the actual timeout that
-- caused the skip, including its original ID if discovery renumbered checks.
IF OBJECT_ID(N''dbo.RunCheckSkip'', N''U'') IS NULL
    CREATE TABLE dbo.RunCheckSkip (
        RunId bigint NOT NULL REFERENCES dbo.RunLog(RunId),
        CandidateId nvarchar(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
        TimeoutRunId bigint NOT NULL, TimeoutCandidateId nvarchar(256) NOT NULL,
        PRIMARY KEY (RunId,CandidateId),
        FOREIGN KEY (TimeoutRunId,TimeoutCandidateId) REFERENCES dbo.RunCheck(RunId,CandidateId));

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
        [ReviewId] bigint IDENTITY NOT NULL,
        [RunId] bigint NOT NULL,
        [CandidateId] nvarchar(256) NOT NULL,
        [TransformNo] int NULL,
        [ReviewedBy] sysname NOT NULL,
        [ReviewedAtUtc] datetime2(3) NOT NULL CONSTRAINT [DF_dbo_FindingReview_ReviewedAtUtc] DEFAULT (SYSUTCDATETIME()),
        [Reason] nvarchar(1000) NULL,
        CONSTRAINT [PK_dbo_FindingReview] PRIMARY KEY NONCLUSTERED ([ReviewId]),
        CONSTRAINT [UQ_dbo_FindingReview_Placement] UNIQUE CLUSTERED ([RunId], [CandidateId], [TransformNo]),
        CONSTRAINT [FK_dbo_FindingReview_RunCheck] FOREIGN KEY ([RunId], [CandidateId]) REFERENCES [dbo].[RunCheck] ([RunId], [CandidateId])
    );
END
ELSE IF COL_LENGTH(N''dbo.FindingReview'', N''TransformNo'') IS NULL
BEGIN
    -- Scoped reviews take their placement from RunLog. A whole-source result
    -- can have a separate decision for each transform in its saved assessment.
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
    ALTER TABLE dbo.FindingReview DROP CONSTRAINT PK_dbo_FindingReview;
    ALTER TABLE dbo.FindingReview ADD ReviewId bigint IDENTITY NOT NULL, TransformNo int NULL;
    EXEC sys.sp_executesql N''ALTER TABLE dbo.FindingReview ADD
        CONSTRAINT PK_dbo_FindingReview PRIMARY KEY NONCLUSTERED (ReviewId),
        CONSTRAINT UQ_dbo_FindingReview_Placement UNIQUE CLUSTERED (RunId, CandidateId, TransformNo);'';
    COMMIT TRANSACTION;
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
            (N''Generated measurement'',N''Generated pattern review'',N''Cannot generate'',N''Outside generation scope'',N''No SQL produced'')), Reason nvarchar(max) NULL,
        Rationale nvarchar(max) NULL, Assumptions nvarchar(max) NULL, PRIMARY KEY(AssessmentId,CandidateNo));
    CREATE TABLE dbo.AssessmentPlacement (
        AssessmentId bigint NOT NULL, CandidateNo int NOT NULL, TransformNo int NOT NULL,
        PRIMARY KEY(AssessmentId,CandidateNo,TransformNo),
        FOREIGN KEY(AssessmentId,CandidateNo) REFERENCES dbo.AssessmentCandidate,
        FOREIGN KEY(AssessmentId,TransformNo) REFERENCES dbo.AssessmentTransform);
END
ELSE
BEGIN
    -- Older stores have an unnamed column check. Keep its saved outcomes valid
    -- while allowing an explicit family selection to exclude checks.
    DECLARE @candidateTable int = OBJECT_ID(N''dbo.AssessmentCandidate'', N''U'');
    DECLARE @previousCheck sysname = (
        SELECT name FROM sys.check_constraints
        WHERE parent_object_id = @candidateTable AND is_system_named = 1
          AND parent_column_id = COLUMNPROPERTY(@candidateTable, N''GenerationOutcome'', ''ColumnId'')
          AND definition LIKE N''%Awaiting promotion%''
          AND definition NOT LIKE N''%Outside generation scope%'');
    IF @previousCheck IS NOT NULL
    BEGIN
        DECLARE @dropCheck nvarchar(512) = N''ALTER TABLE dbo.AssessmentCandidate DROP CONSTRAINT '' + QUOTENAME(@previousCheck);
        EXEC sys.sp_executesql @dropCheck;
        ALTER TABLE dbo.AssessmentCandidate WITH CHECK ADD CONSTRAINT CK_AssessmentCandidate_GenerationOutcome
            CHECK (GenerationOutcome IN (N''Generated measurement'', N''Generated pattern review'', N''Cannot generate'',
                N''Outside generation scope'', N''No SQL produced'', N''Awaiting promotion''));
    END;
END;
IF COL_LENGTH(N''dbo.AssessmentCandidate'',N''ReviewDefinitionHash'') IS NULL
    ALTER TABLE dbo.AssessmentCandidate ADD ReviewDefinitionHash binary(32) NULL;
IF COL_LENGTH(N''dbo.CheckSource'',N''AssessmentId'') IS NULL
    ALTER TABLE dbo.CheckSource ADD AssessmentId bigint NULL, FOREIGN KEY(SourceDatabaseName,AssessmentId) REFERENCES dbo.Assessment(SourceDatabaseName,AssessmentId);
IF COL_LENGTH(N''dbo.RunLog'',N''AssessmentId'') IS NULL
    ALTER TABLE dbo.RunLog ADD AssessmentId bigint NULL, FOREIGN KEY(SourceDatabaseName,AssessmentId) REFERENCES dbo.Assessment(SourceDatabaseName,AssessmentId);
IF COL_LENGTH(N''dbo.RunLog'',N''SupersededAtFinish'') IS NULL
    ALTER TABLE dbo.RunLog ADD SupersededAtFinish bit NOT NULL DEFAULT(0);
-- Registration selects the next plan. Only a finished whole-source run can
-- replace the report. Seed an existing installation before registering a new pack.
IF COL_LENGTH(N''dbo.CheckSource'',N''PublishedRunId'') IS NULL
BEGIN
    ALTER TABLE dbo.CheckSource ADD PublishedRunId bigint NULL REFERENCES dbo.RunLog;
    EXEC sys.sp_executesql N''
        UPDATE s SET PublishedRunId=lastRun.RunId
        FROM dbo.CheckSource s CROSS APPLY (
            SELECT TOP (1) r.RunId FROM dbo.RunLog r
            WHERE r.SourceDatabaseName=s.SourceDatabaseName AND r.AssessmentId=s.AssessmentId
                AND r.TransformScriptId IS NULL AND r.TransformName IS NULL AND r.RequestedCandidateId IS NULL
                AND r.CompletedAtUtc IS NOT NULL AND r.Status IN (N''''Completed'''',N''''CompletedWithErrors'''')
            ORDER BY r.RunId DESC
        ) lastRun;'';
END;
IF COL_LENGTH(N''dbo.RunCheck'',N''CheckedRows'') IS NULL
    ALTER TABLE dbo.RunCheck ADD CheckedRows bigint NULL;
IF OBJECT_ID(N''dbo.AssessmentRule'', N''U'') IS NULL
    CREATE TABLE dbo.AssessmentRule (
        AssessmentId bigint NOT NULL, CandidateNo int NOT NULL,
        CandidateId nvarchar(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
        ObjectName nvarchar(517) NOT NULL, Expectation nvarchar(max) NOT NULL, IsUniqueKey bit NOT NULL,
        WarningRows bigint NULL, WarningPercent decimal(9,6) NULL,
        CriticalRows bigint NULL, CriticalPercent decimal(9,6) NULL,
        PRIMARY KEY (AssessmentId,CandidateId),
        FOREIGN KEY (AssessmentId,CandidateNo) REFERENCES dbo.AssessmentCandidate);
IF OBJECT_ID(N''dbo.AssessmentCountRule'', N''U'') IS NULL
    CREATE TABLE dbo.AssessmentCountRule (
        AssessmentId bigint NOT NULL, CandidateId nvarchar(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
        ReferenceKind nvarchar(20) NOT NULL CHECK (ReferenceKind IN (N''PreviousRefresh'',N''PreviousRun'',N''InitialCount'')),
        CheckGrowth bit NOT NULL, CheckShrinkage bit NOT NULL, CHECK (CheckGrowth=1 OR CheckShrinkage=1),
        PRIMARY KEY (AssessmentId,CandidateId),
        FOREIGN KEY (AssessmentId,CandidateId) REFERENCES dbo.AssessmentRule);
IF OBJECT_ID(N''dbo.TableObservation'', N''U'') IS NULL
    CREATE TABLE dbo.TableObservation (
        RunId bigint NOT NULL, CandidateId nvarchar(256) NOT NULL,
        ReferenceRunId bigint NULL, ObservedRows bigint NOT NULL CHECK (ObservedRows>=0),
        ContentHash binary(32) NULL,
        PRIMARY KEY (RunId,CandidateId),
        FOREIGN KEY (RunId,CandidateId) REFERENCES dbo.RunCheck,
        FOREIGN KEY (ReferenceRunId,CandidateId) REFERENCES dbo.TableObservation,
        INDEX IX_TableObservation_Candidate (CandidateId,RunId DESC));
-- A table keeps its identity across deployments until it leaves the selected schema.
-- Retiring it or unregistering its database must not delete its measurements.
IF OBJECT_ID(N''dbo.MonitoredTable'', N''U'') IS NULL
BEGIN
    CREATE TABLE dbo.MonitoredTable (
        TableId bigint IDENTITY PRIMARY KEY,
        SourceDatabaseName sysname NOT NULL,
        SchemaName sysname COLLATE Latin1_General_100_BIN2 NOT NULL,
        TableName sysname COLLATE Latin1_General_100_BIN2 NOT NULL,
        Active bit NOT NULL);
    CREATE UNIQUE INDEX IX_MonitoredTable_Current ON dbo.MonitoredTable(SourceDatabaseName,SchemaName,TableName)
        WHERE Active=1;
END;
IF OBJECT_ID(N''dbo.TableRowCount'', N''U'') IS NULL
    CREATE TABLE dbo.TableRowCount (
        RunId bigint NOT NULL REFERENCES dbo.RunLog,
        TableId bigint NOT NULL REFERENCES dbo.MonitoredTable,
        EstimatedRows bigint NULL CHECK (EstimatedRows>=0),
        PRIMARY KEY(RunId,TableId),
        INDEX IX_TableRowCount_Table (TableId,RunId) INCLUDE (EstimatedRows));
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
CREATE OR ALTER VIEW dbo.TableChanges AS
SELECT l.SourceDatabaseName, s.RunId, s.CandidateId, c.CheckName AS RuleName, b.ObjectName AS RuleObject,
       c.CompletedAtUtc AS CheckedAtUtc, s.ReferenceRunId, ref.ObservedRows AS ReferenceRows, s.ObservedRows,
       CONVERT(bit,CASE WHEN s.ContentHash IS NULL THEN 1 ELSE 0 END) AS IsEstimate,
       d.RowDelta, CONVERT(decimal(28,6), CONVERT(decimal(28,6),d.RowDelta)*100/NULLIF(ref.ObservedRows,0)) AS ChangePercent,
       d.ContentChanged,policy.ReferenceKind,policy.CheckGrowth,policy.CheckShrinkage,
       CASE WHEN d.ContentChanged=1 THEN N''Critical''
            WHEN (d.RowDelta>0 AND policy.CheckGrowth=1) OR (d.RowDelta<0 AND policy.CheckShrinkage=1) THEN CASE
                WHEN ABS(d.RowDelta)>=b.CriticalRows OR CONVERT(decimal(21,0),ABS(d.RowDelta))*100>=ref.ObservedRows*b.CriticalPercent THEN N''Critical''
                WHEN ABS(d.RowDelta)>=b.WarningRows OR CONVERT(decimal(21,0),ABS(d.RowDelta))*100>=ref.ObservedRows*b.WarningPercent THEN N''Warning''
            END END AS AlarmLevel
FROM dbo.TableObservation s JOIN dbo.RunLog l ON l.RunId=s.RunId
JOIN dbo.RunCheck c ON c.RunId=s.RunId AND c.CandidateId=s.CandidateId
JOIN dbo.AssessmentRule b ON b.AssessmentId=l.AssessmentId AND b.CandidateId=s.CandidateId COLLATE Latin1_General_100_BIN2
LEFT JOIN dbo.AssessmentCountRule policy ON policy.AssessmentId=b.AssessmentId AND policy.CandidateId=b.CandidateId
LEFT JOIN dbo.TableObservation ref ON ref.RunId=s.ReferenceRunId AND ref.CandidateId=s.CandidateId
CROSS APPLY (VALUES (s.ObservedRows-ref.ObservedRows, CONVERT(bit,
    CASE WHEN s.ContentHash IS NOT NULL AND ref.RunId IS NOT NULL THEN
        CASE WHEN s.ContentHash<>ref.ContentHash OR s.ObservedRows<>ref.ObservedRows THEN 1 ELSE 0 END
    END))) d(RowDelta,ContentChanged);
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
            ELSE COALESCE(f.[FindingTitle],t.RuleName)
       END AS [FindingTitle],
       result.Outcome,
       CASE WHEN review.ReviewedAtUtc IS NOT NULL THEN review.Disposition
            WHEN result.Outcome IN (N''Transform pattern identified'',N''Suspect rows found'',N''Table changed'') THEN N''Awaiting review''
            ELSE N''Not applicable'' END AS ReviewDisposition,
       f.[CheckedRelationship], f.[Transforms], f.[FindingGroups], f.[SuspectRows],
       COALESCE(c.[ErrorMessage], f.[Explanation]) AS [Explanation],
       c.[CompletedAtUtc] AS [CheckedAtUtc], review.[ReviewedAtUtc], review.[ReviewedBy], review.[Reason] AS [ReviewReason],
       b.ObjectName AS RuleObject, b.Expectation, c.CheckedRows, b.IsUniqueKey,
       b.WarningRows,b.WarningPercent,b.CriticalRows,b.CriticalPercent,
       CONVERT(decimal(9,6), CONVERT(decimal(28,6),f.SuspectRows)*100/NULLIF(c.CheckedRows,0)) AS ViolationPercent,
       t.RunId AS ObservationRunId, t.ReferenceRunId,t.ReferenceRows,t.ObservedRows,t.IsEstimate,t.RowDelta,t.ChangePercent,t.ContentChanged,
       CASE WHEN t.RunId IS NOT NULL THEN t.AlarmLevel
            WHEN b.CandidateId IS NOT NULL AND f.SuspectRows>0 THEN CASE
           WHEN f.SuspectRows>=b.CriticalRows OR CONVERT(decimal(21,0),f.SuspectRows)*100>=c.CheckedRows*b.CriticalPercent THEN N''Critical''
           WHEN f.SuspectRows>=b.WarningRows OR CONVERT(decimal(21,0),f.SuspectRows)*100>=c.CheckedRows*b.WarningPercent THEN N''Warning''
       END END AS AlarmLevel
FROM [dbo].[RunLog] AS r
JOIN [dbo].[RunCheck] AS c ON c.[RunId] = r.[RunId]
LEFT JOIN dbo.AssessmentRule b ON b.AssessmentId=r.AssessmentId AND b.CandidateId=c.CandidateId COLLATE Latin1_General_100_BIN2
LEFT JOIN dbo.TableChanges t ON t.RunId=c.RunId AND t.CandidateId=c.CandidateId
LEFT JOIN [dbo].[FindingReview] AS review ON review.[RunId] = c.[RunId] AND review.[CandidateId] = c.[CandidateId]
    AND review.TransformNo IS NULL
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
CROSS APPLY (VALUES (CASE WHEN c.TimeoutSeconds IS NOT NULL THEN N''Timed out''
    WHEN c.ErrorMessage IS NOT NULL THEN N''Execution error''
    WHEN c.CompletedAtUtc IS NULL AND r.Status <> N''Running'' THEN N''Run interrupted''
    WHEN c.CompletedAtUtc IS NULL AND c.StartedAtUtc IS NULL THEN N''Waiting to run''
    WHEN c.CompletedAtUtc IS NULL THEN N''Running''
    WHEN t.AlarmLevel IS NOT NULL THEN N''Table changed''
    WHEN t.RunId IS NOT NULL AND t.ReferenceRunId IS NULL THEN N''Baseline recorded''
    WHEN t.IsEstimate=1 THEN N''Within limits''
    WHEN t.ContentChanged=0 THEN N''Unchanged''
    WHEN c.CheckedRows=0 THEN N''No rows to check''
    WHEN f.OutputMode=N''SemanticReviewFinding'' THEN N''Transform pattern identified''
    WHEN f.FindingGroups>0 THEN N''Suspect rows found''
    WHEN f.FindingGroups=0 THEN N''No suspect rows''
    ELSE N''Measurement unavailable'' END)) result(Outcome);
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.RuleMeasurements AS
SELECT SourceDatabaseName,AssessmentId,RunId,CandidateId,FindingTitle AS RuleName,RuleObject,Expectation,CheckedAtUtc,
       CheckedRows,SuspectRows AS ViolatingRows,ViolationPercent,
       CASE WHEN IsUniqueKey=1 THEN FindingGroups END AS RepeatedKeys,
       CASE WHEN IsUniqueKey=1 THEN SuspectRows-FindingGroups END AS ExcessRows,
       WarningRows,WarningPercent,CriticalRows,CriticalPercent,AlarmLevel,
       ReferenceRunId,ReferenceRows,ObservedRows,IsEstimate,RowDelta,ChangePercent,ContentChanged
FROM dbo.CheckReview WHERE RuleObject IS NOT NULL AND (SuspectRows IS NOT NULL OR ObservationRunId IS NOT NULL);
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.ReviewDetails AS
SELECT r.*, c.CheckName,
        CASE
            WHEN r.ReviewedAtUtc IS NOT NULL THEN CONCAT_WS(N'' '', CONCAT(r.ReviewDisposition,N''.''), r.ReviewReason COLLATE DATABASE_DEFAULT)
            WHEN r.Outcome = N''Timed out'' THEN r.Explanation
            WHEN r.Outcome = N''Execution error'' THEN N''The SQL check failed. Open the error before relying on it.''
            WHEN r.Outcome = N''Measurement unavailable'' THEN N''The saved check has no measurement or pattern evidence.''
            WHEN observation.Text IS NOT NULL THEN observation.Text
            ELSE CONCAT_WS(N'' '', N''Not yet checked.'', c.CheckHint)
        END AS [Why look], observation.Text AS [Saved observation],
        CASE WHEN r.IsEstimate=0 THEN N''Critical on any change'' ELSE NULLIF(CONCAT_WS(N''. '',
            CASE WHEN r.WarningRows IS NOT NULL THEN CONCAT(N''Warning at '',r.WarningRows, CASE WHEN r.WarningRows=1 THEN N'' row'' ELSE N'' rows'' END)
                 WHEN r.WarningPercent IS NOT NULL THEN CONCAT(N''Warning at '',FORMAT(r.WarningPercent,''0.######'',''en-US''),N''%'') END,
            CASE WHEN r.CriticalRows IS NOT NULL THEN CONCAT(N''Critical at '',r.CriticalRows, CASE WHEN r.CriticalRows=1 THEN N'' row'' ELSE N'' rows'' END)
                 WHEN r.CriticalPercent IS NOT NULL THEN CONCAT(N''Critical at '',FORMAT(r.CriticalPercent,''0.######'',''en-US''),N''%'') END),N'''') END AS Thresholds
FROM dbo.CheckReview r JOIN dbo.RunCheck c ON c.RunId=r.RunId AND c.CandidateId=r.CandidateId
CROSS APPLY (VALUES (CASE
    WHEN r.ObservationRunId IS NOT NULL AND r.ReferenceRunId IS NULL THEN
        CONCAT(N''Baseline recorded with '',r.ObservedRows,CASE WHEN r.IsEstimate=1 THEN N'' estimated'' END,N'' rows.'')
    WHEN r.IsEstimate=1 AND r.RowDelta=0 THEN CONCAT(N''Estimated row count unchanged at '',r.ObservedRows,N'' since run '',r.ReferenceRunId,N''.'')
    WHEN r.IsEstimate=1 THEN CONCAT(N''Estimated rows changed from '',r.ReferenceRows,N'' to '',r.ObservedRows,
        N'' ('',CASE WHEN r.RowDelta>0 THEN N''+'' END,r.RowDelta,
        CASE WHEN r.ChangePercent IS NOT NULL THEN CONCAT(N'', '',FORMAT(r.ChangePercent,''0.######'',''en-US''),N''%'') END,
        N'') since run '',r.ReferenceRunId,N''.'')
    WHEN r.IsEstimate=0 THEN CONCAT(
        CASE WHEN r.ContentChanged=1 THEN N''Table differs from baseline run '' ELSE N''Table matches baseline run '' END,
        r.ReferenceRunId,N''. '',CASE WHEN r.RowDelta=0 THEN CONCAT(N''Row count unchanged at '',r.ObservedRows,N''.'')
            ELSE CONCAT(N''Row count changed from '',r.ReferenceRows,N'' to '',r.ObservedRows,N''.'') END)
    WHEN r.RuleObject IS NOT NULL AND r.CheckedRows IS NULL AND r.SuspectRows IS NOT NULL
        THEN CONCAT(N''The query returned '',r.SuspectRows,CASE WHEN r.SuspectRows=1 THEN N'' violating row.'' ELSE N'' violating rows.'' END)
    WHEN r.CheckedRows=0 THEN N''No rows met the rule conditions. No percentage or alarm was calculated.''
    WHEN r.CheckedRows IS NOT NULL THEN CONCAT(r.SuspectRows,N'' of '',r.CheckedRows,
        CASE WHEN r.CheckedRows=1 THEN N'' row violated the rule'' ELSE N'' rows violated the rule'' END,
        CASE WHEN r.WarningPercent IS NOT NULL OR r.CriticalPercent IS NOT NULL
             THEN CONCAT(N'' ('',FORMAT(r.ViolationPercent,''0.######'',''en-US''),N''%)'') END,N''.'',
        CASE WHEN r.IsUniqueKey=1 THEN CONCAT(N'' Repeated keys: '',r.FindingGroups,N''. Excess rows: '',r.SuspectRows-r.FindingGroups,N''.'') END)
    ELSE CASE r.Outcome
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
END END)) observation(Text);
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
           originalResult.CheckNo, placement.TransformScriptId AS ReviewTransformScriptId
    FROM dbo.RunLog measured
    JOIN dbo.RunCheck currentCheck ON currentCheck.RunId=measured.RunId
    JOIN dbo.RunLog original ON original.SourceDatabaseName=measured.SourceDatabaseName
    JOIN dbo.FindingReview review ON review.RunId=original.RunId
    LEFT JOIN dbo.AssessmentTransform placement ON placement.AssessmentId=original.AssessmentId AND placement.TransformNo=review.TransformNo
    CROSS APPLY (VALUES (
        COALESCE(placement.TransformScriptId,original.TransformScriptId COLLATE Latin1_General_100_BIN2),
        COALESCE(placement.[Transform],original.TransformName COLLATE Latin1_General_100_BIN2)
    )) reviewed(TransformScriptId,TransformName)
    JOIN dbo.RunCheck reviewedCheck ON reviewedCheck.RunId=review.RunId AND reviewedCheck.CandidateId=review.CandidateId
    JOIN dbo.CheckReview originalResult ON originalResult.RunId=review.RunId AND originalResult.CandidateId=review.CandidateId
    WHERE measured.RunId=@RunId AND currentCheck.CandidateId COLLATE Latin1_General_100_BIN2=@CandidateId COLLATE Latin1_General_100_BIN2
      AND (
        -- Business rules are scoped to a source and never borrow a transform placement.
        (@TransformScriptId IS NULL AND review.TransformNo IS NULL AND originalResult.RuleObject IS NOT NULL
         AND currentCheck.CandidateId=review.CandidateId
         AND currentCheck.ReviewDefinitionHash=reviewedCheck.ReviewDefinitionHash
         -- A retry is the same change only while the reference, observed
         -- count and (for fixed tables) content remain the same.
         AND (originalResult.ObservationRunId IS NULL OR original.RunId=measured.RunId OR
             (original.RunId<measured.RunId AND EXISTS (
                 SELECT 1 FROM dbo.TableObservation reviewedTable
                 JOIN dbo.TableObservation currentTable ON currentTable.CandidateId=reviewedTable.CandidateId
                     AND currentTable.ReferenceRunId=reviewedTable.ReferenceRunId
                     AND currentTable.ObservedRows=reviewedTable.ObservedRows
                     AND (currentTable.ContentHash=reviewedTable.ContentHash
                          OR (currentTable.ContentHash IS NULL AND reviewedTable.ContentHash IS NULL))
                 WHERE reviewedTable.RunId=original.RunId AND reviewedTable.CandidateId=review.CandidateId
                   AND currentTable.RunId=measured.RunId
                   AND NOT EXISTS (SELECT 1 FROM dbo.TableObservation intervening
                       WHERE intervening.CandidateId=reviewedTable.CandidateId
                         AND intervening.ReferenceRunId=reviewedTable.ReferenceRunId
                         AND intervening.RunId>original.RunId AND intervening.RunId<measured.RunId
                         AND (intervening.ObservedRows<>reviewedTable.ObservedRows
                              OR intervening.ContentHash<>reviewedTable.ContentHash)))))
         AND EXISTS (SELECT 1 FROM dbo.AssessmentRule b WHERE b.AssessmentId=measured.AssessmentId
                     AND b.CandidateId=currentCheck.CandidateId COLLATE Latin1_General_100_BIN2))
        OR
        (@TransformScriptId IS NOT NULL AND @TransformName IS NOT NULL
      AND reviewed.TransformScriptId IS NOT NULL
      AND (
          ((measured.AssessmentId=original.AssessmentId OR (measured.AssessmentId IS NULL AND original.AssessmentId IS NULL))
           AND reviewed.TransformScriptId=@TransformScriptId COLLATE Latin1_General_100_BIN2)
          OR
          (measured.AssessmentId<>original.AssessmentId
           AND reviewed.TransformName=@TransformName COLLATE Latin1_General_100_BIN2
           AND EXISTS (
               SELECT 1 FROM dbo.CandidateCoverage p
               WHERE p.AssessmentId=measured.AssessmentId AND p.CandidateId=currentCheck.CandidateId COLLATE Latin1_General_100_BIN2
                 AND p.TransformScriptId=@TransformScriptId COLLATE Latin1_General_100_BIN2
                 AND p.[Transform]=@TransformName COLLATE Latin1_General_100_BIN2)
           AND EXISTS (
               SELECT 1 FROM dbo.CandidateCoverage p
               WHERE p.AssessmentId=original.AssessmentId AND p.CandidateId=review.CandidateId COLLATE Latin1_General_100_BIN2
                 AND p.TransformScriptId=reviewed.TransformScriptId
                 AND p.[Transform]=@TransformName COLLATE Latin1_General_100_BIN2)
           AND NOT EXISTS (
               SELECT 1 FROM dbo.AssessmentTransform t
               WHERE t.[Transform]=@TransformName COLLATE Latin1_General_100_BIN2
                 AND ((t.AssessmentId=measured.AssessmentId AND t.TransformScriptId<>@TransformScriptId COLLATE Latin1_General_100_BIN2)
                   OR (t.AssessmentId=original.AssessmentId AND t.TransformScriptId<>reviewed.TransformScriptId))))
        ))
      )
      AND (
          -- The decision can always be read on its own saved result. Carrying
          -- it to a different result requires an unambiguous definition match.
          (review.RunId=measured.RunId AND review.CandidateId=currentCheck.CandidateId)
          OR (
              (currentCheck.ReviewDefinitionHash=reviewedCheck.ReviewDefinitionHash
               OR ((currentCheck.ReviewDefinitionHash IS NULL OR reviewedCheck.ReviewDefinitionHash IS NULL)
                  AND DATALENGTH(currentCheck.DetailSql)>0
                  AND CONVERT(varbinary(max),currentCheck.DetailSql)=CONVERT(varbinary(max),reviewedCheck.DetailSql)
                  AND currentCheck.PerInputRow=reviewedCheck.PerInputRow
                  AND EXISTS (
                      SELECT 1 FROM dbo.FindingLog evidence
                      WHERE evidence.RunId=measured.RunId AND evidence.CandidateId=currentCheck.CandidateId
                        AND evidence.CandidateKind=originalResult.CandidateKind AND evidence.OutputMode=originalResult.OutputMode)))
              AND NOT EXISTS (
                  SELECT 1 FROM dbo.AssessmentCandidate c
                  JOIN dbo.AssessmentPlacement p ON p.AssessmentId=c.AssessmentId AND p.CandidateNo=c.CandidateNo
                  JOIN dbo.AssessmentTransform t ON t.AssessmentId=p.AssessmentId AND t.TransformNo=p.TransformNo
                  WHERE (c.AssessmentId=measured.AssessmentId AND t.TransformScriptId=@TransformScriptId COLLATE Latin1_General_100_BIN2
                         AND c.ReviewDefinitionHash=currentCheck.ReviewDefinitionHash AND c.CandidateId<>currentCheck.CandidateId COLLATE Latin1_General_100_BIN2)
                     OR (c.AssessmentId=original.AssessmentId AND t.TransformScriptId=reviewed.TransformScriptId
                         AND c.ReviewDefinitionHash=reviewedCheck.ReviewDefinitionHash AND c.CandidateId<>review.CandidateId COLLATE Latin1_General_100_BIN2))
          )
      )
    ORDER BY review.ReviewedAtUtc DESC, review.RunId DESC, review.CandidateId
);
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N''dbo.RunCheck'') AND name=N''IX_RunCheck_Timeout'')
    CREATE INDEX IX_RunCheck_Timeout ON dbo.RunCheck(CandidateId,RunId DESC)
        INCLUDE (ReviewDefinitionHash, TimeoutSeconds, CompletedAtUtc) WHERE TimeoutSeconds IS NOT NULL;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW dbo.TimedOutChecks AS
-- A timeout belongs to the executable check, even when several transforms use it.
-- Discovery can renumber checks. Match a different ID only when the definition
-- identifies one check in both the saved assessment and the current catalog.
WITH attempts AS (
    SELECT c.SourceDatabaseName,c.CandidateId,h.CandidateId AS SavedCandidateId,
           h.RunId,h.TimeoutSeconds,h.CompletedAtUtc,h.ErrorMessage
    FROM dbo.RunCheck h JOIN dbo.RunLog r ON r.RunId=h.RunId
    JOIN dbo.CheckSource s ON s.SourceDatabaseName=r.SourceDatabaseName
    JOIN dbo.CheckCatalog c ON c.SourceDatabaseName=s.SourceDatabaseName AND c.ReviewDefinitionHash=h.ReviewDefinitionHash
    WHERE h.CandidateId COLLATE Latin1_General_100_BIN2=c.CandidateId OR (
        r.AssessmentId<>s.AssessmentId
        AND h.CandidateId COLLATE Latin1_General_100_BIN2=(
            SELECT MIN(a.CandidateId) FROM dbo.AssessmentCandidate a
            WHERE a.AssessmentId=r.AssessmentId AND a.ReviewDefinitionHash=h.ReviewDefinitionHash
            HAVING COUNT(*)=1)
        AND NOT EXISTS (SELECT 1 FROM dbo.CheckCatalog other
            WHERE other.SourceDatabaseName=c.SourceDatabaseName AND other.ReviewDefinitionHash=c.ReviewDefinitionHash
              AND other.CandidateId<>c.CandidateId))
    UNION ALL
    SELECT c.SourceDatabaseName,c.CandidateId,h.CandidateId,h.RunId,h.TimeoutSeconds,h.CompletedAtUtc,h.ErrorMessage
    FROM dbo.RunCheck h JOIN dbo.RunLog r ON r.RunId=h.RunId
    JOIN dbo.CheckCatalog c ON c.SourceDatabaseName=r.SourceDatabaseName
        AND c.CandidateId=h.CandidateId COLLATE Latin1_General_100_BIN2
    WHERE h.ReviewDefinitionHash IS NULL AND c.ReviewDefinitionHash IS NULL
      AND CONVERT(varbinary(max),h.DetailSql)=CONVERT(varbinary(max),c.DetailSql)
), timeouts AS (
    SELECT *, ROW_NUMBER() OVER (PARTITION BY SourceDatabaseName,CandidateId ORDER BY RunId DESC) AS AttemptNo
    FROM attempts WHERE TimeoutSeconds IS NOT NULL
)
SELECT t.SourceDatabaseName,t.CandidateId,t.RunId,t.TimeoutSeconds,t.CompletedAtUtc AS CheckedAtUtc,
       (SELECT COUNT_BIG(*) FROM dbo.RunCheck x WHERE x.RunId=t.RunId AND x.CandidateId<=t.SavedCandidateId) AS CheckNo,
       t.SavedCandidateId
FROM timeouts t
WHERE t.AttemptNo=1 AND NOT EXISTS (
    SELECT 1 FROM attempts h
    WHERE h.SourceDatabaseName=t.SourceDatabaseName AND h.CandidateId=t.CandidateId
      AND h.RunId>t.RunId AND h.CompletedAtUtc IS NOT NULL
      AND h.TimeoutSeconds IS NULL AND h.ErrorMessage IS NULL
);
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER PROCEDURE dbo.StartCheckRun
    @SourceDatabaseName sysname,
    @RunId bigint = NULL OUTPUT,
    @TransformScriptId nvarchar(512) = NULL,
    @Transform nvarchar(512) = NULL,
    @CandidateId nvarchar(256) = NULL,
    @RetryTimedOut bit = 0,
    @EmitPlan bit = 1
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

    IF @RetryTimedOut=1 AND @CandidateId IS NULL
        THROW 51000, N''Select one check to retry.'', 1;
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
        IF @Transform IS NOT NULL AND @TransformScriptId IS NOT NULL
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
        SET @RunId = SCOPE_IDENTITY();

        -- Freeze membership under the same registration lock as the check plan.
        -- A missing observation is a gap, never evidence of an empty table.
        IF @CandidateId IS NULL AND @TransformScriptId IS NULL
            INSERT dbo.TableRowCount(RunId,TableId)
                SELECT @RunId,TableId FROM dbo.MonitoredTable
                WHERE SourceDatabaseName=@SourceDatabaseName AND Active=1;

        DECLARE @selected TABLE (CandidateId nvarchar(256) COLLATE Latin1_General_100_BIN2 PRIMARY KEY,
            TimeoutRunId bigint, TimeoutCandidateId nvarchar(256));
        INSERT @selected (CandidateId,TimeoutRunId,TimeoutCandidateId)
        SELECT c.CandidateId,t.RunId,t.SavedCandidateId
        FROM dbo.CheckCatalog c
        LEFT JOIN dbo.TimedOutChecks t ON t.SourceDatabaseName=c.SourceDatabaseName AND t.CandidateId=c.CandidateId
            AND ISNULL(@RetryTimedOut,0)=0
        WHERE c.SourceDatabaseName=@SourceDatabaseName AND (@CandidateId IS NULL OR c.CandidateId=@CandidateId)
          AND (@TransformScriptId IS NULL OR EXISTS
            (SELECT 1 FROM dbo.CheckTransform t WHERE t.SourceDatabaseName=c.SourceDatabaseName
             AND t.CandidateId=c.CandidateId AND t.TransformScriptId=@TransformScriptId));
        IF @@ROWCOUNT=0 AND @CandidateId IS NOT NULL
            THROW 51000, N''The selected check is not registered in this scope.'', 1;

        INSERT dbo.RunCheckSkip(RunId,CandidateId,TimeoutRunId,TimeoutCandidateId)
        SELECT @RunId,CandidateId,TimeoutRunId,TimeoutCandidateId FROM @selected WHERE TimeoutRunId IS NOT NULL;
        UPDATE dbo.RunLog SET SkippedChecks=@@ROWCOUNT WHERE RunId=@RunId;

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
        SELECT @RunId,c.CandidateId,c.SummaryView,c.DetailSql,c.MatchProbe,c.EvidenceQuery,c.PerInputRow,c.CheckName,c.CheckHint,c.ReviewDefinitionHash,
               CASE WHEN b.CandidateId IS NOT NULL THEN @context + c.SummaryBody
                    ELSE @context + c.WithClause + NCHAR(10) + @projection + NCHAR(10) + c.SummaryBody + NCHAR(10)
                    + N'') AS result WHERE [CandidateId] = N'' + CHAR(39) + REPLACE(c.CandidateId,CHAR(39),CHAR(39)+CHAR(39)) + CHAR(39) + N'';'' END
        FROM dbo.CheckCatalog c JOIN @selected s ON s.CandidateId=c.CandidateId
        LEFT JOIN dbo.AssessmentRule b ON b.AssessmentId=@assessment AND b.CandidateId=c.CandidateId
        WHERE c.SourceDatabaseName=@SourceDatabaseName AND s.TimeoutRunId IS NULL;
        INSERT dbo.RunCheckJoin(RunId,CandidateId,JoinNo,LeftInput,RightInput,CheckedSide,JoinCondition,LeftKeysSql,RightKeysSql)
        SELECT c.RunId,c.CandidateId,j.JoinNo,j.LeftInput,j.RightInput,j.CheckedSide,j.JoinCondition,j.LeftKeysSql,j.RightKeysSql
        FROM dbo.RunCheck c JOIN dbo.CheckJoin j ON j.CandidateId=c.CandidateId COLLATE Latin1_General_100_BIN2
        WHERE c.RunId=@RunId AND j.SourceDatabaseName=@SourceDatabaseName;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
    -- Read partition metadata once per database, outside the registration transaction.
    -- Only the heap or clustered index contributes to the table total.
    IF EXISTS (SELECT 1 FROM dbo.TableRowCount WHERE RunId=@RunId)
    BEGIN TRY
        DECLARE @capture nvarchar(max)=@context+N''
            SET LOCK_TIMEOUT 30000;
            WITH sizes AS (
                SELECT s.name COLLATE Latin1_General_100_BIN2 AS SchemaName,
                       t.name COLLATE Latin1_General_100_BIN2 AS TableName,SUM(p.[rows]) AS EstimatedRows
                FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id
                JOIN sys.partitions p ON p.object_id=t.object_id AND p.index_id IN (0,1)
                WHERE t.is_memory_optimized=0 AND t.is_external=0
                GROUP BY s.name,t.name
            )
            UPDATE counts SET EstimatedRows=s.EstimatedRows
            FROM [MetaDQ].dbo.TableRowCount counts
            JOIN [MetaDQ].dbo.MonitoredTable m ON m.TableId=counts.TableId
            JOIN sizes s ON s.SchemaName=m.SchemaName AND s.TableName=m.TableName
            WHERE counts.RunId=@run;'';
        EXEC sys.sp_executesql @capture,N''@run bigint'',@RunId;
    END TRY
    BEGIN CATCH
        UPDATE dbo.RunLog SET ErrorMessage=LEFT(CONCAT(N''Table counts: '',ERROR_MESSAGE()),4000) WHERE RunId=@RunId;
    END CATCH;
    IF @EmitPlan=1
        SELECT CandidateId FROM dbo.RunCheck WHERE RunId=@RunId ORDER BY CandidateId;
END;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER PROCEDURE dbo.ExecuteCheck @RunId bigint, @CandidateId nvarchar(256)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF @@TRANCOUNT <> 0 THROW 51000, N''ExecuteCheck must run outside a transaction.'', 1;

    DECLARE @context nvarchar(300), @measurementSql nvarchar(max), @detail nvarchar(max);
    UPDATE c SET StartedAtUtc=SYSUTCDATETIME()
    FROM dbo.RunCheck c JOIN dbo.RunLog r ON r.RunId=c.RunId
    WHERE c.RunId=@RunId AND c.CandidateId=@CandidateId AND r.Status=N''Running''
      AND c.StartedAtUtc IS NULL AND c.CompletedAtUtc IS NULL;
    IF @@ROWCOUNT=0 RETURN;

    BEGIN TRY
        SELECT @context=N''USE ''+QUOTENAME(SourceDatabaseName)+N'';''+NCHAR(10)
        FROM dbo.RunLog WHERE RunId=@RunId;
        SELECT @measurementSql=MeasurementSql,@detail=@context+DetailSql
        FROM dbo.RunCheck WHERE RunId=@RunId AND CandidateId=@CandidateId;

        DECLARE @checkedRows bigint, @object nvarchar(517), @kind nvarchar(100), @referenceKind nvarchar(20);
        SELECT @object=b.ObjectName, @kind=a.Kind, @referenceKind=policy.ReferenceKind
        FROM dbo.RunLog l JOIN dbo.AssessmentRule b ON b.AssessmentId=l.AssessmentId
        JOIN dbo.AssessmentCandidate a ON a.AssessmentId=b.AssessmentId AND a.CandidateNo=b.CandidateNo
        LEFT JOIN dbo.AssessmentCountRule policy ON policy.AssessmentId=b.AssessmentId AND policy.CandidateId=b.CandidateId
        WHERE l.RunId=@RunId AND b.CandidateId=@CandidateId;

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

        DECLARE @snapshot TABLE (ObservedRows bigint NOT NULL, ContentHash binary(32) NULL);
        IF @kind IN (N''FixedTable'',N''RowCountChange'')
        BEGIN
            IF @kind=N''RowCountChange'' AND @referenceKind IS NULL
                THROW 51000, N''Missing row-count comparison settings. Regenerate and deploy the rules.'', 1;
            -- A whole-source rule evaluates the same observation plotted by the dashboard.
            -- A scoped check (or a pack without a monitored schema) measures independently.
            DECLARE @estimate bigint,@monitored bit=0;
            IF @kind=N''RowCountChange''
                SELECT @monitored=1,@estimate=c.EstimatedRows
                FROM dbo.TableRowCount c JOIN dbo.MonitoredTable m ON c.TableId=m.TableId
                WHERE c.RunId=@RunId AND QUOTENAME(m.SchemaName)+N''.''+QUOTENAME(m.TableName)=@object COLLATE Latin1_General_100_BIN2;
            IF @monitored=0
                INSERT @snapshot EXEC sys.sp_executesql @measurementSql;
            ELSE IF @estimate IS NOT NULL
                INSERT @snapshot (ObservedRows) VALUES (@estimate);
            IF (SELECT COUNT(*) FROM @snapshot)<>1 OR EXISTS (SELECT 1 FROM @snapshot
                WHERE (@kind=N''FixedTable'' AND ContentHash IS NULL) OR (@kind=N''RowCountChange'' AND ContentHash IS NOT NULL))
                THROW 51000, N''Table missing, inaccessible or unsupported for change monitoring.'', 1;
        END
        ELSE IF @object IS NULL
            INSERT #measurement EXEC sys.sp_executesql @measurementSql;
        ELSE
        BEGIN
            -- A violation query returns exceptions only. Its population size is unknown.
            DECLARE @counts TABLE (CheckedRows bigint NULL, FindingGroups bigint NOT NULL, ViolatingRows bigint NOT NULL);
            INSERT @counts EXEC sys.sp_executesql @measurementSql;
            IF (SELECT COUNT(*) FROM @counts)<>1 OR EXISTS (SELECT 1 FROM @counts
                WHERE FindingGroups<0 OR FindingGroups>ViolatingRows OR ViolatingRows>CheckedRows
                   OR (CheckedRows IS NULL AND FindingGroups<>ViolatingRows))
                THROW 51000, N''Invalid business rule measurement.'', 1;
            SELECT @checkedRows=CheckedRows FROM @counts;
            INSERT #measurement (DQView,Issue,FindingTitle,FindingCategory,OutputMode,CandidateId,CandidateKind,
                Relationship,TransformViews,RowsReturned,ResultRowCount,FindingGroupCount,TotalSuspectCount,SuspectRowCount,
                FindingExplanation,RecommendedAction,ReviewQuery)
            SELECT c.SummaryView,N''Business rule'',c.CheckName,N''Business rule'',N''RuntimeCheck'',c.CandidateId,N''BusinessRule'',
                N'''',N'''',v.FindingGroups,v.FindingGroups,v.FindingGroups,v.ViolatingRows,v.ViolatingRows,
                c.CheckHint,N''Review rows that violate the rule'',c.DetailSql
            FROM dbo.RunCheck c CROSS JOIN @counts v WHERE c.RunId=@RunId AND c.CandidateId=@CandidateId;
        END;
        IF NOT EXISTS (SELECT 1 FROM #measurement) AND NOT EXISTS (SELECT 1 FROM @snapshot)
            THROW 51000, N''The check did not return its expected summary.'', 1;

        -- The result and completion are atomic. A late cancellation must never
        -- replace a committed result, or attach findings to a timed-out attempt.
        BEGIN TRANSACTION;
        UPDATE dbo.RunCheck SET CompletedAtUtc=SYSUTCDATETIME(),CheckedRows=@checkedRows
        WHERE RunId=@RunId AND CandidateId=@CandidateId AND CompletedAtUtc IS NULL;
        IF @@ROWCOUNT=0
        BEGIN
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        IF EXISTS (SELECT 1 FROM @snapshot)
        BEGIN
            -- A fixed table carries forward the baseline of its latest successful
            -- scan only while the same columns are being compared. Returning to
            -- an earlier definition starts a new baseline too.
            DECLARE @reference bigint;
            -- Repeat the latest refresh''s comparison on a manual retry.
            -- If the refresh failed for this check, its comparison would
            -- have used the last successful count itself.
            SELECT TOP (1) @reference=CASE
                WHEN @kind=N''FixedTable'' THEN
                    CASE WHEN thisCheck.ReviewDefinitionHash=prior.ReviewDefinitionHash
                         THEN COALESCE(s.ReferenceRunId,s.RunId) END
                WHEN @referenceKind=N''PreviousRefresh''
                    AND thisRun.RequestedCandidateId IS NOT NULL AND previousRun.RequestedCandidateId IS NULL
                    AND NOT EXISTS (
                        SELECT 1 FROM dbo.RunLog later
                        JOIN dbo.RunCheck attempted ON attempted.RunId=later.RunId
                        WHERE later.SourceDatabaseName=thisRun.SourceDatabaseName
                          AND later.RunId>s.RunId AND later.RunId<@RunId
                          AND later.RequestedCandidateId IS NULL AND later.TransformScriptId IS NULL AND later.TransformName IS NULL
                          AND attempted.CandidateId=s.CandidateId AND attempted.ReviewDefinitionHash=thisCheck.ReviewDefinitionHash)
                    THEN COALESCE(s.ReferenceRunId,s.RunId) ELSE s.RunId END
            FROM dbo.TableObservation s
            JOIN dbo.RunCheck prior ON prior.RunId=s.RunId AND prior.CandidateId=s.CandidateId
            JOIN dbo.RunLog previousRun ON previousRun.RunId=s.RunId
            JOIN dbo.RunLog thisRun ON thisRun.RunId=@RunId AND thisRun.SourceDatabaseName=previousRun.SourceDatabaseName
            JOIN dbo.RunCheck thisCheck ON thisCheck.RunId=thisRun.RunId AND thisCheck.CandidateId=s.CandidateId
                AND (@kind=N''FixedTable'' OR thisCheck.ReviewDefinitionHash=prior.ReviewDefinitionHash)
            WHERE s.CandidateId=@CandidateId AND s.RunId<@RunId
            -- Before the first full refresh, the first successful count is
            -- the reference. Repeating a manual check never moves it.
            ORDER BY CASE WHEN @kind=N''FixedTable'' OR @referenceKind=N''PreviousRun'' THEN s.RunId
                          WHEN @referenceKind=N''PreviousRefresh'' AND previousRun.RequestedCandidateId IS NULL
                            AND previousRun.TransformScriptId IS NULL AND previousRun.TransformName IS NULL THEN s.RunId
                          ELSE -s.RunId END DESC;
            INSERT dbo.TableObservation(RunId,CandidateId,ReferenceRunId,ObservedRows,ContentHash)
            SELECT @RunId,@CandidateId,@reference,ObservedRows,ContentHash FROM @snapshot;
            COMMIT TRANSACTION;
            RETURN;
        END;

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
            @RunId, [DQView], [Issue], [FindingTitle], [FindingCategory], [OutputMode],
            [CandidateId], [CandidateKind], [Relationship], [RelationshipLabel],
            [ReferencingObject], [ReferencedObject], [CheckedObject], [SuspectSide],
            [SuspectObject], [LookupObject], [RelatedObject], [CorpusRelationship],
            [CorpusRelationshipPattern], [DominantPattern], [OutlierPattern], [TransformViews],
            @CandidateId, [RowsReturned], [ResultRowCount], [FindingGroupCount],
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

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        UPDATE dbo.RunCheck SET CompletedAtUtc=SYSUTCDATETIME(),ErrorMessage=ERROR_MESSAGE()
        WHERE RunId=@RunId AND CandidateId=@CandidateId AND CompletedAtUtc IS NULL;
    END CATCH;
END;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER PROCEDURE dbo.RecordCheckTimeout @RunId bigint, @CandidateId nvarchar(256), @TimeoutSeconds int
AS
BEGIN
    SET NOCOUNT ON;
    -- The worker''s SQL batch was cancelled by the client. Record that fact
    -- independently, including when cancellation preceded the first UPDATE.
    UPDATE c SET StartedAtUtc=COALESCE(c.StartedAtUtc,SYSUTCDATETIME()), CompletedAtUtc=SYSUTCDATETIME(),
        TimeoutSeconds=@TimeoutSeconds, ErrorMessage=CONCAT(N''Timed out after '',@TimeoutSeconds,N'' seconds.'')
    FROM dbo.RunCheck c JOIN dbo.RunLog r ON r.RunId=c.RunId
    WHERE c.RunId=@RunId AND c.CandidateId=@CandidateId AND r.Status=N''Running'' AND c.CompletedAtUtc IS NULL;
END;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER PROCEDURE dbo.FinishCheckRun @RunId bigint, @Interrupted bit=0, @EmitResults bit=1
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @planned int,@finished int,@errors int,@timedOut int,@tables int,@counted int;
    SELECT @tables=COUNT(*),@counted=COUNT(EstimatedRows) FROM dbo.TableRowCount WHERE RunId=@RunId;
    SELECT @planned=COUNT(*),@finished=COUNT(CompletedAtUtc),@timedOut=COUNT(TimeoutSeconds),
           @errors=COUNT(CASE WHEN TimeoutSeconds IS NULL THEN ErrorMessage END)
    FROM dbo.RunCheck WHERE RunId=@RunId;

    -- Lock in registration order. A delayed worker cannot publish over a
    -- replacement registration or a newer completed refresh of this source.
    DECLARE @runSource sysname, @registered bigint;
    SELECT @runSource=SourceDatabaseName FROM dbo.RunLog WHERE RunId=@RunId;
    BEGIN TRANSACTION;
    SELECT @registered=AssessmentId FROM dbo.CheckSource WITH (XLOCK,HOLDLOCK)
        WHERE SourceDatabaseName=@runSource;
    UPDATE dbo.RunLog SET CompletedAtUtc=SYSUTCDATETIME(),
        SupersededAtFinish=CASE WHEN AssessmentId IS NOT NULL AND (@registered IS NULL OR AssessmentId<>@registered) THEN 1 ELSE 0 END,
        Status=CASE WHEN @Interrupted=1 OR @finished<>@planned THEN N''Failed''
                    WHEN @errors+@timedOut>0 OR @tables<>@counted THEN N''CompletedWithErrors'' ELSE N''Completed'' END
    WHERE RunId=@RunId AND Status=N''Running'';
    IF @@ROWCOUNT=1
        UPDATE s SET PublishedRunId=r.RunId
        FROM dbo.CheckSource s JOIN dbo.RunLog r ON r.SourceDatabaseName=s.SourceDatabaseName
        WHERE r.RunId=@RunId AND r.AssessmentId=@registered
            AND r.TransformScriptId IS NULL AND r.TransformName IS NULL AND r.RequestedCandidateId IS NULL
            AND (s.PublishedRunId IS NULL OR r.RunId>s.PublishedRunId)
            -- A timeout pauses only its own check.
            -- An interrupted run, SQL error or missing table count still holds a replacement.
            AND (r.Status=N''Completed''
                OR (r.Status=N''CompletedWithErrors'' AND @errors=0 AND @tables=@counted)
                OR (s.PublishedRunId IS NULL AND r.Status=N''CompletedWithErrors'' AND @finished>@errors+@timedOut));
    COMMIT TRANSACTION;
    IF @EmitResults=1
        SELECT Status,@finished AS Finished,@errors AS Errors,@timedOut AS TimedOut,SkippedChecks AS Skipped,
            alarms.CriticalAlarms,alarms.Warnings,@counted AS TablesCounted,@tables-@counted AS TablesUnavailable
        FROM dbo.RunLog
        CROSS JOIN (
            SELECT COUNT(CASE WHEN AlarmLevel=N''Critical'' THEN 1 END) AS CriticalAlarms,
                   COUNT(CASE WHEN AlarmLevel=N''Warning'' THEN 1 END) AS Warnings
            FROM dbo.CheckReview r
            OUTER APPLY dbo.ApplicableFindingReview(r.RunId,r.CandidateId,NULL,NULL) review
            WHERE r.RunId=@RunId AND r.RuleObject IS NOT NULL AND r.AlarmLevel IS NOT NULL
              AND COALESCE(review.Disposition,r.ReviewDisposition)=N''Awaiting review''
        ) alarms
        WHERE RunId=@RunId;
END;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER PROCEDURE [dbo].[Run]
    @SourceDatabaseName sysname,
    @RunId bigint = NULL OUTPUT,
    @EmitResults bit = 1,
    @TransformScriptId nvarchar(512) = NULL,
    @Transform nvarchar(512) = NULL,
    @CandidateId nvarchar(256) = NULL,
    @RetryTimedOut bit = 0
AS
BEGIN
    SET NOCOUNT ON;
    EXEC dbo.StartCheckRun @SourceDatabaseName=@SourceDatabaseName, @RunId=@RunId OUTPUT,
        @TransformScriptId=@TransformScriptId, @Transform=@Transform, @CandidateId=@CandidateId,
        @RetryTimedOut=@RetryTimedOut, @EmitPlan=0;
    BEGIN TRY
        DECLARE @selectedId nvarchar(256);
        DECLARE check_cursor CURSOR LOCAL FAST_FORWARD FOR
            SELECT CandidateId FROM dbo.RunCheck WHERE RunId=@RunId ORDER BY CandidateId;
        OPEN check_cursor;
        FETCH NEXT FROM check_cursor INTO @selectedId;
        WHILE @@FETCH_STATUS=0
        BEGIN
            EXEC dbo.ExecuteCheck @RunId=@RunId, @CandidateId=@selectedId;
            FETCH NEXT FROM check_cursor INTO @selectedId;
        END;
        CLOSE check_cursor;
        DEALLOCATE check_cursor;
        EXEC dbo.FinishCheckRun @RunId=@RunId, @EmitResults=0;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        UPDATE dbo.RunLog SET ErrorMessage=ERROR_MESSAGE() WHERE RunId=@RunId;
        EXEC dbo.FinishCheckRun @RunId=@RunId, @Interrupted=1, @EmitResults=0;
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
        (SELECT COUNT_BIG(*) FROM [dbo].[RunCheck] WHERE [RunId] = @RunId AND [CompletedAtUtc] IS NOT NULL) AS [ChecksExecuted],
        (SELECT COUNT_BIG(*) FROM [dbo].[RunCheck] WHERE [RunId] = @RunId AND [ErrorMessage] IS NOT NULL) AS [ChecksFailed],
        MAX(r.SkippedChecks) AS [ChecksSkipped],
        (SELECT COUNT(EstimatedRows) FROM dbo.TableRowCount WHERE RunId=@RunId) AS TablesCounted,
        (SELECT COUNT(*) FROM dbo.TableRowCount WHERE RunId=@RunId AND EstimatedRows IS NULL) AS TablesUnavailable,
        COUNT(f.[FindingId]) AS [FindingsExecuted],
        SUM(CASE WHEN f.[RowsReturned] IS NULL THEN 0 ELSE f.[RowsReturned] END) AS [RuntimeFindingGroupCount],
        SUM(CASE WHEN f.[TotalSuspectCount] IS NULL THEN 0 ELSE f.[TotalSuspectCount] END) AS [RuntimeSuspectRowCount]
    FROM [dbo].[RunLog] AS r
    LEFT JOIN [dbo].[FindingLog] AS f
      ON f.[RunId] = r.[RunId]
    WHERE r.[RunId] = @RunId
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
    WHERE [RunId] = @RunId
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
DROP PROCEDURE IF EXISTS dbo.Measure;
';
GO
