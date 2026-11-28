Role: implementer
Commit: b1390027513abc535471fa11826ccd92f846799e
Verdict: tests pass

Repair round 1: decisions 12 and 13 of `00-lead.md` (audit findings #1 and #2), RH7310-005 as changed in 823be9a, and the tests of 6a743a7. The prompt named only the change to make (the failing RH7310 tests and decision 13); it carried no suspected cause or hoped-for verdict. No test was changed.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7310EmptyRegionsShouldBeRemovedCodeFixProvider.cs` | `WouldLeaveCommentAboveCode`: the line directly below `#endregion` withholds the fix only when it holds more than whitespace and its first non-whitespace character is not `}`; summary updated (FC-031) | RH7310-005 |
| `src/Reihitsu.Analyzer.CodeFixes/Core/ExpressionBodyCodeFixUtilities.cs` | `BracesWouldSplitDirectivePair`: the dead fallback for a missing or absent `;` is removed; the span ends at `semicolonToken.Span.End`. The summary already describes that span | decision 13 (no behavior change) |

## Policy owners
- `rg -n "CloseBraceToken|'\}'" src/Reihitsu.Core/RegionDirectiveBlankLineUtilities.cs src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH73*.cs`: the removal's body-edge decision is `RegionDirectiveBlankLineUtilities` (private `IsFirstTokenOfLine(root, line, CloseBraceToken)` over the nearest kept line); RH7310-005's condition is the RH7310 provider's own check on the source line directly below `#endregion`. They decide different things: the spec states RH7310-005 on that source line (11-spec-author.md, *Internal choices*), so the guard does not predict the removal's result. With the `}` arm, both closing-brace members (direct and behind blank lines) now get the same answer, which closes the inconsistency of finding #1. The text check equals a token check here: a line directly below an active `#endregion` starts outside any literal or comment, so a leading `}` is the closing-brace token whose leading trivia holds the directive.
- Decision 13 touches no policy: `SyntaxTriviaUtilities.SplitsDirectivePair` stays the single owner.

## Production diff size
- `git diff --shortstat origin/main...HEAD -- src`: 7 files changed, 139 insertions(+), 10 deletions(-).
- This round: 2 files changed, 12 insertions(+), 8 deletions(-). No new type or public member.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH7310EmptyRegions"`: Passed, Failed: 0, Passed: 48, Total: 48 (4 failing before, as 12-test-implementer.md states).
- `scripts/test.sh --configuration Debug --project analyzer`: Passed, Failed: 0, Passed: 12569, Total: 12569 (covers RH3202–RH3208 for decision 13).
- `scripts/test.sh --configuration Debug --project architecture`: Passed, Failed: 0, Passed: 247, Total: 247.
- `scripts/format.sh` over both files: formatted 0 of 2.

## Disputed tests or scope
_None._

## Architecture findings
_None._ The auditor's architecture note on finding #1 (the guard as a prediction of `RemoveDirectiveLines`) no longer applies to an output: RH7310-005 now reads the source line by its own definition, and every closing-brace case keeps the fix whether or not the removal takes blank lines.

## Follow-up candidates
_None._
