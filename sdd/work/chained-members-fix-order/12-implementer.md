Role: implementer
Commit: cdb87d3
Verdict: tests pass

Repair round 1, auditor finding #1 (09-auditor.md), decision 6 of `00-lead.md`, test from `10-test-implementer.md`. My prompt carried no intended fix, suspected cause, or hoped-for verdict. I did not take the finding's suggested change on trust; I traced the branch myself (below). It turned out to be the same change.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Base/EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase.cs` | `ApplyCodeFixAsync` passes `memberColumn ?? string.Empty` to `RemoveSemicolonBehindClosingBrace`. That is the same fallback `FormatMemberOnLinesOfItsOwnAsync` already uses for the column it gets from `TryGetMemberColumn`. The `memberColumn` param doc is rewritten: the column is never `null`, and it is empty when the chain's line does not begin with a member. It also names the one cell an empty column reaches. | SHARED-EMPTY-006, SHARED-EMPTY-011 |

Why the empty column restores `main`'s output and changes nothing else. In `BuildTriviaBehindRemovedSemicolon`, the column is read only in the `IndentLineStart` branch. That branch is reached when the gap ends its line, and behind the semicolon stands either a comment, or nothing but whitespace followed by a token. Without a member column, the guard `PutsWhatFollowsSemicolonAtLineStart` withholds the fix in every such case except one: whitespace only, then end of file. In that case `IndentLineStart` removes the whitespace and inserts nothing, both for an empty column and for `main`'s declaration-line whitespace, because at end of file nothing is written. So the output is `main`'s, and no reachable output differs from `main`'s. A column of the chain's line that does begin with a member is passed through unchanged. No second read of the line was reintroduced, so decision 2 holds.

## Policy owners
- `rg -n "TryGetMemberColumn" src`: the one owner is still `BlankLineCodeFixUtilities.TryGetMemberColumn`. Its callers are `FormatMemberOnLinesOfItsOwnAsync` and the guard and `ApplyCodeFixAsync` in the empty-type base. Both callers that use the column apply the same `?? string.Empty`.
- `rg -n "GetLeadingWhitespace" src/Reihitsu.Analyzer.CodeFixes/Base/EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase.cs`: no hit, so there is no private column read.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 2 files changed, 67 insertions(+), 34 deletions(-). No new type. Round delta: 1 file, 6 insertions(+), 4 deletions(-).

## Deleted special cases
_N/A._

## Tests run
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors.
- `scripts/test.sh --project analyzer --configuration Debug --filter "FullyQualifiedName~RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.VerifyWhitespaceBehindTheSemicolonAtTheEndOfTheFile"`: Passed 4, Failed 0 (all 4 failed at 8204678, as 10-test-implementer.md states).
- `scripts/test.sh --project analyzer --configuration Debug`: Passed 15448, Failed 0.
- `scripts/test.sh --project architecture --configuration Debug`: Passed 282, Failed 0.
- `scripts/format.sh` over the changed file: 0 of 1 files changed.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
