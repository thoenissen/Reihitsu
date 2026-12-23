Role: implementer
Commit: 5fb66d0
Verdict: tests pass

The starting state matched `05-test-implementer.md`: 64 of 174 RH3201 tests failed.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Core/CommentBlockLines.cs` (new) | Classifies every line of the tree in one pass over its tokens and trivia and decides whether an empty comment is part of a paragraph break. Holds the emptiness check, moved from the analyzer | RH3201-001, RH3201-002, RH3201-003 |
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3201CommentsMustContainTextAnalyzer.cs` | Reports every empty comment that is no paragraph break; the text-based line check is gone. The lines are classified only when the file holds an empty comment | RH3201-001, RH3201-002 |
| `src/Reihitsu.Analyzer/Core/CommentPositionUtilities.cs` | New `GetDocumentingCommentsStart(token)`, which returns where a declaration's documentation starts; `IsDocumentingComment` uses it. Intended to give the same answers as before; a caller that checks every comment of a token now needs one scan instead of one per comment | SHARED-COMMENT-001 |
| `sdd/specs/analyzer/RH3201.md`, `sdd/specs/README.md` | `CommentBlockLines` added to the code owners of RH3201 | — |

The code fix is unchanged.

## Policy owners
- Which comments document a declaration: `rg "IsDocumentingComment|GetDocumentingCommentsStart" src` — one owner, `CommentPositionUtilities`; used by `CommentBlockLines`, RH5034, and, through `IsOrdinaryComment`, by `CommentPositionAnalyzerBase` and RH5048.
- Which comment is empty: `rg "IsEmptyComment" src` — one owner, `CommentBlockLines`.
- What ends a line: `SyntaxTriviaUtilities.EndsLine`, reused.

## Production diff size
 3 files changed, 325 insertions(+), 119 deletions(-)

One new type, `CommentBlockLines`. It is code that only an analyzer's analysis runs.

## Deleted special cases
_N/A._

## Tests run
- `scripts/format.sh --max-line-length 2147483647` over the three source files: 0 of 3 changed.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH3201|FullyQualifiedName~CommentPositionUtilities|FullyQualifiedName~RH503|FullyQualifiedName~RH504|FullyQualifiedName~RH7501"`: 835 passed, 0 failed. This includes the rules that use the changed helper.
- `scripts/test.sh --configuration Debug --project cost --filter "FullyQualifiedName~RH3201"`: 2 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture` (filter `FullyQualifiedName~Reihitsu`): 367 passed, 0 failed.

The parts of the tests that had never run (fix results, later variants, cost ratios) ran now and pass.

## Disputed tests or scope
No test is disputed. Scope, for the lead:
- One production path more than the analyzer: the shared helper `CommentPositionUtilities`, which has other consumers. Without it, the check would scan the comments in front of a declaration once per documentation comment, which is quadratic for many `///` lines (FC-046).
- Two spec header rows name the new type.
- Not verified: comments in front of tokens the parser skipped (code that does not parse). The analyzer visited them before, and the new class classifies them too, but `scripts/apply-fix.sh` refuses such fixtures and no test covers them.

## Architecture findings
_None._

## Follow-up candidates
_None._
