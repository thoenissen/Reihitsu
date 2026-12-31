Role: validator
Commit: ccc11663 (compiled tree as of f0efc6ca; later commits touch only sdd/ and sdd/work/)
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present (11.0.101 at /root/.dotnet) |
| build-free check | not build-free | diff touches src/ and tests/ and non-Markdown files |
| scripts/test.sh --project architecture | ok | run last in the default set, 375 passed, 0 failed; spec commit 0d40d011 landed during the run, so the architecture project was run again on ccc11663: 375 passed, 0 failed |
| Analyzer self-hosting tests | not run | not a build-free diff; covered by the default run |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | see per-project counts below |
| line-count rows | ok | `--no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed |

Per project (default run, scripts/README.md "The default test run", seven projects; SelfHosting excluded by design):

| Project | Passed | Failed | Skipped |
|---|---|---|---|
| Reihitsu.Analyzer.Test | 26510 | 0 | 0 |
| Reihitsu.Formatter.Test | 15558 | 0 | 0 |
| Reihitsu.Core.Test | 1265 | 0 | 0 |
| Reihitsu.Cli.Test | 930 | 0 | 4 |
| Reihitsu.Tooling.Test | 642 | 0 | 0 |
| Reihitsu.Playground.Test | 332 | 0 | 0 |
| Reihitsu.ArchitectureTests | 375 | 0 | 0 |

Runs: analyzer with formatter, core with cli, tooling with playground, architecture last. All exit codes 0.

## Failures
None.

## Log
Full output of each run outside the repository: /tmp/val-hbl/ (prepare.log, build.log, test-<project>.log, test-architecture-rerun.log, linecount.log).
