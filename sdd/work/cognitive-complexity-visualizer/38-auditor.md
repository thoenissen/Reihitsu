Role: auditor
Commit: def49dcbe470806dcd5bce399a0172850e7f708d
Verdict: findings

## Scope

Delta f70b560..def49dc: the structural change of decision 24 (`PlaygroundUnknownNames` rewritten, `PlaygroundUnknownTypes` deleted, `CognitiveComplexityWalker` and the counter), `ComplexityUnknownTypeTests`, PLAY-022, PLAY-024, change doc, guide; judged by the amended PLAY-024. Base cb0ffa5 (`git ls-remote` gives the same SHA; it is merged). The merge 075c1a3 touches no file of the run in `src`. `37-spec-checker.md` arrived as f46cd6b meanwhile. No growth of scope. No intended fix, suspected cause, or hoped-for verdict was handed to me.

Run outside the repository and removed:

- about 260 written codes and 4000 generated members through `PlaygroundComplexityCounter` of the cleaner's Release build, the generated ones and many of the others also with the unknown types declared behind them ("project"), so "the total differs" is measured
- 68 of the written codes also through a build of f70b560
- the page, published in Release from def49dc, in the preinstalled Chromium

No `scripts/build.sh` or `scripts/test.sh` run was needed.

**Previous findings**

| # | Status |
|---|---|
| 1 | closed: `var` names no undeclared type; pinned |
| 2 | closed: an operator on such a generic call is not resolved, so it shows the line; pinned |
| 3 | closed: the unknown name may stand anywhere; the listed members are pinned or take the same path |
| 4 | closed: the replay of the inference is deleted. The members that showed an unneeded line are what PLAY-024 now asks for |

**The rule itself holds.** In the 4000 generated members (operators, calls, variables, lambdas, `foreach`, local functions), 3373 have another total in the project, and each of them shows the line.

**Page in Chromium.**

| Checked | Result |
|---|---|
| On load | box unticked, 0 requests for the type information; 1 after the tick, none later |
| `Sum` | the seven lines of notes of PLAY-017, each on its line of code, no line below the button |
| `Package`, `Load`, `Mark` | the total of the spec and the exact text of the line |
| `OnLoad`, `(kind & Kind.A) == Kind.A`, `Text` alone | the total of the spec, no line |
| Input with a syntax error; box unticked and ticked again | no notes; notes gone and back |
| "Format" on the 700-line walker | 0.9 to 1.8 s unticked, 1.1 to 1.9 s ticked, 3.1 s the first time |
| Browser console | no error |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 5 | high | `PlaygroundUnknownNames.UsesUnknownName` (its summary too); `UnresolvedCodeShowsTheLineOnlyWithAnUnknownName` has no such row. Owners: test implementer, then implementer | FC-001, FC-044, FC-031 | – (see below) | same requirement (PLAY-022, PLAY-024); regression of 34f1cc2 | The page looks for an unknown name only where a compiler error covers exactly the name. For two common forms the compiler marks more than the name, so the name is not seen, and when it is the only unknown name of the code, the line is missing. `class C { bool? M(List<int> values, bool? strict) { return values?.IsSorted() & strict; } }` shows `M: total 0` and no line, also in the browser; with the extension method `IsSorted` in another file RH2009 counts 1. With `.` instead of `?.` the line is there. f70b560 showed it for every failing member below | Decide it by the name, not by where the error is: the last name of the marked node (`?.Name`, `A.Name`) is asked like a name that is marked itself. Pin both forms, for an operator and for a self-call; correct the summary "The compiler reports an error at each" |
| 6 | medium | `PlaygroundUnknownNames.GetUndeclaredType` (`type.ToDisplayString()` against `memberAccess.Expression.ToString()`); no test. Owner: spec author, or the implementer if the lead keeps the sentence | FC-002 | – | same requirement (PLAY-024, second exception) | PLAY-024 says that `T` is the same type where the code writes the same name. The class compares the name the compiler displays with the name the code writes, and these differ for some forms, so a line shows that the exception rules out. `class C { bool M(global::Kind kind) { return (kind & global::Kind.A) == global::Kind.A; } }` shows the line. Only an unneeded line, never a missing one, and the forms are rare, so no high finding | Say in PLAY-024 that the name is the one the compiler reports, so such forms show the line in doubt; no code for them |

Members of #5; every total was measured, and the unknown name is the only one in the code:

| Form | Page / project | Line | |
|---|---|---|---|
| a member of a known type after `?.`: `v?.IsSorted()`, `v?.IsSorted<int>()`, `v?.Trim()?.IsBlank()`, a property; the member of another part of a partial type, `other?.IsPaid`; as an operand, in `??`, behind `await`, in a lambda | 0 / 1 | missing | fails |
| the same as an argument or receiver of a self-call: `M(v?.Head(), v)`, `s?.Next().M(b)`, `var n = s?.Next(); n.M(b)` | 0 / 1 | missing | fails |
| a type written with a known namespace in an expression: `System.Windows.Forms.Control.IsKeyLocked(1) & s`, `global::System.Settings.Enabled`, `Core.Settings.Enabled` in the namespace `App`, `App.Settings.Enabled`; the same as an argument, `M(System.Settings.Next)` | 0 / 1 | missing | fails |
| by the same place of the error, measured without a total: `case System.Unk.X:`, `[Obsolete(System.Unk.X)]`, `nameof(System.Unk)`, `System.Unk<int>.F()`, `text?.Foo = 1` | – | – | fails |
| `v.IsSorted()`, `v?.ToString().IsSorted()`, `v?[0].IsBlank()`, `other.IsPaid`, `pointer->Paid`, `global::Settings.Enabled`, `new System.Settings().Enabled`, `S.Inner.Enabled` with a known class `S`, `{ Paid: var p }`, a query, a list or relational pattern | 0 / 1 or not measured | shown | holds |
| about 110 other places of a name: types of every declaration, constraints, base types, attributes, `using` of every kind, casts, patterns, initializers, `with`, named arguments, `goto`, `ref`, `out`, lambdas, unreachable code | – | shown | holds |

**Is #5 a repeat?** By `findings.md`, no: #3 was about which expression counts as unknown, a question that is gone; here the name is asked correctly and the search never reaches it. The code is new. In kind it is what decision 24 removed, an assumption about the compiler (where it puts its errors) instead of its answer; the suggested change removes the assumption.

Members of #6: `global::Kind`, `global::Ns.Kind`, `using K = Ns.Kind;` with `K k` and `K.A`, `Sub.Kind` where the code declares the namespace `App.Sub`, and a comment inside the name all show the line. `Flags<int,string>` does not on the page, because the output is formatted. All of them did so at f70b560 already. Holds: `Kind?`, `kind.Value`, `#nullable enable` in eleven forms, `@Kind`, nested types, generic types, `Ns.Kind`.

Findings 1 to 3 of `37-spec-checker.md` hold too and are not numbered again. On its finding 1, the output is right and only the text and a test are missing: no call can bind to an explicit implementation, so the total never differs. Its finding 2 has a second member: `Foo` in `var f = x => x.Foo;`.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The code uses an unknown name (`UsesUnknownName`) | names that an error covers exactly | PLAY-022, a name anywhere | narrower | #5 |
| A name is unknown (`IsUnknown`) | no symbol and no candidate, or ambiguous | PLAY-022 | agrees | holds |
| An operator or call is resolved (`IsResolved`) | the reported symbol, or `LateBound` | walker `IsLogicalOperator`, `IsRecursion` | agrees: whatever the walker counts is resolved | holds |
| The scored part (`HasUnresolvedPart`) | the body without the inside of local functions | walker `VisitLocalFunctionStatement`; `CognitiveComplexityJudgment.Body` | same span; a constructor initializer, an attribute, and an enum value are in neither | holds |
| Own name (`GetInvokedName`), `base` | the name; parentheses around `base.M` | walker, same helper | agrees | holds |
| Recursion counts already | the increment with a name as its token | walker, the only such increment | agrees | holds |
| Cannot be a `bool` (`HasOtherBuiltInType`) | the reported type, through `T?`, `~`, and operators that are not resolved | PLAY-024, first exception | agrees | holds |
| One undeclared type (`GetUndeclaredType`) | displayed name or written name | PLAY-024, second exception | narrower | #6 |
| Compared with a number (`IsPartOfNumericTest`) | upwards through parentheses, `~`, and the three operators | PLAY-024, third exception | agrees | holds |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Unknown name, undeclared type, resolved | `PlaygroundUnknownNames` | one owner |
| What counts, the name of a call, `T?`, parentheses | `CognitiveComplexityWalker`, used by the page | one owner; no user of the deleted parts is left |
| Numeric types | `PlaygroundUnknownNames.IsNumeric` | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `UnresolvedCodeShowsTheLineOnlyWithAnUnknownName` | an unknown name anywhere in the code shows the line | the line is missing | `AssertLineOfSource` | weaker: five places of the name, all marked exactly (#5) |
| `ValuesOfOneUndeclaredTypeShowNoLine` | the same written name is the same type | a line | `AssertLineInPlainClass` | adequate for its forms; none of #6 |
| the other new and changed tests of `34` | the two conditions and the five exceptions, both sides | a line too many or missing; 51 rows failed before the change | the same, exact total and exact line | adequate |

Expected visible values (check 10): all follow from PLAY-024, the fifth and the sixth batch. None is undecided.

## Failure classes dismissed

- FC-046: 250 to 2000 operands in one operator chain, 2000 members, 2000 unknown calls: no quadratic growth, at most 0.33 s. 500 operands nested to the right: 38 ms. The analyzer path only lost code.
- FC-002, FC-003 beyond #6, FC-015: see the tables.
- FC-016, FC-027: operators and calls in every judged member kind, initializers, lambdas, and nested local functions follow the walker.
- FC-023, FC-024, FC-025: `@Kind`, `partial`, explicit implementations, local functions with the same name as their method hold.
- FC-031 beyond #5: the other summaries and comments describe the code. No `TODO`, no tracker number.
- FC-032: the cleaner built and tested this code. FC-037: not text-only. FC-034, FC-035: the expected values come from the spec, not from a build.
- FC-045: the exceptions read an expression's own type, as PLAY-024 says.
- All others: as in `20-auditor.md`; the change adds no path to them.

## Architecture findings

_None._ That of decision 24 is resolved; #5 is a local defect.

## Hints

- For the report on differing totals: a missing declaration that the code uses without a name shows no line, as PLAY-024 says, although the total differs. Measured on types the code declares: an extension `GetAwaiter`, `GetEnumerator`, or `Deconstruct`; and in the other part of a partial type, a conversion to `bool` or an indexer. f70b560 showed the line for `Deconstruct` only.
- `var x = 1;` as a field makes `var` count as an unknown name, and `Text(nameof(v))` would do the same to `nameof` if #5 were repaired by asking every name inside a marked span. Both need a mistake in the code itself; an unneeded line at most.

## Follow-up candidates

_None._
