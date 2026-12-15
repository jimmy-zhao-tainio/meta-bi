# MetaDataQuality

[Overview](overview.json) shows open findings, rule alarms and review decisions. [Table monitoring](table-monitoring.json) plots row counts and changes across refreshes. Both use the same MetaDQ data source.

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

4. Import `overview.json`, select that data source and retain the supplied UID to replace the previous overview. If the current overview already works, reimporting the JSON is the only step required for this layout update. Earlier installations may have additional grants on diagnostic or historical views. Review those grants separately for the Grafana identity. [Grafana dashboard import](https://grafana.com/docs/grafana/latest/visualizations/dashboards/build-dashboards/import-dashboards/)

## Table monitoring

Run `meta-data-quality nightly` to register tables and start collecting estimates. For an existing installation, update [MetaDQ.Reporting.sql](../../MetaConvert/DataQualityToSql/MetaDQ.Reporting.sql) before importing [table-monitoring.json](table-monitoring.json). Grant the dashboard reader access to these objects.

```sql
USE [MetaDQ];
GRANT SELECT ON OBJECT::dbo.MonitoredTables TO [GrafanaReader];
GRANT SELECT ON OBJECT::dbo.TableCountHistory TO [GrafanaReader];
GRANT SELECT ON OBJECT::dbo.TableCountRanking TO [GrafanaReader];
```

The dashboard opens on 30 days of estimated row counts across all registered databases. **Top** sets the maximum number of tables in each column to 5 (default), 10 or 20. Each line has its own scale. A gap means the count was unavailable. Hover for the count and full table name.

- **Largest tables** ranks by the latest row count.
- **Decreases** and **Increases** compare the last two refreshes. Changes beyond three standard deviations from the table's prior average change come first, ordered by distance from that average. Remaining places go to the largest changes in rows. The comparison needs two earlier changes and skips gaps.
- **Row count volatility** ranks tables by the standard deviation of daily row count changes over the last seven days. It uses the last count per UTC day and skips changes across gaps.

Rankings do not trigger alarms. Set [rules](../../scripts/DataQuality/README.md#monitor-table-changes) for explicit limits and review them in [Overview](overview.json).

## Review findings

**Open findings** uses the same count as `MetaDQ.dbo.Dashboard`. It adds confirmed **target contract violations** to **checks awaiting review**. A check shared by several transformations counts once per source while any flagged placement awaits review.

**Flagged checks** includes findings marked **no issue**. The decision closes the review for that placement and preserves the observation and reason. A database with only reviewed findings shows zero open findings. Databases without current findings or alarms are omitted. Bars share a scale across databases within each section.

The findings table puts critical and warning alarms first and reviewed findings last. Expand a row for the saved observation, explanation, review decision and reason. Copy **Check SQL** into SSMS to inspect the saved result, **Show SQL**, **Investigate**, or **Dismiss finding**. **Original review evidence** opens the observation that the reviewer assessed.

Each placement uses its last valid result from a finished run in the current assessment. A failed retry leaves the finding visible. A clean result clears it. An unchanged check definition can keep its review across deployments when the same placement is unambiguous. A revised definition starts a new review if it flags data.

### Rule alarms

[Application rules](../../scripts/DataQuality/README.md#add-business-rules) appear under their table, view or query file. Expand a finding for the expectation, thresholds and counts. One violation is critical by default. A query counts each returned row as a violation and has no percentage.

**Rule alarms** count the highest threshold reached by each rule on its latest successful attempt. A later execution error suppresses that alarm and leaves the earlier finding visible. Marking a finding **no issue** closes the review while preserving the measured alarm. Changes to thresholds alone keep that review. The dashboard displays alarms without sending notifications.

**Table changed** shows the reference run and observed count. Fixed tables stay critical while their content differs from the baseline. A review stays closed while the same deviation persists. Another edit opens a new review. A row-count review applies to one comparison. Use `SELECT * FROM MetaDQ.dbo.TableChanges ORDER BY RunId DESC;` for the full history.

For saved measurements and the thresholds used at the time, run

```sql
SELECT SourceDatabaseName, RuleName, CheckedAtUtc, CheckedRows, ViolatingRows,
       ViolationPercent, RepeatedKeys, ExcessRows, WarningRows, WarningPercent,
       CriticalRows, CriticalPercent, AlarmLevel
FROM MetaDQ.dbo.RuleMeasurements
ORDER BY RunId DESC, RuleName;
```

### All checks and diagnostics

Run `EXEC MetaDQ.dbo.Dashboard;` in SSMS for every registered placement, including pending and clean checks, baselines, failed attempts and timeouts. Filter with `@SourceDatabaseName` or `@Transform`. Use **Check SQL** to run a pending check or **Run again** to retry a paused check.

Run `EXEC MetaDQ.dbo.Diagnostics;` for binding, validation, generation and execution details. See [application status and logs](../../scripts/DataQuality/README.md#inspect-or-repeat-an-operation) for CLI troubleshooting. After a source is unregistered, its history remains in `dbo.AssessmentHistory`, `dbo.MeasurementRuns` and `dbo.MeasurementEvidence`.

## Notify the BI team

Create a [Grafana alert rule](https://grafana.com/docs/grafana/latest/alerting/examples/table-data/) with the dashboard's SQL Server data source. Paste [rule-alarms.sql](rule-alarms.sql), choose **Table** format and set the threshold to **above 0** for warnings and critical alarms or **above 1** for critical alarms only. Route notifications to the team's [contact point](https://grafana.com/docs/grafana/latest/alerting/configure-notifications/manage-contact-points/).

Each database, object and rule gets its own alert instance. The value is 2 for critical, 1 for warning and 0 for no active alarm. Execution errors and skipped checks need separate monitoring. Importing the dashboard alone sends no messages.
