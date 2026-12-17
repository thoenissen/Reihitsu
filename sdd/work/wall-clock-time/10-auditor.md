Role: auditor
Commit: 2520fdd892e96d4b6a124e579aeaf1b39bf01443
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Repair delta of repair round 1 against 5281c52 (audited in `05-auditor.md`). Head 2520fdd is checked out and clean, apart from the git-ignored `timing.log`. `git ls-remote origin refs/heads/main` returns 4b65ffc2e62034372f04b363ab5dc9be7cc6fb26, as the prompt says, and it is an ancestor of the head. Outside `sdd/work/`, the diff 5281c52..2520fdd changes `scripts/lib/timing.sh`, `scripts/usage.sh`, `scripts/README.md`, `squad/notes/README.md`, the new `tests/Reihitsu.Tooling.Test/Helpers/RepositoryPaths.cs`, `RepositoryScriptRunner.cs`, `TimingLogFixture.cs`, `LaneClassifierTests.cs`, `TestScriptTimingLogTests.cs`, `BuildScriptTimingLogTests.cs`, and `UsageScriptDurationTests.cs`. That is what `06`–`09` describe. Scope did not grow: no spec changed, and the only addition beyond the findings is the decision-8 helper cleanup. `scripts/lane-check.sh tooling`: confirmed.

Status of the previous findings:
- **#1 closed.** The regex now reads `[A-Za-z]+!\ +-\ +Failed:…`. Run on this head through `reihitsu_timing_run_test`, the indicator axis gives: `Passed!` → 5/0/0, `Failed!` (after a `Passed!` line, so the last line wins) → 4/1/0, `Skipped!` → 0/0/2. The fused, unterminated `Skipped!` last line → 0/0/2, a leading-space summary → 5/0/0, and no output → `-`. Exit 3 passes through. The function comment is updated (FC-031). Pinned by `SkippedRunIsRecordedWithItsSummaryCounts`, which uses the verbatim real line.
- **#2 closed.** (a) `UnwritableLogIsReportedAndKeepsTheExitCode` exists for both scripts, with exit 0 and 3. (b) The failing-run tests of both scripts now take exit codes 1 and 3 as data rows. The test implementer's mutations (no `|| echo`, everything normalized to 1) turned these red.
- **#3 closed.** For the member it named, one span whose fractions differ, `FractionTranscript` (`.900` → `.100`) expects `1` / `0:00:01`, and the no-fraction mutation fails it. A new member that the repair created is finding #5.
- **#4 closed**, as decision 7 decided. `context_of` sums each prompt's first-to-last response span. The waits between prompts are excluded, and `ContinuedTranscript` (1190) and `ThreePromptTranscript` (60) pin that. `scripts/README.md`, the `usage.sh` header, the `context_of` comment, and `squad/notes/README.md` state the rule. I checked it against this run's own transcripts with `scripts/usage.sh --session <main transcript path> --json`. Every subagent has one prompt. The lead has 10 prompts and a Duration of 469 s, so the waits for its background subagents are excluded, as decision 7 intends.

Execution, outside the repository in `/tmp/aud2`: the parser cases above, and a two-prompt transcript whose prompts each span 0.6 s. On this head that transcript gives `duration_seconds` 1 (the sum is floored once), but no test pins it (#5).

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 5 | medium | `tests/Reihitsu.Tooling.Test/Unit/UsageScriptDurationTests.cs`, fixtures of `JsonReportsTheDurationOfASpawnAsTheSumOfItsPrompts` / `MarkdownShowsTheDurationOfASpawnAsTheSumOfItsPrompts`; `scripts/usage.sh` `context_of`, `… \| add / 1000 \| floor` | FC-017 | #3 | PR-introduced | Decision 9 says to floor the summed exact milliseconds once, and `scripts/README.md`, the `usage.sh` header, and the test summary ("the whole seconds are taken of the exact time") document it. No fixture can tell that rule from per-prompt floors, because every fixture with several prompts uses whole-second timestamps, and the only fractional fixture has one prompt. Mutate to `map(((map(.ms) \| max) - (map(.ms) \| min)) / 1000 \| floor) \| add` and every test stays green: 595+595=1190, 60+0+0=60, and 1 for the fractional fixture. **Falsifying input:** two prompts whose responses span `10:00:01.000Z`→`10:00:01.600Z` and `11:00:01.000Z`→`11:00:01.600Z`. Decision 9 gives `1` (this head gives 1, checked by running it); per-prompt floors give `0`. The members along the sub-second axis are: one span with differing fractions holds (FractionTranscript, #3); several prompts with whole seconds hold (Continued, ThreePrompt); several prompts with fractions are untested. This is the same decision, rounding exact time to the whole seconds of `duration_seconds`, between the same components, `context_of` and its fixtures, as #3. The member did not exist until decision 7 introduced the per-prompt sum. | Add a several-prompt fixture whose spans each carry a fraction, as above, and expect `1` / `0:00:01`. Alternatively, if per-prompt whole seconds are enough, the lead revisits decision 9 and the documentation states that rule instead. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Summary line found | Every stdout line, including the remainder fused with the exit marker; unanchored `[A-Za-z]+!\ +-\ +Failed:\ *N,\ *Passed:\ *N,\ *Skipped:\ *N` | VSTest's run summary with the indicators `Passed!`, `Failed!`, `Skipped!` | All three match (run above); the last match wins, so failure messages that quote a summary earlier in the output are overridden by the real one at the end | holds |
| Fused last line printed | `[[ -z "$line" ]] && continue`, otherwise fall through to print and match | Every line the command writes | Agrees; an empty remainder (output ended with a line feed) prints nothing extra | holds |
| Response → prompt | `select(.start <= $r.timestamp) \| last` over prompts sorted by start, now in `prompted_responses`, the only definition | `turns_of` (JSON per-prompt rows) and `context_of` (Duration), which both call it | One definition, so they cannot drift | holds |
| Prompt identity | `group_by(.promptId)` of user entries | What a "prompt" is in decision 7: one instruction (spawn or SendMessage continuation) | Agrees for every shape in this run's transcripts (see hint 1 for a shape it may not) | holds |
| First/last context | `sort_by(.ms)` (was `sort_by(.timestamp)`) | `last_response_at` = `.[-1].timestamp` from the same sorted array | Same array | holds |
| Duration `null` | `length == 0` | The other `null` fields of the same branch | Same branch; `add` never sees an empty array | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Response-to-prompt assignment | `rg promptId scripts`: only `prompts_def` (`prompted_responses`) in `scripts/usage.sh`; `turns_of` and `context_of` call it | one owner (it was inline in `turns_of` before, and `context_of` reuses it rather than copying it) |
| Duration arithmetic (span, sum, floor) | `context_of` only; `epoch_ms` is the only `fromdateiso8601` | one owner |
| Duration rule as prose | `scripts/README.md` *Duration*, the `usage.sh` header, the `context_of` comment, and `squad/notes/README.md` *Time* (a summary); all four state the per-prompt sum, and the first three also state the floor-once rounding | consistent; the same set of statements as in the first audit, updated together |
| Summary parsing | `rg 'Passed!\|Skipped!'`: the regex and comment in `scripts/lib/timing.sh`, the table in `scripts/README.md` | one owner |
| Repository-root lookup (decision 8) | `rg FindRepositoryRoot tests/Reihitsu.Tooling.Test`: `RepositoryPaths` only; `LaneClassifierTests` and `RepositoryScriptRunner` call it | one owner in this project; copies in other test projects are out of decision 8's scope |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `TestScriptTimingLogTests.SkippedRunIsRecordedWithItsSummaryCounts` | `Skipped!` summary gives its counts | `-` or wrong counts | `TimingLogFixture.SkippedSummary` (verbatim), `TimingLogLine` | adequate |
| `TestScriptTimingLogTests.UnwritableLogIsReportedAndKeepsTheExitCode` (`Passed!`/0, `Failed!`/3) | Exit code kept, output passed through, path on stderr, no file | Exit code changed, output lost, no file created | `EnableUnwritableLog`, `ListFiles` | adequate. "Names the log" is also met by bash's own redirect error, which is enough for "reported on stderr" |
| `BuildScriptTimingLogTests.UnwritableLogIsReportedAndKeepsTheExitCode` (0, 3) | same for `build.sh` | same | same | adequate |
| `…FailingRunIsRecordedWithItsCountsAndKeepsItsExitCode`, `…RunWithoutASummaryIsRecordedWithUnknownCounts`, `…FailedBuildIsRecordedAndKeepsItsExitCode` (1, 3) | Exit code is `dotnet`'s value | Exit code normalized to 1 | — | adequate |
| `UsageScriptDurationTests.JsonReportsTheDurationOfASpawnAsTheSumOfItsPrompts` / `Markdown…` (spec-author) | Wait between prompts excluded | 14995 / `4:09:55` (span) | `RepositoryScriptRunner` | adequate |
| same (test-implementer) | Prompts without a response or with a single response add 0 | 7220 | same | adequate |
| same (auditor) | Fraction term within one span | 2 | same | adequate for one prompt. Floor once across prompts (decision 9) is unpinned (#5) |
| `JsonReportsTheDurationOfEverySpawn`, `MarkdownShowsTheDurationOfEverySpawnOnEachTierRow` (summaries updated) | Single-prompt span over tiers, `null`, `H:MM:SS` | as in `05-auditor.md` | unchanged | adequate (evidence reused) |
| `LaneClassifierTests.ClassifyPathClassifiesEveryRootMarkdownFile` | unchanged; now calls `RepositoryPaths` | — | — | behavior-neutral move |

## Failure classes dismissed
- FC-001, FC-002: the changed guards are in the table above. No span mismatch.
- FC-004 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-045: Bash, jq, and Markdown only. No C# rewrite, trivia, directive, code fix, formatter phase, analyzer, or unsupported shape. The C# changes are tests and a test helper.
- FC-015: one owner per policy (table above). The repair removed one copy of the prompt assignment and one of `FindRepositoryRoot`.
- FC-016, FC-003: the indicator axis and the prompt-count, response-count, and fraction axes of the Duration were enumerated. The only gap is #5.
- FC-017: applied. Finding #5.
- FC-031: the comments of `reihitsu_timing_run_test`, `prompts_def`, `turns_of`, `context_of`, and the `usage.sh` header, and the summaries of `UsageScriptDurationTests` (class, single-prompt JSON test), describe the new code.
- FC-032: no main merge in the repair; `origin/main` is unchanged since 5281c52.
- FC-033, FC-034: no bug reproduction.
- FC-035: the expected values come from decisions 7 and 9 and the contract, and the mutants were reverted (`06-test-implementer.md`).
- FC-037: no text-only claim.
- FC-046: not on the analyzer path. `group_by` per transcript is linear in its responses.

Check 9 (scope): only decision 8's cleanup lies beyond the findings, and that decision accepted it. Check 10: no visible surface. Check 11: no code fix or formatter code.

## Architecture findings
_None._ #5 repeats the class of #3, so the lead handles it under `findings.md`, *Architecture findings*. Its cause is fixture coverage, not structure: one owner computes the duration and one owner rounds it.

## Hints
1. **Prompt identity is the lead's prompt.** In this run's own transcripts, every subagent's `promptId` equals the `promptId` of the lead prompt that spawned it (for example `21ea7823` for the first test implementer and the lead's `/squad` prompt). So a SendMessage continuation presumably carries the lead's current `promptId`. If the lead continued the same agent twice within one lead prompt, `group_by(.promptId)` would merge the two continuations, and the time between them would count again. A maintainer's answer always opens a new lead prompt, and so does a background completion notification (seen in the transcript). So no path the squad uses today is known to reach this. Uncertain.
2. **A message injected while an agent runs splits a span.** A course correction sent to a running agent opens a new prompt. The time between the agent's last response before the message and its first response after, which may be a long-running tool call, then counts nowhere, so the Duration undercounts. This is rare in the squad's flow.
3. `scripts/README.md` says the Duration "is the time the agent worked". For the lead row, a foreground subagent's run lies inside the lead's prompt span and is counted. The run used background agents, so its lead Duration (469 s) excludes them.
4. `06-test-implementer.md` says the unwritable-log tests check "no file or directory". `ListFiles` lists files only. The documented guarantee (`scripts/README.md`) names no directory, so this is a handover overstatement, not a weak test.
5. The fused-last-line change in `reihitsu_timing_run_test` (hint of `05-auditor.md`) has no test. I checked it by hand above. `dotnet test` does not reach it.

## Follow-up candidates
_None._
