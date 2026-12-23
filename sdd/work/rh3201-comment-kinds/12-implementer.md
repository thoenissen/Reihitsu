Role: implementer
Commit: 62321ea
Verdict: tests pass

Repair round 1, findings 1 and 2 of `09-auditor.md`. The failing state of `11-test-implementer.md` was not run again before the change.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Core/CommentBlockLines.cs` | Finding 1: the lines an empty multi-line comment spans are joined, in one pass in document order. The empty comments behind the last such comment are a paragraph break when the joined lines hold nothing but empty comments and the lines above and below them are comment lines of the block | RH3201-001, RH3201-002, SHARED-FIX-002 |
| `src/Reihitsu.Analyzer/Core/CommentPositionUtilities.cs` | Finding 2: `GetDocumentingCommentsStart` checks that the token starts a declaration before it scans the comments. `GetDeclarationStartingWith` compares start positions instead of looking up the first token of every parent | SHARED-COMMENT-001, FC-046 |

The code fix is unchanged.

## Policy owners
- Which comments document a declaration: `rg "GetDeclarationStartingWith|GetDocumentingCommentsStart|IsDocumentingComment" src` — one owner, `CommentPositionUtilities`; used by `CommentBlockLines`, RH5034, and, through `IsOrdinaryComment`, the rules on `CommentPositionAnalyzerBase` and RH5048.
- Which empty comment is a paragraph break: one owner, `CommentBlockLines`.

## Production diff size
Run: 3 files changed, 371 insertions(+), 119 deletions(-). This round: 2 files changed, 66 insertions(+), 20 deletions(-). No new type in this round.

## Deleted special cases
_N/A._

## Tests run
- `scripts/format.sh --max-line-length 2147483647` over both files: 0 of 2 changed.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH3201|FullyQualifiedName~CommentPosition|FullyQualifiedName~RH503|FullyQualifiedName~RH504|FullyQualifiedName~RH7501"`: 876 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project cost --filter "FullyQualifiedName~RH3201|FullyQualifiedName~CommentPositionAnalyzerBase"`, alone: 8 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture`: 367 passed, 0 failed.

## Disputed tests or scope
No test is disputed. For the auditor, by reading, not by a test:
- The start-position check can differ from the former lookup in one case: code that does not parse, where a missing token that carries skipped text starts the declaration and the documentation comment stands behind it. The comment then no longer counts as documenting the declaration. The compiler also reads the documentation from the declaration's very first token.
- Many `///` lines without a separator in front of a member, with documentation comments not parsed, stay quadratic in the rules that ask per comment, as on `main` (`09-auditor.md`, members that hold).

## Architecture findings
_None._

## Follow-up candidates
_None._
