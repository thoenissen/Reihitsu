Role: validator
Commit: 625b9943e0112d984eb566ee033a26f7f2bc194d
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 already present at `$HOME/.dotnet`; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13557 passed; Formatter 7978 passed; Core 1001 passed; Cli 482 passed, 1 skipped (of 483); ArchitectureTests 282 passed; Tooling 288 passed; Playground 132 passed. 0 failed in every project |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed. Run because the diff adds 2623 lines to `tests/Reihitsu.Analyzer.Test/Design/RH3106UnnecessaryDelegateParenthesesShouldBeRemovedLambdaReturnTests.cs` |

## Failures
None.

The one skipped test is in `Reihitsu.Cli.Test` (482 passed, 1 skipped); the run reports it as skipped, not failed.

## Log
/tmp/validator-rh3106/ (prepare.log, build.log, test.log, linecount.log)
