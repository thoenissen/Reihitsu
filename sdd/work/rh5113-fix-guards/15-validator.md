Role: validator
Commit: 3a375024f887e4f8a1606496bdb888a71d89df7c
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present; nothing installed |
| scripts/build.sh | ok | Release build succeeded; 0 warnings, 0 errors |
| scripts/test.sh --no-build | failed | The default run stopped at the first failing project (the script runs under `set -e`). Analyzer.Test: 14949 passed, 0 failed, 0 skipped. Formatter.Test: 9151 passed, 1 failed, 0 skipped (9152 total). Core, Cli, Architecture, Tooling, and Playground did not run. |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed |

## Failures
Reihitsu.Formatter.Test: `Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests.ConditionalChainInFalseBranchOneBranchPerLineGrowsLinearly` (4 s)

```
Assertion failed. Expected value to be less than or equal to the upper bound.
Formatting a chain of conditionals in the false branch, one branch per line of lengths 100 and 800 under CRLF line endings must take time in proportion to the length: processor time 14.2 ms and 369.2 ms (ratio 25.9), wall-clock time 11.2 ms and 203.3 ms (ratio 18.1).

upper bound: 16
actual:      18.123110247450615

Assert.IsLessThanOrEqualTo(MaximumCostRatio, Math.Min(processorTimeRatio, elapsedRatio))
```

Test context, verbatim:
```
a chain of conditionals in the false branch, one branch per line, LF: allocated 3.9 MB and 36.7 MB (ratio 9.4), processor time 18.8 ms and 254.7 ms (ratio 13.6), wall-clock time 19.0 ms and 197.1 ms (ratio 10.4)
a chain of conditionals in the false branch, one branch per line, CRLF: allocated 3.9 MB and 36.7 MB (ratio 9.4), processor time 14.2 ms and 369.2 ms (ratio 25.9), wall-clock time 11.2 ms and 203.3 ms (ratio 18.1)
```

## Log
/tmp/rh5113-validator/01-prepare.log
/tmp/rh5113-validator/02-build.log
/tmp/rh5113-validator/03-test.log (default run, exit 1)
/tmp/rh5113-validator/04-line-count.log (line-count rows, exit 0)
