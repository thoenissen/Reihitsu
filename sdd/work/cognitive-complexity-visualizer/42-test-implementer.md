Role: test implementer
Commit: the commit that adds this file
Verdict: tests written

Repair round 3, decision 30. No intended fix or hoped-for verdict was handed to me.

## Tests

All are new rows in `tests/Reihitsu.Playground.Test/ComplexityUnknownTypeTests.cs`, with the helper `AssertLineBehind`: the name is the only unknown one of the code, and each row runs with an unresolved operator and with an unresolved self-call.

| Test | Requirement / failure class | New rows | Expected now |
|---|---|---|---|
| `OnlyUnknownNameAnywhereShowsTheLine` | PLAY-022, PLAY-024, decision 30 | 9: override and explicit implementation (each without a member of that name, and with other parameters), ambiguous call `F(null)`, wrong name in a positional pattern, unknown member in `lock`, `using`, and `await using` | pass |
| `KnownNameAtSuchAPlaceShowsNoLine` | PLAY-022, PLAY-024, decision 30 | 7: override of a member that is not virtual, matching explicit implementation, `F(null)` that the compiler can choose, right names in a positional pattern, `text.Length` in `lock`, `using`, and `await using` | pass |

The class passes: 337 of 337. The rows pin behavior that exists since `41-implementer.md`, so none was seen failing.

## Not covered, and why

- The two known limits of decision 30 (`lock (value.Foo)` on a value without a type, an extension method of another receiver): they stay, but no requirement states them, so no test pins them.
- Two declared names swapped in a positional pattern: a reading in `41-implementer.md` that decision 30 does not name.
- `scripts/test.sh --project architecture` was not run: the lead asked for the focused class only.

## Commands

`scripts/test.sh --project playground --filter "FullyQualifiedName~ComplexityUnknownTypeTests"`

## Follow-up candidates

_None._
