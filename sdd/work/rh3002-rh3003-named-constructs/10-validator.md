Role: validator
Commit: ca8b178
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | exit 0; log /tmp/val-prepare.log |
| scripts/build.sh | ok | Release build, 0 warnings, 0 errors (log /tmp/val-build.log) |
| scripts/test.sh --no-build | ok | Analyzer 13305/13305; Formatter 7951/7951; Core 1001/1001; Cli 482 passed, 1 skipped (pre-existing), 0 failed; ArchitectureTests 282/282; Tooling 288/288; Playground 113/113 |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/18 passed (diff adds lines to test files) |

## Failures
None.

## Log
/tmp/val-test.log (default run), /tmp/val-linecount.log (line-count rows), /tmp/val-build.log, /tmp/val-prepare.log
