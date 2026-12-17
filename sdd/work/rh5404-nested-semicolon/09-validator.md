Role: validator
Commit: 6d3f6b7
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, no install needed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 16673/0 failed/0 skipped; Formatter 9603/0/0; Core 1007/0/0; Cli 495 passed/0 failed/1 skipped (of 496); ArchitectureTests 302/0/0; Tooling 365/0/0; Playground 175/0/0 |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed (the diff adds 1162 lines to RH5404ElementMustNotBeOnSingleLineNestedTypeSemicolonTests.cs) |

## Failures
None.

## Log
/tmp/rh5404-validator/prepare.log, /tmp/rh5404-validator/build.log, /tmp/rh5404-validator/test.log, /tmp/rh5404-validator/linecount.log
