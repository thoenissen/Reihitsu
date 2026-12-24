# The RH8107 and RH8202 code fixes hold the same method that removes an element

| | |
|---|---|
| Kind | cleanup |
| Component | `RH8107VoidReturnValueMustNotBeDocumentedCodeFixProvider` and `RH8202ValueTagMustNotBeUsedCodeFixProvider` |

## Input

`ApplyCodeFixAsync` in both providers under `src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/`: three statements that read the text, ask `DocumentationCommentCodeFixUtilities.GetElementRemovalSpan` for the span, and remove it.

## Output today

The copies agree, checked by reading both. The rule for what is removed has one owner, `GetElementRemovalSpan`; a shared method would save about five lines.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | every-returns-value-reported | #2478 |
