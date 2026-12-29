# MetaAnalytics.Script

Internal guides · [Script revision 4c4cb21](https://github.com/jimmy-zhao-tainio/meta-bi/commit/4c4cb21e6ba9d9d417f9e16349d38d9a9cf00ac1)

Write analytical definitions, save them in a MetaAnalytics workspace and translate them into Tabular and Multidimensional models.

- [A rate, a period and a closing value](tutorial.md) — Build a rate, extend the saved model with two different closing values and inspect both generated targets.
- [Writing scripts](usage.md) — Choose a workspace, declare typed inputs, write measures and extend a model safely.
- [Calendars, populations and orders](scope.md) — Choose which keys contribute, how often they count and where a measure is read.
- [One definition in DAX and MDX](comparison.md) — Compare the generated expressions for a rate, a total across eligible pairs and a sum over visits.
- [Design decisions and portability](decisions.md) — Understand which choices belong to the author, which the model preserves and where target behaviour can diverge.

## Working references

- [Analytical intent ledger](../MeasureSupport/Internal/AnalyticalIntent.md) — Track which questions the script can express and which remain open.
- [Script examples](../Script/Examples/) — Inspect complete modules for calendars, populations, orders and other calculations.
- [Target evidence](../MeasureSupport/README.md) — Check the scope of the DAX and MDX comparisons.

The [official product reference](https://metametabi.com/docs.html) is maintained separately.
