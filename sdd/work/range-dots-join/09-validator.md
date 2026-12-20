Role: validator
Commit: 7afebfe
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet; nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (3 src files, 4 test files) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free (no rule page touched in the check of the build-free case) |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 16959 passed / 0 failed / 0 skipped; Formatter 10650 / 0 / 0; Core 1013 / 0 / 0; Cli 639 / 0 / 1 skipped; ArchitectureTests 331 / 0 / 0; Tooling 485 / 0 / 0; Playground 175 / 0 / 0 |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16 passed / 0 failed. Run because the diff adds lines to test .cs files (158, 74, 119, 59) |

## Failures
None.

Note: the single skipped test is in Reihitsu.Cli.Test (639 passed, 1 skipped); the run reports it as skipped, not failed.

## Log
/tmp/rdj-build.log (build), /tmp/rdj-test.log (default run, --no-build), /tmp/rdj-linecount.log (line-count rows)
