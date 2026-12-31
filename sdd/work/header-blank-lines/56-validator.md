Role: validator
Commit: 50cf3c8f884bc3521163685cd9f19648cbc2ed4c
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet |
| build-free check | not build-free | src/ and tests/ paths and non-Markdown files changed |
| scripts/test.sh --project architecture | ok | not the build-free run; run as a default-set project: 375 passed, 0 failed |
| Analyzer self-hosting tests | ok | covered by the analyzer project run (default set) |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | run per project with --project (each builds its project first); analyzer 26554/0 failed/0 skipped; formatter 15462/0/0; core 1292/0/0; cli 934/0/4; tooling 642/0/0; playground 332/0/0; architecture 375/0/0 |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16 passed, 0 failed |

## Failures
None.

## Log
/tmp/hbl-validator/ (build.log, analyzer.log, formatter.log, core.log, cli.log, tooling.log, playground.log, architecture.log, linecount.log); timing log at sdd/work/header-blank-lines/timing.log
