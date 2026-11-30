Role: skeptic
Commit: 4621eb1
Verdict: proceed

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The issue text proposes a solution ("distinguish nodes that consume the value from nodes that choose a binding"). I treated it as a proposal and did not take it as a design (see *Issue goals*).

All fixtures below were written to `/tmp/claude-0/-home-user-Reihitsu/ac59caf1-2a95-58ef-b97c-2ed7be6dd698/scratchpad/` (outside the repository) and were deleted afterwards. "Today" means `scripts/apply-fix.sh RH3106 <dir>` at 4621eb1. Production code is unchanged since 2857c20, and LF and CRLF agreed in every arm. "Compiles" / "CSxxxx" is the result of `scripts/compile-fixture.sh <dir>`.

## Premise

The premise holds. The narrowed target is right, and the issue's original target is not.

- **Caller.** The analyzer itself is the caller. It reports on any user code in the IDE or the build, and every fixture below is ordinary user code. The code fix is not involved: no fix is offered on any of the inputs whose output changes.
- **What happens today.** The spec author's run already showed that the shapes in the change doc's entries 1 and 2 are reported today with `no-fix-offered`. I reproduced the same thing for 17 more parents of the array creation (table under *Breaking inputs*).
- **Why the report is wrong.** For each of these elements, the same code without the list is CS0826 (`new[] { delegate { } }`, also as `Action a = new[] { () => delegate { } }[0]();`, `new[] { delegate () { return delegate { }; } }[0]()();`, `var b = Id(new[] { delegate { } });`, `var x = new[] { delegate { }, default };`, and `var x = new[] { delegate { }, O };` with an overloaded `O`). `var x = new[] { delegate { }, d };` with `Delegate d` is CS8917. So SHARED-DIAG-011 rules the report out.
- **The issue's original goal cannot be done.** No rewrite of the element alone compiles, so "report and fix" is impossible. The comment's narrowing (agent text) is the correct reading.
- **The change is consistent with the rest of RH3106-003.** It puts the implicitly typed array where the requirement already puts `var`. There, too, the user could compile by changing the code around (`Action a = delegate { };`), and the uses of the value outside the carrier do not decide the report.
- **Conditional and switch rightly differ from arrays.** RH3106-003 now treats array elements differently from conditional branches and switch arms: a lambda or a method group gives the array its type, but not a conditional. The language does the same:
  - `var x = b ? delegate () { } : () => { };` → CS0173
  - the switch-expression form of it → CS8506
  - `var z = b ? delegate () { } : N;` → CS0173

  The narrower wording for conditional and switch is correct, and nothing conflicts.
- **Severity: low.** Every input in the class is an anonymous method with a parameter list, which RH3004 already reports (RH3004-001). By `sdd/policy.md` that makes the class rare by definition. The defect is a wrong diagnostic that only suppression can silence. It is not a missing fix.

## Mechanism and candidates

This is a behavior change, but part of it fixes a defect against an unchanged requirement, so I state the mechanism.

**Mechanism.** `TakesNaturalType` binds the whole binding root again with a probe parameter list. Any expression in that root that consumes a type derived from the anonymous method's natural type therefore rejects the probe, and the anonymous method reads as target-typed. Such a type is either the element type of an implicitly typed array, or the inferred return type of a lambda or anonymous method that is itself such an element. `var` escapes this only because its consumers lie outside the root.

**Dispatch.** `AnonymousMethodExpressionSyntax`, through `EmptyParenthesesAnalyzerBase<T>` (`src/Reihitsu.Analyzer/Rules/Clarity/RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer.cs`, `HasUnnecessaryParentheses` → `TakesNaturalType` → `RewriteBindingUtilities.BindsAsBefore`).

**Carrier axis.** These are the C# constructs that take a type from a natural function type. Each was checked by compiling:

| Carrier | Gives a type to consumers in the same statement? | Evidence |
|---|---|---|
| implicitly typed local (`var`) | no — consumers are later statements | spec, pinned |
| implicitly typed array `new[]` / `new[,]` | **yes** — the run's class | table below |
| inferred return type of a lambda or anonymous method that is an array element | **yes** — the same class | p10, p28 below |
| generic type inference from the anonymous method directly | yes, but RH3106-002 decides it (reported, fix withheld) | unchanged |
| conditional / switch expression | no type | CS0173 / CS8506 |
| tuple literal `(delegate () { }, 1)` | no type | `.Item1` → CS0117; `var t = (…)` → CS0815 |
| anonymous object member `new { A = delegate () { } }` | not allowed | CS0828 |
| direct invocation / member access on the anonymous method | not allowed | CS0149 / CS0023 |

So the class is exactly the implicitly typed array, including an element reached through a function's inferred return type. No carrier outside arrays is affected.

## Breaking inputs

**Failure classes that reach the change:**

- FC-002: the qualifier "none of whose other elements … without the anonymous method" must become a condition.
- FC-003: both sides of the boundary, where another element gives or does not give a delegate type.
- FC-016 and FC-027: sibling shapes and every enclosing scope (matrix below).
- FC-044: whether the array keeps a delegate element type is a result the binder computes. A check that models it from element syntax kinds would miss the next element kind (overloaded method group, `default`, `Delegate`).
- FC-007 and FC-008: two anonymous methods in one array under a typed target, and convergence of the fix and Fix All.
- FC-031: the summary of `TakesNaturalType` describes the old outcome.
- FC-034: test the issue's four examples literally, not cousins of them.

**Not reached.** The trivia matrices ("Both sides of a removed token", "Trivia in a gap") do not apply, because the fix's rewrite is unchanged. FC-013 and FC-014 do not apply: RH3106 is not a layout rule, and the formatter does not touch anonymous-method parameter lists.

**Matrix "Parents of the handled node"** (FC-016, FC-027). It is checked against RH3106-003 as changed. Components: the analyzer, plus the code fix for the reported cells.

**Nesting axis** — the path from the anonymous method to the array element:

| Cell | Input (statement in `M`) | Today | After (spec) | Pinned by |
|---|---|---|---|---|
| direct | `new[] { delegate () { } }[0]();` | reported, no fix | not reported | test at line ~2589 (asserts today's output; must be updated) |
| parenthesized | `var p = new[] { (delegate () { }) }[0];` | not reported | not reported | none found |
| element of an inner implicitly typed array | `Action t = new[] { new[] { delegate () { } } }[0][0];` | reported, no fix | not reported | none found |
| inner `new[]` inside an explicitly typed outer array (p22) | `var x = new Action[][] { new[] { delegate () { } } };` | reported, no fix | not reported | none found |
| returned by a lambda element (p10) | `Action a = new[] { () => delegate () { } }[0]();` | reported, no fix | not reported | none found |
| returned by an anonymous-method element (p28) | `new[] { delegate () { return delegate () { }; } }[0]()();` | reported, no fix | not reported | none found |
| higher rank | `var q = new[,] { { delegate () { } } };` | not reported | not reported | none found |

p10 and p28 are not elements themselves. RH3106-003's unchanged bullet on function returns ("the enclosing function has no delegate type as its target") already says MUST NOT report them, so today's report is a defect against an unchanged requirement with the same mechanism. Without the list, both are CS0826.

**Parent axis** — where the array creation, or a value taken from it, stands. The anonymous method is the array's only element. Each fixture is one file:

```csharp
using System;
using System.Collections.Generic;

class C
{
    <extra members>

    void M(<params>)
    {
        <statement>
    }
}
```

Where a cell's statement is a member, it replaces `M`.

| Cell | Statement / member | Extra members, params | Today | After | Pinned by |
|---|---|---|---|---|---|
| p01 foreach with a typed variable | `foreach (Action a in new[] { delegate () { } }) { }` | | not reported | not reported | none found |
| p02 foreach with `var`, used in the body | `foreach (var a in new[] { delegate () { } }) { a(); }` | | not reported | not reported | none found |
| p03 return | `Action[] M() { return new[] { delegate () { } }; }` | | reported, no fix | not reported | none found |
| p04 property arrow body | `Action[] P => new[] { delegate () { } };` | | reported, no fix | not reported | none found |
| p05 field initializer | `Action[] f = new[] { delegate () { } };` | | reported, no fix | not reported | none found |
| p06 yield return | `IEnumerable<Action> M() { yield return new[] { delegate () { } }[0]; }` | | reported, no fix | not reported | none found |
| p07 lambda body under a typed target | `Func<Action[]> f = () => new[] { delegate () { } };` | | reported, no fix | not reported | none found |
| p08 cast | `var c = (Action[])new[] { delegate () { } };` | | reported, no fix | not reported | none found |
| p09 interpolation | `var s = $"{new[] { delegate () { } }[0]}";` | | not reported | not reported | none found |
| p11 conditional branch | `Action[] a = b ? new[] { delegate () { } } : null;` | `bool b` | reported, no fix | not reported | none found |
| p12 tuple element | `(Action[] x, int y) t = (new[] { delegate () { } }, 1);` | | reported, no fix | not reported | none found |
| p13 collection-initializer element | `var l = new List<Action> { new[] { delegate () { } }[0] };` | | reported, no fix | not reported | none found |
| p14 collection-expression spread | `List<Action> l = [.. new[] { delegate () { } }];` | | reported, no fix | not reported | none found |
| p15 switch-expression arm | `Action a = i switch { _ => new[] { delegate () { } }[0] };` | `int i` | reported, no fix | not reported | none found |
| p16 `??` operand | `Action a = b ?? new[] { delegate () { } }[0];` | `Action b` | reported, no fix | not reported | none found |
| p23 argument of a generic method | `var a = Id(new[] { delegate () { } });` | `static T Id<T>(T t) => t;` | reported, no fix | not reported (see output question 1) | none found |
| p24 argument with overloads | `Run(new[] { delegate () { } });` | `void Run(Action[] a) { }` and `void Run(Action<int>[] a) { }` | reported, no fix | not reported (see output question 1) | none found |
| p27 `params` argument | `RunMany(new[] { delegate () { } });` | `void RunMany(params Action[] a) { }` | reported, no fix | not reported | none found |

Also on this axis, already covered:

- typed local, assignment, argument, element access invoked, `Invoke`, `BeginInvoke`, `IEnumerable<Action>`: tests at lines ~2543–2919, which assert today's output and must be updated;
- `.Length`, `.Method`, `is Action`, `.DynamicInvoke()`, `object`, `Delegate`: tests at lines ~2636–2950, which hold;
- `var`: test at line ~437;
- the `for` initializer: test at line ~2461;
- `new List<Action>(…)` and `.First()`: in the spec, no test found.

**Form axis.** Single-line versus multi-line does not enter a binding decision. One multi-line case, such as p03 with the initializer split over lines, is enough; none was found.

**Other-element axis** (FC-003). This is the boundary of "another element gives the array a delegate type":

| Cell | Input | Today | After | Pinned by |
|---|---|---|---|---|
| alone | `var h = new[] { delegate () { } };` | not reported | not reported | line ~437 |
| `null` | `var n = new[] { delegate () { }, null };` | not reported | not reported | none found |
| p18 `default` | `var x = new[] { delegate () { }, default };` | not reported | not reported | none found (not in the spec's list; the principle covers it) |
| `new object()` | `var z = new[] { delegate () { }, new object() };` | not reported | not reported | lines ~1128, ~2950 |
| p20 `System.Delegate` | `var x = new[] { delegate () { }, d };` with `Delegate d` | not reported | not reported | none found |
| p21 overloaded method group | `var x = new[] { delegate () { }, O };` with `void O() { }` and `void O(int i) { }` | not reported | not reported | none found |
| expression of `Action` | `var z = new[] { delegate () { }, someAction };` | reported, fixed | same | lines ~979, ~1090 |
| p19 custom delegate | `delegate void D();` with `var x = new[] { delegate () { }, d };` and `D d` | reported, fixed to `new[] { delegate { }, d }` | same | none found |
| single method group | `var y = new[] { delegate () { }, N };` | reported, fixed | same | none found |
| lambda | `var x = new[] { delegate () { }, () => { } };` | reported, fixed | same | none found |
| q02 lambda element returning `delegate () { }` with a lambda sibling | `var x = new[] { () => delegate () { }, () => s };` with `Action s` | reported, fixed to `() => delegate { }` | same | none found |
| another anonymous method with a list, under `var` | `var u = new[] { delegate () { }, delegate () { } };` | both reported; one fix, then the other is not reported | same | none found |
| delegate-typed sibling under a typed target (q07) | `Action w = new[] { delegate () { }, s }[0];` and `Action[] v = new[] { delegate () { }, () => { } };` | both reported, fixed in 2 iterations | same | none found |
| **q04: two anonymous methods under a typed target** | `Action[] a = new[] { delegate () { }, delegate () { } };` | the first is fixed; the second **stays reported, no fix** (`no-fix-offered`, result `new[] { delegate { }, delegate () { } }`) | the first is fixed; the second is **not reported** | none found |

q04 is a visible change that the change doc does not list. Its *Unchanged* section claims the two-anonymous-method case keeps its output, which holds only under `var`. For Fix All (FC-008), both diagnostics are in the original document, and the second is withheld under SHARED-FIX-002 because `new[] { delegate { }, delegate { } }` is CS0826. The result equals the single-fix result.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer `RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer` (`TakesNaturalType` and its summary, FC-031) | must change |
| Code fix `RH3106UnnecessaryDelegateParenthesesShouldBeRemovedCodeFixProvider` | must stay. Every cell whose output changes had no fix; for every reported cell the fix result is unchanged |
| Fix All | must stay; one scenario to pin (q04) |
| `Reihitsu.Core` `RewriteBindingUtilities` | not required to change. Its only callers are RH3106's analyzer and code fix, and the fix's use of it decides fix availability for the reported cells, which the spec leaves as they are |
| `EmptyParenthesesAnalyzerBase<T>` | must stay; RH3107 shares it |
| Formatter | not involved |
| Rule page `documentation/rules/RH3106.md` | not involved. It has no array content, and I agree with the spec author |
| Specs: `RH3106.md` | changed by the spec author; amendments under *Internal choices* |
| Specs: `RH3004.md`, `shared/empty-parentheses.md` | not involved; no conflict |
| Tests | the analyzer tests at lines ~2543–2919 assert today's output and must be updated; new cells per *Breaking inputs* |

## Refuse option

- **Keep the gap** (refuse the change). This costs zero production lines. The class is rare by definition, since RH3004 reports every input in it. But it keeps a diagnostic that SHARED-DIAG-011 (unchanged, shared) rules out: the user can only suppress it. It is not a withheld fix, which policy would accept. It is a wrong report, and RH3106-003's own outcome sentence already demands the opposite.
- **The requested change's cost.** The spec does not size it. The decision it needs is narrow: whether the array keeps a delegate element type without the anonymous method's list. The binder computes that. Anything that models it from element syntax kinds, or that classifies consuming nodes as the issue proposes, is the machinery that `sdd/policy.md` (*Special cases do not grow the source*) and FC-044 rule out for a rare class. If the implementer finds the narrow decision needs more than that, the lead should consider refusing again.
- **Declaring the shape unsupported.** It deletes nothing: the precheck governs formatting, the code fix's withholding is generic through `BindsAsBefore`, and the analyzer's report is not a formatter special case. A shape that deletes nothing is not declared, so this is not an option.
- **A narrower change** that drops p10/p28 and keeps only direct array elements would leave a defect against unchanged RH3106-003 that has the same mechanism. I do not recommend it.

## Output questions

**1 · RH3106 · Unnecessary delegate parentheses should be removed — an array passed to an overloaded or generic method**

This is an addition to the spec author's question 1, and it can be asked as part of it. The changed RH3106-003 bullet says "as an argument", "wherever". RH3106-003's own definition, though, excludes positions where overload resolution or generic type inference "chooses among candidates for it", and RH3106-002 reports those. One reading keeps today's report; the other removes it.

Input:
```csharp
using System;

class C
{
    static T Id<T>(T t) => t;

    void Run(Action[] a)
    {
    }

    void Run(Action<int>[] a)
    {
    }

    void M()
    {
        var a = Id(new[] { delegate () { } });
        Run(new[] { delegate () { } });
    }
}
```

Before (`main`): both lists are reported, no fix offered.

After, A (recommended):
```csharp
        var a = Id(new[] { delegate () { } });
        Run(new[] { delegate () { } });
```
Neither is reported.

After, B: both stay reported, no fix offered.

Both sides of the boundary: the anonymous method passed directly stays reported, with the fix withheld, under either option:

```csharp
        Id(delegate {|RH3106:()|} { });
```

Why A: without the list, the array itself has no element type wherever it stands (CS0826), whatever method receives it, so no change can be written there.

The spec author's question 1 (accept the change doc's visible output changes) should also show these shapes, which change too but which the change doc does not list:
- p10/p28: an anonymous method returned by a lambda or anonymous method that is an array element.
- p22: an inner `new[]` in an explicitly typed outer array.
- q04: `Action[] a = new[] { delegate () { }, delegate () { } };`. After one fix, the other list is no longer reported. Today it stays reported with no fix.
- the further parents p03–p08, p11–p16, p27.

All follow from the changed requirement, and I recommend accepting them.

## Internal choices

- **Amend the change doc.** Add the q04 case to *Visible output changes* and correct the *Unchanged* claim: it holds only under `var`. Add p10/p28 as an entry and p23/p24 as an entry. Optionally, name the parent kinds of entry 1 as an open list ("among them return, yield return, field and property initializers, cast, conditional branch, tuple element, collection initializer, spread, switch arm, `??`, `params`") so the maintainer reads entry 1 as a principle. Recommendation: do it before the batch. It changes no output.
- **Spec wording of "Among the elements that give the array that type".** It lists "a method group" unconditionally, but an overloaded method group gives no type (p21, CS0826 without the list). The normative clause ("without the anonymous method, give the array a delegate type") decides p21 as not reported, which is also today's output, so I read this as one reading and an illustrative list. Recommendation: say "a method group with one candidate method" (or "a method group that has a natural type"), and add p21 and `default` (p18) to the not-reported example. If the lead reads the list as normative, this becomes an output question (p21 reported vs not), with "not reported" recommended.
- **Pin the RH3106-002 / RH3106-003 boundary in the spec.** This applies under answer A to output question 1. Add the p23/p24 lines to the not-reported block and one sentence: an overload or a type inference that the array's type decides does not choose among candidates for the anonymous method. Recommendation: do it. It is wording only.
- **Add the q04 line to the spec's two-anonymous-methods example**, so the typed-target case is stated. Wording only.

## Issue goals

The issue is labeled `agent-filed`. Its comment carries the agent footer.

- **Drop** "elements whose value reaches a delegate type are reported and fixed". It cannot be done: no rewrite of the element compiles (CS0826). The visible outcome is still a change against today (reported, no fix → not reported), and it is in output question 1 of the spec author plus mine.
- **Drop** "This needs a distinction between nodes that consume the value and nodes that choose a binding". It is a prescribed solution, and under the changed requirement it is unnecessary, because the array's own elements decide. Building it would be the modeling FC-044 warns about. No visible effect.
- **Change** the first example's claim, `var u = new[] { delegate () { }, delegate () { } }; // natural type: not reported`. It is wrong today: both lists are reported, and the fix removes one, which compiles. Keep today's output, as the spec author's reading A does. Visible: no change against today.
- **Drop** "Files or areas: … and its code fix". The code fix does not change. No visible effect.
- **Keep** "Done when: the four examples … each has a test", with the outcomes the changed requirement gives: `u` reported, then fixed as above; the other three not reported.

## Architecture findings

_None._ The analyzer and the code fix share `RewriteBindingUtilities.BindsAsBefore` rather than copying it. They make different decisions (report versus offer the fix), so no decision has two owners.

## Follow-up candidates

_None._ I checked the sibling carriers outside arrays — tuple literals, anonymous object members, conditional and switch expressions, and direct invocation or member access on an anonymous method — and none of them compiles with a natural-typed anonymous method that the same statement consumes, so no sibling defect exists outside the run.

Verdict: proceed
