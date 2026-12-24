Role: test implementer
Commit: db826384177a6347dd13701977e118c02b723c2f (base; the tests and this handover are the commit on top of it)
Verdict: tests written

Repair round 1, finding 1 of `20-auditor.md`. The finding's suggested change was ignored; the expected values come from PLAY-024. Focused class on the unchanged production code: 131 tests, 122 pass, 9 fail. The 9 are the rows of the first test below. Each fails on the missing line; its total is asserted before the line and is right.

## Tests

All in `tests/Reihitsu.Playground.Test/ComplexityUnknownTypeTests.cs`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VariablesWhoseTypeCannotBeInferredShowTheLine` (9 rows: the auditor's 8 failing members, and `~a & ~b`, a value of the type through `~`) | PLAY-024 | `AssertLineInPlainClass` | all 9 fail: line expected, none shown |
| `OtherVariablesWithoutAWrittenTypeShowTheLine` (14 rows: the auditor's holding members, and `is var (a, b)`) | PLAY-024 | `AssertLineInPlainClass` | passes |
| `VariablesOfANamedTypeOrComparedWithANumberShowNoLine` (6 rows: `var` with an inferred `Kind`, `out Kind a`, comparison with a number) | PLAY-024 | `AssertLineInPlainClass` | passes; the other side, which the repair must keep |
| `ValuesThatAreNotOfOneUndeclaredTypeShowTheLine`, row `var` | PLAY-024 | `AssertLineInPlainClass` | passes; renamed to "one variable without a written type", input unchanged. It has one such operand next to a `Kind`, so it cannot catch the finding; the first two tests cover two such operands |

## Not covered, and why

- An undeclared type that the code really names `@var`: a rare input that nobody writes; PLAY-024 gives it no example.
- That RH2009 counts one more in the project is the auditor's measurement; I did not measure it again.
- The architecture tests were not run: the lead asked for the focused class only, and no requirement ID is new.

## Commands

`scripts/test.sh --project playground --filter "FullyQualifiedName~ComplexityUnknownTypeTests"`

## Follow-up candidates

_None._
