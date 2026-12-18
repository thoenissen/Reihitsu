Role: validator
Commit: 62a9bde
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 16799 passed / 0 failed / 0 skipped; Formatter 10347 / 0 / 0; Core 1007 / 0 / 0; Cli 509 / 0 / 1 skipped; ArchitectureTests 302 / 0 / 0; Tooling 404 / 0 / 0; Playground 175 / 0 / 0 |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed / 0 failed. Run because the diff adds lines to test .cs files |

## Failures
None.

## Log
/tmp/val-test-unused-usings/test.log (default run), /tmp/val-test-unused-usings/build.log, /tmp/val-test-unused-usings/linecount.log, /tmp/val-test-unused-usings/prepare.log
