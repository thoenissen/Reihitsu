Role: test implementer
Commit: 083243b (base; the tests and this handover are the commit on top of it)
Verdict: tests written

The requirement text and its new example `Argument` were read from the spec author's uncommitted change of PLAY-024 in the working tree. `ComplexityUnknownTypeTests`: 102 cases, 95 pass, 7 fail. Each failure is the missing line (expected the line of PLAY-024, actual empty); the total, asserted before it, is right in all of them. No intended fix was handed to me.

## Tests

All in `tests/Reihitsu.Playground.Test/ComplexityUnknownTypeTests.cs`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleOperatorThatIsNoFlagTestShowsTheLine`, new row `Argument` | PLAY-024 | `AssertLineInPlainClass` | fails |
| `OperatorInsideAnOperandOfAComparedOperatorShowsTheLine`, 7 rows: call in the right operand, behind `~` and parentheses, in a nested operator; index; lambda; lambda with a block; call that is compared itself | PLAY-024 | same | 6 fail; "call that is compared itself" passes |
| `OperandOfAComparedOperatorShowsNoLine`, 6 rows: operands through `~` and parentheses, operand of an operand, and calls and lambdas in which no operator causes the line | PLAY-024 | same | passes |
| `OperatorWithANumberShowsNoLineWithoutAComparison`, both operand orders (decision 14) | PLAY-024 | same | passes |

## Not covered, and why

- A cast between the two operators, `((int)(order.Flags & order.More) & 4) != 0`: PLAY-024 names parentheses, `~`, and other such operators, so a cast literally shows the line, but no example says so. Not pinned.
- `4 & (S.A | S.B)`: its `|` is pinned by `SpecExampleEnumFlagsShowNoLine` (`Members`), its `&` by the new test.
- That the tests of decision 14 fail without the check that a number is never a `bool`: not repeated here; `09-implementer.md` reports that check for this shape.

## Commands

`scripts/test.sh --project playground --filter "FullyQualifiedName~ComplexityUnknownTypeTests"`

The architecture tests were not run, as the lead's prompt says: no new requirement ID.

## Follow-up candidates

_None._
