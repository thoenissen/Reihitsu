Role: validator
Commit: 56701e05a1f6353d7e158070ac095ea59ee67fb3
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present; nothing installed |
| scripts/build.sh | ok | Release build succeeded; 0 warnings, 0 errors |
| scripts/test.sh --no-build | failed | Analyzer: 14895 passed, 0 failed. Formatter: 9151 passed, 1 failed (9152 total). The run stopped at the formatter project. Core, Cli, ArchitectureTests, Tooling, and Playground were not reached. |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed |

## Failures
- `Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests.ConditionalChainInFalseBranchOneBranchPerLineGrowsLinearly` (3 s)

Error Message:
```
Assertion failed. Expected value to be less than or equal to the upper bound.
Formatting a chain of conditionals in the false branch, one branch per line of lengths 100 and 800 under CRLF line endings must take time in proportion to the length: processor time 10.6 ms and 317.1 ms (ratio 29.9), wall-clock time 9.8 ms and 167.2 ms (ratio 17.0).

upper bound: 16
actual:      17.009573905258016

Assert.IsLessThanOrEqualTo(MaximumCostRatio, Math.Min(processorTimeRatio, elapsedRatio))
```

Stack Trace (top frame): `LongExpressionCostTests.AssertCostGrowsLinearly` at `tests/Reihitsu.Formatter.Test/Regression/FullPipeline/LongExpressionCostTests.cs:line 422`, called from `ConditionalChainInFalseBranchOneBranchPerLineGrowsLinearly` at line 83.

TestContext Messages:
```
a chain of conditionals in the false branch, one branch per line, LF: allocated 3.9 MB and 36.6 MB (ratio 9.4), processor time 12.2 ms and 328.8 ms (ratio 27.0), wall-clock time 11.7 ms and 175.0 ms (ratio 14.9)
a chain of conditionals in the false branch, one branch per line, CRLF: allocated 3.9 MB and 36.6 MB (ratio 9.4), processor time 10.6 ms and 317.1 ms (ratio 29.9), wall-clock time 9.8 ms and 167.2 ms (ratio 17.0)
```

Not run: the default run did not reach the remaining projects (`Reihitsu.Core.Test`, `Reihitsu.Cli.Test`, `Reihitsu.ArchitectureTests`, `Reihitsu.Tooling.Test`, `Reihitsu.Playground.Test`). Their results are unknown for this tree.

## Log
- Default run (full output): `/tmp/val-test.log`
- Build: `/tmp/val-build.log`
- Prepare: `/tmp/val-prepare.log`
- Line-count rows: `/tmp/val-linecount.log`
