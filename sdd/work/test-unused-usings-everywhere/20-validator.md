Role: validator
Commit: 31f0d59e8ab8cf4f27700687140ced0419e5299e
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 16799/16799; Formatter 10347/10347; Core 1007/1007; Cli 509 passed, 1 skipped, 510 total; ArchitectureTests 302/302; Tooling 404/404; Playground 175/175. Default run excludes SelfHosting by design (scripts/README.md, The default test run) |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/18 passed. Run because the diff adds 623 lines to tests/Reihitsu.SelfHosting.Test/Repository/BuildConfigurationTests.cs |

## Failures
None.

## Log
Full outputs outside the repository: /tmp/validator-out/prepare.log, /tmp/validator-out/build.log, /tmp/validator-out/test.log, /tmp/validator-out/linecount.log
Timing log: sdd/work/test-unused-usings-everywhere/timing.log (SQUAD_ROLE=validator, all build.sh/test.sh runs above)
