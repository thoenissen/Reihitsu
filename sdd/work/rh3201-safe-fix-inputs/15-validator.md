Role: validator
Commit: 7f13ad6fa6cd81b259e4b9c4c8991482acd12c8b
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present (11.0.101 at /root/.dotnet); nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | failed | Run stopped at the first failing project (the script runs under `set -e`). Analyzer: 14610 passed, 0 failed, 0 skipped. Formatter: 9149 passed, 1 failed, 0 skipped. Core, Cli, Architecture, Tooling, and Playground did not run. |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed |

## Failures
- `Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests.ConditionalChainInFalseBranchOneBranchPerLineGrowsLinearly` (Reihitsu.Formatter.Test.dll, net11.0)

  Error Message:
  ```
  Assertion failed. Expected value to be less than or equal to the upper bound.
  Formatting a chain of conditionals in the false branch, one branch per line of lengths 100 and 800 under LF line endings must take time in proportion to the length: processor time 15.0 ms and 375.7 ms (ratio 25.0), wall-clock time 12.5 ms and 211.8 ms (ratio 16.9).

  upper bound: 16
  actual:      16.906374247529023

  Assert.IsLessThanOrEqualTo(MaximumCostRatio, Math.Min(processorTimeRatio, elapsedRatio))
  ```
  Stack trace top frames: `LongExpressionCostTests.AssertCostGrowsLinearly` (LongExpressionCostTests.cs:line 422), called from `ConditionalChainInFalseBranchOneBranchPerLineGrowsLinearly` (LongExpressionCostTests.cs:line 83).
  TestContext: `a chain of conditionals in the false branch, one branch per line, LF: allocated 3.9 MB and 36.6 MB (ratio 9.4), processor time 15.0 ms and 375.7 ms (ratio 25.0), wall-clock time 12.5 ms and 211.8 ms (ratio 16.9)`

Not run because of the stop above: Reihitsu.Core.Test, Reihitsu.Cli.Test, Reihitsu.ArchitectureTests, the tooling and playground test projects. The run was not repeated and no `--project` or `--filter` narrowing was used. The lead decides how the remaining projects are run.

## Log
- Default run: /tmp/rh3201-test.log
- Line-count rows: /tmp/rh3201-linecount.log
- Release build: /tmp/rh3201-build.log
