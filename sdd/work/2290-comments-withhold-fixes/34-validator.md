Role: validator
Commit: 5fbd7d9d0159af5ef7dda29713042dbda42207d7
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 already present at /root/.dotnet, nothing installed |
| build-free check | not build-free | 298 changed paths outside Markdown, including src/ (CodeFixes, Analyzer RH5104, ReportedCommentLineUtilities.cs) and tests/ |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | default set, see per-project counts below |
| line-count rows | ok | RH2008/RH2111 rows: 16 passed, 0 failed (SelfHosting.Test) |
| cost run: CommentOnChangedLineCheckCostTests | fail | `--project cost --filter "FullyQualifiedName~CommentOnChangedLineCheckCostTests"`: 3 passed, 1 failed (see Failures) |
| cost run: RH5104CommentsMustBeOnTheirOwnLineAnalysisCostTests | ok | 8 passed, 0 failed |

Default run per project (`--no-build`):
- Reihitsu.Analyzer.Test: 21446 passed, 0 failed, 0 skipped
- Reihitsu.Formatter.Test: 14526 passed, 0 failed, 0 skipped
- Reihitsu.Core.Test: 1195 passed, 0 failed, 0 skipped
- Reihitsu.Cli.Test: 703 passed, 0 failed, 1 skipped
- Reihitsu.ArchitectureTests: 368 passed, 0 failed, 0 skipped
- Reihitsu.Tooling.Test: 636 passed, 0 failed, 0 skipped
- Reihitsu.Playground.Test: 627 passed, 0 failed, 0 skipped

Note: the cost tests were run through `--project cost` with the name filter, because `--project analyzer` adds `TestCategory!=Cost` and selects none of them. The cost classes were run once each, on their own, after the default run.

## Failures
Reihitsu.Analyzer.Test, cost category, serial run:

`Reihitsu.Analyzer.Test.Base.CommentOnChangedLineCheckCostTests.ApplyingAJointFixAllGrowsLinearlyBesideACommentOnALineItDoesNotChange`

Assertion output, verbatim:
```
Assertion failed. Expected value to be less than or equal to the upper bound.
Fix All for 200 and 1600 attribute lists beside one comment behind code under LF line endings must take time in proportion to the number of lists: processor time 55.2 ms and 115.0 ms (ratio per Fix All 16.7), wall-clock time 50.9 ms and 107.4 ms (ratio per Fix All 16.9).

upper bound: 16
actual:      16.66263445728152

Assert.IsLessThanOrEqualTo(limits.MaximumCostRatio, Math.Min(processorTimeRatio, elapsedRatio))
   at Reihitsu.Analyzer.Test.Base.LinearCostVerifier.AssertGrowsLinearlyAsync(...) in /home/user/Reihitsu/tests/Reihitsu.Analyzer.Test/Base/LinearCostVerifier.cs:line 116
   at Reihitsu.Analyzer.Test.Base.CommentOnChangedLineCheckCostTests.ApplyingAJointFixAllGrowsLinearlyBesideACommentOnALineItDoesNotChange() in /home/user/Reihitsu/tests/Reihitsu.Analyzer.Test/Base/CommentOnChangedLineCheckCostTests.cs:line 162
```

Not rerun, per the role. No diagnosis is given here.

## Log
/tmp/val-test-full.log (default run, `--no-build`)
/tmp/val-build.log (Release build)
/tmp/val-cost1.log (CommentOnChangedLineCheckCostTests, failing run)
/tmp/val-cost2.log (RH5104 cost tests)
/tmp/val-linecount.log (line-count rows)
