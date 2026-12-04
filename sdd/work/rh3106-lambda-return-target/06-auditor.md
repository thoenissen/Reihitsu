Role: auditor
Commit: bd94ea862e149ce20fe462ee9e8e90abb5d43e53
Verdict: pass

My prompt carried no intended fix or hoped-for verdict. The issue text carries a prescribed solution (reuse the code fix's outcome-based check in the analyzer). I audited the change against RH3106-001/002/003 and the catalog, not against that suggestion.

## Scope

Full audit. Head `bd94ea862e149ce20fe462ee9e8e90abb5d43e53` (the checkout, clean tree). Base `origin/main` = `293d967ba23ce4befdb0f239fa1401436529cc73`, equal to `git ls-remote origin refs/heads/main` and an ancestor of the head. The diff matches the handovers: production changes are in `RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer.cs` (a first check in `TakesNaturalType` and a rewritten summary), `RH3106UnnecessaryDelegateParenthesesShouldBeRemovedCodeFixProvider.cs` (`KeepsMeaningAsync` now calls the shared member), and `RewriteBindingUtilities.cs` (new public `BindsAsBeforeWithSameConvertedType`): 3 files, +31/-6. Tests are one new class, `RH3106UnnecessaryDelegateParenthesesShouldBeRemovedLambdaReturnTests.cs`. Everything else is `sdd/work/`. `scripts/lane-check.sh bug-fix` gives `confirmed — claimed bug-fix, diff needs bug-fix`.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._

### Check notes

1. **Against the specs.** The first check in `TakesNaturalType` returns "does not take its natural type" exactly when the code around the anonymous method binds as before without the list and the method converts to the same type. Without a list, `delegate { }` has no natural type, so that outcome is possible only when the type came from a target. That makes the check a sufficient condition for RH3106-001's report. It is also the code fix's offering condition (same helper, same binding root), so it can never report a position RH3106-003 excludes: every natural-type position of RH3106-003 fails the removal (its *Why*: "its position rules the change out"), and the 232 RH3106 tests, spec examples included, pass per the implementer and the cleaner. Every row of the issue and every failing member of the skeptic's matrix is tagged and tested. The issue's "Done when" is met: there is a test per family (conditional, switch arm, lambda return, array element, non-array consumer), a Fix All scenario, and CS8917 negatives. Lead decision 2 dropped the stale `var`/`new[]` claim, and those cells are kept as boundary tests.
   Sampled beyond the skeptic's matrix, with `scripts/compile-fixture.sh` (all compile) and `scripts/apply-fix.sh RH3106` under LF and CRLF, fixtures in `/tmp/rh3106au*` (deleted afterwards):
   - fixed, binding kept: the implementer's suggested cell `Run(b ? () => delegate () { } : fs)` with `Run(object)` and `Run(Func<Action<int>>)`; the same with `Run(object)` + `Run(Func<Action>)`, with `Run(Func<Action>)` + `Run(Func<Action<int>>)`, and with `Run(Func<Action>, int)` + `Run(Func<Action<int>>, long)`; a `dynamic` target; a custom delegate type `delegate Action D();` as the other branch; `Func<Func<int>>` with `delegate () { return 1; }`; a `this(…)` constructor initializer and a primary-constructor base argument (both `object` parameters); an `async` lambda against `Func<Task<Action>>`; the class inside a lambda's block body; a three-arm switch with two lambda arms (2 iterations); and an outer anonymous method with a list in a conditional with a `(Func<Action>)null` branch (3 diagnostics, fixed).
   - fixed in the first list only: `var f = () => { if (b) return delegate () { }; return delegate () { }; };` — the second list is no longer reported once the first is gone, the same pattern RH3106-003 states for two anonymous methods in an implicitly typed array.
   - `Id2(delegate () { }, a)` with `T Id2<T>(T, T)`: fixed.
   - `Run(b ? () => delegate () { } : null)` with `Run(Func<Action>)` + `Run(Func<Action<int>>)`: reported, no fix offered (RH3106-002).
   - not reported, correctly, because the target is not a delegate type: `object x = b ? () => delegate () { } : fo;` with `Func<object> fo`, and `object x = b ? () => delegate () { } : (b ? fs : fo);`.
2. **Failure classes.** See below. The classes that reach the change, FC-003, FC-008, FC-016, FC-027, FC-033, FC-034, and FC-044, were traced or constructed. They hold.
3. **Classes.** No defect was confirmed. The skeptic's class (sibling-typed conditional or switch around an anonymous function) is closed by its cause: once a sibling pins a delegate type, removing the list cannot change the enclosing expression's type, so the removal always binds as before. The first check then decides the whole class and the probe is never reached for it. I could not construct a member where the sibling supplies the target and the removal changes a binding (attempts listed under check 1).
4. **Guard scope.** See the table.
5. **Policy ownership.** See the table.
6. **Assertion adequacy.** See the table.
7. **Code quality.** The new Core member is a two-line composition of `BindsAsBefore` plus a converted-type comparison. It removes the copy the narrow fix had added (lead decision 3). The analyzer's extra speculative binding runs only for anonymous methods with an empty list (`HasUnnecessaryParentheses` checks `Parameters.Count: 0` first). In the common reported case it returns before the array check and the probe. Naming and XML docs are adequate.
8. **Comments.** The `TakesNaturalType` summary describes the new order: outcome without the list first, then the array case, then the probe. `KeepsMeaningAsync`'s inline comment still matches. The new Core summary matches its body. There is no `TODO`, no commented-out code, and no tracker number in `src` or `tests` (`git diff … | rg "#[0-9]{3,}|TODO"` is empty).
9. **Scope.** Only RH3106's analyzer, its code fix, their shared Core helper, one test class, and `sdd/work/` changed. The lane check confirms bug-fix.
10. **Visible output is decided.** Every expected value in the new class is demanded by an unchanged requirement. The reports and fixes come from RH3106-003 (a conditional or switch with a delegate-typed other branch or arm, and a lambda return whose delegate type is its target) and from RH3106-001 for `??`. The fixes being offered comes from RH3106-002 (the binding is kept). The five negatives come from RH3106-003: the target is not a delegate type when the other branch is `null`, `throw`, a method group, or a lambda, so the anonymous method takes its natural type, and SHARED-DIAG-011 agrees because removal gives CS8917. No rule page or existing test changed. `00-lead.md` records no maintainer answers, and none is needed.
11. **Cost of special cases.** Nothing is added for a rare class. `TakesNaturalTypeInImplicitlyTypedArray` stays. It decides the opposite direction (the probe rejects a position where the method really takes its natural type), which the first check cannot answer, so it is not made redundant. No shape is declared unsupported, so FC-042 does not apply.
12. **Structure.** Lead decisions 1 and 3 already resolved the run's two structural causes. No new one was found.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Analyzer: the anonymous method does not take its natural type when the code binds as before without the list with the same converted type (`TakesNaturalType`, first check) | The binding root from `RewriteBindingUtilities.GetBindingRoot` (the innermost non-block statement, initializer, expression body, constructor initializer, or primary-constructor base type around the outermost anonymous function below the member), with the anonymous method replaced by `node.WithParameterList(null)` | Code fix `KeepsMeaningAsync`: the same `BindsAsBeforeWithSameConvertedType` over the same binding root, with `BuildNodeWithoutList(node)` | Same span and same predicate. The replacements differ only in trivia, which does not affect binding, and a comment or directive inside the list withholds the fix separately (SHARED-PARENS-003) | holds |
| Analyzer: implicitly typed array element (`TakesNaturalTypeInImplicitlyTypedArray`) and probe | Unchanged: the array creation and its element, then the probe over the same binding root | — (decides the inputs the first check leaves undecided) | Order changed only: it now runs after the first check. Any input the first check reports is one the fix keeps meaning for, so moving it ahead cannot hide a natural-type position (check 1) | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| "Binds as before with the same converted type" | `rg -n "BindsAsBefore\|ConvertedType\)" src`: only `RewriteBindingUtilities.BindsAsBeforeWithSameConvertedType` (`src/Reihitsu.Core/RewriteBindingUtilities.cs:96`). It is called by `RH3106…Analyzer.TakesNaturalType` (line 73) and `RH3106…CodeFixProvider.KeepsMeaningAsync` (line 63). The probe's comparison at analyzer line 96 answers a different question (does the probe type follow) | one owner |
| Speculative natural-type decisions in other rules | `rg -ln "NaturalType\|GetSpeculative\|TryGetSpeculativeSemanticModel" src`: RH3005 fix, RH3101, RH3105 (not about anonymous-method targets), RH3106, Core | no second owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| 36 `…IsReportedAndFixed` failing-member tests (c01 … h06, from the skeptic's matrix) | RH3106 reports the list at `()` and the fix gives exactly `delegate { }`, and the fixed code compiles with no remaining diagnostic | No diagnostic, a different location, different fixed text, a compile error in the fixed state, or a remaining diagnostic | `Verify(source, fixedSource)` (Roslyn code-fix verifier: exact text, compiler diagnostics of the fixed state, convergence) | adequate |
| `…UnderEachLineEnding` (c01 and h06) | Same, byte-exact under LF and CRLF | Line-ending drift | `VerifyCodeFixWithEndOfLine` ×2, plus `Assert.AreEqual` on the raw fix result | adequate (FC-033) |
| 29 boundary `…IsReportedAndFixed` (c02 … d10) | Shapes already reported keep their report and fix | A regression of the first check or of the order change | `Verify` | adequate (FC-003) |
| 5 `…IsNotReported` negatives (g03, g04, g06, f08, both branches) | No report where removal gives CS8917 | Any RH3106 diagnostic | `Verify(source)` | adequate (FC-003, SHARED-DIAG-011) |
| `FixAllCorrectsEveryDiagnostic` (inherited, `GetFixAllScenario`) | 3 diagnostics (outer and nested conditional, switch arm) all removed in one Fix All | Fewer diagnostics, or a list left behind under stale positions | `BatchCodeFixTestsBase` | adequate (FC-008) |

## Failure classes dismissed
- FC-001, FC-002: the new guard has no qualifier and no narrowed span. It reads the binding outcome over the same root the code fix uses (Guard scope).
- FC-004, FC-005, FC-019, FC-020, FC-021 and the matrices *Both sides of a removed token* and *Trivia in a gap*: the rewrite (`RemoveList`, `BuildNodeWithoutList`) is unchanged and does not depend on position. Trivia withholding is pinned by `CommentInsideTheParameterListIsReportedWithoutACodeFix`, `DirectiveInsideTheParameterListIsReportedWithoutACodeFix`, `CommentInFrontOfTheParameterListDoesNotWithholdTheFix`, and `FixAllLeavesAParameterListWithACommentInsideReported`.
- FC-006, FC-022 to FC-026, FC-036, FC-018: no rewrite of literals, identifiers, members, or names. Removing the list is kept only where binding is unchanged (RH3106-002), and that is unchanged.
- FC-007: one-pass convergence is checked by `Verify` in every fixed test, and by `apply-fix.sh` on the audit fixtures (all converge).
- FC-009, FC-030: the fix's offering condition is unchanged in substance (now through the shared member). The fix touches only the list.
- FC-010 to FC-014, FC-028, FC-029, FC-038 to FC-043: no formatter phase, precheck, or CLI path is involved. `rg RH3106 src/Reihitsu.Formatter` is empty, and no shape is declared.
- FC-015: one owner (Policy ownership).
- FC-017: helpers are exact-text and two-ending (Assertion adequacy).
- FC-031, FC-037: comments match the code (check 8). No text-only claim is made.
- FC-032: the cleaner's Release build and RH3106 run are on 4570659, after the last production commit 0a62917. Later commits are handovers only.
- FC-035: the tests (970ed65) predate the production change (0322792), and the test implementer recorded 38 failures before it.
- *Documentation-comment ownership*, *Tokens that touch once elastic trivia is removed*, *Picking the last element*, *Tab width*: no declaration, `SyntaxFactory`-built token pair, positional pick, or column is involved.

## Architecture findings
_None._ Decision 1 (outcome before stand-in, by the cause) and decision 3 (one owner for the check shared by analyzer and fix) are in the tree as recorded.

## Hints
- The probe path (FC-044) still decides every input whose removal does not bind as before. Its stand-in can still retype a sibling-typed enclosing expression. I found no failing input there: every overload cell I built around a conditional (see check 1) was either decided by the first check or reported without a fix, as RH3106-002 requires. This is an observation, not a finding.
- `RewriteBindingUtilities.BindsAsBeforeWithSameConvertedType` is a new public Core member with no direct test in `tests/Reihitsu.Core.Test/RewriteBindingUtilitiesTests.cs`. Its two callers' 232 RH3106 tests cover its behavior, and no repository rule requires a direct test. Not a finding.

## Follow-up candidates
_None._
