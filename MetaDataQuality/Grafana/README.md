# MetaDataQuality

[Import the dashboard](overview.json) to display the current assessment and runtime results alongside the locations of current findings. The dashboard refreshes every five minutes.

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

## Checks and outcomes

Grafana and `MetaDQ.dbo.Dashboard` use the same summary. **Checks** counts the registered checks for each source. A check has a result once any of its placements has a valid outcome, including **No suspect rows**. **Open findings** counts target contract violations plus distinct checks awaiting review. A shared check counts once per source while any flagged placement awaits review. Marking the last flagged placement **no issue** removes the check from this total and preserves its outcome, evidence and review decision. Binding, validation and join comparison limitations have their own coverage counts.

Each placement uses its last valid result from a finished run within the same assessment. An execution error leaves that result and its review decision in place. A later clean result clears the finding. Both dashboards use the sources registered in `dbo.CheckSource`. After a source is unregistered, its assessments, runs, outcomes and review decisions remain available through `dbo.AssessmentHistory`, `dbo.MeasurementRuns` and `dbo.MeasurementEvidence`. If any flagged placement awaits review, the check appears once under **awaiting review**. It moves to **marked no issue** when all its current flagged placements have that recorded decision.

The transformation count comes from the current binding assessments and includes every assessed transformation. Grafana shows the count when it is available.

A review decision applies to a check definition at one transformation placement. A subsequent measurement updates its evidence and keeps the decision. An unchanged definition can keep its review when a new assessment assigns new IDs, provided both assessments identify the same transformation unambiguously within the source. When an older review lacks a definition fingerprint, MetaDataQuality can use the exact saved check SQL, result mode, and kind to establish the match. A changed definition starts awaiting review if it has a finding. A clean measurement clears the current finding and keeps its review available if the finding returns. Deploying a pack that drops a check or placement removes it from current findings and retains its reviewed measurement in history.

Use **Check SQL** to inspect the latest observation and follow **Original review evidence** back to the reviewed measurement and reason. Applying the reporting SQL preserves saved decisions. Deploy a regenerated check pack to capture definition fingerprints for new runs.

The sections below the headline show flagged checks (including checks marked no issue), target contract violations and coverage diagnostics. Bars use the same scale across databases within each section.

In SSMS, run `EXEC MetaDQ.dbo.Dashboard;`. The final grid shows every registered check placement and its **Outcome**, as well as target contract violations. Findings appear first, followed by timeouts, errors and unavailable results, then **Not run** and **No suspect rows**. Target contract violations carry their evidence in the row. Use `@SourceDatabaseName` or `@Transform` to filter the dashboard.

Grafana lists findings, timeouts and pending checks by transformation. Expand a row to see its **Outcome**, review decision when applicable, and saved observation. Copy **Check SQL** into SSMS from either dashboard. It runs one pending placement or opens saved details, including the review command when applicable. A clean result clears the pending row in Grafana and remains visible in SSMS.

**Timed out** counts checks skipped by automatic runs. The last valid result and review remain visible within the same assessment. Redeploying an unchanged check keeps it paused without carrying earlier results into the new assessment. Open **Check SQL** and use **Run again** to retry that check.
