Role: validator
Commit: f3a186b2121ce761b9218d3465c8ddd938c828d3
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present, nothing installed |
| scripts/build.sh | ok | Release: 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 16492 passed / 0 failed / 0 skipped; Formatter 9603 / 0 / 0; Core 1007 / 0 / 0; Cli 495 / 0 / 1 skipped; ArchitectureTests 302 / 0 / 0; Tooling 365 / 0 / 0; Playground 175 / 0 / 0 |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed |

## Failures
None.

## Log
/tmp/v-test.log (default run), /tmp/v-build.log (build), /tmp/v-prepare.log (prepare), /tmp/v-linecount.log (line-count rows)
