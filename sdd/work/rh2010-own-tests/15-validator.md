Role: validator
Commit: ed20ed2f625705484d457083683803bb56a86365
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | 168 changed paths under tests/ (for example tests/Reihitsu.Analyzer.Test/Analyzer/RH0001ConfigurationFileMustBeValidAnalyzerTests.cs) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 25489 passed, 0 failed, 0 skipped; Formatter 15334 passed, 0 failed, 0 skipped; Core 1265 passed; Cli 930 passed, 0 failed, 4 skipped (934 total); ArchitectureTests 368 passed; Tooling 642 passed; Playground 332 passed; all 0 failed |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111|Name~RH2010"`: 27 passed, 0 failed, 0 skipped |

## Failures
None.

## Log
/tmp/validator-2/build.log, /tmp/validator-2/test.log, /tmp/validator-2/linecount.log
