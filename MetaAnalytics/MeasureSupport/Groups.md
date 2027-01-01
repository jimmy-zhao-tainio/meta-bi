# MetaAnalytics v1 capability groups

Each row groups related target constructs from revision 5 of the
[measure support ledger](README.md) under a single acceptance case.

**Status** applies to the stated acceptance case. **Verified on both** means
the generated models passed on live Tabular and Multidimensional engines.
**Partial** means a narrower case passed. **Open** means this ledger has
no recorded measure mapping for the case. A By report can answer a
related question using a query evaluated on a deployed model. The table
links to those tests separately.

The corpus columns show **mapped records / total records** for each group's
families and name one representative unmapped entry. A mapping can cover one
form, a bounded use inside a generated expression, or an explicit equivalent
such as keyed rank for `RANKX`. Counts include documented entries and advertised
overloads, including query and visual constructs. They measure trace coverage
of the corpus. Query-only functions used in a runtime check remain unmapped.
See the [shared and target-owned scope](README.md#shared-and-target-owned-scope)
for how to decide which gaps belong in MetaAnalytics.
See [DAX](DAX.tsv), [MDX and MDX/VBA](MDX.tsv), and
[native cube settings](NativeCube.tsv) for per-record scope and evidence.

| Group | Revision 5 construction families | Acceptance case | Status | DAX corpus | MDX corpus | Product evidence |
|---|---|---|---|---|---|---|
| Scalar expressions | scalar-number, scalar-conversion, scalar-text, branch-compare | Compose arithmetic, comparison, conversion and missing/error behavior with declared policies. | Partial | 27 / 224 · `POWER` open | 19 / 88 · `^ (Power) (MDX)` open | Both engines verified arithmetic, safe ratios, and conditional branches with reusable comparisons, presence checks and compound rules. Conversions and text remain open. [Arithmetic](README.md#measure-composition) · [Conditions](README.md#compound-conditions) |
| Populations and keys | population-shape, selection-shape, combine-populations | Build a population, preserve correlated keys, and choose its identity and multiplicity. | Partial | 11 / 45 · `UNION` open | 10 / 44 · `Union` open | Both engines matched [local and selected readings](README.md#comparing-a-subject-with-its-selection) for a single role and [order membership](README.md#order-position-and-navigation) over two roles. Correlated outer selections remain open. |
| Scope and relationships | lexical-binding, change-scope, context-inspection, relationship-read, coordinate-resolution | Evaluate a measure under a modeled key, calendar or population scope. | Partial | 18 / 50 · `USERELATIONSHIP` open | 5 / 36 · `LinkMember` open | Both engines verified keyed evaluation, calendar ratios and distinct counts over period windows. The order control also read a tuple by numeric index. [Keyed evaluation](README.md#keyed-evaluation-verified-on-both-targets) · [Calendar windows](README.md#calendar-windows-and-observations) |
| Hierarchies and rollups | hierarchy-navigation, native-rollup | Navigate a parent and count a customer present in two children once at that parent. | Verified on both | 0 / 10 · `PATH` open | 11 / 92 · `DrilldownLevel` open | January and February each returned 2, and their quarter returned 3. The DAX measure maps under aggregation and the cube measure under native cube settings. [Parent rollup](README.md#distinct-count-rollup) · [Window aggregation](README.md#reusing-a-calculation-over-a-period) |
| Aggregation and composition | cardinality, numeric-fold | Distinguish a total over facts from a sum or mean over selected keys. | Verified on both | 22 / 63 · `COUNTX` open | 7 / 34 · set-based `DistinctCount` open | Both engines distinguished customers from customer-months. [Evidence](README.md#customers-and-customer-months) |
| Order, rank and windows | rank-window | Preserve peers when showing a single subject and assign tied ranks with gaps. | Verified on both | 4 / 18 · `WINDOW` open | 10 / 24 · `TopCount` open | Both engines verified [keyed rank](README.md#keyed-evaluation-verified-on-both-targets). Query-scoped [population orders](README.md#order-position-and-navigation) also distinguished a shared rank from a unique position. General frames and reset rules remain open. |
| Dates, calendars and balances | calendar-selection, scalar-calendar, pick-observation | Distinguish selected days shifted to another period from the whole period, and select the last eligible balance. | Partial | 14 / 126 · `DATEADD` open | 10 / 35 · `ParallelPeriod` open | Both engines verified to-date, trailing, whole-period and corresponding-day windows with totals and observation picks. Shifting a full selected subset and scalar calendar operations remain open. [Evidence](README.md#calendar-windows-and-observations) |
| Statistics and sampling | paired-estimation, quantile, distribution, sampling | Keep paired observations intact and declare the estimator, sample requirements and result shape. | Open | 0 / 59 · `LINESTX` open | 0 / 21 · `LinRegSlope` open | Research includes candidate checks and native variance probes. By tests cover [regression and uncertainty](../DeploymentTests/README.md#statistical-readings) and [stratified sampling](../DeploymentTests/README.md#stratified-sampling). |
| Finance | cash-flow | Value dated cash flows with a declared day-count convention and solver outcome. | Open | 0 / 102 · `XIRR` open | 0 / 13 · `IRR` open | The [By cash flow tests](../DeploymentTests/README.md#cash-flows) compare actual days over 365 with equal periods and check yield for schedules of up to four payments. |
| Reporting and output | group-and-total, output-host | Distinguish the report grouping and subtotal from visible keys. | Partial | 2 / 36 · `ROLLUPADDISSUBTOTAL` open | 0 / 4 · `VisualTotals` open | A single displayed rank subject retained its peers, and a DAX query verified the distinct-count subtotal. The caller supplied the report shape in both cases. |
| Model and execution context | metadata-session | Apply a rule to a supplied measure and bind external context or metadata explicitly. | Open | 0 / 95 · `SELECTEDMEASURE` open | 0 / 25 · `CustomData` open | The [By session tests](../DeploymentTests/README.md#session-context) supply time, region and currency in the request. The [catalogue tests](../DeploymentTests/README.md#storage-and-permissions) read SQL Server metadata at refresh. |
| **Total** | | | | **98 / 828** | **72 / 416** | The full baseline also includes 12 native cube records, five with product mappings. |

When a product slice lands, record its authored case, generated targets and
runtime verification, then refresh the affected group counts from the
function ledgers.
