Role: implementer
Commit: the commit that adds this handover ("Check enum, destructor, local-function, and accessor modifiers in RH7105 and RH7106")
Verdict: tests pass

My prompt carried no intended fix, no suspected cause, and no hoped-for verdict. It named decision 4 of `00-lead.md`, which I carried out.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/ModifierOrderingUtilities.cs` | New `CheckedDeclarationKinds` (the one statement of the declarations both rules check: the 18 type and member kinds, `LocalFunctionStatement`, and the get/set/init/add/remove accessor kinds), `IsCheckedDeclaration(SyntaxNode)`, and `TryGetCheckedDeclaration(root, diagnostic, out SyntaxNode)`, which returns the nearest checked declaration around the reported token. For an accessor or local-function modifier, that is the accessor or local function itself. | SHARED-MODORDER-001 |
| `src/Reihitsu.Core/DeclarationModifierUtilities.cs` | `GetModifiers`, `WithModifiers`, and `GetDeclarationsJudgedWith` (and the private `IsDefiningPartOfPartialConstructor`) now take `SyntaxNode` and handle `LocalFunctionStatementSyntax` and `AccessorDeclarationSyntax` next to `MemberDeclarationSyntax`. Existing callers pass `MemberDeclarationSyntax` and compile unchanged. | SHARED-MODORDER-001, -002 |
| `src/Reihitsu.Core/OrderingDeclarationUtilities.cs` | `TryGetMemberDeclaration` no longer has its own type list. It filters `MemberDeclarationSyntax` ancestors through `ModifierOrderingUtilities.IsCheckedDeclaration`, so a diagnostic on an accessor still resolves to the property, as before. | decision 4 |
| `src/Reihitsu.Analyzer/Rules/Organization/RH7105DeclarationKeywordsMustFollowOrderAnalyzer.cs`, `RH7106ProtectedMustComeBeforeInternalAnalyzer.cs` | Both register `ModifierOrderingUtilities.CheckedDeclarationKinds` instead of a private kind list, and judge `context.Node` as a `SyntaxNode`. | SHARED-MODORDER-001, RH7105-001, RH7106-001 |
| `src/Reihitsu.Analyzer.CodeFixes/Base/ModifierOrderingCodeFixProviderBase.cs` | Finds its target with `ModifierOrderingUtilities.TryGetCheckedDeclaration` and rewrites a `SyntaxNode`, so an accessor's or local function's modifiers are fixed apart from the property or method that holds it. The comment and directive guard is unchanged. | SHARED-MODORDER-002, -003, RH7105-004, RH7106-004 |

## Policy owners
- Which declarations the modifier ordering rules check: `rg -n "SyntaxKind.ConversionOperatorDeclaration\b" src --type cs` and `rg -n "or ConversionOperatorDeclarationSyntax" src --type cs`. The only owner is now `ModifierOrderingUtilities.CheckedDeclarationKinds`. The other hits state other decisions: documentation rules, RH2004's registration, RH5108, RH3206, RH6005, `AttributeTargetUtilities`, `ParameterListParentPolicy`, `TypesOrganizedWithRegionsAnalyzerBase`, `OrderingDeclarationUtilities.IsStatic`/`GetMemberKind`, the RH2004 fix's private lookup, and RH5417. The private lookups of the RH2004 and RH7107 fixes are left as they are, per decision 4.
- Modifier get/with for a declaration: `DeclarationModifierUtilities.GetModifiers`/`WithModifiers` (extended in place, no copy added).

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 6 files changed, 128 insertions(+), 99 deletions(-). That is about 29 net lines, and most of the insertions are the kind list and XML docs. No new type. Escalation 9's threshold (~100 production lines or a new type) is not reached.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Ordering.RH7105DeclarationKeywordsMustFollowOrderAnalyzerTests|FullyQualifiedName~Reihitsu.Analyzer.Test.Ordering.RH7106ProtectedMustComeBeforeInternalAnalyzerTests"`: Passed! Failed: 0, Passed: 177
- `scripts/test.sh --configuration Debug --project core`: Passed! Failed: 0, Passed: 935 (includes `OrderingDeclarationUtilitiesTests`)
- `scripts/test.sh --configuration Debug --project analyzer`: Passed! Failed: 0, Passed: 12825 (includes the RH2004 and RH7107 tests)
- `scripts/test.sh --configuration Debug --project architecture`: Passed! Failed: 0, Passed: 281

## Disputed tests or scope
- Public surface of `Reihitsu.Core` grows by three members: `ModifierOrderingUtilities.CheckedDeclarationKinds`, `IsCheckedDeclaration`, and `TryGetCheckedDeclaration`. The parameter and return types of `DeclarationModifierUtilities.GetModifiers`/`WithModifiers`/`GetDeclarationsJudgedWith` widen from `MemberDeclarationSyntax` to `SyntaxNode`. These are the shared statement that decision 4 asks for.
- `OrderingDeclarationUtilities.TryGetMemberDeclaration` no longer has a production caller. Only `tests/Reihitsu.Core.Test/OrderingDeclarationUtilitiesTests.cs` (`DiagnosticLookupHelpersFindContainingDeclarations`) calls it. I kept it and routed it through the shared statement rather than deleting it, because the prompt asked me to keep that test green. Its result is unchanged for every declaration the old list named, except an extension block (`ExtensionBlockDeclarationSyntax`, a `BaseTypeDeclarationSyntax` that the old list took in and the shared set does not). An extension block carries no modifiers and no rule reaches it. The lead may prefer to remove the method together with that one test call.
- `CheckedDeclarationKinds` includes `AddAccessorDeclaration`/`RemoveAccessorDeclaration`, because SHARED-MODORDER-001 says "every accessor declaration". Modifiers on them are CS1609, so this changes nothing for compiling code.

## Architecture findings
_None._ Decision 4's finding is resolved: the kind list exists once, both analyzers register it, and the fix's lookup uses it.

## Follow-up candidates
_None._
