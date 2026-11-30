Role: auditor
Commit: 16ec613
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Repair delta `df40bf7..16ec613` (repair round 2), audited against `10-auditor.md`. Head `16ec61397c7c8867d7a026497c0721c4b249b43b` is checked out and the tree is clean. Base `origin/main` is `2857c2008c8e34ed450bd5358e9509e772325873`; `git fetch` confirms that SHA, and it is an ancestor of the head. `scripts/lane-check.sh behavior-change` confirms the lane.

The delta is what `11` to `14` describe:
- `RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer.cs` (+50/-17): a new element check, a new private helper `GetSpeculativeElementType`, and an `out` element on `GetImplicitlyTypedArrayCreation`;
- 20 added tests in `RH3106UnnecessaryDelegateParenthesesShouldBeRemovedArrayElementTests.cs`;
- handovers.

No spec, change doc, or rule page changed, and scope did not grow, so this is a delta audit. I did not re-run the cleaner's build or the roles' test runs.

**How I checked it.** I wrote fixtures in the scratchpad (since deleted) and ran `scripts/compile-fixture.sh` on each fixture, and on a copy with the list removed. I ran `scripts/apply-fix.sh RH3106` on the head and on detached worktrees at `df40bf7` and at the base (since removed). Each fixture ran under LF and CRLF, and the two agreed everywhere.

The ground truth for a compiling fixture is whether the copy without the list compiles. None of the fixtures has overloads, so a compile error in that copy can only come from the anonymous method losing its natural type.

The corpus has three sets:
- **Element shapes.** 48 shapes of the element that the walk reaches:
  - a conditional, both branch orders, with an `Action`, custom-delegate, lambda, method-group, `Delegate`, `object`, `ICloneable`, `null`, or `default(Action)` other branch;
  - a switch with an `Action`, custom-delegate, method-group, `Delegate`, `null`, or lambda other arm;
  - a lambda with a declared `Action`, custom-delegate, `Delegate`, or `object` return, with an expression body or a block body;
  - a lambda whose other `return` is `Action`, custom delegate, `Delegate`, `null`, or `object`;
  - a conditional in a lambda body;
  - a lambda in a conditional with a `Func<Action>` or `null` other branch;
  - nested lambdas, declared and plain;
  - an anonymous method with a parameter returning a conditional;
  - parentheses outside a conditional, and a conditional with a parenthesized branch;
  - the plain element.
  
  Each shape ran with 7 siblings: none, `new object()`, `Delegate`, `Action`, custom delegate, lambda, and `Func<Action>`.
- **Consumers.** The same set under 5 consumers: `var`, `Action[]`, `object[]`, `object x = new[] { … }[0]`, and `IEnumerable<Action>`. That is 1680 fixtures, 735 of them compiling.
- **One class outside arrays.** 54 fixtures of the class in finding #2, placed outside arrays.

## Status of earlier findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Every failing member that #1 listed is reported and fixed on the head, with the fix compiling. That covers the conditional with an `object`, `Delegate`, or interface sibling, parenthesized, and as `object o = …[0]`; the switch; the declared return; the other `return`; and the conditional in a lambda body. On `df40bf7` these were `no-diagnostic`. The members that #1 listed as holding still hold, except the `Func<Action>` member, which #1 misjudged: see finding #2. Unlisted neighbours now hold too: a custom-delegate branch, arm, or declared return; a `default(Action)` branch; reversed branch order; a parenthesized branch; a block-bodied declared return; a declared outer lambda over a nested lambda; and an anonymous method with a parameter returning the conditional. Over the corpus, the head matches the ground truth on every compiling fixture except the members of #2. Across all five consumers, the head differs from the base only for the plain element, which is the issue's intended change. `df40bf7` had 40 false negatives on the element-shape set; the head has the 2 of #2. |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 | medium | `RH3106…ArrayElementTests.cs`, `AnonymousMethodReturnedByALambdaInAConditionalWithAFuncTypedOtherBranchInAnImplicitlyTypedArrayWithAnObjectElementIsNotReported` | FC-035, FC-017 | – | PR-introduced | See *Finding 2* below the table. | See *Finding 2* below the table. |
| 3 | low | `RH3106…Analyzer.cs`, `GetImplicitlyTypedArrayCreation`, the `ConditionalExpressionSyntax` and `SwitchExpressionArmSyntax` cases | Check 11 (redundant branch) | – | PR-introduced | See *Finding 3* below the table. | See *Finding 3* below the table. |

### Finding 2

**What goes wrong.** The repair adds a test that asserts RH3106 does not report the list in

```csharp
var x = new[] { b ? () => delegate () { } : fs, new object() };
```

where `fs` is a `Func<Action>`. The test's summary gives the reason "nothing around it gives it a delegate type". That reason is false. The `Func<Action>` branch makes `Func<Action>` the lambda's target, and that makes `Action` the anonymous method's target.

RH3106-003, which the run does not change on this point, demands a report. It says "a conditional expression with another branch … whose type is a delegate type take that delegate type". It also says "the expression a lambda returns whose delegate type is its target, such as `Func<Action>` … MUST be reported". The lambda item ("when the enclosing function has no delegate type as its target") does not apply.

Removing the list compiles and keeps the meaning. `compile-fixture` reports `var x = new[] { b ? () => delegate { } : fs, new object() };` as `compiles`, and the anonymous method converts to `Action` either way.

The same member with a `Delegate` sibling fails the same way, under `var`, `object[]`, and `object x = …[0]`. The member with no sibling, and the member with a `Func<Action>` sibling, are reported and fixed.

This is not a defect the repair causes in the code. The head, `df40bf7`, and the base all give `no-diagnostic` (*Follow-up candidates*). What the PR adds is the test. It pins a requirement violation as intended behavior, under `[Requirement("RH3106-003")]`, so the follow-up's fix would have to rewrite a test that claims the spec's authority. `10-auditor.md` listed this member as one that holds because base and head agreed. That judgment was wrong.

`Repeats` is `–` because the mechanism differs from #1. In #1, the array guard returned `true` before the probe ran. Here the new element check correctly passes the element on, since alone it has the type `Func<Action>`. The pre-existing probe in `TakesNaturalType` then misses it, and the probe misses the same shape outside arrays too.

**Suggested change.** Delete this one test. Leave the code alone in this run, and record the probe defect as the follow-up below.

Keeping the test with "not reported" asserts a visible output that RH3106-003 contradicts, which is an output question (`maintainer.md`). Flipping it to reported-and-fixed means fixing the probe, which is outside the array clause. The other four not-reported boundary tests of the repair are correct, because removing the list gives CS8917 or CS0826 in each.

### Finding 3

**What goes wrong.** With the element check in place, the `ConditionalExpressionSyntax` and `SwitchExpressionArmSyntax` cases of the walk no longer change any output. `12-implementer.md` says so itself ("those cases change no output").

The reason is how a conditional or switch element gets its type:
- **The other branch has a delegate type.** The element alone has that type, so the element check returns `false` and the probe decides. Without the case, the walk would stop and the probe would decide anyway.
- **The other branch has a type `T` that is not a delegate type** (`object`, `Delegate`, an interface). The conditional's type is `T` with the list and with the probe's `delegate (int …)`, because an anonymous function adds no type to a conditional. The anonymous method converts to `T` both times, so the probe also gives not reported.
- **No other branch has a type** (`null`, `default`, a lambda, a method group). Alone, the element is CS0826. In an array with a delegate-typed sibling, the array check returns `false`. With a non-delegate sibling, the conditional is target-typed, both the original and the probe convert to that type, and the probe gives not reported.

The corpus agrees. Across all five consumers, every compiling conditional and switch element gives the same result on the head as on the base, where no walk exists.

The cases now cost one or two extra speculative binds per such element, and they make the walk look like it decides something. Parentheses, the lambda body, and `return` stay needed. Without them the probe alone decides an element such as `(delegate () { })` or `() => delegate () { }`. Behind a consumer that rejects the probe's type, the probe reports these although removal gives CS0826, which is the issue's defect. I traced this and did not re-run it.

**Suggested change.** Delete the two cases and their mention in the summaries of `GetImplicitlyTypedArrayCreation` and `TakesNaturalTypeInImplicitlyTypedArray`. The repair's 20 tests and the earlier tests should stay green. That is a claim for the implementer to confirm with the focused filter. Keeping the cases is also defensible, and the lead decides.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The array decides only when the anonymous method's element keeps no delegate type without the list (new element check in `TakesNaturalTypeInImplicitlyTypedArray`) | The direct array element that the walk reaches (`element`): the anonymous method, a parenthesized, conditional, or switch expression, or an anonymous function. It is bound without the list as the only element of a synthesized `new[] { element }`, at `arrayCreation.SpanStart` | The code fix's `KeepsMeaningAsync`, through `RewriteBindingUtilities.BindsAsBefore` with the list removed; and the probe in `TakesNaturalType` | Agree for every compiling fixture of the corpus except #2. There the check correctly hands the element to the probe, and the probe misses it, as on the base. The synthesized array gives a lambda its natural type, which a speculative bind of the lambda alone does not (`12-implementer.md`) | ok (the probe defect is a follow-up) |
| Whole-array check (unchanged) | The array creation with the list removed | Same | Unchanged from `10-auditor.md`; it is reached only after the element check | ok |
| Binding position | `arrayCreation.SpanStart` for both binds | The real binding of the element inside the array | Agree. Every name the element reads is in scope at the array's start, and declarations inside the element travel with it. `12-implementer.md` probed a field initializer, nested arrays, a query `select`, and `new[,]`; I did not repeat them | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| The element type of an implicitly typed array bound without the list | `rg "ImplicitArrayCreationExpression\(\|GetSpeculativeTypeInfo" src` outside the formatter: only `RH3106…Analyzer.cs:121` and `:140`, which is `GetSpeculativeElementType`. Both checks use it | One owner |
| Rebinding without the list | `RewriteBindingUtilities.BindsAsBefore`, unchanged | One owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The 15 reported-and-fixed tests (conditional ×6, switch ×3, declared return ×3, other `return` ×2, conditional in a lambda body) | An exact diagnostic location; the fixed source with no RH3106 left; Fix All on the document | No report, an extra report, or a different fixed text | `Verify(source, fixedSource)` | adequate |
| `…ConditionalWithANullOtherBranch…`, `…TheOnlySwitchArm…`, `…WithoutADeclaredReturnType…`, `…WithANullOtherReturn…` NotReported | No RH3106, and the fixture compiles; removing the list gives CS8917 or CS0826 (checked) | Any RH3106 | `Verify(source)` | adequate |
| `…LambdaInAConditionalWithAFuncTypedOtherBranch…NotReported` | Claims that nothing gives the anonymous method a delegate type | — | `Verify(source)` | Wrong expected value: finding #2 |

## Failure classes dismissed

The dismissals of `10-auditor.md` hold for the delta. The trivia, rewrite, code-fix, formatter, and unsupported-shape classes and their matrices still cannot reach it: the fix is unchanged, and the analyzer's synthesized array never reaches the document. Changes since then:

- **FC-001, FC-044:** closed for #1. The element check reads the binder's result for the element rather than modelling where a delegate type comes from. The one remaining miss is the probe's, which predates the run (#2, follow-up).
- **FC-003:** each family has its non-delegate side tested, apart from #2.
- **FC-016:** sibling shapes are enumerated in *Scope*, and all hold apart from #2.
- **FC-027:** the parent axis (5 consumers), the nesting axis (parentheses, a lambda in a conditional, nested lambdas, an anonymous method with a parameter), and multi-dimensional arrays (the implementer) are covered.
- **FC-031:** the changed summaries describe the new code. See *Hints* for one imprecise word.
- **FC-033:** LF and CRLF agreed in every arm.

**Check 8:** no `TODO`, no commented-out code, and no tracker number in the changed source.

**Check 9:** every changed path is in scope.

**Check 10:** the 19 tests other than #2 assert values that RH3106-003, unchanged here, demands:
- for the reported tests, "a conditional … switch … whose type is a delegate type", and "whose return type the lambda declares";
- for the not-reported tests, the lambda item and the `null` rule.

#2 asserts a value that RH3106-003 contradicts.

## Architecture findings

_None._ #2's defect is the pre-existing probe's, and it reaches the code outside arrays. It is a follow-up candidate with its structural cause, not an architecture finding of the run.

## Hints

The summary of `TakesNaturalTypeInImplicitlyTypedArray` says the delegate type can come from "the declared or other returned type of a lambda". The walk also passes through an anonymous method with a parameter list, so "anonymous function" would be exact.

## Follow-up candidates

**RH3106 misses an empty list returned by an anonymous function whose delegate-type target comes from a conditional's other branch or a switch's other arm, when that conditional or switch converts to a type that is not a delegate type.**

Example:

```csharp
object x = b ? () => delegate () { } : fs;
```

Removing the list compiles and keeps `Action`, but nothing is reported. It also fails:
- with `Delegate x =`, `(object)(…)`, and `Run(object)`;
- in `new object[] { … }`, and in `new[] { …, new object() }` or with an `ICloneable` sibling;
- for the reversed branch order, a switch arm, a block-bodied lambda, a nested lambda against `Func<Func<Action>>`, and an anonymous method with a parameter against `Func<int, Action>`.

That is 42 of 54 fixtures, identical on the base and the head. It holds under `var` and in a one-element `new[]`.

**Structural cause:** `TakesNaturalType` infers "takes its natural type" from the probe's converted type. With `delegate (int …)`, the conditional loses its natural type and is target-typed to `object`. The enclosing lambda then takes `Func<Action<int>>`, so the anonymous method's converted type follows the probe even though `Action` was its target. The code fix's `BindsAsBefore` on the code without the list is the check that sees the truth.

Verdict: findings
