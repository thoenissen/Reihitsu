Role: validator
Commit: e373be0e7f69c5405e8cc7f5b4c4c1aea52d91c
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | failed | Analyzer: 14939 passed, 0 failed. Formatter: 9153 passed, 1 failed (9154 total). The run stopped after Formatter (set -e), so Core, Cli, Architecture, Tooling and Playground did not run. |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed |

## Failures
- `Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests.ConditionalChainInFalseBranchOnOneLineGrowsLinearly` (3 s)

  Error Message:
  ```
  Assertion failed. Expected value to be less than or equal to the upper bound.
  Formatting a chain of conditionals in the false branch on one line of lengths 100 and 800 under LF line endings must take time in proportion to the length: processor time 9.9 ms and 365.3 ms (ratio 37.1), wall-clock time 9.8 ms and 196.6 ms (ratio 20.0).

  upper bound: 16
  actual:      20.039746033040164

  Assert.IsLessThanOrEqualTo(MaximumCostRatio, Math.Min(processorTimeRatio, elapsedRatio))
  ```
  Stack: `LongExpressionCostTests.AssertCostGrowsLinearly` at LongExpressionCostTests.cs line 422, called from `ConditionalChainInFalseBranchOnOneLineGrowsLinearly` at line 93.

  Not rerun, per the role. The test is not in the diff of this run's test files, so it is recorded here for the lead to route.

## Log
- Default run, full output: `/tmp/validator-out/test-default.log`
- Line-count rows, full output: `/tmp/validator-out/line-count-rows.log`
- Prepare and build logs: `/tmp/val-prepare.log`, `/tmp/val-build.log`
