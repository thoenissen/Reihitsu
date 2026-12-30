Role: validator
Commit: cabfa44fd9bf3b3eac045254b0088fa227c26ead
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (C# sources, resx, packed README src/Reihitsu.Analyzer.Package/README.MD, tests) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free; the default run covers Analyzer tests, the self-hosting project is run through the line-count rows |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 24776/24776 passed; Formatter 15169/15169; Core 1236/1236; Cli 930 passed, 4 skipped (934); ArchitectureTests 368/368; Tooling 642/642; Playground 633/633. Zero failures. The first attempt was stopped at its background time limit before the suite finished; it was restarted once with the same full command and that complete run is the one reported. |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed, 0 skipped |

Note: the default run excludes Reihitsu.SelfHosting.Test and the tests of the Cost category (scripts/README.md, The default test run). Those cost tests (RH5118ClosingParenthesisMustBeOnLineOfLastArgumentCodeFixCostTests, WrappedListAnalysisCostTests) are not part of the default run and were not run by this validator.

## Failures
None.

## Log
- /tmp/validator-build.log (build)
- /tmp/validator-test2.log (default run, complete; the earlier attempt is /tmp/validator-test.log, stopped)
- /tmp/validator-linecount.log (line-count rows)
- Timing log: /home/user/Reihitsu/sdd/work/arguments-close-switch-arms/timing.log (gitignored, not committed)
