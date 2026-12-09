Role: auditor
Commit: a6eee44c54ec9f4a04d0ac701d1e871b851b4ebb
Verdict: pass, text cleanup

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of head a6eee44 against `origin/main` 09320fb (`git ls-remote origin refs/heads/main` = 09320fb7b67302809904de7f5e9638a221e073c9, an ancestor of HEAD). The checkout is the head SHA and the tree is clean. The diff matches the handovers: one production file (`RH2004AccessModifierMustBeDeclaredCodeFixProvider.cs`, +13/-9), one test file, `sdd/specs/analyzer/RH2004.md`, `sdd/specs/requirement-ids.txt`, the change doc, and `sdd/work/`. No source or test file changed after 218cc7f, and the tests (1e57cc1) were committed before the production change, so the expected values do not come from patched code (FC-035). `scripts/lane-check.sh behavior-change`: confirmed.

All three findings are spec text only (`RH2004.md`, and optionally `shared/code-fixes.md`). None of them reaches compiled behavior, diagnostics, or rule metadata. The code does what the maintainer's answers 1A to 4A decide.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `sdd/specs/analyzer/RH2004.md`, RH2004-007, first paragraph | FC-002 | – | PR-introduced | RH2004-007 says the fix MUST add `public` to "a reported operator declaration", with no `partial` qualifier. The code withholds the fix for any declaration that carries `partial` (`RegisterCodeFixesCoreAsync`), and RH2004-006 states that exclusion in its own coverage sentence. Constructed: `public struct S { partial static S operator -(S a) => a; }` is reported (CS0267 and CS0558 in the input), and `apply-fix.sh RH2004` gives `no-fix-offered` under LF and CRLF. The spec now claims a fix the code deliberately does not offer. The code is right: the input is rare and never compiles. The gap is not recorded as a decision (`sdd/policy.md`, *Code-fix coverage*: record the gap in the rule's spec). | Add the same qualifier RH2004-006 has ("and does not carry the `partial` modifier") to RH2004-007's condition. Text only. No test is needed, per the lead's decision 3. |
| 2 | low | `sdd/specs/analyzer/RH2004.md`, introduction line 14 and the non-goal "Whether the declared accessibility is the right one. The fix states the default; …" | FC-031 (spec text) | – | PR-introduced | Both sentences still say that the fix adds or states "the accessibility the declaration has by default". RH2004-007's own *Why* says an operator "has no default accessibility the fix could state", and the fix now writes `public` for operators. The spec contradicts itself. | Reword both to cover RH2004-007, for example "adds the default accessibility, or `public` for an operator or conversion operator (RH2004-007)". Text only. |
| 3 | low | `sdd/specs/shared/code-fixes.md`, SHARED-FIX-003 (unchanged), against RH2004-007's exception paragraph | – (two specs state the same rule differently) | – | PR-introduced | `sdd/README.md` line 62 says `shared/code-fixes.md` applies "to every rule and every code fix whether or not the rule's spec lists them". Its scope statement also keeps the conditions of SHARED-FIX-003 out of what each rule's spec decides. SHARED-FIX-003 still says, with no exception, that no fix may be offered whose result has a new compile error. RH2004-007 now grants itself that exception (maintainer answer 2A). Someone who reads SHARED-FIX-003 alone, as every code-fix audit does, finds RH2004 in violation. Decision 2 states the exception only in RH2004-007, on the grounds that "the shared spec has no per-rule exception list". But SHARED-FIX-003's bounded conditions already name rules: RH7310's `#endregion` removal under *Comment, directive, disabled, and literal text*, and examples for RH3001 and RH7103. So a precedent for naming a rule's exception exists. | Add one sentence to SHARED-FIX-003's bounded conditions, for example under a *Compile errors* bullet: a fix whose input has a compile error that no accessibility removes may trade it for the inconsistent-accessibility error, as RH2004-007 states. The lead may instead keep decision 2 and record why. Text only. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Keyword `public` vs. the container default (`CreateUpdatedDeclaration`) | The syntax kind of the declaration node alone (`OperatorDeclarationSyntax or ConversionOperatorDeclarationSyntax`). The node's `Parent` is no longer read for these two kinds. | The analyzer registers `SyntaxKind.OperatorDeclaration` and `SyntaxKind.ConversionOperatorDeclaration`. `ShouldSkip` removes the interface parent and `ExplicitInterfaceSpecifier`. `TryGetMemberDeclaration` accepts the same two types. RH2004-007 states the condition by syntax kind. | Same kinds on every side. Every operator that reaches the fix is reported by the analyzer and has no explicit interface specifier and no interface parent, so no shape gets `public` where the spec wants something else. The other side of the boundary (methods, including one named `op_Subtraction`, still get `private`) is pinned by `VerifyFixAddsPublicToOperatorsAndPrivateToMethodsBesideThem`. | holds |
| `partial` guard, which runs before the keyword choice (unchanged) | `memberDeclaration.Modifiers` | RH2004-006 coverage sentence ("does not carry the `partial` modifier"). RH2004-007 has no such qualifier. | Code and RH2004-006 agree. RH2004-007 does not. | finding #1 (spec text) |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which accessibility keyword the RH2004 fix writes | `rg -n "PrivateKeyword\|InternalKeyword\|AddAccessibilityModifier\(" src`: only `RH2004AccessModifierMustBeDeclaredCodeFixProvider.CreateUpdatedDeclaration` chooses a declaration's keyword. `RH2005FieldsMustBePrivateCodeFixProvider` always writes `private` on fields, which is a different decision. `RH7104PartialElementsMustDeclareAccessModifierCodeFixProvider.GetAccessibilityTokens` reads the symbol's declared accessibility and falls back to private/internal for partial types only, so it never reaches operators. `DeclarationModifierUtilities.GetAccessibilityModifierKinds` maps a known `Accessibility` and chooses no default. | one owner |
| Where the modifier is placed | `DeclarationModifierUtilities.AddAccessibilityModifier(s)` (unchanged). Callers: RH2004 fix and RH2005 fix. | one owner, unchanged |
| Which operator declarations take an accessibility modifier | Analyzer `ShouldSkip` (unchanged) and the fix's kind check, both by syntax kind | consistent (see Guard scope) |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The 17 new `VerifyFixAddsPublic…` methods (22 cases with the LF/CRLF rows) | RH2004-007: exact fixed text with `public` in every container, signature class, and modifier shape. The diagnostics come from markup. | Any other keyword, placement, trivia, or line ending in the fixed text. A diagnostic left after the fix. A second iteration that changes the text. A Fix All result that differs. | `VerifyOperatorFix` → `Verify(source, fixedSource, CompilerDiagnostics.None)` on `CSharpCodeFixVerifierTest`: exact string comparison, iterative convergence, Fix All in document, project, and solution scope, and the warning-wave check | adequate. `CompilerDiagnostics.None` is needed because a reported operator never compiles. The compile results the spec text states (CS0056/CS0057, CS0116/CS0562) are language facts the spec author checked with `compile-fixture.sh`, not fix outputs. |
| `VerifyFixAddsPublicToOperatorsAndPrivateToMethodsBesideThem` (LF, CRLF) | Both sides of the kind condition, plus Fix All over a mixed document | A method that gets `public`, or an operator that gets `private` | same | adequate (FC-003, FC-008) |
| Removed `VerifyFixAddsPrivateToOperator` | Characterization of the old `private` output, which used a `Contains` assertion | — | — | correctly replaced by an exact-text test |

## Failure classes dismissed
- FC-001, FC-002: traced above. The only gap is the spec qualifier in finding #1.
- FC-003: both sides of the kind check are tested, and so is the less-accessible boundary (`internal static class`).
- FC-004, FC-005, FC-019, FC-020, FC-021, and the *Trivia in a gap*, *Both sides of a removed token*, and *Documentation-comment ownership* matrices: no token is removed or joined. Placement goes through the unchanged shared helper, which methods pin. Constructed `#if`/`//` lines in front of the operator, a `/* lead */ static /* mid */` comment, and `[Obsolete] /* x */ implicit operator`: `apply-fix.sh` keeps every comment and directive in place under LF and CRLF, with only `public ` inserted.
- FC-006, FC-024: every container compiles with `public` except the less-accessible class, which the maintainer decided (2A). Constructed further members of that class: a `P[]` parameter and a `(P, int)` tuple parameter give CS0057, as the spec states. A constraint on the extension block's type parameter gives CS0703 on the block both before and after the fix, so the fix adds nothing there. A C# 14 `override void operator +=` with no accessibility gives `public override`, and CS0507 and CS9308 both go away. A `file` type in the signature or the container: the skeptic's boundary check found no new error.
- FC-007, FC-008: the verifier's convergence and Fix All runs cover them.
- FC-009: a registered action always inserts a keyword, because an operator that is reported has no accessibility modifier.
- FC-010 to FC-014, FC-028, FC-030, FC-038 to FC-043: the RH2004 fix does not call the formatter, no layout rule is involved, and no shape is declared.
- FC-015, FC-016: one owner (see Policy ownership). The sibling kinds (instance, `checked`, conversion, extension-block, namespace-level) are covered by the kind check and by tests.
- FC-017: see Assertion adequacy.
- FC-018, FC-036: no rename. FC-022, FC-023, FC-025, FC-026, FC-029, FC-045: no literal, identifier, expression-body change, token re-resolution, key/value layout, or type reading.
- FC-027 (*Parents of the handled node*): class, struct, record, record struct, union, a class nested in an interface, a static class, an extension block (static and instance with a `ref` receiver), a block-scoped namespace, a file-scoped namespace, and file level are all tested. An operator directly in an interface is not reported (RH2004-004).
- FC-031: the summary of `CreateUpdatedDeclaration` describes both branches. The spec text that still describes the old behavior is finding #2.
- FC-032: the cleaner's Release build and the implementer's runs were made on the production change that is still the head's code.
- FC-033, FC-034, FC-035, FC-037: tests come from the spec examples and were committed before the production change. LF and CRLF rows exist. No text-only claim is made.
- FC-044: no compiler result is modelled. Answer 2A removes the need to detect the less-accessible class.
- FC-046: the change adds one kind check per diagnostic and no walk.

## Visible output is decided
Every expected value the diff adds or changes is decided. `public` on every reported operator and conversion operator in every container follows answer 1A. The less-accessible signatures follow 2A. The block-scoped namespace, file-scoped namespace, and file-level cases follow 3A. The `private` on the methods beside the operators follows unchanged RH2004-006. Placement (`public readonly`, `public implicit`, `public` behind `///` and `[Obsolete]`) follows the placement sentence of RH2004-006/007. The title is unchanged under 4A. The rule page did not change.

## Architecture findings
_None._ The keyword is decided in one place. Finding #3 is two spec statements of one rule disagreeing, which is a documentation consistency issue, not a code structure issue.

## Hints
- RH2004-007's list of signature positions ("a parameter type, the return type, a type argument of either, or the receiver type") does not literally name an array element type (`P[]`) or a tuple element, both of which give CS0057. The cause the requirement states ("names a type that is less accessible than the operator becomes with `public`") covers them, so this is not a finding. If the spec author touches the paragraph for finding #3, "such as" in front of the list would make it read as examples.
- The rule page's *How to fix it* ("Add the default accessibility modifier for the declaration context, such as …") and the title "Add default access modifier" now describe operators loosely. Both were decided (the spec author's choice, which the lead accepted, and answer 4A). This is noted only so the PR's review notes can name it.

## Follow-up candidates
_None._

Fixtures: `/tmp/aud1435/partial`, `/tmp/aud1435/misc`, `/tmp/aud1435/acc` (outside the repository). Commands: `scripts/compile-fixture.sh /tmp/aud1435`, `scripts/compile-fixture.sh /tmp/aud1435/acc`, `scripts/apply-fix.sh RH2004 /tmp/aud1435` (over `partial` and `misc`, before `acc` existed), `scripts/lane-check.sh behavior-change`, all on a6eee44.
