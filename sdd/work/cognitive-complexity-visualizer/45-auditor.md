Role: auditor
Commit: f9aeb966986835e81ea02cd63f77c620e3a9405e
Verdict: findings

## Scope

Repair delta def49dc..f9aeb96 (repair round 3): `PlaygroundUnknownNames.UsesUnknownName` with `IsAboutUnknownName` and `GetMarkedName`, the tests of `40` and `42`, PLAY-022, PLAY-024, the change doc, one paragraph of the guide. Base cb0ffa5; `git ls-remote` gives the same SHA and it is merged. `44-spec-checker.md` arrived as a1f09f0 meanwhile, the only change on top. The scope did not grow. No intended fix or hoped-for verdict was handed to me.

Run outside the repository, on the cleaner's Release build:

- About 1600 written codes through `PlaygroundComplexityCounter`: 84 contexts of an expression with 13 forms of it, 195 single places of an unknown name, 123 codes with mistakes but no unknown name, and 190 codes with lambdas and other target-typed values.
- 13 645 mutations: one name in use in `src` (737 files, no compiler error before) was replaced by an undeclared one, and the page's check was asked. Every one was seen except the 166 that rename a file's own namespace, which is no error, and one, which led to #7.
- One run of `ComplexityUnknownTypeTests` in a worktree, since removed, with six parts of the new code deleted (#8).

**Previous findings**

| # | Status |
|---|---|
| 1 to 4 | closed, as in `38`; the code they concern is unchanged |
| 5 | closed: every failing member of its table shows the line now, and the members that held still do |
| 6 | closed by decision 28: PLAY-024 states that the reported name and the written name must be equal; five rows pin it |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 7 | medium | PLAY-022 ("Where the compiler reports no error for a name, the name is not unknown ... because the mistake is where the value is declared"), *Three limits* in the change doc, `PlaygroundUnknownNames.UsesUnknownName`. Owner: lead, then spec author (limit stated) or test implementer and implementer (line shown) | FC-044 | #5 | same requirement (PLAY-024) | In some places the compiler rejects a lambda only as a whole and reports nothing for the names in it. An undeclared type there is not seen, the total is wrong, and no line says so. `class A { Func<string, bool> _f; void M(bool strict) { _f ??= x => Settings.On & strict; } }` shows `M: total 0` and no line; with `Settings` in another file the code compiles and RH2009 counts 1. The code follows the new sentence of PLAY-022, so this is not a high finding. But the reason the sentence gives, a mistake in the code itself, is false here, and neither the maintainer nor decision 26 was shown this case (`41` names only a lambda for a parameter that is no delegate, which is a mistake in the code). The fifth batch gave "a wrong total without one misleads" as its reason | Either state the limit by its cause in PLAY-022 and the change doc and name it in the final report, or show the line when an error covers an anonymous function that holds a name without a declaration, while `var f = x => x.Foo;` stays without the line. The first is text only |
| 8 | medium | `IsAboutUnknownName`, `GetMarkedName`; `OnlyUnknownNameAnywhereShowsTheLine`. Owner: test implementer | FC-017 | – | PR-introduced | Four parts of the new code have no test. With `CS0430`, `CS9339`, and the parenthesis and `!` arms deleted, all 337 tests of the class pass, but the line is missing for `extern alias Foo;`, for `text.X` with two extension properties `X`, for `lock ((text.Unknown))`, `using ((text.Unknown))`, and `lock (text.Unknown!)` | One row for each of the four in `OnlyUnknownNameAnywhereShowsTheLine` |
| 9 | low | `GetMarkedName`, the arms for `QualifiedNameSyntax` and `AliasQualifiedNameSyntax`. Owner: implementer | – | – | PR-introduced | I found no code that needs them: with both deleted, all tests, all my written codes for such names, and 7068 mutations give the same result. The compiler marks the name itself in a type | Delete them, or add a row that fails without them |
| 10 | low | `<returns>` of `GetUndeclaredType` and `ReadOperand`. Owner: implementer | FC-031 | – | PR-introduced | "The type as the code writes it" contradicts the new PLAY-024 and the code: for a variable, it is the name the compiler reports (`Kind` for `global::Kind kind`), which is the point of decision 28 | "by the name the compiler reports or the code writes". Comment only |

Members of #7. In each, `Settings` or the extension method is the only unknown name of the code. The project total was measured for `??=`, `??`, the tuple in a method argument, `?:`, and `switch`, with an operator, and for `??=` also with a self-call:

| Place of the lambda | Page / project | Line | |
|---|---|---|---|
| right side of `??=` | 0 / 1 | missing | fails |
| right side of `??`: `(f ?? (x => Settings.On & strict))(t)` | 0 / 1 | missing | fails |
| in a tuple that is an argument, or an element of a collection initializer: `l.Add((1, x => ...))`; assigned to a nullable tuple | 0 / 1 | missing | fails |
| in a `?:` or a `switch` expression that is an argument | 1 / 2 | missing | fails |
| in a tuple in an arm of a `switch` expression without a target type; the arm `(structDeclaration.ConstraintClauses, clauses => ...)` of `GenericConstraintLineBreakRewriter`, which the mutations found (CS8135) | – | missing | fails |
| the same with a parameter type `(string x) => ...`, with a block, as `delegate (string x) { ... }`; with `x.Unknown()`, `System.Settings.On` | – | missing | fails |
| in an assignment, `return`, an argument, a collection expression, an array, an initializer, a cast, `new(...)`, `Select`, `Where`, `Join`, `Task.Run`, `Lazy`, `Thread`, a query, an event, an expression tree, `return` of a tuple, a `?:` or `switch` with a target type | – | shown | holds |
| no lambda: `f ??= [Settings.On & s]`, `G((1, new() { X = Settings.On & s }))`, an interpolated string, and 9 more | – | shown | holds |
| any of the failing places, when another unknown name stands in the code (`Order _o;`) | 0 | shown | holds |

**Is #7 a repeat?** Yes. As in #5, the page looks for an unknown name only where a compiler error marks it, and the error is elsewhere. The enumeration of #5 did not name it.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which name an error is about (`GetMarkedName`) | the last name of the marked node, through parentheses and `!` | PLAY-022, a name with an error | agrees | holds, #9 |
| Same | errors that mark a node around a lambda | PLAY-024, a name anywhere | narrower | #7 |
| No declaration for the name (`IsUnknown`, unchanged) | no symbol and no candidate, or ambiguous | PLAY-022 | agrees | holds |
| Codes read by number: CS0115, CS0430, CS0539, CS8517, CS0121, CS9339 | the marked token or name | decision 30, PLAY-022 | agrees; an indexer or operator that overrides nothing shows no line | holds, #8 |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Unknown name (`CandidateReason`, `GetDiagnostics`) | `PlaygroundUnknownNames` only | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `OnlyUnknownNameAnywhereShowsTheLine` | the only unknown name shows the line, wherever it stands | the line is missing | `AssertLineBehind`, exact total and exact line, for an operator and a self-call | strong for its 62 rows; four parts of the code have none (#8) |
| `KnownNameAtSuchAPlaceShowsNoLine`, `MemberOfAValueWithoutATypeIsNoUnknownName` | a declared name, or a member without its own error, shows no line | a line | same | adequate |
| `OnlyUnknownNameInAnOperandShowsTheLine`, `OnlyUnknownNameInACallShowsTheLine` | the same inside the operand or call | the line is missing | `AssertLineInPlainClass` | adequate |
| `SpecExampleMemberOfAValueWithoutAType`, `CallInAnExplicitImplementationShowsNoLine`, `UndeclaredTypeReportedWithAnotherNameShowsTheLine` | the three new examples, both sides | the other line | exact total and line | adequate |

Check 10: every new expected value follows from PLAY-022 and PLAY-024, the fifth and sixth batch, or decisions 25 to 30 under the standing answer. No test pins the missing line of #7.

## Failure classes dismissed

- FC-001, FC-002: see *Guard scope*.
- FC-031 beyond #10: the new summaries, the comments, and the corrected sentence of the guide describe the code. No `TODO`, no tracker number.
- FC-046: a member with 8000 compiler errors and no unknown name takes 3 s, with the compiler's own work in it.
- FC-015: one owner. FC-032: the cleaner built and tested this code. FC-037: not text-only.
- All others: as in `38-auditor.md`; the repair adds no path to them.

## Architecture findings

- #7, because it repeats the class of #5: the compiler decides where it puts an error, and `UsesUnknownName` assumes that each unknown name has one of its own. The input is in the finding. `repairs.md` leaves no fourth round, so the limit in the spec is the smallest way out.

## Hints

- `44-spec-checker.md` reports where PLAY-022's text and the unneeded lines differ (its findings 1 and 2); I do not number that again. Further members, each a mistake in the code itself: `F().Foo()` on a `void F()`, `null.Foo()`, `(x => x).Foo()`, and `var` as the type of a field or parameter. Harmless, as decision 30 says.
- An ambiguous constructor, `new A(null)`, shows no line, while the ambiguous call `F(null)` does. The name `A` has a declaration, so PLAY-022 allows it.
- The summary of `UndeclaredTypeReportedWithAnotherNameShowsTheLine` has a line break after "A".

## Follow-up candidates

_None._
