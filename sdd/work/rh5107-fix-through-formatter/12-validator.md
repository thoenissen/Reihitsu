Role: validator
Commit: e0003fd
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | Release build, 0 warnings, 0 errors |
| scripts/test.sh --no-build | failed | Stopped at the first failing project (the script runs one `dotnet test` per project under `set -e`). Reihitsu.Analyzer.Test: 1 failed, 15615 passed, 0 skipped. The six later projects (Formatter, Core, Cli, ArchitectureTests, Tooling, Playground) were not run. |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed |

## Failures
- `Reihitsu.Analyzer.Test.Formatting.RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixCostTests.ApplyingTheFixGrowsLinearlyWithTheNumberOfParameters` (`tests/Reihitsu.Analyzer.Test/Formatting/RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixCostTests.cs`, line 387, called from line 108)

  Error Message:
  ```
  Assertion failed. Expected value to be less than or equal to the upper bound.
  One fix on lists of 400 and 3200 parameters under LF line endings must take time in proportion to the number of parameters: processor time 1328.3 ms and 3433.8 ms (ratio per application 20.7), wall-clock time 1334.0 ms and 3428.5 ms (ratio per application 20.6).

  upper bound: 20
  actual:      20.56065093326081

  Assert.IsLessThanOrEqualTo(MaximumCostRatio, Math.Min(processorTimeRatio, elapsedRatio))
  ```

Not run, because the default run stopped before them: the Formatter, Core, Cli, ArchitectureTests, Tooling, and Playground projects. Per the role, I did not narrow the run or re-run to reach them. The lead decides how to route this.

## Log
- Default run (full output): /tmp/val-test-default.log
- Line-count rows: /tmp/val-linecount.log
- Build: /tmp/val-build.log
- Prepare: /tmp/val-prepare.log
