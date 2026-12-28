Role: implementer
Commit: 5422062
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Core/DocumentationCommentCodeFixUtilities.cs` | `CanRewriteElement` also refuses an element when an own tag (the empty-element tag, or the start or end tag) was repaired; new private method `IsRepairedTag` (skipped text or a missing token in the tag). XML documentation updated | SHARED-DOC-029, SHARED-FIX-003 |

RH8204 calls `CanRewriteElement` directly, RH8202 and RH8107 through `CanRemoveElement`; the providers are unchanged. `HasOwnEndTag`, and with it the formatter, RH8309, and the layout fixes, is unchanged. The check reads only the element's own tags, not its content.

## Policy owners
- `rg "CanRewriteElement|CanRemoveElement|HasOwnEndTag|ContainsSkippedText" src`: `CanRewriteElement` is the one owner of whether an element may be removed or unwrapped.
- `rg "IsMissing|ContainsSkipped" src`: no other owner decides whether a documentation tag was repaired. `HasOwnEndTag` reads `IsMissing` of the whole end tag only.

## Production diff size
 1 file changed, 23 insertions(+), 4 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH8204|FullyQualifiedName~RH8202|FullyQualifiedName~RH8107"`: 55 failed, 367 passed, as handed over.
- After it, the same command: 422 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture`: 368 passed, 0 failed.

## Disputed tests or scope
No test is disputed. One adjacent-fix candidate in `CanRewriteElement`, which exists without this change and which I left as it is:

- A start tag that is the last thing in a `/** */` comment, with no end tag and nothing behind it, still gets a fix, against SHARED-DOC-017 (no end tag of its own). `scripts/apply-fix.sh RH8107`, LF and CRLF: `/** <summary>S</summary><returns>*/` becomes `/** <summary>S</summary>*/`, and `/** <returns>*/` becomes `/***/`.
- The start tag has the same span as its element there, so `FindNode` returns the `XmlElementStartTagSyntax`, and the end-tag check is not reached. The same helper serves RH8202 and RH8204; I ran only RH8107.
- Size: about two lines and a test. It damages no text: only the tag goes. No corpus search was made.
- With a repaired start tag (`/** <returns*/`) the new check withholds the fix.

## Architecture findings
_None._

## Follow-up candidates
_None_ beyond the adjacent-fix candidate above.
