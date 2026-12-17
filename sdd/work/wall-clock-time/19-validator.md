Role: validator
Commit: 5f816e4
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 16636/0 failed; Formatter 9673/0; Core 1007/0; Cli 501 passed, 1 skipped, 0 failed; ArchitectureTests 302/0; Tooling 404/0; Playground 175/0 |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed (the diff adds lines to test files) |

## Failures
None.

## Log
/home/user/validator-wct-default.log (default run)
/home/user/validator-wct-linecount.log (line-count rows)
