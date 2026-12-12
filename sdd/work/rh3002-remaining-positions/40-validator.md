Role: validator
Commit: f6fc53448a4c3d220539f35ae05305ed91e58c1d
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | Release: 0 warnings, 0 errors |
| scripts/test.sh --no-build | failed | Analyzer: 15647 passed, 0 failed. Formatter: 9218 passed, 1 failed (9219 total). The run stopped after Formatter (the script runs with `set -e`), so Core, Cli, Architecture, Tooling, and Playground did not run. |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed (the diff adds lines to test files) |

## Failures
- `Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests.ConditionalChainInFalseBranchOnOneLineGrowsLinearly`

  Error Message:
  ```
  Assertion failed. Expected value to be less than or equal to the upper bound.
  Formatting a chain of conditionals in the false branch on one line of lengths 100 and 800 under LF line endings must take time in proportion to the length: processor time 16.4 ms and 328.7 ms (ratio 20.0), wall-clock time 13.6 ms and 219.1 ms (ratio 16.1).

  upper bound: 16
  actual:      16.120939850177344

  Assert.IsLessThanOrEqualTo(MaximumCostRatio, Math.Min(processorTimeRatio, elapsedRatio))
  ```
  Stack Trace:
  ```
  at Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests.AssertCostGrowsLinearly(String description, Func`2 createDocument, Int32 baseLength) in /home/user/Reihitsu/tests/Reihitsu.Formatter.Test/Regression/FullPipeline/LongExpressionCostTests.cs:line 548
  at Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests.ConditionalChainInFalseBranchOnOneLineGrowsLinearly() in /home/user/Reihitsu/tests/Reihitsu.Formatter.Test/Regression/FullPipeline/LongExpressionCostTests.cs:line 110
  ```
  Standard output (TestContext): `a chain of conditionals in the false branch on one line, LF: allocated 4.1 MB and 38.1 MB (ratio 9.3), processor time 16.4 ms and 328.7 ms (ratio 20.0), wall-clock time 13.6 ms and 219.1 ms (ratio 16.1)`

No re-run was made to check whether this test passes on another attempt. The Core, Cli, Architecture, Tooling, and Playground projects have no result in this run.

## Log
/tmp/rh3002-validator/test.log (default run), /tmp/rh3002-validator/linecount.log (line-count rows), /tmp/rh3002-validator/build.log, /tmp/rh3002-validator/prepare.log
