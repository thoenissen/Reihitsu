Role: test implementer
Commit: a20fc98
Verdict: tests written

This handover covers the tests for decisions 6 and 7 of `00-lead.md` only; `01-test-implementer.md` covers the rest. Its questions 1 and 2 are answered by these decisions, and the order of the timing lines, which it lists as not covered, is now covered.

## Tests

No test carries a requirement tag: no spec covers the repository scripts. "D6" and "D7" are rows of *Decisions taken*.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `TestScriptLaneTests.DefaultRunLogsTheTimeOfTheTestsWithoutTheBuilds` | D6: no line starts before the last build ended, and each covers the tests of its project | `TestLaneFixture` | fails: the first line starts 8 seconds before the last build ends |
| `TestScriptLaneTests.DefaultRunLogsTheProjectsInTheOrderTheyFinish` | D6: order of the lines; each covers the tests of its project | `TestLaneFixture` | fails: no other project ends while the analyzer tests are held |
| `TestScriptLaneTests.StoppedDefaultRunLeavesNoProcessAndNoTemporaryFile` (`SIGINT` to the process group, as from the keyboard; `SIGINT` to the script alone; `SIGTERM` to the script alone; each with the log off and on) | D7 | `TestLaneFixture` | fails: the tooling tests do not start while the analyzer tests are held |

The stop test signals the script while both lanes run tests. It asserts that within 15 seconds the script and every process it started have ended, that no further project started, that the exit code is not 0, and that the temporary directory is empty. The exit code is my reading of D7 (a stopped run does not pass); no particular value is asserted.

On this head, the six stop rows fail before they send the signal, because there is no second lane yet. To see the later assertions work, I ran the tests in a separate worktree, since deleted, against disposable two-lane scripts. No expected value comes from them.

| Disposable script | Result |
|---|---|
| Two lanes that meet D1 to D7, run with `SIGINT` ignored by the caller | 118 of 118 rows of the filter below passed; the 9 rows of the first command below passed once more in a second run |
| No signal handling | all 6 stop rows fail: processes still run |
| Ends the shell of each lane only, not what it started | all 6 stop rows fail: processes still run |
| Keeps its temporary files | all 6 stop rows fail: the temporary directory is not empty |
| Logs the start of the whole run as the start of each line | `DefaultRunLogsTheTimeOfTheTestsWithoutTheBuilds` fails |

After each of the runs of the first command, no process of a fixture and no fixture directory was left.

### Changes to `TestLaneFixture`

- `HoldTestsOf` takes several projects, and a held project waits in a child process of the stand-in, as a test host is a child of `dotnet test`. New are `SetBuildDuration`, `WaitUntilTestsStartedAsync`, and the methods that start, signal, and await the script.
- The stop test starts the script through `setsid env --default-signal=INT,TERM`. The tooling tests can themselves run in a background lane that ignores `SIGINT`; a script started from there would inherit that, and Bash cannot trap a signal ignored at its start.
- `Dispose` ends every process that still has the fixture's state directory in its environment, for every test of the class, also after a failure. Only processes the fixture started have it.

### Existing tests changed

None. No existing test contradicts D6: `DefaultRunLogsEveryProjectWithItsOwnCountsAndTime` and the tests that read the default run's lines accept any order and no build time.

## Not covered, and why

- **A named selection's `seconds` including the build:** D6 leaves it unchanged, and no test pins it: `TestScriptTimingLogTests.DurationCoversTheTestRun` checks a lower bound that the test run alone can meet.
- **The timing line of a project that does not compile:** `DefaultRunReportsAProjectThatDoesNotCompileAndRunsTheOthers` pins that it exists and its result. D6 defines no `start`, `seconds`, or position for it, as it has no test run.
- **A signal during the builds:** D7 speaks of the lanes; the builds run one at a time in front of them.
- **Timing lines of the projects a signal stops:** not decided, not asserted.
- **Systems other than Linux:** the stop test is inconclusive there, because it needs `setsid` and `/proc`. All CI jobs run on Ubuntu.

## Commands

```bash
scripts/test.sh --project tooling --filter "Name~DefaultRunLogs|Name~StoppedDefaultRun"
scripts/test.sh --project tooling --filter "FullyQualifiedName~TestScript|FullyQualifiedName~ScriptConcurrentBuildTests"
scripts/test.sh --project architecture
```

The architecture tests passed (375 of 375). On this head the first command fails with 9 of 9 rows, `DefaultRunLogsEveryProjectWithItsOwnCountsAndTime` of the earlier handover among them.

## Follow-up candidates

_None._
