Role: auditor
Commit: 4924a6e3b69c73885dc068cadc8349cd5bb80599
Verdict: findings

## Scope

Repair delta e9b7ab3..4924a6e: `PlaygroundUnknownNames.cs` and `ComplexityUnknownTypeTests.cs`; no spec change, no growth. `git ls-remote` gives `origin/main` a957f4a, and it is merged. The spec checker's handover arrived as 0c09656 during the audit and was not audited. No intended fix, suspected cause, or hoped-for verdict was handed to me.

Run outside the repository and removed: 101 codes through `PlaygroundComplexityCounter`, built at e9b7ab3 and at this head, nearly all also with the unknown types declared behind them, so "the total differs" is measured; 5000 generated members compared between both builds; the time of long operator chains in both builds. No repository script was run.

**Previous finding #1: closed.** Every listed member shows the line, and so do 19 further ways the compiler gives a variable the type named `var` (nested deconstruction, `await foreach`, `var c = a`, an array or a list of it, `?:`, a captured variable, `a!`, a tuple of it, a generic `out var`). **Hint 1 of `20` (cost): closed for flag chains**, see *Failure classes*. Hint 2: decided (decision 20).

Finding #2 is not caused by the repair. The code is byte-identical to e9b7ab3 and was missed by the first audit; it is new in this run.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 | high | `PlaygroundUnknownNames.CanOperandBeBoolean` (line 464); no test. Owners: test implementer, then implementer | FC-002, FC-003 | – (see below) | same requirement (PLAY-024) | The line about unknown types is missing although the total differs. When an argument has an unknown type and the compiler therefore cannot infer the type argument of a generic method, it gives the call the method's own type parameter as its type. `CanOperandBeBoolean` takes that for a known type that is not `bool`, although it has already found the unknown name in the operand. `T Get<T>(string key, T fallback) { … }  bool M(Order order, bool strict) { return Get("a", order.IsPaid) & strict; }` shows `M: total 0` and no line; with `Order.IsPaid` declared as a `bool`, RH2009 counts 1. PLAY-022 calls the type of an expression unknown when it depends on an unknown name, and PLAY-024 then demands the line. Members below | Treat a type parameter that is not one of the judged code's own at that place as an unknown type; pin the failing members and the boundary |

Members of the class of #2: how the call gets its type, times one operand (next to a `bool`) or both. "Fails" was the same at e9b7ab3 in every row measured there.

| Operand | Page | Project | Line | |
|---|---|---|---|---|
| `Get("a", order.IsPaid)`, own generic method; `&`, `\|`, `^`; on the left, on the right, both; inside `s && (…)` | 0 (1 in `&&`) | +1 | missing | fails |
| the same through a variable, `var a = Id(order.IsPaid);` | 0 | 1 | missing | fails |
| `T?` with `where T : struct`; an element of a returned `T[]`; a member `V` of a returned `Box<T>` | 0 | 1 | missing | fails |
| a value `a` of `out var a` as the argument, `Id(a) & Id(a)` | 0 | 1 | missing | fails |
| a delegate value `Get(order.F)` | 0 | 1 | missing | fails |
| `Task.FromResult(order.IsPaid).Result` | 0 | 1 | missing | fails |
| `Array.Find(order.Rows, v => v)`, `Array.FindLast(…)` | 0 | 1 | missing | fails |
| `Enumerable.Repeat(order.IsPaid, 2).First()`, also as `foreach (var a in …)` | 0 / 1 | +1 | missing | fails |
| `KeyValuePair.Create(order.IsPaid, order.IsOpen).Key` through a variable | 0 | 1 | missing | fails |
| a lambda argument (`Get(() => order.IsPaid)`, `Task.Run`, `Select`, `GroupBy`, `Aggregate`) | 0 / 1 | +1 | shown | holds |
| `await Task.FromResult(order.IsPaid)`, `Tuple.Create`, `Volatile.Read`, `Interlocked.Exchange`, `Dictionary.GetValueOrDefault(order.Key)` | 0 | 1 | shown | holds |
| the type argument is written or inferred from another argument (`Get<bool>("a", order.IsPaid)`, `Get(order.Key, false)`, `new[] { s }.Append(order.IsPaid).Last()`) | 0 | 1 | shown | holds |
| a generic method that returns `bool` or `int` | 0 | 1 | shown | holds |
| the other side: a value of the member's own type parameter, `M<T>(T a, Order order)`, `a & order.IsPaid` | 0 | 0 | none | holds and must stay |

**Is it a repeat of #1?** By `findings.md`, no: #1 was `GetUndeclaredType` excusing an operator as one on enum flags; #2 is `CanOperandBeBoolean` ruling out a `bool`, one operand is enough, and no operand has an error type. They are related in kind: in both, a stand-in type of the compiler, for a type it could not infer, is read as a real one. I looked at the type the compiler gives to the operands of all probed generic calls and `var` variables: the stand-ins are the type without a name, the one named `var`, and the type parameter. The first two are handled now; I found no fourth.

**Boundary for the owner:** `Id(kind) & Id(Kind.A)` with an undeclared `Kind` shows no line today, only because of #2. The compiler gives neither operand the type `Kind`, so PLAY-024's first case does not hold, and the line appears after a repair, as for `(order.Kind & Kind.A) == Kind.A`.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| An error type names an undeclared type (`GetUndeclaredType`) | the error type's name, now neither empty nor `var` | PLAY-024, first case | agrees; the member access behind it still needs a receiver that can name a type | holds |
| An operator belongs to a numeric test (`IsPartOfNumericTest`), rewritten as a kept recursion | parentheses and `~` up to the next unbound operator, then that one's result | the old walk over `AncestorsAndSelf` | same boundary: every step the old filter skipped lies behind an expression that ended it | holds; 5000 generated members with the same total and the same line |
| An operand can be a `bool` (`CanOperandBeBoolean`), not changed | the compiler's type | PLAY-022, *unknown type* | narrower: misses the type parameter | #2 |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which error types name an undeclared type | `GetUndeclaredType` | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VariablesWhoseTypeCannotBeInferredShowTheLine` | `var` names no undeclared type | no line; seen for all 9 rows before the repair | `AssertLineInPlainClass`, exact total and line | adequate |
| `OtherVariablesWithoutAWrittenTypeShowTheLine` | the other declarations keep the line | no line | same | adequate for its members; no test holds a generic call whose type argument cannot be inferred (#2) |
| `VariablesOfANamedTypeOrComparedWithANumberShowNoLine` | the repair does not go too far | a line for an inferred `Kind` or a numeric test | same | adequate |
| `ValuesThatAreNotOfOneUndeclaredTypeShowTheLine`, row renamed | input and value unchanged | – | same | adequate |

Expected visible values (check 10): all follow from PLAY-024 and decision 18; none is undecided.

## Failure classes dismissed

- FC-046 — the analyzer path is unchanged. The page's own cost, milliseconds, e9b7ab3 / head: `Kind.A1 | …` with 200 flags 308 / 44, with 400 flags 2299 / 44; `o.X1 | …` with 400 2021 / 45; statements `x = (a & a) & o.Xi;` with 400 506 / 503, unchanged as `22` says. The kept recursion is one level deep, because the outermost operator is asked first.
- FC-031 — the changed comments and the two field summaries describe the code.
- FC-015, FC-017, FC-034, FC-035 — see the tables above.
- FC-032 — the cleaner built and tested this code.
- FC-037 — not text-only.
- All others — as in `20-auditor.md`; the repair adds no path to them.

## Architecture findings

_None._

## Hints

- The kept results (`_numericTests`, `_undeclaredTypes`) have no test of their own; existing tests pin the results, not the time. A time-bounded test would be fragile, so I do not ask for one.

## Follow-up candidates

_None._
