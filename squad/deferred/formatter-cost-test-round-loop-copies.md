# The cost-ratio round loop is stated twice in the formatter's long-expression cost tests

| | |
|---|---|
| Kind | cleanup |
| Component | `tests/Reihitsu.Formatter.Test` cost tests |

## Input

`tests/Reihitsu.Formatter.Test/Regression/FullPipeline/LongExpressionCostTests.cs`: `AssertGrowthWithinBounds` and `AssertCostWithinControlBounds` each hold a round loop of the same shape — alternating base and large samples, keeping the cheapest, an early stop on the smaller of the processor and wall-clock ratios, and the bound assertion. The analyzer tests share one such loop in `tests/Reihitsu.Analyzer.Test/Base/LinearCostVerifier.cs`; the formatter test project has no shared copy.

## Output today

Both loops agree on the measuring policy (growth factor 8, `MaximumRounds` 9); checked by reading the file on the branch that introduced the analyzer helper. No test compares them.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-21 | cost-harness-once | #2394 |
