Role: auditor
Commit: bab680f4e751cb401db15acf136879f17f983df0
Verdict: pass, text cleanup

## Scope

Repair delta f9aeb96..bab680f (final narrowing round, decisions 31 to 33): two arms of `PlaygroundUnknownNames.GetMarkedName` deleted, three comments, four test rows, PLAY-022, PLAY-024, the change doc. Base cb0ffa5; `git ls-remote` gives the same SHA and it is merged. `50-spec-checker.md` arrived as 1e2c36d meanwhile, the only change on top; I did not read it. The scope did not grow. No intended fix or hoped-for verdict was handed to me. No `scripts/build.sh` or `scripts/test.sh` run.

Run outside the repository, on the cleaner's Release build, through `PlaygroundComplexityCounter.CountAsync`:

- 5313 codes: 33 written types (qualified, `global::`, alias, generic, ambiguous) at each place where a type is written, for the deleted arms.
- About 460 codes for the sentences of PLAY-022 and PLAY-024, among them nine forms of an access in 45 places.
- The codes of #11 also on a build of f9aeb96, in a worktree since removed.

**Previous findings**

| # | Status |
|---|---|
| 1 to 6 | closed, as in `45` |
| 7 | closed by decision 31: PLAY-022 states the limit by its cause, PLAY-024 and the change doc have an example, and its numbers hold (`??=` total 0 and no line, `=` the line, with `Settings` declared total 1). It still has to be named in the PR and the final report |
| 8 | closed: one row for each of the four parts; each fails without its part (`48-test-implementer.md`), and the code confirms why |
| 9 | closed: both arms are gone. Its statement that no code needs them was wrong for one form, see #11 |
| 10 | closed |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 11 | low | PLAY-022, "An error marks a name when it stands at the name itself or at an access that ends in it"; the new last sentence in the summary of `GetMarkedName`; the reason of decision 33. Owners: spec author (spec), implementer (comment) | FC-031, FC-002 | #5 | PR-introduced | The sentence of the spec is wider than the code, and the comment "Where a type is written, it marks only the name itself" is false. For a type that is written as a member of a type parameter, the compiler marks the whole `T.Item` (CS0704). `class Box<T> { T.Item _item; bool Has(bool strict) { return _item.IsOpen & strict; } }` showed the line at f9aeb96 and shows none now, so decision 33's "no visible output changes" does not hold for this form | Text only: narrow the sentence to a member access in an expression, name `T.Item` and `value?.Refresh;` as not marked, correct the comment. Alternative with code: the arm for `QualifiedNameSyntax` back, with a row; it does not cover `value?.Refresh;` |
| 12 | low | PLAY-024, *Why*: "Without an unknown name, an operator or call that is not resolved is a mistake in the code itself, ... except within the limit that PLAY-022 states for a name that no error marks". Owner: spec author | – | – | PR-introduced (the sentence now names its exceptions and leaves one out) | A declaration can also be missing without any name for it in the code. `partial class C { bool M(bool s) => this[0] & s; }` shows total 0 and no line; with the indexer in another part of the type, RH2009 counts 1. `38-auditor.md` and `00-lead.md` list the class (an indexer, a conversion to `bool`, an extension `GetEnumerator`, `GetAwaiter`, `Deconstruct`); the spec does not | Add the case to the sentence: "or where the code uses the missing declaration without writing its name, as an indexer". Text only |

Why both are text cleanup: the behavior is right in each case.

- #11: no declaration in any project makes these names valid, so the project has the same error and the same total, and no wrong total goes without a line. `T.Item` as an expression never showed the line either, because the compiler marks `T` there. I do not rate it as a broken requirement, because "access" does not clearly include a written type, and the example `order.IsPaid` is a member access.
- #12: the rule of PLAY-024 (the line needs an unknown name) is followed; only the reason is incomplete.

Members of #11, by the node an error can mark that ends in a name without a declaration:

| Marked node | Page | |
|---|---|---|
| `T.Item`, `T.Item<int>` as a type: field, parameter, return type, `typeof`, `new`, cast, `is`, type argument, constraint, and the first part of `T.Item.Foo` | no line | differs from the sentence |
| `value?.Refresh;`, `value.A?.Refresh;`, also in `checked { }` and in a `for` header, `value` without a type (CS0201 marks the whole) | no line, unchanged by this round; `value.Refresh;` shows it | differs |
| `unmanaged[Unknown]` (CS8890) | no line | differs; left out on purpose in `46-spec-author.md` |
| the other 32 written types, `global::Unk`, `ali::Unk`, `I3.X` (ambiguous): the name itself has an error, also where a second error marks the whole (CS0538, CS1008) | line | holds |
| `text.Unknown` and `text?.Unknown` with a known `text`, also in parentheses and before `!`, wherever the compiler reaches the name | line | holds |

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which name an error is about (`GetMarkedName`) | a simple name, a member access, a `.Name` behind `?`, through parentheses and `!` | PLAY-022, "the name itself or an access that ends in it" | narrower for the first three rows above | #11 |
| A name that has to match another declaration (CS0115, CS0539, CS8517) | the marked name | PLAY-022, the three kinds it lists | agrees: override of a method, property, event; explicit implementation; a record or `Deconstruct` in a positional pattern; no line for a tuple with swapped names, for an indexer, an operator, CS0506, CS0508, CS0462 | holds |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Unknown name (`GetMarkedName`, `CandidateReason`, `GetDiagnostics`) | `PlaygroundUnknownNames` only | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `OnlyUnknownNameAnywhereShowsTheLine`, 4 new rows | the only unknown name shows the line | the line is missing | `AssertLineBehind`, exact total and line, for an operator and a self-call | adequate. The other side (`lock ((text.Length))`, `lock (text.Length!)`, one extension property) shows no line, measured |

Check 10: the four new expected values follow from PLAY-022, the fifth batch, and decision 30. The changed examples and change-doc rows describe what is built and follow from decisions 31 and 32 under the standing answer.

## Failure classes dismissed

- FC-001: the narrowed guard is #11; no other guard changed.
- FC-031 beyond #11: the other changed comments and the joined summary of the test describe the code. No `TODO`, no tracker number.
- FC-017: see *Assertion adequacy*. FC-015: one owner. FC-032: the cleaner built and tested this code. FC-037: not text-only.
- All others: as in `45-auditor.md`; two deleted `switch` arms add no path to them.

## Architecture findings

- #11, because it repeats the mechanism of #5: the compiler marks a node, and `GetMarkedName` does not map this kind of node to a name. Here no total can be wrong, so refusing the class by the text of PLAY-022 is enough.

## Hints

_None._

## Follow-up candidates

_None._
