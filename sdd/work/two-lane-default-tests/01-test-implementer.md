Role: test implementer
Commit: 2236ab0
Verdict: tests written

## Tests

No test carries a requirement tag: no spec covers the repository scripts. "D1" to "D4" are the rows of *Decisions taken* in `00-lead.md`; "README" is a contract section of `scripts/README.md`. All new tests of `TestScriptLaneTests` run a copy of `scripts/test.sh` in a checkout of its own against the stand-in `dotnet` of `TestLaneFixture`, which records the start and end of every build and test run and can hold the tests of one project.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `TestScriptLaneTests.DefaultRunRunsEveryOtherProjectWhileTheAnalyzerTestsRun` (no argument, `--project all`, `--no-build`, `--filter`) | Issue, item 1; D1 | `TestLaneFixture` | fails: no other project ends while the analyzer tests are held |
| `TestScriptLaneTests.SecondLaneRunsOneProjectAfterAnotherAndTheToolingTestsFirst` | Issue, item 1 (two lanes, tooling first) | `TestLaneFixture` | fails: the first project behind the analyzer tests is `Reihitsu.Formatter.Test` |
| `TestScriptLaneTests.DefaultRunEndsEveryBuildBeforeTheFirstTest` | Issue, item 1 ("over one Release build"); builds one at a time | `TestLaneFixture` | fails: a build starts after a test run |
| `TestScriptLaneTests.DefaultRunKeepsTheOutputOfEveryProjectTogether` (log off, on) | D3, on both streams | `TestLaneFixture` | fails: the other lane does not end while the analyzer tests are held |
| `TestScriptLaneTests.DefaultRunReportsTheFailuresInTheOrderOfTheSelection` (analyzer fails or passes; log off, on) | D2 | `TestLaneFixture` | fails: the same |
| `TestScriptLaneTests.DefaultRunLogsEveryProjectWithItsOwnCountsAndTime` | README, *The timing log* | `TestLaneFixture` | fails: the same |
| `TestScriptLaneTests.DefaultRunReportsAProjectThatDoesNotCompileAndRunsTheOthers` (analyzer, tooling; log off, on) | D4; its tests must not run from a former build | `TestLaneFixture` | passes |
| `TestScriptLaneTests.CostSelectionRunsOneProjectAfterTheOther` | D1, the serial side (FC-003) | `TestLaneFixture` | passes |
| `TestScriptLaneTests.DefaultRunLeavesNoTemporaryFile` (pass, fail) | README, *Test artifacts directory* | `TestLaneFixture` | passes |
| `ScriptConcurrentBuildTests.DefaultTestRunBuildsOneAfterAnotherWithoutFlock` | README, *Scripts that run at the same time* (macOS) | `StandInDotnetFixture` | passes |
| `ScriptConcurrentBuildTests.DefaultTestRunsStartedAtOnceSucceed` | README, *Scripts that run at the same time* | `StandInDotnetFixture` | passes |

Result on this head: 13 rows fail, 97 pass. To check that the tests can be met together and are stable, I ran them twice against a disposable two-lane script in a separate worktree, since deleted: 110 of 110 passed both times. No expected value comes from it.

### Existing tests changed

Each asserted that the default run starts, or logs, its projects in one serial order. They now assert the same set in any order.

| Test | Change |
|---|---|
| `TestScriptFailureReportTests`: `DefaultRunContinuesAfterAFailingProjectAndReportsIt`, `DefaultRunReportsEveryFailingProjectAndExitsWithTheFirstFailure`, `DefaultRunWithEveryProjectPassingReportsNoFailure` | project runs in any order |
| `TestScriptFailureReportTests.DefaultRunWithAFailingProjectLogsEveryProject`, `TestScriptTimingLogTests.DefaultRunAppendsOneLinePerTestProject` | log lines in any order |
| `TestScriptCostSelectionTests.DefaultRunLeavesTheCostCategoryOutOfEveryProject` | invocations in any order; its helper `RunAsync` also leaves out recorded `dotnet build` calls, so a build of the solution is not refused |
| `TimingLogFixture` | the stand-in records its arguments in one write, so two lanes cannot mix two records |

### Existing tests left as they are

- `TestScriptProjectSelectionTests.ShellAllIncludesEverySolutionTestProjectExceptSelfHosting` still pins the order of the `all)` branch, which D2 makes the order of the report and the exit code. Only the comment of its list changed. It reads every project path in that branch, so a path that stands there twice fails it.
- `CostTestCategoryTests`: reads the `cost)` and `all)` branches; not affected.
- The tests of single-project selections (`TestScriptTimingLogTests`, `TestScriptCostSelectionTests`, `ScriptConcurrentBuildTests`) pin the serial path and pass unchanged.

## Not covered, and why

- **The order of the timing lines and of the output sections.** No decision fixes it. `scripts/README.md` says "in run order", which has no single meaning with two lanes; the text needs to change with the script.
- **Whether `start` and `seconds` of a default-run line include the project's build.** See question 1.
- **Where the output of a failing build stands.** The test asserts that the error is printed, not that it follows the `==>` line, because nothing decides whether the output of a build in front of both lanes belongs to one project.
- **Interrupting the default run.** See question 2.
- **Duration, peak memory, and time-sensitive tests under two lanes:** measured by the implementer (D5).
- **Items 2 and 3 of the issue** (`squad/roles/validator.md`, the self-hosting rows): documents. `rg` finds no test that reads the changed text; `MarkdownLinkTests` checks a changed heading anchor.
- **Failure classes:** FC-003, FC-015, FC-017, FC-031, FC-033, and FC-035 apply and are considered above. The trivia, rewrite, code-fix, formatter, and unsupported-shape classes cannot reach a shell script.

## Questions for the lead

1. `scripts/README.md` says `seconds` includes the build and the wait for another script's build. The tests require every build to end before the first test, so a line cannot be one interval that holds the project's build and its tests and nothing else. The tests only require that a line does not reach into the next project of its lane. Which meaning shall the documentation state for the default run?
2. Bash starts background jobs of a script with `SIGINT` ignored. Today an interrupt from the keyboard reaches the running `dotnet test`. No document states what an interrupted or terminated run does, so no test pins it; is it part of this change that a stopped default run leaves no test host of a lane behind?

## Commands

```bash
scripts/test.sh --project tooling --filter "FullyQualifiedName~TestScript|FullyQualifiedName~ScriptConcurrentBuildTests"
scripts/test.sh --project architecture
```

The architecture tests passed (375 of 375). On this head the failing tests take about 2.5 minutes, because each waits 40 seconds for the second lane; the whole filter took 38 seconds where they pass.

## Follow-up candidates

_None._
