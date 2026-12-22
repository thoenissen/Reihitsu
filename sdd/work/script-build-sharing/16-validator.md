Role: validator
Commit: 4412d27578615fcd879e81db69f7a16d3fe196c9
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet; nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (Reihitsu.Analyzer.Package.csproj, Reihitsu.Cli.csproj, src/Reihitsu.Tooling/*, tests/Reihitsu.Tooling.Test/* and helpers, scripts/build.sh, scripts/test.sh, scripts/apply-fix.sh, scripts/lib/dotnet-env.sh) |
| scripts/test.sh --project architecture | not run | not build-free-case; full run applies |
| Analyzer self-hosting tests | not run | covered by the default run (Reihitsu.Analyzer.Test) |
| scripts/build.sh | ok | 0 warning(s), 0 error(s), Release |
| scripts/test.sh --no-build | ok | Analyzer 17254/0 failed/0 skipped; Formatter 12406/0/0; Core 1071/0/0; Cli 697 passed/0 failed/1 skipped (698 total); ArchitectureTests 331/0/0; Tooling 629/0/0; Playground 177/0/0 |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed, 0 skipped. Run because the diff adds lines to test files (tests/Reihitsu.Tooling.Test/Unit/ScriptConcurrentBuildTests.cs 455, GitRepositoryFixture.cs 129, StandInDotnetFixture.cs 124 and others) |

Timing-log prefix (`SQUAD_ROLE=validator REIHITSU_TIMING_LOG=<repo>/sdd/work/script-build-sharing/timing.log`) used on every build.sh and test.sh run.

## Failures
None.

## Log
/tmp/validator/prepare.log
/tmp/validator/build.log
/tmp/validator/test.log
/tmp/validator/linecount.log
