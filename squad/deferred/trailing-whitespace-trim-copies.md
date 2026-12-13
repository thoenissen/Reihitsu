# Removing trailing whitespace from a trivia list is implemented five times

| | |
|---|---|
| Kind | cleanup |
| Component | `TriviaListUtilities.RemoveTrailingWhitespace` and its copies in `Reihitsu.Formatter`, `Reihitsu.Core`, and `Reihitsu.Analyzer.CodeFixes` |

## Input

- `src/Reihitsu.Formatter/Pipeline/Core/Utilities/TriviaListUtilities.cs`: `RemoveTrailingWhitespace`, the formatter's owner.
- `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/LineBreakTriviaUtilities.cs`: `RemoveTrailingWhitespace`, a forwarder to the owner, called by the line-break rewriters.
- `src/Reihitsu.Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs`: private `TrimTrailingWhitespace`.
- `src/Reihitsu.Core/DeclarationModifierUtilities.cs`: private `TrimTrailingWhitespace`.
- `src/Reihitsu.Core/GetOnlyMemberExpressionBodyRewriteUtilities.cs`: the trailing loop of `RemoveLineBreaks`.

The formatter's owner is not reachable from `Reihitsu.Core` or the code fixes, so one owner would live in `Reihitsu.Core`.

## Output today

The copies agree: each removes trailing trivia of kind `WhitespaceTrivia` from the end of the list and nothing else, checked by reading all five on `main` at `e2e198d0`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-11-05 | issue #1583 | #1581 |
| 2026-11-19 | get-only properties and indexers that should use an expression body (RH3209, RH3210) | #1868 |
