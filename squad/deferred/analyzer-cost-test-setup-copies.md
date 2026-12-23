# The analyzer cost tests repeat the code that runs one analyzer and compares two sizes

| | |
|---|---|
| Kind | cleanup |
| Component | analyzer test project, cost tests on `LinearCostVerifier` |

## Input

- `tests/Reihitsu.Analyzer.Test/Shared/SpacingAnalysisCostTests.cs`: `AnalyzeAsync` and the body of `AssertAnalysisGrowsLinearlyAsync`
- `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests.cs`: the same two members

## Output today

The copies agree, except that the first `AnalyzeAsync` takes the analyzer as a parameter. Checked by reading both files.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | issue #1078 | #2440 |
