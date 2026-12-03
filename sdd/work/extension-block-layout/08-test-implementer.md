Role: test implementer
Commit: 25df644
Verdict: tests written

Follow-up for lead decision 10. The prompt carried the lead's decision on the disputed CRLF row. That decision is about a test, not an intended fix or a hoped-for verdict, so I followed it. I checked it against FMT-PIPE-007, which says the formatter falls back to `Environment.NewLine` when the input contains no line break.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5404ElementMustNotBeOnSingleLineAnalyzerTests.VerifyFixOfATypeLaysOutTheExtensionBlockInsideIt` (LF, CRLF) | RH5404-003 (change doc, change 6); FC-007 | `TryApplyCodeFixAtAsync` on `X`, then `Verify(result)` is clean | passes on both rows |

What changed:
- The source is still the one-line `static class X { extension(int value) { … } }`, but now it ends with the row's line break (`source + endOfLine`). FMT-PIPE-007 therefore detects that line ending in the input on every platform, and the expected result ends with the same line break.
- The test still checks the same thing as before: fixing the type also lays out the extension block inside it, in one application, and leaves nothing for the rule to report. Only the line-ending input changed. The summary now says why the source ends with a line break.
- Before this change, the source had no line break, so both rows passed the same input. The CRLF row was then asserting Windows' `Environment.NewLine`, and it failed on Linux.

I checked the run's other new tests for the same flaw: an input with no line break, run per line ending. Each changed test file was scanned for single-line raw-string fixtures.
- `ExtensionBlockLayoutTests.ExtensionBlockInsideAOneLineClassIsLaidOut` has a one-line input. It is not affected, because `AssertRuleResult` passes the line ending to the formatter explicitly (`FormatterPass.Format(…, endOfLine, …)`) and does not rely on detection.
- Every other new test that has an LF/CRLF row, and the new `VerifyFormatter` parity tests, use inputs that span several lines.
- The remaining single-line fixtures in the RH5404/RH5110 files existed before the run, and none of them has a line-ending row.
- No other test needed a correction.

## Scenarios (bug fix)
_N/A._

## Not covered, and why
- I did not run the corrected test against the code before the fix, because that would mean touching production code. Its assertion is the same as the LF row's, plus a trailing line break. In `04-test-implementer.md`, the LF row failed on the glued braces.

## Commands
```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5404ElementMustNotBeOnSingleLine|FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLine"
```
Passed! Failed: 0, Passed: 178, Total: 178.

## Follow-up candidates
_None._
