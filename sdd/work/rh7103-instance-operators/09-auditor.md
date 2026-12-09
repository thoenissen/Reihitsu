Role: auditor
Commit: 5bb3e68e2ef13142b36d76781a6f2a2f6dafc68e
Verdict: pass

## Scope

Full audit. Head 5bb3e68 (checkout verified, tree clean). Base `origin/main` 2e9d7afdbb64ab0aeb10f1073c9c1ab786c5ce45, fetched again and matching the prompt; it is an ancestor of the head, so it is merged. Issue thoenissen/Reihitsu#2072, lane behavior-change.

The diff is what the handovers describe:
- production: `src/Reihitsu.Core/OrderingDeclarationUtilities.cs`, `IsStatic` only, with the operator branch removed and the summary updated;
- tests: the new `RH7103StaticElementsMustAppearBeforeInstanceElementsOperatorTests` and one data-driven Core test;
- the change doc `sdd/changes/2026-12/rh7103-instance-operators.md`;
- `sdd/specs/analyzer/RH7103.md`;
- `sdd/work/`.

`scripts/lane-check.sh behavior-change` reports `confirmed`.

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

I trusted the cleaner's Release build and the focused results of the test roles: RH7103 filter 250/250, Core `OrderingDeclarationUtilitiesTests` 25/25, architecture 282/282. I re-ran no test.

Extra evidence: I ran `scripts/apply-fix.sh RH7103 /tmp/audit-rh7103/fx` over 9 fixtures I wrote, each compiled first with `scripts/compile-fixture.sh`. The result was 14 fixed, 2 no-fix-offered, 2 no-diagnostic, and 0 not-converged, invalid-result, or line-ending-drift. Per fixture:
- struct with an instance `++` and a static `+`: fixed in one iteration under LF and CRLF.
- interface with `void operator +=` and a `static abstract` `+`: fixed in one iteration.
- explicit `I<C>` implementations: fixed in one iteration.
- record with a `checked ++`/`++` pair and a static `checked --`/`--` pair: fixed in two iterations, written order kept.
- abstract class with `abstract +=`, `virtual -=`, and a static `+`: fixed in one iteration.
- class with `///`, `//`, and `/* */` comments on both operators: fixed in one iteration. Every comment and doc comment moved with its own operator.
- a `#if DEBUG` method between the instance and the static operator: no fix offered (SHARED-ORDER-008).
- the operators in two different top-level regions: no diagnostic (RH7103-004).
- a static conversion operator between the instance operator and the static operator: fixed in one iteration. The conversion operator was not touched.

These fixtures back the change doc's claim that the fix moves the operator in a struct, an interface, and an explicit interface implementation. The tests pin only the report for those three containers.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| – | – | – | – | – | – | none | – |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Is a member static for RH7103 (`OrderingDeclarationUtilities.IsStatic`) | the member's own modifier list (`DeclarationModifierUtilities.GetModifiers`), for every kind; the operator-kind exemption is removed | The analyzer (`RH7103…Analyzer.OnTypeDeclaration`, line 72) and the fix's `TryGetTargetMember` (lines 40, 58) both call the same helper. There is no private copy. | Same span on both sides. The analyzer reports and the fix finds a target for exactly the same members. The `#if`-split `static` is read as the analyzed build parses it on both sides. | holds |
| Move guard (`ChangesMemberOrder`: `HasInitializer && IsStatic`, `IsLayoutField`) | `IsStatic` and the member kind | `HasInitializer` and `IsLayoutField` return false for anything that is not a field, an event field, or a property, whatever `IsStatic` returns | No outcome changes for operators. Every other kind is unchanged. | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whether a member counts as static for member ordering | `rg -n "IsStatic\b\|IsStatic\(" src`: the only owner is `OrderingDeclarationUtilities.IsStatic`. Its consumers are the RH7103 analyzer, the RH7103 code fix, and `ChangesMemberOrder`/`IsLayoutField` in the same class. `rg -n StaticKeyword` over the Organization rules and fixes and over Core finds no other copy: RH7109 reads `static` on fields only, `GetOrderingAccessibilityGroup` reads it on static constructors only, and `UsingDirectiveOrderingUtilities` and `ModifierOrderingUtilities` deal with `using static` and modifier rank. The formatter and the CLI do not reference the helper. | one owner |
| The statement "operators are always static" | `rg -i "always static\|operators are static\|operator.*static"` over `sdd/specs` and `documentation`: no stale statement remains. RH3106 and RH8203 already speak of C# 14 instance operators. `documentation/rules/RH7103.md` names no member kind. | one statement |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| Report-only tests in `…OperatorTests`: class, struct, interface, explicit `+`, explicit `--`, CS0558 binary, CS0558 conversion, record, record struct, union, `++` on both sides, abstract/virtual/override/sealed, readonly, extern, interface default body, extension `++` | The exact set of RH7103 and compiler diagnostics on the input | A missing or extra RH7103 or a wrong location. Before the fix, 26 tests failed "expected N actual 0" (04). After the fix, the two interface markups that were missing failed (05). So the helper does falsify. | `Verify(source)`, exact diagnostic set | adequate |
| Negative tests: `PublicStaticOperatorAfterAnInstanceExplicitOperatorImplementationIsNotReported`, `StaticOperatorInFrontOfTheInstanceOperatorAndOtherKindsAfterItAreNotReported`, `StaticOperatorAfterAnInstanceMethodIsNotReported` | No RH7103 on the other side of the accessibility, position, and kind boundaries | Any RH7103 reported | `Verify(source)` | adequate (FC-003 on both sides) |
| `StaticOperatorsAfterAnInstanceCompoundAssignmentOperatorAreMovedInTheirWrittenOrder`, `StaticOperatorIsMovedInFrontOfABinaryOperatorWithoutStatic`, `StaticConversionOperatorIsMovedInFrontOfAConversionOperatorWithoutStatic` | Exact fixed text. The fixed state keeps only the CS0558 diagnostic. The fix converges within the diagnostic count. | A different text, a leftover RH7103, or a new diagnostic | `Verify(source, fixed)` through the code-fix verifier (iterative and Fix All) | adequate |
| `StaticOperatorIsMovedInFrontOfTheFirstInstanceOperator`, `StaticOperatorOfAnExtensionBlockIsMovedInFrontOfTheInstanceOperator` (LF, CRLF) | Exact fixed text, line endings included, both through the verifier and on the raw `ApplyCodeFixAsync` result | Line-ending drift or a different text | `VerifyCodeFixWithEndOfLine` | adequate (FC-017, FC-033) |
| `StaticOperatorWhoseStaticModifierAnIfSplitsIsReportedWithoutFix` (LF, CRLF) | Without `DEBUG`: reported, and no action is registered. With `DEBUG`: no RH7103, and only CS0558. | A fix offered, or a report in the `DEBUG` build | `VerifyNoCodeFixIsOffered`, `VerifyWithPreprocessorSymbols` | adequate |
| `FixAllCorrectsEveryDiagnostic` (`checked` scenario of RH7103-008) | One Fix All iteration gives exactly the written order | Another order, or more than one iteration | `BatchCodeFixTestsBase`, `NumberOfFixAllIterations = 1` | adequate (FC-008) |
| `OrderingDeclarationUtilitiesTests.IsStaticOfAnOperatorFollowsTheStaticModifier` (6 rows) | `IsStatic` follows the modifier for operators and conversion operators | A wrong boolean. The 4 rows without `static` failed before the change (04), which also proves they parse as operator nodes, although the helper's type argument is only `BaseMethodDeclarationSyntax`. | direct call | adequate |

## Failure classes dismissed

- FC-001, FC-002: the guard got wider, not narrower. The qualifier "carries `static`" is the predicate itself (see *Guard scope*).
- FC-003: both sides are tested: accessibility (explicit vs public), position (static in front of the instance operator), and kind (method; conversion operator vs operator).
- FC-004, FC-005, FC-019, FC-020, FC-021, and the matrices *Trivia in a gap*, *Both sides of a removed token*, *A directive in the span an ordering fix moves*, and *Documentation-comment ownership*: the change does not touch the move, the trivia that travels, or `OrderingMoveSafety`, and no token is removed. The one new path is a directive inside an operator's modifier list, read now for the first time. It is tested. Fixture 06 (comments and doc comments travel with their operator) and fixture 07 (`#if` in the crossed span, no fix) confirm the generic move on operators.
- FC-006, FC-022, FC-023, FC-045, and the matrices *Tokens that touch once elastic trivia is removed* and *Converted type and declared type*: no node is built, no literal or identifier is rewritten, and no type is read.
- FC-007, FC-008, FC-009: tested, and the fixtures confirm 1 to 2 iterations, as many as there are diagnostics. A moved public operator stays in its accessibility group and top-level region, so no other ordering rule is newly triggered. RH7110 sees a public member move forward among public members.
- FC-010, FC-011, FC-012, FC-028, FC-029, FC-038 to FC-043, and the tab-width matrix: no formatter phase, no node-level formatting, and no unsupported shape is involved. The fix delegates no layout here.
- FC-013, FC-014: RH7103 is an order rule, and the formatter does not judge member order (SHARED-DIAG-010). No formatter phase reorders members.
- FC-015, FC-016: one owner (see *Policy ownership*). The sibling kind `ConversionOperatorDeclarationSyntax` changed in the same edit and is tested.
- FC-018, FC-036: no rename.
- FC-024: explicit interface implementations, `static abstract` interface members, and an interface default body are tested. Partial operators do not compile in the shipped language version (`10-partial.cs`: CS1519), so they are not a member.
- FC-025: expression-bodied and block-bodied operators both appear in the tests.
- FC-026: `++` on both sides is tested.
- FC-027 and the matrix *Parents of the handled node*: every container the analyzer registers is tested — class, struct, interface, record, record struct, union, and extension block. A nested type's members are analyzed per type declaration, without change.
- FC-030: the fix moves members and does not format.
- FC-031: the `IsStatic` summary describes the new code. The analyzer's and the fix's comments name no member kind.
- FC-032: no formatter change. The results come after the last compiled change (44e9441). Later commits touch only `sdd/work`.
- FC-033, FC-034: the issue's exact shape is `StaticOperatorIsMovedInFrontOfTheFirstInstanceOperator`, under LF and CRLF.
- FC-035: the expected values come from the spec examples and were written before the implementation (26 + 4 failing on bdba855).
- FC-037: not a text-only claim.
- FC-044: the guard reads the written `static` modifier, the syntax fact the rule decides on. It models no computed result.
- FC-046 and *Cost on the analyzer path*: no walk was added. A per-member check was removed.
- *Picking the last element*: the target pick (the first matching instance member) is unchanged. The Fix All scenario has two instance operators in the group and moves both statics in front of the first one.

## Architecture findings

_None._

## Hints

- The `IsStatic` summary gives C# 14 instance compound-assignment, increment, and decrement operators as the reason the modifier decides. Conversion operators and CS0558 operators follow the same rule because of the maintainer's answer 2B1, not because of that reason. The summary is not wrong, because it states that the modifier decides for every kind. This does not block, and it is confined to a comment.

## Follow-up candidates

_None_ beyond the RH7110-005 `Why:` candidate already in `00-lead.md`.
