Role: implementer
Commit: 876fa10
Verdict: tests pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The shape follows `00-lead.md` decisions 1–3: two shared decisions in `DeclarationModifierUtilities` (no new type), each consumer keeps its spec'd exceptions.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/DeclarationModifierUtilities.cs` | New public `GetDefaultAccessibility(MemberDeclarationSyntax)` (parent file level or namespace → `Internal`; interface or enum → `Public`; otherwise `Private`) and `IsExplicitInterfaceImplementation(MemberDeclarationSyntax)` (method, property/indexer/event via `BasePropertyDeclarationSyntax`, operator, conversion operator) | SHARED-CASING-004, SHARED-DOC-002, SHARED-DOC-009, SHARED-ORDACC-002, SHARED-ORDACC-004, RH2004-002..006 |
| `src/Reihitsu.Core/OrderingDeclarationUtilities.cs` | Private `IsExplicitInterfaceImplementation` removed; `GetOrderingAccessibilityGroup` calls both shared decisions and maps the default to its group (`Public`/`Internal`/`Private`); its `None` exceptions stay; summary updated (FC-031) | SHARED-ORDACC-002..006 |
| `src/Reihitsu.Analyzer/Core/NamingAccessibilityClassifier.cs` | Explicit check and the interface/private fallback replaced by the shared calls; the modifier mapping stays | SHARED-CASING-004 |
| `src/Reihitsu.Analyzer/Core/DocumentationAnalysisUtilities.cs` | `IsExplicitInterfaceImplementation` and `HasImplicitPrivateAccessibility` removed; `NeedsDocumentation` and `IsPurePrivateDeclaration` call the shared decisions; pure-private logic stays | SHARED-DOC-002, SHARED-DOC-009 |
| `src/Reihitsu.Analyzer/Rules/Design/RH2004AccessModifierMustBeDeclaredAnalyzer.cs` | Six explicit arms of `ShouldSkip` replaced by the shared check; partial, static-constructor, and interface-member skips stay | RH2004-002..004 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Design/RH2004AccessModifierMustBeDeclaredCodeFixProvider.cs` | Container switch replaced by `GetDefaultAccessibility` mapped through the existing `GetAccessibilityModifierKinds`; operator/conversion `public` stays | RH2004-006, RH2004-007 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8201InheritdocShouldBeUsedCodeFixProvider.cs` | Calls the Core explicit check; the now-unused `using Reihitsu.Analyzer.Core;` removed | RH8201-003 |

## Policy owners
- `rg -n "ExplicitInterfaceSpecifier" src --type cs`: owner `DeclarationModifierUtilities.IsExplicitInterfaceImplementation`. Remaining reads, left by decision (01-skeptic.md internal choices 3, 4): `DocumentationAnalysisUtilities.HasSyntaxLevelInheritance` (override-or-specifier shortcut), `RH4103MethodNameCasingAnalyzer` l. 48, `RH4102EventNameCasingAnalyzer` l. 59; plus `RH2001PrivateAutoPropertiesShouldNotBeUsedCodeFixProvider` l. 578 (a single-kind guard of the same sort as RH4102/RH4103, not named by the skeptic) and the formatter's `JoinedGapUtilities` l. 263 (layout of a specifier's separator, not the decision).
- `rg -n "Parent is InterfaceDeclarationSyntax|InterfaceDeclarationSyntax =>|CompilationUnitSyntax or BaseNamespaceDeclarationSyntax" src --type cs`: owner `DeclarationModifierUtilities.GetDefaultAccessibility`. Remaining: `RH2004AccessModifierMustBeDeclaredAnalyzer` l. 57 (the RH2004-004 interface-member skip, rule scope), `AttributeTargetUtilities` l. 519, `UsingDirectiveOrderingUtilities` l. 355, `CasingRenameSafetyUtilities` l. 803, `RH7002…Analyzer` l. 72 — none decides accessibility.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 7 files changed, 59 insertions(+), 83 deletions(-) (net −24). No new type; two new public members on `DeclarationModifierUtilities`, one `internal` member of `DocumentationAnalysisUtilities` removed.

## Deleted special cases
_N/A._

## Tests run
- `scripts/build.sh --configuration Debug`: Build succeeded, 0 warnings, 0 errors.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH8001NonPrivateClassesMustBeDocumentedAnalyzerTests|FullyQualifiedName~RH8021PrivateMethodsMustBeDocumentedAnalyzerTests|FullyQualifiedName~RH2004AccessModifierMustBeDeclaredAnalyzerTests|FullyQualifiedName~RH8201InheritdocShouldBeUsedInterfaceImplementationTests|FullyQualifiedName~RH4106PrivateFieldCasingAnalyzerTests|FullyQualifiedName~RH4111PrivatePropertyCasingAnalyzerTests"`: Passed 296, Failed 0 (the 15 new tests included; they were green before as characterizations).
- `scripts/test.sh --configuration Debug --project analyzer`: Passed 15339, Failed 0.
- `scripts/test.sh --configuration Debug --project core`: Passed 1013, Failed 0.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 282, Failed 0.
- `scripts/format.sh` over the seven files: formatted 0 of 7.

## Disputed tests or scope
_None._ Two new public members on an existing Core type, as decision 3 allows.

Unifying the copies changes the answer only in cells no valid input or consumer reaches, recorded so the auditor can check them:
- Naming on a field or property whose direct parent is a namespace or the compilation unit (only in code that does not compile, CS0116): now `Internal` (the language default) instead of `Private`.
- Documentation's implicit-private check for a parent that is neither a type, an enum, a namespace, nor the compilation unit (for example a detached node with no parent): now private instead of not private. No `MemberDeclarationSyntax` in a parsed tree has such a parent.
- Ordering's fallback would answer `Internal` for a namespace/file-level declaration; the ordering rules pass only members of a type (01-skeptic.md *Premise* 1).

## Architecture findings
_None._ The run's change is the fix of the FC-015 cause the issue names.

## Follow-up candidates
_None_ beyond those in `00-lead.md` (SHARED-CASING-004 wording).
