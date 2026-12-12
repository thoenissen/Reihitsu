Role: validator
Commit: d11d527
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | failed | Analyzer: 15543 passed, 0 failed. Formatter: 9218 passed, 1 failed. Core, Cli, ArchitectureTests, Tooling, Playground: not run, because the script stops at the first failing project (`set -euo pipefail`) |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed |

## Failures
Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests.ConditionalChainInFalseBranchOneBranchPerLineGrowsLinearly [5 s]

```
Error Message:
 Assertion failed. Expected value to be less than or equal to the upper bound.
Assert.IsLessThanOrEqualTo(MaximumCostRatio, Math.Min(processorTimeRatio, elapsedRatio))
     at Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests.AssertCostGrowsLinearly(String description, Func`2 createDocument, Int32 baseLength) in /home/user/Reihitsu/tests/Reihitsu.Formatter.Test/Regression/FullPipeline/LongExpressionCostTests.cs:line 548
TestContext Messages:
 a chain of conditionals in the false branch, one branch per line, LF: allocated 3.9 MB and 36.6 MB (ratio 9.4), processor time 17.9 ms and 254.4 ms (ratio 14.2), wall-clock time 18.8 ms and 154.9 ms (ratio 8.2)
 a chain of conditionals in the false branch, one branch per line, CRLF: allocated 3.9 MB and 36.6 MB (ratio 9.4), processor time 14.6 ms and 456.4 ms (ratio 31.2), wall-clock time 14.4 ms and 233.0 ms (ratio 16.2)
```

The projects that did not run (Core, Cli, ArchitectureTests, Tooling, Playground) have no result. The run is therefore incomplete as well as failed.

## Log
/tmp/validator-test.log (default run), /tmp/validator-build.log (build), /tmp/validator-linecount.log (line-count rows)
