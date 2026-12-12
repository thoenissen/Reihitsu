Role: validator
Commit: dca9098d1c4326e338e9d5eceb1ce8246f31820d
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 15991/0 failed; Formatter 9334/0; Core 1007/0; Cli 482 passed, 1 skipped, 0 failed; ArchitectureTests 295/0; Tooling 351/0; Playground 175/0 |
| line-count rows | not run | The diff adds no lines to a test project file (numstat lists only sdd/ and squad/ paths) |

## Failures
None.

## Log
/tmp/validator-out/test.log (default run, exit 0); /tmp/validator-build.log (build)
