Role: validator
Commit: cc613e5146abb2a42071aa744c9d7e442a359fc3
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 present at /root/.dotnet, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13830/0 failed; Formatter 8097/0; Core 1003/0; Cli 482/0 (1 skipped); ArchitectureTests 282/0; Tooling 288/0; Playground 175/0. Total 0 failed |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/0 failed. Run because the diff adds lines to test files |

## Failures
None.

## Log
/tmp/validator-join-arrow/prepare.log
/tmp/validator-join-arrow/build.log
/tmp/validator-join-arrow/test.log
/tmp/validator-join-arrow/linecount.log
