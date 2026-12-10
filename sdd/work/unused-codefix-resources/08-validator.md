Role: validator
Commit: 3d94165123031ab1b75029fe6f73d9da96036b4c
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present; nothing installed |
| scripts/build.sh | ok | Release build succeeded; 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 14895 passed, 0 failed; Formatter 9152 passed, 0 failed; Core 1009 passed, 0 failed; Cli 482 passed, 1 skipped, 0 failed; ArchitectureTests 282 passed, 0 failed; Tooling 336 passed, 0 failed; Playground 175 passed, 0 failed |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed (the diff adds 39 lines to `tests/Reihitsu.Analyzer.Test/Resources/CodeFixResourcesTests.cs`) |

## Failures
None.

Note for the lead: the formatter project's `LongExpressionCostTests.ConditionalChainInFalseBranchOneBranchPerLineGrowsLinearly`, which failed in the run recorded in `07-validator.md` (commit 56701e0, CRLF wall-clock ratio 17.0 against bound 16), passed in this run. This is one fresh default run on the final tree, not a rerun of that test; it was not run in isolation. The run does not establish whether the timing test is flaky. That judgement is the lead's.

## Log
- Default run (full output): `/tmp/val2-test.log`
- Build: `/tmp/val2-build.log`
- Prepare: `/tmp/val2-prepare.log`
- Line-count rows: `/tmp/val2-linecount.log`
