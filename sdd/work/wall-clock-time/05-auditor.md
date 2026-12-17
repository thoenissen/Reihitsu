Role: auditor
Commit: 5281c529def5308fa9f3485548464fc77ade295b
Verdict: findings

No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## Scope

Full audit of thoenissen/Reihitsu#2320, tooling lane. Head 5281c52 (checked out, clean apart from the git-ignored `sdd/work/wall-clock-time/timing.log`). `git ls-remote origin refs/heads/main` returns 4b65ffc2e62034372f04b363ab5dc9be7cc6fb26, as the prompt says, and it is an ancestor of the head. The diff against it is what the handovers describe: `scripts/lib/timing.sh` (new), `scripts/test.sh`, `scripts/build.sh`, `scripts/usage.sh`, `scripts/README.md`, `squad/README.md`, `squad/lead.md`, `squad/notes/README.md`, and six C# files under `tests/Reihitsu.Tooling.Test`, plus the run's `sdd/work/` handovers. The main merge (da86692..5281c52) changes only analyzer and code-fix code, their specs and tests, and a note. It touches nothing under `scripts/`, `squad/` outside `notes/`, or `tests/Reihitsu.Tooling.Test`, so the tooling results from before the merge still hold. The validator still runs the default set.

Execution, done because it decides findings, with fixtures in `/tmp/aud`:
- `scripts/build.sh` and `scripts/test.sh` with a stand-in `dotnet` and `REIHITSU_TIMING_LOG` pointing into a directory that does not exist. Build exit 0; test exit 3 with the stand-in exiting 3. Both print the bash redirect error and `timing log: could not append to '…'` on stderr.
- `test.sh` with a stand-in whose summary line is the last output and has no line feed. The summary is printed, and the log line has `passed=- failed=- skipped=-`.
- A real run: `SQUAD_ROLE=auditor REIHITSU_TIMING_LOG=<repo>/sdd/work/wall-clock-time/timing.log scripts/test.sh --no-build --project tooling --filter "FullyQualifiedName~UsageScriptDurationTests" -- "RunConfiguration.EnvironmentVariables.PATH=/tmp/aud/onlybash:/root/.dotnet"`. Here the test host has Bash but no jq, so both tests end inconclusive. Exit 0. Output `Skipped! - Failed:     0, Passed:     0, Skipped:     2, Total:     2, Duration: 61 ms - Reihitsu.Tooling.Test.dll (net11.0)`. Logged line: `… scope=focused result=success passed=- failed=- skipped=- role=auditor` (finding #1).
- `jq -n` over `epoch_ms`: `.900Z` → `…200900`, `.05Z` → `…202050`, no fraction → `…202000`, `.123456Z` → `…202123`. The arithmetic is right, and no test falsifies it (finding #3).

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `scripts/lib/timing.sh`, `reihitsu_timing_run_test`, the summary regex `(Passed\|Failed)!\ +-\ +Failed:…` | FC-016, FC-003 | – | PR-introduced | The contract (`scripts/README.md`, *The timing log*; `01-test-implementer.md`) says `passed`/`failed`/`skipped` are the summary line's counts, and `-` only when the run printed no summary. VSTest has three run-summary indicators (`vstest.console.dll` carries `PassedTestIndicator`, `FailedTestIndicator`, `SkippedTestIndicator`), and the regex knows two of them. **Counterexample (run on this head):** a focused run whose matched tests all end skipped or inconclusive prints `Skipped! - Failed:     0, Passed:     0, Skipped:     2, Total:     2, …` (one space before the dash), and the log records `passed=- failed=- skipped=-`, the "no summary" value. Class over the indicator axis: `Passed!` holds and `Failed!` holds (both covered by `TimingLogFixture.PassedSummary` and `FailedSummary`); `Skipped!` fails. How reachable: any focused run where every selected test is skipped or inconclusive. The tooling tests' own `Assert.Inconclusive` paths (missing Bash or jq) are one example, and so is a filter that selects only such tests. | Recognise every indicator: `(Passed\|Failed\|Skipped)!`, or any `[A-Za-z]+!` in front of `- Failed:`. Add a `TestScriptTimingLogTests` case with the verbatim `Skipped! - Failed:     0, Passed:     0, Skipped:     2, Total:     2, Duration: 61 ms - Reihitsu.Tooling.Test.dll (net11.0)` that asserts `0`/`0`/`2`. Update the function comment, which lists only `Passed!` and `Failed!` (FC-031). |
| 2 | medium | `tests/Reihitsu.Tooling.Test/Unit/TestScriptTimingLogTests.cs`, `BuildScriptTimingLogTests.cs` | FC-017, FC-003 | – | PR-introduced | Two guarantees of the timing path are documented but not falsified. (a) `scripts/README.md` and `timing.sh` say a failed append is reported on stderr and never changes the exit code, and no test writes to an unwritable log. Drop the `\|\| echo …` from `reihitsu_timing_write` and, under `set -e`, a successful `build.sh` would exit non-zero after a good build. Every test stays green. The guarantee holds today (checked by hand, see *Scope*). (b) "The exit code is still `dotnet`'s" is asserted only with `FAKE_DOTNET_EXIT=1` (`FailingRunIsRecordedWithItsCountsAndKeepsItsExitCode`, `RunWithoutASummaryIsRecordedWithUnknownCounts`, `FailedBuildIsRecordedAndKeepsItsExitCode`). An implementation that turns every failure into `exit 1` passes them. Passthrough of 3 holds by hand. | (a) One test per script with `REIHITSU_TIMING_LOG` in a missing directory: the exit code equals the stand-in's (0, and one failing value), stderr names the log, and no file is created. (b) Use an exit code other than 1, such as 3, in at least one failing test per script. |
| 3 | medium | `tests/Reihitsu.Tooling.Test/Unit/UsageScriptDurationTests.cs`, fixtures; `scripts/usage.sh`, `epoch_ms` | FC-017 | – | PR-introduced | `epoch_ms` adds the millisecond fraction, so `duration_seconds` is the floor of the exact difference. In every fixture, though, the first and last responses of a spawn have the same fraction (lead `.250`/`.250`, implementer `.500`/`.500`, validator `.000`/`.000`, cleaner one response). Drop the fraction term, so `(sub(…) \| fromdateiso8601) * 1000`, and every test still passes. The millisecond arithmetic is untested code. Falsifying input: first `…T10:00:00.900Z`, last `…T10:00:02.100Z`. The exact floor is `1`; whole-second subtraction gives `2`. | Add a spawn whose fractions differ, as above, and expect `1` and `0:00:01`. If whole-second precision is enough, drop the fraction term instead and say so. |
| 4 | medium | `scripts/usage.sh`, `context_of` → `duration_seconds`; `squad/notes/README.md`, *Time*; `squad/lead.md`, section 8 step 4 | – (design) | – | same requirement | `usage.sh` keeps a SendMessage continuation in the same row (its header says so), and `duration_seconds` runs from the earliest to the latest response over all prompts. A continued spawn's Duration therefore includes the whole wait between its prompts: the maintainer's answer, and the other roles that ran in between. The note's *Time* section is meant to record "where the run's wall-clock time went" (new rule in `squad/notes/README.md`), and it takes each spawn's Duration from this column. **Counterexample:** a spec-author transcript with prompt `p1` at 10:00:00, responses 10:00:05 to 10:10:00, then a continuation `p2` (the maintainer's answer, `lead.md` section 4, "Continue") at 14:00:00, responses 14:00:05 to 14:10:00. `duration_seconds` = 14395 (`3:59:55`) for about 20 minutes of work. Summed or compared per role, these durations overlap and overstate the continued role. The issue text (`agent-filed`, so a proposal) says "from its first to its last message"; the result is literal to it but misleads for the purpose the issue states. | Preferred: measure per prompt (`turns_of` already assigns each response to its prompt), from the prompt's start (or its first response) to its last response, and report the sum as the spawn's Duration. Optionally keep the span as a separate JSON field. Minimum: state in `scripts/README.md`, the `usage.sh` header, and the note form that a continued spawn's Duration includes the waits between its prompts, so the lead does not read it as work time. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Timing log on or off | `[[ -n "${REIHITSU_TIMING_LOG:-}" ]]` (`reihitsu_timing_enabled`) | The same helper, called by both `test.sh` and `build.sh`; the README's "unset or empty writes nothing" | One predicate, both sides tested (unset, empty, set) | holds |
| Summary line found | Each stdout line, unanchored regex `(Passed\|Failed)!\ +-\ +Failed:\ *N,\ *Passed:\ *N,\ *Skipped:\ *N` | VSTest's minimal run summary, whose indicator is `Passed!`, `Failed!`, or `Skipped!` | Disagrees on `Skipped!` | finding #1 |
| Summary line found (line termination) | Lines `read` before the marker; the line fused with the marker takes the `continue` branch without the regex | Every line the command writes | Disagrees only for an unterminated last line, which `dotnet test` never writes | hint |
| `scope` full or focused | `[[ -n "$filter" ]]` | The same branch builds `--filter` into the command | Same predicate | holds |
| `result` | `status -eq 0` | `dotnet`'s exit code through the `\036exit=` marker, or `\|\| status=$?` in `build.sh` | Agrees; 0 and non-zero both tested | holds (exit-code value: finding #2b) |
| Exit marker | `*"$marker"*` with `marker=$'\036exit='` | The producer's `printf '%s0\n'` / `printf '%s%s\n' … "$?"` inside the process substitution | Agrees; an output line holding `\036exit=` would be misread, and `dotnet` writes none | holds |
| Duration `null` | `length == 0` of `responses` | The other fields of the same branch (`first_context_tokens`, …) | Same branch | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Timing line format (keys, order, separators) | `scripts/lib/timing.sh` `reihitsu_timing_write` (only `printf` of it); stated once in `scripts/README.md`, *The timing log*; the test oracle `TimingLogLine.Keys` | one owner |
| `dotnet test` summary parsing | `rg "Passed!\|Failed!\|Skipped!"`: `scripts/lib/timing.sh` only (plus the test fixture constants) | one owner |
| Opt-in check | `reihitsu_timing_enabled`, used by `test.sh` and `build.sh` | one owner |
| Transcript timestamp → epoch | `rg "fromdateiso8601\|strptime"`: `scripts/usage.sh` `epoch_ms` only | one owner |
| Where roles write the log | Stated in `squad/README.md`, *Rules for every role*; `squad/lead.md` §8.4, `squad/notes/README.md`, and `scripts/README.md` point to it by path or link | one statement, pointers |
| Default test-project order | `scripts/test.sh`; `_defaultRunProjects` in `TestScriptTimingLogTests` is the expected value | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `TestScriptTimingLogTests.RunWithoutTheLogVariableWritesNoFile` (unset, empty) | No file anywhere without the variable; output passes through | A file in work, home, TMPDIR, XDG, or log dir | `TimingLogFixture.ListFiles` | adequate |
| `…WholeProjectRunAppendsOneLineWithTheSummaryCounts` | All 11 keys in order, every value, start inside the run window | Wrong key order, value, or start | `TimingLogLine.AssertTiming` | adequate for `Passed!`; `Skipped!` not covered (#1) |
| `…FilteredRunIsRecordedAsFocused` | `scope=focused` with `--filter` | `full` | — | adequate (both sides with the whole-project test) |
| `…DebugRunIsRecordedWithItsConfiguration` | configuration Debug | Release | — | adequate |
| `…RunInsideASquadRunRecordsTheRole` | role from `SQUAD_ROLE` | empty or other | — | adequate |
| `…FailingRunIsRecordedWithItsCountsAndKeepsItsExitCode` | failure, counts, exit code kept | wrong counts, exit 0 | — | counts adequate; exit-code passthrough weak (#2b) |
| `…RunWithoutASummaryIsRecordedWithUnknownCounts` | `-` counts without summary | counts present | — | adequate; exit code weak (#2b) |
| `…DefaultRunAppendsOneLinePerTestProject` | 7 lines, run order | missing or reordered line | `AreSequenceEqual` | adequate |
| `…RunAppendsToAnExistingLog` | append, not truncate | existing line gone or altered | `StartsWith` | adequate |
| `…RelativeLogPathIsResolvedAgainstTheWorkingDirectory` | caller-relative path | log elsewhere | — | adequate |
| `…DurationCoversTheTestRun` | `seconds ≥ 2` for a 2 s run, upper bound by window | 0 or 1, or longer than the run | `AssertTiming` | adequate; whole-second epoch subtraction makes the ≥ 2 bound exact, not flaky |
| `BuildScriptTimingLogTests.*` (6) | Same contract for `build.sh` | as above | as above | adequate, except exit code (#2b); failed append untested (#2a) |
| `UsageScriptDurationTests.JsonReportsTheDurationOfEverySpawn` | Span over all tiers, > 24 h, single response 0, no response `null` | Per-tier span, day wrap, missing field | `JsonDocument` | adequate, except the millisecond term (#3) |
| `UsageScriptDurationTests.MarkdownShowsTheDurationOfEverySpawnOnEachTierRow` | `Duration` column located by header, `H:MM:SS`, unpadded hours > 24, on every tier row | Missing column, `%H` wrap, missing on a tier row | `AreSequenceEqual` (any order) | adequate |

## Failure classes dismissed
- FC-001, FC-002: guards are covered above; the only span mismatch is #1.
- FC-004, FC-005, FC-019, FC-020, FC-021: no C# token gap, trivia, or directive is edited; the change is Bash, jq, and Markdown.
- FC-006, FC-022 to FC-027, FC-029, FC-036, FC-045: no C# rewrite, rename, or type reading.
- FC-007, FC-008, FC-009, FC-018, FC-030, FC-043: no code fix.
- FC-010 to FC-014, FC-028, FC-038 to FC-042: no formatter phase, analyzer, or unsupported shape.
- FC-044: no guard models a compiler or build-configuration result.
- FC-046: not on the analyzer path. The timing loop is one `read` per output line of `dotnet test`, which prints few lines at minimal verbosity.
- FC-015: one owner per policy (table above).
- FC-031: every changed header and function comment describes the new code. The `reihitsu_timing_run_test` comment is accurate today and has to change with #1.
- FC-032: the main merge changed no tooling input (see *Scope*).
- FC-033, FC-034: no bug reproduction in this run.
- FC-035: the test implementer reverted its prototype before committing, and the expected values come from the stated contract. The real `Skipped!` line was not among them (#1).
- FC-037: no text-only claim.
- FC-003, FC-016, FC-017: applied, see findings #1 to #3.

Check 10 (visible output): not applicable, since the diff touches no visible surface. Check 11 (special cases): not applicable, since no code fix or formatter code changes. Check 9 (scope): the `squad/README.md` rule is outside the issue's text, and decision 4 in `00-lead.md` accepted it. Nothing else is outside scope.

## Architecture findings
_None._

## Hints
- `reihitsu_timing_run_test` prints a last line that is fused with the exit marker (output without a final line feed), then `continue`s without running the summary regex on it. `dotnet test` always ends its output with a line feed, so no caller reaches this. If #1 is repaired by restructuring the loop, matching the fused remainder too would close it.
- `duration_seconds` starts at a prompt's first response, not at the prompt, so each prompt's time to first response is missing. The amount is small, and a per-prompt measure (#4) could start at the prompt instead.
- `RepositoryScriptRunner.FindRepositoryRoot` is another private copy of the `Reihitsu.sln` walk, next to `LaneClassifierTests.FindRepositoryRoot` in the same project and others in other test projects. This is test-only duplication with no defect, so the lead can record it as a cleanup if it wants to.
- `.gitignore` already ignores `sdd/work/<slug>/timing.log` (`*.log`). `git rm -r sdd/work/<slug>/` leaves the file and its folder on disk, which does no harm.
- This audit's focused test run appended one line (`role=auditor`) to `sdd/work/wall-clock-time/timing.log`, as the new rule says. No earlier role of this run wrote to the log, because the rule did not exist yet.

## Follow-up candidates
_None._
