Role: validator
Commit: 8b9760673440818ff67d5e4d07100cc21432ba3c
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13541/13541; Formatter 7978/7978; Core 1001/1001; Cli 482 passed, 1 skipped (483); ArchitectureTests 282/282; Tooling 288/288; Playground 132/132. 0 failed |
| line-count rows | ok | selfhosting --filter "Name~RH2008|Name~RH2111": 18/18 passed. Run because the diff adds 366 lines to RH0001ConfigurationFileMustBeValidAnalyzerTests.cs and lines to other test files |

## Failures
None.

## Log
/tmp/validator-rh0001/prepare.log, /tmp/validator-rh0001/build.log, /tmp/validator-rh0001/test.log, /tmp/validator-rh0001/linecount.log
