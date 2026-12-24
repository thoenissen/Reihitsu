Role: auditor
Commit: cf1464f94aca85d8b683c17ea5ce016276bc9efc
Verdict: findings

## Scope
Full audit. Head `cf1464f94aca85d8b683c17ea5ce016276bc9efc`; base `62a95635dcf1ae81aca8a5450d5dc95b3584db26`, equal to `git ls-remote origin refs/heads/main` and merged into the head. The diff is what the handovers describe. `scripts/lane-check.sh tooling`: confirmed.

The prompt carried no intended fix or hoped-for verdict.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `scripts/lib/timing.sh`, `reihitsu_timing_run_test`, the `^` of the summary pattern; `tests/Reihitsu.Tooling.Test/Unit/TestScriptTimingLogTests.cs` | FC-003, FC-017 | – | PR-introduced | No test pins the new first-column condition. With only the `^` removed, all 35 `TimingLog` tests still pass, because every sample with an indented summary-shaped line also holds a `Total tests:` line, which discards the counts anyway. The condition decides a real output: a run at `normal` verbosity whose `dotnet test` is killed after a data row. Its output ends with `  Passed A ("Failed!  - Failed:     2, Passed:    15, Skipped:     3, ...` and has neither a summary nor `Total tests:`. The audited script logs `-`/`-`/`-` for it, and without the `^` it logs `15`/`2`/`3`, the issue's defect | Add a test whose output holds an indented summary-shaped line (display name; captured output is the sibling) and ends without a summary and without `Total tests:`, with a failing exit code, and that expects `-` for all three counts. No script change is needed |

Members of the class, "a condition of the change that no test falsifies": the `^` fails; the `Total tests:` branch holds (removing it turns `SummaryInAFailureMessageIsNotRecorded` and `SummaryInTestHostOutputIsNotRecorded` red); "the last summary counts" holds (`OwnSummaryBehindASummaryInAFailureMessageIsRecorded`).

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A line is the run's summary | One output line, from its first column through the skipped count | None: `test.sh` is the only caller and `build.sh` logs `-` | N/A | Correct for every real run below; its boundary is untested (#1) |
| A line discards the counts seen so far | One output line that starts with `Total tests:` | The summary pattern; the branches exclude each other | Yes. The real line starts in the first column at the console logger's `normal`, and at `dotnet test --verbosity normal`, `detailed`, and `diagnostic`; an aborted run that reported a result prints `Total tests: Unknown` | OK |

Real runs, made with a scratch MSTest project outside the repository on the same package versions, through `reihitsu_timing_run_test`. "Raw" is a summary-shaped line the test writes to the raw standard output, in the first column. In every run a data row carries the summary in its display name, except the runs with no result reported.

| Scenario | Default verbosity, passed/failed/skipped | Console logger `normal` |
|---|---|---|
| All pass; with a raw line; with a raw text without a line feed; with a raw `Total tests: 5`; with a raw line written at process exit | 3/0/0 (own counts) | `-` |
| Summary in a failure message | 2/1/0 (own counts) | `-` |
| Host crash after results were reported, raw line | 2/0/0 (counts of the run's own partial summary) | `-` (`Total tests: Unknown`) |
| Host hang ended by the blame collector, raw line | 2/0/0 (the same) | `-` (`Total tests: Unknown`) |
| Host crash or `Environment.Exit` before any result was reported, raw line | `-` | 15/2/3: the limit that decision 1 accepts and `scripts/README.md` states |
| `vstest.console` killed after a data row | not run | `-` |

A raw line and a summary in a failure message together, at `--verbosity normal`, `detailed`, and `diagnostic`: `-`.

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Reading the counts of a test run from its output | `scripts/lib/timing.sh`, `reihitsu_timing_run_test`; no other script reads the summary | One owner |
| The meaning of `passed`, `failed`, `skipped` | `scripts/README.md`, "The timing log"; the function's comment describes the mechanism | Agree with each other and with the runs above |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SummaryInADisplayNameIsNotRecordedForAPassingRun` | A display name's numbers are not logged | 15/2/3 | `AssertOwnOrUnknownCountsAsync` | Covers the reported shape; passes with either condition alone (#1) |
| `SummaryInCapturedTestOutputIsNotRecorded` | Captured output's numbers are not logged | 15/2/3 | same | As above (#1) |
| `SummaryInAFailureMessageIsNotRecorded` | A failure message's numbers are not logged | 15/2/3 | same | Adequate; pins the `Total tests:` branch |
| `SummaryInTestHostOutputIsNotRecorded` | Raw host output's numbers are not logged | 15/2/3 | same | Adequate; pins the `Total tests:` branch |
| `OwnSummaryBehindASummaryInAFailureMessageIsRecorded` | The run's own summary wins | Anything but 6/4/1 | `RunAndReadCountsAsync`, exact | Adequate |

The helper accepts the run's own counts or `-` for all three, as the issue's "Done when" does, and a mix fails. It also asserts the exit code, the output passed through, and exactly one log line.

## Failure classes dismissed
- FC-001, FC-002, FC-015: checked in the two tables above; no mismatch.
- FC-016: the sibling shapes (display name, captured output, failure message, raw host output, a raw `Total tests:` line, an aborted run) were run; none fails outside the accepted limit.
- FC-031: the function's comment and the README describe the new code; the limit they state was reproduced.
- FC-032: no compiled production code changes.
- FC-033, FC-034: the sample outputs have the shape of the real ones above, the reported display name included.
- FC-035: the expected counts come from the sample totals, not from the implementation.
- FC-037: no text-only claim is made.
- FC-044: the script reads what the run printed and models nothing.
- FC-046: the change adds no analyzer path, and constant work per line.
- FC-004 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-043, FC-045, and every class matrix: the diff changes no analyzer, code fix, formatter, or CLI code.

Checks 7 to 11: no further finding. The diff stays in scope, has no `TODO` or tracker number, and touches no visible surface.

## Architecture findings
_None._

## Hints
- With `DOTNET_SYSTEM_CONSOLE_ALLOW_ANSI_COLOR_REDIRECTION=1`, the run's own summary line starts with color escapes, so the first-column condition misses it and the log says `-`, while the same output gives 3/0/0 without the `^`. No script or workflow of the repository sets the variable, and `-` is not a wrong count.

## Follow-up candidates
_None._
