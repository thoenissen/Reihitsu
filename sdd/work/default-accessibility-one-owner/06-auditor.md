Role: auditor
Commit: 2e2349651c7cdd01c95d350222aa6f6c6670d46b
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so none was used.

## Scope

- This is a full audit of thoenissen/Reihitsu#2027 (`agent-filed`) in the bug-fix lane.
- Head: 2e2349651c7cdd01c95d350222aa6f6c6670d46b. The checkout is at this SHA, and the working tree is clean.
- Base: `origin/main` = 5d87933ddce1ac0b4652ecc0bfb894bd9fadb043. `git ls-remote origin refs/heads/main` returns the same SHA, and the base is an ancestor of the head, so it is merged.
- The diff is what handovers 01–05 describe:
  - 7 production files: `DeclarationModifierUtilities`, `OrderingDeclarationUtilities`, `NamingAccessibilityClassifier`, `DocumentationAnalysisUtilities`, the RH2004 analyzer, the RH2004 fix, and the RH8201 fix.
  - 6 test files with the 15 characterization tests listed in 02.
  - The run's `sdd/work/` files.
  - There is no spec, change doc, or rule page in the diff.
- State: consistent.
- Lane: every changed path is `src/**` production, `tests/**`, or `sdd/work/**` text, and there is no change doc. That classifies as bug-fix, which matches the claim. I did not run `lane-check.sh`, because the classification is direct from the table in `scripts/README.md`.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7104PartialElementsMustDeclareAccessModifierCodeFixProvider.cs:62` and `:76-85` (`GetAccessibilityTokens`); remark on `src/Reihitsu.Core/DeclarationModifierUtilities.cs:53-56` (`GetAccessibilityModifierKinds` `<returns>`) | FC-015, FC-016 | – | same requirement | **A fifth statement of the default-accessibility rule survives outside Core.** The issue goal the lead kept says each decision is written once, in `Reihitsu.Core`, and the new `GetDefaultAccessibility` summary calls itself "the single default-accessibility policy". The RH7104 fix still states the rule a second time: `accessibilityModifiers = isNestedType ? [PrivateKeyword] : [InternalKeyword]`, where `isNestedType` is `typeDeclaration.Parent is TypeDeclarationSyntax`. It disagrees with the shared decision, and with RH7104-004, for a type nested in an interface: it gives `private`, where RH7104-004 and `GetDefaultAccessibility` give `public`. **No output is wrong today.** The branch only runs when `GetDeclaredSymbol` returns null or `DeclaredAccessibility` is `NotApplicable`, and neither happens for a type declaration in a parsed document. A source named type always gets Internal, Private, or Public. So this is a duplicated policy, not confirmed corruption. The skeptic's enumeration (01 *Premise*) and the implementer's `rg` (03 *Policy owners*, which searched for `Parent is InterfaceDeclarationSyntax`, not `Parent is TypeDeclarationSyntax`) both missed it. The `<returns>` remark of `GetAccessibilityModifierKinds` ("leaves the fallback to the caller, which knows whether a nested default (private) or a namespace-level default (internal) applies") describes this copy as the intended design. | Replace the fallback with `DeclarationModifierUtilities.GetAccessibilityModifierKinds(DeclarationModifierUtilities.GetDefaultAccessibility(typeDeclaration))` and drop the `isNestedType` parameter. Then point the `GetAccessibilityModifierKinds` remark at `GetDefaultAccessibility`. No output changes and no test can reach the branch (`sdd/policy.md`, *Supported inputs*). Alternatively, the lead files this as a follow-up and narrows the summary's "single policy" claim. |
| 2 | high | `tests/Reihitsu.Analyzer.Test/Naming/RH4111PrivatePropertyCasingAnalyzerTests.cs`: `PropertyWithoutAccessibilityModifierInUnionIsReportedAsPrivate` and `PropertyWithoutAccessibilityModifierInExtensionBlockIsReportedAsPrivate` | FC-017 (check 10) | – | undecided output | **The diff adds two expected diagnostics that nothing decides.** Both tests assert an RH4111 diagnostic: `int {\|RH4111:count\|} => 1;` in `public union U(int, string)`, and `int {\|RH4111:length\|} => s.Length;` in an extension block. SHARED-CASING-004 puts a member without an accessibility modifier into the private group only "in a class, struct, or record". RH4111-001 defers to that requirement. No maintainer answer covers these cases, and the two tests carry no `[Requirement]` (02 says so). Under `squad/maintainer.md`, *What reaches the maintainer*, neither expected value is resolved. The output is unchanged by the run: it is the behavior shipped on `main` (01 fixtures) and the C# default. It also matches what SHARED-DOC-002 and SHARED-ORDACC-002 state for union and extension-block members. So nothing is wrong, but nothing decides it either. | Resolve it in one of two ways. (a) The lead asks it as an output question. (b) Since the behavior is the shipped one and does not look wrong, the spec author clarifies SHARED-CASING-004's "no accessibility modifier" line to name record struct, union, and extension block as SHARED-DOC-002 does. This is the follow-up candidate already in `00-lead.md`, pulled into the run as a clarification, which the bug-fix lane allows. Then both tests take `[Requirement("SHARED-CASING-004")]`. |

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Default accessibility, `DeclarationModifierUtilities.GetDefaultAccessibility` | Kind of `memberDeclaration.Parent`: `CompilationUnitSyntax` or `BaseNamespaceDeclarationSyntax` gives Internal; `InterfaceDeclarationSyntax` or `EnumDeclarationSyntax` gives Public; anything else gives Private | The removed copies (naming: interface Public, else Private; documentation: interface false, `TypeDeclarationSyntax` true, else false; RH2004 fix: CU/namespace internal, interface public, else private; ordering: interface Public, else Private); RH7104 fix fallback (`Parent is TypeDeclarationSyntax`) | Same span (direct parent) everywhere. Answers agree on every parent a caller passes: members of class, struct, record, record struct, union, extension block, and interface; types at file level and in block and file-scoped namespaces (documentation, RH2004). Answers differ only for parents no caller passes: a field or property directly in a namespace (CS0116, naming); a parent that is neither a type, an enum, a namespace, nor a CU (documentation); namespace level (ordering, whose callers iterate `typeDeclaration.Members` only — checked in RH7102, RH7103, RH7109, RH7110). For an enum parent, documentation gives false both before and after. The RH7104 fallback disagrees for an interface parent and is unreachable (#1). | holds for every reachable input; #1 for the surviving copy |
| Explicit interface implementation, `DeclarationModifierUtilities.IsExplicitInterfaceImplementation` | Method, `BasePropertyDeclarationSyntax` (property, indexer, event), operator, and conversion operator with `ExplicitInterfaceSpecifier != null` | Removed copies in `DocumentationAnalysisUtilities` and `OrderingDeclarationUtilities` (same six kinds); the RH2004 analyzer's six arms; the naming check (property only) | The six kinds are identical. Naming now also treats explicit methods, indexers, events, and operators as no-group, but its only callers are RH4106–RH4109 (`FieldDeclaration`) and RH4111–RH4114 (`PropertyDeclaration`), so nothing changes. | agrees |
| RH2004 `ShouldSkip` final switch | Partial method gives true; static constructor gives true; otherwise the shared explicit check | Former arms: partial method, static constructor, the six explicit kinds, `_ => false` | A non-partial method or a non-static constructor falls to the default arm, and for a constructor the explicit check gives false. The result is equivalent for every kind. | agrees |
| RH2004 fix accessibility | An operator or conversion operator gives Public before the default is consulted; otherwise `GetDefaultAccessibility` mapped through `GetAccessibilityModifierKinds` (a single keyword for Public, Internal, or Private) | Former switch, and `AddAccessibilityModifier`, which is `AddAccessibilityModifiers([kind])` | The precedence is kept and the insertion helper is identical. An enum parent is unreachable, because RH2004 registers no enum members. | agrees |
| Ordering fallback mapping | Explicit gives the ExplicitInterfaceImplementation group; a stated accessibility gives its group; extension block, static constructor, and partial type give None; then the default mapped Public→Public, Internal→Internal, else Private | SHARED-ORDACC-002..006 | The Internal arm only serves namespace-level declarations, which no ordering rule passes. | agrees |
| Documentation `IsPurePrivateDeclaration` default | No accessibility keyword, then `GetDefaultAccessibility == Private` | Removed `HasImplicitPrivateAccessibility` | Same as the first row. Enum members reach `MatchesAccessibilityGroup(EnumMemberDeclarationSyntax, …)`, which decides by the enum, so the general path never sees an enum member (RH8013, RH8014). | agrees |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Default accessibility of a declaration without a modifier | `DeclarationModifierUtilities.GetDefaultAccessibility` (`src/Reihitsu.Core/DeclarationModifierUtilities.cs:82`), called by `NamingAccessibilityClassifier.GetEffectiveAccessibility`, `DocumentationAnalysisUtilities.IsPurePrivateDeclaration`, `RH2004AccessModifierMustBeDeclaredCodeFixProvider.CreateUpdatedDeclaration`, and `OrderingDeclarationUtilities.GetOrderingAccessibilityGroup`. The second owner is `RH7104PartialElementsMustDeclareAccessModifierCodeFixProvider.GetAccessibilityTokens` (fallback). Not owners: the RH2004 analyzer's interface-member skip (rule scope, RH2004-004); `NestedTypeAnalyzerHelper.IsNestedType` and `TypesOrganizedWithRegionsAnalyzerBase` (nesting, not accessibility); `ExcludedCodeUtilities:162` (semantic `DeclaredAccessibility`). The formatter and CLI hold no copy (`rg` for accessibility keywords is empty). | finding #1 |
| Explicit interface implementation check | `DeclarationModifierUtilities.IsExplicitInterfaceImplementation` (`:98`), called by naming, documentation (`NeedsDocumentation`), RH2004, RH8201, and ordering. Remaining reads: `DocumentationAnalysisUtilities.HasSyntaxLevelInheritance` (`:564`, an override-or-specifier shortcut in front of the semantic `OverridesOrImplementsMember`; a different decision, left by 00-lead decision 1 and skeptic internal choice 3); the single-kind guards RH4102 `:59`, RH4103 `:48`, and RH2001 fix `:578`; formatter `JoinedGapUtilities` (layout). | one owner; the remaining reads are single-kind guards or a different decision, recorded in 01 and 03 |
| Accessibility group of a stated modifier (naming folding) | `NamingAccessibilityClassifier` (SHARED-CASING-004) and `OrderingDeclarationUtilities.GetAccessibilityGroup` (SHARED-ORDACC-001). These are two rules that specify different groupings on purpose. | not one policy; no finding |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH2004 `VerifyFixAddsInternalToTypesInFileScopedNamespace` | A file-scoped namespace parent gives `internal` for 7 type and delegate kinds, and a member of the class gets `private` | A namespace branch lost or reordered would write `private` or `public`; the exact fixed text and 8 diagnostic locations are compared | `Verify(source, fixedSource, diagnostics)` (batch base, Fix All scenario of the class) | adequate |
| RH8001 `VerifyDiagnosticForClassWithoutModifierAtFileLevel` / `…InBlockNamespace` | Top-level class with no modifier is non-private (CU and block-namespace parents) | A CU or namespace parent mapped to Private would drop the RH8001 diagnostic | `Verify(source, expected)` | adequate (RH8002 pins the private side already) |
| RH8021 `VerifyDiagnosticForImplicitlyPrivateMethodOfClassNestedInInterface` | Member of a class nested in an interface is private; the interface's own member is not reported | An interface check on an ancestor instead of the direct parent would drop `#0`; a private default for the interface member would add a diagnostic on `Run` | `Verify(source, expected)` | adequate (both sides of the boundary) |
| RH8201 five `VerifyDiagnosticForExplicit{Property,Indexer,Event,Operator,ConversionOperator}ImplementationWhenInterfaceListIsConditional` | An explicit implementation of each kind gets the fix despite `#if` in the file (RH8201-003) | If the shared explicit check missed a kind, `IsImplicitImplementationWithConditionalInterfaces` would fall through to `HasConditionalInterfaces` = true and withhold the fix, so the exact fixed text would not be produced | `Verify(source, fixedSource, expected)` | adequate |
| RH4106 `FieldWithoutAccessibilityModifierBelongsToThePrivateGroupInRecordStruct`, `FieldsWithoutAccessibilityModifierBelongToThePrivateGroupInTypesNestedInInterfaces` | Private default in record struct and in types nested one or two levels in an interface; an interface static field is not private | Missing `{\|RH4106:…\|}` or an extra diagnostic on `static int a` | `Verify(source)` with markup (diagnostics only, exact set) | adequate |
| RH4111 `…InRecordStruct`, `…InClassesNestedInInterfaces` | As above, for properties | Same | `Verify(source)` | adequate |
| RH4111 `…InUnionIsReportedAsPrivate`, `…InExtensionBlockIsReportedAsPrivate` | Private default in a union and in an extension block, next to a `public` member that is not reported | A missing or extra diagnostic | `Verify(source)` | strong enough, but the expected value is undecided (#2) |

All 15 are characterizations, written and green on the unchanged tree (02), so their expected values were not taken from patched code (FC-035).

## Failure classes dismissed

- **FC-001, FC-002:** the shared predicates inspect the same span (the direct parent, or the declaration's own specifier) as every copy they replace. See *Guard scope*. No qualifier of a requirement was dropped: "directly contains" is `Parent`.
- **FC-003:** each consumer's boundary has both sides pinned. Interface member vs nested-type member is pinned in RH8021, RH4106, and RH4111 (new) and RH8001 l. 301 (existing). Namespace vs type member is pinned in RH2004 (new and existing) and RH8001/RH8002. Explicit vs implicit is pinned by the existing RH8201 implicit-withheld tests next to the new explicit ones.
- **FC-004, FC-005, FC-019, FC-020, FC-021** (trivia matrices): no rewrite changed. The RH2004 fix calls the same `AddAccessibilityModifiers` that `AddAccessibilityModifier` delegated to, and RH8201's trivia handling is untouched.
- **FC-006, FC-022, FC-023, FC-025, FC-026, FC-027, FC-029:**
  - The only rewrite that changed is the RH2004 fix, and only how it computes the keyword. The keyword is identical per input (*Guard scope*), so FC-006 does not reach it.
  - No literal, identifier, expression-bodied form, list position, or layout decision is involved.
  - *Parents of the handled node* was walked as the parent dispatch in *Guard scope*.
- **FC-024:** partial types and members, explicit implementations, static interface members, and `file` types were traced. The partial and static-constructor skips and the None arms stay in their consumers, and `file` stays in `IsPurePrivateDeclaration`'s keyword check. Explicit kinds are covered in *Guard scope*.
- **FC-007, FC-008, FC-009, FC-018, FC-030, FC-043:** offering and Fix All are unchanged, and no rename or formatter call is involved.
- **FC-010 – FC-014, FC-028, FC-038 – FC-042:** no formatter, precheck, or unsupported-shape change.
- **FC-015, FC-016:** checked; this is finding #1.
- **FC-017:** see *Assertion adequacy*.
- **FC-031:** the changed summaries are accurate: `GetOrderingAccessibilityGroup`, the RH2004 `CreateUpdatedDeclaration`, and `IsPurePrivateDeclaration`. The stale remark on `GetAccessibilityModifierKinds` (not a changed method) is part of #1.
- **FC-032:** no compiled change after the roles' runs. The cleaner built 876fa10; later commits are handovers plus the merge of `main`, and the lead reports the post-merge Release build green.
- **FC-033, FC-034:** there is no reported bug to reproduce.
- **FC-035:** see above.
- **FC-036:** no rename.
- **FC-037:** no comment-only claim.
- **FC-044:** both shared predicates are cheap syntax checks of the declaration and its parent. Neither models a compiler result.
- **FC-045:** no type reading.
- **FC-046:** both predicates do O(1) work per declaration and add no walks.

## Architecture findings

_None beyond #1._ The run's change is the fix of the issue's own FC-015 cause.

#1 is the same structure, one rule stated in more than one place, in a component the skeptic's enumeration did not name. It concerns a dead fallback, so refusing or narrowing it is the lead's call under `findings.md`, *Architecture findings*.

## Hints

- The `EnumDeclarationSyntax` arm of `GetDefaultAccessibility` is reached by no caller. Enum members go through the enum overload of `MatchesAccessibilityGroup`, and no other consumer receives an enum member. It states the language default correctly and keeps the documentation answer for an enum parent unchanged, so it is harmless.
- The two new public Core members have no direct test in `tests/Reihitsu.Core.Test/DeclarationModifierUtilitiesTests.cs`. Every reachable branch is pinned through consumer tests (*Assertion adequacy* and the existing pins in 01). No repository rule requires a direct test.
- `HasSyntaxLevelInheritance` keeps a four-kind explicit-specifier read without operators. For compiling code the difference is masked by the semantic `OverridesOrImplementsMember`. It was left by recorded decision.

## Follow-up candidates

- SHARED-CASING-004 wording (record struct, union, extension block). This is already in `00-lead.md`; it becomes the run's own work if #2 is resolved by option (b).
- If the lead does not take #1 into the run: the RH7104 fix's dead `isNestedType` fallback restates the default-accessibility rule, and disagrees with RH7104-004 for a type nested in an interface. Its structural cause is one rule stated in more than one place (FC-015).
