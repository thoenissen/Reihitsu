Role: auditor
Commit: f70b56057fa8cb0982ef4dc531270c7e1a32f473
Verdict: findings

## Scope

Repair delta 4924a6e..f70b560: `PlaygroundUnknownTypes.cs` (new), `PlaygroundUnknownNames.cs`, `ComplexityUnknownTypeTests.cs`, two code-owner lists; no requirement changed, no growth of scope. `git ls-remote` gives `origin/main` a957f4a, and it is merged. `30-spec-checker.md` arrived as 0671663 during the audit; it changes no audited file. No intended fix, suspected cause, or hoped-for verdict was handed to me.

Run outside the repository and removed: 109 codes through `PlaygroundComplexityCounter`, built at 4924a6e ("before") and at this head, most also with the unknown types declared behind them ("project"), so "the total differs" is measured. No repository script was run.

**Previous findings.** #1: closed, no `var` stand-in names a type. #2: closed, every member it listed is pinned by a test of `26` or takes the same path; a member it did not name fails as #4. Hint 1 of `25`: unchanged.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | high | `PlaygroundUnknownTypes.HasUnknownName` / `IsUnknownName`, as read by `IsInferredFromUnknown` (line 423, new in this repair), `CanOperandBeBoolean`, `IsUnknownArgument`, `IsUnknownReceiver`; no test. Owners: test implementer, then implementer | FC-001, FC-016 | – (see below) | same requirement (PLAY-024); in part a regression of this repair | An expression counts as unknown only when a name in it has an unknown type **of its own**. An unknown type that comes in another way is not seen: from the base type of a known type, or as the written type of an indexer, a delegate, or an operator. Since this repair, a variable is unknown only when its declaration holds such a name, so code that showed the line at 4924a6e lost it. `class Node { public NodeCollection Children { get; } bool M(bool s) { foreach (var c in Children) { c.M(s); } return s; } }  class NodeCollection : Collection<Node> { }` without `using System.Collections.ObjectModel;` shows `M: total 1` and no line; with the `using`, RH2009 counts 2. This is usual code, and a missing `using` is the case PLAY-022 itself names. PLAY-024's `Inherited` shows that an unknown base type is an unknown name. Members below | Ask by the cause: an expression whose own type is undeclared needs no name to be unknown; where its type is missing or a stand-in, a value of a type with an unknown base type, interface, or constraint counts as unknown. Pin the members, and the boundary `var a = null` |
| 4 | high | `PlaygroundUnknownTypes.IsLeftOpen`, `IsSymbolLeftOpen`, `LeavesOpen` (lines 320 to 404). Owner: lead first (repeat), then implementer and test implementer | FC-044 | #2 | same requirement (PLAY-024) | The three methods replay the compiler's type inference for a generic method that calls itself, declaration form by declaration form, and the replay misses members in both directions. `T[] M<T>(T w, Order o, bool a) { M(w, o, a); var q = from b in M(o.X, o, a) select b & a; return null; }` shows `M: total 1` and no line; with `X` a `bool` it is 2. Members below | Refuse the class by a cheap check on its cause instead of more reasoning; see *Architecture findings* |

Members of #3. "Before" is 4924a6e. `Entity` is undeclared; `Flags : Entity`, `Nodes : Entity`, and `L : List<Order>` are declared in the code.

| Input | Page / project | Before | Now |
|---|---|---|---|
| `foreach (var a in this)`, or over a value whose class or interface has an undeclared base; `a & s`, `M(a)`, `a.M()` | 1 / 2 | line | **missing** |
| `var a = f[0]`, `this[0]`, `base[0]`, `new Flags()[0]`, `l[0][1]`, on an interface with an undeclared base; then `a & s`, `M(a, f)` | 0 / 1 | line | **missing** |
| `var a = await f`, `var a = !f`, `var a = f < f`; `new { V = f[0] }`, then `a.V & s` | 0 / 1 | line | **missing** |
| `T` with `where T : Entity`: `foreach (var a in t)`, `var a = t[0]` | 1 / 2, 0 / 1 | line | **missing** |
| the same without a variable: `this[0] & s`, `f[0] & s`, `Id(f[0]) & s`, `await f & s`, `!f & s`, `f < f & s`, `f & s`, `M(f[0], f)`, `M(n.Children[0])` | 0 / 1 | missing | missing |
| a value of type `T` with `where T : Entity` as an operand (`t & s`) or as the receiver of a call of the member (`t.M(t)`) | 0 / 1 | missing | missing |
| a written undeclared type that no name shows: `this[0]`, `box[0]` (`Order this[int i]`), `l[0]` (`L`), `d()` (`delegate Order D()`), `a + b`, `!a` (`static Order operator …`), `await v`; as an operand, and `box[0]`, `this[0]`, `l[0]` as an argument or receiver of the recursion | 0 / 1 | missing | missing |
| holds: a member by name (`f.X`), deconstruction, `from a in f`, `l.Where(…)`, a field written as `Collection<Node>`, `Load()`, and `var a = box[0]`, `var a = d()`, `foreach (var a in l)`, whose variable has the undeclared type itself | | line | line |
| other side, holds: `(f[0] & g[1]) != 0`, `var a = f[0]; a & 4`, `var a = G(f); s && a > 1`, `var a = G("x")` with a wrong argument | equal | none | none |

Members of #4, in a generic method `M<T>` that calls itself with `o.X` of an unknown type, the result next to a `bool`:

| Form | Page / project | Line | |
|---|---|---|---|
| `from b in M(…)`, lambda parameter `M(…).Select(b => b & a)`, `M(…) is var b`, `var (b, d) = M(…)` | 1 / 2 (`is var` 2 / 3) | missing | fails |
| another argument without a type, `M(default, o.X, o, a)`; the receiver of an extension block, `o.X.M(o, a)` | 1 / 2 | missing | fails |
| the call stands inside an expression whose type is certain: `M(w, M(o.X, o.X, o, a), o, a)`, `Id<T>(M(o.X, o, a))`, `a ? w : M(o.X, o, a)` | equal | shown | fails (the other way) |
| direct, variable, `foreach`, `out var`, tuple, array, lambda body, `?:` of two such calls, `List<T>`, `params`, named argument, two type parameters, through `Id(…)` | 1 / 2 | shown | holds |
| the type argument comes from another argument; a parameter assigned from the call | equal | none | holds |

**Are they repeats?** #4 is: an operand's type parameter is taken for a real type although the compiler left it open, which is #2 in another shape. #3 is not, by `findings.md`: there the type is recognized as unknown, and the question "does the expression hold an unknown name" gives the wrong answer; #1 and #2 failed at reading the type. The lead should know, though, that all four come from one approach, a model of what the compiler would do with a declaration it does not have.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| An expression holds an unknown name (`HasUnknownName`) | the own type of each name in it | `HasUnknownMembers`, which also reads base classes, and is asked for a receiver only | disagree | #3 |
| A type has unknown members (`HasUnknownMembers`) | the type and its base classes | PLAY-022: also base interfaces and constraints | narrower | #3 |
| A symbol is unknown (`IsInferredFromUnknown`) | names in its declaration; before the repair, its error type was enough | as above | narrower than before | #3 |
| A type parameter in scope was left open (`IsLeftOpen`) | calls and variables below the expression | the compiler's inference | differs both ways | #4 |
| A type parameter is in scope (`IsInScope`) | the declaration around it, every part of a partial type, extension blocks | the compiler's scope | agrees | holds |
| An error type names a type of the code (`IsUndeclaredType`) | its name | PLAY-024, first case | agrees, one owner for both classes | holds |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Undeclared type, stand-in | `PlaygroundUnknownTypes` | one owner |
| Unknown name or type | `PlaygroundUnknownTypes`; the private copies left `PlaygroundUnknownNames` | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| the eight methods of `26` | PLAY-024 for open type arguments, both sides | line missing (32 rows, seen by `26`) or shown | `AssertLineInPlainClass`, exact total and line | adequate for their members |
| `RecursiveGenericCall…` (two), `RecursiveGenericExtensionMethod…` | the same for a self-call | same (8 rows, seen by `28`) | same, `AssertLineOfSource` | adequate for their members; the forms of #4 are not in them |
| `CallOfAMethodFollowsItsReturnType` | a written return type | same (4 rows, seen by `28`) | same | adequate; the indexer, the delegate, and the operator are missing (#3) |
| `VariableWithoutATypeShowsTheLineOnlyWithAnUnknownName` | no line without an unknown name | a line (3 rows, seen by `28`) | same | adequate, but it pins the narrowing only for `null` and `default`; no test holds a variable from a value with an unknown base type, so the regression of #3 stayed green |

Expected visible values (check 10): all follow from PLAY-022 and PLAY-024; none is undecided.

## Failure classes dismissed

- FC-046: a recursive generic call nested 20 deep in itself takes no measurable extra time against 4924a6e; the results per variable are kept. The analyzer path is unchanged.
- FC-002, FC-003: the other boundaries of the new predicates hold, see *Guard scope*.
- FC-015, FC-017: see the tables above.
- FC-031: the summaries and comments describe the code.
- FC-032: the cleaner built and tested this code.
- FC-037: not text-only.
- All others: as in `20-auditor.md`; the repair adds no path to them.

## Architecture findings

- **#4: `LeavesOpen` replays the compiler's generic inference** (a component predicts what another computes, FC-044), and it repeats #2. A second list of declaration forms would miss the next one. The input is very rare: a generic method that calls itself with a value of an unknown type and combines the result with `&`, `|`, or `^`. Two cheap refusals, both of which delete the three methods and `_openSymbols` (about 100 lines): (a) a type parameter in scope is always a known type, so the line is missing for the whole class, as at 4924a6e; (b) it is a stand-in wherever the member holds a self-call of that method that does not bind and has an unknown argument, so the line shows for the whole class, also at a few operators on real values of `T`. Either one departs from PLAY-024 as written and from tests of `28`, so it needs a sentence there, like the one about `Settled`; whether that puts a visible output in question is the lead's decision.

## Hints

- `GetParameter` in `PlaygroundUnknownTypes` maps arguments to parameters and decides nothing about unknown types; it is there because both classes need it. With #4 refused it has one caller again and can move back.

## Follow-up candidates

_None._
