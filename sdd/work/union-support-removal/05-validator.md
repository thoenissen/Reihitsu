Role: validator
Commit: b44a82b
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present (11.0.100 at /root/.dotnet), nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13824/13824; Formatter 7978/7978; Core 1003/1003; Cli 482 passed, 1 skipped, 0 failed; ArchitectureTests 282/282; Tooling 288/288; Playground 175/175 |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/18 passed. Run because the diff adds lines to test files |

The default run was executed twice: the first foreground attempt was cut off by my tool's 10-minute wait after four projects had passed; that attempt was killed and the whole run was restarted in the background. Only the restarted run is reported. No test was rerun individually.

## Failures
None.

## Log
/tmp/validator-union/test.log (default run), /tmp/validator-union/build.log, /tmp/validator-union/prepare.log, /tmp/validator-union/linecount.log
