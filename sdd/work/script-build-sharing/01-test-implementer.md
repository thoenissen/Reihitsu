Role: test implementer
Commit: 5847d6b (tests)
Verdict: reproduced (both parts of #2421), tests written (#2164)

All tests are in `tests/Reihitsu.Tooling.Test`. No test carries a requirement tag: no spec covers the repository tooling. At 5847d6b, 32 of the 194 tests in the classes below fail, all for the missing behavior; `--project architecture` passes (331).

# thoenissen/Reihitsu#2421

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ScriptConcurrentBuildTests.ScriptsStartedAtOnceSucceed` (10 rows: every script that builds, twice at once, plus `trace.sh` where both build `src/` projects) | Done-when 1 | `StandInDotnetFixture` | fail, 10 rows |
| `…ScriptDoesNotWaitForTheRunningAppOfAnother` (`trace.sh`, `format.sh`, `test.sh`) | FC-003, other side: only builds take turns | same | pass |
| `…ScriptDoesNotWaitForAProcessAFinishedBuildLeft` (`trace.sh`, `build.sh`, `test.sh`) | FC-003: an SDK build server outlives the build | same | pass |
| `…ScriptDoesNotWaitForAKilledBuild` | FC-003: a build that was killed | same | pass |
| `…ScriptSucceedsWithoutFlock` (`trace.sh`, `build.sh`, `test.sh`) | macOS has no `flock` | same | pass |
| `…TestScriptReportsEveryProjectWhoseBuildFails` | `test.sh` behavior to keep | same | pass |
| `…TestScriptBuildsWithTheConfigurationAndThePropertiesOfTheCaller` | `test.sh` behavior to keep | same | pass |
| `…TestScriptDoesNotBuildWhenTheCallerPassesNoBuild` | `test.sh` behavior to keep | same | pass |
| `ScriptLockedPackageTests.ScriptSucceedsWhileThePackageIsLocked`, row `build.sh` with the analyzer package | Done-when 2, first half | `RepositoryScriptRunner`, real build | fail; the 8 CLI rows pass |
| `ReleaseWorkflowPackageTests.ReleaseWorkflowWritesThePackageWhereItPublishesItFrom`, row analyzer package | Done-when 2, second half | `PackageProjectProperties` | pass |

Renamed because they now cover both packages: `ScriptLockedCliPackageTests` to `ScriptLockedPackageTests`, `ReleaseWorkflowCliPackageTests` to `ReleaseWorkflowPackageTests`, `CliProjectProperties` to `PackageProjectProperties`.

## Scenarios

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Scripts started at once in one checkout | - | stand-in `dotnet` whose build fails while another build runs | reproduced | the losing script exits with 2 (`build.sh` and `test.sh` with 1) and `another build is writing the same files`; expected 0 |
| `build.sh` while the outdated analyzer package is held open | - | real build | reproduced | `NuGet.Build.Tasks.Pack.targets(232,5): error : The process cannot access the file …Reihitsu.Analyzer.1.8.0.nupkg`; expected exit code 0 |

## What the tests fix for the implementer

- The concurrency tests expect the builds of one checkout to take turns. A solution that gives each run its own output directories would also meet the issue but fails them; that choice goes back through the lead.
- `dotnet test` builds and then runs. The test run itself must not keep other scripts waiting, because `Reihitsu.Tooling.Test` starts scripts from inside `test.sh`.
- `lane-check.sh` starts `verify-text-only.sh`, which builds too, so a lock kept until the script ends blocks itself.
- Helper changes: the stand-in of `TimingLogFixture` lets a `dotnet build <project>.csproj` succeed without recording it, so `test.sh` may build before `dotnet test` without breaking the timing, filter, and failure-report tests. `StandInDotnetFixture` now fails overlapping builds and no longer inherits `REIHITSU_TIMING_LOG`. `RepositoryScriptRunner` ends the process tree of a canceled run.

## Check that the guards bite

In a throwaway worktree, since removed, three trial locks ran against these tests:

- A lock descriptor held until the script ends failed the running-app and left-process tests and the `lane-check.sh` row.
- A `mkdir` lock failed the killed-build test.
- `flock -o` around the build passed all of them except `ScriptSucceedsWithoutFlock` for `trace.sh`.

The trials changed only `reihitsu_build_app`, so the `build.sh` and `test.sh` rows of `ScriptsStartedAtOnceSucceed` stayed red in each. No test has yet seen a passing `build.sh` or `test.sh`.

# thoenissen/Reihitsu#2164

Follows decision 1 of `00-lead.md` (the `--config <file>` option, both modes).

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CodeFixRunCommandConfigurationTests.ExecuteAsyncFixesTheHeaderOfTheGivenConfiguration` (option first or last; file named `reihitsu.json` or `header.json`; LF and CRLF) | Done-when | `CodeFixRunCommand.ExecuteAsync` | fail |
| `…ExecuteAsyncResolvesTheConfigurationAgainstTheWorkingDirectory` | README path rule | same | fail |
| `…ExecuteAsyncReportsNoDiagnosticForAFileWithTheConfiguredHeader` | FC-003 | same | fail |
| `…ExecuteAsyncListsTheDiagnosticsThatNeedTheConfiguration` (RH8402, RH4009, RH0001) | decision 1 | same | fail |
| `…ExecuteAsyncInvalidConfigurationArgumentsReturnError` (no value, repeated) | argument errors | same | fail |
| `…ExecuteAsyncMissingConfigurationFileReturnsError` (both modes) | a missing file never reads as `no-diagnostic` | same | fail |
| `…ExecuteAsyncWithoutTheOptionReadsNoConfiguration` | FC-003 | same | pass |
| `…ExecuteAsyncConfigAfterDoubleDashIsTheFixtureDirectory` | FC-003 | same | pass |
| `CodeFixRunCommandLanguageVersionTests`: the two usage lines now end in `[--config <file>]` | usage text | same | 8 tests fail |

## Texts these tests set

No spec or issue decides them; they follow the texts of `--lang-version` and of the fixture directory:

- `apply-fix: missing value for --config.` and `apply-fix: --config may only be specified once.`, each followed by the usage text; the repeated option is reported before its missing value.
- `apply-fix: configuration file not found: <value>`, without the usage text, exit code 2, nothing on standard output.
- An RH0001 diagnostic is listed as `reihitsu.json(line,column)-…`, the name the analyzers know the file by, not as a position in the fixture. The listing today writes the fixture path in front of every position.

A trial patch in a throwaway worktree, since removed, passed every test that expects a diagnostic, a fix, or a clean file, so their expected values can be reached. It had no argument handling, so the argument-error, missing-file, and usage tests have not been seen passing.

# Both issues

## Not covered, and why

- **Taking turns where `flock` is missing (macOS).** The tests require only that a script still works there. #2421 names no platform and `scripts/README.md` supports macOS, so whether macOS also gets the protection is the lead's decision.
- **The original race with real builds.** It fails in 1 of 12 to 15 runs, so a test of it would mostly pass on broken code. The validator can repeat the measurement of the intake check.
- **`scripts/README.md`.** No test reads it; the spec checker compares it.
- **`--config` through `apply-fix.sh` itself.** The wrapper forwards every argument except `--no-install` unchanged, and the tests call the command behind it.
- **RH2008, RH2009, and RH2111** also read limits from the configuration file, through the same `ConfigurationManager.GetConfiguration`. RH4009 covers that path. The README text can name them: the option changes their limits.
- **Failure classes on trivia, rewrites, formatter stability, unsupported shapes, and cost** cannot reach the change: no analyzer, code fix, or formatter code changes.

## Commands

```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~ScriptConcurrentBuildTests|FullyQualifiedName~ScriptLockedPackageTests|FullyQualifiedName~ReleaseWorkflowPackageTests"
scripts/test.sh --project tooling --filter "FullyQualifiedName~CodeFixRunCommand"
scripts/test.sh --project tooling --filter "FullyQualifiedName~ScriptOutputStreamTests|FullyQualifiedName~TestScript|FullyQualifiedName~BuildScript"
scripts/test.sh --project architecture
```

## Timing log

Until the stand-in stopped inheriting the variable, the new tests wrote lines of stand-in runs into `timing.log`. I removed the 34 lines of at most 3 seconds.

## Follow-up candidates

- `test.sh` logs wrong counts when the caller adds `--logger "console;verbosity=normal"`: a run with 162 passed and 32 failed tests was logged as `passed=15 failed=2 skipped=3`, which are the numbers of a summary line a test uses as data. Tooling, so not filtered.
