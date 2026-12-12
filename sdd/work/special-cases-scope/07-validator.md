Role: validator
Commit: c570104dce43eaa7f6ffbf1f4021b7e8b5568d50
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 already present at /root/.dotnet, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 15991/0 failed; Formatter 9334/0; Core 1007/0; Cli 482 passed, 1 skipped, 0 failed; ArchitectureTests 295/0; Tooling 351/0; Playground 175/0 |
| line-count rows | not run | the diff adds no lines to a test file (numstat shows no test path) |

## Failures
None.

## Log
/tmp/validator-test.log (default run, 50 lines); /tmp/validator-build.log; /tmp/validator-prepare.log
