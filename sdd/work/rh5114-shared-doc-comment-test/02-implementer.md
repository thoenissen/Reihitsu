Role: implementer
Commit: c72b5a0e1a5d85a44239e56db8e45521217475a8
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5114UsingDirectivesMustBePlacedOnSeparateLinesCodeFixProvider.cs` | `GetEditablePreviousDirective`: the inline `IsKind(MultiLineDocumentationCommentTrivia) \|\| IsKind(SingleLineDocumentationCommentTrivia)` lambda became the method group `SyntaxTriviaUtilities.IsDocumentationCommentTrivia` (decision 4: method group, as the skeptic recommended). The XML summary already describes the guard as "a documentation comment leads the moved directive", which still holds (FC-031). `using Microsoft.CodeAnalysis.CSharp` stays, because `SyntaxKind.WhitespaceTrivia` at line 65 still needs it | SHARED-FIX-003 |

## Policy owners
- `rg -n "IsKind\(SyntaxKind\.(Single|Multi)LineDocumentationCommentTrivia\)" src` finds one two-kind documentation-comment owner: `src/Reihitsu.Core/SyntaxTriviaUtilities.cs:82-86` (`IsDocumentationCommentTrivia`). The other matches test one kind, or the two kinds together with other kinds. The skeptic made the same check and reached the same result. One exception is `SyntaxIndentationUtilities.cs:396-400`, which is the copy of `IsCommentTrivia` already recorded as a follow-up.
- `rg -n "SingleLineDocumentationCommentTrivia|MultiLineDocumentationCommentTrivia" <provider>` now finds nothing, so the issue's "Done when" check holds.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 1 insertion(+), 2 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/format.sh <provider>`: Formatted 0 of 1 file(s).
- `scripts/build.sh --configuration Debug`: 0 Warning(s), 0 Error(s).
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5114UsingDirectivesMustBePlacedOnSeparateLinesAnalyzerTests"`: Passed! Failed: 0, Passed: 32. This is the skeptic's baseline, and the tests are unchanged.
- `scripts/test.sh --configuration Debug --project analyzer`: Passed! Failed: 0, Passed: 14577.

Step 1 (see the tests fail) does not apply: the run has no failing test, by decision 3.

## Disputed tests or scope
_None._

## Architecture findings
_None._ The shared-helper/private-copy finding the skeptic named is this run's own change, and the change resolves it.

## Follow-up candidates
_None_ beyond the one in `00-lead.md` (`SyntaxIndentationUtilities.cs:396-400`).

Note: the prompt carried no intended fix, suspected cause, or hoped-for verdict.
