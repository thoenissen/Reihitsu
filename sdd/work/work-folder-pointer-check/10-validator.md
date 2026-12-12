Role: validator
Commit: ae0f4878fb0773af9318f149f4532ed89fe4da5a
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | failed | Reihitsu.Analyzer.Test: 15543 passed, 0 failed. Reihitsu.Formatter.Test: 9218 passed, 1 failed, 9219 total. The log shows no result line for any project after Reihitsu.Formatter.Test, so the default run's remaining projects are not reported. |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed. Run because the diff adds lines to tests/Reihitsu.ArchitectureTests/Sdd/WorkFolderPointerTests.cs and tests/Reihitsu.ArchitectureTests/Helpers/TemporaryDocuments.cs. |

## Failures
Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests.ConditionalChainInFalseBranchOneBranchPerLineGrowsLinearly [4 s]

```
Error Message:
 Assertion failed. Expected value to be less than or equal to the upper bound.
Formatting a chain of conditionals in the false branch, one branch per line of lengths 100 and 800 under LF line endings must take time in proportion to the length: processor time 15.1 ms and 500.3 ms (ratio 33.1), wall-clock time 12.1 ms and 252.7 ms (ratio 20.8).

upper bound: 16
actual:      20.801203529915373

Assert.IsLessThanOrEqualTo(MaximumCostRatio, Math.Min(processorTimeRatio, elapsedRatio))
  Stack Trace:
     at Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests.AssertCostGrowsLinearly(String description, Func`2 createDocument, Int32 baseLength) in /home/user/Reihitsu/tests/Reihitsu.Formatter.Test/Regression/FullPipeline/LongExpressionCostTests.cs:line 548
   at Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests.ConditionalChainInFalseBranchOneBranchPerLineGrowsLinearly() in /home/user/Reihitsu/tests/Reihitsu.Formatter.Test/Regression/FullPipeline/LongExpressionCostTests.cs:line 100
TestContext Messages:
 a chain of conditionals in the false branch, one branch per line, LF: allocated 3.9 MB and 36.7 MB (ratio 9.4), processor time 15.1 ms and 500.3 ms (ratio 33.1), wall-clock time 12.1 ms and 252.7 ms (ratio 20.8)
```

Note for the lead: the diff (origin/main...HEAD) touches no formatter file, so this is a timing-ratio assertion in a formatter regression test. It is recorded as a failure, not rerun. The validator does not diagnose it.

Scope note: the default run's log stops after Reihitsu.Formatter.Test. scripts/test.sh runs under `set -euo pipefail`, so the failing project may have ended the script early. Projects after it (for example Core, CLI, ArchitectureTests) have no result in this run and are not reported as passed.

## Log
/tmp/validator-test.log (default run), /tmp/validator-linecount.log (line-count rows), /tmp/build.log (build), /tmp/prep.log (prepare)
