# MetaDQ

[Import the dashboard](overview.json) to display the current assessment and runtime results alongside the locations of current findings. The dashboard refreshes every five minutes.

## Installation

1. Deploy a current DataQualityToSql pack, or apply [MetaDQ.Operational.sql](../../MetaConvert/DataQualityToSql/MetaDQ.Operational.sql), [MetaDQ.Explain.sql](../../MetaConvert/DataQualityToSql/MetaDQ.Explain.sql), then [MetaDQ.Reporting.sql](../../MetaConvert/DataQualityToSql/MetaDQ.Reporting.sql) to an existing MetaDQ installation.
   To pick up changes to discovery rules, regenerate the DQ workspace from the transforms and their binding analysis, generate and deploy its SQL pack, then run `MetaDQ.dbo.Measure` for the source. Grafana reads the active assessment. Importing dashboard JSON or updating reporting views alone leaves that assessment in place.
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

## Populations

Grafana and the default `MetaDQ.dbo.Dashboard` read `dbo.DashboardSummary(NULL)`. Both show finding counts, review status and measurement coverage. With several databases, each has its own totals, statuses and category counts. The headline combines them. Each target contract violation and each distinct check with suspect rows or a transform pattern contributes one finding per assessment. Binding, validation and join comparison limitations appear as coverage diagnostics with their own counts. The summary shows how many registered checks have a valid result at one or more placements in the current assessment. Clean results count as measured. A later execution error preserves the last valid result and appears as an execution warning. Checks awaiting review appear alongside measurement coverage when the count is positive.

Each placement uses its last valid result from a finished run within the same assessment. An execution error leaves that result and its review decision in place. A later clean result clears the finding. For sources with saved runs and no active registration, a scoped run applies to its recorded transformation. Whole-source runs use placement information from their saved assessment where available. Rows with unidentified placements carry a note. If any flagged placement awaits review, the check appears once under **awaiting review**. It moves to **marked no issue** when all its current flagged placements have that recorded decision.

The transformation count comes from the current binding assessments and includes every assessed transformation. Grafana shows the count when it is available.

A review decision applies to a check definition at one transformation placement. A subsequent measurement updates its evidence and keeps the decision. An unchanged definition can keep its review when a new assessment assigns new IDs, provided both assessments identify the same transformation unambiguously within the source. When an older review lacks a definition fingerprint, MetaDQ can use the exact saved check SQL, result mode, and kind to establish the match. A changed definition starts awaiting review if it has a finding. A clean measurement clears the current finding and keeps its review available if the finding returns. Deploying a pack that drops a check or placement removes it from current findings and retains its reviewed measurement in history.

Use **Explain SQL** to inspect the latest observation and follow **Original review evidence** back to the reviewed measurement and reason. Applying the reporting SQL preserves saved decisions. Deploy a regenerated check pack to capture definition fingerprints for new runs.

The sections below the headline give category counts for check findings, contract violations, and coverage diagnostics. Bars use the same scale across databases within each section.

In SSMS, run `EXEC MetaDQ.dbo.Dashboard;`. When several sources are present, their totals appear first. The status grid shows the overall total and a row for each database. The category grid identifies the database for every count. The final grid lists findings and pending checks by transformation. Its **Explain SQL** column opens the saved evidence for each check. Assessment findings carry their evidence in the row. Use `@SourceDatabaseName` to filter by source, or `EXEC MetaDQ.dbo.Diagnostics;` for the full check catalog, assessment details and run status.

The check total counts registered checks once per source. A check shared by two transformations counts once, and each placement has its own row. Pending checks appear after findings with the status **Not run**. Expand a pending row and copy its **Run in SSMS** command to measure just that check at that placement. SSMS supplies the same command in **Measure SQL**. A clean measurement clears the pending row. A flagged measurement appears as a finding. Expand a finding to see the saved observation, available category help and any note about a later failed attempt or an unidentified placement.
