Role: validator
Commit: 25ac88027468f24453b5d204ed2310e7bf44b1cc
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | failed | Reihitsu.Analyzer.Test: 15543 passed, 0 failed, 0 skipped. Reihitsu.Formatter.Test: 9218 passed, 1 failed, 0 skipped, 9219 total. The log has no result line for any project after Reihitsu.Formatter.Test (Core, CLI, ArchitectureTests and the other default projects are not reported), although the script's exit status was 0. |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed, 0 skipped. Run because the diff adds lines to tests/Reihitsu.ArchitectureTests/Sdd/WorkFolderPointerTests.cs and tests/Reihitsu.ArchitectureTests/Helpers/TemporaryDocuments.cs. |

## Failures
Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests.ConditionalChainInFalseBranchOnOneLineGrowsLinearly [4 s]

```
Error Message:
 Assertion failed. Expected value to be less than or equal to the upper bound.
Formatting a chain of conditionals in the false branch on one line of lengths 100 and 800 under CRLF line endings must take time in proportion to the length: processor time 21.9 ms and 365.1 ms (ratio 16.6), wall-clock time 10.9 ms and 181.9 ms (ratio 16.6).

upper bound: 16
actual:      16.637634103734324

Assert.IsLessThanOrEqualTo(MaximumCostRatio, Math.Min(processorTimeRatio, elapsedRatio))
  Stack Trace:
     at Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests.AssertCostGrowsLinearly(String description, Func`2 createDocument, Int32 baseLength) in /home/user/Reihitsu/tests/Reihitsu.Formatter.Test/Regression/FullPipeline/LongExpressionCostTests.cs:line 548
   at Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests.ConditionalChainInFalseBranchOnOneLineGrowsLinearly() in /home/user/Reihitsu/tests/Reihitsu.Formatter.Test/Regression/FullPipeline/LongExpressionCostTests.cs:line 110
TestContext Messages:
 a chain of conditionals in the false branch on one line, LF: allocated 4.1 MB and 38.1 MB (ratio 9.3), processor time 25.2 ms and 391.4 ms (ratio 15.5), wall-clock time 12.7 ms and 194.3 ms (ratio 15.3)
 a chain of conditionals in the false branch on one line, CRLF: allocated 4.1 MB and 38.0 MB (ratio 9.3), processor time 21.9 ms and 365.1 ms (ratio 16.6), wall-clock time 10.9 ms and 181.9 ms (ratio 16.6)
```

Note: the earlier validator run on ae0f487 failed on a different row of the same test class (`ConditionalChainInFalseBranchOneBranchPerLineGrowsLinearly`, wall-clock ratio 20.8 > 16). Both runs fail on a wall-clock or processor-time ratio assertion in `LongExpressionCostTests`; the diff touches no formatter file. Not rerun for a different result.

## Log
/tmp/validator-test-11.log (default run), /tmp/validator-linecount-11.log (line-count rows), /tmp/build.log (build), /tmp/prep.log (prepare)
