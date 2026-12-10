Role: validator
Commit: 9642f43ff1dfcf50308926354e86af99864d1424
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 already present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 14702/0 failed/0 skipped; Formatter 9150/0/0; Core 1009/0/0; Cli 482/0/1 skipped; ArchitectureTests 282/0/0; Tooling 336/0/0; Playground 175/0/0 |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed (the diff adds 2494 lines to a test file) |

## Failures
None.

Note: the Cli test project reports 1 skipped test; the run did not record whether it is skipped on main.

## Log
/tmp/rh7501-prepare.log, /tmp/rh7501-build.log, /tmp/rh7501-test.log, /tmp/rh7501-linecount.log
