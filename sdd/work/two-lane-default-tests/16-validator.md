Role: validator
Commit: f8e09fe26395edbe3fcee18b9369f177933d4caf
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present (/root/.dotnet/dotnet, 11.0.101); nothing installed |
| build-free check | not build-free | the diff changes C# under `src/` and `tests/` (tests/Reihitsu.ArchitectureTests, tests/Reihitsu.Tooling.Test, scripts/test.sh, workflows); no rule page under `documentation/rules/` changed |
| scripts/test.sh --project architecture | not run | build-free only |
| Analyzer self-hosting tests | not run | no rule page touched |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release, Reihitsu.sln) |
| scripts/test.sh --no-build | ok | Tooling 708/0 failed; Formatter 15570/0; Analyzer 29640/0; Core 1292/0; Cli 935/0 failed, 4 skipped; ArchitectureTests 375/0; Playground 332/0 |
| analyzer rows | ok | SelfHosting.Test 445 passed, 0 failed, 0 skipped (AnalyzerReportsNoViolationsOnOwnSourceCode, BuildConfigurationTests, RuleSeverityTests) |

Durations (from each project's "Passed!" line): Tooling 8 m 6 s; Formatter 2 m 38 s; Analyzer 11 m 1 s; Core 14 s; Cli 1 m 29 s; ArchitectureTests 1 m 2 s; Playground 13 s. Default run wall clock about 16 minutes. Analyzer rows 1 m 37 s.

The Cli skips are the platform-specific tests (Section header, Refused read, and two OnWindows tests) and are not failures.

## Failures
None.

## Log
/tmp/validator-test.log (default run), /tmp/validator-build.log (build), /tmp/validator-rows.log (analyzer rows)
