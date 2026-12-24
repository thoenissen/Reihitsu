# The code-fix cost tests of RH5107 and RH8205 hold the same diagnostic provider

| | |
|---|---|
| Kind | cleanup |
| Component | analyzer test project, code-fix cost tests |

## Input

The nested class `FixedDiagnosticProvider`, a `FixAllContext.DiagnosticProvider` that returns the given diagnostics of one document, in:

- `tests/Reihitsu.Analyzer.Test/Formatting/RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixCostTests.cs`
- `tests/Reihitsu.Analyzer.Test/Documentation/RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixCostTests.cs`

## Output today

The copies are textually equal. Checked by reading both classes.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | documentation-tag-casing | #2480 |
