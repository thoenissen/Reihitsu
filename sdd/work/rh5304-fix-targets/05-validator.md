Role: validator
Commit: c554ed953307298871679cd51aa63f4a1a957fb9
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | tests/Reihitsu.Analyzer.Test/Formatting/RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzerTests.cs |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | per project below, run as two parallel streams with no filter |
| line-count rows | ok | 16 passed, 0 failed, 0 skipped (selfhosting, Name~RH2008\|Name~RH2111) |

Per-project results of the default run (the eight runs, exit codes from exit.txt):

| Project | Exit | Passed | Failed | Skipped | Total |
|---|---|---|---|---|---|
| analyzer | 0 | 17061 | 0 | 0 | 17061 |
| formatter | 0 | 11745 | 0 | 0 | 11745 |
| core | 0 | 1071 | 0 | 0 | 1071 |
| cli | 0 | 668 | 0 | 1 | 669 |
| architecture | 0 | 331 | 0 | 0 | 331 |
| tooling | 0 | 506 | 0 | 0 | 506 |
| playground | 0 | 175 | 0 | 0 | 175 |
| selfhosting (line-count rows) | 0 | 16 | 0 | 0 | 16 |

The one skipped test is in the cli project; the run did not change it.

## Failures
None.

## Log
/tmp/validate-1477 (exit.txt, analyzer.log, formatter.log, core.log, cli.log, architecture.log, tooling.log, playground.log, linecount.log); build log at /tmp/validate-1477-build.log
