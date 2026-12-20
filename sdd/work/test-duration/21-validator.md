Role: validator
Commit: c3758eb1adc2045ab1b9f03d5665a5d8033cfd23
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present: 11.0.101 at /root/.dotnet/dotnet |
| build-free check | not build-free | changed paths under src/ or tests/ (for example tests/Reihitsu.Analyzer.Test/..., tests/Reihitsu.ArchitectureTests/..., scripts/test.sh, .github/workflows/CostTests.yml); no rule page under documentation/rules/ changed |
| scripts/test.sh --project architecture | not run | not build-free: default-run path taken (ArchitectureTests ran in the default run: 311 passed) |
| Analyzer self-hosting tests | not run | not build-free: default-run path taken (the self-hosting rows ran in the line-count step) |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release, 48 s) |
| scripts/test.sh --no-build | ok | Analyzer 16,887 passed (6 m 53 s console; 416 s timing log); Formatter 10,411 passed (1 m 15 s; 78 s timing log); Core 1,007 passed (6 s); Cli 509 passed, 1 skipped (1 m 9 s); ArchitectureTests 311 passed (1 m 40 s); Tooling 443 passed (32 s); Playground 175 passed (8 s). Reihitsu.SelfHosting.Test not in the default run. 0 failed in every project. |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed (1 m 17 s). The round-1 failure (undiscovered Playground.Test reference) is gone. |
| scripts/test.sh --no-build --project cost (extra) | ok | Analyzer.Test 33 passed, 0 failed (3 m 13 s); Formatter.Test 26 passed, 0 failed (50 s); 59 tests, about 4 m 03 s of test time (timing log: 196 s + 53 s) |

Per-project default-run comparison against the previous validator run (207c2e2): Analyzer 6 m 11 s -> 6 m 53 s (this run's machine load differs; the timing log records 416 s); Formatter 1 m 07 s -> 1 m 15 s; Cli 1 m 11 s -> 1 m 09 s; ArchitectureTests 55 s -> 1 m 40 s; Tooling 28 s -> 32 s. Counts are unchanged except that ArchitectureTests now holds 311 and Playground 175 as before.

## Failures
None.

## Log
/tmp/v21/build.log (build), /tmp/v21/default.log (default run, `--no-build`), /tmp/v21/linecount.log (line-count rows), /tmp/v21/cost.log (`--project cost`). Timing records: `sdd/work/test-duration/timing.log` (role=validator).
