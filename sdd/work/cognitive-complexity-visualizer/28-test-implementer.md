Role: test implementer
Commit: 718cd26749b3978c79a87033200528598f3a12de (base; the tests and this handover are the commit on top of it)
Verdict: tests written

Repair round 2, decision 23. The expected values come from PLAY-024. The verdicts of `27` (line / no line) were not used as the source; they agree. Focused class on the current code: 236 tests, all pass (34 rows are new).

## Tests

All in `tests/Reihitsu.Playground.Test/ComplexityUnknownTypeTests.cs`. "Before" is the code before the repair (`2a73a1e`), run in a temporary worktree; every failure there is about the line, not the total.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RecursiveGenericCallWithAnUnknownValueAsAnOperandShowsTheLine` (6 rows: operand, variable, `foreach`, inside a local function, generic local function, variable in one) | PLAY-022, PLAY-024 | `AssertLineInPlainClass` | passes; before: all 6 fail |
| `RecursiveGenericCallWithAKnownTypeAsAnOperandShowsNoLine` (9 rows: the same forms with a value of `T`, written `<T>`, known argument next to an unknown one, compared with a number) | PLAY-024 | same | passes, also before |
| `RecursiveGenericExtensionMethodAsAnOperandFollowsItsArgument` (5 rows, both sides) | PLAY-022, PLAY-024 | `AssertLineOfSource` | passes; before: the 2 rows with an unknown value fail |
| `CallOfAMethodFollowsItsReturnType` (10 rows, both sides) | PLAY-024 | `AssertLineInPlainClass` | passes; before: 4 of the 5 rows with the line fail, "variable" passes |
| `VariableWithoutATypeShowsTheLineOnlyWithAnUnknownName` (4 rows, both sides) | PLAY-024 | same | passes; before: the 3 rows without the line fail |

Checked with a temporary test: for each of the 14 rows that show the line, a declaration of the unknown names raises the total by one, so PLAY-024 requires the line. The recursion rows already have their point, or stand in a local function, so the line comes from the operator alone.

## Not covered, and why

- An anonymous member and a partial method, also named in `27`: not among the three forms of this worklist, and not run.
- `var a = null` next to an unknown operand (`a & order.IsPaid`): not tested and not measured; the declaration compiles in no project.
- The overload that a stand-in makes the compiler choose (`27`, *Disputed tests or scope*): PLAY-024 speaks only of a call that does not bind.
- The architecture tests were not run: the lead asked for the focused class only, and no requirement ID is new.

## Commands

`scripts/test.sh --project playground --filter "FullyQualifiedName~ComplexityUnknownTypeTests"`

## Follow-up candidates

_None._
