Role: test implementer
Commit: 1cc640ec2e02034556e77ebeaec8ba1f1750f10e
Verdict: tests written

Correction for decision 4. No test, tag, or expected number, limit, or attribute name was added, removed, or changed; 04 still describes the tests.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzerTests`, all tests that expect a diagnostic (tags as in 04) | as in 04 | private helper `DataRows`: `string.Format(MessageFormat, rows, limit, dataSource)` instead of an interpolated literal; its summary follows | pass |

The asserted text is unchanged: before the edit, a script compared the removed literal, its three holes replaced by `{0}`, `{1}`, `{2}`, with `RH2010MessageFormat` in `AnalyzerResources.resx`, and they were equal. RH2009's tests build their message the same way.

## Scenarios (bug fix)
_N/A._

## Not covered, and why
- The fixed wording of the message: the expected text now comes from the same resource the analyzer reads, so the RH2010 tests no longer fail when that wording changes. They still pin the numbers, the limit, and the attribute name. `TestSourcesQuoteNoResourceText` forbids quoting the wording in a test, so the spec check has to compare the resource with RH2010-006.

## Commands
Run in Release on this change:

| Command | Result |
|---|---|
| `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2010"` | 38 passed, 0 failed |
| `scripts/test.sh --project architecture` | 368 passed, 0 failed |

Not run: the cost and self-hosting projects; this change does not touch their files.

## Follow-up candidates
_None._
