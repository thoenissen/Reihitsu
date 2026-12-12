Role: auditor
Commit: 7ed22980f773bb35cd91e55e8d2c60498e9dd50d
Verdict: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so none was used. It only named the findings under repair (#1, #2).

## Scope

- Repair round 1. This audits the repair delta against 2e2349651c7cdd01c95d350222aa6f6c6670d46b, the SHA of the first audit (06-auditor.md).
- Head: 7ed22980f773bb35cd91e55e8d2c60498e9dd50d. The checkout is at this SHA.
- Base: `origin/main` = c20d397cb3fdd79185fb73ca0b17ef0b1540c224. `git ls-remote origin refs/heads/main` returns the same SHA, and it is an ancestor of the head, so it is merged.
- What the merge brought in: `documentation/rules/RH5102.md`, `sdd/specs/analyzer/RH5102.md`, and a squad note. None of them is in the run's diff against c20d397, and none touches a component the run changes.
- The repair diff (2e23496..HEAD, apart from the merge) is what handovers 07–11 describe:
  - `RH7104PartialElementsMustDeclareAccessModifierCodeFixProvider.cs`: the fallback goes through the Core decision, and the parameter changed (07).
  - The `<returns>` remark of `DeclarationModifierUtilities.GetAccessibilityModifierKinds` (07).
  - SHARED-CASING-004 clarified, with a new RH4111 example (08).
  - Two `[Requirement]` tags on RH4111 tests (09).
  - Handovers and `00-lead.md`.
- The scope did not grow. The repair stays in the RH7104 fix, its Core helper, one shared casing requirement, and the tags of one test class. It changes no spec outside SHARED-CASING-004, no rule page, and no expected test value. A full audit is not needed.
- Lane: the run's diff against c20d397 is `src/**` production, `tests/**`, `sdd/specs/**` (a clarification, which counts as text), and `sdd/work/**`. There is no change doc, so the lane is bug-fix, which matches the claim.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| none | | | | | | | |

Status of the previous findings:

- **#1 — closed.**
  - `GetAccessibilityTokens` no longer states the rule itself. When the symbol gives no accessibility, its fallback is `GetAccessibilityModifierKinds(GetDefaultAccessibility(typeDeclaration))`.
  - The `isNestedType` parameter and its `Parent is TypeDeclarationSyntax` read are gone.
  - The `GetAccessibilityModifierKinds` remark now points at `GetDefaultAccessibility` instead of describing a fallback on the caller's side.
  - For a type nested in an interface, the fallback now gives `public`, which is what RH7104-004 states.
  - The only other answer that changed is for a parent that is neither a type declaration, a namespace, nor a compilation unit: it was `internal` and is now `private`. No parsed type declaration has such a parent.
  - The branch remains unreachable for a type declaration in a parsed document, because `GetDeclaredSymbol` gives a source named type `Internal`, `Private`, or `Public`. So no output changes.
  - A wider `rg` (see *Policy ownership*) found no other copy of the decision.
- **#2 — closed.**
  - SHARED-CASING-004 now puts a property without an accessibility modifier into the private group for record struct, union, and extension block, as well as class, struct, and record. It defines "directly contains" as the parent node and pins both sides of that boundary.
  - So the expected diagnostics of `PropertyWithoutAccessibilityModifierInUnionIsReportedAsPrivate` and `…InExtensionBlockIsReportedAsPrivate` are now demanded by a requirement. Both tests carry `[Requirement("SHARED-CASING-004")]` and `[Requirement("RH4111-001")]`.
  - The edit is a clarification in the sense of `sdd/README.md`: it writes down behavior that exists.
    - The output is the one `main` ships, and the run did not change it.
    - It is the C# default.
    - It agrees with SHARED-DOC-002 and SHARED-ORDACC-002.
  - It also does not look wrong, so it is not an open question under `squad/maintainer.md`. Check 10 holds.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH7104 fix: which keyword to write when the symbol gives no accessibility | `typeDeclaration.Parent` through `GetDefaultAccessibility`: a compilation unit or a namespace gives `internal`; an interface gives `public`; anything else gives `private`. The enum arm cannot hold a type. | RH7104-004 says top-level `internal`, nested in a class, struct, record, record struct, or union `private`, and nested in an interface `public`. The removed predicate was `Parent is TypeDeclarationSyntax`, giving `private` or else `internal`. | Both use the same span (the direct parent). The answer agrees with RH7104-004 on every parent it names. It now also agrees for an interface parent, where the removed predicate gave `private`. It differs from the removed predicate only for a parent outside those kinds, which no parsed type declaration has. | agrees |
| RH7104 fix: precedence of the declared accessibility over the default | `GetAccessibilityModifierKinds(DeclaredAccessibility)` decides first, and the default is used only when that result is empty. | RH7104-004: "the accessibility that another declaration of the type states, or, when no declaration states one, the accessibility the type has by default" | This is unchanged by the repair. The symbol carries the accessibility of the whole type, which covers both clauses. | agrees |
| SHARED-CASING-004: group of a member without a modifier (spec, not code) | The spec text: the declaration's parent node | `NamingAccessibilityClassifier.GetEffectiveAccessibility` → `GetDefaultAccessibility` (the direct parent) | The spec's "directly contains" is now the predicate's span, so the qualifier became an explicit condition (FC-002). The nested-in-interface boundary is pinned on both sides by the RH4106 and RH4111 tests from 02. | agrees |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Default accessibility of a declaration without a modifier | **The one owner:** `DeclarationModifierUtilities.GetDefaultAccessibility` (`src/Reihitsu.Core/DeclarationModifierUtilities.cs:82`).<br><br>**Its callers:**<br>- `NamingAccessibilityClassifier:52`<br>- `DocumentationAnalysisUtilities:726`<br>- `OrderingDeclarationUtilities:119`<br>- the RH2004 fix `:60`<br>- the RH7104 fix `:83` (new)<br><br>**Searches run:**<br>- `rg "Parent is (Interface\|Class\|Struct\|Record\|Type\|BaseType)DeclarationSyntax\|Parent\.IsKind(...)\|Parent is (CompilationUnit\|BaseNamespace\|Namespace\|FileScopedNamespace)" src`<br>- `rg "SyntaxKind\.(Private\|Internal)Keyword\]\|Token(SyntaxKind\.(Private\|Internal)Keyword\|\? Accessibility\.\|=> Accessibility\.(Private\|Internal\|Public)\|: Accessibility\.(Private\|Internal)" src`<br><br>**Remaining hits, none of which decides a default:**<br>- `FieldDeclarationSplitTransform:54` (which containers allow a field split)<br>- `NestedTypeAnalyzerHelper:38`, `TypesOrganizedWithRegionsAnalyzerBase:109` (nesting)<br>- `NonOverrideMembersShouldNotBePlacedInOverrideRegionsAnalyzerBase:97` (region lookup)<br>- `OrderingDeclarationUtilities:235` (finds the member of a type)<br>- RH5204 `:189` and `PrecheckPhase.RegionInsideMember:77` (layout and precheck)<br>- the RH2004 analyzer `:57` (the interface-member scope of RH2004-004)<br>- `ExcludedCodeUtilities:162` and RH2001 `:139` (semantic `DeclaredAccessibility`)<br>- `NamingAccessibilityClassifier:38` (maps a stated `protected internal`)<br>- the RH2004 fix `:59` (the operator exception, RH2004-specific) | one owner |
| Accessibility keywords for an `Accessibility` value | `DeclarationModifierUtilities.GetAccessibilityModifierKinds`, called by the RH2004 and RH7104 fixes | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH4111 `PropertyWithoutAccessibilityModifierInUnionIsReportedAsPrivate` (tags only) | A property without a modifier in a union is in the private group; a `public` sibling is not | A missing diagnostic on `count`, or an extra one on `Total` | `Verify(source)` with markup (the exact set of diagnostics) | adequate; the expected value is now demanded by SHARED-CASING-004 |
| RH4111 `PropertyWithoutAccessibilityModifierInExtensionBlockIsReportedAsPrivate` (tags only) | The same, in an extension block | A missing diagnostic on `length`, or an extra one on `Size` | `Verify(source)` | adequate; the expected value is now demanded by SHARED-CASING-004 |

- The repair adds no test and changes no assertion.
- The RH7104 fallback has no test, and none can reach it from a parsed document (`sdd/policy.md`, *Supported inputs*). So no test is required.
- The existing RH7104 tests pin the reachable path: the implementer ran them and they passed, 21 of 21 (07). The cleaner ran them again after the repair, together with the RH4111 tests (43 passed, 10).

## Failure classes dismissed

- **FC-001, FC-002, FC-003:** see *Guard scope*. The RH7104 fallback now inspects the same span as the shared decision. The spec's "directly contains" became an explicit condition and is pinned on both sides.
- **FC-015, FC-016:** checked with the wider `rg` in *Policy ownership*. There is one owner, and no sibling copy remains.
- **FC-004, FC-005, FC-019, FC-020, FC-021**, and the matrices *Trivia in a gap*, *Both sides of a removed token*, and *Documentation-comment ownership*: the RH7104 rewrite is unchanged. It still calls `CreateAccessibilityTokens` with the first modifier's leading trivia. Only the source of the keyword list changed, in an unreachable branch.
- **FC-006, FC-024:** the RH7104 fix still writes the keyword the symbol states on every reachable input. That covers partial types, `file` types (not reported, RH7104-002), and types nested in an interface (the symbol gives `Public`).
- **FC-007, FC-008, FC-009, FC-018, FC-030, FC-043:** registration, Fix All, and formatting of the fix are unchanged.
- **FC-010 – FC-014, FC-028, FC-038 – FC-042:** no formatter, precheck, or unsupported-shape change.
- **FC-017:** see *Assertion adequacy*.
- **FC-022, FC-023, FC-025 – FC-027, FC-029, FC-036, FC-045:** no literal, identifier, expression body, list position, layout, rename, or type reading is involved.
- **FC-031:**
  - The RH7104 `GetAccessibilityTokens` summary and parameters describe the new code.
  - The `GetAccessibilityModifierKinds` remark describes the shared fallback.
  - The `GetDefaultAccessibility` summary ("the single default-accessibility policy") is now true.
  - `rg "nested default|namespace-level default|isNestedType"` over `src` and `tests` is empty.
  - Neither changed file holds a `TODO` or a tracker reference.
- **FC-032:**
  - The last compiled change is 451122f.
  - The cleaner built the tree at beba3ae, which contains it, and the Release build had no warnings.
  - Later commits are handovers, the spec text, and the merge of `main`. The merge only touches RH5102 text and a squad note, so nothing compiled changed after that build.
- **FC-033 – FC-035:** there is no bug reproduction. The two tagged tests are characterizations written against the unchanged tree (02).
- **FC-037:** the only comment-only claim, the Core remark, sits in a commit that also changes compiled code. The claim is not made to justify skipping a run.
- **FC-044:** the fallback reads the declared symbol first, which is the compiler's own result, and uses the syntax default only when there is none.
- **FC-046:** the fallback is O(1).

## Architecture findings

_None._ The repair removed the second statement of the default-accessibility rule that #1 found. The decision now has one owner.

## Hints

- `documentation/rules/RH4111.md:12` says the rule "includes class, record, and struct properties whose `private` accessibility is implicit". It does not name a union or an extension block, which SHARED-CASING-004 now names. The page says "includes", so it is not wrong, and the spec checker judged that no rule page is affected (11). The page could be aligned with the spec when it is next edited.
- Carried over from 06: the `EnumDeclarationSyntax` arm of `GetDefaultAccessibility` is reached by no caller, and the two Core members have no direct unit test. Neither changed.

## Follow-up candidates

_None._
