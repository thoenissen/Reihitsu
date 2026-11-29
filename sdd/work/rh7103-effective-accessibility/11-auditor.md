Role: auditor
Commit: d986bfb9eccfb0473b42a7366dc765fd546b22c7
Verdict: pass, text cleanup

My prompt carried no intended fix, suspected cause, or hoped-for verdict. It named the issue, the slug, the SHAs, and the handovers to read.

## Scope

- Head: `d986bfb` (checked out, clean tree). Base: `origin/main` = `af11578c40985d76222a1bfc99dedb4eb8c5c6b7`, fetched again and an ancestor of the head. Full audit of the run.
- The diff matches the handovers. Production has 9 files under `src`, +96/-24: the Core helper `GetOrderingAccessibilityGroup`, `TryGetStaticOrderingAccessibilityGroup`, the private `IsExplicitInterfaceImplementation`, and the enum member `ExplicitInterfaceImplementation`; the RH7102, RH7103, and RH7109 analyzers and fixes and the RH7110 analyzer switch to them. There are 4 new test classes, 3 rewritten tests, 1 retagged test, and 2 deleted Core tests (decision 8). The specs, change doc, and 4 rule pages are as `04-spec-author.md` and `09-spec-author.md` describe. Nothing under `src` or `tests` changed after the implementer's `7e75c21` except the decision-8 deletion. `scripts/lane-check.sh behavior-change` reports `confirmed`.
- Issue thoenissen/Reihitsu#968 is the only issue. Its goals, as `00-lead.md` decisions 2 and 7 adjust them:
  - Default-accessibility grouping: addressed for all four rules (answer 1A).
  - Static constructor ordering: addressed (RH7103-009, RH7110-005).
  - Comparing it with `GetEffectiveAccessibilityGroupForReadonlyOrdering`: settled. The old helper is replaced by the one Core helper.
  - "PR says so": the lead's job at publishing.
- Executed (fixtures in `/tmp/claude-0/-home-user-Reihitsu/21bbfe78-459d-5cfc-b969-a42ed5799fc0/scratchpad/audit/`, outside the repository):
  - `scripts/apply-fix.sh RH7104 audit/rh7104`: both SHARED-ORDACC-006 examples give `fixed` under LF and CRLF (finding #1).
  - `scripts/apply-fix.sh RH7103 audit/rh7103`, five cells the tests do not pin: static constructor after an instance constructor in a struct (with a `///` comment on the static constructor), in a record with a primary constructor, and next to a destructor; an explicit implementation in an interface followed by a static method; a public static nested type after a modifier-less nested class in an interface. Each gives `fixed` in 1 iteration, or `no-diagnostic` where expected, under LF and CRLF. The doc comment moves with the static constructor.
  - `scripts/test.sh --project selfhosting --filter "Name~RH7102|Name~RH7103|Name~RH7109|Name~RH7110"`: 59 passed, 0 failed. The repository's own source raises none of the new diagnostics, so the CI self-hosting scan stays green for these rules.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `sdd/specs/shared/ordering-accessibility.md`, SHARED-ORDACC-006 *Why* (line 214); `sdd/changes/2026-11/ordering-effective-accessibility.md`, *Why* (line 30) | – | – | same requirement | The spec says that for a `partial` type without a modifier "no other rule asks the user to add the modifier, since RH2004 skips partial types". That is false. RH7104 (enabled, Fix All) reports every `partial` class, struct, interface, record, record struct, or union declaration without an accessibility modifier, nested ones included (RH7104-001). Its fix writes the type's accessibility (RH7104-004). On the two SHARED-ORDACC-006 examples, `apply-fix.sh RH7104` gives `fixed` and inserts `public` in front of `partial class N` (multi-part) and `private` (single-part). The change doc states only the RH2004 half, so it misleads by omission. The batch-2 output question that produced answer 3B (`03-skeptic.md`, output question 2) carried the same false premise: "no other rule points at the missing modifier". | Rewrite both sentences to name RH7104: the shape is reported by RH7104, whose fix states the accessibility, after which SHARED-ORDACC-001 applies. The decision itself still holds. 3B also rests on "A reports a public type as private". The corrected fact makes the shape rare by policy (it already violates RH7104), and that is the case `sdd/policy.md` lets a cheap refusal serve. The lead decides whether to tell the maintainer that the premise is corrected, and the PR should state the corrected fact. |
| 2 | low | `documentation/rules/RH7110.md` (*Scope*, last paragraph), `documentation/rules/RH7103.md` (*Description*), change doc §9 | – | – | PR-introduced | The new sentence "A member without an accessibility modifier counts with the accessibility it has by default: `private` in a class…" also covers static constructors and explicit interface implementations. RH7110 compares neither (RH7110-005). RH7103 compares explicit implementations only with each other (SHARED-ORDACC-004). Both are common: `static C()`, and `void IDisposable.Dispose()`. A reader of RH7110.md would expect `static C()` after `public C()` to count as a private constructor after a public one. The page sentence the change removed ("…are ignored") had covered both correctly. The pages also say "class, struct, or record" and leave out the union, which SHARED-ORDACC-002 and the analyzers include. | On RH7110.md, add that static constructors and explicit interface implementations are not compared. On RH7103.md, add that explicit interface implementations are compared only with each other. Name unions where the pages list the containers. All of this is behavior that answers 2A and 3A already decide, so no new output question arises. |

Why `pass, text cleanup`: both findings are confined to Markdown, a spec rationale, a change-doc paragraph, and two rule pages. None of them touches compiled code, a diagnostic, rule metadata, or a test expectation. Finding #1 does not move the decided output, because 3B stands on its other reason. Finding #2 changes pages to describe outputs the maintainer already decided.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Explicit interface implementation (SHARED-ORDACC-004) | `ExplicitInterfaceSpecifier` of method, `BasePropertyDeclarationSyntax` (property, indexer, event), operator, conversion operator | `DocumentationAnalysisUtilities.IsExplicitInterfaceImplementation` and `RH2004AccessModifierMustBeDeclaredAnalyzer.ShouldSkip`: the same six kinds. An event field cannot be an explicit implementation. | Same six kinds. Checked before the written accessibility, which only non-compiling code (CS0106) can carry. | holds |
| Default accessibility (SHARED-ORDACC-002, "directly contains") | `memberDeclaration.Parent is InterfaceDeclarationSyntax`, on the members of the analyzed `TypeDeclarationSyntax` | `NamingAccessibilityClassifier.GetEffectiveAccessibility` (same expression), `DocumentationAnalysisUtilities.HasImplicitPrivateAccessibility`, RH7104-004 default (interface → public, otherwise private) | Same boundary. A class nested in an interface is private on both sides (tested for RH7103 and RH7110, FC-002). | holds |
| No group: static constructor, extension block, `partial` type without modifier (SHARED-ORDACC-003/005/006) | Node kind plus the node's own `Modifiers` (`static`; `partial` on `BaseTypeDeclarationSyntax`), only after the written accessibility is `None` | The spec's three exceptions. RH7110 skips `None`. RH7103 skips `TryGet… == false`. A field never hits these, so RH7102 and RH7109 are unaffected. | Agree. A `partial` type that states its accessibility keeps it (tested both sides). | holds |
| RH7103 constructor group (RH7103-009) | Every `ConstructorDeclarationSyntax` → the one shared group | The analyzer's group key and the fix's `TryGetTargetMember` both call `TryGetStaticOrderingAccessibilityGroup`. The analyzer adds only non-const, non-static members with `true`, and the fix searches the same predicate. | One statement for analyzer and fix, so no `no-fix-offered` (FC-009). Probed in struct, record, and destructor cells. | holds |
| RH7110 skip | `None` or `ExplicitInterfaceImplementation` | RH7110-001 and RH7110-005. The ordinal `<` comparison only ever sees `File`..`Private`, whose relative order is unchanged by inserting the new member after `None`. | Agree | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Accessibility group of the ordering rules | `rg "GetAccessibilityGroup\b\|GetEffectiveAccessibilityGroupForReadonlyOrdering\|GetOrderingAccessibilityGroup\|TryGetStaticOrderingAccessibilityGroup"`: the only owner is `OrderingDeclarationUtilities.GetOrderingAccessibilityGroup`, which `TryGetStaticOrderingAccessibilityGroup` wraps for RH7103. `GetAccessibilityGroup` (written modifiers) is now only its building block, plus one Core test. `GetEffectiveAccessibilityGroupForReadonlyOrdering` is gone. Every caller of the four rules, analyzer and fix alike, reads the group from Core. | one owner; holds |
| Default accessibility of a modifier-less member | `OrderingDeclarationUtilities.GetOrderingAccessibilityGroup` (Core), `NamingAccessibilityClassifier.GetEffectiveAccessibility`, `DocumentationAnalysisUtilities.HasImplicitPrivateAccessibility`, `RH2004AccessModifierMustBeDeclaredCodeFixProvider`, `RH7104` fix | Several owners that agree today. Core cannot reference the Analyzer copies. Decision 6 makes consolidation a follow-up, already listed in `00-lead.md`. Not a finding. |
| Explicit-implementation detection | `OrderingDeclarationUtilities.IsExplicitInterfaceImplementation` (private, Core), `DocumentationAnalysisUtilities.IsExplicitInterfaceImplementation`, `RH2004…Analyzer.ShouldSkip`, `NamingAccessibilityClassifier` (property only, for its own purpose) | Same six kinds in all three general copies. Same follow-up as above. |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH7103 `FixMovesAStaticFieldWithoutModifierInFrontOfTheFirstPrivateInstanceField` (LF, CRLF) | The fix target is the first member of the new group (4A) | `_b` lands between `_x` and `_a` (old target) | `VerifyCodeFixWithEndOfLine`: exact output under both endings | adequate |
| RH7103 `FixMovesTheStaticConstructorInFrontOfTheFirstInstanceConstructor` | The static constructor moves in front of the first constructor of any accessibility | It lands in front of `C(string)` or `public C()` | `Verify(source, fixed)`: exact output, iterations, and Fix All | adequate (three or more elements, *Picking* matrix) |
| RH7103 `StaticConstructorAfterAnInstanceConstructorOfEachAccessibilityIsReportedAndFixed` (7 rows) | Accessibility does not split the constructor group | A row with no diagnostic | `Verify(source, fixed)` | adequate |
| RH7103/RH7110 `…ExtensionBlock…`, `…PartialType…` (both sides) | SHARED-ORDACC-005/006, and the non-partial and stated-accessibility counter-sides | A diagnostic on `Options`/`Cache`/`S`/`M`, or none on the counter-side | `Verify(source)`: exact diagnostic set | adequate (FC-003 both sides) |
| `AccessibilityModifierInAnExcludedBranchCountsAsAbsent` (4 rules) | The analyzed build decides the default, and the fix is withheld across the conditional group | No diagnostic without `DEBUG`, a diagnostic with it, or a fix offered | `VerifyNoCodeFixIsOffered` + `VerifyWithPreprocessorSymbols("DEBUG")` | adequate (FC-020) |
| RH7102/RH7103/RH7109/RH7110 `…InEveryClassLikeDeclaration`, `…InAUnion`, `…ClassNestedInAnInterface…` | *Parents* matrix: every container kind, and the "directly" boundary | A container that keeps the old group | `Verify(source)` exact | adequate |
| RH7103 `StaticMethodWithoutModifierAfterExplicitImplementationIsNotReported`, `StaticExplicitImplementationAfterInstanceExplicitImplementationIsReportedAndFixed` | 5A and batch-2 1A | Old diagnostic kept, or the static explicit one lost | `Verify` exact | adequate |
| Rewritten `PrivateConstantAfterFieldWithoutAccessibilityModifierIsReported`, `ImplicitAndPrivateClassFieldsAreOneGroup`, `MembersWithoutExplicitAccessibilityCountAsPrivate` | SHARED-ORDACC-002 for RH7102, RH7109, RH7110 | Not reported | `Verify` with fixed source / exact diagnostic | adequate. Their old assertions were untagged characterizations that the change doc §1, §5, and §6 supersede. |
| Fix All scenarios of the three new `BatchCodeFixTestsBase` classes | At least 2 diagnostics corrected in one document | Partial correction | base `GetFixAllScenario` | adequate |

Check 10, visible output: every changed or new expected value is covered by a recorded maintainer answer. Default grouping in four rules: 1A. Static constructor: 2A. Explicit implementations: 3A, batch-2 1A, and 5A. Extension block: batch-2 2A. Partial type: batch-2 3B. Moved fix target: batch-2 4A. All are recorded in the change doc's *Decisions* and in `00-lead.md`. The rule pages restate 1A and 2A; finding #2 concerns their accuracy, not their coverage. No expected value is undecided.

## Failure classes dismissed
- FC-004, FC-005, FC-019, FC-020 (gap), FC-021, and the *Trivia in a gap*, *Both sides of a removed token*, and *Documentation-comment ownership* matrices: the move code (`TypeMemberOrderingCodeFixProviderBase`, move safety) is unchanged; only the target choice changed. FC-020 where the change reaches it (a modifier in `#if` decides the group) is tested in all four rules. My probe confirms a `///` comment moves with a static constructor.
- FC-006, FC-022, FC-023, FC-025, FC-026, FC-029, FC-036, *Tokens that touch once elastic trivia is removed*: no node is built or renamed, and no literal or identifier is touched.
- FC-007: in every rule, the target has the moved member's accessibility. RH7110 skips static constructors and explicit implementations, so an RH7103 move raises no RH7110. The self-hosting scan is green.
- FC-008: Fix All is unchanged and follows the analyzer and the fix. The Fix All scenarios pass.
- FC-009: the analyzer and the fix share one predicate per rule (guard table).
- FC-010, FC-011, FC-012, FC-028, FC-030, FC-038 to FC-043: no formatter phase, formatter call, or precheck is involved.
- FC-013, FC-014: no formatter phase judges member order.
- FC-015, FC-016: see *Policy ownership*. Within the run's components there is one owner. The sibling copies in the Analyzer project agree and are a listed follow-up.
- FC-017, FC-033, FC-034, FC-035: the tests assert exact outputs and were written red before the implementation (`05-test-implementer.md`: 77 failing on the change's own difference).
- FC-018: no rename.
- FC-024: partial types, partial methods, explicit implementations, and static interface members are all covered by tests.
- FC-027 / *Parents of the handled node*: every container kind is tested. *Form* is irrelevant to a modifier-based group.
- *Picking the last element*: the fix-target tests use three or more elements; the one- and two-element cells are trivial or covered.
- FC-031: the changed summaries (`GetOrderingAccessibilityGroup`, `TryGetStaticOrderingAccessibilityGroup`, `OrderingAccessibilityGroup.None`, `.ExplicitInterfaceImplementation`) and the inline comments in RH7103 and RH7110 describe the new code. See the hint on the unchanged `GetAccessibilityGroup`.
- FC-032: no compiled change since the implementer's and cleaner's results. My self-hosting run is on the head.
- FC-037: no comment-only claim.
- FC-044: the default accessibility is read from syntax, which is exactly what C# uses. The one case where syntax does not show the compiler's answer, a split partial type, is refused by a cheap check (SHARED-ORDACC-006), not modelled.

## Architecture findings
_None._ The skeptic's analyzer/fix composition finding is resolved by decision 5: one Core helper per decision, called by both the analyzer and the fix. The Analyzer-project copies are decision 6's follow-up.

## Hints
- `OrderingDeclarationUtilities.GetAccessibilityGroup` (unchanged, public) still says "Gets the accessibility group of the declaration". It returns `None` for every member without a modifier. "Accessibility group" now means the SHARED-ORDACC group, so a future caller could pick this method instead of `GetOrderingAccessibilityGroup`, which is the drift the run removed. A summary that says "the group of the stated accessibility modifiers" would prevent that. Not FC-031, because the method did not change.
- The change doc's *Visible output changes* intro still says each "after" "is not built yet". It is built now. This is historical text in the change record.
- The four new test files have no UTF-8 BOM although `.editorconfig` sets `charset = utf-8-bom`. About 339 tracked `.cs` files lack it too, so nothing enforces it. The RH7110 analyzer gained a BOM in this diff, which matches `.editorconfig`.

## Follow-up candidates
_None_ beyond those already in `00-lead.md`.
