Role: implementer
Commit: 5c90b2d
Verdict: tests pass

No prompt text carried an intended fix.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Cleanup/CleanupPhase.cs` | New private `RemoveLineBreakInsideLastTrivia`, applied last to the leading trivia of the end-of-file token. A directive loses the line break behind its end-of-directive token; a `///` comment is parsed again from its text without the final line break. Summary of `CleanLeadingTrivia` follows | FMT-CLEAN-005, FMT-CLEAN-006, FMT-CLEAN-007 (FMT-STRUCT-031 follows from them) |
| `sdd/formatter-architecture.md` | The `CleanupPhase` row names the new method | documentation of the owner |

RH5603's analyzer and code fix are unchanged.

## Policy owners
- Line break at the end of the file: `rg -n "RemoveTrailingEndOfLineTrivia" src/Reihitsu.Formatter --type cs` finds `CleanupPhase` as the only owner of the file end. `LineBreakTriviaUtilities.RemoveTrailingEndOfLineTrivia` has the same name and other behavior: it drops every line break of a list, for the line-break phase.
- Whether a trivia holds its own line break: `rg -n "EndsWithLineBreak\(" src/Reihitsu.Core src/Reihitsu.Formatter --type cs` finds one owner, `SyntaxTriviaUtilities.EndsWithLineBreak`; reused.
- Reading a `///` comment back from its text: `rg -n "ParseLeadingTrivia\(" src/Reihitsu.Formatter`; `DocumentationCommentFormattingPhase` rebuilds its comments with the same call.

## Production diff size
` 1 file changed, 42 insertions(+), 2 deletions(-)`; no new type, no new non-private member.

## Deleted special cases
_N/A._

## Tests run
Debug, with `scripts/test.sh --configuration Debug`:

- `--project formatter`, the filter of `05-test-implementer.md`, before the change: 100 failed, 353 passed, as handed over.
- `--project formatter`, the same filter plus `TrailingPragmaAtEndOfFileTests`, after the change: 0 failed, 453 passed.
- `--project analyzer --filter "FullyQualifiedName~RH5603|FullyQualifiedName~VerifySpecificationExampleOfDirectivesBetweenClosingBraceAndSemicolonIsFixed"`: 0 failed, 48 passed. Not run before the change; the 7 red cases are the test implementer's count.
- `--project architecture`: 0 failed, 367 passed.

The whole formatter and analyzer projects were not run (validator), nor `scripts/format.sh` and the Release build (cleaner).

## Disputed tests or scope
_None._

## Internal choices
- The `///` comment is parsed again instead of edited token by token. Which token holds the line break depends on where the XML ends, and the node structure can change without it, while FMT-PIPE-021 asks for the parser's tree. Alternative: one case per place that holds the line break.

## Architecture findings
_None._

## Follow-up candidates
_None._
