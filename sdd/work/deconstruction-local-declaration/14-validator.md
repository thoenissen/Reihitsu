Role: validator
Commit: e9a2061
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | Changed paths under src/ and tests/ (for example src/Reihitsu.Analyzer/Rules/Layout/RH5021LocalDeclarationsShouldBeFollowedByABlankLineAnalyzer.cs, tests/Reihitsu.Core.Test/BlankLineSpacingPolicyTests.cs); also non-Markdown paths in sdd/specs/requirement-ids.txt |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 16979/16979; Formatter 10650/10650; Core 1071/1071; Cli 639 passed, 1 skipped, 0 failed (640 total); ArchitectureTests 331/331; Tooling 485/485; Playground 175/175; SelfHosting covered by the line-count row below |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16 passed, 0 failed |

## Failures
None.

## Log
/tmp/val-prepare.log, /tmp/val-build.log, /tmp/val-test.log (default run, full output), /tmp/val-linecount.log
