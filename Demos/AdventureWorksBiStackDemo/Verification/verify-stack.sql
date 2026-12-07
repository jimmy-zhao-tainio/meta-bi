SET NOCOUNT ON;

IF DB_ID(N'AdventureWorks2022') IS NULL
    THROW 51000, N'AdventureWorks2022 is not available.', 1;

IF DB_ID(N'AdventureWorksRawVault') IS NULL
    THROW 51000, N'AdventureWorksRawVault is not available.', 1;

IF DB_ID(N'AdventureWorksBusinessVault') IS NULL
    THROW 51000, N'AdventureWorksBusinessVault is not available.', 1;

IF DB_ID(N'AdventureWorksAnalytics') IS NULL
    THROW 51000, N'AdventureWorksAnalytics is not available.', 1;

IF DB_ID(N'AdventureWorksMetaPipeline') IS NULL
    THROW 51000, N'AdventureWorksMetaPipeline is not available.', 1;

IF
(
    SELECT COUNT_BIG(*)
    FROM AdventureWorksRawVault.sys.columns AS columnContract
    INNER JOIN AdventureWorksRawVault.sys.tables AS tableContract
        ON tableContract.object_id = columnContract.object_id
    INNER JOIN AdventureWorksRawVault.sys.schemas AS schemaContract
        ON schemaContract.schema_id = tableContract.schema_id
    INNER JOIN AdventureWorksRawVault.sys.types AS typeContract
        ON typeContract.user_type_id = columnContract.user_type_id
    WHERE schemaContract.name = N'dbo'
      AND typeContract.name = N'int'
      AND typeContract.is_user_defined = 0
      AND ((tableContract.name = N'H_Product' AND columnContract.name = N'ProductID')
        OR (tableContract.name = N'HS_Product_Product' AND columnContract.name = N'DaysToManufacture'))
) <> 2
    THROW 51000, N'Raw ProductID and DaysToManufacture must retain native SQL Server int types.', 1;

IF EXISTS
(
    SELECT 1
    FROM AdventureWorks2022.Production.Product AS sourceProduct
    LEFT JOIN AdventureWorksRawVault.dbo.H_Product AS rawProduct
        ON rawProduct.ProductID = sourceProduct.ProductID
    OUTER APPLY
    (
        SELECT TOP (1) Name, DaysToManufacture
        FROM AdventureWorksRawVault.dbo.HS_Product_Product AS history
        WHERE history.HubHashKey = rawProduct.HashKey
        ORDER BY history.LoadTimestamp DESC, history.AuditId DESC
    ) AS currentProduct
    WHERE rawProduct.HashKey IS NULL
       OR currentProduct.DaysToManufacture IS NULL
       OR currentProduct.DaysToManufacture <> sourceProduct.DaysToManufacture
       OR currentProduct.Name IS NULL
       OR CONVERT(varbinary(max), currentProduct.Name) <> CONVERT(varbinary(max), sourceProduct.Name)
)
    THROW 51000, N'Raw product values or exact Unicode names differ from the source.', 1;

DECLARE @SourceSalesOrderRows bigint =
(
    SELECT COUNT_BIG(*)
    FROM AdventureWorks2022.Sales.SalesOrderHeader
);

DECLARE @SourceSalesLineRows bigint =
(
    SELECT COUNT_BIG(*)
    FROM AdventureWorks2022.Sales.SalesOrderDetail
);

DECLARE @SourceQuotaRows bigint =
(
    SELECT COUNT_BIG(*)
    FROM AdventureWorks2022.Sales.SalesPersonQuotaHistory
);

IF (SELECT COUNT_BIG(*) FROM AdventureWorksRawVault.dbo.H_SalesOrderHeader) <> @SourceSalesOrderRows
    THROW 51000, N'Raw Data Vault sales-order count does not match the source.', 1;

IF (SELECT COUNT_BIG(*) FROM AdventureWorksRawVault.dbo.H_SalesOrderDetail) <> @SourceSalesLineRows
    THROW 51000, N'Raw Data Vault sales-line count does not match the source.', 1;

IF (SELECT COUNT_BIG(*) FROM AdventureWorksBusinessVault.dbo.BH_SalesOrder) <> @SourceSalesOrderRows
    THROW 51000, N'Business Data Vault sales-order count does not match the source.', 1;

IF (SELECT COUNT_BIG(*) FROM AdventureWorksBusinessVault.dbo.BH_SalesOrderLine) <> @SourceSalesLineRows
    THROW 51000, N'Business Data Vault sales-line count does not match the source.', 1;

IF (SELECT COUNT_BIG(*) FROM AdventureWorksAnalytics.dw.Fact_SalesOrder) <> @SourceSalesOrderRows
    THROW 51000, N'Warehouse sales-order count does not match the source.', 1;

IF (SELECT COUNT_BIG(*) FROM AdventureWorksAnalytics.dw.Fact_SalesLine) <> @SourceSalesLineRows
    THROW 51000, N'Warehouse sales-line count does not match the source.', 1;

IF (SELECT COUNT_BIG(*) FROM AdventureWorksAnalytics.dw.Fact_SalespersonQuota) <> @SourceQuotaRows
    THROW 51000, N'Warehouse salesperson-quota count does not match the source.', 1;

IF EXISTS
(
    SELECT SalesOrderID
    FROM AdventureWorksAnalytics.dw.Fact_SalesOrder
    GROUP BY SalesOrderID
    HAVING COUNT_BIG(*) <> 1
)
    THROW 51000, N'Warehouse sales-order grain is not unique.', 1;

IF EXISTS
(
    SELECT SalesOrderID, SalesOrderDetailID
    FROM AdventureWorksAnalytics.dw.Fact_SalesLine
    GROUP BY SalesOrderID, SalesOrderDetailID
    HAVING COUNT_BIG(*) <> 1
)
    THROW 51000, N'Warehouse sales-line grain is not unique.', 1;

IF EXISTS
(
    SELECT QuotaPeriodKey, SalespersonKey
    FROM AdventureWorksAnalytics.dw.Fact_SalespersonQuota
    GROUP BY QuotaPeriodKey, SalespersonKey
    HAVING COUNT_BIG(*) <> 1
)
    THROW 51000, N'Warehouse salesperson-quota grain is not unique.', 1;

DECLARE @SourceTotalDue decimal(38, 4) =
(
    SELECT SUM(CONVERT(decimal(38, 4), TotalDue))
    FROM AdventureWorks2022.Sales.SalesOrderHeader
);

DECLARE @WarehouseTotalDue decimal(38, 4) =
(
    SELECT SUM(CONVERT(decimal(38, 4), TotalDue))
    FROM AdventureWorksAnalytics.dw.Fact_SalesOrder
);

IF @SourceTotalDue <> @WarehouseTotalDue
    THROW 51000, N'Warehouse total due does not reconcile to the source.', 1;

DECLARE @SourceLineSales decimal(38, 4) =
(
    SELECT SUM(CONVERT(decimal(38, 4), LineTotal))
    FROM AdventureWorks2022.Sales.SalesOrderDetail
);

DECLARE @WarehouseLineSales decimal(38, 4) =
(
    SELECT SUM(CONVERT(decimal(38, 4), LineSalesAmount))
    FROM AdventureWorksAnalytics.dw.Fact_SalesLine
);

IF @SourceLineSales <> @WarehouseLineSales
    THROW 51000, N'Warehouse line sales do not reconcile to the source.', 1;

DECLARE @SourceQuotaAmount decimal(38, 4) =
(
    SELECT SUM(CONVERT(decimal(38, 4), SalesQuota))
    FROM AdventureWorks2022.Sales.SalesPersonQuotaHistory
);

DECLARE @WarehouseQuotaAmount decimal(38, 4) =
(
    SELECT SUM(CONVERT(decimal(38, 4), QuotaAmount))
    FROM AdventureWorksAnalytics.dw.Fact_SalespersonQuota
);

IF @SourceQuotaAmount <> @WarehouseQuotaAmount
    THROW 51000, N'Warehouse quota amount does not reconcile to the source.', 1;

-- Execute the complete deployed review once. Findings are wanted review
-- evidence; SQL errors still fail this batch and the owning CLI operation.
DECLARE @DataQualityRunId bigint;
EXEC MetaDQ.dbo.Run @SourceDatabaseName = N'AdventureWorksAnalytics', @RunId = @DataQualityRunId OUTPUT;

IF NOT EXISTS (SELECT 1 FROM MetaDQ.dbo.RunLog WHERE RunId = @DataQualityRunId AND Status = N'Completed')
    THROW 51000, N'One or more AdventureWorks Data Quality checks could not complete.', 1;

SELECT CandidateId, CandidateKind, TransformViews, ResultRowCount, RowsReturned
INTO #DataQualityReview
FROM MetaDQ.dbo.FindingLog
WHERE RunId = @DataQualityRunId;

DECLARE @DataQualityChecks bigint =
(
    SELECT COUNT_BIG(*)
    FROM #DataQualityReview
);

-- The 68 warehouse joins include 34 left joins. Each of the 15 ranked
-- reductions contributes a competing-row check and a first-place tie check.
IF @DataQualityChecks <> 200 OR EXISTS
(
    SELECT kind, checks
    FROM (VALUES (N'JoinOrphan', 68), (N'JoinMultiplicityExplosion', 68), (N'OuterJoinNullExpansion', 34),
                 (N'ForcedUniqueness', 15), (N'NonDeterministicRowSelection', 15)) AS expected(kind, checks)
    EXCEPT
    SELECT CandidateKind, COUNT(*) FROM #DataQualityReview GROUP BY CandidateKind
)
    THROW 51000, N'The warehouse DQ review is missing expected join or ranked-row checks.', 1;

-- Check both joins of Dim_Salesperson, including the link to the latest person profile.
IF (SELECT COUNT(*) FROM #DataQualityReview WHERE TransformViews = N'Dim_Salesperson'
    AND CandidateKind IN (N'JoinOrphan', N'JoinMultiplicityExplosion', N'OuterJoinNullExpansion')) <> 6 OR EXISTS
(
    SELECT CandidateKind FROM #DataQualityReview WHERE TransformViews = N'Dim_Salesperson'
        AND CandidateKind IN (N'JoinOrphan', N'JoinMultiplicityExplosion', N'OuterJoinNullExpansion')
    GROUP BY CandidateKind HAVING COUNT(*) <> 2
)
    THROW 51000, N'Both Dim_Salesperson joins must provide orphan, fanout and outer-null checks.', 1;

DECLARE @DataQualityChecksWithFindings bigint =
(
    SELECT COUNT_BIG(*)
    FROM #DataQualityReview
    WHERE COALESCE(ResultRowCount, RowsReturned, 0) <> 0
);

IF NOT EXISTS
(
    SELECT 1
    FROM AdventureWorksMetaPipeline.MetaPipeline.SchemaVersion
    WHERE Version = 7
)
    THROW 51000, N'The MetaPipeline operational schema is not at version 7.', 1;

DECLARE @LatestPipelineRun TABLE
(
    PipelineId nvarchar(128) NOT NULL PRIMARY KEY,
    PipelineRunId uniqueidentifier NOT NULL,
    Status nvarchar(32) NOT NULL,
    TransformScriptName nvarchar(512) NULL
);

WITH RankedPipelineRun AS
(
    SELECT
        PipelineId,
        PipelineRunId,
        Status,
        TransformScriptName,
        ROW_NUMBER() OVER
        (
            PARTITION BY PipelineId
            ORDER BY StartedAtUtc DESC, PipelineRunId DESC
        ) AS Recency
    FROM AdventureWorksMetaPipeline.MetaPipeline.PipelineRun
    WHERE PipelineId IN (N'SourceToRaw', N'RawToBusiness', N'BusinessToWarehouse')
)
INSERT @LatestPipelineRun (PipelineId, PipelineRunId, Status, TransformScriptName)
SELECT PipelineId, PipelineRunId, Status, TransformScriptName
FROM RankedPipelineRun
WHERE Recency = 1;

IF (SELECT COUNT_BIG(*) FROM @LatestPipelineRun) <> 3
    THROW 51000, N'Latest ETL evidence does not include all three pipelines.', 1;

IF EXISTS (SELECT 1 FROM @LatestPipelineRun WHERE Status <> N'Succeeded')
    THROW 51000, N'At least one latest ETL pipeline run did not succeed.', 1;

IF EXISTS (SELECT 1 FROM @LatestPipelineRun WHERE TransformScriptName IS NOT NULL)
    THROW 51000, N'Pipeline-level audit evidence incorrectly contains aggregate transform identity.', 1;

DECLARE @ExpectedTaskCount TABLE
(
    PipelineId nvarchar(128) NOT NULL PRIMARY KEY,
    TaskCount bigint NOT NULL
);

INSERT @ExpectedTaskCount (PipelineId, TaskCount)
VALUES
    (N'SourceToRaw', 53),
    (N'RawToBusiness', 47),
    (N'BusinessToWarehouse', 20);

IF EXISTS
(
    SELECT 1
    FROM @LatestPipelineRun AS pipeline
    INNER JOIN @ExpectedTaskCount AS expected
        ON expected.PipelineId = pipeline.PipelineId
    OUTER APPLY
    (
        SELECT
            COUNT_BIG(*) AS TaskCount,
            COUNT_BIG(taskRun.TransformScriptId) AS ScriptIdentityCount,
            COUNT_BIG(DISTINCT taskRun.TransformScriptId) AS DistinctScriptCount
        FROM AdventureWorksMetaPipeline.MetaPipeline.TaskRun AS taskRun
        WHERE taskRun.PipelineRunId = pipeline.PipelineRunId
    ) AS actual
    WHERE actual.TaskCount <> expected.TaskCount
       OR actual.ScriptIdentityCount <> expected.TaskCount
       OR actual.DistinctScriptCount <> expected.TaskCount
)
    THROW 51000, N'Latest ETL task evidence is incomplete or has duplicate transform identities.', 1;

SELECT
    N'AdventureWorks full stack verified' AS Status,
    @SourceSalesOrderRows AS SalesOrders,
    @SourceSalesLineRows AS SalesLines,
    @SourceQuotaRows AS SalespersonQuotas,
    @WarehouseTotalDue AS TotalDue,
    @WarehouseLineSales AS LineSales,
    @WarehouseQuotaAmount AS QuotaAmount,
    @DataQualityChecks AS DataQualityChecks,
    @DataQualityChecksWithFindings AS DataQualityChecksWithFindings;

SELECT
    CandidateKind,
    COUNT_BIG(*) AS Checks,
    SUM(CASE WHEN COALESCE(ResultRowCount, RowsReturned, 0) <> 0 THEN 1 ELSE 0 END) AS ChecksWithFindings,
    SUM(COALESCE(ResultRowCount, RowsReturned, 0)) AS FindingGroups
FROM #DataQualityReview
GROUP BY CandidateKind
ORDER BY CandidateKind;

DROP TABLE #DataQualityReview;
