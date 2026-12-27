# The check for `bool` or `bool?` has two private copies

| | |
|---|---|
| Kind | cleanup |
| Component | RH8306 analyzer; `CognitiveComplexityWalker` |

## Input

- `src/Reihitsu.Analyzer/Rules/Documentation/RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer.cs`: `IsBooleanType`
- `src/Reihitsu.Analyzer/Core/CognitiveComplexityWalker.cs`: `IsBooleanOrNullableBoolean`

## Output today

The copies agree on every type symbol. They differ only for `null`: `IsBooleanType` returns `false`, while `IsBooleanOrNullableBoolean` throws. Checked by reading both files.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | issues #1349, #1710 | #2459 |
