Role: implementer
Commit: f4a82d4
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `RH8107VoidReturnValueMustNotBeDocumentedAnalyzer` | Reports each element `GetDocumentingTags` returns | RH8107-001, RH8107-003, RH8107-005 |
| `RH8202ValueTagMustNotBeUsedAnalyzer` | Same | RH8202-001, RH8202-002 |
| `RH8202ValueTagMustNotBeUsedCodeFixProvider` | The fix removes only the marked element; `GetRemovableElementSpans` deleted; Fix All uses `DocumentOrderFixAllProvider` | RH8202-003, RH8202-004, SHARED-DOC-018, SHARED-FIX-002 |
| `RH8107VoidReturnValueMustNotBeDocumentedCodeFixProvider` | Fix All uses `DocumentOrderFixAllProvider`; the single fix is unchanged | RH8107-006, SHARED-DOC-018, SHARED-FIX-002 |
| `DirectDocumentationSyntaxChecker` | `GetFirstDocumentingTag` deleted (decision 5). `GetDocumentingTags` does not descend into a sample, so the ancestor walk per element (`IsInsideSample`) is replaced by `IsSample`; remarks rewritten | RH8107-003, RH8202-001, FC-046 |

## Policy owners
`rg -n 'GetElementRemovalSpan|GetDocumentingTags|_sampleTagNames' src -g '*.cs'`

- Which elements document the member, and what a sample is: `DirectDocumentationSyntaxChecker`, the only owner.
- Which text a removal takes: `DocumentationCommentCodeFixUtilities.GetElementRemovalSpan`, used by both fixes, the only owner.
- Order of the fixes in Fix All: `DocumentOrderFixAllProvider`, unchanged.

## Production diff size
 5 files changed, 23 insertions(+), 119 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH8107Void|FullyQualifiedName~RH8202Value"`: 60 failed, 71 passed, 131 total, as `04-test-implementer.md` states. The cost tests were not run before the change.
- After it, the same filter with `DirectDocumentationSyntaxChecker` and `RH8106` added: 145 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture`: 368 passed, 0 failed.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~DocumentationElementRemovalRules"` (Release, nothing else running): 4 passed, 0 failed.

## Disputed tests or scope
_None._ The cost of Fix All on many elements in one comment is not measured.

## Architecture findings
_None._

## Follow-up candidates
- Cleanup, for the lead to weigh: `ApplyCodeFixAsync` of the RH8107 and RH8202 providers now has the same three-statement body around `GetElementRemovalSpan`. The rule itself has one owner; a shared method would save about five lines. No behavior differs.
