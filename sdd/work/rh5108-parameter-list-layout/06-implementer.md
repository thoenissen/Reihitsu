Role: implementer
Commit: b1460a8
Verdict: tests pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5108ParameterListMustFollowDeclarationCodeFixProvider.cs` | No longer derives from `CollapseTokenGapCodeFixProviderBase`. It derives from `ReihitsuCodeFixProviderBase`, as the RH5107 and RH5109 fixes do. It lays out the parameter list that holds the reported parameter through `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync`, with the parameters as parts. `FormatsThroughFormatter => true` withholds the fix in a document with a syntax error. The Fix All is `DocumentOrderFixAllProvider`. | RH5108-003, RH5108-004, RH5108-005, SHARED-FIX-010, SHARED-FIX-011, SHARED-FIX-013 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5106ClosingParenthesisMustBeOnLineOfLastArgumentCodeFixProvider.cs` | Same shape, for the list whose `)` is reported (`token.Parent as ParameterListSyntax`). | RH5106-003, RH5106-004 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5105OpeningParenthesisMustBeOnDeclarationLineCodeFixProvider.cs` | Same shape. `ApplyCodeFixAsync` first deletes the gap between the previous token and `(` with a text edit, then finds the list again in the new tree and lays it out from the new column (FMT-PIPE-017: its own correction, no prediction). It is also withheld when `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(previous, "(")` holds, so the deleted gap never holds a comment or directive. This keeps the old base's guard (`VerifyFixIsNotOfferedWhen{Comment,Directive}IsInGap`). | RH5105-003, RH5105-004 |
| `src/Reihitsu.Analyzer.CodeFixes/Core/ConstructPartsCodeFixUtilities.cs` | New `GetParameterParts` (the parameters as parts) and `MayLayOutParameterList`. The latter applies the comment/directive/disabled-text, tab, and `FindUnsupportedSyntax` guard to the list. | RH5107-004, RH5108-004, RH5109-004, SHARED-FIX-010, SHARED-FIX-013 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixProvider.cs`, `RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixProvider.cs` | Their private `GetParts` and the guard expression are replaced by the two shared helpers. No behavior change: their tests pass unchanged. RH5107's `MayOfferFix` summary now points at the shared helper (FC-031). | RH5107-004, RH5109-004 (unchanged) |
| `src/Reihitsu.Analyzer.CodeFixes/Base/CollapseTokenGapCodeFixProviderBase.cs` | Deleted. It has no user left. | — |
| `sdd/specs/shared/whitespace-removal-fixes.md`, `sdd/specs/README.md` | `CollapseTokenGapCodeFixProviderBase` removed from the code owners and the index row, as the spec author's handover 04 foresaw. | — |

## Policy owners
- `rg -n "LeadingAndInteriorContainsCommentOrDirective\(" src`: `ConstructPartsCodeFixUtilities.MayLayOutParameterList` (the parameter-list guard, now the one owner for RH5105–RH5109). Other hits: `RH5101` and `RH5102`, for argument lists, a different construct. The predicate itself is in `SyntaxNodeUtilities`.
- `rg -n "Parameters\.Select\(static parameter => parameter\.Span\)" src`: only `ConstructPartsCodeFixUtilities.GetParameterParts`. Before this change, RH5107 and RH5109 each had a private copy.
- The layout itself: `ReihitsuFormatter.FormatNodeInDocumentAsync`, reached through `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` (FC-030). No new layout code.
- Syntax-error withholding: `ReihitsuCodeFixProviderBase.FormatsThroughFormatter`. The Fix All: `DocumentOrderFixAllProvider`.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 7 files changed, 265 insertions(+), 114 deletions(-). No new type. One type deleted (`CollapseTokenGapCodeFixProviderBase`). Two new public members on the internal class `ConstructPartsCodeFixUtilities`.

## Deleted special cases
_N/A._ Nothing is declared unsupported.

## Tests run
All runs are Debug, on b1460a8.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5105OpeningParenthesis|FullyQualifiedName~RH5106ClosingParenthesis|FullyQualifiedName~RH5108ParameterList|FullyQualifiedName~RH5115IndexAccess|FullyQualifiedName~ParameterListLayoutCodeFixCostTests|FullyQualifiedName~RH5107Comma|FullyQualifiedName~RH5109Parameters"`: `Passed! - Failed: 0, Passed: 516, Skipped: 0, Total: 516`. This is the handover's filter plus RH5107 and RH5109, because their providers now use the shared helpers.
- `scripts/test.sh --configuration Debug --project analyzer`: `Passed! - Failed: 0, Passed: 16122, Skipped: 0, Total: 16122`.
- `scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 295, Skipped: 0, Total: 295`.
- `scripts/format.sh` on the six changed C# files: `Formatted 0 of 6 file(s).`
- `scripts/build.sh --configuration Debug`: succeeded.

## Disputed tests or scope
- **A shared helper with other consumers.** I added `GetParameterParts` and `MayLayOutParameterList` to `ConstructPartsCodeFixUtilities`, and RH5107 and RH5109 now call them. Without this, the three fixes would each have held a third, fourth, and fifth copy of the guard RH5107 and RH5109 hold privately (FC-015). The change to RH5107 and RH5109 is mechanical, about 10 lines each, and changes no behavior; their test classes pass unchanged. The production paths grow from the 3 named providers plus the base to 6 files plus 1 deleted. Lead's decision: keep, or revert RH5107/RH5109 to their private copies.
- **Deleting `CollapseTokenGapCodeFixProviderBase`** and removing it from the SHARED-WS code owners. This is a spec-header edit (`whitespace-removal-fixes.md`, `sdd/specs/README.md`). Spec author 04 named it as needed if the class goes.

## Architecture findings
_None._

## Follow-up candidates
- RH5101 and RH5102 each keep a private copy of the argument-list parts and guard (`GetParts`, `LeadingAndInteriorContainsCommentOrDirective` + `HoldsTabInFrontOfALineOfAPart`). A shared `GetArgumentParts`/`MayLayOutArgumentList` in `ConstructPartsCodeFixUtilities` would give that policy one owner too. Cleanup, small, no behavior change.
