Role: validator
Commit: d862420
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | 11.0.101 already present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 15528/15528; Formatter 9219/9219; Core 1013/1013; Cli 482 passed, 1 skipped (483 total); ArchitectureTests 282/282; Tooling 336/336; Playground 175/175. 0 failed. |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/18 passed |

## Failures
None.

## Log
/tmp/validator-run/prepare.log, /tmp/validator-run/build.log, /tmp/validator-run/test.log, /tmp/validator-run/linecount.log
