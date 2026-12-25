Role: implementer
Commit: ca2631678afaf6095ca1ee752148d451f329d554
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3201CommentsMustContainTextCodeFixProvider.cs` | New guard `KeepsDirectiveValid` in the registration: when a directive follows the comment in the same leading trivia and has no CS1040, the text the fix would write is parsed, and the fix is withheld when that directive has CS1040 in it | RH3201-010, SHARED-FIX-003 |
| same | The span computation of `ApplyCodeFixAsync` is now `GetRemovalSpan`, which the fix and the guard share; the branches are unchanged | RH3201-005, -007, -008 |

- No directive behind the comment: no additional parse.
- Only comments in leading trivia are checked. The lexer starts each token's leading trivia accepting directives, whatever trailing trivia is in front of it, so a comment in trailing trivia keeps no directive valid.
- The guard parses the whole text. With `WithChangedText`, `WithholdingTheFixGrowsLinearlyWithTheCommentsAboveDirectives` failed in 4 of 4 runs (ratio about 24, bound 20). A probe outside the repository measured, for 500 and 4000 `#pragma` lines, 1.9 ms and 108 ms incremental, 1.4 ms and 12 ms full; without directives, the incremental parse grew linearly.

## Policy owners
`rg -n 'GetDiagnostics\(\)|CS1040|WithChangedText' src --glob '*.cs'` and `rg -n 'IsBlankLineRequiredForDirective|BadDirective' src`:
- Acceptance of a directive: the parser. No other place in `src` reads CS1040. `TokenGapAnalysis.IsBlankLineRequiredForDirective` (SHARED-BLANK-011) is a different, syntactic question and is not used (decision 6).
- Tokens that join: `RewriteParseUtilities.ParsesAsWritten`, unchanged; it does not compare trivia.

## Production diff size
1 file changed, 84 insertions(+), 19 deletions(-); no new type.

## Deleted special cases
_N/A._

## Tests run
Debug. Before the change: 53 failed, 335 passed of the RH3201 classes in the analyzer project, as handed over. The cost class was not run before the change. The last change behind the runs below is the wording of one comment, followed by a Debug build (0 warnings, 0 errors).
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Clarity.RH3201"`; after the change with the filter `FullyQualifiedName~RH3201`: 388 passed
- `scripts/test.sh --configuration Debug --project cost --filter "FullyQualifiedName~RH3201"`: 8 passed, run twice
- `scripts/test.sh --configuration Debug --project architecture`: 368 passed
- `scripts/apply-fix.sh RH3201` on the issue's input with `//` and with `/* */`: `no-fix-offered` under LF and CRLF

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
- `RewriteParseUtilities.ParsesAsWritten` re-parses incrementally, which by the probe above is quadratic in the number of `#pragma` directives in the document. Its XML summary names other growth, not this one. Damages user code: no. Corpus: no corpus hit (not searched for files with hundreds of directives). `OfferingTheFixGrowsLinearlyWithTheCommentsAboveDirectives`, which reaches it with 4000 directives, passes its bound.
