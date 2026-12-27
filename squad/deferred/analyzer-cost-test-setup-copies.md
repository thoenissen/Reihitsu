# The analyzer cost tests repeat the code that runs one analyzer and compares two sizes

| | |
|---|---|
| Kind | cleanup |
| Component | analyzer test project, cost tests on `LinearCostVerifier` |

## Input

- `tests/Reihitsu.Analyzer.Test/Shared/SpacingAnalysisCostTests.cs`: `AnalyzeAsync` and the body of `AssertAnalysisGrowsLinearlyAsync`
- `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests.cs`: the same two members
- `Parse`, which parses a source on a thread with a large stack, with its `ParserStackSize`: in the cost test above for RH3002, in `Formatting/RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalysisCostTests.cs`, `Formatting/RH5104CommentsMustBeOnTheirOwnLineAnalysisCostTests.cs`, and `Formatting/RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalysisCostTests.cs`

## Output today

The copies agree, except that the first `AnalyzeAsync` takes the analyzer as a parameter. Checked by reading both files.

The thread block of `Parse` is textually equal for RH3002, RH5022, and RH5308 and nearly equal for RH5104. `DeepSourceParser` in `tests/Reihitsu.Formatter.Test/Helpers` now offers the same thread, and `AnalysisCostVerifier` uses it; the four private copies remain.

`SpacingAnalysisCostTests` and the cost tests of RH3002, RH5022, and RH5104 also say that their assertion on the diagnostics catches the AD0001 of an analyzer exception. It does not: `GetAnalyzerSemanticDiagnosticsAsync` never returns AD0001, as a run with an analyzer that always throws showed. They assert exact diagnostics, so only an exception behind the last expected report, or on an input without one, passes unnoticed.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | issue #1078 | #2440 |
| 2026-12-23 | issue #1273 | #2467 |
| 2026-12-27 | formatter-tag-casing | #2513 |
