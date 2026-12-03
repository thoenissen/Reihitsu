Role: validator
Commit: 89f7caf368976cfd9d78360d8ea3239d8c3fc8d7
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 already present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13209/13209; Formatter 7951/7951; Core 1001/1001; Cli 482 passed, 1 skipped (483); ArchitectureTests 282/282; Tooling 288/288; Playground 113/113. The skip is in Cli, pre-existing, not in this run's changes. The default set excludes SelfHosting. |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/18 passed. Run because the diff adds 767 and 464 lines to two test files under tests/Reihitsu.Analyzer.Test/Ordering/. |

Note on the run: my first default run was cut off by my own 590-second command timeout during the Tooling project, so its output is incomplete and was not used. I reran the full default set in the background with a longer limit (no filter, no project narrowing). That complete run is the one reported above.

## Failures
None.

## Log
- /tmp/val-test2.log (complete default run, exit 0)
- /tmp/val-build.log (Release build, exit 0)
- /tmp/val-prepare.log (prepare, exit 0)
- /tmp/val-linecount.log (line-count rows, exit 0)
- /tmp/val-test.log (interrupted first run, incomplete, superseded by val-test2.log)
