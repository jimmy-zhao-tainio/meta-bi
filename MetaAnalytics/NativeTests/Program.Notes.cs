using System.Text;

namespace MetaAnalytics.NativeTests;

internal static partial class Program
{
    private static void WriteGuide(string dir, string current, int checkNumber)
    {
        var (reasoning, harness, scope) = Notes(current);
        var guide = new StringBuilder($"# {current}\n\n[Original By source]({current}.mas)\n\n")
            .AppendLine("## Independent calculation").AppendLine().AppendLine(reasoning)
            .AppendLine().AppendLine("## Supplied by the test harness").AppendLine().AppendLine(harness)
            .AppendLine().AppendLine("## What the query establishes").AppendLine().AppendLine(scope)
            .AppendLine().AppendLine("## Repeat from the source root").AppendLine()
            .AppendLine("```powershell")
            .AppendLine($"dotnet run --project MetaAnalytics/NativeTests -- {current} --out rerun-{current}")
            .AppendLine("```").AppendLine()
            .AppendLine("Append `--translate-only` for generation without a connection. Use a fresh output directory for each run.")
            .AppendLine().AppendLine("## Evidence").AppendLine();
        for (int i = 1; i <= checkNumber; i++)
        {
            var n = i.ToString("00");
            guide.AppendLine($"### {n}").AppendLine()
                .AppendLine($"[Input and bindings]({n}/inputs.tsv) · [Request]({n}/request.txt) · [Expected]({n}/expected.tsv) · [Cell layout]({n}/layout.tsv)").AppendLine();
            foreach (var target in new[] {"dax","mdx"})
            {
                guide.Append($"- [{target.ToUpperInvariant()} query]({n}/query.{target})");
                if (File.Exists(Path.Combine(dir,n,target + ".actual.tsv")))
                    guide.Append($" · [Raw cells]({n}/{target}.raw.tsv) · [Result]({n}/{target}.actual.tsv)");
                guide.AppendLine();
            }
            guide.AppendLine();
        }
        File.WriteAllText(Path.Combine(dir,"README.md"),guide.ToString());
    }

    // Reasoning is explanatory only. The numeric oracles live in the fixture
    // methods. Neither is accessible to QueryBinder or to the native writer.
    private static (string Calculation, string Harness, string Scope) Notes(string name) => name switch
    {
        "Leaders" => (
            "Ada scores 7 + 5 = 12. Bo scores 11. Cy scores 12. Return both tied riders and their respective name, team and age in source order.",
            "Binds points to a sum of scores per rider and the three attributes to people. Requests the authored report.",
            "The query tests ties after aggregation. The first column identifies the rider."),
        "Defending" => (
            "In 2024 rider 1 wins 10 to 4, then scores 3 in 2025. In 2025 rider 2 wins 8 to 3, having scored 4 in 2024. The rows are (10,3) and (4,8).",
            "Binds contest and season to the same years. Only season has a direct scores key. Supplies additive points.",
            "The report chooses the winner in the contest coordinate and reads that rider at each displayed season."),
        "Airports" => (
            "A and B are Swedish. Only A to B (31) and B to A (17) have domestic observations. A to C has eight passengers but is international. Keep all nine addresses.",
            "Binds two separate port roles and additive passenger counts. Supplies countries on the port rows.",
            "The report distinguishes an absent value from zero, and filters the measure without removing its coordinate."),
        "Addresses" => (
            "Billing gives NO 60 and SE 40. Both orders ship to SE, so delivery gives NO missing and SE 100. In the second probe the country adjustments add 7 to NO and 2 to SE. Adding to missing still gives missing.",
            "First binds revenue to a sum. Then supplies revenue as baseSales + adjustment, each additive, with misleading address columns on extras.",
            "The relationship change belongs to the specified order table. The other table still uses country."),
        "Buyers" => (
            "Only buyer 2 has one order both late and damaged. Buyers 1 and 2 each have both incident types somewhere. Buyer 3 has neither.",
            "Supplies orders and buyers. Asks for counts and membership of the two authored populations.",
            "Intersecting before projection differs from projecting first. The first buyers column supplies the buyer key."),
        "Shares" => (
            "The current shop has 20. The selection has 20 + 30 = 50. All shops have 100. Shares are 20/50 and 20/100.",
            "Binds revenue as additive, selects shops 1 and 2 and pins shop 1. Requests the five scalar definitions.",
            "The three populations come from explicit coordinates and selections, without an external report client."),
        "Unserved" => (
            "Of six off-diagonal pairs three are served, counting A to B once. A to C, B to A and C to B account for 5 + 7 + 11 = 23. The diagonal request of 40 is excluded.",
            "Binds both roles to airports and demand to requests. Adds three diagnostic counts.",
            "The filter must preserve pairs. Filtering independently on the two endpoint sets would include all requests."),
        "Visits" => (
            "Arrivals 10,20,30 give stop IDs 12,13,11 and stations A,B,A. Three stops, two stations, second B. Only ID 11 repeats a station.",
            "Supplies an unsorted table. Adds the count and an identity test for the revisited population.",
            "Occurrence is relative to the authored order, independent of input row position."),
        "Grain" => (
            "Line values are 10,20,40,50. The 120 total covers three orders (mean 40), two customers (60) and one day (120).",
            "Supplies the three role domains and raw sales. Requests four measures.",
            "The script defines the line calculation. The denominators follow the chosen grain."),
        "Totals" => (
            "Daily stock is 45, then 4 + 8 + 3 = 15, then absent. The selected shops earn 38 on 100, versus the mean of 2/10 and 36/90, which is 0.30.",
            "Defines the input margin as profit / revenue over two additive inputs. Selects shops 1 and 2 and orders the day domain chronologically.",
            "Stock uses the last available aggregate. The query also distinguishes a ratio of sums from a mean of ratios."),
        "Organisation" => (
            "Only 50 and 60 report to 20 directly or indirectly, costing 45 + 30 = 75. Employee 30 is a peer. Employee 20 is not their own peer. Employee 10 manages 20.",
            "Chooses employee 20 and additive pay. Also changes the parent of 10 to 60 and 99 in separate rejection tests. These invalid inputs are checked before execution in Program.Context.cs.",
            "The binder validates parent links and bounds the search by tree height. Native Boolean comparisons compute the relatives. Only the valid tree is submitted."),
        "Comparable" => (
            "Through day 8 the current quarter has week 1 weekdays 1 and 3, or 10 + 15 = 25. Prior equivalents give 8 + 12 = 20. The intervening 100 is excluded. Growth is 5/20.",
            "Supplies the fiscal day table, period keys and weekday labels, additive revenue and the anchor. No eligible dates are preselected.",
            "The binder enumerates period keys. The query compares offsets and both match fields."),
        "Observations" => (
            "On 10 January, sample 2 has yet to be reported and 4 lacks approval. Sample 3 is newer than 1. It gives 21 and 1009, aged three days.",
            "Supplies the cutoff date. The two dates of each sample are separate inputs.",
            "The values must stay together when the latest eligible observation is chosen."),
        "Race" => (
            "Bib order is 5,10,12,21,11. Rider 3 is fourth, behind a 12 by 3. The clipped window contains 12,12,15,17, averaging 14. The two equal times must place bib 10 before 12.",
            "Pins race 1 and rider 3. Binds time by sum and bib by property. Adds rank, podium and bib probes.",
            "The tie-break is checked directly. The race 2 outlier cannot change the order."),
        "Missing" => (
            "No rows gives sales zero, reported missing and completeness true. A 4 and a missing amount give missing, 4 and false. Opposite amounts give two genuine zeroes and true.",
            "Supplies three different row sets to the same definitions.",
            "The output distinguishes empty input, an incomplete total and arithmetic zero."),
        "Labels" => (
            "A 29 February 2008 birthday turns 18 on 1 March 2026 under the chosen anniversary rule. SE is permitted. Rounding 3 times 4.125 gives 12.38. The two interior spaces survive.",
            "Supplies both clock dates, active customer and country, permitted keys, suspension flag, price and quantity.",
            "Gregorian day arithmetic, rounding, eligibility and text run in the target. Dates enter as day numbers."),
        "Performance" => (
            "Revenue is 20 per shop. Costs 2,4,6,8,10,10 give margins .9,.8,.7,.6,.5,.5. The first five survive a stable cut. Sorting this subset by descending cost should return shops 5,4,3,2,1.",
            "Binds cost by sum. Probe 01 uses the untouched report. Probe 02 explicitly appends the extra report in request.txt to test composition.",
            "The additional ordering must preserve membership. The sixth shop ties but is outside the cut."),
        "Comparison" => (
            "First-year previous values and changes are missing. Sales rise from 100 to 150, up 50 or 50%. Profit rises from 20 to 45, up 25 or 125%.",
            "Binds sales columns by sum. The second fixture supplies 2019, 2025, 2020 in that order and selects only 2025.",
            "The previous member is the next lower domain key. From 2025 the two steps reach 2020 (80 sales, 10 profit) and 2019 (90 sales, 4 profit). The 2025 changes are -20 and +5."),
        "Change" => (
            "Margins are .2 and .3 so the change is .1. Incremental margin is the additional 25 of profit divided by the additional 50 of sales, or .5.",
            "Binds the two additive inputs and pins 2025 in the ordered year domain.",
            "The same abstraction applies before or after division. The binder resolves the predecessor."),
        "Concentration" => (
            "Originally all six tie and every leader share adds to one. In year 2 market A admits 15/16 and B admits one. The two-market change is -1/32. Selecting only A gives -1/16.",
            "Constructs all 24 sales rows, changes one input from 3 to 1, binds additive revenue, pins year 2 and restricts only the second probe to market A.",
            "The binder chooses the predecessor. The native expressions perform tied ranking, share calculations and aggregation within each market."),
        "Regional" => (
            "Omit 2019. North shows B then A. Hidden shop X contributes 10 sales and -1 profit, so North totals 80 and 8. South has 20 and 8. Grand totals are 100 and 16 with margin .16.",
            "Supplies axes, additive revenue and profit, and the margin formula profit / revenue.",
            "Checks a coordinate restriction, ordering within region, detail suppression, subtotals and a grand total. One column survives. Totals have missing child keys."),
        "Uncertainty" => (
            "Median of 2,2,8,8 is 5 and percentile 95 is 8. One known observation gives no sample deviation or interval. For 2,4,6 the mean and median are 4, inclusive p95 is 5.8 and sample deviation is 2. Use 4 ± 1.959963984540054 times 2/sqrt(3). Above 6 the standard normal tail at 1 is .158655253931457.",
            "Maps delivery time to a shipment property and supplies a threshold where needed. Expected bounds use an independent normal quantile constant.",
            "These are normal intervals and a normal tail approximation. This does not test the calibration of the statistical assumptions."),
        "Regression" => (
            "The three complete pairs have means 2 and 16/3. Centred sums xx,xy,yy are 2,4,26/3. Thus slope 2, intercept 4/3, R² 12/13, prediction at 25 of 50 + 4/3 and residual at 2 of 2/3. Swapping the axes gives slope 6/13.",
            "Maps day properties, pins day 2 and asks an extra reverse-regression question.",
            "A single predictor with an intercept is fit on complete pairs. Swapping the labels must change the fit."),
        "Sampling" => (
            "Each stratum has 251 customers, so each receives 250 places. Following priority 250 through the seed-42 swaps puts it at one-based slots 89 and 81 of the odd and even groups. These identify 177 and 162. ID 178 remains. Visitors a,b,a,c have reach 3.",
            "Creates 502 IDs with parity as region, provides four visits and aliases visitor to visits.person. Requests the size and three membership probes.",
            "The compiler allocates quotas and generates shuffled priorities with seeded .NET Random. Native comparisons select members. Reach uses an exact finite distinct count. Only the stated membership probes are checked."),
        "CashFlows" => (
            "Use actual days over 365. A receipt of 90 after 182 days gives .9^(365/182) - 1, rejected by the positive filter. For x = 1 + rate, x² - 2.3x + 1.32 factors into (x-1.1)(x-1.2). Both yields exist, so one is missing. The next pair of tests has factors (x-1.1)(x+1.2) and (x-1.1)². Each has one admissible distinct root. The final receipts discount to 40 and 60 at 10%. Value at 6% is -100 + 44/1.06 + 72.6/1.06².",
            "Supplies dates and amounts. Asks extra questions about root count, extreme values and uniqueness. Expected negative yield uses the closed form.",
            "Native expressions handle the two-interval quadratic and a single outlay with later positive receipts by bounded iteration. This is not a general equation solver. Other schedules may yield no candidate."),
        "Catalogue" => (
            "EUR measures are 1,3,4. The report uses 3, which depends directly on 1 and 2. Only 4 is unused.",
            "Supplies catalogue text, explicit dependency edges, report roots, currency and a display-label binding. Requests both reports.",
            "Native expressions compute reachability over those edges. Direct dependencies are displayed as joined names. No metadata discovery is exercised."),
        "Session" => (
            "23:15 UTC plus 60 minutes lands on 31 December 2026. Currency SEK and language sv-SE are echoed. At day 12 multiply E and W by 11, producing 77 and 44. N is outside the user set.",
            "Supplies identity attributes, timestamp, fixed offset, allowed regions, additive revenue, rates and the day. The expected date is encoded as its Gregorian day number.",
            "The binder parses the instant and validates unique rate keys. The query performs the date shift, lookup, multiplication and membership check. No identity provider or time zone database is involved."),
        "Revisions" => (
            "Actual is 102 + 48 = 150. Version v1 is 120, v2 is 135 and draft 999 is ignored. Variance is 30 and revision is 15. Scaling 150 by 1.25 gives 187.5.",
            "Maps qualified inputs to separate additive tables, binds approved and latest to explicit version keys and aliases revenue to Finance.revenue. Supplies the exchange rate.",
            "Checks qualified bindings and snapshot selection within the supplied data. There is no live cross-catalog lookup. Expansion probes original inside a scenario."),
        "Invoice" => (
            "Invoice 70 contributes 8 + 18 in N and invoice 71 contributes 36 in S. The N/A detail has two occurrences even though the invoice number repeats.",
            "Chooses the N/A coordinate only for the second request. Each detail amount is a supplied input.",
            "The detail query returns both items. This tests the modeled detail projection, without a server DRILLTHROUGH command."),
        "Expansion" => (
            "At fixed unit cost 5, E moves from (20-5)×10 = 150 to (21-5)×11.2 = 179.2. W moves from 250 to (10.5-5)×56 = 308. E proposes price 21 and volume 11.2. Original E profit remains 150 even inside expansion.",
            "Binds profit through (price - 5) * volume over additive price and volume at a single budget row per coordinate. Pins E and checks destination and field names in C#.",
            "Tests the report, addressed proposal values and original versus changed results. Publication returns a proposed row. Nothing is written to a planning system."),
        _ => throw new ArgumentException(name)
    };
}
