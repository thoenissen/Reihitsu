# Per-line trivia lookups call `SyntaxNode.FindTrivia` instead of `SyntaxTriviaUtilities.FindTrivia`

| | |
|---|---|
| Kind | cleanup |
| Component | `SyntaxTriviaUtilities.FindTrivia` (Reihitsu.Core) and its bypassing callers |

## Input

The owner: `SyntaxTriviaUtilities.FindTrivia(root, position)` (`src/Reihitsu.Core/SyntaxTriviaUtilities.cs`, line 257), which finds the trivia through `FindToken` and is already used by `KeepsItsColumn`, `StartsInsideContent`, and `MovesWithWrappedCode`.

The callers that look up trivia once per line with `SyntaxNode.FindTrivia`, which scans the children of every node on its path:

- `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/RawStringLineShifts.cs`, line 522
- `src/Reihitsu.Formatter/Pipeline/Indentation/Contributors/ContinuationLineContributor.cs`, line 195
- `src/Reihitsu.Core/UsingDirectiveOrderingUtilities.cs`, line 283
- `src/Reihitsu.Core/SyntaxTriviaUtilities.cs`, `IsInsideCommentOrDisabledText`, line 286
- `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider.cs`, line 115

## Output today

The owner returns the same trivia as `SyntaxNode.FindTrivia` without looking inside structured trivia, and falls back to it outside the root's span, so the callers would keep their results. The difference is cost: the issue's probe measured 1.4 ms against 56 ms for 150 against 1200 statement groups in one block. Checked by reading the owner and the five call sites on `main` at `e2e198d0`; the cost was not re-measured.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-11 | issue #2244 | #2223 |
| 2026-12-23 | rh5104-comment-kinds | #2441 |
