Role: validator
Commit: b3418c9
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/Reihitsu.Cli/Reihitsu.Cli.csproj, tests/Reihitsu.Tooling.Test/Helpers/*.cs and Unit/*.cs, scripts/*.sh and scripts/lib/dotnet-env.sh |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 17232/17232; Formatter 12090/12090; Core 1071/1071; Cli 683 passed, 1 skipped, 0 failed (684); ArchitectureTests 331/331; Tooling 524/524; Playground 175/175 |
| line-count rows | ok | 16 passed, 0 failed (selfhosting, filter RH2008|RH2111) |

Notes: the first two default-run attempts were stopped by the background time limit during the Tooling project (no failure reported); the third, complete run exited 0. Results above are from that complete run.

## Failures
None.

## Log
/tmp/validator-build.log (build), /tmp/validator-test3.log (default run, exit 0), /tmp/validator-linecount.log (line-count rows)
