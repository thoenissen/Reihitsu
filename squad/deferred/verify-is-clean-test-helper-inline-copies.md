# Two tests build inline the check that another analyzer reports nothing

| | |
|---|---|
| Kind | cleanup |
| Component | analyzer test project, `VerifyIsCleanAsync<TOther>` of `AnalyzerTestsBase<TAnalyzer>` |

## Input

- `tests/Reihitsu.Analyzer.Test/Base/AnalyzerTestsBase{TAnalyzer}.cs`: `VerifyIsCleanAsync<TOther>`, the shared helper
- `tests/Reihitsu.Analyzer.Test/Formatting/RH5115IndexAccessMustStayOnExpressionLineAnalyzerTests.cs`: `JoinInsideACollectionExpressionLeavesNothingForRH5305`
- `tests/Reihitsu.Analyzer.Test/Shared/CodeFixInteractionTests.cs`

## Output today

The inline code builds the same kind of check as the helper, found by reading the files. The RH5115 class derives from `BatchCodeFixTestsBase`, so it can probably call the helper. `CodeFixInteractionTests` has no base class and cannot call a protected method: the cleanup has to change the class or the helper's accessibility.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-01 | issues #1827, #1739 | #2579 |
