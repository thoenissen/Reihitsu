Role: validator
Commit: 5c1c97e
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present: /root/.dotnet/dotnet (11.0.101) |
| build-free check | not build-free | Changed paths under `tests/`: tests/Reihitsu.Tooling.Test/Helpers/ScriptCheckoutFixture.cs, tests/Reihitsu.Tooling.Test/Helpers/StandInDotnetFixture.cs, tests/Reihitsu.Tooling.Test/Unit/StandInDotnetFixtureTests.cs |
| scripts/test.sh --project architecture | not run | Not build-free |
| Analyzer self-hosting tests | not run | Not build-free (no rule page touched) |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Passed/failed/skipped per project: Reihitsu.Analyzer.Test 26554/0/0; Reihitsu.Formatter.Test 15462/0/0; Reihitsu.Core.Test 1292/0/0; Reihitsu.Cli.Test 934/0/4; Reihitsu.ArchitectureTests 375/0/0; Reihitsu.Tooling.Test 653/0/0; Reihitsu.Playground.Test 332/0/0. Exit code 0. Reihitsu.SelfHosting.Test is outside the default run by design (scripts/README.md, *The default test run*) |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed, 0 skipped. Run because the diff adds 19 and 5 and 146 lines to C# test files |

## Failures
None.

## Log
/tmp/lcbp-build.log (build)
/tmp/lcbp-test.log (default run, --no-build)
/tmp/lcbp-linecount.log (line-count rows)
