Role: validator
Commit: 131a772f1dbc97ae360cd7af963392ff1592c4fb
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 present in `$HOME/.dotnet`; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13930/13930; Formatter 8891/8891; Core 1003/1003; Cli 482 passed, 1 skipped (of 483); ArchitectureTests 282/282; Tooling.Test 288/288; Playground.Test 175/175. Zero failed in every project. |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/18 passed |

Note on the run: the first default run was stopped by the background-task time limit (10 minutes) before it finished; its partial output is in `/tmp/validator-fmt-break/test-killed-at-10min.log`. It was not counted. The default run was then started again, with no change to the tree or the command, and ran to completion (exit 0). The result above is from that complete run.

## Failures
None.

## Log
/tmp/validator-fmt-break/prepare.log
/tmp/validator-fmt-break/build.log
/tmp/validator-fmt-break/test.log (default run, complete, exit 0)
/tmp/validator-fmt-break/linecount.log (line-count rows, exit 0)
/tmp/validator-fmt-break/test-killed-at-10min.log (interrupted first attempt, not counted)
