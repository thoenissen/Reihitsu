Role: validator
Commit: 96d0c76b95013f1273cc613606a2c5c0c5251526
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider.cs, tests/Reihitsu.Analyzer.Test/Formatting/RH5104CommentsMustBeOnTheirOwnLineCodeFixCostTests.cs, tests/Reihitsu.Analyzer.Test/Formatting/RH5104CommentsMustBeOnTheirOwnLineTouchingTokensTests.cs, tests/Reihitsu.ArchitectureTests/General/CostTestCategoryTests.cs |
| scripts/test.sh --project architecture | not run | diff is not build-free; architecture project ran in the default set below |
| Analyzer self-hosting tests | not run | diff is not build-free; covered by the analyzer project of the default set |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | per project, see below |
| line-count rows | ok | selfhosting, filter "Name~RH2008|Name~RH2111": 16 passed, 0 failed, 0 skipped |

Default-run projects (`scripts/test.sh --no-build --project <name>`, no filter, three at a time):

| Project | Result line |
|---|---|
| tooling | Passed! - Failed: 0, Passed: 636, Skipped: 0, Total: 636 |
| analyzer | Passed! - Failed: 0, Passed: 21740, Skipped: 0, Total: 21740 |
| formatter | Passed! - Failed: 0, Passed: 14660, Skipped: 0, Total: 14660 |
| core | Passed! - Failed: 0, Passed: 1195, Skipped: 0, Total: 1195 |
| cli | Passed! - Failed: 0, Passed: 703, Skipped: 1, Total: 704 |
| architecture | Passed! - Failed: 0, Passed: 368, Skipped: 0, Total: 368 |
| playground | Passed! - Failed: 0, Passed: 627, Skipped: 0, Total: 627 |
| selfhosting (line-count rows) | Passed! - Failed: 0, Passed: 16, Skipped: 0, Total: 16 |

Note: the cli project reports one skipped test. This is recorded as reported; it was not diagnosed.

## Failures
None.

## Log
Per-project output, outside the repository:
- /tmp/validator-logs/tooling.log
- /tmp/validator-logs/analyzer.log
- /tmp/validator-logs/formatter.log
- /tmp/validator-logs/core.log
- /tmp/validator-logs/cli.log
- /tmp/validator-logs/architecture.log
- /tmp/validator-logs/playground.log
- /tmp/validator-logs/linecount.log
- /tmp/validator-logs/exits.txt (exit codes)
- /tmp/validator-logs/validator-build.log (build output, at /tmp/validator-build.log)
