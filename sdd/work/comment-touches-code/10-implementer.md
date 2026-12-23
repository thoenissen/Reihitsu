Role: implementer
Commit: 322a5e1
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Documentation/RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.cs` | Calls `DocumentingCommentUtilities.GetDocumentingCommentsStart` in `Reihitsu.Core`, where the run moved it; the unused `using Reihitsu.Analyzer.Core;` is removed. Behavior and predicate are unchanged. | SHARED-COMMENT-001 |

No other caller is left on the old owner: `rg GetDocumentingCommentsStart src tests` finds only calls through `DocumentingCommentUtilities`, and the whole solution builds in Debug with 0 warnings and 0 errors.

## Policy owners
`rg "GetDocumentingCommentsStart" src`: one owner, `DocumentingCommentUtilities` in `Reihitsu.Core`. Callers: RH8309, `CommentBlockLines`, `CommentPositionUtilities`, and the owner itself.

## Production diff size
 32 files changed, 1067 insertions(+), 543 deletions(-); this round: 1 file changed, 2 insertions(+), 3 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/build.sh --configuration Debug`: succeeded, 0 warnings, 0 errors.
- `scripts/test.sh --project analyzer --configuration Debug` with the filter RH8309, RH5108, RH8306, RH8106, RH6025, RH5104: Failed: 0, Passed: 704, Skipped: 0, Total: 704.
- `scripts/test.sh --project architecture --configuration Debug`: Failed: 0, Passed: 367, Skipped: 0, Total: 367.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
