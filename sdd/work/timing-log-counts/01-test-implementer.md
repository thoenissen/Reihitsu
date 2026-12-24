Role: test implementer
Commit: ba1ba2b
Verdict: reproduced

## Tests

All in `tests/Reihitsu.Tooling.Test/Unit/TestScriptTimingLogTests.cs`; no requirement tags (a tool).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SummaryInADisplayNameIsNotRecordedForAPassingRun` | issue "Done when"; the reported shape (FC-034) | `TimingLogFixture` | red |
| `SummaryInCapturedTestOutputIsNotRecorded` | issue "Done when"; sibling shape (FC-016) | `TimingLogFixture` | red |
| `SummaryInAFailureMessageIsNotRecorded` | issue "Done when"; sibling shape (FC-016) | `TimingLogFixture` | red |
| `SummaryInTestHostOutputIsNotRecorded` | issue "Done when"; sibling shape (FC-016) | `TimingLogFixture` | red |
| `OwnSummaryBehindASummaryInAFailureMessageIsRecorded` | other side of the condition (FC-003) | `TimingLogFixture` | green |

The four red tests pass `--logger "console;verbosity=normal"` and accept the run's own three counts or `-` for all three; a mix fails.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Real run, `--project tooling --filter "FullyQualifiedName~Timing"`, console logger `normal` or `detailed`, or `--verbosity normal` | LF | `scripts/test.sh` | reproduced | 30 of 30 passed; logged 15/2/3, expected 30/0/0 or `-` |
| Same run, console logger `minimal` or `quiet`, or none | LF | `scripts/test.sh` | correct | logged 30/0/0 |
| The four red tests | LF | stand-in `dotnet` | red | logged 15/2/3, expected own counts or `-` |

The shapes of the sample outputs were observed with a scratch MSTest project on the same package versions:

- At `normal`, a data row is indented by two spaces and captured standard output by one space. The later lines of a failure message, and text written to the raw standard output stream, have no indentation.
- At `normal`, the run ends with `Total tests:`, `Passed:`, `Failed:`, `Skipped:`, and `Total time:` lines. A count of zero has no line. With `--verbosity normal`, `Build succeeded.` and more follow.
- At `minimal`, a failure message is also printed without indentation, in front of the run's own summary. Lines of the test platform can follow that summary.

## Not covered, and why

- A test host that crashes at `normal` verbosity after it wrote a summary-shaped line without indentation. Observed with `Environment.FailFast`: standard output then holds that line, no totals, and no summary of its own. The existing `UnterminatedLastSummaryLineIsRecordedAndPassedThrough` requires the same shape (a summary directly behind `Test run for ...`) to be counted, so the summary text alone does not separate the two. For the lead to decide or accept; the counts logged for such a run can still be wrong.
- `Passed!`, `Failed!`, and `Skipped!` summaries of the run itself, an unterminated last line, and a run without any summary: pinned by the existing tests of the class, none of which needed a change.
- `build.sh`: always logs `-`, pinned by `BuildScriptTimingLogTests`.
- CRLF: the scripts run on Linux and macOS, and the observed summary and totals lines end in LF.
- The formatter, code-fix, trivia, and analyzer classes: the change reaches no such code.

## Commands

```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~TimingLog"
scripts/test.sh --project architecture
```

Results: 31 passed and 4 failed (the red tests above); architecture 368 passed.

## Follow-up candidates

_None._
