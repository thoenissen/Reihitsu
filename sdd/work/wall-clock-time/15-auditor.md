Role: auditor
Commit: 05fd46a12d74d697e3e2bc2867561e60d6b1018b
Verdict: pass, text cleanup

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

This is the delta of the architecture fix (decisions 10 and 11) against 2520fdd, which `10-auditor.md` audited. It is not a full audit.

- **Head and base.** Head 05fd46a is checked out. The tree is clean apart from the git-ignored `timing.log`. `git ls-remote origin refs/heads/main` returns 9e8e84586580f6a1ace4d6c725a1df057da6a543, as the prompt says, and that commit is an ancestor of the head.
- **The merge.** Merge 05fd46a adds nothing to the PR diff on any run path. `git diff 9e8e845 05fd46a` lists only `scripts/`, `squad/`, `tests/Reihitsu.Tooling.Test/`, and `sdd/work/wall-clock-time/`, as before. The merge did bring main's own files `squad/deferred/*` and `squad/notes/2026-12-17-…`, which are not in the PR diff.
- **What changed.** Outside `sdd/work/`, the run's change 2520fdd..053acef touches five files:
  - `scripts/README.md`, the *Duration* bullet;
  - `scripts/usage.sh`, the header comment only, with the jq untouched;
  - `TimingLogFixture.cs`;
  - `TestScriptTimingLogTests.cs`;
  - `UsageScriptDurationTests.cs`.

  That is what `11`–`14` describe.
- **Lane.** Scope did not grow. `scripts/lane-check.sh tooling` prints "confirmed".

Status of the previous findings:
- **#5 closed.** `ContinuedTranscript` covers it with two spans of 594.8 s. The floor of the sum gives 1189, per-prompt floors give 1188, and whole-second timestamps give 1190. `MixedPromptTranscript` covers it with spans of 60.6 s, 0, 0, and 0.7 s. The floor gives 61, per-prompt floors give 60, and whole seconds give 62. I recomputed both from the timestamps. `0:19:49` and `0:01:01` follow from them. The per-prompt-floor mutant from `10-auditor.md` now fails four rows (`11-test-implementer.md`, mutation 1). The new guard `EveryMultiPromptFixtureTellsTheFloorOfTheSumFromTheSumOfFloors` makes every later multi-prompt fixture in the class carry the distinguishing fractions, as decision 10 says. That closes the axis by its cause, not by its cells.
- **Hint 5 of `10-auditor.md` addressed.** `UnterminatedLastSummaryLineIsRecordedAndPassedThrough` has three rows, one for each indicator, and one row exits non-zero.
- **Hints 1–3 addressed** by the documentation of decision 11. That text raises #6.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 6 | low | `scripts/README.md` lines 275 and 279; `scripts/usage.sh` header lines 24–25 and 35–37 | FC-031 | – | PR-introduced | The new *Duration* text states a mechanism: "a continuation carries the prompt id of the lead prompt that sent it, so two continuations of one agent within the same lead prompt fall into one span". The *Spawns stay apart* bullet two lines above, which is unchanged from main, says the `Prompts` column "counts the instructions it received". The `usage.sh` header says "each SendMessage continuation adds one" prompt. `turns_of` and `context_of` take the same `group_by(.prompt_id)` from `prompted_responses`. So if the new statement holds, two continuations within one lead prompt are one prompt in the `Prompts` column and in the `--json` per-prompt rows as well, and the older statements are wrong. If it does not hold, the new statement is wrong. One of the two is false either way. The mechanism is also inferred, not observed. In this run's transcripts no subagent has more than one `promptId`, and the lead never called `SendMessage`. So only the spawn case is shown: every subagent's `promptId` equals a lead prompt's id (13 of 13). | Text only. State the prompt identity, which is grouping by `promptId` with this limit, once: where a prompt is defined, in *Spawns stay apart* and in `usage.sh` lines 24–25. The *Duration* bullet and the header then refer to it. Word the continuation case as what the transcript shows, or as inferred, until a continuation is observed. |

**Why `pass, text cleanup`.** #6 is confined to Markdown and to comment lines of a Bash script. The jq programs and every compiled file are unchanged by it, so it cannot reach the script's output, a diagnostic, or rule metadata.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which fixtures the guard test checks | Non-public static literal `string` fields whose name ends in `Transcript`, kept when `PromptSpansOf` gives more than one prompt | `usage.sh` `prompted_responses`. A prompt is the group of `type == "user"` lines with a non-null `promptId`, starting at its earliest timestamp. A response is a line with a `usage` object, its model not `<synthetic>`, counted once per message id. It belongs to the latest prompt whose start is `<=` its timestamp, or to `-` | Agree on every fixture of the class. Each fixture has one user line per unique `promptId` and only `user` and `assistant` lines. The two models diverge only on shapes no fixture has (hint 1) | holds |
| Fused last line (unchanged production; newly tested) | As in `10-auditor.md` | — | Evidence reused. Now pinned by the new test | holds |

No production predicate changed in this delta.

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Duration arithmetic | `context_of` in `scripts/usage.sh` only. The test's `PromptSpansOf` checks a property of the fixtures and computes no expected value of the script | one owner. The test copy of the prompt assignment is hint 1 |
| What a prompt is, as prose | `scripts/README.md` *Spawns stay apart* (275) and *Duration* (279); `usage.sh` header 24–25 and 35–37; the `prompts_def` comment 121–123 | the statements disagree (#6; see *Architecture findings*) |
| Duration rule (sum and floor once) as prose | `scripts/README.md` *Duration*, the `usage.sh` header, the `context_of` comment, `squad/notes/README.md` *Time* | consistent, unchanged from `10-auditor.md` apart from the new limits |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `JsonReportsTheDurationOfASpawnAsTheSumOfItsPrompts` (`spec-author` 1189, `test-implementer` 61) | Floor of the exact millisecond sum, taken once (decision 9) | Per-prompt floors give 1188 / 60. Whole-second timestamps give 1190 / 62. Counting the waits gives a span of hours | `RepositoryScriptRunner` | adequate. Each of the three readings gives a different value |
| `MarkdownShowsTheDurationOfASpawnAsTheSumOfItsPrompts` (`0:19:49`, `0:01:01`) | Same, through `hms` | `0:19:48` / `0:01:00`; `0:19:50` / `0:01:02` | same | adequate |
| `EveryMultiPromptFixtureTellsTheFloorOfTheSumFromTheSumOfFloors` | Every multi-prompt fixture of the class tells the two roundings apart, and at least one such fixture exists | A whole-second multi-prompt fixture fails it (mutation 3 of `11-test-implementer.md`). Deleting every multi-prompt fixture fails `IsNotEmpty` | reflection and `PromptSpansOf` | adequate for the fixtures the class has. Its prompt model is narrower than the script's (hint 1) |
| `TestScriptTimingLogTests.UnterminatedLastSummaryLineIsRecordedAndPassedThrough` (`Passed!`/0, `Failed!`/3, `Skipped!`/0) | A last line without a line feed is printed whole and terminated, is parsed for its counts, leaks neither `\x1e` nor `exit=`, and the exit code passes through | Remainder dropped: counts `-`, summary missing (mutation 2). Remainder printed with its marker: `\x1e` present. Status lost: exit code 1 or 0 | `TimingLogFixture.LeaveLastLineUnterminated`, `TimingLogLine` | adequate. The fake prints `Test run …\n<summary>` with no final line feed, so the summary is the fused line |
| `TimingLogFixture` fake `dotnet` change | The output of every existing test is unchanged: the line feed is printed when `FAKE_DOTNET_OUTPUT` is set and `FAKE_DOTNET_UNTERMINATED` is not | — | — | behavior-neutral for existing tests. The new variable is cleared in the default environment |

## Failure classes dismissed
- FC-001, FC-002: no production guard changed. The test guard's filter is in the table above.
- FC-003, FC-016: applied. The sub-second axis across prompts is closed by its cause, and the unterminated-line axis covers all three indicators and a non-zero exit code. Members that do not reach: an unterminated last line that is not a summary takes the same branch, which I traced. `build.sh` does not call `reihitsu_timing_run_test` (`rg`).
- FC-004 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-046: Bash, jq, Markdown, and C# tests only. No analyzer, code fix, formatter phase, rewrite, trivia, unsupported shape, or analyzer path.
- FC-015: one owner of the duration arithmetic. The documentation drift is #6.
- FC-017: applied. Adequacy is in the table above.
- FC-031: applied. The test summaries (class, fixtures, JSON test) describe the new fixtures, and `ThreePrompt` is fully renamed (`rg`). The `TimingLogFixture` summary describes the new variable. The docs gap is #6.
- FC-032: the cleaner's build and the roles' test runs predate merge 05fd46a. That merge changes no run path, and the validator runs after this audit.
- FC-033, FC-034: no bug reproduction.
- FC-035: the expected values follow from decision 9 and the timestamps, which I recomputed. The mutants were restored (`11-test-implementer.md`, `git diff scripts` empty at its commit, and empty in the delta).
- FC-037: no text-only claim on C#. The `usage.sh` change is comment lines, which I checked in the diff.

Check 9 (scope): only decisions 10 and 11. Check 10: no visible surface. Check 11: no code fix or formatter code.

## Architecture findings
One rule is stated in more than one place: what a "prompt" is, and so what the `Prompts` column, the `--json` per-prompt rows, and the Duration spans count. It is stated in `scripts/README.md` *Spawns stay apart* (line 275) and *Duration* (279), in the `usage.sh` header (24–25, 35–37), and in the `prompts_def` comment (121–123). The code has one owner, `prompted_responses`, so behavior cannot drift. The prose has, and #6 shows it. The narrow fix in #6 states the definition once and refers to it.

## Hints
1. **`PromptSpansOf` models prompts more narrowly than `usage.sh`.** The helper treats every `user` line as a new prompt starting at its own timestamp, and every other line as a response. It throws when a response comes before every prompt. `prompted_responses` behaves differently:
   - it groups `user` lines by `promptId` and ignores those without one;
   - it counts only lines with a `usage` object and a model other than `<synthetic>`;
   - it assigns an early response to `-`, and that group counts as a span.

   The two agree on every fixture the class has today. A future fixture with a tool-result `user` line under the same `promptId`, or a `system` line, could make the guard judge the split differently from the script. That would only make the guard wrongly strict or wrongly lenient on fixtures. It cannot mask a script defect, because the duration tests assert the script's own output.
2. **The two other documented limits rest on the earlier audit's reading, not on an observation in this run.** These are the gap around a message sent to a running agent, and that background subagents lie outside the lead's spans. A background agent overlaps the lead's span for as long as the lead keeps working after the spawn, so "outside its spans" holds for the time added, not for the wall clock.

## Follow-up candidates
_None._
