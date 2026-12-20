# `PrecedingTokenFacts` and `TriviaFact` only wrap a token that is in the tree

| | |
|---|---|
| Kind | cleanup |
| Component | formatter `Data/PrecedingTokenFacts`, `Data/TriviaFact`; the code-owners row of `sdd/specs/formatter/pipeline.md` |

## Input

- `src/Reihitsu.Formatter/Data/PrecedingTokenFacts.cs` and `src/Reihitsu.Formatter/Data/TriviaFact.cs`. The fallback to a fact passed in by the context entry point is gone, so both types only wrap the preceding token; `TriviaFact` is used only by `PrecedingTokenFacts`.
- Callers: `BlankLineEditor`, `BlankLineTriviaBoundaryRewriter`, `BlankLineTokenCleanupRewriter`, `BlankLineRegionDirectiveRewriter`, `BlankLineCollapser`, `BraceBlankLinePolicy`, `BlockStartUtilities`, `CommentIndentationContributor`, `DocumentationCommentFormattingPhase`.
- `sdd/specs/formatter/pipeline.md`: the spec's code-owners row names `TriviaFact`.

## Output today

No output depends on the indirection: there is no second source of facts, so the callers read the same token either way. Checked by reading on `main` at `e2e198d0`; both types still exist.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-11-15 | issue #1776 | #1760 |
