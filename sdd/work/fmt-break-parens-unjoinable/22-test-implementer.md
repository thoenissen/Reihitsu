Role: test implementer
Commit: b085bad with the merge of origin/main daee5b5 (#2133) in progress; this handover is committed with the merge commit
Verdict: tests written

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzerTests.VerifyOperatorThatDoesNotStartItsLineIsReported` (merged, LF and CRLF) | RH5308-001, RH5308-003 | `Verify(source)` | pass |
| `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyFormatterTests.VerifyFormatterSpreadsUnreportedOneLineConditionalWithANestedConditional` (#2133, unchanged) | RH5308-001, FMT-BREAK-018 | `VerifyFormatter(source, fixedSource)` | pass |
| #2133's six new analyzer tests (`VerifyOneLineConditionalWithAConditionalInBothBranchesIsNotReported`, `...TwoLevelsDeepIsNotReported`, `...WithACommentInItsNestedConditionalIsNotReported`, `VerifyOneLineConditionalInTheTrueBranchOfAWrappedConditionalIsReported`, `...InAnArgumentInABranch...IsNotReported`, `...InALambdaBodyInABranch...IsNotReported`), unchanged | as tagged by #2133 | `Verify(source)` | pass |

Conflict resolution in `tests/Reihitsu.Analyzer.Test/Formatting/RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzerTests.cs`: took #2133's test (endOfLine data rows, `w`, `v`, `u`, `t`) and added this run's case renamed `w` to `s` (`var s = a ? (b ? 1 : 2) : 3;`) as the last line, matching the merged RH5308-001 example line for line. The summary is #2133's, extended with "in parentheses or not". The other tests in the file merged cleanly; none of this run's tests was dropped.

None of #2133's tests changed outcome under this run's change: no assertion was corrected. The formatter test's input has no parentheses around a branch, so this run's FMT-BREAK-018 change does not reach it.

## Scenarios (bug fix)
_Not applicable: merge round._

## Not covered, and why
Nothing new to cover: the spec author reports the merged RH5308-001 example adds no line that neither side already tests (21-spec-author.md).

## Commands
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5308"` — 58 passed, 0 failed (analyzer and formatter-parity RH5308 tests).
- `scripts/test.sh --project architecture` — 282 passed, 0 failed.

## Follow-up candidates
_None._
