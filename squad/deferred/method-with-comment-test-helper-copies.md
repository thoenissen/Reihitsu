# Three analyzer test classes hold private copies of `CreateMethodWithComment` and `VerifyFixesKeepMarkedElements`

| | |
|---|---|
| Kind | cleanup |
| Component | analyzer test project, documentation tests |

## Input

The private methods `CreateMethodWithComment`, which wraps a documentation comment in a class with one method, and `VerifyFixesKeepMarkedElements`, which verifies the single fixes and Fix All of a comment whose marked elements get no fix, in `tests/Reihitsu.Analyzer.Test/Documentation/`:

- `RH8107VoidReturnValueMustNotBeDocumentedAnalyzerTests.cs`
- `RH8202ValueTagMustNotBeUsedAnalyzerTests.cs`
- `RH8204DoNotUsePlaceholderElementsAnalyzerTests.cs`

## Output today

The three copies of `VerifyFixesKeepMarkedElements` are textually equal, checked by comparing their text.

The copies of `CreateMethodWithComment` in the tests of RH8107 and RH8202 are textually equal: they indent every line of the comment, accept an empty comment, and write a public class and method. The one of RH8204 indents the first line only and writes them without `public`. Checked by reading the three methods.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-28 | rh8204-keep-documentation | #2527 |
| 2026-12-28 | unclosed-empty-doc-tag | #2530 |
