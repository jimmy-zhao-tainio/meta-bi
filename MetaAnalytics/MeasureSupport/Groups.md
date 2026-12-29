# MetaAnalytics v1 capability groups

The group ledger tracks analyst acceptance cases and their product evidence.
Each revision 5 construction family has one owner below.

**Status** applies to the stated acceptance case. **Verified on both** means
the generated models passed on live Tabular and Multidimensional engines.
**Partial** means a narrower product case passed. **Open** means the group
has yet to land a product slice.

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
| Populations and keys | population-shape, selection-shape, combine-populations | Build a population, preserve correlated keys, and choose its identity and multiplicity. | Partial | 8 / 45 · `CROSSJOIN` open | 6 / 44 · `Crossjoin` open | Both engines retained selected keys with no facts. Correlated multi-attribute selections and general population construction remain open. |
| Scope and relationships | lexical-binding, change-scope, context-inspection, relationship-read, coordinate-resolution | Evaluate a measure under a modeled key or calendar scope. | Partial | 14 / 50 ? `USERELATIONSHIP` open | 4 / 36 ? `LinkMember` open | Both engines verified keyed evaluation and calendar filtering. [Keyed evaluation](README.md#keyed-evaluation-verified-on-both-targets) ? [Calendar windows](README.md#calendar-windows-and-observations) |
| Hierarchies and rollups | hierarchy-navigation, native-rollup | Navigate a parent and count a customer present in two children once at that parent. | Verified on both | 0 / 10 · `PATH` open | 9 / 92 · `DrilldownLevel` open | January and February each returned 2, and their quarter returned 3. The DAX measure maps under aggregation and the cube measure under native cube settings. [Evidence](README.md#distinct-count-rollup) |
| Aggregation and composition | cardinality, numeric-fold | Distinguish a fact-level total from a mean over one score per selected key. | Verified on both | 20 / 63 · `SUMX` open | 7 / 34 · set-based `DistinctCount` open | Both engines verified the mean of keyed scores. [Evidence](README.md#keyed-evaluation-verified-on-both-targets) |
| Order, rank and windows | rank-window | Preserve peers when showing a single subject and assign tied positions with gaps. | Verified on both | 4 / 18 · `WINDOW` open | 8 / 24 · `Order` open | Both engines verified descending keyed rank with gaps. Window and reset rules remain open. [Evidence](README.md#keyed-evaluation-verified-on-both-targets) |
| Dates, calendars and balances | calendar-selection, scalar-calendar, pick-observation | Distinguish selected days shifted to another period from the whole period, and select the last eligible balance. | Partial | 14 / 126 · `DATEADD` open | 10 / 35 · `ParallelPeriod` open | Both engines verified to-date, trailing, whole-period and corresponding-day windows with totals and observation picks. Shifting a full selected subset and scalar calendar operations remain open. [Evidence](README.md#calendar-windows-and-observations) |
| Statistics and sampling | paired-estimation, quantile, distribution, sampling | Keep paired observations intact and declare the estimator, sample requirements and result shape. | Open | 0 / 59 · `LINESTX` open | 0 / 21 · `LinRegSlope` open | Research includes candidate checks and native variance probes. Product generation remains open. |
| Finance | cash-flow | Value dated cash flows with a declared day-count convention and solver outcome. | Open | 0 / 102 · `XIRR` open | 0 / 13 · `IRR` open | Product generation remains open. |
| Reporting and output | group-and-total, output-host | Distinguish the report grouping and subtotal from visible keys. | Partial | 2 / 36 · `ROLLUPADDISSUBTOTAL` open | 0 / 4 · `VisualTotals` open | A single displayed rank subject retained its peers, and a DAX query verified the distinct-count subtotal. The caller supplied the report shape in both cases. |
| Model and execution context | metadata-session | Apply a rule to a supplied measure and bind external context or metadata explicitly. | Open | 0 / 95 · `SELECTEDMEASURE` open | 0 / 25 · `CustomData` open | Product generation remains open. |
| **Total** | | | | **89 / 828** | **63 / 416** | The full baseline also includes 12 native cube records, five with product mappings. |

When a product slice lands, record its authored case, generated targets and
runtime verification, then refresh the affected group counts from the
function ledgers.
