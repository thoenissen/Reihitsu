Role: implementer
Commit: (this commit; see `git log -- sdd/work/default-accessibility-one-owner/07-implementer.md`)
Verdict: tests pass

Repair round 1, worklist: auditor finding #1 only (06-auditor.md; 00-lead.md decision 6). The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond routing the finding; the auditor's suggested change was re-derived from the code, not taken as given.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7104PartialElementsMustDeclareAccessModifierCodeFixProvider.cs` | `GetAccessibilityTokens` takes the type declaration instead of `bool isNestedType`; when the symbol gives no accessibility keywords, the fallback is `GetAccessibilityModifierKinds(GetDefaultAccessibility(typeDeclaration))` instead of its own `nested ? private : internal` rule. Summary and parameters updated (FC-031) | RH7104-004 |
| `src/Reihitsu.Core/DeclarationModifierUtilities.cs` | `<returns>` remark of `GetAccessibilityModifierKinds` points a caller with an empty result at `GetDefaultAccessibility` instead of describing a caller-side nested/namespace fallback | — (comment) |

The fallback is reached only when `GetDeclaredSymbol` returns null or `DeclaredAccessibility` is `NotApplicable`, which does not happen for a type declaration in a parsed document, so no output changes. The only answer that differs is a type nested in an interface: now `public` (the language default, as RH7104-004 states) instead of `private`.

## Policy owners
- `rg -n "GetAccessibilityModifierKinds|GetDefaultAccessibility" src`: the default-accessibility decision has one owner, `DeclarationModifierUtilities.GetDefaultAccessibility`. Its callers are `NamingAccessibilityClassifier`, `DocumentationAnalysisUtilities.IsPurePrivateDeclaration`, `OrderingDeclarationUtilities.GetOrderingAccessibilityGroup`, the RH2004 fix, and now the RH7104 fix. `GetAccessibilityModifierKinds` is called by the RH2004 and RH7104 fixes, and both now take the default from the shared decision.
- `rg -n "Parent is TypeDeclarationSyntax|PrivateKeyword\] : \[|InternalKeyword\] : \[|\? SyntaxKind\.(Private|Internal)Keyword|\? Accessibility\.(Private|Internal)" src --type cs` (wider than the 03 search, which missed this copy): apart from the removed RH7104 line, the hits are `OrderingDeclarationUtilities.TryGetContainingTypeAndMember` (finds the member of a type), `TypesOrganizedWithRegionsAnalyzerBase` l. 109 and `NestedTypeAnalyzerHelper` l. 38 (nesting), `NonOverrideMembersShouldNotBePlacedInOverrideRegionsAnalyzerBase` l. 97 (region lookup), and `NamingAccessibilityClassifier` l. 38 (maps a stated `protected internal`). None of them decides default accessibility.

## Production diff size
- `git diff --shortstat origin/main -- src`: 8 files changed, 69 insertions(+), 92 deletions(-).
- Delta of this round: 2 files changed, 10 insertions(+), 9 deletions(-). No new type or member; one private method's parameter changed.

## Deleted special cases
_N/A._

## Tests run
- `scripts/format.sh` over the two files: formatted 0 of 2.
- `scripts/build.sh --configuration Debug`: Build succeeded, 0 warnings, 0 errors.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH7104"`: Passed 21, Failed 0.
- `scripts/test.sh --configuration Debug --project analyzer`: Passed 15420, Failed 0.
- `scripts/test.sh --configuration Debug --project core`: Passed 1013, Failed 0.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 282, Failed 0.

## Disputed tests or scope
_None._ The test tree has no test that reaches the changed branch, and none can reach it with a parsed document (`sdd/policy.md`, *Supported inputs*). Specs and tests are untouched. Finding #2 belongs to other roles. The uncommitted `sdd/specs/shared/casing.md` change in the tree belongs to the spec author and is not part of this commit.

## Architecture findings
_None._

## Follow-up candidates
_None._
