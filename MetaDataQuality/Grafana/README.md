# MetaDQ in Grafana

Import these five dashboards into the same Grafana organization. They use Grafana’s built-in Microsoft SQL Server data source. All queries read reporting views in MetaDQ. Measurement SQL appears as evidence and is never executed by a panel.

| Dashboard | Start here to |
| --- | --- |
| System overview | Choose an assessment and run. Click a violation category or the number of checks awaiting review. |
| Structural quality | See individual violations, affected transformations, target field identifiers, observed and expected values, and the original diagnostic. |
| Data quality | Inspect each check in a run, its outcome, its review decision, and its saved measurement and supplementary SQL. |
| Assessment coverage | Inspect binding and validation outcomes, join comparison limitations, generation outcomes, placements and reasons for skipped checks. |
| Historical development | Compare assessments and runs from one source over the selected time range. Open an earlier assessment or run directly. |

## Set up the data source

1. Use a MetaDQ database with the assessment-history and saved-measurement schema. New DataQualityToSql packs include the reporting views. For an existing installation with that schema, a database owner can run `MetaDQ.Reporting.sql` once in SSMS. It is included beside this guide in the transfer ZIP and lives under `MetaConvert/DataQualityToSql` in the repository. It creates or updates three views inside MetaDQ.
2. Give the Grafana service a dedicated read-only identity. In SSMS, map that identity to a database user in MetaDQ. The following grants are sufficient. Substitute your existing database user for the name in brackets.

   ```sql
   USE [MetaDQ];
   GRANT SELECT ON OBJECT::dbo.AssessmentHistory       TO [GrafanaReader];
   GRANT SELECT ON OBJECT::dbo.TransformationCoverage  TO [GrafanaReader];
   GRANT SELECT ON OBJECT::dbo.ConformanceFindings     TO [GrafanaReader];
   GRANT SELECT ON OBJECT::dbo.CandidateCoverage       TO [GrafanaReader];
   GRANT SELECT ON OBJECT::dbo.MeasurementRuns         TO [GrafanaReader];
   GRANT SELECT ON OBJECT::dbo.CheckReview             TO [GrafanaReader];
   GRANT SELECT ON OBJECT::dbo.ReviewDetails           TO [GrafanaReader];
   GRANT SELECT ON OBJECT::dbo.MeasurementEvidence     TO [GrafanaReader];
   ```

3. Configure the Microsoft SQL Server data source with this identity and **MetaDQ** as its default database. Use **Save & test**. Grant viewers access to the Grafana dashboards according to who may read transformation definitions and saved SQL. [Grafana SQL Server configuration](https://grafana.com/docs/grafana/latest/datasources/mssql/configure/)
4. Open **Dashboards → New → Import**, upload each JSON file and select the same MetaDQ data source each time. Keep the supplied dashboard UIDs so drill-down links resolve. Open **MetaDQ - System overview**. The light theme matches the overview reference. [Grafana dashboard import](https://grafana.com/docs/grafana/latest/visualizations/dashboards/build-dashboards/import-dashboards/)

## Walk through an assessment

Select an assessment by source, registration time and ID. The run selector lists whole-source runs first, newest first, followed by transformation-scoped runs. Assessment figures describe the registered pack. Review counts and measured outcomes describe the selected run. An assessment can be explored before its first measurement.

Click a red category bar to open the corresponding **Affected transformations and columns** table. Each row represents one finding. One transformation can contribute several findings. Evidence columns contain the values captured for that category. Open a cell’s inspector to copy its complete contents.

Click **Checks awaiting review**, then click a check number or finding title. **Saved evidence** shows the recorded explanation, review disposition, reviewer and reason where available. **Executed measurement SQL** is the stored measurement definition for that run, also available for clean results. Other rows contain any saved detail, evidence and match-probe SQL. Where a historical run lacks the definition, the panel says so. Record review decisions through the existing MetaDQ workflow in SSMS.

For the team demonstration, open **Assessment coverage → Check generation and placement**. The generated measurement count shows how many unique check definitions MetaDataQuality produced from the transformations. Placements show how many times those candidates apply. A suspect row is evidence for review. Only the reviewer can decide whether an optional relationship, reduction or other pattern is acceptable.

History uses assessment registration time and run start time in UTC. Registrations without binding evidence show unavailable structural totals. Runs created before MetaDQ recorded their assessment ID remain accessible through the existing SSMS review tools.
