Role: implementer
Commit: 2225ac9
Verdict: tests pass

My prompt named the issue, the slug, the lane, and the handovers to read; it carried no intended fix or suspected cause.

Seen failing first: the 14 failures `04-test-implementer.md` lists were taken as observed at 25bd1eb; the fix was written against them and all 141 RH5419 tests pass at 2225ac9.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedCodeFixProvider.cs` | Deleted `JoinParameterList` (the fix's own join of the `[`…`]` gaps via `LineBreakTriviaUtilities.JoinGaps`) and `HoldsCommentDirectiveOrDisabledTextInWrappedParameterList` (the separate comment/directive/disabled-text guard) and its condition in `RegisterCodeFixesCoreAsync`. `FormatsOnOneLineKeepingBlankLines` now measures `ReihitsuFormatter.FormatNode` of the indexer as written (no pre-join, no `root` parameter); `ApplyCodeFixAsync` calls `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync` on the indexer as written. Removed four now unused `using`s. XML summaries of `ApplyCodeFixAsync` and `FormatsOnOneLineKeepingBlankLines` and the inline comment in `RegisterCodeFixesCoreAsync` rewritten to the new code (FC-031). | RH5419-003, RH5419-004 |

## Policy owners
- `rg -n "FMT-BREAK-058" src --glob '*.cs'`: the indexer parameter-list join's one owner is `LineBreakListRewriter` (formatter); the fix's summary now only points at it.
- `rg -ln "BracketedParameterListSyntax" src --glob '*.cs'`: `ArgumentAlignmentContributor`, `LineBreakListRewriter`, `RH5035CommentsMustNotBePlacedInsideParameterListAnalyzer` — no other join of an indexer parameter list remains (the fix's was the second owner, now gone).
- One-line measure: `AttributeListCodeFixUtilities.StandsOnOneLineKeepingBlankLines` (reused, unchanged).

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 20 insertions(+), 110 deletions(-). No new type, no new public member.

## Deleted special cases
_N/A._ (no shape declared unsupported). The deleted guard `HoldsCommentDirectiveOrDisabledTextInWrappedParameterList` is the one the change doc's *A block comment inside the list withholds the fix only where the formatter keeps a line break* retires.

## Tests run
- `scripts/build.sh --configuration Debug` — Build succeeded.
- `scripts/format.sh <provider file>` — Formatted 0 of 1 file(s).
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLined"` — Passed! Failed: 0, Passed: 141, Total: 141.
- `scripts/test.sh --configuration Debug --project analyzer` — Passed! Failed: 0, Passed: 14600, Total: 14600.
- `scripts/test.sh --configuration Debug --project architecture` — Passed! Failed: 0, Passed: 282, Total: 282.

## Disputed tests or scope
_None._

## Architecture findings
_None._ (the two-owner finding of the skeptic is resolved by this change: the fix keeps no join of its own.)

## Follow-up candidates
_None._
