Role: test implementer
Commit: 06940fb
Verdict: tests written

Repair round 1: findings 1, 2, and 3 of `06-auditor.md`. The script is unchanged since f06fc68. "D" numbers are rows of *Decisions taken* in `00-lead.md`. No test carries a requirement tag: no spec covers the repository scripts.

Ignored as the role demands: the "Suggested change" column of the audit for finding 1. The expected values come from D7, D9, D10, and D11.

## Tests

All in `TestScriptLaneTests`, on `TestLaneFixture`. "default / ignored" is the disposition of `SIGPIPE` the script inherits. Every test of finding 1 that fails does so at an assertion about the script, not at a set-up step.

| Test | Finding / failure class | Rows | Expected now |
|---|---|---|---|
| `DefaultRunEndsWhenItsReaderClosesBeforeTheFirstProjectEnds` (the audit's `head -1`; nothing stays held) | 1, D10 / FC-011 | default / ignored, log off / on | fails: default hangs (15 s limit); ignored exits with 0 |
| `DefaultRunEndsWhenItsReaderClosesBetweenTwoProjects` (the analyzer tests stay held) | 1, D10 | same 4 | fails: processes still run after 15 s |
| `DefaultRunEndsWhenItsReaderClosesInTheMiddleOfAProject` (the audit's `head -3`, with more output than a pipe holds; every other project stays held) | 1, D10 | same 4 | fails: processes still run after 15 s |
| `DefaultRunDoesNotPassWhenItsReaderClosesBeforeTheLastProjectEnds` (no other lane is left to wait) | 1, D10 | same 4 | fails: exits with 0 |
| `DefaultRunEndsWhenItsReaderClosesBeforeABuildFails` | 1, D10 | default / ignored, log off | ignored fails: processes still run after 15 s; default passes |
| `DefaultRunEndsOnATerminalThatStopsBackgroundOutput` (`stty tostop`, in a pseudo terminal of `script`) | 1 | log off / on | fails after 40 s: no project behind the tooling tests starts |
| `StoppedDefaultRunLeavesNoProcessAndNoTemporaryFile`, 4 new `HUP` rows (group and script alone, log off / on), and the exit code as row data: 130, 143, 129 | 2, D9, D11 / FC-017 | 10 | passes |
| `StoppedDefaultRunEndsTestsThatIgnoreTermination` | 2, D7, D11 / FC-017 | 1, log on | passes, in about 5 s |
| `TestScriptCostSelectionTests.RunAsync` (helper) | 3 / FC-017 | – | passes |

The three closed-reader cases that are not in the audit's table (ignored `SIGPIPE`, close before the last project, a build that fails) are members D10 states: the run ends at its next print, and its exit code is not 0.

Every closed-reader test asserts that within 15 seconds the script and all it started have ended, that the exit code is not 0, and that the temporary directory is empty. No particular exit code is asserted, because D10 names none. The test closes the pipe itself after a counted number of lines and releases the held projects only then, so no result depends on timing. The terminal test asserts exit code 0, the output of every project on both streams, and an empty temporary directory.

Finding 3: the former assertion and message of `RunAsync` are back, and the filter of the `build` records is gone. Against `main`, the file differs only in the order assertion and the comment on the project list.

### Head, and disposable scripts

On this head, the filter of the first command below gives 43 passed and 19 failed of 62: the 18 rows of the four log-crossed tests and the terminal test, and the ignored row of the build test. After the failures, no process and no directory of a fixture of these tests was left.

The sensitivity runs were made in a worktree, since deleted, against disposable scripts. No expected value comes from them.

| Disposable script | Result |
|---|---|
| Meets D10 and runs on with `tostop` | 53 of 53 rows of `TestScriptLaneTests` pass in 32 s |
| The same without the `HUP` trap | the 4 `HUP` rows fail |
| The same without `kill -KILL` | `StoppedDefaultRunEndsTestsThatIgnoreTermination` fails |
| The same with exit code 1 for `INT` and `TERM` | the 6 `INT` and `TERM` rows and `StoppedDefaultRunEndsTestsThatIgnoreTermination` fail |

### Helpers changed

- New `ScriptOutputReader`: starts a script, reads a counted number of lines with a 40-second limit each, and closes the pipe. `TestLaneFixture` owns it and disposes it after it has ended the processes.
- `TestLaneFixture`: releases single projects, holds a build, long output, tests that ignore `SIGTERM`, a start with a chosen `SIGPIPE` disposition, and a start on a terminal. Its wait message no longer speaks of a held project.
- `RepositoryScriptRunner.CreateStartInfo` is split out of `RunProcessAsync`, unchanged.

## Not covered, and why

- **The reader closes standard error:** the audit found it holding, and D10 speaks of standard output.
- **The reader closes before the lanes start, every build passing:** the next print is then the first project's, which `DefaultRunEndsWhenItsReaderClosesBeforeTheFirstProjectEnds` covers.
- **The reader closes before the script's very first line:** the main shell writes it before any lane exists; the audit found it holding.
- **`less` left with `q`, `grep -m1`:** for the script, the same closed pipe as `head`.
- **Ctrl+C and Ctrl+Z on a terminal, a plain terminal, a run started as a background job of one:** the audit found all but Ctrl+Z holding; Ctrl+Z is one of its hints, which D13 leaves alone. The `INT` rows to the process group cover the signal of Ctrl+C.
- **The failing build with the log on:** the run must end at the print, which stands before the log line.
- **A named, serial selection whose reader closes:** unchanged by this run.
- **Systems other than Linux:** the new process tests are inconclusive there, as is the existing stop test. They also need `setsid` or `script`; both are in util-linux.

No failing member of finding 1 that the audit enumerates is left out.

## Commands

```bash
scripts/test.sh --project tooling --filter "FullyQualifiedName~TestScriptLaneTests|FullyQualifiedName~TestScriptCostSelectionTests"
scripts/test.sh --project tooling --filter "Name~ReaderCloses|Name~TerminalThatStops|Name~StoppedDefaultRun"
scripts/test.sh --project architecture
```

The architecture tests passed (375 of 375).

## Follow-up candidates

_None._ Eight fixture directories with a `Deep.cs` lie in `tests/Reihitsu.Tooling.Test/bin/Release/net11.0/ReihitsuToolingTest`. They date from 15:20 to 15:26 UTC, before the first test run of this handover, and no lane fixture writes that file. They are ignored build output; I left them and did not look for their cause.
