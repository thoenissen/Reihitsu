Role: validator
Commit: bed90f0
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 13934 passed; Formatter 8917 passed; Core 1003 passed; Cli 482 passed, 1 skipped; Architecture 282 passed; Tooling 288 passed; Playground 175 passed; 0 failed |
| line-count rows | ok | 18 passed, 0 failed (diff adds lines to test files) |

## Failures
None.

## Log
/tmp/validator-11/test-default.log
/tmp/validator-11/line-count.log
/tmp/validator-11/build.log
/tmp/validator-11/prepare.log
