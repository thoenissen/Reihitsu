Role: validator
Commit: 966ce7824a77875b2cb855f2a15eb21ac2b97dc5
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/Reihitsu.Tooling/{Enumerations/TriviaFreeFileStatus.cs, TriviaFreeCommand.cs, TriviaFreeFileResult.cs, TriviaFreeGapDifference.cs, TriviaFreeMeasurement.cs}, tests/Reihitsu.Tooling.Test/Unit/{TriviaFreeCommandAcceptedGapTests.cs, TriviaFreeCommandMeasurementTests.cs}; also scripts/trivia-free.sh, scripts/README.md, sdd/policy.md (non-Markdown: trivia-free.sh) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free; documentation/rules/ untouched |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 16887/0 failed; Formatter 10411/0; Core 1007/0; Cli 509 passed, 1 skipped, 0 failed; ArchitectureTests 311/0; Tooling 472/0; Playground 175/0; SelfHosting passed (default run) |
| line-count rows | ok | diff adds 509 lines to tests/Reihitsu.Tooling.Test (TriviaFreeCommandAcceptedGapTests.cs) and 122 lines to TriviaFreeMeasurement.cs (src). SelfHosting filter Name~RH2008|Name~RH2111: 16 passed, 0 failed |

## Failures
none

## Log
/tmp/validator-build.log (build), /tmp/validator-test.log (default run, --no-build), /tmp/validator-linecount.log (line-count rows)
