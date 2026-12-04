Role: skeptic
Commit: abbab71b00db93ebf6ff0f9f0e0d75d45c0bfa15
Verdict: proceed

The issue text carries a prescribed solution ("the analyzer's probe could use the same outcome-based decision" as the code fix's `RewriteBindingUtilities.BindsAsBefore` check). It is a proposal of an `agent-filed` issue; this handover neither adopts nor rejects it and states no fix.

## Premise

Real, and reached by the analyzer itself (RH3106 runs on every document through the analyzer driver; the code fix and Fix All reach the case once the analyzer reports it). RH3106-003 already demands the report: "a conditional expression with another branch and a switch expression with another arm that is not an anonymous function and whose type is a delegate type take that delegate type", and "the expression a lambda returns whose delegate type is its target, such as `Func<Action>`" MUST be reported, also where the removal compiles (SHARED-DIAG-011). Nothing visible is in question: an unchanged requirement demands the output.

Not a regression: `git log` of the analyzer shows only 643f811 (thoenissen/Reihitsu#2041) and 5db426f; the run note of thoenissen/Reihitsu#2041 records this missed report as pre-existing and filed as a follow-up, which is this issue.

### How it was established

Every fixture below uses this template; only the statement line (or member) differs. The f-rows additionally declared `static T Id<T>(T t) => t;` and the field of row f09 in every fixture (that field is not reported in any of them, so it changes no outcome), and the h-rows replace `M` with the member shown. Fixtures were written to `/tmp/rh3106sk/…` and deleted afterwards.

```csharp
using System;
using System.Collections.Generic;

class C
{
    static void Run(object o)
    {
    }

    void M(bool b, int i, Action a, Func<Action> fs, Func<Func<Action>> ffs, Func<int, Action> fis)
    {
        <statement>
    }
}
```

Commands, per fixture set:

- `scripts/compile-fixture.sh <dir>` — every fixture with the list compiles (72 of 72).
- the same over a copy with the inner `delegate ()` replaced by `delegate` — every failing cell below compiles without the list; the cells marked "removal: CS8917" do not.
- `scripts/apply-fix.sh RH3106 <dir>` — exit 0; outcome per fixture as listed (LF and CRLF identical in every row). A sanity fixture `Action x = delegate () { };` gives `fixed`.

`fixed` means the analyzer reported and the fix removed the list in one iteration; `no-diagnostic` means RH3106 did not report.

## Mechanism and candidates

**Mechanism.** `TakesNaturalType` decides from a probe — the anonymous method rebound as `delegate (int reihitsuNaturalTypeProbe)` — and reads only the anonymous method's own converted type; when the anonymous method is the expression an anonymous function returns, and that anonymous function is a branch of a conditional or an arm of a switch expression whose other branch or arm has a delegate type, the probe also takes the conditional's or switch's natural type away, so where that conditional or switch is converted to a type that is not a delegate type, the binder target-types it instead of failing, the anonymous function takes its natural type from the probe (`Func<Action<int>>`), and the anonymous method's converted type follows the probe (`Action<int>`) — which the check reads as "takes its natural type", although its target `Action` came from the other branch or arm.

Evidence for the probe's binding: `scripts/compile-fixture.sh` on the probe shapes — `object x = b ? () => delegate (int p) { } : fs;` compiles, `object x = i switch { 1 => () => delegate (int p) { }, _ => fs };` compiles, `object x = new[] { b ? () => delegate (int p) { } : fs, new object() };` compiles; `var x = b ? () => delegate (int p) { } : fs;` gives CS0173, `var x = new[] { b ? () => delegate (int p) { } : fs };` gives CS0826. A direct anonymous method in the same position (`object x = b ? delegate (int p) { } : a;` compiles too) is not affected, because its probe converts to `object`, not to a delegate type, and the check then reports.

**Dispatch.** RH3106 registers `SyntaxKind.AnonymousMethodExpression` (`EmptyParenthesesAnalyzerBase<AnonymousMethodExpressionSyntax>`); the position walk in `GetImplicitlyTypedArrayCreation` passes the position through `ParenthesizedExpressionSyntax`, `ConditionalExpressionSyntax` (branch), `SwitchExpressionArmSyntax` (arm), `AnonymousFunctionExpressionSyntax` (expression body) and `ReturnStatementSyntax` (of an anonymous function), up to an `ImplicitArrayCreationExpressionSyntax`; every other position goes to the probe. The sibling-typed expressions that take a natural type from another operand and fall back to a target are `ConditionalExpressionSyntax` and `SwitchExpressionSyntax` (target-typed in C# 9+); `ImplicitArrayCreationExpressionSyntax` and lambda return-type inference take a natural type from siblings but have no target-typed fallback.

**Class axes** (all members traced; see the matrix under *Breaking inputs*):

1. Path from the anonymous method to the branch or arm: expression body of a lambda; `return` in a block-bodied lambda; `return` in an anonymous method with a parameter; a lambda nested in a lambda; parentheses around the lambda or around its body; `static` lambda; `async` anonymous method.
2. Sibling-typed expression: conditional, either branch order; switch expression, either arm order; a conditional nested in a conditional.
3. The other branch or arm: a delegate-typed parameter; a cast to the delegate type; (holding, not in the class) `null`, `throw`, a method group, another lambda.
4. Target of the conditional or switch: not a delegate type — `object`, `System.Delegate`, `System.MulticastDelegate`, `ICloneable`; or a delegate type, `var`, or a generic inference (holding).
5. Parent that supplies the target (FC-027): local initializer, assignment, cast, argument, `object[]` element, element of `new[]` with an `object` or `ICloneable` sibling, collection-expression element, tuple element, explicit type argument, `return`, `yield return`, expression-bodied member, local function arrow body, lambda body of `Func<object>`, field and property initializer, interpolation hole; one line and several lines.

## Breaking inputs

Failure classes that reach the change: FC-016 (sibling shapes keep the hazard after the reported instance is closed), FC-027 (other enclosing scopes and nesting), FC-044 (the probe models the outcome the compiler computes on the code without the list), FC-003 (both sides of the boundary: the failing non-delegate targets next to the holding `var` and delegate targets, and the shapes whose removal does not compile), FC-034 (a test must use the lambda-wrapped shape, not the direct anonymous method, which already works), FC-008 (Fix All over two such lists in one conditional).

Matrices for every change: *Parents of the handled node* applies (RH3106 handles `AnonymousMethodExpressionSyntax`), and its parent axis is axis 5 above. *Both sides of a removed token* and *Trivia in a gap* do not apply: the change is the analyzer's reporting condition; the code fix's rewrite and trivia handling are unchanged and independent of the position, and are pinned by `CommentInsideTheParameterListIsReportedWithoutACodeFix`, `DirectiveInsideTheParameterListIsReportedWithoutACodeFix`, `CommentInFrontOfTheParameterListDoesNotWithholdTheFix`, `FixAllLeavesAParameterListWithACommentInsideReported`, and the `FixLeaves…` tests.

### Failing members — not reported today; the removal compiles (all must be reported)

No existing test pins any of them (`rg` over both RH3106 test files for a lambda or anonymous method inside a conditional or switch with a `Func<…>` sibling found none).

| # | Statement | Today |
|---|---|---|
| c01 | `object x = b ? () => delegate () { } : fs;` | no-diagnostic |
| c03 | `Delegate x = b ? () => delegate () { } : fs;` | no-diagnostic |
| f05 | `MulticastDelegate x = b ? () => delegate () { } : fs;` | no-diagnostic |
| c21 | `ICloneable x = b ? () => delegate () { } : fs;` | no-diagnostic |
| c04 | `var x = (object)(b ? () => delegate () { } : fs);` | no-diagnostic |
| c05 | `Run(b ? () => delegate () { } : fs);` (`Run(object)` only) | no-diagnostic |
| c06 | `var x = new object[] { b ? () => delegate () { } : fs };` | no-diagnostic |
| c07 | `var x = new[] { b ? () => delegate () { } : fs, new object() };` | no-diagnostic |
| c15 | `var x = new[] { b ? () => delegate () { } : fs, (ICloneable)null };` | no-diagnostic |
| f01 | `List<object> x = [b ? () => delegate () { } : fs];` | no-diagnostic |
| f02 | `(object, int) x = (b ? () => delegate () { } : fs, 1);` | no-diagnostic |
| f10 | `var x = Id<object>(b ? () => delegate () { } : fs);` (`static T Id<T>(T t) => t;`) | no-diagnostic |
| c08 | `object x = b ? fs : () => delegate () { };` | no-diagnostic |
| c09 | `object x = i switch { 1 => () => delegate () { }, _ => fs };` | no-diagnostic |
| f11 | `object x = i switch { 1 => fs, _ => () => delegate () { } };` | no-diagnostic |
| c10 | `object x = b ? () => { return delegate () { }; } : fs;` | no-diagnostic |
| f07 | `object x = i switch { 1 => () => { return delegate () { }; }, _ => fs };` | no-diagnostic |
| c11 | `object x = b ? () => () => delegate () { } : ffs;` | no-diagnostic |
| c12 | `object x = b ? delegate (int p) { return delegate () { }; } : fis;` | no-diagnostic |
| c23 | `object x = b ? (() => delegate () { }) : fs;` | no-diagnostic |
| c24 | `object x = b ? () => (delegate () { }) : fs;` | no-diagnostic |
| f13 | `object x = b ? static () => delegate () { } : (Func<Action>)null;` | no-diagnostic |
| g05 | `object x = b ? () => delegate () { } : (Func<Action>)(() => a);` | no-diagnostic |
| f06 | `object x = b ? (b ? () => delegate () { } : fs) : null;` | no-diagnostic |
| f14 | `object x = b ? () => async delegate () { await System.Threading.Tasks.Task.Yield(); } : (Func<Func<System.Threading.Tasks.Task>>)null;` | no-diagnostic |
| c22 | `object R() => b ? () => delegate () { } : fs;` (local function) | no-diagnostic |
| h04 | `object o; o = b ? () => delegate () { } : fs;` | no-diagnostic |
| h05 | `return b ? () => delegate () { } : fs;` in `object M(bool b, Func<Action> fs)` | no-diagnostic |
| h02 | `yield return b ? () => delegate () { } : fs;` in `IEnumerable<object> M(…)` | no-diagnostic |
| h08 | `object M(bool b, Func<Action> fs) => b ? () => delegate () { } : fs;` | no-diagnostic |
| h03 | `Func<object> g = () => b ? () => delegate () { } : fs;` | no-diagnostic |
| h01 | `string M(bool b, Func<Action> fs) => $"{(b ? () => delegate () { } : fs)}";` | no-diagnostic |
| f09 | field `object f = true ? () => delegate () { } : (Func<Action>)null;` | no-diagnostic |
| h07 | property `object P { get; } = DateTime.Now.Second > 1 ? () => delegate () { } : (Func<Action>)null;` | no-diagnostic |
| h06 | c10 spread over several lines (`object o = b` / `? () =>` / `{` / `return delegate ()` / `{` / `};` / `}` / `: fs;`) | no-diagnostic |

Whether the code fix is offered for these once they are reported is not verified: no diagnostic reaches it today. The removal compiles in every row, and the anonymous method's target stays `Action` (from `fs`, `ffs`, `fis`); the test implementer's fixed-code tests settle it.

### Holding members — boundary cells (FC-003)

Reported and fixed today (`fixed`); none of the lambda-wrapped ones is pinned by an existing test:

| # | Statement |
|---|---|
| c02 | `var x = b ? () => delegate () { } : fs;` |
| c16 | `var x = b ? fs : () => delegate () { };` |
| c17 | `var x = i switch { 1 => () => delegate () { }, _ => fs };` |
| c18 | `var x = b ? () => () => delegate () { } : ffs;` |
| c19 | `var x = b ? delegate (int p) { return delegate () { }; } : fis;` |
| c20 | `var x = b ? () => { return delegate () { }; } : fs;` |
| c13 | `var x = new[] { b ? () => delegate () { } : fs };` |
| c14 | `Func<Action> x = b ? () => delegate () { } : fs;` |
| f03 | `var x = Id(b ? () => delegate () { } : fs);` |
| f04 | `var x = (b ? () => delegate () { } : fs) is object;` |
| f12 | `object x = fs ?? (() => delegate () { });` |
| e01–e04 | `object` / `var` / `Delegate` / `Run(…)` of `() => { if (b) return delegate () { }; return a; }` |
| e05–e07 | `object x = () => b ? delegate () { } : a;`, its `var` form, `object x = b ? () => b ? delegate () { } : a : fs;` |
| e08 | `var x = delegate () { if (b) return delegate () { }; return a; };` (inner list reported) |
| g01 | `object x = () => { if (b) return () => delegate () { }; return fs; };` |
| g02 | `object x = new[] { () => delegate () { }, fs };` |
| d01–d10 | the direct anonymous method in a conditional or switch with `a` as the other branch under `object`, `Delegate`, `ICloneable`, `object[]`, `new[] { …, new object() }`, `Run(object)`, a switch arm, `List<object>` collection expression, a tuple, and `object x = a ?? delegate () { };` |

d01 is pinned by `AnonymousMethodInAConditionalWithADelegateTypedOtherBranchUnderObjectIsReportedAndFixed`, d05's switch form by the array-element test at line 2046 of `RH3106UnnecessaryDelegateParenthesesShouldBeRemovedArrayElementTests.cs`.

Not reported today, and correctly so — the removal does not compile (CS8917), so they must stay not reported:

| # | Statement |
|---|---|
| g03 | `object x = b ? () => delegate () { } : null;` |
| g04 | `object x = i switch { 1 => () => delegate () { }, _ => throw null };` |
| g06 | `object x = b ? () => delegate () { } : N;` (`Action N() => null;`) |
| f08 | `object x = b ? () => delegate () { } : () => a;` |
| — | `object y = b ? () => delegate () { } : () => delegate () { };` (`no-diagnostic`; one removal gives CS8917 as in f08) |

### Fix All cell (FC-008)

`object x = b ? () => delegate () { } : (b ? () => delegate () { } : fs);` — both lists are in the class (the outer other branch has type `Func<Action>`); with both lists removed the code compiles (`scripts/compile-fixture.sh`). Not runnable today, as neither is reported.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH3106 analyzer, `TakesNaturalType` | must change |
| RH3106 code fix, `KeepsMeaningAsync` | must stay; it decides on the code without the list and has not seen these inputs |
| Fix All (`BatchCodeFixTestsBase`, SHARED-FIX-002) | must stay; covered by the Fix All cell above |
| `Reihitsu.Core` `RewriteBindingUtilities` | must stay as the code fix sees it; its only consumers are RH3106's analyzer and code fix |
| Spec `sdd/specs/analyzer/RH3106.md` | must stay; RH3106-003 already demands the report |
| Rule page `documentation/rules/RH3106.md` | not involved (it says nothing about conditionals, lambdas, or natural types) |
| Formatter, CLI | not involved |
| Tests | must change: the failing members, the holding boundary cells, and the CS8917 negatives |

## Refuse option

- **Withhold / leave unreported.** The defect is a missed diagnostic, not a fix that damages code, so "withhold the fix" and "leave as written" do not map onto it; the refusal is to keep the class unreported, which needs RH3106-003 narrowed to exclude it. That is a change of a spec-demanded diagnostic, so an output question; it would delete no code. The class is rare: an anonymous method with an empty list, returned by a lambda or anonymous method that is a branch or arm next to a delegate-typed expression of the matching `Func<…>` type, converted to a non-delegate type. RH3004 (enabled by default) already reports every such anonymous method, so the user sees a warning on the construct today. The requested change is confined to one private method of one analyzer; its size depends on the implementation, which this role does not judge.
- **Declare the shape unsupported.** Not an option: the shape costs no special case in a formatter phase or a code fix, and the formatter precheck (FMT-UNSUP) decides no analyzer report.
- **Existing helper.** `RewriteBindingUtilities.BindsAsBefore` in `src/Reihitsu.Core/RewriteBindingUtilities.cs` already computes the outcome of a replacement on the bound code and is used by both RH3106 components; `rg` found no other `Reihitsu.Core` helper that decides an anonymous function's target.

## Output questions

_None._ RH3106-003 decides every failing member (conditional/switch with a delegate-typed other branch or arm, and the lambda return whose delegate type is its target), and SHARED-DIAG-011 holds because each removal compiles.

## Internal choices

_None._

## Issue goals

- "It is the same under `var` and in a one-element `new[]`": stale. `var x = b ? () => delegate () { } : fs;` (c02) and `var x = new[] { b ? () => delegate () { } : fs };` (c13) are reported and fixed today. Keep them as boundary tests at most; drop them as defect claims. No visible change.
- "Measured on a 54-fixture corpus, 42 fixtures fail": unverifiable and not needed; the enumeration above replaces it. No visible change.
- "fixed (also under Fix All), with a test per family": the per-family Fix All demand is more than the purpose needs; one Fix All test (the cell above) covers SHARED-FIX-002 for the class, since the batch base already runs Fix All. No visible change.
- "Affected … the analyzer's probe could use the same outcome-based decision": a prescribed solution; left to the implementer. No visible change.
- "A shape whose removal gives a compile error stays not reported": keep; the negatives g03, g04, g06, f08 serve it.

## Architecture findings

- **Components:** the RH3106 analyzer (`TakesNaturalType` and `TakesNaturalTypeInImplicitlyTypedArray`) and the compiler's outcome on the code without the list, which the RH3106 code fix reads through `RewriteBindingUtilities.BindsAsBefore`.
- **Decision:** whether the anonymous method's target comes from the code around it or from its own parameter list. The analyzer decides it from a proxy — a replacement with a different parameter list — whose binding also changes the natural type of an enclosing expression that took its type from a sibling, so the proxy answers another question than the code without the list (FC-044).
- **Places that show it:** the implicitly typed array, special-cased by 643f811 in `TakesNaturalTypeInImplicitlyTypedArray` because the probe let the array's element type follow it; and now the conditional and the switch expression around an anonymous function (every failing member above). This is the second instance of one class across two runs. A guard keyed to conditional and switch positions would refuse by the cells, not by the cause (`findings.md`, *Refuse by the cause, not by the cells*). The lead decides.

## Follow-up candidates

_None._
