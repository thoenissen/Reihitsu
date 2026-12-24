Role: test implementer
Commit: 8c7c41a321197302107f108456fa75589b25dec6 (base; the tests and this handover are the commit on top of it)
Verdict: tests written

Repair round 2, finding 2 of `25-auditor.md`. The finding's suggested change and the repair approach in decision 21 were ignored; the expected values come from PLAY-022 and PLAY-024. Focused class on the unchanged production code: 202 tests, 170 pass, 32 fail (71 rows are new). Each failure is the missing line; the total is asserted before the line and is right.

## Tests

All in `tests/Reihitsu.Playground.Test/ComplexityUnknownTypeTests.cs`, through `AssertLineInPlainClass`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `GenericCallWithoutAnInferredTypeAsAnOperandShowsTheLine` (13 rows) | PLAY-022, PLAY-024 | `AssertLineInPlainClass` | all 13 fail |
| `ValueOfATypeBuiltFromATypeArgumentThatIsNotInferredShowsTheLine` (11 rows) | PLAY-022, PLAY-024 | same | all 11 fail |
| `OtherGenericCallsWithAnUnknownArgumentShowTheLine` (7 rows) | PLAY-022, PLAY-024 | same | passes |
| `GenericCallWithAKnownTypeArgumentFollowsThatType` (10 rows, both outcomes) | PLAY-024 | same | passes; must stay |
| `ValueOfATypeParameterInScopeShowsNoLine` (8 rows: method, class, outer class, local function) | PLAY-024 | same | passes; must stay |
| `OperandWithoutAnInferredTypeFollowsTheTwoCasesOfFlags` (11 rows) | PLAY-024 | same | 3 fail: "generic call and a named type", "two generic calls with values of one type", "generic calls compared with true"; 8 pass |
| `RecursionWithoutAnInferredTypeShowsTheLine` (7 rows) | PLAY-022, PLAY-024 | same | 5 fail (every generic call, as argument or receiver); the 2 `out var` rows pass |
| `RecursionWithAnArgumentOfAKnownTypeShowsNoLine` (4 rows) | PLAY-024 | same | passes; must stay |

The 5 failing recursion rows are not in the auditor's table: PLAY-024 also names a call by the member's own name that does not bind. With `Order` declared behind the code, the page shows one point more for all 5, for the `out var` argument, for the delegate value, and for the operator compared with a generic call (temporary test, removed).

## Not covered, and why

- The type without a name: its positions (one operand, both, next to a named type, compared value, comparison with a number, argument and receiver of a recursion) are pinned by the existing `SpecExample…`, `ValuesThatAreNotOfOneUndeclaredTypeShowTheLine`, and `ComparisonWith…` tests.
- The type named `var`: one operand next to a `bool`, both operands, and the comparison with a number are pinned by the tests of `21`; the new rows add the remaining positions.
- `GroupBy`, `Aggregate`, and `Interlocked.Exchange` of the auditor's holding members: the same outcome as `Select` and `Volatile.Read`, which are pinned.
- A generic method that calls itself with an argument whose type is unknown, as an operand: the call gets the method's own type parameter as its type, and is a possible recursion as well. Not tested and not measured.
- The architecture tests were not run: the lead asked for the focused class only, and no requirement ID is new.

## Commands

`scripts/test.sh --project playground --filter "FullyQualifiedName~ComplexityUnknownTypeTests"`

## Follow-up candidates

_None._
