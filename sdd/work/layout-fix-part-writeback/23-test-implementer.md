Role: test implementer
Commit: 58f5c098
Verdict: tests written

Merge-conflict resolution for the merge of `origin/main` (179e7fbb) into the run branch. No production code changed.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5101FirstArgumentShouldBeOnSameLineAnalyzerTests.VerifyFixLeavesTheListOnOneLineWhenTheFirstArgumentIsALambdaWithAJoinedParameterAttribute` (from `main`, kept) | FMT-BREAK-062, FMT-PIPE-035, RH5101-003 | `VerifyCodeFixWithEndOfLine`, LF and CRLF | pass |

## Resolution

The conflict in `tests/Reihitsu.Analyzer.Test/Formatting/RH5101FirstArgumentShouldBeOnSameLineAnalyzerTests.cs` was not one test changed on both sides: the branch had added its SHARED-FIX-013 / FMT-PIPE-035 tests and `main` (62dc348d) had added one test at the same position. Both are kept: the branch's tests unchanged, `main`'s test appended as its own method before `#endregion // Tests`.

`main`'s expected output, `M(([A] int a) => a, y);`, follows the branch's specs unchanged: under RH5101-003 the first argument `([A]⏎int a) => a` is a part; the line break behind `[A]` is a join FMT-BREAK-027 makes (FMT-BREAK-062 does not count it), so FMT-PIPE-035 (*Joins inside a part*) removes it, the part is on one line, and FMT-PIPE-035 (*The shape around the parts*) with FMT-BREAK-012 leaves the list on one line. Changes to `main`'s test: its summary now says the fix lays out the list around the kept part instead of "formats the argument list"; tags `FMT-PIPE-035` and `RH5101-003` added next to `FMT-BREAK-062`; `DataRow` display names `LF`/`CRLF` as in the branch's tests.

179e7fbb (shared attribute-list split) touched no RH5101 test and no file of this run's diff besides the merged specs.

## Not covered, and why
Nothing new to cover: the merge added no condition; the one shape both sides meet is pinned by the test above.

## Commands
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5101FirstArgumentShouldBeOnSameLineAnalyzerTests" — 88 passed
scripts/test.sh --project analyzer — 14318 passed, 0 failed
scripts/test.sh --project formatter — 9144 passed, 0 failed

## Follow-up candidates
_None._
