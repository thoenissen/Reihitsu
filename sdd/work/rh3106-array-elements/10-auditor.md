Role: auditor
Commit: df40bf7
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of the whole diff. Head `df40bf7db23601bf2d1dca297dac27133fdad413` (checked out, clean tree). Base `origin/main` `2857c2008c8e34ed450bd5358e9509e772325873`; `git fetch` confirms that SHA, and it is an ancestor of the head. The diff is what the handovers describe:

- one production file, `src/Reihitsu.Analyzer/Rules/Clarity/RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer.cs` (+110/-1);
- the moved and rewritten tests: the old class loses the array block, and there is a new class, `RH3106UnnecessaryDelegateParenthesesShouldBeRemovedArrayElementTests`;
- `sdd/specs/analyzer/RH3106.md` (RH3106-003);
- the change doc `sdd/changes/2026-11/rh3106-array-elements.md`;
- the handovers.

Issue thoenissen/Reihitsu#1602 was read through `00-lead.md` and the handovers. I did not re-run the cleaner's build or the roles' focused test runs.

How I checked it: static tracing, then `scripts/compile-fixture.sh` and `scripts/apply-fix.sh RH3106` on fixtures in the scratchpad (since deleted). Each fixture ran on the head and on a detached worktree at the base (since removed), under LF and CRLF. The two line endings agreed in every fixture.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer.cs`, `TakesNaturalTypeInImplicitlyTypedArray` and `GetImplicitlyTypedArrayCreation` | FC-001, FC-044, FC-016 | – | PR-introduced | See *Finding 1* below the table. | See *Finding 1* below the table. |

### Finding 1

**What goes wrong.** `GetImplicitlyTypedArrayCreation` passes the anonymous method's position on through a conditional branch, a switch arm, and a function's return. `TakesNaturalTypeInImplicitlyTypedArray` then decides on the array's element type without the list. That type stands in for whether the anonymous method keeps a delegate type. But a conditional or switch with a delegate-typed other branch, or a lambda whose return type is declared or fixed by another `return`, gives the anonymous method a delegate type of its own. The array can still have a non-delegate element type: `object`, `System.Delegate`, or an interface such as `ICloneable`. In that case the method returns `true` before the probe runs, so the list goes unreported, although removing it compiles.

On the base, each failing member below is reported and fixed: `apply-fix` gives `fixed (1 action(s), 1 iteration(s))`, and the result compiles. On the head each one is `no-diagnostic`. This breaks RH3106-003, which is unchanged in this respect: "a conditional expression with another branch and a switch expression with another arm … whose type is a delegate type take that delegate type … MUST then be reported", and the lambda "whose return type the lambda declares … is reported". It is also a visible change that neither the change doc nor answers 1A–3A cover.

Failing members, in `void M(bool b, int i, Action s, Delegate d, ICloneable k)`:
- `var x = new[] { b ? delegate () { } : s, new object() };`
- the same with `d` instead of `new object()`
- the same with `k` instead of `new object()`
- `var x = new[] { (b ? delegate () { } : s), new object() };`
- `object o = new[] { b ? delegate () { } : s, new object() }[0];`
- `var x = new[] { i switch { 0 => delegate () { }, _ => s }, new object() };`
- `var x = new[] { Action () => delegate () { }, new object() };`
- the same with `d`
- `var x = new[] { () => { if (b) { return s; } return delegate () { }; }, new object() };`
- `var x = new[] { () => b ? delegate () { } : s, new object() };`

Members that hold (same output on base and head):
- `new[] { b ? delegate () { } : s }`: the element type is `Action`, so the existing probe runs, and the list is reported and fixed.
- `new[] { () => delegate () { }, new object() }`, `new[] { b ? delegate () { } : null, new object() }`, and `new[] { i switch { _ => delegate () { } }, new object() }`: no diagnostic on either.
- `new[] { b ? () => delegate () { } : fs, new object() }` with `Func<Action> fs`: no diagnostic on either.

**Suggested change.** Decide on the binder's result for the element the anonymous method stands in, not only on the array's element type. Bind the direct array element alone, as a speculative expression without the anonymous method's list. When that element has a delegate type, return `false` and leave the decision to the existing probe; otherwise check the array as now. This is one more binder call, not a model.

Alternative for the conditional and switch members only: delete those two cases from the walk. They serve no compiling input:
- `new[] { b ? delegate () { } : null }` and `new[] { i switch { _ => delegate () { } } }` are CS0826;
- every compiling conditional or switch element either has a delegate-typed branch, which must be reported, or is target-typed to a non-delegate element type, which the probe already decides.

The lambda members still need the binder check.

Add one test per failing member family (conditional, switch, declared return, other `return`), each reported and fixed with an `object` or `System.Delegate` sibling. Next to them, add the `null`-branch boundary, which stays not reported (FC-003).

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Not reported: an element of an implicitly typed array that keeps no delegate type without the list (`TakesNaturalTypeInImplicitlyTypedArray`) | The element type of the whole implicitly typed array creation, bound alone with the list removed. `GetImplicitlyTypedArrayCreation` reaches it through parentheses, a conditional branch, a switch arm, a lambda's expression body, and a `return` of the innermost anonymous function | The code fix's `KeepsMeaningAsync` → `RewriteBindingUtilities.BindsAsBefore`, which binds the binding root with the list removed and requires no new error and the same converted type for the anonymous method | Disagree. The guard reads the array's element type, a wider span than the decision, which is whether the anonymous method keeps a delegate type. A conditional, a switch, or a typed lambda between the method and the element supplies a delegate type that the array's `object`, `Delegate`, or interface element type hides | Finding 1 |
| Walk end: `InitializerExpressionSyntax` of kind `ArrayInitializerExpression`, followed up through nested array initializers to an `ImplicitArrayCreationExpressionSyntax` parent | The initializer chain only | RH3106-003: an element of `new[]` or `new[,]`; `new Action[]`, `new Action[,]`, and `Action[] a = { … }` stay with RH3106-001 | Agree. Traced: an explicit or declaration initializer returns `null`, so the probe runs; an inner `new[]` stops at the inner creation, which is right, because an implicit array is never target-typed | ok |
| Walk through `return` | Innermost `AnonymousFunctionExpressionSyntax`, local function, member, or accessor | RH3106-003, returned-function item | Agree. A local function or member ends the walk | ok |
| Speculative binding position (`arrayCreation.SpanStart`) | The enclosing binder at that position | Real binding of the array | Agree. Probed inside a `Select` lambda, a `Task.Run` lambda, a typed `Func<Action, Action[]>` lambda, a query `select`, a generic-argument lambda, a local function, an anonymous method with a parameter, a constructor initializer, and a field initializer: each kept its report and fix, as on the base | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| The element type of an implicitly typed array without the list | `rg "ImplicitArrayCreationExpressionSyntax\|GetSpeculativeTypeInfo" src` outside the formatter: only `RH3106…Analyzer.cs:110/122/177`. RH6022 (spacing) uses the node kind for layout only | One owner |
| Fix availability (rebinding without the list) | `RewriteBindingUtilities.BindsAsBefore` (`src/Reihitsu.Core/RewriteBindingUtilities.cs:43`), used by the RH3106 analyzer probe and the code fix `KeepsMeaningAsync` | Unchanged, one owner. The analyzer's `node.WithParameterList(null)` (line 109) repeats the fix's rewrite (`RH3106…CodeFixProvider.cs:48`) for binding only. It is one call and holds no policy |
| `EmptyParenthesesAnalyzerBase<T>` | RH3106 and RH3107 | Not changed |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The 50 not-reported tests of `RH3106…ArrayElementTests` (uses, positions, siblings, nesting, returned functions, rank, multi-line, the issue's examples) | No RH3106 diagnostic, and the fixture compiles | Any RH3106 report, or a compiler error in the fixture | `Verify(source)`, exact diagnostics (none) | adequate |
| The 12 reported-and-fixed tests (lambda, method group, custom delegate, `Action` sibling, typed targets, generic argument, q02, `null` + delegate, the two-anonymous-method pairs incl. q04) | Exact diagnostic locations; the fixed source, iterated to no remaining diagnostic; Fix All on the original document | A missing or extra report, a different fix result, or a diagnostic left in the fixed state | `Verify(source, fixedSource)` | adequate |
| `GetFixAllScenario` | Four diagnostics in one document are fixed in one Fix All | A diagnostic is not fixed, or the result differs | `BatchCodeFixTestsBase` | adequate |
| (missing) A delegate-typed branch, arm, or declared return inside an element of an array with a non-delegate element type | Reported and fixed | — | — | Missing. Part of finding 1 |

## Failure classes dismissed

- FC-002: the qualifier "none of whose other elements gives the array a delegate type" is an explicit binder condition. Finding 1 is a different qualifier, "the anonymous method keeps a delegate type", and is reported there.
- FC-003: both sides of "another element gives a delegate type" are pinned: `null`, `default`, `Delegate`, and overloaded `O` against a lambda, a method group, `Action`, and a custom delegate, plus the three-element pair. The side finding 1 misses is in finding 1.
- FC-004, FC-005, FC-019, FC-020, FC-021, and the "Both sides of a removed token" and "Trivia in a gap" matrices: the fix's rewrite and its trivia handling are unchanged. The analyzer's speculative rewrite never reaches the document.
- FC-006, FC-022–FC-026, FC-036: no new rewrite. Literals, identifiers, `partial`, and member kinds are not touched.
- FC-007, FC-008: the reported cells converge. The two-anonymous-method pairs (`var u`, q04, the spec pair) and Fix All run through `Verify(source, fixedSource)`, and the second list is not reported once the first is gone.
- FC-009, FC-030, FC-043: the code fix is unchanged and registers nothing new.
- FC-010–FC-014, FC-028, FC-029, FC-038–FC-042: the formatter is not involved. RH3106 is not a layout rule, and no shape is declared.
- FC-015: one owner (*Policy ownership*).
- FC-017: adequate (*Assertion adequacy*), apart from the missing test in finding 1.
- FC-018: not a naming fix.
- FC-027 and the "Parents of the handled node" matrix: the parent axis (p01–p16, p22–p24, p27, the uses block) and the nesting axis (parentheses, inner `new[]`, `new Action[][]`, p10, p28, rank) are tested. The form axis has a multi-line test. The binding position inside lambdas, queries, and constructor or field initializers holds (*Guard scope*). The failing nesting members are in finding 1.
- FC-031: the summaries of `TakesNaturalType`, `TakesNaturalTypeInImplicitlyTypedArray`, and `GetImplicitlyTypedArrayCreation` describe the new code. Their premise that the array's element type decides is the defect of finding 1, not a stale comment.
- FC-032: no formatter change.
- FC-033: no trivia or line-ending dependence; LF and CRLF agreed in every probe.
- FC-034: the issue's four examples are tested literally (`04-test-implementer.md`).
- FC-035: the expected values come from the spec and the answers. The not-reported tests failed on the unchanged code.
- FC-037: not a text-only change.
- "Picking the last element" matrix: RH3106 picks no element by position.
- "Documentation-comment ownership", "Tokens that touch once elastic trivia is removed", and "Tab width" matrices: not reached.
- FC-044: finding 1. Otherwise the array's element type is read from the binder, not modeled from element kinds.

Check 8: no `TODO`, no commented-out code, and no tracker number in the changed source.

Check 9: every changed path is in scope.

Check 10: every changed expected value is demanded by RH3106-001/003 or covered by answers 1A, 2A, or 3A in `00-lead.md` (recorded in the change doc's `Decisions`). The rule page is unchanged. Finding 1's repair restores the base's output under an unchanged requirement, so it puts nothing in question.

Check 11: the production addition is one binder call and a syntactic position walk, which the maintainer's answers made necessary. The conditional and switch cases of the walk serve no compiling input (finding 1, alternative).

## Architecture findings

_None._ Finding 1 is a local defect of the new check, which reads too wide a span. No two components own the decision, and nothing predicts a later component.

## Hints

The conditional and switch cases of `GetImplicitlyTypedArrayCreation` change no output for compiling code except the members of finding 1. Every conditional or switch element without a delegate-typed branch is CS0826 under `new[]`, or is target-typed to the array's non-delegate element type, which the probe already decides as on the base. This is recorded as the alternative in finding 1, not as a separate finding.

## Follow-up candidates

_None._

Verdict: findings
