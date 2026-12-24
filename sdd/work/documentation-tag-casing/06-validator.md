Role: validator
Commit: 6825595
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, no install |
| build-free check | not build-free | src/ and tests/ paths changed (RH8205 analyzer, code fix, resources, package README, tests, architecture test); documentation/rules/RH8205.md also changed |
| scripts/test.sh --project architecture | ok | 368 passed, 0 failed, 0 skipped (run as part of the full set) |
| Analyzer self-hosting tests | ok | not run alone; covered by the analyzer project run (20706 passed) |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | tooling 636/0/0; architecture 368/0/0; analyzer 20706/0/0; formatter 13743/0/0; core 1151/0/0; cli 703 passed, 1 skipped, 0 failed; playground 179/0/0; selfhosting not a default project, see line-count rows |
| line-count rows | ok | `--no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed, 0 skipped |

Run shape: build once in foreground; then two concurrent background lanes (lane 1: tooling, architecture, line-count rows; lane 2: analyzer, formatter, core, cli, playground), all with --no-build and the timing-log prefix. Every exit code was 0; no project failed, so no solo reruns were made.

## Failures
None.

## Log
Per-project output: /tmp/val/tooling.log, /tmp/val/architecture.log, /tmp/val/linecount.log, /tmp/val/analyzer.log, /tmp/val/formatter.log, /tmp/val/core.log, /tmp/val/cli.log, /tmp/val/playground.log; build: /tmp/val/build.log; exit codes: /tmp/val/exit-lane1.txt, /tmp/val/exit-lane2.txt.
