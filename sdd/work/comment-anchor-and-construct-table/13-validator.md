Role: validator
Commit: 1b01f2cbb1c509719c12baf21e8a75884e5f7895
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths printed (the run's C# files, src and tests), so the full run applies |
| scripts/test.sh --project architecture | not run | not build-free |
| Analyzer self-hosting tests | not run | not a build-free diff; the Analyzer.Test default run includes them |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release, 2m14s) |
| scripts/test.sh --no-build | ok | Analyzer.Test 18502/0 failed; Formatter.Test 13585/0; Core.Test 1126/0; Cli.Test 703 passed, 1 skipped, 0 failed; ArchitectureTests 367/0; Tooling.Test 629/0; Playground.Test 179/0. Total 0 failed in 7 projects |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed, 0 skipped |

Note: the diff also touches documentation/rules/RH5049.md, so the Analyzer self-hosting rows of the build-free case would apply if the diff were build-free; it is not, so they ran inside the default run.

## Failures
None.

## Log
/tmp/validator/build.log
/tmp/validator/test.log
/tmp/validator/linecount.log
Timing log: /home/user/Reihitsu/sdd/work/comment-anchor-and-construct-table/timing.log
