Role: test implementer
Commit: the commit that adds this file
Verdict: tests written

Answer 14 A (batch 7): an operator directly in an array size stays, as in an index; decisions 17 and 18 hold for a size as well. The expected values come from the answer; the spec author's extended requirement did not exist yet. One matrix for thoenissen/Reihitsu#2229 and thoenissen/Reihitsu#2230.

## Tests

All in `WrapByWidthIndexTests`, all tagged FMT-BREAK-101, all through `AssertRuleResult` (LF and CRLF, second pass, every phase alone). The maximum is 80 in the first test and 40 otherwise.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `OperatorsInTheSizesOfAnArrayStay` (the input of question 14) | FMT-BREAK-101 | `AssertRuleResult` | red |
| `OperatorDirectlyInAnArraySizeStays` (12 rows: one to three dimensions, array of arrays, `stackalloc`, operator kinds, parentheses, a size in an index and the reverse, comment) | FMT-BREAK-101; FC-003, FC-016, FC-019 | `AssertRuleResult` | 12 red |
| `BreakPointInAnArraySizeBreaks` (6 rows: operator in an argument, argument list in the first and the last of three dimensions, `stackalloc`, a call in a `? :`) | FMT-BREAK-101; FC-003 | `AssertRuleResult` | 4 red; `Operator in an argument` and `Argument list in a conditional expression` green |
| `ConstructAroundAnArraySizeBreaks` (3 rows, one with an operator in the initializer behind the size) | FMT-BREAK-101; FC-003 | `AssertRuleResult` | 1 red (the size is still too long), 2 green |
| `OperatorChainTheAuthorBrokeInAnArraySizeIsNotCompleted` | FMT-BREAK-101 | `AssertRuleResult` | red |
| `OperatorInTheSizeOfAFixedBufferStays` (4 rows) | FMT-BREAK-101; FC-003 | `AssertRuleResult` | 3 red; `Operator in an argument` green |

Changed: the row `Size of an array` of `WrapByWidthOperatorTests.OperatorChainBreaksWhereverItStands` asserted the opposite. It is removed; its input is now the row `One dimension` with the output unchanged.

Focused run on a worktree of 8218337: 187 tests, 22 failed, 165 passed. Every failure is an operator directly in a size that still breaks. The tests of an index all pass there.

## Not covered, and why

- A line break the author wrote between two dimensions: the answer does not concern it.
- Each unary, range, and cast form in a size, a directive in the gap, and a `? :` or pattern chain the author broke: pinned for an index in the same class.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~WrapByWidthIndexTests|FullyQualifiedName~WrapByWidthOperatorTests"
scripts/test.sh --project architecture
```

Both ran in Debug: a Release build of 8218337 fails with RH7103 in `WidthConstructSurroundings.cs`, line 134 (a static member behind instance members), a file the implementer is changing. `scripts/format.sh`, built from 8218337, changes neither test file.

## Follow-up candidates

_None._
