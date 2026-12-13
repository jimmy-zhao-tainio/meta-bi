-- Grafana alert query. Use Table format with a threshold above zero.
SELECT [Source] AS [database], RuleObject AS [object], Finding AS [rule],
       CASE AlarmLevel WHEN N'Critical' THEN 2 WHEN N'Warning' THEN 1 ELSE 0 END AS severity
FROM dbo.MonitoringFindingLocations
WHERE RuleObject IS NOT NULL;
