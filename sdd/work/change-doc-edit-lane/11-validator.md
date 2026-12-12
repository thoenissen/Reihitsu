Role: validator
Commit: a343fb3
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.x present; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 15543 passed / 0 failed / 0 skipped; Formatter 9219 / 0 / 0; Core 1013 / 0 / 0; Cli 482 / 0 / 1 skipped; ArchitectureTests 282 / 0 / 0; Tooling 351 / 0 / 0; Playground 175 / 0 / 0 |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed (the diff adds 165 lines to `tests/Reihitsu.Tooling.Test/Unit/LaneCheckCommandTests.cs`) |

Run on a clean tree at a343fb3 (`git status` empty before the run). This is the first run on the final tree; the earlier fail (10-validator.md, LongExpressionCostTests timing bound) did not recur, and no rerun was made to reach this verdict.

The one skipped Cli test is reported as the run printed it; it is not a failure.

## Failures
None.

## Log
/tmp/validator-prepare.log (prepare), /tmp/validator-build.log (build), /tmp/validator-test.log (default run), /tmp/validator-linecount.log (line-count rows)
