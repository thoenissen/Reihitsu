Role: validator
Commit: e470851b2b245c641b4bc290898dfec8ca5e7283
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (src/Reihitsu.Core, src/Reihitsu.Formatter, src/Reihitsu.Analyzer*, tests/Reihitsu.Analyzer.Test, and others), so the full run applied |
| scripts/test.sh --project architecture | not run | not build-free case; covered by the default run below |
| Analyzer self-hosting tests | not run | not build-free case; covered by the default run below |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | all seven default projects passed, 0 failed (per-project counts below) |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed |

Default run, per project (each run alone-or-three-parallel as the prompt allowed; no project failed, so no rerun):

| Project | Passed | Failed | Skipped |
|---|---|---|---|
| Reihitsu.Analyzer.Test | 23807 | 0 | 0 |
| Reihitsu.Formatter.Test | 14982 | 0 | 0 |
| Reihitsu.Core.Test | 1234 | 0 | 0 |
| Reihitsu.Cli.Test | 930 | 0 | 4 |
| Reihitsu.ArchitectureTests | 368 | 0 | 0 |
| Reihitsu.Tooling.Test | 637 | 0 | 0 |
| Reihitsu.Playground.Test | 633 | 0 | 0 |

Line-count rows (Reihitsu.SelfHosting.Test, filtered): 16 passed, 0 failed, 0 skipped.

Timing was taken with REIHITSU_TIMING_LOG set to sdd/work/excluded-string-region-lines/timing.log. Three projects ran in parallel (analyzer, formatter, core), then cli, architecture, playground, then tooling; the timing log therefore reflects that concurrency. Durations for reference: analyzer 8 m 23 s, formatter 3 m 24 s, cli 2 m 06 s, tooling 6 m 21 s.

## Failures
None.

## Log
Captured output per project, outside the repository: /tmp/valrun/analyzer.log, /tmp/valrun/formatter.log, /tmp/valrun/core.log, /tmp/valrun/cli.log, /tmp/valrun/architecture.log, /tmp/valrun/playground.log, /tmp/valrun/tooling.log, /tmp/valrun/linecount.log. Build output: /tmp/val-build.log. Prepare output: /tmp/val-prepare.log.
