Role: implementer
Commit: 7af054e00de47f870360dbeaf7cb1abbf95e3fed
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider.cs` | New private guard `SeparatesDirectiveFromCode`, called in `RegisterCodeFixesCoreAsync`: no fix is offered when the first trivia behind the comment that is not whitespace is a directive that starts on the line on which the comment starts. The caller now keeps the comment's line instead of only its start. | RH5104-011, SHARED-FIX-003 |

The guard does not check for the token in front: the analyzer reports a comment only when one of its lines holds a token, and nothing but trivia can stand behind a directive on its line, so that token stands in front of the comment. A comment that spans lines, a `///` comment, and a directive on a later line are told apart by the line of the directive.

## Policy owners
`rg -n 'IsMisplacedDirective|SeparatesDirective|KeepsDirectiveValid|CS1040|IsFollowedByDirective' src -g '*.cs'`

- RH5104-011: `SeparatesDirectiveFromCode` (new, private).
- RH3201-010: `KeepsDirectiveValid` in the RH3201 provider, for another edit that also removes line breaks; not shared (decision 3).
- `SyntaxTriviaUtilities.IsFollowedByDirective` skips line breaks and so answers another question; not reused.

## Production diff size
 1 file changed, 26 insertions(+), 3 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5104CommentsMustBeOnTheirOwnLineDirectiveTests"`: 43 failed, 14 passed, as handed over.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5104"`: 354 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture`: 368 passed, 0 failed.
- `scripts/apply-fix.sh RH5104` on the first fixture of the issue: `no-fix-offered` under LF and CRLF (was `invalid-result`).

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._ The two in 02-skeptic.md are unchanged.
