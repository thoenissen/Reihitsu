Role: test implementer
Commit: 98a7d81 (the tests and this handover are the commit on top of it)
Verdict: tests written

Repair round 3, decisions 25 to 29. Expected values come from PLAY-022 and PLAY-024 as 98a7d81 states them. `38-auditor.md` suggests a change for finding 5; I did not use it for an expected value.

Focused class on the current code: 321 tests, 288 pass, 33 fail. All 33 fail because the line is missing, after the assertion of the total passed.

## Tests

All in `tests/Reihitsu.Playground.Test/ComplexityUnknownTypeTests.cs`; every one asserts the exact total 0 and the exact line.

| Test | Requirement / failure class | Rows | Helper | Expected now |
|---|---|---|---|---|
| `OnlyUnknownNameAnywhereShowsTheLine`: one position of the name per row, outside the scored class | PLAY-022, PLAY-024, finding 5 | 53 | `AssertLineBehind` (new; each row with an unresolved operator and with an unresolved self-call) | 20 fail |
| `OnlyUnknownNameInAnOperandShowsTheLine` | PLAY-022, PLAY-024, finding 5 | 10 | `AssertLineInPlainClass` | 6 fail |
| `OnlyUnknownNameInACallShowsTheLine`: argument, receiver, the own name itself | PLAY-022, PLAY-024, finding 5 | 10 | `AssertLineInPlainClass` | 7 fail |
| `KnownNameAtSuchAPlaceShowsNoLine`: the other side, known names used wrongly at the same places, `nameof`, `dynamic` | PLAY-022, PLAY-024 | 7 | `AssertLineBehind` | pass |
| `MemberOfAValueWithoutATypeIsNoUnknownName`: `value.Unknown()`, `value?.Unknown()`, `value => value.Unknown` | PLAY-022, PLAY-024, decision 26 | 3 | `AssertLineBehind` | pass |
| `SpecExampleMemberOfAValueWithoutAType` (`Refresh`, both sides) | PLAY-022, PLAY-024, decision 26 | 2 | `AssertLineInPlainClass` | pass |
| `CallInAnExplicitImplementationShowsNoLine` (`IOrders.Find`; implicit; operator in an explicit one) | PLAY-024, decision 25 | 3 | `AssertLineOfSource` | pass |
| `UndeclaredTypeReportedWithAnotherNameShowsTheLine` (`IsA`, `global::`, alias, partly written namespace; no line for `Shop.Kind`) | PLAY-024, decision 28 | 5 | `AssertLineOfSource` | pass |

The failing rows are the names after `?.` on a known type, and those behind a known namespace in an expression (also in `nameof`, `case`, an attribute argument, a default value, an enum value). A row of `AssertLineBehind` stops at the operator, so its self-call was not seen failing; `OnlyUnknownNameInACallShowsTheLine` shows that failure.

## Not covered, and why

- A name in a documentation comment (`cref`): the compiler reports no error for it, so PLAY-022 does not call it unknown.
- `IsA` with `Kind.A`: pinned by `Same` in `SpecExampleEnumFlagsShowNoLine`.
- The guide's sentence (decision 29): text only.
- Line endings, comments, directives: the rule reads no trivia.
- `scripts/test.sh --project architecture` was not run: the lead asked for the focused class only.

## Commands

`scripts/test.sh --project playground --filter "FullyQualifiedName~ComplexityUnknownTypeTests"`

## Follow-up candidates

_None._
