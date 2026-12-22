Role: test implementer
Commit: fe59a95
Verdict: tests written

Final round, decision 16: finding 6 of `24-auditor.md` and its hint. Production code is untouched. The commit is red by design: 15 of the 21 new formatter rows fail until the implementer's change.

The decision and the audit name an intended fix (a check in `SpansLinesAfterThisPass`). The expected values do not use it; they follow from the unchanged requirements.

## thoenissen/Reihitsu#2105

### Tests

The formatter tests are in the new class `InterpolatedAttributeListLayoutTests`, all through `AssertRuleResult` (LF, CRLF, second pass).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `OneLineOrderByClauseStaysOnOneLineInCSharp10` (lambda, anonymous method, `$@"..."` in `$"..."`, `$"..."` in `$@"..."`) | FMT-BREAK-044, FMT-BREAK-073 | `AssertRuleResult` | 4 fail |
| `WrappedOrderByClauseIsJoinedInCSharp10` (behind the comma, in front of it, middle ordering) | FMT-BREAK-044, FMT-BREAK-073 | as above | 3 fail |
| `OneLineArgumentListStaysOnOneLineInCSharp10` (first, last, nested list) | FMT-BREAK-044, FMT-BREAK-012, FMT-BREAK-013 | as above | 3 fail |
| `WrappedIndexListIsJoinedInCSharp10` (first, last) | FMT-BREAK-044, FMT-BREAK-014 | as above | 2 fail |
| `RemovedAttributeLineBreakOutsideTheInterpolationDoesNotCountInCSharp10` (clause, argument list, index list): the element also holds `[Obsolete]⏎(int a) => a` outside the interpolation, whose line break is joined | FMT-BREAK-044, FMT-BREAK-062 | as above | 3 fail |
| `LocalFunctionOutsideTheInterpolationWrapsTheListInCSharp10` (the three constructs): attributed local functions inside and outside the interpolation | FMT-BREAK-044, FMT-BREAK-027 | as above | 3 pass |
| `ElementWhoseInterpolationHoldsLineBreaksWrapsTheList` (the three constructs): `$"..."` on C# 11 and `$@"..."` on C# 10 | FMT-BREAK-044, FMT-BREAK-027 | as above | 3 pass |
| `RH5403StatementMustNotBeOnSingleLineHeaderTests.VerifyFixKeepsAnIndexListInTheHeaderWithAnAttributedLocalFunctionInAnElement` (the hint) | RH5403-003, SHARED-FIX-013, FMT-PIPE-035, FMT-BREAK-014 | `VerifyCodeFixWithEndOfLine` | pass (LF, CRLF) |

Every failure is the specified difference alone: a line break behind a comma where the requirement demands a space. The six passing formatter rows guard against a change that ignores too much.

`scripts/compile-fixture.sh --lang-version 10` compiles a fixture with representative inputs of these tests.

### Not covered, and why

- An argument list broken behind a comma: FMT-BREAK-012 keeps it at one argument per line, whatever its elements hold, so the change does not reach it.
- An index list already on one line under C# 10: there is nothing to join.
- A clause or list that itself stands in such an interpolation: `OrderByClauseLayoutTests.ClauseInAHoleThatCannotHoldALineBreakIsUnchanged` and `NonVerbatimInterpolationLineBreakTests.LocalFunctionAttributeInInterpolationKeepsItsLineInCSharp10` pin the kept line.
- Parameter lists, attribute argument lists, and angle-bracket lists: not tested; decision 16 names the clause, the argument list, and the index list.
- The local functions have block bodies, so no test asserts the missing space behind an inserted `{` (the register candidate in `00-lead.md`).

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~InterpolatedAttributeListLayoutTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5403StatementMustNotBeOnSingleLineHeaderTests"
scripts/test.sh --project architecture
```

Results: 15 failed and 6 passed; 72 passed; 331 passed.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2106

Nothing to do.
