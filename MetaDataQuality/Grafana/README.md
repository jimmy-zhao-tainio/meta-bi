# MetaDQ quality monitor

Import [overview.json](overview.json) into Grafana using its built-in Microsoft SQL Server data source. Three panels show current quality and coverage, the latest activity, and a 30-day trend. The monitor refreshes every five minutes.

## Installation

1. Deploy a current DataQualityToSql pack, or apply [MetaDQ.Reporting.sql](../../MetaConvert/DataQualityToSql/MetaDQ.Reporting.sql) in SSMS to an existing MetaDQ installation with assessment history. The script installs reporting views in MetaDQ.
2. Map a dedicated read-only identity to a user in MetaDQ. Grant that user access to the three reporting views below. On an upgrade from the investigation dashboards, revoke the earlier reader's direct grants on AssessmentHistory, MeasurementRuns, MeasurementEvidence, CheckReview, ReviewDetails, TransformationCoverage, ConformanceFindings and CandidateCoverage if those were granted solely for Grafana. Preserve permissions used by SSMS operators.
3. Set the SQL Server data source's default database to **MetaDQ**. Import **overview.json**, select that data source and retain the supplied UID. It updates the previous System overview. Remove the four previous MetaDQ investigation dashboards if installed. [SQL Server data source](https://grafana.com/docs/grafana/latest/datasources/mssql/configure/) · [Dashboard import](https://grafana.com/docs/grafana/latest/visualizations/dashboards/build-dashboards/import-dashboards/)

```sql
USE [MetaDQ];
GRANT SELECT ON OBJECT::dbo.MonitoringOverview     TO [GrafanaReader];
GRANT SELECT ON OBJECT::dbo.MonitoringAssessment   TO [GrafanaReader];
GRANT SELECT ON OBJECT::dbo.MonitoringRun          TO [GrafanaReader];
```

## Reading the monitor

- **Current scope.** Each source contributes its currently registered assessment and its most recently finished whole-source run for that assessment. A scoped rerun or a run still in progress leaves those results in place. A new assessment waits for its own measurements. Registering an identical pack again reuses its original assessment timestamp. The two clocks show the newest contributing UTC timestamps. Partial-source totals are flagged with a fraction. A dash means evidence is unavailable.
- **Current quality.** Read the three fractions as affected transformations out of all assessed, generated checks out of generated plus unmeasurable candidates, and measurements returning suspect rows out of all executions. Each transformation or check counts once in its population. Execution errors are included in attempts and displayed separately.
- **History.** The two lines show the percentage of transformations with contract violations and the percentage of measurements returning suspect rows at their respective assessment and run times. Each source has its own series. A zero denominator leaves a gap. Changes in which transformations or checks were covered can also change the rates.

Use `MetaDQ.dbo.Dashboard` and `MetaDQ.dbo.Explain` in SSMS to investigate individual findings, review decisions and saved measurement SQL.
