Role: test implementer
Commit: 0c00744
Verdict: tests written

No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## Contract the tests pin

The issue's goals are proposals (`agent-filed`) and no spec covers the scripts, so the tests fix the following contract. Every value below is a choice of this role, made where the issue left it open; the lead may overrule any of them (it is tooling only, nothing an end user sees), and the tests then change with it.

**Timing log of `scripts/test.sh` and `scripts/build.sh`**

- Opt-in: `REIHITSU_TIMING_LOG` names the log file. Unset or empty, the scripts write no file anywhere (not into the working directory, `$HOME`, `$TMPDIR`, or the XDG directories). This departs from the issue's "defaulting to a location outside the repository": the issue's own "Done when" calls it an opt-in path, and a default file would be written on every developer and CI invocation.
- A relative path is resolved against the caller's working directory, like every other path the scripts take (`scripts/README.md`).
- The file is appended to, never truncated; every line ends with `\n`.
- `test.sh` writes one line per test project it runs (the default run writes seven, in run order), because the run note's totals count full and focused runs per project. `build.sh` writes one line per invocation.
- A line is tab-separated `key=value` fields in exactly this order: `start`, `seconds`, `script`, `project`, `configuration`, `scope`, `result`, `passed`, `failed`, `skipped`, `role`.
  - `start`: UTC, `yyyy-MM-ddTHH:mm:ssZ`.
  - `seconds`: whole seconds, digits only (portable to macOS `date`, which has no sub-second format).
  - `script`: `test.sh` or `build.sh`.
  - `project`: the test project's file name without `.csproj` (`Reihitsu.Tooling.Test`); `Reihitsu.sln` for a build.
  - `configuration`: `Release` or `Debug`.
  - `scope`: `full` without `--filter`, `focused` with it; `-` for a build.
  - `result`: `success` when `dotnet` exited 0, otherwise `failure`.
  - `passed`, `failed`, `skipped`: the counts of the `dotnet test` summary line (`Passed!  - Failed: N, Passed: N, Skipped: N, …` or `Failed!  - …`); `-` when the run printed no summary (a test project that does not compile) and always `-` for a build.
  - `role`: the value of `SQUAD_ROLE`, empty when it is unset.
- The script's output still reaches the caller, and its exit code is still `dotnet`'s (1 for a failing test run or build), with the line written first.

**`scripts/usage.sh`**

- `--json`: every spawn carries `duration_seconds`, the whole seconds from its earliest to its latest response timestamp over all its model tiers (the existing `first_message` / `last_message`); `null` for a spawn without a response.
- Markdown: the spawn table gains a `Duration` column (located by its header, any position), `H:MM:SS` with unpadded hours that do not wrap at 24, repeated on every tier row of a spawn like `First context`.
- Transcript timestamps carry milliseconds (`…T10:01:00.500Z`), as real transcripts do; the fixtures use them.

## Tests

All in `tests/Reihitsu.Tooling.Test`. The script tests run the real `scripts/test.sh` / `scripts/build.sh` through Bash with a stand-in `dotnet` first on `PATH` (it reports an 11.* SDK, prints `FAKE_DOTNET_OUTPUT`, optionally sleeps `FAKE_DOTNET_SLEEP`, exits `FAKE_DOTNET_EXIT`), in a temporary working and home directory, with `REIHITSU_TIMING_LOG` and `SQUAD_ROLE` always set or removed explicitly so a squad run's own environment cannot leak in. The usage tests run `scripts/usage.sh --projects-dir <tmp> --session <id>` on written transcripts. Tests end inconclusive where Bash (or, for `usage.sh`, jq) is missing, as the existing wrapper tests do.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `TestScriptTimingLogTests.RunWithoutTheLogVariableWritesNoFile` (unset, empty) | FC-003 (opt-in, off side) | `TimingLogFixture` | pass (existing behavior that must stay) |
| `TestScriptTimingLogTests.WholeProjectRunAppendsOneLineWithTheSummaryCounts` | line format, FC-017 (every field, order) | `TimingLogFixture`, `TimingLogLine` | fail: no log written |
| `TestScriptTimingLogTests.FilteredRunIsRecordedAsFocused` | FC-003 (`--filter` side) | same | fail |
| `TestScriptTimingLogTests.DebugRunIsRecordedWithItsConfiguration` | FC-003 (configuration) | same | fail |
| `TestScriptTimingLogTests.RunInsideASquadRunRecordsTheRole` | FC-003 (role set side) | same | fail |
| `TestScriptTimingLogTests.FailingRunIsRecordedWithItsCountsAndKeepsItsExitCode` | FC-003 (result), exit code kept | same | fail |
| `TestScriptTimingLogTests.RunWithoutASummaryIsRecordedWithUnknownCounts` | no summary line | same | fail |
| `TestScriptTimingLogTests.DefaultRunAppendsOneLinePerTestProject` | one line per project | same | fail |
| `TestScriptTimingLogTests.RunAppendsToAnExistingLog` | append, not truncate | same | fail |
| `TestScriptTimingLogTests.RelativeLogPathIsResolvedAgainstTheWorkingDirectory` | caller-relative path | same | fail |
| `TestScriptTimingLogTests.DurationCoversTheTestRun` | duration measures the run (stand-in sleeps 2 s) | same | fail |
| `BuildScriptTimingLogTests.BuildWithoutTheLogVariableWritesNoFile` (unset, empty) | FC-003 (opt-in, off side) | same | pass (existing behavior that must stay) |
| `BuildScriptTimingLogTests.SuccessfulBuildAppendsOneLine` | line format, FC-017 | same | fail |
| `BuildScriptTimingLogTests.FailedBuildIsRecordedAndKeepsItsExitCode` | FC-003 (result), exit code kept | same | fail |
| `BuildScriptTimingLogTests.DebugBuildIsRecordedWithItsConfiguration` | FC-003 (configuration) | same | fail |
| `BuildScriptTimingLogTests.BuildInsideASquadRunRecordsTheRole` | FC-003 (role) | same | fail |
| `BuildScriptTimingLogTests.DurationCoversTheBuild` | duration measures the build | same | fail |
| `UsageScriptDurationTests.JsonReportsTheDurationOfEverySpawn` | per-spawn duration over tiers, >24 h, single response, no response | `RepositoryScriptRunner` | fail: no `duration_seconds` |
| `UsageScriptDurationTests.MarkdownShowsTheDurationOfEverySpawnOnEachTierRow` | `Duration` column, every tier row, no 24 h wrap | same | fail: no `Duration` column |

No test carries a `[Requirement]` tag: no spec covers the scripts.

The validator fixture has its two tiers 20 minutes apart while each tier alone spans nothing, so a per-tier duration fails the test; the lead's fixture spans 26:15:42, so a clock-of-day format (`%H`) fails it.

Observed on this head: the 17 new failing tests fail on the missing log file, the missing `duration_seconds`, and the missing `Duration` column; the 4 opt-out cases pass; the other 365 tests of the project pass; the build has no warning. To check that the timing tests can be satisfied, a throwaway inline prototype in both scripts made all 19 pass, and was then reverted with `git checkout` before commit. Nothing about the expected values came from it.

New helpers: `Helpers/RepositoryScriptRunner.cs` (Bash lookup, repository root, run a script with a controlled environment), `Helpers/TimingLogFixture.cs` (stand-in `dotnet`, temporary directories, environment), `Helpers/TimingLogLine.cs` (line parser, the shared timing assertions).

## Scenarios (bug fix)

Not a bug fix.

## Not covered, and why

- An unwritable or missing log directory: the issue says nothing about it, and a squad run points the log at the existing `sdd/work/<slug>/`. Whether a failed log write may change the script's exit code is left to the implementer and is not pinned.
- `test.sh` stopping after the first failing project in the default run is existing behavior and not asserted. The failing-run test only asserts that the failing project's line is written and the exit code is kept.
- `--no-build` and extra `dotnet` arguments: they do not reach the line.
- The run note's `Time` section and the lead's playbook text (proposal item 3) and the slowest-classes measurement (item 4) are Markdown and a one-off measurement, so there is nothing to test. The lead's decision 2 gives the measurement to the implementer.
- Failure-class catalog: FC-003 and FC-017 apply (above). The rest are about C# analyzers, code fixes, and formatter phases, and no script change reaches them. FC-035 is respected: the expected values come from the contract above, not from the prototype.

## Commands

```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~TimingLogTests|FullyQualifiedName~UsageScriptDurationTests"
```

## Follow-up candidates

_None._
