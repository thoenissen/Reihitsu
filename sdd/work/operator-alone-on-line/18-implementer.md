Role: implementer
Commit: 4f8c62e
Verdict: tests pass

Repair round 3: finding 1 of handover 16 (FC-046, RH5308). That handover carries a suggested change; the repair was derived from the code and the failing test. It coincides with one of the two forms suggested there.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer.cs` | `GetMisalignment` reads the line of the branch's `SpanStart` instead of the line span of the whole branch, so it no longer looks for the branch's end on every level; an inline comment states why | RH5308-008, unchanged; FC-046 |

No result changes: `SpanStart` is the start of the span read before, also for a branch that is missing in incomplete code. The branch's first token was not used, because `GetFirstToken()` returns no token for such a branch, which could change the report there; this follows from the API, no test was run for it. The method's summary still describes the code.

## Policy owners
`rg -n "GetLineStartColumn|GetLineSpan\(" src -g '*.cs'`: no shared helper returns a node's start line. The zero-length span is the form `CommentPositionUtilities.GetStartPosition` uses for a comment.

## Production diff size
Run: 2 files changed, 31 insertions(+), 26 deletions(-); no new type. This round: 1 file changed, 5 insertions(+), 1 deletion(-).

## Deleted special cases
_N/A._

## Tests run
- Before the change, `scripts/test.sh --project cost --filter "FullyQualifiedName~RH5308"`: 1 failed (`ConditionalsNestedInTheFalseBranchAreCheckedInLinearTime`, ratio 59.1 against the bound of 20), 2 passed, as handover 17 says.
- After the change, the same command, twice: 3 passed, 0 failed. In the run with detailed output, the accepted ratios of the three tests under LF and CRLF were 1.9 to 9.5.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5302|FullyQualifiedName~RH5308"`: 307 passed, 0 failed.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed.
- `scripts/format.sh` ran over the file before the tests and changed nothing. All runs were Release builds, with 0 warnings.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
