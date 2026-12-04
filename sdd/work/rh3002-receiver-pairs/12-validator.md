Role: validator
Commit: 5597aacd
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 already present, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13710 passed; Formatter 7978 passed; Core 1001 passed; Cli 482 passed, 1 skipped (OnWindowsADirectoryDifferingOnlyInCaseIsTheSameDirectory); ArchitectureTests 282 passed; Tooling 288 passed; Playground 132 passed. 0 failed. |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed |

Note: the first default run was stopped by the background time limit during Tooling.Test, so it did not finish. It was restarted once in full with the same command on the same tree; the restarted run is the one reported above. No test was re-run individually.

## Failures
None.

## Log
/tmp/rh3002-validator/build.log
/tmp/rh3002-validator/test.log
/tmp/rh3002-validator/linecount.log
