Role: validator
Commit: 14823ce
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet; nothing installed |
| build-free check | not build-free | `tests/Reihitsu.Tooling.Test/Unit/TriviaFreeCommandRangeOperatorTests.cs` (under `tests/`, a C# file; 94 lines added) |
| scripts/test.sh --project architecture | not run | not build-free |
| Analyzer self-hosting tests | not run | not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 17047/17047; Formatter 10722/10722; Core 1077/1077; Cli 639 passed, 1 skipped, 0 failed (skip reason not inspected); ArchitectureTests 331/331; Tooling 493/493; Playground 175/175 |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16/16 passed |

## Failures
None.

## Log
/tmp/squad/validator/build.log
/tmp/squad/validator/test.log
/tmp/squad/validator/linecount.log
