Role: test implementer
Commit: c62dba99
Verdict: tests written

## Counts

| Measure | Before (bb9b281b) | After |
|---|---|---|
| Executed tests in the two changed classes | 77 passed | 77 passed |
| Cases in `RH5601UseTabsCorrectlyFormatterTests` / `RH6025CommentsMustNotTouchCodeFormatterTests` | 47 / 30 | 47 / 30 |
| Most data rows on one method, per class | 19 / 28 | 9 / 9 |
| RH2010 self-hosting row | red, 3 violations (`06-implementer.md`) | green |

A throwaway script outside the repository compared the source text of both classes before and after. For each case it took the `[DataRow]` with its arguments and display name, every other attribute (the `[Requirement]` tags), the parameter list, and the body reached, with the call of a private helper replaced by the helper's body. The two multisets are equal.

## Tests

All in `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/`. No list was moved to `[DynamicData]`: every row has a display name given by hand, which the split keeps as written.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5601UseTabsCorrectlyFormatterTests.cs`, active directives: 19 into 8 (no text of their own) + 6 (text of their own) + 4 (end of the line) + 1 (region) | RH5601-001, RH5601-002, FMT-TAB-002, FMT-TAB-003, FMT-CLEAN-011 | new private `VerifyReportedTabsOfActiveDirectives`, holding the former body | green |
| The same file, inactive directives: 16 into 3 (no text of their own) + 9 (text of their own) + 3 (file-based program) + 1 (region) | the same five | new private `VerifyReportedTabsOfInactiveDirectives`, holding the former body | green |
| `RH6025CommentsMustNotTouchCodeFormatterTests.cs`, `VerifyFormatterFixesViolation`: 28 into 9 (bracket or separator) + 7 (operator) + 5 (in front of an opening parenthesis) + 3 (behind one) + 4 (line boundary) | FMT-SPACE-046, SHARED-DIAG-010 | new private `VerifyFormattedStatement`, holding the former body | green |

Every part keeps every tag of its original, as the lead's prompt asks for an unchanged tag set. For the spec checker: FMT-CLEAN-011 is about whitespace at the end of a directive's line, and not every part of the RH5601 split has a row that ends in a tab.

## Not covered, and why

No new cases: a refactoring, so there is no reproduction and no matrix.

## Commands

- `scripts/build.sh`: 0 warnings, 0 errors
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5601UseTabsCorrectlyFormatterTests|FullyQualifiedName~RH6025CommentsMustNotTouchCodeFormatterTests"`: 77 passed
- `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2010"`: Failed:     0, Passed:    11, Skipped:     0, Total:    11
- `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: Failed:     0, Passed:    16, Skipped:     0, Total:    16
- `scripts/test.sh --no-build --project architecture`: Failed:     0, Passed:   368, Skipped:     0, Total:   368

## Follow-up candidates

_None._
