Role: implementer
Commit: 6f5fb2f
Verdict: tests pass

The note for the implementer in `04-test-implementer.md` names an intended approach (look the position up once per token). It was not taken as given: the summary of `IsDocumentingComment` states the same rule for callers that check every comment, and the cost test checks the result.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Documentation/RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.cs` | A syntax tree action, still skipped with `DocumentationMode.None`, replaces the action on `///` comment nodes. For each token, it checks the `///` and `/** */` comments that document the declaration the token starts, and reports the first element out of order of each | RH8309-001, RH8309-002, RH8309-003, RH8309-008, SHARED-DOC-008 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8309XmlDocumentationElementsMustFollowPrescribedOrderCodeFixProvider.cs` | `CreateReorderChanges` sorts blocks (new `GetBlocks`): an element in the order, up to the end of the last custom element behind it. `IsCanonicalElement` is gone. The conditions that withhold the fix are unchanged and hold for `/** */`; the summary of `CanReorderElements` is corrected | RH8309-004 to RH8309-007, RH8309-009 |

## Policy owners
- Order of the elements, `rg -l "CanonicalElementOrder|GetCanonicalElementRank" src -g '*.cs'`: `XmlDocumentationElementOrderingUtilities` is the owner; its only users are the two files above.
- Which comments document a declaration, `rg -ln "GetDocumentingCommentsStart" src`: `CommentPositionUtilities` is the owner; the analyzer calls it, as `RH5104CommentsMustBeOnTheirOwnLineAnalyzer` and `CommentBlockLines` do.

## Production diff size
` 2 files changed, 93 insertions(+), 48 deletions(-)`; no new type, public member, or dependency.

## Deleted special cases
_N/A._

## Tests run
Before the change, the analyzer command failed as handed over: 49 failed, 65 passed. After it, in Debug:

- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH8309XmlDocumentationElementsMustFollowPrescribedOrder"`: 114 passed, 0 failed
- `scripts/test.sh --configuration Debug --project cost --filter "FullyQualifiedName~RH8309XmlDocumentationElementsMustFollowPrescribedOrder"`: 3 passed, 0 failed
- `scripts/test.sh --configuration Debug --project architecture`: 367 passed, 0 failed

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
