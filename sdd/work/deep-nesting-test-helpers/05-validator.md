Role: validator
Commit: 8030115
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, no install |
| build-free check | not build-free | paths under tests/Reihitsu.Tooling.Test (Helpers, Unit) and the .md handovers; the C# changes are in tests/ |
| scripts/test.sh --project architecture | not run | not build-free |
| Analyzer self-hosting tests | not run | not build-free and no rule page under documentation/rules/ touched |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 17057/0 failed; Formatter 11745/0; Core 1071/0; Cli 668 passed, 1 skipped, 0 failed; ArchitectureTests 331/0; Tooling 508/0; Playground 175/0 |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16 passed, 0 failed |

## Failures
None.

## Log
/tmp/validator-out/build.log
/tmp/validator-out/test.log
/tmp/validator-out/linecount.log
