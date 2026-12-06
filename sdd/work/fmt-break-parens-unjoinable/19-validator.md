Role: validator
Commit: ec55792
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13913 passed; Formatter 8836 passed; Core 1003 passed; Cli 482 passed, 1 skipped (Windows-only case-directory test); ArchitectureTests 282 passed; Tooling 288 passed; Playground 175 passed; SelfHosting 18 passed. 0 failed. |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed. Run because the diff adds lines to test files. |

## Failures
None.

## Log
/tmp/validator-19/prepare.log, /tmp/validator-19/build.log, /tmp/validator-19/test.log, /tmp/validator-19/linecount.log
