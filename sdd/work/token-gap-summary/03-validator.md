Role: validator
Commit: 8ba1eea
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/Reihitsu.Formatter/Pipeline/Core/Utilities/TokenGapUtilities.cs |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff does not touch documentation/rules |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 17232/0 failed; Formatter 12090/0; Core 1071/0; Cli 683 passed, 1 skipped, 0 failed; ArchitectureTests 331/0; Tooling 533/0; Playground 175/0 |
| line-count rows | not run | diff adds no lines to a test file (numstat: 6 added, 3 removed, only src/) |

## Failures
none

## Log
/tmp/validator-test.log (default test run, full output); /tmp/validator-build.log (Release build)
