IF SCHEMA_ID(N'dq') IS NULL EXEC(N'CREATE SCHEMA [dq]');
GO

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

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N''dbo.FindingLog'') AND name = N''IX_dbo_FindingLog_RunId_CandidateId'')
    CREATE INDEX [IX_dbo_FindingLog_RunId_CandidateId] ON [dbo].[FindingLog] ([RunId], [CandidateId]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N''dbo.RunLog'') AND name = N''IX_dbo_RunLog_SourceDatabaseName_RunId'')
    CREATE INDEX [IX_dbo_RunLog_SourceDatabaseName_RunId] ON [dbo].[RunLog] ([SourceDatabaseName], [RunId] DESC);
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER VIEW [dbo].[CheckReview] AS
SELECT r.[RunId], r.[SourceDatabaseName], r.[Status] AS [RunStatus], c.[CandidateId], r.[TransformName],
       ROW_NUMBER() OVER (PARTITION BY c.[RunId] ORDER BY c.[CandidateId]) AS [CheckNo],
       f.[CandidateKind], f.[OutputMode],
       CASE f.[CandidateKind]
            WHEN N''JoinMultiplicityExplosion'' THEN N''Join may repeat rows''
            WHEN N''OutputDuplicateRisk'' THEN N''Possible duplicate rows''
            WHEN N''OuterJoinNullExpansion'' THEN N''Missing matches in outer joins''
            ELSE f.[FindingTitle]
       END AS [FindingTitle],
       CASE WHEN c.[ErrorMessage] IS NOT NULL THEN N''Check failed''
            WHEN c.[CompletedAtUtc] IS NULL AND r.[Status] <> N''Running'' THEN N''Run interrupted''
            WHEN c.[StartedAtUtc] IS NULL THEN N''Waiting to run''
            WHEN c.[CompletedAtUtc] IS NULL THEN N''Running''
            WHEN f.[HasRuntimeCounts] = 0 THEN N''Review transform pattern''
            WHEN f.[FindingGroups] > 0 THEN N''Review affected rows''
            ELSE N''No rows found''
       END AS [Outcome],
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
           COALESCE(MAX(CASE WHEN f.[FindingGroupCount] IS NULL THEN 0 ELSE 1 END), 0) AS [HasRuntimeCounts],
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
) AS f;
';
GO

EXEC [MetaDQ].sys.sp_executesql N'
CREATE OR ALTER PROCEDURE [dbo].[Run]
    @SourceDatabaseName sysname,
    @RunId bigint OUTPUT,
    @EmitResults bit = 1,
    @TransformScriptId nvarchar(512) = NULL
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

    IF DB_ID(@SourceDatabaseName) IS NULL
    BEGIN
        THROW 51000, N''Source database was not found.'', 1;
    END;

    SET @SourceDatabaseName = DB_NAME(DB_ID(@SourceDatabaseName));

    DECLARE @runIdLocal bigint;
    DECLARE @catalog nvarchar(600) = QUOTENAME(@SourceDatabaseName) + N''.[dq].[v_ReviewChecks]'';
    DECLARE @mapping nvarchar(600) = QUOTENAME(@SourceDatabaseName) + N''.[dq].[v_ReviewCheckTransforms]'';
    DECLARE @transformName nvarchar(512);
    IF OBJECT_ID(@catalog, N''V'') IS NULL
        THROW 51000, N''The Data Quality review catalog is missing or inaccessible. Deploy the current generated SQL to the source database first.'', 1;

    IF @TransformScriptId IS NOT NULL
    BEGIN
        IF OBJECT_ID(@mapping, N''V'') IS NULL
            THROW 51000, N''The transform review catalog is missing or inaccessible. Deploy the current generated SQL to the source database first.'', 1;
        DECLARE @resolveSql nvarchar(max) =
            N''SELECT @Name = MIN([Transform]) FROM '' + @mapping +
            N'' WHERE [TransformScriptId] = @ScriptId COLLATE Latin1_General_100_BIN2;'';
        EXEC sys.sp_executesql @resolveSql, N''@ScriptId nvarchar(512), @Name nvarchar(512) OUTPUT'',
            @ScriptId = @TransformScriptId, @Name = @transformName OUTPUT;
        IF @transformName IS NULL
            THROW 51000, N''This transform has no deployed DQ checks.'', 1;
    END;

    INSERT INTO [dbo].[RunLog] ([SourceDatabaseName], [Status], [TransformScriptId], [TransformName])
    VALUES (@SourceDatabaseName, N''Running'', @TransformScriptId, @transformName);
    SET @runIdLocal = SCOPE_IDENTITY();
    SET @RunId = @runIdLocal;

    BEGIN TRY
        DECLARE @snapshotSql nvarchar(max) =
            N''INSERT INTO [dbo].[RunCheck] ([RunId], [CandidateId], [SummaryView])
              SELECT @RunId, c.[CandidateId], c.[SummaryView] FROM '' + @catalog + N'' AS c'';
        IF @TransformScriptId IS NOT NULL
            SET @snapshotSql += N'' WHERE EXISTS (SELECT 1 FROM '' + @mapping + N'' AS m
                WHERE m.[CandidateId] = c.[CandidateId] AND m.[TransformScriptId] = @ScriptId COLLATE Latin1_General_100_BIN2)'';
        EXEC sys.sp_executesql @snapshotSql, N''@RunId bigint, @ScriptId nvarchar(512)'',
            @RunId = @runIdLocal, @ScriptId = @TransformScriptId;

        DECLARE @insertSql nvarchar(max) =
            N''INSERT INTO [dbo].[FindingLog] ([RunId], [DQView], [Issue], [FindingTitle], [FindingCategory], [OutputMode], [CandidateId], [CandidateKind], [Relationship], [RelationshipLabel], [ReferencingObject], [ReferencedObject], [CheckedObject], [SuspectSide], [SuspectObject], [LookupObject], [RelatedObject], [CorpusRelationship], [CorpusRelationshipPattern], [DominantPattern], [OutlierPattern], [TransformViews], [GeneratedView], [RowsReturned], [ResultRowCount], [FindingGroupCount], [TotalSuspectCount], [SuspectRowCount], [Explanation], [FindingExplanation], [EvidenceSummary], [EvidenceOccurrenceCount], [OutlierOccurrenceCount], [EvidenceTransformCount], [OutlierTransformCount], [EvidenceConsensusRatio], [DominantConsensusRatio], [EvidenceOutlierRatio], [OutlierRatio], [EvidenceQuality], [ConfidenceBand], [ConfidenceReason], [EvidenceDiversitySummary], [ConfidenceSummary], [DistinctTransformCount], [DistinctSourceTransformCount], [DistinctSourceObjectCount], [DistinctRelationshipPatternCount], [EffectiveTransformCount], [RecommendedAction], [RuntimeCountStatus], [ReviewQuery], [DetailQuery], [TransformViewQuery], [SupportingTransformQuery]) '' +
            N''SELECT @RunId, [DQView], [Issue], [FindingTitle], [FindingCategory], [OutputMode], [CandidateId], [CandidateKind], [Relationship], [RelationshipLabel], [ReferencingObject], [ReferencedObject], [CheckedObject], [SuspectSide], [SuspectObject], [LookupObject], [RelatedObject], [CorpusRelationship], [CorpusRelationshipPattern], [DominantPattern], [OutlierPattern], [TransformViews], [GeneratedView], [RowsReturned], [ResultRowCount], [FindingGroupCount], [TotalSuspectCount], [SuspectRowCount], [Explanation], [FindingExplanation], [EvidenceSummary], [EvidenceOccurrenceCount], [OutlierOccurrenceCount], [EvidenceTransformCount], [OutlierTransformCount], [EvidenceConsensusRatio], [DominantConsensusRatio], [EvidenceOutlierRatio], [OutlierRatio], [EvidenceQuality], [ConfidenceBand], [ConfidenceReason], [EvidenceDiversitySummary], [ConfidenceSummary], [DistinctTransformCount], [DistinctSourceTransformCount], [DistinctSourceObjectCount], [DistinctRelationshipPatternCount], [EffectiveTransformCount], [RecommendedAction], [RuntimeCountStatus], [ReviewQuery], [DetailQuery], [TransformViewQuery], [SupportingTransformQuery] '' +
            N''FROM '' + QUOTENAME(@SourceDatabaseName) + N''.[dq].'';

        DECLARE @candidateId nvarchar(256), @summaryView sysname, @checkSql nvarchar(max), @capturedRows bigint;
        DECLARE check_cursor CURSOR LOCAL FAST_FORWARD FOR
            SELECT [CandidateId], [SummaryView]
            FROM [dbo].[RunCheck]
            WHERE [RunId] = @runIdLocal
            ORDER BY [CandidateId];

        OPEN check_cursor;
        FETCH NEXT FROM check_cursor INTO @candidateId, @summaryView;
        WHILE @@FETCH_STATUS = 0
        BEGIN
            UPDATE [dbo].[RunCheck] SET [StartedAtUtc] = SYSUTCDATETIME()
            WHERE [RunId] = @runIdLocal AND [CandidateId] = @candidateId;

            BEGIN TRY
                BEGIN TRANSACTION;
                SET @checkSql = @insertSql + QUOTENAME(@summaryView) +
                    N'' WHERE [CandidateId] = @CandidateId; SET @CapturedRows = ROWCOUNT_BIG();'';
                EXEC sys.sp_executesql @checkSql,
                    N''@RunId bigint, @CandidateId nvarchar(256), @CapturedRows bigint OUTPUT'',
                    @RunId = @runIdLocal, @CandidateId = @candidateId, @CapturedRows = @capturedRows OUTPUT;
                IF @capturedRows = 0
                    THROW 51000, N''The check did not return its expected summary.'', 1;

                UPDATE [dbo].[RunCheck] SET [CompletedAtUtc] = SYSUTCDATETIME()
                WHERE [RunId] = @runIdLocal AND [CandidateId] = @candidateId;
                COMMIT TRANSACTION;
            END TRY
            BEGIN CATCH
                IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
                UPDATE [dbo].[RunCheck]
                SET [CompletedAtUtc] = SYSUTCDATETIME(), [ErrorMessage] = ERROR_MESSAGE()
                WHERE [RunId] = @runIdLocal AND [CandidateId] = @candidateId;
            END CATCH;

            FETCH NEXT FROM check_cursor INTO @candidateId, @summaryView;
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

CREATE OR ALTER VIEW [dq].[v_JoinMultiplicityExplosion.JoinPattern.16.236]
AS
SELECT
    CAST(N'Row multiplication' AS nvarchar(128)) AS [DQView],
    CAST(N'Row multiplication' AS nvarchar(128)) AS [Issue],
    CAST(N'AdventureWorksBusinessVault.dbo.BH_SalesPerson -> AdventureWorksBusinessVault.dbo.BL_SalesPersonPerson' AS nvarchar(512)) AS [Relationship],
    CAST(N'Dim_Salesperson' AS nvarchar(max)) AS [TransformViews],
    CAST(N'AdventureWorksBusinessVault.dbo.BH_SalesPerson' AS nvarchar(512)) AS [SuspectSide],
    CAST(CONCAT(N'HashKey=', COALESCE(CONVERT(nvarchar(4000), [dq_left].[HashKey]), N'<NULL>')) AS nvarchar(max)) AS [KeyValues],
    SUM([dq_match].[MatchCount]) AS [SuspectCount]
FROM [AdventureWorksBusinessVault].[dbo].[BH_SalesPerson] AS [dq_left]
CROSS APPLY
(
    SELECT COUNT_BIG(*) AS [MatchCount]
    FROM [AdventureWorksBusinessVault].[dbo].[BL_SalesPersonPerson] AS [dq_right]
    WHERE [dq_left].[HashKey] = [dq_right].[SalesPersonHashKey]
) AS [dq_match]
WHERE [dq_match].[MatchCount] > 1
GROUP BY [dq_left].[HashKey]
GO
CREATE OR ALTER VIEW [dq].[r_JoinMultiplicityExplosion.JoinPattern.16.236] AS SELECT
    CAST(N'Row multiplication' AS nvarchar(128)) AS [DQView],
    CAST(N'Row multiplication' AS nvarchar(128)) AS [Issue],
    CAST(N'Join fanout risk' AS nvarchar(128)) AS [FindingTitle],
    CAST(N'Join cardinality' AS nvarchar(128)) AS [FindingCategory],
    CAST(N'RuntimeCheck' AS nvarchar(64)) AS [OutputMode],
    CAST(N'JoinMultiplicityExplosion.JoinPattern.16.236' AS nvarchar(256)) AS [CandidateId],
    CAST(N'JoinMultiplicityExplosion' AS nvarchar(128)) AS [CandidateKind],
    CAST(N'AdventureWorksBusinessVault.dbo.BH_SalesPerson -> AdventureWorksBusinessVault.dbo.BL_SalesPersonPerson' AS nvarchar(512)) AS [Relationship],
    CAST(N'AdventureWorksBusinessVault.dbo.BH_SalesPerson -> AdventureWorksBusinessVault.dbo.BL_SalesPersonPerson' AS nvarchar(512)) AS [RelationshipLabel],
    CAST(NULL AS nvarchar(512)) AS [ReferencingObject],
    CAST(NULL AS nvarchar(512)) AS [ReferencedObject],
    CAST(NULL AS nvarchar(512)) AS [CheckedObject],
    CAST(NULL AS nvarchar(512)) AS [SuspectSide],
    CAST(NULL AS nvarchar(512)) AS [SuspectObject],
    CAST(NULL AS nvarchar(512)) AS [LookupObject],
    CAST(NULL AS nvarchar(512)) AS [RelatedObject],
    CAST(N'' AS nvarchar(512)) AS [CorpusRelationship],
    CAST(N'' AS nvarchar(max)) AS [CorpusRelationshipPattern],
    CAST(N'' AS nvarchar(max)) AS [DominantPattern],
    CAST(N'' AS nvarchar(max)) AS [OutlierPattern],
    CAST(N'Dim_Salesperson' AS nvarchar(max)) AS [TransformViews],
    CAST(COUNT_BIG(*) AS bigint) AS [RowsReturned],
    CAST(COUNT_BIG(*) AS bigint) AS [ResultRowCount],
    CAST(COUNT_BIG(*) AS bigint) AS [FindingGroupCount],
    CAST(COALESCE(SUM([SuspectCount]), 0) AS bigint) AS [TotalSuspectCount],
    CAST(COALESCE(SUM([SuspectCount]), 0) AS bigint) AS [SuspectRowCount],
    CAST(N'Find left input rows with more than one matching right input row at this join.' AS nvarchar(max)) AS [Explanation],
    CAST(N'Find left input rows with more than one matching right input row at this join.' AS nvarchar(max)) AS [FindingExplanation],
    CAST(N'Outlier evidence from unknown transforms and unknown occurrences (dominant ratio n/a, outlier ratio n/a). Confidence Low: No additional calibration details.' AS nvarchar(max)) AS [EvidenceSummary],
    CAST(NULL AS bigint) AS [EvidenceOccurrenceCount],
    CAST(NULL AS bigint) AS [OutlierOccurrenceCount],
    CAST(NULL AS bigint) AS [EvidenceTransformCount],
    CAST(NULL AS bigint) AS [OutlierTransformCount],
    CAST(NULL AS decimal(18,6)) AS [EvidenceConsensusRatio],
    CAST(NULL AS decimal(18,6)) AS [DominantConsensusRatio],
    CAST(NULL AS decimal(18,6)) AS [EvidenceOutlierRatio],
    CAST(NULL AS decimal(18,6)) AS [OutlierRatio],
    CAST(N'Low' AS nvarchar(16)) AS [EvidenceQuality],
    CAST(N'Low' AS nvarchar(16)) AS [ConfidenceBand],
    CAST(N'No corpus evidence row was found for this candidate.' AS nvarchar(max)) AS [ConfidenceReason],
    CAST(N'' AS nvarchar(max)) AS [EvidenceDiversitySummary],
    CAST(N'Confidence Low: no persisted corpus evidence metrics.' AS nvarchar(max)) AS [ConfidenceSummary],
    CAST(NULL AS bigint) AS [DistinctTransformCount],
    CAST(NULL AS bigint) AS [DistinctSourceTransformCount],
    CAST(NULL AS bigint) AS [DistinctSourceObjectCount],
    CAST(NULL AS bigint) AS [DistinctRelationshipPatternCount],
    CAST(NULL AS bigint) AS [EffectiveTransformCount],
    CAST(CASE WHEN COUNT_BIG(*) > 0 THEN N'Review returned rows' ELSE N'No rows returned' END AS nvarchar(128)) AS [RecommendedAction],
    CAST(N'Runtime counts' AS nvarchar(64)) AS [RuntimeCountStatus],
    CAST(N'dq.v_JoinMultiplicityExplosion.JoinPattern.16.236' AS nvarchar(512)) AS [GeneratedView],
    CAST(CASE WHEN COUNT_BIG(*) > 0 THEN N'SELECT * FROM [dq].[v_JoinMultiplicityExplosion.JoinPattern.16.236] ORDER BY [Relationship], [KeyValues];' ELSE NULL END AS nvarchar(max)) AS [ReviewQuery],
    CAST(N'SELECT * FROM [dq].[v_JoinMultiplicityExplosion.JoinPattern.16.236] ORDER BY [Relationship], [KeyValues];' AS nvarchar(max)) AS [DetailQuery],
    CAST(N'' AS nvarchar(max)) AS [TransformViewQuery],
    CAST(N'' AS nvarchar(max)) AS [SupportingTransformQuery]
FROM [dq].[v_JoinMultiplicityExplosion.JoinPattern.16.236]
GO

CREATE OR ALTER VIEW [dq].[v_JoinOrphan.JoinPattern.16.235]
AS
SELECT
    CAST(N'Missing referenced rows' AS nvarchar(128)) AS [DQView],
    CAST(N'Missing referenced rows' AS nvarchar(128)) AS [Issue],
    CAST(N'AdventureWorksBusinessVault.dbo.BH_SalesPerson -> AdventureWorksBusinessVault.dbo.BL_SalesPersonPerson' AS nvarchar(512)) AS [Relationship],
    CAST(N'Dim_Salesperson' AS nvarchar(max)) AS [TransformViews],
    CAST(N'AdventureWorksBusinessVault.dbo.BL_SalesPersonPerson' AS nvarchar(512)) AS [SuspectSide],
    CAST(CONCAT(N'SalesPersonHashKey=', COALESCE(CONVERT(nvarchar(4000), [dq_right].[SalesPersonHashKey]), N'<NULL>')) AS nvarchar(max)) AS [KeyValues],
    CAST(1 AS bigint) AS [SuspectCount]
FROM [AdventureWorksBusinessVault].[dbo].[BL_SalesPersonPerson] AS [dq_right]
WHERE NOT EXISTS
(
    SELECT 1
    FROM [AdventureWorksBusinessVault].[dbo].[BH_SalesPerson] AS [dq_left]
    WHERE [dq_left].[HashKey] = [dq_right].[SalesPersonHashKey]
)
GO
CREATE OR ALTER VIEW [dq].[r_JoinOrphan.JoinPattern.16.235] AS SELECT
    CAST(N'Missing referenced rows' AS nvarchar(128)) AS [DQView],
    CAST(N'Missing referenced rows' AS nvarchar(128)) AS [Issue],
    CAST(N'Missing referenced rows' AS nvarchar(128)) AS [FindingTitle],
    CAST(N'Referential integrity' AS nvarchar(128)) AS [FindingCategory],
    CAST(N'RuntimeCheck' AS nvarchar(64)) AS [OutputMode],
    CAST(N'JoinOrphan.JoinPattern.16.235' AS nvarchar(256)) AS [CandidateId],
    CAST(N'JoinOrphan' AS nvarchar(128)) AS [CandidateKind],
    CAST(N'AdventureWorksBusinessVault.dbo.BH_SalesPerson -> AdventureWorksBusinessVault.dbo.BL_SalesPersonPerson' AS nvarchar(512)) AS [Relationship],
    CAST(N'AdventureWorksBusinessVault.dbo.BH_SalesPerson -> AdventureWorksBusinessVault.dbo.BL_SalesPersonPerson' AS nvarchar(512)) AS [RelationshipLabel],
    CAST(NULL AS nvarchar(512)) AS [ReferencingObject],
    CAST(NULL AS nvarchar(512)) AS [ReferencedObject],
    CAST(NULL AS nvarchar(512)) AS [CheckedObject],
    CAST(NULL AS nvarchar(512)) AS [SuspectSide],
    CAST(NULL AS nvarchar(512)) AS [SuspectObject],
    CAST(NULL AS nvarchar(512)) AS [LookupObject],
    CAST(NULL AS nvarchar(512)) AS [RelatedObject],
    CAST(N'' AS nvarchar(512)) AS [CorpusRelationship],
    CAST(N'' AS nvarchar(max)) AS [CorpusRelationshipPattern],
    CAST(N'' AS nvarchar(max)) AS [DominantPattern],
    CAST(N'' AS nvarchar(max)) AS [OutlierPattern],
    CAST(N'Dim_Salesperson' AS nvarchar(max)) AS [TransformViews],
    CAST(COUNT_BIG(*) AS bigint) AS [RowsReturned],
    CAST(COUNT_BIG(*) AS bigint) AS [ResultRowCount],
    CAST(COUNT_BIG(*) AS bigint) AS [FindingGroupCount],
    CAST(COALESCE(SUM([SuspectCount]), 0) AS bigint) AS [TotalSuspectCount],
    CAST(COALESCE(SUM([SuspectCount]), 0) AS bigint) AS [SuspectRowCount],
    CAST(N'Find rows in the right input that have no matching left input at this join.' AS nvarchar(max)) AS [Explanation],
    CAST(N'Find rows in the right input that have no matching left input at this join.' AS nvarchar(max)) AS [FindingExplanation],
    CAST(N'Outlier evidence from unknown transforms and unknown occurrences (dominant ratio n/a, outlier ratio n/a). Confidence Low: No additional calibration details.' AS nvarchar(max)) AS [EvidenceSummary],
    CAST(NULL AS bigint) AS [EvidenceOccurrenceCount],
    CAST(NULL AS bigint) AS [OutlierOccurrenceCount],
    CAST(NULL AS bigint) AS [EvidenceTransformCount],
    CAST(NULL AS bigint) AS [OutlierTransformCount],
    CAST(NULL AS decimal(18,6)) AS [EvidenceConsensusRatio],
    CAST(NULL AS decimal(18,6)) AS [DominantConsensusRatio],
    CAST(NULL AS decimal(18,6)) AS [EvidenceOutlierRatio],
    CAST(NULL AS decimal(18,6)) AS [OutlierRatio],
    CAST(N'Low' AS nvarchar(16)) AS [EvidenceQuality],
    CAST(N'Low' AS nvarchar(16)) AS [ConfidenceBand],
    CAST(N'No corpus evidence row was found for this candidate.' AS nvarchar(max)) AS [ConfidenceReason],
    CAST(N'' AS nvarchar(max)) AS [EvidenceDiversitySummary],
    CAST(N'Confidence Low: no persisted corpus evidence metrics.' AS nvarchar(max)) AS [ConfidenceSummary],
    CAST(NULL AS bigint) AS [DistinctTransformCount],
    CAST(NULL AS bigint) AS [DistinctSourceTransformCount],
    CAST(NULL AS bigint) AS [DistinctSourceObjectCount],
    CAST(NULL AS bigint) AS [DistinctRelationshipPatternCount],
    CAST(NULL AS bigint) AS [EffectiveTransformCount],
    CAST(CASE WHEN COUNT_BIG(*) > 0 THEN N'Review returned rows' ELSE N'No rows returned' END AS nvarchar(128)) AS [RecommendedAction],
    CAST(N'Runtime counts' AS nvarchar(64)) AS [RuntimeCountStatus],
    CAST(N'dq.v_JoinOrphan.JoinPattern.16.235' AS nvarchar(512)) AS [GeneratedView],
    CAST(CASE WHEN COUNT_BIG(*) > 0 THEN N'SELECT * FROM [dq].[v_JoinOrphan.JoinPattern.16.235] ORDER BY [Relationship], [KeyValues];' ELSE NULL END AS nvarchar(max)) AS [ReviewQuery],
    CAST(N'SELECT * FROM [dq].[v_JoinOrphan.JoinPattern.16.235] ORDER BY [Relationship], [KeyValues];' AS nvarchar(max)) AS [DetailQuery],
    CAST(N'' AS nvarchar(max)) AS [TransformViewQuery],
    CAST(N'' AS nvarchar(max)) AS [SupportingTransformQuery]
FROM [dq].[v_JoinOrphan.JoinPattern.16.235]
GO

CREATE OR ALTER VIEW [dq].[v_OuterJoinNullExpansion.JoinPattern.16.237]
AS
SELECT
    CAST(N'Unexpected NULLs from outer joins' AS nvarchar(128)) AS [DQView],
    CAST(N'Unexpected NULLs from outer joins' AS nvarchar(128)) AS [Issue],
    CAST(N'AdventureWorksBusinessVault.dbo.BH_SalesPerson -> AdventureWorksBusinessVault.dbo.BL_SalesPersonPerson' AS nvarchar(512)) AS [Relationship],
    CAST(N'Dim_Salesperson' AS nvarchar(max)) AS [TransformViews],
    CAST(N'AdventureWorksBusinessVault.dbo.BH_SalesPerson' AS nvarchar(512)) AS [SuspectSide],
    CAST(CONCAT(N'HashKey=', COALESCE(CONVERT(nvarchar(4000), [dq_left].[HashKey]), N'<NULL>')) AS nvarchar(max)) AS [KeyValues],
    CAST(1 AS bigint) AS [SuspectCount]
FROM [AdventureWorksBusinessVault].[dbo].[BH_SalesPerson] AS [dq_left]
WHERE NOT EXISTS
(
    SELECT 1
    FROM [AdventureWorksBusinessVault].[dbo].[BL_SalesPersonPerson] AS [dq_right]
    WHERE [dq_left].[HashKey] = [dq_right].[SalesPersonHashKey]
)
GO
CREATE OR ALTER VIEW [dq].[r_OuterJoinNullExpansion.JoinPattern.16.237] AS SELECT
    CAST(N'Unexpected NULLs from outer joins' AS nvarchar(128)) AS [DQView],
    CAST(N'Unexpected NULLs from outer joins' AS nvarchar(128)) AS [Issue],
    CAST(N'Unexpected NULLs from outer joins' AS nvarchar(128)) AS [FindingTitle],
    CAST(N'Optionality' AS nvarchar(128)) AS [FindingCategory],
    CAST(N'RuntimeCheck' AS nvarchar(64)) AS [OutputMode],
    CAST(N'OuterJoinNullExpansion.JoinPattern.16.237' AS nvarchar(256)) AS [CandidateId],
    CAST(N'OuterJoinNullExpansion' AS nvarchar(128)) AS [CandidateKind],
    CAST(N'AdventureWorksBusinessVault.dbo.BH_SalesPerson -> AdventureWorksBusinessVault.dbo.BL_SalesPersonPerson' AS nvarchar(512)) AS [Relationship],
    CAST(N'AdventureWorksBusinessVault.dbo.BH_SalesPerson -> AdventureWorksBusinessVault.dbo.BL_SalesPersonPerson' AS nvarchar(512)) AS [RelationshipLabel],
    CAST(NULL AS nvarchar(512)) AS [ReferencingObject],
    CAST(NULL AS nvarchar(512)) AS [ReferencedObject],
    CAST(NULL AS nvarchar(512)) AS [CheckedObject],
    CAST(NULL AS nvarchar(512)) AS [SuspectSide],
    CAST(NULL AS nvarchar(512)) AS [SuspectObject],
    CAST(NULL AS nvarchar(512)) AS [LookupObject],
    CAST(NULL AS nvarchar(512)) AS [RelatedObject],
    CAST(N'' AS nvarchar(512)) AS [CorpusRelationship],
    CAST(N'' AS nvarchar(max)) AS [CorpusRelationshipPattern],
    CAST(N'' AS nvarchar(max)) AS [DominantPattern],
    CAST(N'' AS nvarchar(max)) AS [OutlierPattern],
    CAST(N'Dim_Salesperson' AS nvarchar(max)) AS [TransformViews],
    CAST(COUNT_BIG(*) AS bigint) AS [RowsReturned],
    CAST(COUNT_BIG(*) AS bigint) AS [ResultRowCount],
    CAST(COUNT_BIG(*) AS bigint) AS [FindingGroupCount],
    CAST(COALESCE(SUM([SuspectCount]), 0) AS bigint) AS [TotalSuspectCount],
    CAST(COALESCE(SUM([SuspectCount]), 0) AS bigint) AS [SuspectRowCount],
    CAST(N'Find preserved rows for which this outer join supplies NULLs on the other side.' AS nvarchar(max)) AS [Explanation],
    CAST(N'Find preserved rows for which this outer join supplies NULLs on the other side.' AS nvarchar(max)) AS [FindingExplanation],
    CAST(N'Outlier evidence from unknown transforms and unknown occurrences (dominant ratio n/a, outlier ratio n/a). Confidence Low: No additional calibration details.' AS nvarchar(max)) AS [EvidenceSummary],
    CAST(NULL AS bigint) AS [EvidenceOccurrenceCount],
    CAST(NULL AS bigint) AS [OutlierOccurrenceCount],
    CAST(NULL AS bigint) AS [EvidenceTransformCount],
    CAST(NULL AS bigint) AS [OutlierTransformCount],
    CAST(NULL AS decimal(18,6)) AS [EvidenceConsensusRatio],
    CAST(NULL AS decimal(18,6)) AS [DominantConsensusRatio],
    CAST(NULL AS decimal(18,6)) AS [EvidenceOutlierRatio],
    CAST(NULL AS decimal(18,6)) AS [OutlierRatio],
    CAST(N'Low' AS nvarchar(16)) AS [EvidenceQuality],
    CAST(N'Low' AS nvarchar(16)) AS [ConfidenceBand],
    CAST(N'No corpus evidence row was found for this candidate.' AS nvarchar(max)) AS [ConfidenceReason],
    CAST(N'' AS nvarchar(max)) AS [EvidenceDiversitySummary],
    CAST(N'Confidence Low: no persisted corpus evidence metrics.' AS nvarchar(max)) AS [ConfidenceSummary],
    CAST(NULL AS bigint) AS [DistinctTransformCount],
    CAST(NULL AS bigint) AS [DistinctSourceTransformCount],
    CAST(NULL AS bigint) AS [DistinctSourceObjectCount],
    CAST(NULL AS bigint) AS [DistinctRelationshipPatternCount],
    CAST(NULL AS bigint) AS [EffectiveTransformCount],
    CAST(CASE WHEN COUNT_BIG(*) > 0 THEN N'Review returned rows' ELSE N'No rows returned' END AS nvarchar(128)) AS [RecommendedAction],
    CAST(N'Runtime counts' AS nvarchar(64)) AS [RuntimeCountStatus],
    CAST(N'dq.v_OuterJoinNullExpansion.JoinPattern.16.237' AS nvarchar(512)) AS [GeneratedView],
    CAST(CASE WHEN COUNT_BIG(*) > 0 THEN N'SELECT * FROM [dq].[v_OuterJoinNullExpansion.JoinPattern.16.237] ORDER BY [Relationship], [KeyValues];' ELSE NULL END AS nvarchar(max)) AS [ReviewQuery],
    CAST(N'SELECT * FROM [dq].[v_OuterJoinNullExpansion.JoinPattern.16.237] ORDER BY [Relationship], [KeyValues];' AS nvarchar(max)) AS [DetailQuery],
    CAST(N'' AS nvarchar(max)) AS [TransformViewQuery],
    CAST(N'' AS nvarchar(max)) AS [SupportingTransformQuery]
FROM [dq].[v_OuterJoinNullExpansion.JoinPattern.16.237]
GO

IF SCHEMA_ID(N'dq') IS NULL EXEC(N'CREATE SCHEMA [dq]');
GO

CREATE OR ALTER VIEW [dq].[v_ReviewChecks] AS
SELECT CAST(v.CandidateId AS nvarchar(256)) AS CandidateId,
       CAST(v.SummaryView AS sysname) AS SummaryView, CAST(v.DetailView AS sysname) AS DetailView,
       CAST(v.CheckName AS nvarchar(256)) AS CheckName, CAST(v.MatchProbe AS nvarchar(max)) AS MatchProbe,
       CAST(v.EvidenceQuery AS nvarchar(max)) AS EvidenceQuery, CAST(v.CheckHint AS nvarchar(max)) AS CheckHint
FROM (VALUES
    (N'JoinMultiplicityExplosion.JoinPattern.16.236', N'r_JoinMultiplicityExplosion.JoinPattern.16.236', N'v_JoinMultiplicityExplosion.JoinPattern.16.236', N'JoinMultiplicityExplosion:JoinPattern.16', N'SELECT @Matched = COUNT_BIG(CASE WHEN m.Matches > 0 THEN 1 END),
       @Repeated = COUNT_BIG(CASE WHEN m.Matches > 1 THEN 1 END),
       @Maximum = MAX(m.Matches)
FROM [AdventureWorksBusinessVault].[dbo].[BH_SalesPerson] AS a
CROSS APPLY (SELECT COUNT_BIG(*) AS Matches FROM [AdventureWorksBusinessVault].[dbo].[BL_SalesPersonPerson] AS b WHERE a.[HashKey] = b.[SalesPersonHashKey]) AS m;', N'SELECT DISTINCT TOP (20) a.[HashKey] AS [BH_SalesPerson.HashKey], b.[SalesPersonHashKey] AS [BL_SalesPersonPerson.SalesPersonHashKey], m.Matches AS MatchesPerInputRow
FROM [AdventureWorksBusinessVault].[dbo].[BH_SalesPerson] AS a
CROSS APPLY (SELECT COUNT_BIG(*) AS Matches FROM [AdventureWorksBusinessVault].[dbo].[BL_SalesPersonPerson] AS b WHERE a.[HashKey] = b.[SalesPersonHashKey]) AS m
INNER JOIN [AdventureWorksBusinessVault].[dbo].[BL_SalesPersonPerson] AS b ON a.[HashKey] = b.[SalesPersonHashKey]
WHERE m.Matches > 1
ORDER BY MatchesPerInputRow DESC, a.[HashKey], b.[SalesPersonHashKey];', N'Can one BH_SalesPerson row match several rows in BL_SalesPersonPerson?'),
    (N'JoinOrphan.JoinPattern.16.235', N'r_JoinOrphan.JoinPattern.16.235', N'v_JoinOrphan.JoinPattern.16.235', N'JoinOrphan:JoinPattern.16', NULL, N'SELECT TOP (20) a.[HashKey] AS [BH_SalesPerson.HashKey], b.[SalesPersonHashKey] AS [BL_SalesPersonPerson.SalesPersonHashKey]
FROM [AdventureWorksBusinessVault].[dbo].[BH_SalesPerson] AS a
RIGHT JOIN [AdventureWorksBusinessVault].[dbo].[BL_SalesPersonPerson] AS b ON a.[HashKey] = b.[SalesPersonHashKey]
WHERE a.[HashKey] IS NULL
ORDER BY b.[SalesPersonHashKey];', N'Should each BL_SalesPersonPerson row have a match in BH_SalesPerson?'),
    (N'OuterJoinNullExpansion.JoinPattern.16.237', N'r_OuterJoinNullExpansion.JoinPattern.16.237', N'v_OuterJoinNullExpansion.JoinPattern.16.237', N'OuterJoinNullExpansion:JoinPattern.16', NULL, N'SELECT TOP (20) a.[HashKey] AS [BH_SalesPerson.HashKey], b.[SalesPersonHashKey] AS [BL_SalesPersonPerson.SalesPersonHashKey]
FROM [AdventureWorksBusinessVault].[dbo].[BH_SalesPerson] AS a
LEFT JOIN [AdventureWorksBusinessVault].[dbo].[BL_SalesPersonPerson] AS b ON a.[HashKey] = b.[SalesPersonHashKey]
WHERE b.[SalesPersonHashKey] IS NULL
ORDER BY a.[HashKey];', N'Should each BH_SalesPerson row have a match in BL_SalesPersonPerson?')
) v(CandidateId, SummaryView, DetailView, CheckName, MatchProbe, EvidenceQuery, CheckHint);
GO
CREATE OR ALTER VIEW [dq].[v_ReviewCheckTransforms] AS
SELECT CAST(v.CandidateId AS nvarchar(256)) AS CandidateId,
       CAST(v.TransformScriptId AS nvarchar(512)) COLLATE Latin1_General_100_BIN2 AS TransformScriptId,
       CAST(v.TransformName AS nvarchar(512)) COLLATE Latin1_General_100_BIN2 AS [Transform]
FROM (VALUES
    (N'JoinMultiplicityExplosion.JoinPattern.16.236', N'TransformScript:16', N'Dim_Salesperson'),
    (N'JoinOrphan.JoinPattern.16.235', N'TransformScript:16', N'Dim_Salesperson'),
    (N'OuterJoinNullExpansion.JoinPattern.16.237', N'TransformScript:16', N'Dim_Salesperson')
) v(CandidateId, TransformScriptId, TransformName);
GO
CREATE OR ALTER VIEW [dq].[v_DataQualityReview] AS
WITH LatestFullRun AS
(
    SELECT MAX(RunId) AS RunId
    FROM [MetaDQ].[dbo].[RunLog]
    WHERE SourceDatabaseName = DB_NAME() AND TransformScriptId IS NULL
      AND Status IN (N'Completed', N'CompletedWithErrors')
), LatestTransformRun AS
(
    SELECT TransformScriptId COLLATE Latin1_General_100_BIN2 AS TransformScriptId, MAX(RunId) AS RunId
    FROM [MetaDQ].[dbo].[RunLog]
    WHERE SourceDatabaseName = DB_NAME() AND TransformScriptId IS NOT NULL
      AND Status IN (N'Completed', N'CompletedWithErrors')
    GROUP BY TransformScriptId COLLATE Latin1_General_100_BIN2
), ReviewScope AS
(
    SELECT c.CandidateId, c.CheckName, c.CheckHint, s.Transform, s.TransformScriptId,
           CASE WHEN f.RunId IS NULL OR t.RunId > f.RunId THEN t.RunId ELSE f.RunId END AS RunId
    FROM [dq].[v_ReviewChecks] AS c
    LEFT JOIN [dq].[v_ReviewCheckTransforms] AS s ON s.CandidateId = c.CandidateId
    LEFT JOIN LatestTransformRun AS t ON t.TransformScriptId = s.TransformScriptId
    CROSS JOIN LatestFullRun AS f
)
SELECT COALESCE(c.Transform COLLATE DATABASE_DEFAULT, r.Transforms COLLATE DATABASE_DEFAULT) AS [Transform],
       COALESCE(r.FindingTitle, c.CheckName) AS [Check],
       CASE WHEN r.ReviewedAtUtc IS NOT NULL THEN N'No issue'
     ELSE COALESCE(r.Outcome, N'Not checked') END AS [Outcome],
       CASE WHEN r.CheckNo IS NOT NULL THEN
           CONCAT(N'EXEC ', QUOTENAME(DB_NAME()), N'.dq.Explain @CheckNo = ', r.CheckNo,
                  N', @RunId = ', r.RunId, N';')
       END AS [Investigate]
FROM ReviewScope AS c
LEFT JOIN [MetaDQ].[dbo].[CheckReview] AS r
  ON r.RunId = c.RunId AND r.CandidateId COLLATE DATABASE_DEFAULT = c.CandidateId;
GO

CREATE OR ALTER PROCEDURE [dq].[Run]
    @IncludeClean bit = 0,
    @RunId bigint = NULL OUTPUT,
    @Transform nvarchar(512) = NULL,
    @All bit = 0,
    @Help bit = 0
AS
BEGIN
    SET NOCOUNT ON;
    SET @RunId = NULL;

    IF @Help = 1
    BEGIN
        DECLARE @RunCommand nvarchar(300) = N'EXEC ' + QUOTENAME(DB_NAME()) + N'.dq.Run';
        DECLARE @ExampleTransform nvarchar(512), @ScopedCommand nvarchar(max);
        SELECT TOP (1) @ExampleTransform = TransformScriptId
        FROM [dq].[v_ReviewCheckTransforms]
        ORDER BY [Transform], TransformScriptId;

        IF @ExampleTransform IS NOT NULL
            SET @ScopedCommand = @RunCommand + N' @Transform = N''' + REPLACE(@ExampleTransform, N'''', N'''''') + N'''';

        SELECT [SQL], [What it does]
        FROM (VALUES
            (1, @RunCommand + N';', N'List the checks and their last saved results.'),
            (2, @ScopedCommand + N';', N'Run the checks for one transform. Pass its unique name or script ID to @Transform.'),
            (3, @ScopedCommand + N', @IncludeClean = 1;', N'Run a transform and include checks that found no rows.'),
            (4, @RunCommand + N' @All = 1;', N'Run every deployed check. Use for an intentional full run.'),
            (5, NULL, N'Use Next step on a saved result to open its evidence. Use Mark no issue there to record a review decision.')
        ) AS help([Position], [SQL], [What it does])
        WHERE [SQL] IS NOT NULL OR [Position] = 5
        ORDER BY [Position];
        RETURN;
    END;

    IF @Transform IS NULL AND ISNULL(@All, 0) = 0
    BEGIN
        WITH LatestFullRun AS
(
    SELECT MAX(RunId) AS RunId
    FROM [MetaDQ].[dbo].[RunLog]
    WHERE SourceDatabaseName = DB_NAME() AND TransformScriptId IS NULL
      AND Status IN (N'Completed', N'CompletedWithErrors')
), LatestTransformRun AS
(
    SELECT TransformScriptId COLLATE Latin1_General_100_BIN2 AS TransformScriptId, MAX(RunId) AS RunId
    FROM [MetaDQ].[dbo].[RunLog]
    WHERE SourceDatabaseName = DB_NAME() AND TransformScriptId IS NOT NULL
      AND Status IN (N'Completed', N'CompletedWithErrors')
    GROUP BY TransformScriptId COLLATE Latin1_General_100_BIN2
), ReviewScope AS
(
    SELECT c.CandidateId, c.CheckName, c.CheckHint, s.Transform, s.TransformScriptId,
           CASE WHEN f.RunId IS NULL OR t.RunId > f.RunId THEN t.RunId ELSE f.RunId END AS RunId
    FROM [dq].[v_ReviewChecks] AS c
    LEFT JOIN [dq].[v_ReviewCheckTransforms] AS s ON s.CandidateId = c.CandidateId
    LEFT JOIN LatestTransformRun AS t ON t.TransformScriptId = s.TransformScriptId
    CROSS JOIN LatestFullRun AS f
), ListedChecks AS
        (
            SELECT COALESCE(c.Transform COLLATE DATABASE_DEFAULT, r.Transforms COLLATE DATABASE_DEFAULT) AS [Transform],
       COALESCE(r.FindingTitle, c.CheckName) AS [Check],
       CASE
    WHEN r.ReviewedAtUtc IS NOT NULL THEN CONCAT_WS(N' ', N'No issue.', r.ReviewReason COLLATE DATABASE_DEFAULT)
    WHEN r.Outcome = N'Check failed' THEN N'The SQL check failed. Open the error before relying on it.'
    WHEN r.Outcome = N'No rows found' THEN N'The last run found no rows for this check.'
    WHEN r.Outcome = N'Review transform pattern' THEN
        CONCAT_WS(N' ', N'The transform differs from the common pattern.', c.CheckHint)
    WHEN r.Outcome = N'Review affected rows' THEN
        CONCAT_WS(N' ',
            CASE
                WHEN r.CandidateKind IN (N'JoinOrphan', N'OuterJoinNullExpansion', N'ImpliedForeignKeyMissingReference') AND r.SuspectRows IS NOT NULL THEN
                    CONCAT(r.SuspectRows, CASE WHEN r.SuspectRows = 1 THEN N' row had no match.' ELSE N' rows had no match.' END)
                WHEN r.CandidateKind IN (N'JoinMultiplicityExplosion', N'OutputDuplicateRisk') AND r.SuspectRows IS NOT NULL THEN
                    CONCAT(r.FindingGroups, CASE WHEN r.FindingGroups = 1 THEN N' shared join key produced ' ELSE N' shared join keys produced ' END,
                           r.SuspectRows, N' joined rows.')
                WHEN r.CandidateKind = N'ImpliedUniqueKeyViolation' THEN CONCAT(r.FindingGroups, N' lookup keys repeated.')
                ELSE N'The last run found evidence to review.'
            END, c.CheckHint)
    ELSE CONCAT_WS(N' ', N'Not yet checked.', c.CheckHint)
END AS [Why look],
       CASE WHEN r.CheckNo IS NOT NULL THEN
           CONCAT(N'EXEC ', QUOTENAME(DB_NAME()), N'.dq.Explain @CheckNo = ', r.CheckNo,
                  N', @RunId = ', r.RunId, N';')
       WHEN c.TransformScriptId IS NOT NULL THEN
    CONCAT(N'EXEC ', QUOTENAME(DB_NAME()), N'.dq.Run @Transform = N''',
           REPLACE(c.TransformScriptId, N'''', N''''''), N''';')
       END AS [Next step], CASE WHEN r.ReviewedAtUtc IS NOT NULL THEN N'No issue'
     ELSE COALESCE(r.Outcome, N'Not checked') END AS [Outcome], c.CandidateId, c.TransformScriptId AS TransformScriptId
FROM ReviewScope AS c
LEFT JOIN [MetaDQ].[dbo].[CheckReview] AS r
  ON r.RunId = c.RunId AND r.CandidateId COLLATE DATABASE_DEFAULT = c.CandidateId
        )
        SELECT * INTO #ListedChecks FROM ListedChecks;

        SELECT entries.[Item], entries.[Value]
        FROM (
            SELECT COUNT_BIG(*) AS ChecksListed,
                   COUNT_BIG(CASE WHEN Outcome IN (N'Review affected rows', N'Review transform pattern') THEN 1 END) AS NeedsReview,
                   COUNT_BIG(CASE WHEN Outcome = N'No issue' THEN 1 END) AS NoIssue,
                   COUNT_BIG(CASE WHEN Outcome = N'No rows found' THEN 1 END) AS NoFindings,
                   COUNT_BIG(CASE WHEN Outcome IN (N'Check failed', N'Run interrupted') THEN 1 END) AS CheckErrors,
                   COUNT_BIG(CASE WHEN Outcome = N'Not checked' THEN 1 END) AS NotChecked
            FROM #ListedChecks
        ) AS totals
        CROSS APPLY (VALUES
            (1, N'Checks listed', CONVERT(nvarchar(20), totals.ChecksListed)),
            (2, N'Needs review', CONVERT(nvarchar(20), totals.NeedsReview)),
            (3, N'No issue', CONVERT(nvarchar(20), totals.NoIssue)),
            (4, N'No findings', CONVERT(nvarchar(20), totals.NoFindings)),
            (5, N'Check errors', CONVERT(nvarchar(20), totals.CheckErrors)),
            (6, N'Not yet checked', CONVERT(nvarchar(20), totals.NotChecked)),
            (7, N'How to use', N'Copy the SQL from Next step. To run one transform, pass its name to @Transform.'),
            (8, N'Help', CONCAT(N'EXEC ', QUOTENAME(DB_NAME()), N'.dq.Run @Help = 1;'))
        ) AS entries([Position], [Item], [Value])
        ORDER BY entries.[Position];

        SELECT [Transform], [Check], [Why look], [Next step]
        FROM #ListedChecks
        ORDER BY [Transform], [Check], CandidateId, TransformScriptId;
        RETURN;
    END;

    IF @Transform IS NOT NULL AND @All = 1
        THROW 51000, N'Choose a transform or request all checks.', 1;

    DECLARE @TransformScriptId nvarchar(512), @Matches int;
    IF @Transform IS NOT NULL
    BEGIN
        SELECT TOP (1) @TransformScriptId = TransformScriptId
        FROM [dq].[v_ReviewCheckTransforms]
        WHERE TransformScriptId = @Transform COLLATE Latin1_General_100_BIN2;

        IF @TransformScriptId IS NULL
        BEGIN
            SELECT @TransformScriptId = MIN(TransformScriptId), @Matches = COUNT(DISTINCT TransformScriptId)
            FROM [dq].[v_ReviewCheckTransforms]
            WHERE [Transform] = @Transform COLLATE Latin1_General_100_BIN2;
            IF @Matches <> 1
                THROW 51000, N'This transform name is unknown or ambiguous. Use a unique name or the transform script ID.', 1;
        END;
    END;

    DECLARE @SourceDatabaseName sysname = DB_NAME();
    EXEC [MetaDQ].[dbo].[Run]
        @SourceDatabaseName = @SourceDatabaseName,
        @RunId = @RunId OUTPUT,
        @EmitResults = 0,
        @TransformScriptId = @TransformScriptId;

    SELECT COALESCE(run.TransformName COLLATE DATABASE_DEFAULT, r.Transforms COLLATE DATABASE_DEFAULT) AS [Transform],
       COALESCE(r.FindingTitle, c.CheckName) AS [Check],
       CASE
    WHEN r.ReviewedAtUtc IS NOT NULL THEN CONCAT_WS(N' ', N'No issue.', r.ReviewReason COLLATE DATABASE_DEFAULT)
    WHEN r.Outcome = N'Check failed' THEN N'The SQL check failed. Open the error before relying on it.'
    WHEN r.Outcome = N'No rows found' THEN N'The last run found no rows for this check.'
    WHEN r.Outcome = N'Review transform pattern' THEN
        CONCAT_WS(N' ', N'The transform differs from the common pattern.', c.CheckHint)
    WHEN r.Outcome = N'Review affected rows' THEN
        CONCAT_WS(N' ',
            CASE
                WHEN r.CandidateKind IN (N'JoinOrphan', N'OuterJoinNullExpansion', N'ImpliedForeignKeyMissingReference') AND r.SuspectRows IS NOT NULL THEN
                    CONCAT(r.SuspectRows, CASE WHEN r.SuspectRows = 1 THEN N' row had no match.' ELSE N' rows had no match.' END)
                WHEN r.CandidateKind IN (N'JoinMultiplicityExplosion', N'OutputDuplicateRisk') AND r.SuspectRows IS NOT NULL THEN
                    CONCAT(r.FindingGroups, CASE WHEN r.FindingGroups = 1 THEN N' shared join key produced ' ELSE N' shared join keys produced ' END,
                           r.SuspectRows, N' joined rows.')
                WHEN r.CandidateKind = N'ImpliedUniqueKeyViolation' THEN CONCAT(r.FindingGroups, N' lookup keys repeated.')
                ELSE N'The last run found evidence to review.'
            END, c.CheckHint)
    ELSE CONCAT_WS(N' ', N'Not yet checked.', c.CheckHint)
END AS [Why look],
       CASE WHEN r.CheckNo IS NOT NULL THEN
           CONCAT(N'EXEC ', QUOTENAME(DB_NAME()), N'.dq.Explain @CheckNo = ', r.CheckNo,
                  N', @RunId = ', r.RunId, N';')
       END AS [Next step]
FROM [dq].[v_ReviewChecks] AS c CROSS JOIN [MetaDQ].[dbo].[RunLog] AS run
LEFT JOIN [MetaDQ].[dbo].[CheckReview] AS r
  ON r.RunId = run.RunId AND r.CandidateId COLLATE DATABASE_DEFAULT = c.CandidateId
    WHERE run.RunId = @RunId AND r.CheckNo IS NOT NULL
      AND (@IncludeClean = 1 OR r.Outcome <> N'No rows found')
    ORDER BY [Transform], [Check], c.CandidateId;
END;
GO
CREATE OR ALTER PROCEDURE [dq].[Explain]
    @CheckNo bigint,
    @RunId bigint = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @SourceDatabase sysname = DB_NAME();
    IF @RunId IS NULL
        SELECT TOP (1) @RunId = [RunId]
        FROM [MetaDQ].[dbo].[RunLog]
        WHERE [SourceDatabaseName] = @SourceDatabase
        ORDER BY [RunId] DESC;

    DECLARE @Kind nvarchar(128), @Mode nvarchar(64), @Outcome nvarchar(64),
            @Title nvarchar(256), @Relationship nvarchar(512), @Transforms nvarchar(max),
            @DetailView sysname, @Error nvarchar(max), @Probe nvarchar(max), @EvidenceQuery nvarchar(max),
            @CandidateId nvarchar(256), @Groups bigint, @Rows bigint,
            @ScopedTransform nvarchar(512), @ReviewedBy sysname, @ReviewReason nvarchar(1000);

    SELECT @Kind = r.[CandidateKind], @Mode = r.[OutputMode], @Outcome = r.[Outcome],
           @Title = COALESCE(r.[FindingTitle], c.[CheckName], r.[CandidateId]),
           @Relationship = r.[CheckedRelationship], @Transforms = COALESCE(r.[TransformName], r.[Transforms]),
           @DetailView = c.[DetailView], @Probe = c.[MatchProbe], @EvidenceQuery = c.[EvidenceQuery], @CandidateId = r.[CandidateId],
           @Groups = r.[FindingGroups], @Rows = r.[SuspectRows],
           @ScopedTransform = r.[TransformName], @ReviewedBy = r.[ReviewedBy], @ReviewReason = r.[ReviewReason],
           @Error = CASE WHEN r.[Outcome] = N'Check failed' THEN r.[Explanation] END
    FROM [MetaDQ].[dbo].[CheckReview] AS r
    LEFT JOIN [dq].[v_ReviewChecks] AS c ON c.[CandidateId] = r.[CandidateId] COLLATE DATABASE_DEFAULT
    WHERE r.[RunId] = @RunId AND r.[SourceDatabaseName] = @SourceDatabase AND r.[CheckNo] = @CheckNo;

    IF @Outcome IS NULL
        THROW 51000, N'Check not found for this run and database. Copy the command from dq.Run or dq.v_DataQualityReview.', 1;

    DECLARE @Observed nvarchar(max), @Decision nvarchar(max), @Current nvarchar(max), @EvidenceError nvarchar(max);
    DECLARE @Matched bigint, @Repeated bigint, @Maximum bigint;
    DECLARE @Parameters nvarchar(256) = N'@Matched bigint OUTPUT, @Repeated bigint OUTPUT, @Maximum bigint OUTPUT';

    IF @Probe IS NOT NULL AND @Outcome IN (N'Review affected rows', N'No rows found')
    BEGIN
        BEGIN TRY
            EXEC sys.sp_executesql @Probe, @Parameters, @Matched OUTPUT, @Repeated OUTPUT, @Maximum OUTPUT;
        END TRY
        BEGIN CATCH
            SET @EvidenceError = ERROR_MESSAGE();
        END CATCH;
    END;

    IF @Outcome = N'Review affected rows'
    BEGIN
        IF @Kind IN (N'JoinMultiplicityExplosion', N'OutputDuplicateRisk', N'ImpliedJoinFanoutRisk', N'ImpliedOutputDuplicateRisk')
        BEGIN
            SET @Observed = CONCAT(@Groups, N' join-key groups returned by the saved check (', @Rows, N' joined rows in those groups).');
            SET @Decision = N'Joined rows sharing a key can come from separate input rows. The saved check leaves the effect on individual rows and the output key unresolved.';
        END
        ELSE IF @Kind IN (N'OuterJoinNullExpansion', N'LeftJoinAgainstUsuallyMandatoryRelationship')
        BEGIN
            SET @Observed = CONCAT(@Rows, N' preserved rows had no match under the checked relationship.');
            SET @Decision = N'Each returned row has no match on the opposite side. If the relationship is required, check the missing lookup row or the join key. If the relationship is optional, keep the preserved row.';
        END
        ELSE IF @Kind IN (N'JoinOrphan', N'ImpliedForeignKeyMissingReference', N'InnerJoinAgainstUsuallyOptionalRelationship')
        BEGIN
            SET @Observed = CONCAT(@Rows, N' rows on the checked side had no match across the relationship.');
            SET @Decision = CASE WHEN @Kind = N'JoinOrphan'
                THEN N'Each returned row has no match on the opposite side. If the row holds a required reference, reconcile its key with the other table. If it is a lookup row, it had no references on the other side.'
                WHEN @Kind = N'ImpliedForeignKeyMissingReference'
                THEN N'Use the keys below to reconcile the checked references with the lookup. Check whether the missing key should be loaded or whether the reference should change.'
                ELSE N'These checked keys have no lookup match. For rows the transform must keep, review the inner join or load the missing lookup before running it.'
                END;
        END
        ELSE IF @Kind = N'ImpliedUniqueKeyViolation'
        BEGIN
            SET @Observed = CONCAT(@Groups, N' lookup key groups repeated in the checked table.');
            SET @Decision = N'If this combination of key columns must be unique, resolve the repeated records for the displayed keys. If the records represent distinct business entities, include the distinguishing column in the join.';
        END
        ELSE
            SET @Observed = CONCAT(@Groups, N' results were saved by this check.');
    END
    ELSE IF @Outcome = N'Review transform pattern'
    BEGIN
        SET @Observed = N'The saved comparison found a relationship or filter written differently in these transforms.';
        SET @Decision = CASE @Kind
            WHEN N'MissingCommonFilter' THEN N'Compare the displayed filter conditions. Decide whether this transform should include the rows that the common filter excludes.'
            WHEN N'IncompleteCompositeJoin' THEN N'Compare the displayed join conditions. Check whether the key column missing from the different condition is required to identify one match.'
            WHEN N'SuspiciousExtraJoinPredicate' THEN N'Compare the displayed conditions. Check whether the additional condition should exclude rows from this transform.'
            WHEN N'MinorityColumnEquivalence' THEN N'Compare the columns in the displayed conditions. Check which of those keys represents the relationship this transform needs.'
            ELSE N'Compare the common and different conditions below. Confirm which one represents the relationship for the listed transform before changing it.'
            END;
    END
    ELSE IF @Outcome = N'No rows found'
        SET @Observed = N'This check returned zero rows in the saved run.';
    ELSE IF @Outcome = N'Check failed'
        SET @Decision = N'SQL Server stopped this check. Resolve the error below, then rerun the checks to obtain a result.';

    IF @Repeated IS NOT NULL
    BEGIN
        SET @Current = CASE WHEN @Matched = 0
            THEN N'No input row matches on the modeled base-table keys now. This data cannot demonstrate how many matches a populated key would get.'
            WHEN @Repeated = 0
            THEN CONCAT(@Matched, N' input rows matched; each had exactly one match on these base-table keys.')
            ELSE CONCAT(@Repeated, N' input rows matched more than one row on these base-table keys. The most matches for one input row was ', @Maximum, N'.')
            END;
        SET @Decision = CASE WHEN @Matched = 0
            THEN N'If inputs should match in this relationship, check the join keys or the load of the matching table.'
            WHEN @Repeated = 0
            THEN N'No correction is indicated for reuse of these keys. This measurement covers the named base-table join; output grain is a separate check.'
            ELSE N'For each key below, MatchesPerInputRow is the number of matches per input row. If each input should match once, correct the repeated lookup keys or qualify the join with the key column that distinguishes those rows.'
            END;
        IF @Repeated = 0
            SET @EvidenceQuery = NULL;
    END
    ELSE IF @Outcome = N'Review affected rows' AND @Mode = N'RuntimeCheck' AND @DetailView IS NOT NULL
    BEGIN
        IF @EvidenceQuery IS NULL OR @Probe IS NOT NULL
        BEGIN
            SET @EvidenceQuery = N'SELECT TOP (20) [Relationship], [SuspectSide] AS [Checked table], [SuspectCount] AS [Rows counted]
FROM [dq].' + QUOTENAME(@DetailView) + N'
ORDER BY [SuspectCount] DESC, [Relationship], [KeyValues];';
            SET @Current = N'The sample uses current data. This check has no resolved typed key query; the sample identifies the relationship and checked side.';
        END
        ELSE
            SET @Current = N'The sample uses current data. An empty grid means the evidence query found no matching issues now.';
    END
    ELSE IF @Outcome = N'Review affected rows' AND @DetailView IS NULL
        SET @Current = N'The detail view for this saved check is no longer deployed.';
    ELSE IF @Outcome = N'Review transform pattern'
        SET @EvidenceQuery = N'SELECT TOP (20) [RelationshipLabel] AS [Relationship], [TransformViews] AS [Transforms],
       [DominantPattern] AS [Common condition], [OutlierPattern] AS [Different condition]
FROM [MetaDQ].[dbo].[FindingLog]
WHERE [RunId] = ' + CONVERT(nvarchar(20), @RunId) + N' AND [CandidateId] = N'''
       + REPLACE(@CandidateId, N'''', N'''''') + N'''
ORDER BY [RelationshipLabel], [OutlierPattern], [FindingId];';
    ELSE
        SET @EvidenceQuery = NULL;

    IF @EvidenceQuery IS NOT NULL
        SET @EvidenceQuery = N'USE ' + QUOTENAME(@SourceDatabase) + N';' + NCHAR(10) + @EvidenceQuery;

    SELECT [Topic], [WhatToKnow]
    FROM (VALUES
        (1, N'Check', CONVERT(nvarchar(max), @Title)),
        (2, N'Saved result', COALESCE(@Observed, N'-')),
        (3, N'Transform', @Transforms),
        (4, N'Relationship', @Relationship),
        (5, N'What the data shows now', @Current),
        (6, N'What to do', @Decision),
        (7, N'SQL error', @Error),
        (8, N'Match check error', @EvidenceError),
        (9, N'Evidence query', @EvidenceQuery),
        (10, N'Review', CASE WHEN @ReviewedBy IS NOT NULL THEN CONCAT(N'No issue (', @ReviewedBy, N')') END),
        (11, N'Review reason', @ReviewReason),
        (12, N'Mark no issue', CASE WHEN @ScopedTransform IS NOT NULL AND @ReviewedBy IS NULL
                                      AND @Outcome IN (N'Review affected rows', N'Review transform pattern') THEN
            CONCAT(N'EXEC ', QUOTENAME(@SourceDatabase), N'.dq.MarkNoIssue @RunId = ', @RunId,
                   N', @CheckNo = ', @CheckNo, N';') END)
    ) AS notes([Position], [Topic], [WhatToKnow])
    WHERE NULLIF([WhatToKnow], N'') IS NOT NULL
    ORDER BY [Position];

    IF @EvidenceQuery IS NOT NULL
    BEGIN TRY
        EXEC sys.sp_executesql @EvidenceQuery;
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS [Evidence error];
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE [dq].[MarkNoIssue]
    @RunId bigint,
    @CheckNo bigint,
    @Reason nvarchar(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CandidateId nvarchar(256);
    SELECT @CandidateId = [CandidateId]
    FROM [MetaDQ].[dbo].[CheckReview]
    WHERE [RunId] = @RunId AND [CheckNo] = @CheckNo AND [SourceDatabaseName] = DB_NAME()
      AND [TransformName] IS NOT NULL AND [RunStatus] IN (N'Completed', N'CompletedWithErrors')
      AND [Outcome] IN (N'Review affected rows', N'Review transform pattern');

    IF @CandidateId IS NULL
        THROW 51000, N'No reviewable finding was found. Run the checks for one transform and use the Mark no issue command from dq.Explain.', 1;

    INSERT INTO [MetaDQ].[dbo].[FindingReview] ([RunId], [CandidateId], [ReviewedBy], [Reason])
    SELECT @RunId, @CandidateId, ORIGINAL_LOGIN(), NULLIF(TRIM(@Reason), N'')
    WHERE NOT EXISTS
    (
        SELECT 1 FROM [MetaDQ].[dbo].[FindingReview] WITH (UPDLOCK, HOLDLOCK)
        WHERE [RunId] = @RunId AND [CandidateId] = @CandidateId
    );

    SELECT N'No issue' AS [Review], [ReviewedBy], [Reason]
    FROM [MetaDQ].[dbo].[FindingReview]
    WHERE [RunId] = @RunId AND [CandidateId] = @CandidateId;
END;
GO
