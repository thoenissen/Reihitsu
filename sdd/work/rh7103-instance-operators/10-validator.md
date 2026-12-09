Role: validator
Commit: 43cdc2e2e3c7e7884165f634e89af4aac28de33cab
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | .NET 11.0.101 already present under /root/.dotnet; nothing installed |
| scripts/build.sh | ok | Release build, 0 warnings, 0 errors |
| scripts/test.sh --no-build | failed | Analyzer: 14391 passed, 0 failed. Formatter: 9149 passed, 1 failed, 0 skipped. The run stopped after Formatter (test.sh runs under `set -e`), so Core, Cli, ArchitectureTests, Tooling, and Playground did not run and have no result. |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed (the diff adds lines to two test files) |

## Failures
- `Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests.ConditionalChainInFalseBranchOnOneLineGrowsLinearly` (tests/Reihitsu.Formatter.Test/Regression/FullPipeline/LongExpressionCostTests.cs, line 93)

  Error Message:
  ```
  Assertion failed. Expected value to be less than or equal to the upper bound.
  Formatting a chain of conditionals in the false branch on one line of lengths 100 and 800 under CRLF line endings must take time in proportion to the length: processor time 19.2 ms and 335.1 ms (ratio 17.4), wall-clock time 9.8 ms and 167.9 ms (ratio 17.2).

  upper bound: 16
  actual:      17.173845902108773

  Assert.IsLessThanOrEqualTo(MaximumCostRatio, Math.Min(processorTimeRatio, elapsedRatio))
  ```

  TestContext Messages:
  ```
  a chain of conditionals in the false branch on one line, LF: allocated 4.1 MB and 38.1 MB (ratio 9.3), processor time 11.2 ms and 179.3 ms (ratio 16.0), wall-clock time 11.0 ms and 177.4 ms (ratio 16.2)
  a chain of conditionals in the false branch on one line, CRLF: allocated 4.1 MB and 38.0 MB (ratio 9.3), processor time 19.2 ms and 335.1 ms (ratio 17.4), wall-clock time 9.8 ms and 167.9 ms (ratio 17.2)
  ```

## Log
/tmp/rh7103-test.log (default run, full output; exit 1)
/tmp/rh7103-build.log (Release build)
/tmp/rh7103-prepare.log (toolchain check)
/tmp/rh7103-linecount.log (line-count rows; exit 0)
