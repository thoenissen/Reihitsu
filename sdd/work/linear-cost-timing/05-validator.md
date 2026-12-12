Role: validator
Commit: f1c2115
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 15543/0 failed; Formatter 9223/0; Core 1013/0; Cli 482 passed, 1 skipped, 0 failed; ArchitectureTests 282/0; Tooling 336/0; Playground 175/0. SelfHosting not in default set |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed (diff adds 274 lines to LongExpressionCostTests.cs) |

## Failures
None.

## Log
/tmp/validator-linear-cost-timing/test.log (default run)
/tmp/validator-linear-cost-timing/linecount.log (line-count rows)
/tmp/validator-linear-cost-timing/build.log (build)
