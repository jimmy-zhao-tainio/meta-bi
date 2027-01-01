# Which analytical questions can By answer?

[By manual](README.md) · [Verification](Verification/README.md) · [Cases](Verification/Examples.md) · **Coverage**

This ledger records the evidence for **130 analytical questions**. Each
has at least one calculation checked on Tabular and Multidimensional
after a data change and refresh. Read the last column for the boundary
of each claim. For example, Q048 tests normal probabilities. Other
distributions need their own evidence.

[Find a question](#find-a-question) · [Check a claim](#how-to-check-a-claim) · [Audit history](#what-changed) · [External inputs](#where-external-evidence-comes-from)

## Coverage

The 135 rows fall into 28 groups. Q001–Q074 and Q080–Q135 cover
analytical questions. Q075–Q079 record five physical cube settings.
They share a section with Q074, which tests an aggregation already
defined in the model.

| Origin of the question | Questions with live evidence |
|---|---:|
| DAX and MDX | 49 |
| DAX | 54 |
| MDX | 27 |
| **Total** | **130** |

**Origin** identifies the source of a question. **Live** identifies a
check on both deployed engines, regardless of origin. **Cube** points to
the [inventory of native settings](../MeasureSupport/NativeCube.tsv).
The [measure support inventory](../MeasureSupport/README.md) counts
constructs, functions and overloads separately. One question can require
several constructs. A result for one composition cannot establish full
semantic equivalence with either target language.

<details>
<summary>How to read earlier audits</summary>

- **Finite** records a native experiment with an explicit finite population.
- **Roundtrip** records a successful script export and re-import.
- **Related** identifies a nearby capability and the missing distinction.
- **Unconfirmed** means the audit found no qualifying example.

</details>

## Find a question

| IDs | Group | IDs | Group |
|---|---|---|---|
| Q001–Q007 | [Logic and comparison](#logic-and-comparison) | Q080–Q084 | [Numeric reductions](#numeric-reductions) |
| Q008–Q014 | [Selecting periods](#selecting-periods) | Q085–Q090 | [Reports and the host application](#reports-and-the-host-application) |
| Q015–Q019 | [Counting](#counting) | Q091–Q093 | [Paired observations](#paired-observations) |
| Q020–Q029 | [Cash flows](#cash-flows) | Q094–Q095 | [Choosing an observation](#choosing-an-observation) |
| Q030–Q033 | [Changing the evaluation context](#changing-the-evaluation-context) | Q096–Q100 | [Constructing populations](#constructing-populations) |
| Q034–Q037 | [Combining populations](#combining-populations) | Q101–Q102 | [Quantiles](#quantiles) |
| Q038–Q041 | [Inspecting the current context](#inspecting-the-current-context) | Q103–Q108 | [Rank, order and windows](#rank-order-and-windows) |
| Q042–Q047 | [Resolving a coordinate](#resolving-a-coordinate) | Q109–Q110 | [Following relationships](#following-relationships) |
| Q048–Q050 | [Probability distributions](#probability-distributions) | Q111–Q113 | [Sampling](#sampling) |
| Q051–Q054 | [Grouping and totals](#grouping-and-totals) | Q114–Q118 | [Calendar arithmetic](#calendar-arithmetic) |
| Q055–Q062 | [Navigating a hierarchy](#navigating-a-hierarchy) | Q119 | [Converting values](#converting-values) |
| Q063–Q064 | [Accessing the current or enclosing calculation](#accessing-the-current-or-enclosing-calculation) | Q120–Q125 | [Numeric functions](#numeric-functions) |
| Q065–Q073 | [Metadata and session inputs](#metadata-and-session-inputs) | Q126–Q130 | [Text](#text) |
| Q074–Q079 | [Physical cube aggregation](#physical-cube-aggregation) | Q131–Q135 | [Selecting and projecting](#selecting-and-projecting) |

## How to check a claim

1. Open the linked analysis or fixture in the row. Read the final column
   for the request, inputs and limits. Q104, for example, refers to
   `Standing-cut` in the [Standing analysis](../DeploymentTests/Standing.mas).
2. Find the [case and fixture](Verification/Examples.md) and its
   [deployment instructions](../DeploymentTests/README.md). The fixture
   supplies the model definition, data, request and independent
   expectations. For Q104, inspect race 2 in
   [CompositionData.cs](../DeploymentTests/CompositionData.cs).
3. Open a completed run in the [offline reader](Verification/README.md#read-several-analyses-together).
   Use the default `after` phase and open **Standing**, report **cut**.
   Rider 1 ties for second place but loses the second seat on input order.
   Check both `qualifies` and `seated` against the expected cells.

Some report definitions extend the source analysis. See
[Shares](../DeploymentTests/MarketRankings.mas.inc),
[Organisation](../DeploymentTests/Program.Organisation.cs),
[Regional choices](../DeploymentTests/Program.Regional.cs),
[Regional rankings and totals](../DeploymentTests/RegionalRankings.mas.inc)
and [Observations](../DeploymentTests/Program.Sequences.cs).

The refreshed runs in this audit covered **45 cases**, **96 query pairs**,
**4,098 value comparisons per engine** and **two empty results**. The
cases comprise the 30 original analyses, 14 additional analyses and a
second binding of Addresses called Adjusted. A [finite query](../NativeTests/README.md)
checks an expression on embedded inputs. Refresh behaviour requires
deployment evidence.

## What changed

At `e65e64b`, 60 questions had live evidence. The table lists selected
changes since then. Q007 also gained a comparison between a parsed
integer and a numeric value.

| Questions | Evidence |
|---|---|
| Q036, Q037, Q043, Q046, Q109 | [Routing](../DeploymentTests/Routing.mas) uses one matching rule for an assignment and a list of every match. |
| Q042, Q067 | [Scorecard](../DeploymentTests/Scorecard.mas) reads the old and new values of each assignment. A total that names the assigned measures changes. An equal total computed from raw facts stays put. |
| Q087, Q089, Q113 | [Trace](../DeploymentTests/Trace.mas) follows the viewer’s order through two arrangements and a change of membership. |
| Q038, Q063 | [Regional](../DeploymentTests/RegionalRankings.mas.inc) follows restrictions from roles to facts and carries two enclosing shop readings into one comparison. |
| Q041 | [Shares](../DeploymentTests/MarketRankings.mas.inc) reads the same set at a row, a pair, the selection and the full domain. [Regional](../DeploymentTests/RegionalRankings.mas.inc) reads it again at subtotals. |
| Q058, Q059, Q061, Q062 | [Organisation](../DeploymentTests/Program.Organisation.cs) follows individual generations, orders two trees and opens selected branches before and after a move. |
| Q040, Q051 | [Regional](../DeploymentTests/RegionalRankings.mas.inc) distinguishes grouping from selection and missing observations from reported zero. |
| Q064, Q104, Q105 | [Standing](../DeploymentTests/Standing.mas) reads a position, applies a cutoff, and distinguishes peers from consecutive slots. |
| Q094 | [Observations](../DeploymentTests/Program.Sequences.cs) returns the selected sample’s key with the readings. |
| Q008, Q012, Q013, Q074, Q098, Q116, Q117 | [Balances](../DeploymentTests/Balances.mas) separates calendar days, selected dates and dates with a reading. |
| Q020–Q025, Q081, Q124 | [Terms](../DeploymentTests/Terms.mas) shares a growth factor between a loan, a security and a comparison across contracts. |
| Q026, Q027 | [CashFlows](../DeploymentTests/Program.Cash.cs) changes the clock without changing the payments. |
| Q010, Q039, Q055, Q060, Q082, Q090 | Existing calculations now have narrower, explicit claims in this ledger. |

## Where external evidence comes from

Three questions depend on information outside the observed rows. Each test changes that information independently.

| Question | What changes while the inputs stay fixed? |
|---|---|
| Q065 · Storage | SQL Server rebuilds the Journals table with PAGE compression. The same three rows now have a different storage setting. |
| Q070 · Access | The direct SELECT grant on Vouchers passes from LedgerAudit to LedgerReview. The number of readers stays at one. |
| Q093 · Prediction | One training example changes. The model revises two of its four predictions for the same journeys. |

[CatalogueFacts](../DeploymentTests/CatalogueFacts.mas) reads a snapshot of
SQL Server metadata at refresh. It establishes neither effective access
through inherited roles nor the compression of an Analysis Services model.
[Transit](../DeploymentTests/Transit.mas) uses a separate scoring step
between a feature query and a report. The host submits the inputs and
loads the keyed answers. Both engines evaluate the signed errors
defined in By.

## Logic and comparison

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q001 | Combine truth values under a specified logic | Both | Live | [Labels](../Script/Examples/Analysis/Labels.mas). Combine a comparison, membership and negation under fixed truth rules. |
| Q002 | Operate on fixed width flags and shifts | DAX | Live | [Numbers](../DeploymentTests/Numbers.mas). Intersect two unsigned bytes, then shift the result in either direction with overflow discarded. |
| Q003 | Distinguish or replace kinds of absence | Both | Live | [Missing](../Script/Examples/Analysis/Missing.mas), [Unserved](../Script/Examples/Analysis/Unserved.mas). Empty input, missing amounts, known zero and cancellation have separate checks. An empty set has count 0 and no mean. |
| Q004 | Raise, catch or observe failure | Both | Live | [Codes](../DeploymentTests/Codes.mas). Observe a failed conversion and recover separately from missing input. The operation must declare a failure domain. |
| Q005 | Select a branch with an evaluation policy | Both | Live | [Missing](../Script/Examples/Analysis/Missing.mas). Nested conditions choose a value or missing under the built-in evaluation policy. |
| Q006 | Test type or value properties | Both | Live | [Numbers](../DeploymentTests/Numbers.mas). Parity on signed integers using floor. No runtime type inquiry. |
| Q007 | Compare values or identities with explicit coercion | Both | Live | [Codes](../DeploymentTests/Codes.mas). Compare a signed decimal string to a number after explicit conversion. Invalid text and absent input remain distinguishable. |

## Selecting periods

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q008 | Evaluate a balance at a period boundary | DAX | Live | [Balances](../DeploymentTests/Balances.mas). Closing on the last report in a month, carrying the last daily total, and carrying each account separately give three distinct answers for April. |
| Q009 | Shift selected dates or select a related period | Both | Live | [Comparable](../Script/Examples/Analysis/Comparable.mas). Map fiscal week and weekday to another year. Day 8 compares 27 with 16 after refresh. |
| Q010 | Choose a bounded interval | Both | Live | [Regional](../Script/Examples/Analysis/Regional.mas). An inclusive 2020..2025 key interval excludes 2019 and 2026. A rolling interval over a sparse calendar remains separate. |
| Q011 | Restrict a period through an endpoint | Both | Live | [Comparable](../Script/Examples/Analysis/Comparable.mas). Quarter to date at the active day. Quarter keys identify periods across fiscal years. |
| Q012 | Find a boundary of a calendar period | Both | Live | [Balances](../DeploymentTests/Balances.mas). Month start and end include dates absent from the model. February 2024 ends on the 29th. |
| Q013 | Identify the first or last selected date | DAX | Live | [Balances](../DeploymentTests/Balances.mas). Minimum and maximum of selected dates with unordered keys. The last selected date has no facts. |
| Q014 | Evaluate a measure over a period to date | DAX | Live | [Comparable](../Script/Examples/Analysis/Comparable.mas). Accumulate revenue through the current day. No claim for repeating quarter labels. |

## Counting

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q015 | Estimate distinct cardinality with an error contract | DAX | Live | [Sampling](../Script/Examples/Analysis/Sampling.mas). Requested error and confidence. Exact distinct count satisfies both. No approximate algorithm inferred. |
| Q016 | Count eligible observations or blanks | Both | Live | [Missing](../Script/Examples/Analysis/Missing.mas), [Unserved](../Script/Examples/Analysis/Unserved.mas). Count known amounts against source rows. An empty route population gives a visible zero. |
| Q017 | Count rows | DAX | Live | [Visits](../Script/Examples/Analysis/Visits.mas). The refreshed journey has eight visits to four distinct stations. |
| Q018 | Count distinct identities with an absence convention | Both | Live | [Visits](../Script/Examples/Analysis/Visits.mas). Distinct station identities collapse revisits. All stations in the fixture are known. |
| Q019 | Count structural components | MDX | Live | [Scorecard](../DeploymentTests/Scorecard.mas). Count the columns of a bound role and the visible measures of its model. |

## Cash flows

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q020 | Derive a coupon schedule, day count or accrual | DAX | Live | [Terms](../DeploymentTests/Terms.mas). Simple accrued interest on actual days over 365, including a leap day. Coupon schedules remain open. |
| Q021 | Allocate depreciation across periods | Both | Live | [Terms](../DeploymentTests/Terms.mas). Straight-line expense from principal, residual value and number of periods. |
| Q022 | Resolve payment, term or interest components | Both | Live | [Terms](../DeploymentTests/Terms.mas). Level payments in arrears with a separate zero-rate limit. Term recovered from nonzero growth. |
| Q023 | Price a security or derive its duration, discount or yield | DAX | Live | [Terms](../DeploymentTests/Terms.mas). Coupon price at a payment boundary with fixed coupons and redemption at par. No stub periods. |
| Q024 | Translate fractional currency quotations | DAX | Live | [Terms](../DeploymentTests/Terms.mas). Nonnegative decimal quotations with two digits denoting thirty-seconds, including 98.31 and 99.01. |
| Q025 | Convert rates or growth horizons | DAX | Live | [Terms](../DeploymentTests/Terms.mas). Effective annual rate and its inverse from the number of periods per year. Zero growth leaves the inferred term undefined. |
| Q026 | Accumulate or discount equally spaced flows | Both | Live | [CashFlows](../DeploymentTests/Program.Cash.cs). Periodic discounting starts at position zero. The same postings produce a different value on actual/365. |
| Q027 | Infer a periodic rate under stated assumptions | Both | Live | [CashFlows](../DeploymentTests/Program.Cash.cs). Per-period rates on ordered payments. Two roots, a repeated root, a negative rate and a single positive root on unevenly dated payments. |
| Q028 | Solve for a dated return and report solver status | DAX | Live | [CashFlows](../Script/Examples/Analysis/CashFlows.mas). A dated return, the number of roots and one positive root. Iterative convergence status remains open. |
| Q029 | Discount dated flows at a supplied rate | DAX | Live | [CashFlows](../Script/Examples/Analysis/CashFlows.mas). Dated payments discounted at a supplied 6 percent on actual/365. |

## Changing the evaluation context

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q030 | Remove filters while defining which restrictions survive | DAX | Live | [Shares](../Script/Examples/Analysis/Shares.mas), [Regional](../Script/Examples/Analysis/Regional.mas). Shares-winner shows one shop at 180, the selection at 300 and the market at 1,250. Regional-choices clears one coordinate at a time. |
| Q031 | Recover a surrounding selection for comparison | DAX | Live | [Shares](../Script/Examples/Analysis/Shares.mas). The denominator retains both selected shops when only the winner is displayed. |
| Q032 | Evaluate under replaced or intersected restrictions | DAX | Live | [Defending](../Script/Examples/Analysis/Defending.mas), [Regional](../Script/Examples/Analysis/Regional.mas). Regional-choices at (1,3) gives 67 in either simultaneous order. Nesting the choices gives 1,120 or 852. |
| Q033 | Change relationship direction or active role | DAX | Live | [Addresses](../Script/Examples/Analysis/Addresses.mas). Choose between bound billing and delivery roles. General direction changes untested. |

## Combining populations

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q034 | Form products with an explicit compatibility rule | Both | Live | [Unserved](../Script/Examples/Analysis/Unserved.mas). Origin by destination cross restricted to distinct endpoints. |
| Q035 | Preserve or eliminate repeated occurrences under set operations | Both | Live | [Buyers](../Script/Examples/Analysis/Buyers.mas), [Unserved](../Script/Examples/Analysis/Unserved.mas). Combine identities before or after projecting to buyers. Intersect, unite and subtract correlated route pairs. General bag multiplicity remains open. |
| Q036 | Expand each input into results and combine them | Both | Live | [Routing](../DeploymentTests/Routing.mas). For each ticket expand all desks with the requested name. The four matching pairs become six after refresh. |
| Q037 | Match rows and specify the fate of unmatched inputs | DAX | Live | [Routing](../DeploymentTests/Routing.mas). One report retains every ticket and selects a reserve on absence. Another returns just the matching pairs. |

## Inspecting the current context

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q038 | Observe direct or propagated filters | DAX | Live | [Regional](../DeploymentTests/RegionalRankings.mas.inc). Regional-filters follows direct role restrictions into a fact input. Regional-absent retains them with no facts. Regional-explicit and Regional-implicit distinguish an explicit selection of every shop from no selection. Covers directly bound relationships. |
| Q039 | Enumerate visible values or demand one | DAX | Live | [Shares](../DeploymentTests/MarketRankings.mas.inc), [Regional](../DeploymentTests/RegionalRankings.mas.inc). Shares-outside returns one middle shop and counts three covered shops. Regional-rankings leaves the identity empty on a three-way tie. |
| Q040 | Observe grouping level | DAX | Live | [Regional](../DeploymentTests/RegionalRankings.mas.inc). Regional-levels distinguishes detail, subtotal and total even with one visible child. The year and quarter remain grouped without facts. |
| Q041 | Restrict members to an existing context | MDX | Live | [Shares](../DeploymentTests/MarketRankings.mas.inc), [Regional](../DeploymentTests/RegionalRankings.mas.inc). Shares-current intersects the middle set with the active role. Regional-levels counts three shops at a subtotal with one visible child. This covers role identities, leaving arbitrary tuple sets open. |

## Resolving a coordinate

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q042 | Inspect a pass or refer to the current assignment | MDX | Live | [Scorecard](../DeploymentTests/Scorecard.mas). Read each scenario assignment alongside its original value. This covers the authored assignments, leaving engine calculation passes open. |
| Q043 | Resolve a data, default, unknown or applicable member | MDX | Live | [Routing](../DeploymentTests/Routing.mas). Resolve a unique designated standby desk when a request has no matches. The designation is ordinary data. |
| Q044 | Retrieve a member or tuple by key or position | MDX | Live | [Visits](../Script/Examples/Analysis/Visits.mas), [Incidents](../DeploymentTests/Incidents.mas), [Standing](../DeploymentTests/Standing.mas). Read a stop, use a field of an indexed record or retrieve a value at an absolute position. Arbitrary tuple reuse remains open. |
| Q045 | Map across hierarchies or query another cube | MDX | Live | [Crosswalk](../DeploymentTests/Crosswalk.mas). Relate two parent hierarchies by common identity and compare depth and subtree size. Both are in one catalog. |
| Q046 | Resolve a named member | MDX | Live | [Routing](../DeploymentTests/Routing.mas). Resolve an exact label in a chosen role, including ambiguous names. No parsing of engine unique names. |
| Q047 | Retrieve typed values and properties at a coordinate | MDX | Live | [Leaders](../Script/Examples/Analysis/Leaders.mas). Member properties of ranked riders, including names and age. |

## Probability distributions

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q048 | Evaluate mass, density, cumulative probability or a tail | DAX | Live | [Uncertainty](../Script/Examples/Analysis/Uncertainty.mas), [Outlook](../DeploymentTests/Outlook.mas). Normal probabilities. No general distribution family implied. |
| Q049 | Invert a probability with a tail and endpoint convention | DAX | Live | [Quantiles](../DeploymentTests/Quantiles.mas). Invert a normal lower tail, reflect about the centre for the upper tail and leave endpoints missing. |
| Q050 | Calculate a confidence margin for a stated model | DAX | Live | [Uncertainty](../Script/Examples/Analysis/Uncertainty.mas). A 95 percent interval on a mean under a fixed convention. |

## Grouping and totals

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q051 | Retain empty groups with an explicit visibility policy | DAX | Live | [Regional](../DeploymentTests/RegionalRankings.mas.inc). Regional-gaps retains missing profit. After refresh 2020 Q2 has a known zero and stays out. The 2025 Q2 gap closes. |
| Q052 | Form groups and evaluate expressions at their grain | DAX | Live | [Grain](../Script/Examples/Analysis/Grain.mas), [Regional](../Script/Examples/Analysis/Regional.mas). Recalculate a named expression by grain and report grouped values. |
| Q053 | Generate or identify subtotal rows | DAX | Live | [Regional](../DeploymentTests/RegionalRankings.mas.inc). Generate subtotal and total rows. Regional-levels can branch on the retained axes. |
| Q054 | Separate which groups appear from how values are evaluated | DAX | Live | [Regional](../DeploymentTests/RegionalRankings.mas.inc). Filtering columns, hiding detail and computing subtotal amounts are independent. Regional-hurdle compares two calculations. |

## Navigating a hierarchy

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q055 | Encode or inspect ancestor paths | DAX | Live | [Organisation](../Script/Examples/Analysis/Organisation.mas). Count the ancestors on a supplied parent chain. Employee 20 has two, root 10 has none. No path serialization. |
| Q056 | Enumerate members and control inclusion of calculated members | MDX | Live | [Scorecard](../DeploymentTests/Scorecard.mas). Count the visible measure collection with and without calculated entries. No policy for calculated dimension members. |
| Q057 | Traverse kinship or descendants | MDX | Live | [Organisation](../Script/Examples/Analysis/Organisation.mas). Descendants, siblings and ancestors in a bound hierarchy. |
| Q058 | Inspect hierarchy structure or level | MDX | Live | [Organisation](../DeploymentTests/Program.Organisation.cs). Organisation-navigation reads depth, immediate manager, grandparent and child count in a declared parent hierarchy. Native level metadata remains open. |
| Q059 | Expand or collapse a displayed hierarchy | MDX | Live | [Organisation](../DeploymentTests/Program.Organisation.cs). Organisation-expanded opens the top three earners. The move under a closed parent hides 20 and its branch. Organisation-roots closes every branch. |
| Q060 | Move in declared member order | MDX | Live | [Race](../Script/Examples/Analysis/Race.mas), [Regional](../Script/Examples/Analysis/Regional.mas), [Standing](../DeploymentTests/Standing.mas). Visit the predecessor in a declared order within a partition. This covers ordered peers, with no claim for arbitrary native hierarchy navigation. |
| Q061 | Put members in hierarchical order | MDX | Live | [Organisation](../DeploymentTests/Program.Organisation.cs). Organisation-tree visits parents before children, with ascending sibling keys. Employee −110 follows parent 90 in the refreshed tree. |
| Q062 | Test ancestry, generation or leaf status | MDX | Live | [Organisation](../DeploymentTests/Program.Organisation.cs). Organisation-navigation isolates children and grandchildren by exact link distance. Employee 60 has one child even though that child has no pay record. |

## Accessing the current or enclosing calculation

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q063 | Resolve a current group or enclosing row | DAX | Live | [Regional](../DeploymentTests/RegionalRankings.mas.inc). Regional-capture compares the current shop with two enclosing readings of the same role. Regional-restricted carries the caller's member set through an iterator and its amount into a ranking. The caller supplies the relevant values explicitly. |
| Q064 | Resolve the active tuple, member or position | MDX | Live | [Standing](../DeploymentTests/Standing.mas). Standing-competition returns the active rider’s position within a race. A reusable arbitrary tuple remains open. |

## Metadata and session inputs

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q065 | Inspect storage, dictionary or physical statistics | DAX | Live | [CatalogueFacts](../DeploymentTests/CatalogueFacts.mas). Read partition rows and detect a change of SQL Server compression with identical logical data. |
| Q066 | Read caller identity, culture or supplied session data | Both | Live | [Session](../Script/Examples/Analysis/Session.mas). The caller provides a timestamp, UTC offset, culture, currency and region keys. No identity discovery or time-zone rules. |
| Q067 | Delegate to a measure or inspect a calculation target | DAX | Live | [Scorecard](../DeploymentTests/Scorecard.mas). Pass each base measure as an argument to a shared calculation that moves its context. The caller chooses the measures explicitly. |
| Q068 | Discover model objects, roles of columns or relationships | Both | Live | [Scorecard](../DeploymentTests/Scorecard.mas). Discover column names in declared order and inspect measure kinds in the bound model. No arbitrary server catalog discovery. |
| Q069 | Inspect dependencies, definitions, coverage or refresh policy | DAX | Live | [Catalogue](../Script/Examples/Analysis/Catalogue.mas). Inspect bound definitions and dependency links. Uses supplied metadata. |
| Q070 | Inspect roles, membership or permissions | DAX | Live | [CatalogueFacts](../DeploymentTests/CatalogueFacts.mas). Separate direct SELECT and UPDATE grants by table and role, excluding DENY. |
| Q071 | Resolve a name, format, translation or model reference | Both | Live | [Revisions](../Script/Examples/Analysis/Revisions.mas). Resolve Finance and Planning readings by explicit bindings, with alternate versions. No dynamic name discovery. |
| Q072 | Inspect function metadata | DAX | Live | [Scorecard](../DeploymentTests/Scorecard.mas). Read names and parameter types of authored definitions with explicit formals, including the signature formatter itself. |
| Q073 | Inspect performance indicators and their components | Both | Live | [Scorecard](../DeploymentTests/Scorecard.mas). Inspect actual and goal for two authored indicators and aggregate their status and attainment. No server KPI registry. |

## Physical cube aggregation

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q074 | Invoke the modeled rollup at a coordinate | MDX | Live | [Balances](../DeploymentTests/Balances.mas). The same month-to-date selection invokes the bound minimum, maximum and sum. Custom cube rollups remain open. |
| Q075 | Declare native aggregation or account-specific behavior | Cube | Cube | [Native settings](../MeasureSupport/NativeCube.tsv). The mapper handles Sum, Count, Min and Max. ByAccount is open. |
| Q076 | Recompute distinct identities at the parent | Cube | Cube | [Native settings](../MeasureSupport/NativeCube.tsv). Distinct count has a recorded parent rollup. This audit did not retest the cube setting. |
| Q077 | Disable aggregation | Cube | Cube | [Native settings](../MeasureSupport/NativeCube.tsv). Disabling aggregation remains unmapped. |
| Q078 | Give children equal weight | Cube | Cube | [Native settings](../MeasureSupport/NativeCube.tsv). The native setting remains open. The Totals analysis specifies a mean explicitly. |
| Q079 | Choose an ordered child subject to eligibility | Cube | Cube | [Native settings](../MeasureSupport/NativeCube.tsv). Native ordered child settings remain open. The Totals analysis requests the last known value explicitly. |

## Numeric reductions

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q080 | Average the declared units | Both | Live | [Grain](../Script/Examples/Analysis/Grain.mas), [Totals](../Script/Examples/Analysis/Totals.mas). Mean over specified units, including recomputed ratios. |
| Q081 | Combine units by geometric mean | DAX | Live | [Terms](../DeploymentTests/Terms.mas). Arithmetic mean of log annual growth factors, exponentiated. Equal weight and positive factors. |
| Q082 | Find an extreme value | Both | Live | [Outlook](../DeploymentTests/Outlook.mas). The zeroth percentile supplies the minimum in a later calculation. Q013 covers the first and last selected dates on deployed models. |
| Q083 | Form sums or products at the declared grain | Both | Live | [Grain](../Script/Examples/Analysis/Grain.mas), [Concentration](../Script/Examples/Analysis/Concentration.mas). Sum line amounts or shares over selected leaders. A general product reduction remains open. |
| Q084 | Estimate spread with a population or sample convention | Both | Live | [Uncertainty](../Script/Examples/Analysis/Uncertainty.mas). Sample spread under a fixed convention. |

## Reports and the host application

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q085 | Return contributing detail | DAX | Live | [Invoice](../Script/Examples/Analysis/Invoice.mas). Bound contribution details, with explicit columns. |
| Q086 | Emit a diagnostic observation | DAX | Live | [Codes](../DeploymentTests/Codes.mas). Return the observed value, absence and failure as diagnostic columns alongside the recovered answer. No server trace. |
| Q087 | Navigate or reduce a visual axis | DAX | Live | [Trace](../DeploymentTests/Trace.mas). Read the previous value and mean over neighbours in two caller-supplied displays. |
| Q088 | Serialize an answer for a consumer | DAX | Live | [Trace](../DeploymentTests/Trace.mas). Produce a delimited sequence of numeric key and height pairs in display order. |
| Q089 | Inspect displayed axis positions | MDX | Live | [Trace](../DeploymentTests/Trace.mas). Read each position in a single client axis, including renumbering when a requested member is absent. |
| Q090 | Recalculate totals over a displayed population | MDX | Live | [Shares](../DeploymentTests/MarketRankings.mas.inc). Shares-outside uses the same named set for visible rows and the total. Its refreshed rate is 0.19375. An arbitrary client axis or an implicit total over kept rows remains open. |

## Paired observations

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q091 | Fit, evaluate or inspect a regression | Both | Live | [Regression](../Script/Examples/Analysis/Regression.mas). Slope, fit, prediction and residual of a single-predictor regression. |
| Q092 | Measure dependence with intact pairs | MDX | Live | [Regression](../Script/Examples/Analysis/Regression.mas). Paired linear dependence via R squared. No signed covariance or correlation claimed. |
| Q093 | Request a prediction from an external model | MDX | Live | [Transit](../DeploymentTests/Transit.mas). Submit named features to a deployed predictor and use the returned estimates in a mean signed error. |

## Choosing an observation

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q094 | Pick the identity of an eligible observation | DAX | Live | [Observations](../Script/Examples/Analysis/Observations.mas), [Regional](../Script/Examples/Analysis/Regional.mas). Read the selected SampleKey. No eligible sample gives missing, followed by keys 2 and 5 after approvals. A tied winner can also have no unique identity. |
| Q095 | Return a value at an eligible observation | DAX | Live | [Observations](../Script/Examples/Analysis/Observations.mas), [Regional](../Script/Examples/Analysis/Regional.mas). Temperature, pressure, age and identity come from one eligible sample. Regional-choices reads revenue and margin at the same winning year. |

## Constructing populations

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q096 | Construct explicit rows | DAX | Live | [Scorecard](../DeploymentTests/Scorecard.mas). Construct a fixed sequence of records with matching fields whose values vary by depot. |
| Q097 | Project columns and preserve or change binding | DAX | Live | [Invoice](../Script/Examples/Analysis/Invoice.mas). Explicit detail columns from a bound source. No general rebinding claim. |
| Q098 | Generate a range or calendar | DAX | Live | [Balances](../DeploymentTests/Balances.mas). An inclusive interval supplies civil days by position, bounds and count even when absent from the role. Displaying new rows for every day remains open. |
| Q099 | Represent members, tuples or sets in another form | MDX | Live | [Trace](../DeploymentTests/Trace.mas). Represent an ordered set by a text path containing both key and height for each member. No general deserializer. |
| Q100 | Resolve text to a model object or value | MDX | Live | [Codes](../DeploymentTests/Codes.mas). Resolve text to a signed integer with a separate fallback for malformed input. |

## Quantiles

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q101 | Find the middle with explicit missing and even-size policies | Both | Live | [Uncertainty](../Script/Examples/Analysis/Uncertainty.mas). Ignore the missing fifth shipment. The middle pair of 6, 6, 14 and 18 gives 10. |
| Q102 | Interpolate an inclusive or exclusive quantile | DAX | Live | [Uncertainty](../Script/Examples/Analysis/Uncertainty.mas). Inclusive 95th percentile. |

## Rank, order and windows

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q103 | Identify ordered rows, partitions and frames | DAX | Live | [Race](../Script/Examples/Analysis/Race.mas), [Standing](../DeploymentTests/Standing.mas), [Regional](../Script/Examples/Analysis/Regional.mas). Multi-key partitions and relative windows compose with inner calculations. Regional-ahead changes from 30 to 50 when the winning region is chosen per candidate. |
| Q104 | Test an ordering boundary | DAX | Live | [Standing](../DeploymentTests/Standing.mas). Standing-cut compares place and position against two. After refresh rider 1 in race 2 qualifies by place but misses the second seat. |
| Q105 | Assign rank with a tie convention | Both | Live | [Standing](../DeploymentTests/Standing.mas). Competition ranking uses all declared keys. The feed breaks ties for positions alone. Equal third places are followed by fifth. |
| Q106 | Select leaders or trailers by count, fraction or cumulative amount | Both | Live | [Performance](../Script/Examples/Analysis/Performance.mas), [Concentration](../Script/Examples/Analysis/Concentration.mas), [Regional](../Script/Examples/Analysis/Regional.mas). Exact top and bottom, ties, expression scores and reductions over chosen members. Fractional and cumulative cutoffs remain open. |
| Q107 | Slice a positional sequence | MDX | Live | [Race](../Script/Examples/Analysis/Race.mas), [Standing](../DeploymentTests/Standing.mas). Read an absolute slot by race, use a relative neighbourhood by rider, and return missing beyond the last slot. |
| Q108 | Require or release order | MDX | Live | [Race](../Script/Examples/Analysis/Race.mas), [Standing](../DeploymentTests/Standing.mas). Two orders over the same population give different positions. Neither changes the original report row order. |

## Following relationships

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q109 | Resolve a key with ambiguity handling | DAX | Live | [Routing](../DeploymentTests/Routing.mas). Read match count and unique key together. No matches can use a reserve. Multiple matches stay unresolved. |
| Q110 | Follow a relationship to a value or a set of rows | DAX | Live | [Buyers](../Script/Examples/Analysis/Buyers.mas). From qualifying orders to buyer identities. |

## Sampling

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q111 | Draw a variate from a stated random source | Both | Live | [Quantiles](../DeploymentTests/Quantiles.mas). Transform uniform observations from a declared seeded stream into normal draws. The fixture supplies the uniform variates. |
| Q112 | Select a sample under an inclusion rule | DAX | Live | [Sampling](../Script/Examples/Analysis/Sampling.mas). Seeded stratified selection with a bound sampling frame and order. |
| Q113 | Select points for coverage | DAX | Live | [Trace](../DeploymentTests/Trace.mas). Choose both endpoints and the earlier middle position of a displayed series. No geometric sampling guarantee. |

## Calendar arithmetic

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q114 | Construct or parse a date or time | Both | Live | [Session](../Script/Examples/Analysis/Session.mas). Construct a local date using a supplied timestamp and fixed UTC offset. |
| Q115 | Count date boundaries, work days or year fractions | Both | Live | [Labels](../Script/Examples/Analysis/Labels.mas). Age in completed years. |
| Q116 | Extract a calendar field | Both | Live | [Balances](../DeploymentTests/Balances.mas). Year, month and day of a date, independent of the member key. |
| Q117 | Shift a date or reach a month end | Both | Live | [Balances](../DeploymentTests/Balances.mas). March 31 shifted back a month gives February 29. Month end can fall outside the supplied days. |
| Q118 | Read a local or UTC clock | Both | Live | [Labels](../Script/Examples/Analysis/Labels.mas), [Session](../Script/Examples/Analysis/Session.mas). One supplied instant gives 31 December or 30 December under different offsets. No implicit machine clock. |

## Converting values

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q119 | Convert values under a type, locale and precision contract | Both | Live | [Labels](../Script/Examples/Analysis/Labels.mas). Whole-year value converted to text with fixed rules. |

## Numeric functions

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q120 | Apply signed arithmetic with a zero and missing policy | Both | Live | [Change](../Script/Examples/Analysis/Change.mas), [Comparison](../Script/Examples/Analysis/Comparison.mas). Differences and ratios. Earnings growth for 2028 is empty when prior earnings are zero. |
| Q121 | Evaluate angle or hyperbolic functions and constants | Both | Live | [Numbers](../DeploymentTests/Numbers.mas). Use radians and pi, derive cosine by a phase shift and construct hyperbolic sine from exponentials. |
| Q122 | Quantize with sign and tie rules | Both | Live | [Labels](../Script/Examples/Analysis/Labels.mas). Round −4.125 to −4.13 after multiplying aggregated price and quantity. Tie policy is fixed. |
| Q123 | Count combinations or compute integer functions | DAX | Live | [Numbers](../DeploymentTests/Numbers.mas). Count unordered choices of k from n for whole numbers with 0 ≤ k ≤ n ≤ 32. |
| Q124 | Evaluate powers, roots and logarithms with domain limits | Both | Live | [Terms](../DeploymentTests/Terms.mas). Fractional powers, roots and logarithms. A negative base with a fractional exponent and the logarithm of zero return missing. |
| Q125 | Express an integer in another radix | MDX | Live | [Numbers](../DeploymentTests/Numbers.mas). Format an unsigned byte in a base from 2 through 16, including after a shift. |

## Text

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q126 | Concatenate with order and separator rules | Both | Live | [Catalogue](../Script/Examples/Analysis/Catalogue.mas), [Labels](../Script/Examples/Analysis/Labels.mas). Catalogue lists Units, Sales in bound feed order. Labels concatenates scalar fragments. Arbitrary ordered string folds remain open. |
| Q127 | Compare, find or score text with matching rules | Both | Live | [Codes](../DeploymentTests/Codes.mas). Compare exact and folded text and locate a literal pattern ignoring case. Punctuation stays literal. |
| Q128 | Format, label or encode a value | Both | Live | [Labels](../Script/Examples/Analysis/Labels.mas). Construct a caption from a name and a rendered age. |
| Q129 | Slice or transform text with explicit units and case rules | Both | Live | [Labels](../Script/Examples/Analysis/Labels.mas). Trim and uppercase a supplied surname. No general text indexing verified. |
| Q130 | Translate characters and numeric codes | Both | Live | [Codes](../DeploymentTests/Codes.mas). Translate between printable ASCII codes and characters. No full Unicode conversion. |

## Selecting and projecting

| ID | Question | Origin | Evidence | Example and scope |
|---|---|---|---|---|
| Q131 | Test row or value membership | DAX | Live | [Labels](../Script/Examples/Analysis/Labels.mas). Country in a permitted set. |
| Q132 | Collapse duplicates under a stated identity | Both | Live | [Unserved](../Script/Examples/Analysis/Unserved.mas), [Visits](../Script/Examples/Analysis/Visits.mas). Ten distinct routes carry a total of 388. Per route gives 38.8 and per request gives 388 / 11. |
| Q133 | Select by predicate | Both | Live | [Buyers](../Script/Examples/Analysis/Buyers.mas). Predicates on order observations before reduction. |
| Q134 | Bind a selection to a target | DAX | Live | [Defending](../Script/Examples/Analysis/Defending.mas). Assign a captured selection within compatible roles. No unrelated-column mapping proven. |
| Q135 | Project or retain coordinates by compatibility, presence or value | MDX | Live | [Unserved](../Script/Examples/Analysis/Unserved.mas), [Buyers](../Script/Examples/Analysis/Buyers.mas). Keep compatible pairs across two facts and project qualifying orders to buyer identities. |
