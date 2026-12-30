Role: test implementer
Commit: 7495118f710367b5c20d25db83e2be7c6fb19781
Verdict: tests written

Repair of the one disputed test of `06-implementer.md`, in `PhaseLineBreakOwnershipTests`; no production code touched.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CommentBehindIfConditionInLoopBodyIsKeptInOneRun` (its input constant `CommentBehindIfInLoopBody` is now the spec example, with the loop's braces) | FMT-PIPE-026 | `AssertRuleResult(input)` | green |
| `PhasesAfterLineBreakPhaseKeepWhetherCommentsStartTheirLine` (new row `CommentBehindIfInUnbracedLoopBody`: the former input, so the phases are still observed while the braces are inserted) | FMT-PIPE-026 | `ObservePhases` | green |

The red state is the failure `06-implementer.md` reports; it was not run again. The new row was not seen red: it keeps an input the test already had.

## Scenarios (bug fix)
_N/A._

## Not covered, and why
- The output of the unbraced input: pinned by `BlockStatementHeadCommentTests.LineCommentBehindIfConditionInLoopBodyStays`.

## Commands
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~PhaseLineBreakOwnershipTests"`: 26 passed.
- `scripts/test.sh --project architecture`: 368 passed.

## Follow-up candidates
_None._
