Role: validator
Commit: a9ad6879ece54b427a1d7324453c68ac0b618088
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present (/root/.dotnet, 11.0.101) |
| build-free check | not build-free | tests/Reihitsu.SelfHosting.Test/Repository/BuildConfigurationTests.cs (and .editorconfig is not Markdown) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 17047/17047; Formatter 10722/10722; Core 1077/1077; Cli 639 passed, 1 skipped (0 failed); ArchitectureTests 331/331; Tooling 485/485; Playground 175/175; SelfHosting passed (default run, no failures) |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16/16 passed |

## Failures
None.

## Log
/tmp/val/build.log, /tmp/val/test.log (default run, full output), /tmp/val/linecount.log (line-count rows)
