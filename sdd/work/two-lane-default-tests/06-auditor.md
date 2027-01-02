Role: auditor
Commit: f06fc6808dc89fe80b280a9677e44688f7c17340
Verdict: findings

## Scope
Full audit of `c5edaf8375137910138b43329602194fb5b1e1f2...f06fc6808dc89fe80b280a9677e44688f7c17340`. `git ls-remote origin refs/heads/main` is c5edaf8 and merged; the checkout is the head; the diff is what handovers 01 to 05 describe. `scripts/lane-check.sh tooling`: confirmed. The prompt carried no intended fix, cause, or hoped-for verdict.

Every requirement of the issue is addressed: two lanes over one build (item 1), the 60-minute limit and "never split it by hand" (item 2), the rows of every analyzer with a measured duration (item 3), memory and time-sensitive tests under two lanes. Finding 1 breaks the run under one way of reading its output.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `scripts/test.sh`, `run_lane` (lines 336-342), `print_output` (346-355) | FC-011, FC-031 | – | PR-introduced | The default run never ends when the reader of its standard output closes the stream early. Counterexample: `scripts/test.sh \| head -1` (the same for `\| less` left with `q`, or `\| grep -m1`). Details below | Keep a failed or stopped print from ending or stopping a lane while it holds `printing`, or let the main shell print; then correct the comment or the behavior it states |
| 2 | medium | `tests/Reihitsu.Tooling.Test/Unit/TestScriptLaneTests.cs`, `StoppedDefaultRunLeavesNoProcessAndNoTemporaryFile` | FC-017 | – | PR-introduced (decision 9) | `SIGHUP` handling has no test: deleting `trap 'stop_lanes 129' HUP` leaves every test green. The test also asserts only "not 0", so the exit codes 130, 143, and 129 that `scripts/README.md` states, and the kill of a process that ignores `SIGTERM`, are pinned by nothing | A `HUP` row (`--default-signal` of the fixture then needs `HUP` too), the exit code as row data, and a held process that ignores `SIGTERM` |
| 3 | low | `tests/Reihitsu.Tooling.Test/Unit/TestScriptCostSelectionTests.cs`, `RunAsync` (line 292) | FC-017 | – | PR-introduced | The helper now accepts `dotnet build` records for every selection. `test.sh` builds `.csproj` files only, and the stand-in never records those, so the allowance matches only a build of something else, such as the solution, which the assertion refused before and no longer refuses | Restore the former assertion and message; drop the filter of the `build` records |

### Finding 1 in detail
Run against a stand-in `dotnet` whose whole default run takes 6 seconds, in a copy of `scripts/`, Bash 5.2, Linux.

| Member | Result |
|---|---|
| reader closes standard output after the first line (`head -1`), timing log off and on | hangs: the run stood until it was ended (22 and 20 s) |
| reader closes in the middle of a later project (`head -3`) | hangs |
| controlling terminal with `stty tostop` | hangs: the lane is in state `T` (stopped by `SIGTTOU`), the other lane waits |
| reader closes standard error | holds: only `cat` writes there, in a process of its own |
| reader closes before the lanes start, or during the builds | holds by tracing: the main shell writes, ends, and no lane exists |
| plain terminal, run in the foreground or as a background job; Ctrl+C on a terminal | holds: ends, `0` and `130` |
| `test.sh` of `origin/main` with `head -1` | ends with 141 |

Mechanism: `echo "==> ..."` in `print_output` is a builtin, so `SIGPIPE` ends the lane's shell, not a child, and `|| true` does not apply. The directory `printing` stays, and the other lane loops in `until mkdir` forever, with the script in `wait`. The comment "A reader that closed the stream does not end the run" is false for the lane that prints first. The hung run keeps its temporary files; `SIGTERM` still ends it.

A regression test has to start the script with `SIGPIPE` at its default disposition: with it ignored, `echo` fails, `|| true` applies, and the hang does not show (FC-033).

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| `two_lanes` in `test.sh` | the `all)` branch only | `cost)` and the named selections | `cost` stays serial, pinned by `CostSelectionRunsOneProjectAfterTheOther` | ok |
| lane membership by project name | every project of `all)` that compiled | `TestScriptProjectSelectionTests` pins the list | a new project falls into the second lane | ok |
| the `printing` lock | from `mkdir` to `rmdir` in one lane | the waiting loop of the other lane | the release is skipped when the lane ends in between | finding 1 |
| `stop_lanes`: `jobs -pr` and `kill -0` | the process groups of the running lanes | the processes the lanes started | agrees, except a process with a session of its own, which the README names | ok |
| analyzer-rows trigger (`validator.md`) | C#, project, solution, `.props`, `.targets`, `.editorconfig`, `reihitsu.json` | the build-free case of the same file | no path fires the trigger in the build-free case | ok, see hints |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| projects of the default run | `all)` branch; architecture tests pin it; the lane `case` names only two fixed places | ok |
| which rows are the analyzer rows | `scripts/README.md`, *The analyzer rows*; `validator.md` and `.claude/agents/validator.md` link or name them | ok |
| trigger of the analyzer rows | `validator.md`; repeated in short in `scripts/README.md` and `.claude/agents/validator.md` | ok, agree |
| "build file" | `squad/lanes.md` (cleaner skip), `validator.md` (adds `reihitsu.json`) | two decisions; see hints |
| order of the failure report and exit code | `all)` branch; README *Failing projects*; script header | ok, agree |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DefaultRunRunsEveryOtherProjectWhileTheAnalyzerTestsRun` | the second lane ends while the first is held | a project that waits for the analyzer tests | `TestLaneFixture` | ok |
| `SecondLaneRunsOneProjectAfterAnotherAndTheToolingTestsFirst` | serial second lane, tooling first | overlapping or reordered events | `TestLaneFixture` | ok |
| `DefaultRunEndsEveryBuildBeforeTheFirstTest` | builds first, one at a time | a build event behind a test event | `TestLaneFixture` | ok |
| `CostSelectionRunsOneProjectAfterTheOther` | serial `cost` | overlapping events | `TestLaneFixture` | ok |
| `DefaultRunKeepsTheOutputOfEveryProjectTogether` | no mixed output | a foreign line in a section | reads both streams to the end | ok; an early-closed stream is uncovered (finding 1) |
| `DefaultRunReportsTheFailuresInTheOrderOfTheSelection` | order and exit code of the selection | finishing order decides | analyzer held to the end | ok |
| `DefaultRunReportsAProjectThatDoesNotCompileAndRunsTheOthers` | only the broken project fails, no stale tests | a test event of it | stand-in tests a former build | ok |
| `DefaultRunLogsEveryProjectWithItsOwnCountsAndTime`, `DefaultRunLogsTheTimeOfTheTestsWithoutTheBuilds`, `DefaultRunLogsTheProjectsInTheOrderTheyFinish` | content, interval, order of the lines | a build inside a line, a line past its project | `TimingLogLine`, event times | ok |
| `DefaultRunLeavesNoTemporaryFile` | empty temporary directory | a left entry | private `TMPDIR` | ok |
| `StoppedDefaultRunLeavesNoProcessAndNoTemporaryFile` | a stopped run ends all it started | a process with the fixture's environment | `/proc` scan | finding 2 |
| `DefaultTestRunBuildsOneAfterAnotherWithoutFlock`, `DefaultTestRunsStartedAtOnceSucceed` | builds take turns | the stand-in fails on overlap | `StandInDotnetFixture` | ok |
| changed order assertions in `TestScriptFailureReportTests`, `TestScriptTimingLogTests`, `TestScriptCostSelectionTests` | every project once | a missing or doubled project | `SequenceOrder.InAnyOrder` | ok; the order moved to `TestScriptLaneTests` |
| `TestScriptCostSelectionTests.RunAsync` | the script only tests | another `dotnet` call | stand-in records | finding 3 |

## Failure classes dismissed
- FC-004 to FC-010, FC-012 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-046, and every class matrix: the diff changes Bash, Markdown, and tests; no analyzer, code fix, formatter phase, or C# rewrite.
- FC-001, FC-002, FC-003, FC-015, FC-016: traced; see the tables above.
- FC-031: every other changed comment and README statement agrees with the script; the README's measured numbers equal those of `03-implementer.md`.
- FC-032: no compiled production change. FC-034: no reported shape to reproduce. FC-035: no value comes from a patched copy, as the test handovers state. FC-037: no text-only claim.

Checked and holding: no tooling test that builds in the real checkout writes the output directory of the analyzer tests; the documented command of the analyzer rows passes 445 tests in 103 s on this head; `TERM`, `INT`, and `HUP` end the script with 143, 130, and 129 in about 1.5 s; a stand-in that ignores `SIGTERM` is killed after the 5-second limit, with no process or file left (run by hand; see finding 2).

Visible output: no test of a visible surface and no rule page changes.

## Architecture findings
_None._

## Hints
- A lane whose shell is killed leaves its remaining projects reported as failed without a heading or output, although they never ran (`test.sh`, line 315). The comment states it, the README does not.
- `BuildConfigurationTests.NoBuildCommandNamesAListedSwitchOfTheUnusedUsingDirectiveCheck` also reads `scripts/**/*.sh` and `.github/workflows/`, so a diff of only such files can fail an analyzer row the trigger does not start. CI still runs it, and the issue limits the trigger to C# and build files.
- `squad/lanes.md` lists the files the build reads without `reihitsu.json`, which the build passes to the analyzers; `validator.md` names it.
- Ctrl+Z suspends the script but not the lanes, which are process groups of their own (by tracing, not run).

## Follow-up candidates
_None_ beyond the one `00-lead.md` records.
