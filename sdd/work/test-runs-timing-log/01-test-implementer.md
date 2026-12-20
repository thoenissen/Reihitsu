Role: test implementer
Commit: 3ec985b
Verdict: tests written

Scope: the only script change either issue asks for that has tests is #2341 item 3 (`scripts/test.sh` runs every selected project and fails at the end). #2341 items 1, 2, 4 and #2345 are covered below under *Not covered*. The prompt carried no intended fix or verdict to ignore.

## Tests

New class `tests/Reihitsu.Tooling.Test/Unit/TestScriptFailureReportTests.cs`. No requirement tags: tooling, no spec.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `DefaultRunContinuesAfterAFailingProjectAndReportsIt` (first / middle / last project fails, log off and on; 6 rows) | #2341 item 3; FC-003 (timing log on/off are two branches of the loop) | `TimingLogFixture` | fails: run stops at the failing project (first, middle); last-project rows fail on the missing stderr report |
| `DefaultRunReportsEveryFailingProjectAndExitsWithTheFirstFailure` (codes 3/5 and 5/3, log off and on; 4 rows) | #2341 item 3 | `TimingLogFixture` | fails: run stops at the first failing project |
| `DefaultRunWithAFailingProjectLogsEveryProject` | #2341 item 3 and the timing log | `TimingLogFixture`, `TimingLogLine` | fails: log holds only the lines up to the failing project |
| `DefaultRunWithEveryProjectPassingReportsNoFailure` (log off and on) | #2341 item 3, the passing side | `TimingLogFixture` | passes (stable behavior) |
| `FailingSingleProjectRunKeepsItsExitCodeAndReportsTheProject` (codes 1/3, log off and on) | #2341 item 3, single-project boundary | `TimingLogFixture` | exit code assertion passes; fails on the missing stderr report |

Helper change (test code): `TimingLogFixture`'s stand-in `dotnet` now records the test project of every run (`RecordTestProjectRuns` / `ReadTestProjectRuns`, through `FAKE_DOTNET_CALLS`) and fails chosen projects with chosen exit codes (`FailProjects`, through `FAKE_DOTNET_FAILING_PROJECTS`); a failing project prints `Failed!  - Failed: 1, Passed: 4, ...`. Every existing test in `TestScriptTimingLogTests` and `BuildScriptTimingLogTests` still passes unchanged.

### Choices the issue left open, as the tests pin them

1. **Exit code:** the exit code of the **first** failing project in run order (a single failing project keeps its own code, as today). The issue only says "non-zero".
2. **The end report goes to standard error** and names each failing project by its file name without `.csproj` (for example `Reihitsu.Formatter.Test`, the same form as the log's `project` field). Standard error names **no passing project** — so a report listing passing projects as well would fail these tests — and on an all-passing run standard error names no project at all. The order of the report relative to the stdout progress lines is not testable across two streams and is not asserted.
3. The single-project run (`--project tooling`) also prints the report.

## Not covered, and why

- #2341 items 1 and 2 (focused runs for implementer/test implementer, `--project architecture` for text-only diffs): role and lane Markdown only; no script behavior.
- #2341 item 4, timing log "distinguishes focused from full runs per role": already holds on this head — every line carries `scope` (`full`/`focused`) and `role`, pinned by `TestScriptTimingLogTests.FilteredRunIsRecordedAsFocused`, `WholeProjectRunAppendsOneLineWithTheSummaryCounts`, and `RunInsideASquadRunRecordsTheRole`. The run-note record of repair rounds is Markdown.
- #2345: I take the option "the lead's spawn prompts carry `SQUAD_ROLE` and `REIHITSU_TIMING_LOG`" (`squad/lead.md`, Markdown, no test), not "the scripts derive them from the run": a script cannot know the calling role, and a log path derived from `sdd/work/*/` is ambiguous when more than one work folder exists. If the lead decides the scripts derive them, that is a script change and needs tests in a further pass.
- `build.sh`: one invocation, no loop; item 3 does not reach it. Its tests are untouched.
- Argument errors (`exit 2` before any project runs): unchanged by the issue, already pinned by the existing argument handling; not retested.
- Failure-class catalog: FC-003 applies (timing-log branch on/off, single vs several projects, failing project at first/middle/last position, one vs two failures). The formatter, analyzer, code-fix, trivia, and semantics classes cannot reach a Bash script.

## Commands

```shell
SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/test-runs-timing-log/timing.log scripts/test.sh --project tooling --filter "FullyQualifiedName~TestScriptFailureReportTests|FullyQualifiedName~TestScriptTimingLogTests|FullyQualifiedName~BuildScriptTimingLogTests"
SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/test-runs-timing-log/timing.log scripts/test.sh --project architecture
```

On 3ec985b: 15 new test rows fail as listed, 32 pass (the new all-pass rows and every existing timing-log test); architecture 302/302 pass.

Note for the implementer: `scripts/README.md`, *The timing log*, says "a run that stops at a failing project still writes that project's line", and the header comment in `test.sh` says the line "is written before a failing run ends the script"; both become stale with item 3.

## Follow-up candidates

_None._
