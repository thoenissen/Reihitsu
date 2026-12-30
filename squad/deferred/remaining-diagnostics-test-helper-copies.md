# Three private copies of the test helper that verifies a fix result with remaining diagnostics

| | |
|---|---|
| Kind | cleanup |
| Component | `Reihitsu.Analyzer.Test`, code-fix tests of RH5405, RH5406, and RH5407 |

## Input

`RH5405BracesMustNotBeOmittedConditionalDirectiveTests`, `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests`, and `RH5407UseBracesConsistentlyConditionalDirectiveTests` in `tests/Reihitsu.Analyzer.Test/Formatting/` each hold a private method `VerifyRemainingDiagnostics`, which allows diagnostic markup in the fixed state and in the batch-fixed state. A shared place would be `AnalyzerTestsBase<TAnalyzer, TCodeFix>`.

## Output today

The three copies agree. Checked by reading the method bodies. No defect today.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-30 | fix-braces-other-builds | #2557 |
