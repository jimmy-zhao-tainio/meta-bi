# MetaDQ quality monitor

Import [overview.json](overview.json) into Grafana using its built-in Microsoft SQL Server data source. The monitor refreshes every five minutes. It shows current structural findings, runtime outcomes, analytical coverage and 30 days of history. Open it in Grafana kiosk mode for continuous display.

## Installation

1. Deploy a current DataQualityToSql pack, or apply [MetaDQ.Reporting.sql](../../MetaConvert/DataQualityToSql/MetaDQ.Reporting.sql) in SSMS to an existing MetaDQ installation with assessment history. The script installs reporting views in MetaDQ.
2. Map a dedicated read-only identity to a user in MetaDQ. Grant that user access to the four reporting views below. On an upgrade from the investigation dashboards, revoke the earlier reader's direct grants on AssessmentHistory, MeasurementRuns, MeasurementEvidence, CheckReview, ReviewDetails, TransformationCoverage, ConformanceFindings and CandidateCoverage if those were granted solely for Grafana. Preserve permissions used by SSMS operators.
3. Set the SQL Server data source's default database to **MetaDQ**. Import **overview.json**, select that data source and retain the supplied UID. It updates the previous System overview. Remove the four previous MetaDQ investigation dashboards if installed. [SQL Server data source](https://grafana.com/docs/grafana/latest/datasources/mssql/configure/) · [Dashboard import](https://grafana.com/docs/grafana/latest/visualizations/dashboards/build-dashboards/import-dashboards/)

```sql
USE [MetaDQ];
GRANT SELECT ON OBJECT::dbo.MonitoringOverview     TO [GrafanaReader];
GRANT SELECT ON OBJECT::dbo.MonitoringDistribution TO [GrafanaReader];
GRANT SELECT ON OBJECT::dbo.MonitoringAssessment   TO [GrafanaReader];
GRANT SELECT ON OBJECT::dbo.MonitoringRun          TO [GrafanaReader];
```

## Reading the monitor

- **Current scope.** Each source contributes its currently registered assessment and its most recently finished whole-source run for that assessment. A scoped rerun or a run still in progress leaves those results in place. A new assessment waits for its own measurements. Registering an identical pack again reuses its original assessment timestamp. The two clocks show the newest contributing UTC timestamps. Partial-source totals are flagged with a fraction. A dash means evidence is unavailable.
- **Structural quality.** The validation percentage uses all assessed transformations with assessment evidence as its denominator. One transformation with several established violations counts once in the headline and once per finding in the distribution.
- **Runtime quality.** One executed measurement yields one outcome. Failed executions count among attempts. Completed measurements with missing result evidence have a separate outcome. Pattern reviews, waiting checks and interrupted checks without a measured outcome are excluded. Review counts refer to measurements with suspect rows. MetaDQ currently records a reviewer dismissal and has no affirmative confirmation decision. Confirmed runtime issues therefore have no count on the dashboard.
- **Coverage.** Generated and unmeasurable counts refer to distinct candidates, regardless of placement count. Cannot generate and No SQL produced count as unmeasurable. Pending promotion and generated pattern reviews remain separately available in SSMS. Binding, validation and join-comparison limitations describe the reach of the analysis.
- **History.** Each point represents a recorded assessment or finished whole-source run. Multiple sources have separate series. Read structural and runtime counts alongside the number assessed and the number of checks generated. Extending an assessment to more transformations can increase the findings count even when the underlying data is unchanged.

Use `MetaDQ.dbo.Dashboard` and `MetaDQ.dbo.Explain` in SSMS to investigate individual findings, review decisions and saved measurement SQL.
