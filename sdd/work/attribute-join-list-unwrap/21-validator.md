Role: validator
Commit: dae74f56c44ef0bdd8e5f8aa60fea57136c1361f
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present, no install needed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13973/13973; Formatter 9138/9138; Core 1003/1003; Cli 482 passed, 1 skipped of 483 (OnWindowsADirectoryDifferingOnlyInCaseIsTheSameDirectory); ArchitectureTests 282/282; Tooling 309/309; Playground 175/175. Zero failed in every project |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 18 passed, 0 failed. Run because the diff adds lines to test files |

## Failures
None.

## Log
/tmp/validator-21/test-default.log
/tmp/validator-21/line-count-rows.log
