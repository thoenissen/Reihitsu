Role: implementer
Commit: f7064d24e9dd31e649ccd9c5d7987c965ca74859
Verdict: tests pass

My prompt carried no intended fix or suspected cause. Production diff only; no test was edited.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/SyntaxNodeUtilities.cs` | New owners: `HasAttributedAccessor` (M1), `IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective` (M2, no missing-`{` guard, decision 3), `GetSignatureStartToken` (M3), and `CanJoinSignatureOntoAccessorList` (M4: accessor list present, signature start and token before `{` valid, no unjoinable trivia in front of `{`, signature on one line; interior trivia is deliberately not part of it, M2 covers that). M4 uses `SyntaxTokenNavigationUtilities.GetPreviousToken` and `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`, the Core calls the formatter's copy already reached | RH5408-001/002/003, FMT-BREAK-024/025, SHARED-ATTR-006; FC-015 |
| `src/Reihitsu.Core/AttributeTargetUtilities.cs` | `IsAttributeListOnInlineAutoPropertyAccessor` calls M2; the "mirrors … must stay in step" remark replaced by a reference to the owner (decision 6) | SHARED-ATTR-006; FC-031 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/LineBreakDetection.cs` | `ShouldNormalizeAccessorListBraces` keeps its null/missing-`{` guard and returns `M2 == false` (same truth table as before: interior → true, else not auto). Remark updated: the collapse path no longer has a second interior guard, it relies on this answer | FMT-BREAK-024/025 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/AccessorListLayout.cs` | Deleted `GetSingleLineSignatureStartToken`, `CanCollapseAutoAccessorListToSingleLine` (its interior re-check was already established by `ShouldNormalizeAccessorListBraces == false`), and `HasAttributedAccessor` (with its "Mirrors" remark); `Apply` calls M1 and M4. `CollapseAutoAccessorList` lost its re-check of `IsAutoPropertyAccessorList` (only caller already established it). `CollapseAccessorTokensToSingleLine` lost its attribute-list loop that never iterated (M1 false on the only path). Summaries/remarks updated (FC-031); two unused usings removed | FMT-BREAK-024; FC-015, FC-031 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.cs` | Deleted `GetSingleLineSignatureStartToken`, `HasAttributedAccessor`, `IsSignatureCollapsible`. `IsEligibleSimpleAutoProperty` is now `internal static`, the one statement of the eligibility: accessor list present && M2 && !M1 && M4 && `IsInitializerCollapsible`. The separate `IsAutoPropertyAccessorList` check in `OnPropertyDeclaration` folded into it. `GetRelevantPropertySpan` uses M3. M5 (`IsInitializerCollapsible`, `IsSemicolonGapCollapsible`) stays here, private (decision 5) | RH5408-001/002/003; FC-015 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5408SimpleAutoPropertiesShouldBeSingleLinedCodeFixProvider.cs` | Deleted `GetSingleLineSignatureStartToken`, `HasAttributedAccessor` (with "Mirrors" remark), `CanApplyCodeFix`, `IsSignatureCollapsible`, `IsInitializerCollapsible`, `IsSemicolonGapCollapsible`; registration calls `RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.IsEligibleSimpleAutoProperty` (same conjuncts `CanApplyCodeFix` had). Three unused usings removed | RH5408; FC-009, FC-015 |

Equivalence notes:

- Analyzer path: before, `OnPropertyDeclaration` checked `IsAutoPropertyAccessorList`, then `AccessorList != null && !HasAttr && IsSignatureCollapsible(interior + M4) && IsInitializerCollapsible`. Now one conjunction of the same terms; order differs only between side-effect-free predicates.
- Formatter path: `GetPreviousToken` was already `SyntaxTokenNavigationUtilities.GetPreviousToken`; `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` forwards to the Core call M4 uses. The analyzer side moved from Roslyn's `token.GetPreviousToken()` to `SyntaxTokenNavigationUtilities.GetPreviousToken`, whose contract is "as `token.GetPreviousToken()` does".

## Policy owners

- `rg -n "AttributeLists.Count > 0\)" src` → `SyntaxNodeUtilities.HasAttributedAccessor` (the owner); `GetOnlyMemberExpressionBodyRewriteUtilities.cs:366` (a statement's attributes) and `RH2001…Analyzer.cs:75` (one accessor, a different question) are unrelated.
- `rg -n "IsAutoPropertyAccessorList\(" src` → Core owner; composite in Core; `LineBreakDetection.IsAutoPropertyAccessorList` (M6 alias, kept per decision 7; now called only by `LineBreakDetectionTests`); `RH5047…Analyzer.IsAutoPropertyAccessorList` (owner kind check + Core call, a different rule's question, not a copy).
- `rg -n "InteriorContainsCommentOrDirective\(.*AccessorList|InteriorContainsCommentOrDirective\(accessorList" src` → only the Core composite.
- `rg -n "GetSingleLineSignatureStartToken|IsSignatureCollapsible|CanCollapseAutoAccessorListToSingleLine|CanApplyCodeFix" src` (RH5408/accessor files) → none left.
- `rg -n -i "mirrors|stay in step"` over the three files decision 6 names → none left.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: `6 files changed, 103 insertions(+), 310 deletions(-)`. No new type.

## Deleted special cases

_N/A._

## Tests run

- `scripts/build.sh --configuration Debug` → `Build succeeded.` (no warnings in the grep).
- `scripts/test.sh --configuration Debug --project core --filter "FullyQualifiedName~SyntaxNodeUtilitiesTests|FullyQualifiedName~AttributeTargetUtilitiesTests"` → `Passed: 130, Failed: 0` (fails to compile on `ae75ae4`, as the handover said).
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5408|FullyQualifiedName~RH5527|FullyQualifiedName~RH5530|FullyQualifiedName~RH5531"` → `Passed: 160, Failed: 0`.
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~AccessorList|FullyQualifiedName~AutoProperty"` → `Passed: 187, Failed: 0`.
- Whole projects, Debug: core `Passed: 965`, formatter `Passed: 7806`, analyzer `Passed: 13122`, architecture `Passed: 282`; all `Failed: 0`.
- `scripts/format.sh` over the six changed files → `Formatted 0 of 6 file(s).`

## Disputed tests or scope

- **New public member beyond the tests' three:** `SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList` (M4). Decision 2 brings M4 in and decision 5 puts it in Core when the formatter's statement folds in, which it does here. No unit test names it; the test implementer left M4's home open, and the existing RH5408 and formatter tests pin every branch (signature-gap comment/directive, wrapped signature). The lead may route a direct Core unit test to the test implementer.
- **M6 alias** `LineBreakDetection.IsAutoPropertyAccessorList` now has no production caller (its last one, `CollapseAutoAccessorList`'s re-check, is gone); only `LineBreakDetectionTests` call it. Kept per decision 7; the lead may revisit.

## Architecture findings

_None._ M1–M5 from the skeptic are resolved by this change: M1–M4 have one owner in Core, M5 and the eligibility as a whole one owner on the RH5408 analyzer.

## Follow-up candidates

_None_ beyond the lead's two.
