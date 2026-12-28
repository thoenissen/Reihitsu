Role: implementer
Commit: eb58b0b
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Core/DocumentationCommentCodeFixUtilities.cs` | `CanRewriteElement` also refuses when the node found for the reported span is an `XmlElementStartTagSyntax`, with an inline comment that says when this happens | SHARED-DOC-017 (Decision 8) |

An element whose end tag is written is longer than its start tag, so the check does not reach a closed element. An empty element is an `XmlEmptyElementSyntax` and keeps its fix. The XML documentation of the method was re-read and still holds. The three providers are unchanged.

## Policy owners
`rg "CanRewriteElement|CanRemoveElement|HasOwnEndTag" src`: `CanRewriteElement` is the one owner of whether RH8107, RH8202, and RH8204 may remove or unwrap an element; `HasOwnEndTag` (Core) owns the comparison of the tag names and is unchanged.

## Production diff size
Against `origin/main`: 1 file changed, 25 insertions(+), 4 deletions(-). This stage: 3 insertions(+), 1 deletion(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH8204|FullyQualifiedName~RH8202|FullyQualifiedName~RH8107"`: 21 failed, 430 passed, as handed over.
- After it, the same command: 451 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture`: 368 passed, 0 failed.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
