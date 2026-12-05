Role: validator
Commit: ca8da2e
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13889/13889; Formatter 8679/8679; Core 1003/1003; Cli 482 passed, 1 skipped (of 483); ArchitectureTests 282/282; Tooling 288/288; Playground 175/175. Failed 0 in every project |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/18 passed. Run because the diff adds lines to test files |

## Failures
None.

## Log
/tmp/validator-header-wrap-joins/test.log (default run)
/tmp/validator-header-wrap-joins/build.log
/tmp/validator-header-wrap-joins/prepare.log
/tmp/validator-header-wrap-joins/linecount.log (line-count rows)
