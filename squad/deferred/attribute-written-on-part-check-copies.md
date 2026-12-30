# The RH2010 analyzer repeats the check whether an attribute is written on a part of a declaration

| | |
|---|---|
| Kind | cleanup |
| Component | Reihitsu.Analyzer: `RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzer`, `PartialTypeDocumentation` |

## Input

- `src/Reihitsu.Analyzer/Rules/Design/RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzer.cs`: `IsWrittenOn`, for an attribute of a method and the declaration of one part.
- `src/Reihitsu.Analyzer/Core/PartialTypeDocumentation.cs`: the private `IsWrittenOnPart`, for the `[GeneratedCode]` attribute of a type and the reference to one part.

## Output today

The copies agree: both compare the syntax tree and test whether the part's span contains the attribute's span, and both answer `false` for a missing reference. Checked by reading both.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-30 | test-data-row-limit | #2555 |
