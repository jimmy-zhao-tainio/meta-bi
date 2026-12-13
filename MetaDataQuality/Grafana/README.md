# MetaDataQuality

[Overview](overview.json) shows current checks, findings and rule alarms. [Table monitoring](table-monitoring.json) plots row counts and changes across refreshes. Both use the same MetaDQ data source.

## Installation

1. Deploy a current DataQualityToSql pack, or apply [MetaDQ.Operational.sql](../../MetaConvert/DataQualityToSql/MetaDQ.Operational.sql), [MetaDQ.Explain.sql](../../MetaConvert/DataQualityToSql/MetaDQ.Explain.sql), then [MetaDQ.Reporting.sql](../../MetaConvert/DataQualityToSql/MetaDQ.Reporting.sql) to an existing MetaDQ installation.
   To pick up changes to discovery rules, regenerate the MetaDataQuality workspace from the transforms and their binding analysis, then generate and deploy its SQL pack. Grafana reads the active assessment. Importing dashboard JSON or updating reporting views alone leaves that assessment in place.
2. Use Grafana 13.3 or later with its built-in data-driven Text visualization. In Grafana 13.3 this is a public preview. Enable both feature toggles in the server configuration and restart Grafana. Keep HTML sanitization enabled. [Grafana’s Text visualization release notes](https://grafana.com/whats-new/2026-09-30-build-data-driven-dashboards-with-the-updated-text-visualization/)

   ```ini
   [feature_toggles]
   enable = grafana.newTextPanel text.newFeatures
   ```

3. Configure the built-in Microsoft SQL Server data source with **MetaDQ** as its default database. Grant its dedicated reader SELECT on the summary function and finding locations view (also required when upgrading).

   ```sql
   USE [MetaDQ];
   GRANT SELECT ON OBJECT::dbo.DashboardSummary TO [GrafanaReader];
   GRANT SELECT ON OBJECT::dbo.MonitoringFindingLocations TO [GrafanaReader];
   ```

4. Import `overview.json`, select that data source and retain the supplied UID to replace the previous monitor. Earlier installations may have additional grants on diagnostic or historical views. Review those grants separately for the Grafana identity. [Grafana dashboard import](https://grafana.com/docs/grafana/latest/visualizations/dashboards/build-dashboards/import-dashboards/)

## Table monitoring

Run `meta-data-quality nightly` with the updated tools to register tables and collect the first estimates. Grant the dashboard reader access to the following objects in addition to `dbo.MonitoringFindingLocations`. Import [table-monitoring.json](table-monitoring.json) as a separate dashboard.

```sql
USE [MetaDQ];
GRANT SELECT ON OBJECT::dbo.MonitoredTables TO [GrafanaReader];
GRANT SELECT ON OBJECT::dbo.TableCountHistory TO [GrafanaReader];
GRANT SELECT ON OBJECT::dbo.TableCountRanking TO [GrafanaReader];
```

Select a database, time range and **Top** 5, 10 or 20. Select one **Table** to follow it regardless of rank. **Ranked tables** restores the comparison.

- **Row count** uses the latest estimate. **Growth**, **decline** and **change (%)** compare the last two observations in the period. Percentage ranks by magnitude and excludes zero starting counts.
- **Row count std. dev.** measures variation in table size. **Change std. dev.** measures variation in the net change per refresh. Each needs two valid values, so the latter needs at least three observations.
- **Missing counts** ranks gaps in the selected period. A missing count breaks the trend. An empty table has a count of zero.

The top strip covers the entire database. **Current rules** shows the latest rule status independently of the chart period. Rankings never raise alarms. Use [rules](../../scripts/DataQuality/README.md#monitor-table-changes) for explicit limits.

In SSMS, the same ranking is available through

```sql
SELECT QualifiedName, EstimatedRows, RowDelta, ChangePercent, CountDeviation, ChangeDeviation
FROM MetaDQ.dbo.TableCountRanking(N'SalesDb', DATEADD(day,-30,SYSUTCDATETIME()), SYSUTCDATETIME(), N'StdDev', 10, NULL)
ORDER BY Position;
```

## Checks and outcomes

Grafana and `MetaDQ.dbo.Dashboard` use the same summary. **Checks** counts the registered checks for each source. A check has a result once any of its placements has a valid outcome, including **No suspect rows**. **Open findings** counts target contract violations plus distinct checks awaiting review. A shared check counts once per source while any flagged placement awaits review. Marking the last flagged placement **no issue** removes the check from this total and preserves its outcome, evidence and review decision. Binding, validation and join comparison limitations have their own coverage counts.

Each placement uses its last valid result from a finished run within the same assessment. An execution error leaves that result and its review decision in place. A later clean result clears the finding. Both dashboards use the sources registered in `dbo.CheckSource`. After a source is unregistered, its assessments, runs, outcomes and review decisions remain available through `dbo.AssessmentHistory`, `dbo.MeasurementRuns` and `dbo.MeasurementEvidence`. If any flagged placement awaits review, the check appears once under **awaiting review**. It moves to **marked no issue** when all its current flagged placements have that recorded decision.

The transformation count comes from the current binding assessments and includes every assessed transformation. Grafana shows the count when it is available.

A review decision applies to a check definition at one transformation placement. A subsequent measurement updates its evidence and keeps the decision. An unchanged definition can keep its review when a new assessment assigns new IDs, provided both assessments identify the same transformation unambiguously within the source. When an older review lacks a definition fingerprint, MetaDataQuality can use the exact saved check SQL, result mode, and kind to establish the match. A changed definition starts awaiting review if it has a finding. A clean measurement clears the current finding and keeps its review available if the finding returns. Deploying a pack that drops a check or placement removes it from current findings and retains its reviewed measurement in history.

Use **Check SQL** to inspect the latest observation and follow **Original review evidence** back to the reviewed measurement and reason. Applying the reporting SQL preserves saved decisions. Deploy a regenerated check pack to capture definition fingerprints for new runs.

The sections below the headline show flagged checks (including checks marked no issue), target contract violations and coverage diagnostics. Bars use the same scale across databases within each section.

Run `EXEC MetaDQ.dbo.Dashboard;` in SSMS. The summary and check grid cover every registered placement. The **Object** column shows the transform, table or query. Use `@SourceDatabaseName` or `@Transform` to filter. Add `@Details=1` for category totals or transform diagnostics.

Both dashboards prioritize failed attempts and timeouts, including failures after a clean check. Expand a Grafana row for the saved observation and latest attempt. Copy **Check SQL** into SSMS to run a pending placement or open saved details. **Failed attempt** opens the error. **Show SQL** displays the saved queries. **Investigate** requests evidence. A subsequent clean transform check clears the row in Grafana and remains visible in SSMS.

[Application rules](../../scripts/DataQuality/README.md#add-business-rules) appear under their table, view or query file, including clear and empty results. One violation is critical by default. Expand a rule for its expectation, thresholds and counts. A query counts each returned row as a violation and has no percentage. **Rule alarms** count the highest threshold reached by each rule on its latest successful attempt. A later execution error suppresses that alarm and identifies the earlier evidence. Marking a finding **no issue** closes the review while preserving the measured alarm. Changes to thresholds alone keep that review. The dashboard displays alarms without sending notifications.

For table changes, **Baseline recorded** means the first successful observation. **Table changed** shows the reference run and observed count. Fixed tables stay critical while their content differs from the baseline. A review stays closed while the same deviation persists. Another edit opens a new review. A row-count review applies to one comparison. Use `SELECT * FROM MetaDQ.dbo.TableChanges ORDER BY RunId DESC;` for the full history.

For saved measurements and the thresholds used at the time, run

```sql
SELECT SourceDatabaseName, RuleName, CheckedAtUtc, CheckedRows, ViolatingRows,
       ViolationPercent, RepeatedKeys, ExcessRows, WarningRows, WarningPercent,
       CriticalRows, CriticalPercent, AlarmLevel
FROM MetaDQ.dbo.RuleMeasurements
ORDER BY RunId DESC, RuleName;
```

**Timed out** counts checks skipped by automatic runs. The last valid result and review remain visible within the same assessment. Redeploying an unchanged check keeps it paused without carrying earlier results into the new assessment. Open **Check SQL** and use **Run again** to retry that check.

## Notify the BI team

Create a [Grafana alert rule](https://grafana.com/docs/grafana/latest/alerting/examples/table-data/) with the dashboard's SQL Server data source. Paste [rule-alarms.sql](rule-alarms.sql), choose **Table** format and set the threshold to **above 0** for warnings and critical alarms or **above 1** for critical alarms only. Route notifications to the team's [contact point](https://grafana.com/docs/grafana/latest/alerting/configure-notifications/manage-contact-points/).

Each database, object and rule gets its own alert instance. The value is 2 for critical, 1 for warning and 0 for no active alarm. Execution errors and skipped checks need separate monitoring. Importing the dashboard alone sends no messages.
