# MetaDQ

[Import the dashboard](overview.json) to display the current assessment and runtime results alongside the locations of current findings. The dashboard refreshes every five minutes.

## Installation

1. Deploy a current DataQualityToSql pack, or apply [MetaDQ.Reporting.sql](../../MetaConvert/DataQualityToSql/MetaDQ.Reporting.sql) to an existing MetaDQ installation with assessment history.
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

Grafana and the default `MetaDQ.dbo.Dashboard` read `dbo.DashboardSummary(NULL)`. Each shows the total, review status and categories. With several databases, each has its own totals, review statuses and category counts. The headline combines them. An empty assessment or completed whole-source run can establish zero findings. A source awaiting both has an unknown total until it has findings to report. Each target contract violation, binding diagnostic, validation limitation and join comparison limitation contributes one observation. Each distinct check with suspect rows or a transform pattern contributes one check finding per assessment. Row counts, check placements, execution errors and generation gaps are separate populations.

Each source contributes its current checks, including sources with saved measurements that predate assessment registration. Registering a new assessment selects its own evidence. A check uses the latest finished run applicable to each of its placements. If any flagged placement awaits review, the check appears once under **awaiting review**. It moves to **marked no issue** when all its current flagged placements have that recorded decision. Assessment findings retain their observed category until a new assessment replaces them. MetaDQ records review decisions for check findings.

The sections below the headline give category counts for check findings, contract violations, and binding and analysis limitations. Bars use the same scale across databases within each section.

In SSMS, run `EXEC MetaDQ.dbo.Dashboard;`. When several sources are present, their totals appear first. The status grid shows the overall total and a row for each database. The category grid identifies the database for every count. The final grid lists findings by transformation. Its **Explain SQL** column opens the saved evidence for each check. Assessment findings carry their evidence in the row. Use `@SourceDatabaseName` to filter by source, or `EXEC MetaDQ.dbo.Diagnostics;` for the full check catalog, assessment details and run status.

The findings table shows a row for each affected placement, grouped visually by its source and transformation through sorting. Select a finding label to expand its explanation.
