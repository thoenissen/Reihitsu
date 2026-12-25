Role: validator
Commit: f92079a972a097460a161391dcb60bbc2f736ff9
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksCodeFixProvider.cs and tests/Reihitsu.Analyzer.Test/Formatting/RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksClosingBraceTests.cs printed; check printed no error |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | no rule page under documentation/rules/ changed |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 21476/21476 (1 min 38 s run, 6 min 9 s test); Formatter 14526/14526; Core 1195/1195; Cli 703 passed, 1 skipped, 0 failed (704 total); ArchitectureTests 368/368; Tooling 636/636; Playground 627/627; Full run exit 0. SelfHosting is not listed in this run's output; its RH2008/RH2111 rows ran in the line-count step |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16/16 passed |

## Failures
None.

## Log
Build output: /tmp/rh7501/build.log
Default test run output: /tmp/rh7501/test.log
Line-count rows output: /tmp/rh7501/linecount.log
Timing log: /home/user/Reihitsu/sdd/work/rh7501-comment-before-brace/timing.log (not staged)
