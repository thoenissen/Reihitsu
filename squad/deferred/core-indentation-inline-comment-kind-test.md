# `SyntaxIndentationUtilities` lists the four comment kinds inline instead of calling `SyntaxTriviaUtilities.IsCommentTrivia`

| | |
|---|---|
| Kind | cleanup |
| Component | Reihitsu.Core: `SyntaxIndentationUtilities`, `SyntaxTriviaUtilities.IsCommentTrivia` |

## Input

- `src/Reihitsu.Core/SyntaxIndentationUtilities.cs`, lines 310 to 313: the column-0 comment test lists `SingleLineCommentTrivia`, `MultiLineCommentTrivia`, `SingleLineDocumentationCommentTrivia`, and `MultiLineDocumentationCommentTrivia` inline.
- `src/Reihitsu.Core/SyntaxTriviaUtilities.cs`: `IsCommentTrivia` (line 93), which tests the two plain comment kinds and calls `IsDocumentationCommentTrivia` (line 82) for the two documentation kinds.

## Output today

The copies agree: both accept exactly the same four trivia kinds. Checked by reading both on `main` at `e2e198d0`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-10 | issue #2202 | #2200 |
