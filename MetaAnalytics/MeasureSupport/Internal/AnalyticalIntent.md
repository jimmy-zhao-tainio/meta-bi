# Analytical intent ledger

Internal design reference · MetaAnalytics.Script · `4c4cb21` · 29 December 2026

**Can an author ask the question in a script?** Each row credits the
smallest useful case we can point to. A calculation can need ten generated
functions to answer one question. Conversely, an author can ask for a
period balance by composing a window and a reading, with no dedicated
balance operator.

## Reading the numbers

| Source of questions | Questions | Script | Internal | Cube | Open |
|---|---:|---:|---:|---:|---:|
| DAX | 103 | 25 | 10 | 0 | 68 |
| MDX including MDX/VBA | 76 | 20 | 10 | 0 | 46 |
| Present in both | 49 | 16 | 4 | 0 | 29 |
| DAX or MDX, shared questions counted once | 130 | 29 | 16 | 0 | 85 |
| Native cube settings | 5 | 0 | 0 | 2 | 3 |

The **source** identifies which revision 5 inventories raised the question.
For example, Q103 comes from DAX and Q107 from MDX. Both have a shared
realisation in the same [order](../../Script/Examples/Order.mas).
The questions vary in breadth. The counts measure the reach of this
inventory. They give no estimate of workload coverage or engine parity.

| Status | Evidence required |
|---|---|
| Script | An author can choose a meaningful case through the script, directly or by composition. The row states the boundary. |
| Internal | A related operation occurs in the model or a Weave. The author cannot ask for the operation independently in the form under review. |
| Cube | A physical aggregation setting has a product mapping. Q075–Q079 are tracked separately because the cube setting governs the rollup. |
| Open | No qualifying case recorded. The question may ultimately belong to a target, a report host or a different product. |

The initial review credited 18 of 130 questions to script authors, 19
to internal operations and left 93 open. Keep that baseline fixed.
The current review credits composition where the result is observable.
For instance, Q104 includes a rank threshold written in
[Peers.mas](../../Script/Examples/Peers.mas). Q044 and Q131 remain
internal because a positional reading returns a value while tuple lookup
and membership stay inside the generated expression.

## Evidence and decisions

The [model](../../Workspaces/MetaAnalytics/MetaAnalytics.meta.cs) owns the
references shared by the [reader](../../Script/ScriptModelBuilder.cs),
[writer](../../Script/ScriptEmitter.cs) and both Weaves.
The [DAX](../DAX.tsv), [MDX](../MDX.tsv) and [cube](../NativeCube.tsv)
ledgers count mapped target **records**, including overloads and bounded
uses. The [group ledger](../Groups.md) tracks acceptance cases.
A script credit alone carries no execution claim.

| Investigation | Distinction that changes the answer | Evidence at this revision |
|---|---|---|
| Calendar totals · Q014, Q018, Q032 | Recalculate a ratio over the period or add daily ratios. Recount identities or add daily counts. | [Scope.mas](../../Script/Examples/Scope.mas) expresses the distinction. Both [deployed models](../README.md#reusing-a-calculation-over-a-period) returned 0.2 for inputs 1/2 and 1/8, and one identity when the same key appeared twice. |
| Repeated visits · Q034, Q052, Q083, Q132 | Each pair enters a restriction once. A sum of pair readings can use the number of visits as a weight. | [Population.mas](../../Script/Examples/Population.mas) and [round trips](../../Tests/ScriptPopulationTests.cs) cover the model. Both Weaves generate [joint readings](../README.md#reusable-populations). A native check of correlated pair totals and weighted sums remains open. |
| Selection · Q031 | A subject excluded by the rule may still have a selected reference. A filter on an unrelated role still applies. | [One-role control](../README.md#comparing-a-subject-with-its-selection) in query scope on both engines. Correlated outer selections, nested iterators and deployment of the dynamic cube set remain open. |
| Order · Q064, Q103, Q105, Q107 | Three pairs can share first rank. Slot four is unique but its predecessor is ambiguous. | [Both engines](../README.md#order-position-and-navigation) matched 96 order readings each in query scope. The control reused the existing fact measure and relationship. The [order tests](../../Tests/ScriptOrderTests.cs) cover later authors reusing an existing order. |
| Means · Q075, Q080 | A mean over present key scores gives each key one vote. A source-column mean weights rows. | The [keyed case](../README.md#keyed-evaluation-verified-on-both-targets) ran on both engines. The [cube deployment mapper](../README.md#generated-forms) rejected the emitted physical `Average` setting. |

### Which gaps matter next

1. **Can a range become a population?** Q103, Q106 and Q107 distinguish
   reading one slot, keeping a tied group at a boundary and selecting a
   reusable interval. Check whether a subsequent total still counts each
   identity once and a visit sum still preserves multiplicity.
2. **Can another author choose the grain?** Q032–Q035, Q057, Q060 and
   Q134 separate changing a restriction, choosing a relationship,
   moving through a hierarchy and applying a score order. Check that
   changing one choice preserves the others.
3. **Which choices belong in ordinary expressions?** Q001, Q003–Q007
   and Q114–Q130 include predicates, missingness, dates, conversion,
   rounding and text. Record the observable rule before assigning a
   target function to it.

For each new credit, state what the author controls and what remains
fixed. Check whether the typed references survive save, reopen and
export. Record generation separately for the [Tabular](../../../MetaConvert/Weaves/AnalyticsToTabular/README.md)
and [Multidimensional](../../../MetaConvert/Weaves/AnalyticsToMultiDimensional/README.md)
Weaves. A runtime comparison should supply data and context while leaving
the calculation in the generated definitions. Distinguish query-scoped
checks from deployed models. Keep [target-specific decisions](../README.md#shared-and-target-owned-scope)
visible when the two engines expose different choices.

## Question inventory

The 135 stable identifiers group the revision 5 review into 28 families.
Each row has one status. A fixed rule can earn a bounded credit while
alternative rules remain open. The source column uses **Both** for questions
raised by DAX and MDX and **Cube** for the separate physical settings.

### Decisions, dates, counts and cash flows

| ID | Family | Source | Status | Question and scope |
|---|---|---|---|---|
| Q001 | branch-compare | Both | Internal | Combine truth values under a specified logic. [Compound conditions](../README.md#compound-conditions) exist in the model. Scripts can nest choices but lack general Boolean expressions. |
| Q002 | branch-compare | DAX | Open | Operate on fixed width flags and shifts |
| Q003 | branch-compare | Both | Script | Distinguish or replace kinds of absence. A [keyed score](../../Script/Examples/Peers.mas) can give zero to an empty source while preserving a missing sum. General absence tests remain open. |
| Q004 | branch-compare | Both | Open | Raise, catch or observe failure |
| Q005 | branch-compare | Both | Script | Select a branch with an evaluation policy. `if … then … else …` chooses a numeric result or `missing`. Evaluation strategy is fixed. |
| Q006 | branch-compare | Both | Open | Test type or value properties |
| Q007 | branch-compare | Both | Script | Compare values or identities with explicit coercion. Numeric comparisons use fixed type rules. Explicit coercion and identity policies remain open. |
| Q008 | calendar-selection | DAX | Script | Evaluate a balance at a period boundary. `first` and `last` read a measure at the first or last day of the chosen period. |
| Q009 | calendar-selection | Both | Script | Shift selected dates or select a related period. `period` selects a related whole period. `corresponding` selects a day by ordinal. Shifting arbitrary selected subsets remains open. |
| Q010 | calendar-selection | Both | Script | Choose a bounded interval. `trailing` takes a positive number of days ending at the anchor. |
| Q011 | calendar-selection | Both | Script | Restrict a period through an endpoint. `toDate` ends at the last visible day. The anchor is fixed. |
| Q012 | calendar-selection | Both | Internal | Find a boundary of a calendar period. A calendar reading finds the boundary internally. Returning the boundary date itself remains open. |
| Q013 | calendar-selection | DAX | Open | Identify the first or last selected date |
| Q014 | calendar-selection | DAX | Script | Evaluate a measure over a period to date. A named measure can include a ratio or distinct count. [Cube totals](../README.md#reusing-a-calculation-over-a-period) restrict dependencies to supported scalar inputs from one fact source. |
| Q015 | cardinality | DAX | Open | Estimate distinct cardinality with an error contract |
| Q016 | cardinality | Both | Script | Count eligible observations or blanks. `count` counts a required column. Counting blanks or present values of a nullable column remains open. |
| Q017 | cardinality | DAX | Script | Count rows. Count a required key to count rows. Bare `count(source)` is limited to the keyed score guard. |
| Q018 | cardinality | Both | Script | Count distinct identities with an absence convention. `count(distinct(…))` counts required identities. An empty count yields zero. The cube path requires a supported integer key. |
| Q019 | cardinality | MDX | Open | Count structural components |
| Q020 | cash-flow | DAX | Open | Derive a coupon schedule, day count or accrual |
| Q021 | cash-flow | Both | Open | Allocate depreciation across periods |
| Q022 | cash-flow | Both | Open | Resolve payment, term or interest components |
| Q023 | cash-flow | DAX | Open | Price a security or derive its duration, discount or yield |
| Q024 | cash-flow | DAX | Open | Translate fractional currency quotations |
| Q025 | cash-flow | DAX | Open | Convert rates or growth horizons |
| Q026 | cash-flow | Both | Open | Accumulate or discount equally spaced flows |
| Q027 | cash-flow | Both | Open | Infer a periodic rate under stated assumptions |
| Q028 | cash-flow | DAX | Open | Solve for a dated return and report solver status |
| Q029 | cash-flow | DAX | Open | Discount dated flows at a supplied rate |

### Context, populations, coordinates and hierarchies

| ID | Family | Source | Status | Question and scope |
|---|---|---|---|---|
| Q030 | change-scope | DAX | Internal | Remove filters while defining which restrictions survive. Calendar and peer scopes have fixed rules for releasing filters. The author cannot choose an arbitrary list. |
| Q031 | change-scope | DAX | Script | Recover a surrounding selection for comparison. `selected(p)` restores role keys for a measure, visit sum or order. The surrounding selection cannot be passed as an independent value. |
| Q032 | change-scope | DAX | Script | Evaluate under replaced or intersected restrictions. `m[p]` intersects the current scope with the admitted tuples. General filter replacement remains open. |
| Q033 | change-scope | DAX | Open | Change relationship direction or active role |
| Q034 | combine-populations | Both | Script | Form products with an explicit compatibility rule. Form tuples over distinct direct roles. A positive occurrence count admits a tuple. |
| Q035 | combine-populations | Both | Internal | Preserve or eliminate repeated occurrences under set operations. A restriction uses each tuple once and a visit sum preserves counts. Operations on two named populations remain open. |
| Q036 | combine-populations | Both | Open | Expand each input into results and combine them |
| Q037 | combine-populations | DAX | Open | Match rows and specify the fate of unmatched inputs |
| Q038 | context-inspection | DAX | Open | Observe direct or propagated filters |
| Q039 | context-inspection | DAX | Internal | Enumerate visible values or demand one. Keyed evaluation inspects the current key. Reusable scalar keys and enumerations remain open. |
| Q040 | context-inspection | DAX | Internal | Observe grouping level. Generated scope checks guard subject readings. Authors cannot query the displayed level. |
| Q041 | context-inspection | MDX | Internal | Restrict members to an existing context. The generated peer set respects context. Authors cannot apply that operation to an arbitrary set. |
| Q042 | coordinate-resolution | MDX | Open | Inspect a pass or refer to the current assignment |
| Q043 | coordinate-resolution | MDX | Open | Resolve a data, default, unknown or applicable member |
| Q044 | coordinate-resolution | MDX | Internal | Retrieve a member or tuple by key or position. The cube Weave uses `Item(index)` to check a position. A script gets a measure value at that slot. It cannot pass the tuple on. |
| Q045 | coordinate-resolution | MDX | Open | Map across hierarchies or query another cube |
| Q046 | coordinate-resolution | MDX | Open | Resolve a named member |
| Q047 | coordinate-resolution | MDX | Open | Retrieve typed values and properties at a coordinate |
| Q048 | distribution | DAX | Open | Evaluate mass, density, cumulative probability or a tail |
| Q049 | distribution | DAX | Open | Invert a probability with a tail and endpoint convention |
| Q050 | distribution | DAX | Open | Calculate a confidence margin for a stated model |
| Q051 | group-and-total | DAX | Open | Retain empty groups with an explicit visibility policy |
| Q052 | group-and-total | DAX | Script | Form groups and evaluate expressions at their grain. Evaluate an occurrence count and a named expression per role tuple. Publishing a grouped result table remains open. |
| Q053 | group-and-total | DAX | Open | Generate or identify subtotal rows |
| Q054 | group-and-total | DAX | Open | Separate which groups appear from how values are evaluated |
| Q055 | hierarchy-navigation | DAX | Open | Encode or inspect ancestor paths |
| Q056 | hierarchy-navigation | MDX | Internal | Enumerate members and control inclusion of calculated members. The cube Weave enumerates members. The author cannot control calculated-member inclusion. |
| Q057 | hierarchy-navigation | MDX | Internal | Traverse kinship or descendants. Calendar windows navigate ancestors and descendants. General traversal over a chosen hierarchy remains open. |
| Q058 | hierarchy-navigation | MDX | Open | Inspect hierarchy structure or level |
| Q059 | hierarchy-navigation | MDX | Open | Expand or collapse a displayed hierarchy |
| Q060 | hierarchy-navigation | MDX | Internal | Move in declared member order. Period offsets use member order internally. A script order uses a score. General navigation in native member order remains open. |
| Q061 | hierarchy-navigation | MDX | Open | Put members in hierarchical order |
| Q062 | hierarchy-navigation | MDX | Open | Test ancestry, generation or leaf status |
| Q063 | lexical-binding | DAX | Open | Resolve a current group or enclosing row |
| Q064 | lexical-binding | MDX | Script | Resolve the active tuple, member or position. `position(route)` returns the unique position of the active tuple. Passing the tuple itself remains open. |

### Metadata, aggregation, reporting and observations

| ID | Family | Source | Status | Question and scope |
|---|---|---|---|---|
| Q065 | metadata-session | DAX | Open | Inspect storage, dictionary or physical statistics |
| Q066 | metadata-session | Both | Open | Read caller identity, culture or supplied session data |
| Q067 | metadata-session | DAX | Open | Delegate to a measure or inspect a calculation target |
| Q068 | metadata-session | Both | Open | Discover model objects, roles of columns or relationships |
| Q069 | metadata-session | DAX | Open | Inspect dependencies, definitions, coverage or refresh policy |
| Q070 | metadata-session | DAX | Open | Inspect roles, membership or permissions |
| Q071 | metadata-session | Both | Open | Resolve a name, format, translation or model reference |
| Q072 | metadata-session | DAX | Open | Inspect function metadata |
| Q073 | metadata-session | Both | Open | Inspect performance indicators and their components |
| Q074 | native-rollup | MDX | Internal | Invoke the modeled rollup at a coordinate. The cube Weave uses native aggregation over a day set. Invoking a rollup at arbitrary coordinates remains open. |
| Q075 | native-rollup | Cube | Cube | Declare native aggregation or account-specific behavior. The deployment mapper accepted `Sum`, `Count`, `Min` and `Max`. It rejected physical `Average`. Account rules remain open. |
| Q076 | native-rollup | Cube | Cube | Recompute distinct identities at the parent. The [parent rollup](../README.md#distinct-count-rollup) recomputed distinct identities across children. |
| Q077 | native-rollup | Cube | Open | Disable aggregation |
| Q078 | native-rollup | Cube | Open | Give children equal weight |
| Q079 | native-rollup | Cube | Open | Choose an ordered child subject to eligibility |
| Q080 | numeric-fold | Both | Script | Average the declared units. `mean` can average present keyed scores. Source-column means encounter the separate cube deployment issue in Q075. |
| Q081 | numeric-fold | DAX | Open | Combine units by geometric mean |
| Q082 | numeric-fold | Both | Script | Find an extreme value. `min` and `max` take a numeric column. A general expression over peers remains open. |
| Q083 | numeric-fold | Both | Script | Form sums or products at the declared grain. Sum a numeric column, present keyed scores or a measure weighted by visits. A general product reduction remains open. |
| Q084 | numeric-fold | Both | Open | Estimate spread with a population or sample convention |
| Q085 | output-host | DAX | Open | Return contributing detail |
| Q086 | output-host | DAX | Open | Emit a diagnostic observation |
| Q087 | output-host | DAX | Open | Navigate or reduce a visual axis |
| Q088 | output-host | DAX | Open | Serialize an answer for a consumer |
| Q089 | output-host | MDX | Open | Inspect displayed axis positions |
| Q090 | output-host | MDX | Open | Recalculate totals over a displayed population |
| Q091 | paired-estimation | Both | Open | Fit, evaluate or inspect a regression |
| Q092 | paired-estimation | MDX | Open | Measure dependence with intact pairs |
| Q093 | paired-estimation | MDX | Open | Request a prediction from an external model |
| Q094 | pick-observation | DAX | Open | Pick the identity of an eligible observation |
| Q095 | pick-observation | DAX | Script | Return a value at an eligible observation. `first` or `last` returns a measure at a day boundary. `known` selects the first or last present reading. |

### Construction, order, relationships and sampling

| ID | Family | Source | Status | Question and scope |
|---|---|---|---|---|
| Q096 | population-shape | DAX | Open | Construct explicit rows |
| Q097 | population-shape | DAX | Internal | Project columns and preserve or change binding. Weaves shape intermediate tables. The author cannot specify a projection. |
| Q098 | population-shape | DAX | Open | Generate a range or calendar |
| Q099 | population-shape | MDX | Open | Represent members, tuples or sets in another form |
| Q100 | population-shape | MDX | Open | Resolve text to a model object or value |
| Q101 | quantile | Both | Open | Find the middle with explicit missing and even-size policies |
| Q102 | quantile | DAX | Open | Interpolate an inclusive or exclusive quantile |
| Q103 | rank-window | DAX | Script | Identify ordered rows, partitions and frames. An order sorts eligible keys once each by one numeric measure. Partitions, secondary keys and general frames remain open. |
| Q104 | rank-window | DAX | Script | Test an ordering boundary. `if standing <= 1 then 1 else missing` tests a rank threshold including ties. Comparing ordered tuples against an arbitrary boundary remains open. |
| Q105 | rank-window | Both | Script | Assign rank with a tie convention. `place(route)` gives competition rank with gaps in either direction. A tied rank has no unique position. |
| Q106 | rank-window | Both | Internal | Select leaders or trailers by count, fraction or cumulative amount. A rank threshold flags leaders. Generated `TOPN` can isolate a slot. Returning an ordered subset for another calculation remains open. |
| Q107 | rank-window | MDX | Script | Slice a positional sequence. `m[route - 1]` and `m[at(route, 1)]` read one relative or absolute slot. Multiple slots remain open. |
| Q108 | rank-window | MDX | Script | Require or release order. A named order binds a population and a score. The original population remains available separately. General removal of ordering remains open. |
| Q109 | relationship-read | DAX | Open | Resolve a key with ambiguity handling |
| Q110 | relationship-read | DAX | Open | Follow a relationship to a value or a set of rows |
| Q111 | sampling | Both | Open | Draw a variate from a stated random source |
| Q112 | sampling | DAX | Open | Select a sample under an inclusion rule |
| Q113 | sampling | DAX | Open | Select points for coverage |

### Scalar expressions and selection

| ID | Family | Source | Status | Question and scope |
|---|---|---|---|---|
| Q114 | scalar-calendar | Both | Open | Construct or parse a date or time |
| Q115 | scalar-calendar | Both | Open | Count date boundaries, work days or year fractions |
| Q116 | scalar-calendar | Both | Open | Extract a calendar field |
| Q117 | scalar-calendar | Both | Open | Shift a date or reach a month end |
| Q118 | scalar-calendar | Both | Open | Read a local or UTC clock |
| Q119 | scalar-conversion | Both | Open | Convert values under a type, locale and precision contract |
| Q120 | scalar-number | Both | Script | Apply signed arithmetic with a zero and missing policy. Named numeric arithmetic propagates missing operands. Division by zero returns missing. Alternative policies remain open. |
| Q121 | scalar-number | Both | Open | Evaluate angle or hyperbolic functions and constants |
| Q122 | scalar-number | Both | Open | Quantize with sign and tie rules |
| Q123 | scalar-number | DAX | Open | Count combinations or compute integer functions |
| Q124 | scalar-number | Both | Open | Evaluate powers, roots and logarithms with domain limits |
| Q125 | scalar-number | MDX | Open | Express an integer in another radix |
| Q126 | scalar-text | Both | Open | Concatenate with order and separator rules |
| Q127 | scalar-text | Both | Open | Compare, find or score text with matching rules |
| Q128 | scalar-text | Both | Open | Format, label or encode a value |
| Q129 | scalar-text | Both | Open | Slice or transform text with explicit units and case rules |
| Q130 | scalar-text | Both | Open | Translate characters and numeric codes |
| Q131 | selection-shape | DAX | Internal | Test row or value membership. The Tabular Weave tests the whole subject tuple with `IN`. There is no independent membership predicate. |
| Q132 | selection-shape | Both | Script | Collapse duplicates under a stated identity. A joint restriction admits each tuple once. Individual visit payloads remain unavailable. |
| Q133 | selection-shape | Both | Script | Select by predicate. A conditional count admits tuples by comparison at their grain. |
| Q134 | selection-shape | DAX | Internal | Bind a selection to a target. Role bindings stay with the population. Rebinding the selection to unrelated target columns remains open. |
| Q135 | selection-shape | MDX | Script | Project or retain coordinates by compatibility, presence or value. A rule retains whole tuples by value. Projection onto a subset of roles remains open. |
