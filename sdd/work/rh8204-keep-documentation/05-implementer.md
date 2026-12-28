Role: implementer
Commit: e5907ca
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8204DoNotUsePlaceholderElementsCodeFixProvider.cs` | `RegisterCodeFixesCoreAsync` skips an element for which the new private `JoinsSlashesOrAsterisks` holds (helper `IsSlashOrAsterisk`) | RH8204-004 |
| same file | `ExtractInnerContent` became `GetContentSpan`, which returns the span instead of its text, so the check and the fix use the same content; the fix result is unchanged | RH8204-003, RH8204-004 |

## Policy owners
- Characters that meet at a removed tag: `grep -rnE "'/' or '\*'|'\*' or '/'|== '\*'" src --include=*.cs` found no such check before this change; the only owner now is `JoinsSlashesOrAsterisks`.
- `DocumentationCommentCodeFixUtilities.IsFollowedBySlashOrAsterisk` (SHARED-DOC-028) is a different policy: it looks only behind an element, skips spaces, and exempts the closing `*/`. Not changed, not reused.
- An element without an end tag of its own: still `DocumentationCommentCodeFixUtilities.CanRewriteElement`.
- Fix All: `DocumentOrderFixAllProvider` registers each fix anew on the intermediate document, so it needed no change.

## Production diff size
` 1 file changed, 49 insertions(+), 9 deletions(-)`; no new type, public member, or dependency.

## Deleted special cases
_N/A._

## Tests run
All in Debug.

- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH8204DoNotUsePlaceholderElementsAnalyzerTests"`: 30 failed, 58 passed, as 04 says.
- After the change, the same command: 88 passed, 0 failed; build with 0 warnings.
- `scripts/test.sh --configuration Debug --project architecture`: 368 passed, 0 failed.
- `scripts/format.sh` on the changed file: 0 of 1 formatted.

No Release build was run. No rule page or package README changed, so the self-hosting tests were not run.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
