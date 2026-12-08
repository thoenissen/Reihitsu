Role: implementer
Commit: see the commit that adds this file (parent 09d02e3)
Verdict: tests pass

Repair round 1, worklist: decision 9 in `00-lead.md` (finding #1 of `08-auditor.md`). The prompt only pointed me at the worklist and the handovers. It named no fix, cause, or hoped-for verdict beyond decision 9. I took the boundary from SHARED-ATTR-025 and checked it against the parser with a throw-away probe (below).

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Base/TargetAttributeListShapeCodeFixProviderBase.cs` | New private `HoldsSyntaxError(AttributeListSyntax)`: `attributeList.ContainsDiagnostics && attributeList.WithoutLeadingTrivia().WithoutTrailingTrivia().ContainsDiagnostics`. `TryGetFixableAttributeList` withholds the split fix when it is true. Its inline comment now names SHARED-ATTR-025 | SHARED-ATTR-025, SHARED-ATTR-017 |

Why it removes the outer trivia: SHARED-ATTR-025 counts errors "between `[` and `]`, both included". A plain `ContainsDiagnostics` on the list also sees the leading trivia of `[` and the trailing trivia of `]`. A throw-away probe (Roslyn 5.12, `/tmp`, removed) showed these cases:
- `[A, B])` and `[A, B] ) void M()`: the skipped `)` lands in the trailing trivia of `]`. `ContainsDiagnostics` is true; the trimmed list's is false.
- A malformed doc comment in front of the list under `DocumentationMode.Diagnose` (`/// <summary>x</sum>`): `ContainsDiagnostics` is true; the trimmed list's is false.
- `[A, B void`, `[A, B⏎`, `[A,, B]`, `[A(1 +), B]` (the CS1525 sits on a node, not on a token), `[A, B ) ]`, `[A(1e), B]`: the trimmed list's `ContainsDiagnostics` is true. The parser keeps a diagnostic on its green token when the trivia is replaced, which also holds for a missing `]`.
- `void K() { } ) [A, B]` and `void M(int)`: false.

A location-based filter does not work here. The CS1003 for a missing `]` is located behind the list's span (`[20..24)` for a span ending at 20).

## Policy owners
- `rg -n "ContainsDiagnostics|IsMissing" src`: no existing check for "a node holds a syntax error inside its brackets". The other hits are single missing-brace or missing-token checks for other constructs (`TargetAttributePlacementCodeFixProviderBase`, `SyntaxIndentationUtilities`, `EmptyTypeDeclarationSemicolonAnalysisUtilities`, `TokenGapNormalizer`, `BracePlacer`, and others). `HoldsSyntaxError` is the one owner. It is private, and the split code fix base is its only consumer.
- Which lists the code fix withholds has one owner: `TryGetFixableAttributeList`. Fix All goes through the same registration.

## Production diff size
- `git diff --shortstat origin/main...HEAD -- src` before this round: 3 files changed, 90 insertions(+), 61 deletions(-).
- This round: 1 file changed, 19 insertions(+), 2 deletions(-).
- No new type and no new public member.

## Deleted special cases
_N/A._

## Tests run
```
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~SplitFixIsWithheldForASyntaxErrorInsideTheList|FullyQualifiedName~SplitFixIsWithheldForAListWhoseClosingBracketIsMissing|FullyQualifiedName~SplitFixIsOfferedForAListW"
#   Passed!  - Failed: 0, Passed: 26
scripts/test.sh --configuration Debug --project analyzer
#   Passed!  - Failed: 0, Passed: 14045
scripts/test.sh --configuration Debug --project architecture
#   Passed!  - Failed: 0, Passed: 282
```
`scripts/format.sh` on the changed file: formatted 0 of 1. Only the code fix changed. The formatter, Core, and CLI were not rerun.

## Disputed tests or scope
_None._ Not tested: a skipped token behind `]` (`[A, B])`) and a malformed doc comment in front of the list. Both are outside the boundary, and the trimming handles them. The test implementer's kept-fix rows cover errors outside the list only in the parameter list and in another member. The auditor may ask for these two rows.

## Architecture findings
_None._

## Follow-up candidates
_None._
