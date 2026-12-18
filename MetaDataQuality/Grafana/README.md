# MetaDataQuality

[Overview](overview.json) shows open findings, rule alarms and review decisions. [Table monitoring](table-monitoring.json) plots row counts and changes across refreshes. Both use the same MetaDQ data source.

## Installation

1. Deploy a current DataQualityToSql pack, or apply [MetaDQ.Operational.sql](../../MetaConvert/DataQualityToSql/MetaDQ.Operational.sql), [MetaDQ.Explain.sql](../../MetaConvert/DataQualityToSql/MetaDQ.Explain.sql), then [MetaDQ.Reporting.sql](../../MetaConvert/DataQualityToSql/MetaDQ.Reporting.sql) to an existing MetaDQ installation.
   Apply the SQL before importing the updated Overview. To pick up changes to discovery rules, regenerate the MetaDataQuality workspace from the transforms and their binding analysis, then generate, deploy and run its SQL pack.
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

4. Import `overview.json`, select that data source and retain the supplied UID to replace the previous overview. For individual review counts, update the SQL in step 1 before reimporting the dashboard. Existing measurements and reviews are reused. Earlier installations may have additional grants on diagnostic or historical views. Review those grants separately for the Grafana identity. [Grafana dashboard import](https://grafana.com/docs/grafana/latest/visualizations/dashboards/build-dashboards/import-dashboards/)

## Table monitoring

Run `meta-data-quality nightly` to register tables and start collecting estimates. To upgrade an existing Table Monitoring dashboard to daily comparisons, apply [MetaDQ.Reporting.sql](../../MetaConvert/DataQualityToSql/MetaDQ.Reporting.sql) and reimport [table-monitoring.json](table-monitoring.json). The reader grants stay the same.

```sql
USE [MetaDQ];
GRANT SELECT ON OBJECT::dbo.MonitoredTables TO [GrafanaReader];
GRANT SELECT ON OBJECT::dbo.TableCountHistory TO [GrafanaReader];
GRANT SELECT ON OBJECT::dbo.TableCountRanking TO [GrafanaReader];
```

The dashboard opens on 30 days of estimated row counts across all registered databases. Charts and rankings use the last observation from a finished refresh per table and UTC day. A later refresh on the same day replaces that day's point. **Top** sets the maximum number of tables in each column to 5 (default), 10 or 20. Each line has its own scale. Hover for the count and full table name.

- **Largest tables** ranks by the latest row count.
- **Decreases** and **Increases** compare the latest day with the previous calendar day. A missing day or unavailable count breaks the comparison. With at least two earlier daily changes, changes beyond three standard deviations from the prior average come first. Remaining places go to the largest changes in rows.
- **Row count volatility** ranks tables by the standard deviation of daily row count changes over the last seven days. It uses the last count per UTC day and skips changes across gaps.

Every refresh remains in `dbo.TableCountHistory`. Row-count alarms still use the previous successful observation, including same-day runs. Set [rules](../../scripts/DataQuality/README.md#monitor-table-changes) for explicit limits and review them in [Overview](overview.json).

## Review findings

**Open findings** adds confirmed **target contract violations** to **findings awaiting review**, just like `MetaDQ.dbo.Dashboard`. If one join check flags Orders and Invoices, it runs once and produces two findings. Mark Orders **no issue** and only Invoices remains open. Each transformation keeps its own decision and reason.

**Findings by check** includes both **awaiting review** and **marked no issue**. The category total matches the rows in the findings table, including reviewed findings. A database with only reviewed findings shows zero open findings. Databases without findings or alarms appear only if they have a refresh notice. Bars share a scale across databases within each section.

Each database refreshes independently. On first deployment, contract violations appear immediately and runtime checks show as pending. During subsequent refreshes the previous results stay visible. A shared check advances progress once. An interrupted refresh leaves previous results in place. SQL errors and missing table counts hold a replacement. Timeouts and checks skipped after a timeout allow other results to publish with a **Refresh incomplete** notice.

The findings table puts critical and warning alarms first and reviewed findings last. Expand a row for the saved observation, explanation, review decision and reason. Copy **Check SQL** into SSMS to inspect the saved result, **Show SQL**, **Investigate**, or **Dismiss finding**. **Original review evidence** opens the observation that the reviewer assessed.

A SQL execution error leaves the previous finding visible. A clean result clears it. A timeout removes the finding from Overview and shows **Timed out** in SSMS. The previous evidence stays in history. An unchanged check keeps its review across deployments when the transformation can be matched unambiguously. A revised definition starts a new review if it flags data.

### Rule alarms

[Application rules](../../scripts/DataQuality/README.md#add-business-rules) appear under their table, view or query file. Expand a finding for the expectation, thresholds and counts. One violation is critical by default. A query counts each returned row as a violation and has no percentage.

**Rule alarms** show the highest threshold reached on the current result for each rule awaiting review. A SQL execution error keeps the alarm active. A timeout deactivates it until a successful retry triggers a new alarm. Marking a finding **no issue** clears its active alarm immediately. The measured severity remains in **Saved alarm** and in the history. Changing thresholds alone keeps the review.

**Table changed** shows the reference run and observed count. A fixed-table review covers the same deviation until another edit. Dismissing a row-count change also covers retries with the same reference run and observed count. A different count or reference starts a new comparison. Use `SELECT * FROM MetaDQ.dbo.TableChanges ORDER BY RunId DESC;` for the full history.

For saved measurements and the thresholds used at the time, run

```sql
SELECT SourceDatabaseName, RuleName, CheckedAtUtc, CheckedRows, ViolatingRows,
       ViolationPercent, RepeatedKeys, ExcessRows, WarningRows, WarningPercent,
       CriticalRows, CriticalPercent, AlarmLevel
FROM MetaDQ.dbo.RuleMeasurements
ORDER BY RunId DESC, RuleName;
```

### All checks and diagnostics

Run `EXEC MetaDQ.dbo.Dashboard;` in SSMS for all checks in the displayed assessment, including pending and clean checks, baselines, failed attempts and timeouts. Filter with `@SourceDatabaseName` or `@Transform`. During a replacement, use `EXEC MetaDQ.dbo.Diagnostics;` for the newly registered checks and their retry commands.

Run `EXEC MetaDQ.dbo.Diagnostics;` for binding, validation, generation and execution details. See [application status and logs](../../scripts/DataQuality/README.md#inspect-or-repeat-an-operation) for CLI troubleshooting. After a source is unregistered, its history remains in `dbo.AssessmentHistory`, `dbo.MeasurementRuns` and `dbo.MeasurementEvidence`.

## Notify the BI team

Create a [Grafana alert rule](https://grafana.com/docs/grafana/latest/alerting/examples/table-data/) with the dashboard's SQL Server data source. Paste [rule-alarms.sql](rule-alarms.sql), choose **Table** format and set the threshold to **above 0** for warnings and critical alarms or **above 1** for critical alarms only. Route notifications to the team's [contact point](https://grafana.com/docs/grafana/latest/alerting/configure-notifications/manage-contact-points/).

Each database, object and rule gets its own alert instance. The value is 2 for critical, 1 for warning and 0 for no active alarm. Execution errors and skipped checks need separate monitoring. Importing the dashboard alone sends no messages.
