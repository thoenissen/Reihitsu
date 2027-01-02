Role: auditor
Commit: 9036209cfb7e29340c0aa723ea0f62b14cf63935
Verdict: findings

## Scope
Repair round 1: repair delta against `f06fc6808dc89fe80b280a9677e44688f7c17340`, head `9036209cfb7e29340c0aa723ea0f62b14cf63935`, base `c5edaf8375137910138b43329602194fb5b1e1f2` (`git ls-remote origin refs/heads/main`, merged). The checkout is the head, and the delta is what handovers 07 to 10 describe. `scripts/lane-check.sh tooling`: confirmed. The scope did not grow: besides the findings, the delta holds decisions 12 and 15 only. The prompt carried no intended fix, cause, or hoped-for verdict.

| Previous finding | Status | Evidence |
|---|---|---|
| 1 (high): hang after standard output closes, and with `stty tostop` | closed | No lane prints any more and the lock is gone. Every failing member of the table in `06-auditor.md` is now tested and passes; by hand, `test.sh \| head -1` with 30-second analyzer tests ends after 2 s with 141, `SIGPIPE` at its default and ignored |
| 2 (medium): `SIGHUP`, the exit codes, and the kill after an ignored `SIGTERM` untested | closed | 4 `HUP` rows, 130 / 143 / 129 as row data, `StoppedDefaultRunEndsTestsThatIgnoreTermination` |
| 3 (low): loosened assertion in `TestScriptCostSelectionTests.RunAsync` | closed | Former assertion, message, and return are back |

`scripts/test.sh --project tooling --filter "FullyQualifiedName~TestScriptLaneTests|FullyQualifiedName~TestScriptCostSelectionTests"` on this head: 62 passed, 0 failed, 0 skipped.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 4 | medium | `tests/Reihitsu.Tooling.Test/Unit/TestScriptLaneTests.cs`, `AssertEndsWithoutPassingAsync` (line 957) | FC-017 | #2 | PR-introduced | `scripts/README.md`, *A closed output*, states that the run "exits with 141"; the tests assert only "not 0". Changing `stop_lanes 141` in `print_output` to `stop_lanes 1` leaves every test green (by reading: this is the only assertion on that exit code, and no test names 141). The script itself is right: 141 was seen by hand | Assert 141 in the helper, which covers all 18 closed-reader rows |

Why finding 4 is marked as a repeat: finding 2 was the same gap, an exit code of `stop_lanes` that the README states and the tests check only as "not 0". It listed 130, 143, and 129. The code 141 did not exist then; the implementer chose it after the tests were written, because decision 10 asks only for "not 0". With it, all four codes that `stop_lanes` is called with are enumerated, and the other three hold. The cause is not structural, and no input class is there to refuse.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The print loop ends (`jobs -pr` is empty) | both lanes; asked before the records are read | `run_lane` records a project before it goes on or ends | the last record is always read; 25 runs with instant tests printed all 7 projects and exited with 0 | ok |
| `wait "$!" \|\| stop_lanes 141` | the exit status of the one `cat` to standard output | the same for standard error: `\|\| true` | differs on purpose, as the comment and the README state | ok |
| `stop_lanes` targets: the process and the group of each running job | both lanes and a print that still runs | a print has no group of its own, so the process itself must be named | `kill` and `kill -0` pass over a missing target; a blocked print is ended too | ok |
| `stop_lanes` from `print_output` during the builds | no job runs then | `targets` is empty | the kill is skipped, the script exits with 141 | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Printing of the default run | `print_output`, called only by the main shell | ok |
| Ending a run early | `stop_lanes`; README *The two lanes*; the script header and *Failing projects* point there | ok, agree |
| Which SonarCloud step leaves the tooling tests out | `SonarCloud.yml`; README *The tooling tests in CI* and *Hang timeout*; `ToolingTests.yml` | the first three agree with the workflow; see hints for the last |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DefaultRunEndsWhenItsReaderClosesBeforeTheFirstProjectEnds`, `...BetweenTwoProjects`, `...InTheMiddleOfAProject`, `...BeforeABuildFails` | the run ends at its next print, with everything it started, and leaves no file | a process of the fixture after 15 s, or a left entry | `ScriptOutputReader`; held projects are released only after the close, so the result does not depend on timing | ok for the end of the run; exit code: finding 4 |
| `DefaultRunDoesNotPassWhenItsReaderClosesBeforeTheLastProjectEnds` | no pass although every test passed | exit code 0 | the same | ok; finding 4 |
| `DefaultRunEndsOnATerminalThatStopsBackgroundOutput` | `stty tostop` stops nothing | a project that never ends, missing output, an exit code other than 0 | pseudo terminal of `script` | ok |
| `StoppedDefaultRunLeavesNoProcessAndNoTemporaryFile` | each signal ends the run with its own code | another exit code, a left process or file | `HUP` is now reset to its default as well | ok |
| `StoppedDefaultRunEndsTestsThatIgnoreTermination` | what ignores `SIGTERM` is killed | a process after 15 s | the stand-in ignores the signal before its recorded start | ok |
| `TestScriptCostSelectionTests.RunAsync` | the script only tests | any other `dotnet` call | restored | ok |

## Failure classes dismissed
- FC-004 to FC-010, FC-012 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-046, and every class matrix: the delta changes Bash, Markdown, a YAML comment, and tests; no analyzer, code fix, formatter phase, or C# rewrite.
- FC-001, FC-002, FC-003, FC-015, FC-016: traced; see the tables above.
- FC-011: the print loop ends with the lanes, and nothing a lane waits for depends on the print.
- FC-031: the comments of `test.sh`, the README, and the `SonarCloud.yml` comment agree with the code and the workflow.
- FC-033: the tests set `SIGPIPE` to both dispositions themselves. FC-034: the audit's `head -1`, `head -3`, and `tostop` shapes are reproduced. FC-035: the values come from decisions 7, 9, 10, and 11.
- FC-032: no compiled production change. FC-037: no text-only claim.

Run by hand against a stand-in `dotnet`, all holding, with no process or file left: a reader that reads nothing while `TERM`, `HUP`, or `INT` reaches the script alone (143, 129, 130 in 2 s); Ctrl+C on a terminal (130); standard error closed early, with `SIGPIPE` at its default and ignored (0, all 7 projects printed); a build that fails; a lane stopped by `SIGSTOP`, where the script keeps waiting and `TERM` still ends it.

Visible output: no test of a visible surface and no rule page changes.

## Architecture findings
_None._ Finding 4 repeats a class of this run; its cause is a missing assertion, not a structure.

## Hints
- `print_output` prints in the background so that a signal still ends a run whose reader reads nothing. No test pins that; decision 14 accepts it, and it holds by hand.
- The head comment of `.github/workflows/ToolingTests.yml` says that the SonarCloud workflow leaves the tooling tests out, which is untrue for a pull request from a fork. It was so on `main`. Decision 16 has it corrected together with the next correction that is due.

## Follow-up candidates
_None._
