Role: validator
Commit: 7ded56220ad6bd2ac035b8c1aa1a59a556d9c87b
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present; nothing installed |
| scripts/build.sh | ok | Release build succeeded; 0 warnings, 0 errors |
| scripts/test.sh --no-build | failed | The default run stopped at the first failing project (the script runs under `set -e`). Analyzer.Test: 14949 passed, 0 failed, 0 skipped. Formatter.Test: 9151 passed, 1 failed, 0 skipped (9152 total). Core, Cli, Architecture, Tooling, and Playground did not run. |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed |

## Failures
Reihitsu.Formatter.Test: `Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests.ConditionalChainInFalseBranchOnOneLineGrowsLinearly` (4 s)

```
Assertion failed. Expected value to be less than or equal to the upper bound.
Formatting a chain of conditionals in the false branch on one line of lengths 100 and 800 under CRLF line endings must take time in proportion to the length: processor time 22.8 ms and 381.9 ms (ratio 16.8), wall-clock time 11.6 ms and 192.8 ms (ratio 16.6).

upper bound: 16
actual:      16.569967688711674

Assert.IsLessThanOrEqualTo(MaximumCostRatio, Math.Min(processorTimeRatio, elapsedRatio))
   at Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests.AssertCostGrowsLinearly(String description, Func`2 createDocument, Int32 baseLength) in /home/user/Reihitsu/tests/Reihitsu.Formatter.Test/Regression/FullPipeline/LongExpressionCostTests.cs:line 422
```

Test context, verbatim:
```
a chain of conditionals in the false branch on one line, LF: allocated 4.1 MB and 38.2 MB (ratio 9.3), processor time 23.6 ms and 401.2 ms (ratio 17.0), wall-clock time 13.4 ms and 200.0 ms (ratio 14.9)
a chain of conditionals in the false branch on one line, CRLF: allocated 4.1 MB and 38.1 MB (ratio 9.3), processor time 22.8 ms and 381.9 ms (ratio 16.8), wall-clock time 11.6 ms and 192.8 ms (ratio 16.6)
```

Note for the lead: this is the same `LongExpressionCostTests` class that failed in 15-validator.md (a different case: "one branch per line" in 15, "on one line" here, both timing-ratio bounds). The default run has now failed in the Formatter project twice, so the Core, Cli, Architecture, Tooling, and Playground projects have still not run on any head of this branch.

## Log
/tmp/rh5113-validator16/01-prepare.log
/tmp/rh5113-validator16/02-build.log
/tmp/rh5113-validator16/03-test.log (default run, exit 1)
/tmp/rh5113-validator16/04-line-count.log (line-count rows, exit 0)
