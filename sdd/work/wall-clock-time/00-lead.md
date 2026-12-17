# Lead — wall-clock-time

| | |
|---|---|
| Issue | thoenissen/Reihitsu#2320 — Record wall-clock time of builds and test runs in squad runs (`agent-filed`: goals are proposals) |
| Slug | wall-clock-time |
| Branch | claude/zen-cannon-9wq68u (session-designated) |
| Draft PR | thoenissen/Reihitsu#2321 |
| Lane | tooling |

## Intake check

The goal is behavior of repository scripts (`scripts/test.sh`, `scripts/build.sh`, `scripts/usage.sh`) and process text (`squad/notes/README.md`, `squad/lead.md`). Read on `main` (e9b2395): no script writes a timing line, `usage.sh` reports no duration, and the note form has no `Time` section. The goal does not hold yet; the run goes on.

## Lane and reason

Tooling: every path the issue names is under `scripts/**`, `squad/**`, or `src/Reihitsu.Tooling/**` / `tests/Reihitsu.Tooling.Test/**`, which the lane-check table classifies as tooling (tests next to tooling stay tooling). No visible surface is touched.

Roles run: test implementer (the issue's "Done when" asks for tests of the line format and the opt-in path), implementer, cleaner (only if a C# or build file changes), spec checker, auditor, validator. Skipped: spec author and skeptic (not in the tooling lane).

## Maintainer clarifications

None — the issue has no comments.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | Run the test implementer although the scripts have no tests today | Run it | The issue's "Done when" requires tests covering the timing line format and the opt-in path | Tooling only | — |
| 3 | Test implementer | Opt-in log only (`REIHITSU_TIMING_LOG` unset or empty writes nothing) instead of the issue's default location outside the repository; the line format and `usage.sh` duration contract the tests pin | Accept as pinned in `01-test-implementer.md` | A default file would be written on every developer and CI run; the issue's own "Done when" calls it an opt-in path; the PR states the departure | Tooling only | 4747152 |
| 4 | Implementer | Extra rule in `squad/README.md` (*Rules for every role*) that roles run `build.sh`/`test.sh` with `SQUAD_ROLE` and `REIHITSU_TIMING_LOG=sdd/work/<slug>/timing.log` | Accept; the log stays unstaged | Without it the `Time` section has no source; committing the log on every stage push adds churn for little gain | Tooling only | aa91db0 |
| 5 | Implementer | Terminal colors are lost while the timing log is on (output goes through a pipe) | Accept, documented | Off by default, so ordinary use is unchanged | Tooling only | aa91db0 |
| 6 | Audit 1 | Repair worklist from `05-auditor.md` (7e7a962): #1 `Skipped!` summary, #2 untested exit-code guarantees, #3 millisecond term untested — all PR-introduced, same requirement | Repair round 1: test implementer adds the tests, implementer fixes | PR-introduced | Tooling only | — |
| 7 | Audit 1 | Finding #4: a continued spawn's Duration includes waits between prompts | A spawn's Duration is the sum, over its prompts, of each prompt's first-to-last response span; documented as such | The `Time` section is meant to show where the run's time went; waits for the maintainer or other roles would distort it. The issue's "first to last message" is an `agent-filed` proposal | Tooling only | — |
| 8 | Audit 1 | Hint: `RepositoryScriptRunner.FindRepositoryRoot` duplicates the helper in `LaneClassifierTests` | Adjacent cleanup in this run: one shared helper in the test project | Same project, few lines, the run touches it anyway | Tooling only | — |
| 9 | Repair 1 | Whole seconds of a multi-prompt Duration: floor of the summed exact milliseconds, or sum of per-prompt floors | Floor of the summed exact milliseconds; documented in `scripts/README.md` and the `usage.sh` header | One rounding step, no accumulated truncation | Tooling only | — |
| 10 | Audit 2 | Finding #5 repeats the class of #3 (exact time to whole seconds, between `context_of` and the duration fixtures): architecture finding, not a repair round | Close the class by its cause: every multi-prompt duration fixture carries fractional timestamps whose per-prompt flooring differs from the single floor of decision 9, plus a test for the unterminated last summary line (hint 5); decision 9 stands | One enumeration missed a member; covering the fractional axis in every multi-prompt fixture ends it instead of adding one case | Tooling only | — |
| 11 | Audit 2 | Hints 1–3: the Duration's known limits (continuations within one lead prompt merge; a course correction's gap is not counted; the lead row includes foreground subagents) | Document them in `scripts/README.md` where the Duration is described, replacing "the time the agent worked" | Readers of the `Time` section must know what the number is; no squad path hits limit 1 today | Tooling only | — |
| 12 | Audit 3 | Finding #6 (text only) and its architecture finding: what a "prompt" is, is stated in four places (README *Spawns stay apart* and *Duration*, `usage.sh` header twice) that drifted; the code has one owner, `prompted_responses` | Fix by the cause: state the definition once in `scripts/README.md`, have the Duration text and the `usage.sh` header refer to it instead of restating it, and word unobserved limits as following from that definition. Routed to the implementer (owner of these files in the tooling lane; no spec author in this lane). A `usage.sh` comment edit fails the text-only proof, so this is repair round 2: spec checker and auditor run again; the cleaner is skipped because no C# or build file changes | Removes the second statement instead of aligning four | Tooling only | — |
| 2 | Lane | Where the slowest-test-classes measurement (proposal item 4) is recorded | The implementer runs it once and records the 20 slowest classes in its handover; the lead copies them into the run's note | Only the issue manager writes to the tracker, and only for follow-ups; the issue allows "a note" | Tooling only | — |

## Follow-up candidates

None yet.

## Worklist

- Done: test implementer (4747152, 17 runs fail for the missing feature).
- Done: implementer (aa91db0, handover dac31bf); slowest-classes measurement in `02-implementer.md`, copy into the run note.
- Done: cleaner (f724b36, clean).
- Done: spec checker (3faf5bb, consistent).
- Done: audit 1 (7e7a962, block, 4 findings). Audited base 5281c52.
- Repair round 1 (findings 1–4, decisions 7–9, cleanup 8): test implementer 4cad1b6; implementer b99f6cd; cleaner 1544f39 (clean); spec checker 364c7d0 (consistent); auditor 36583d0 (finding #5 repeats #3 → decision 10). Audited base 2520fdd.
- Architecture fix (decisions 10, 11; no repair round used): test implementer 34cf3c0; implementer 632f298 (docs); cleaner bd1660f (clean); spec checker 946afd2 (consistent); main merged (05fd46a); auditor d8fa3a2 pass with text finding #6. Audited SHA 05fd46a.
- Repair round 2 (decision 12): implementer 7ac4e27 (docs and comments only); spec checker 88dfe9f (consistent); auditor 7fb4cea pass. Audited SHA 4a06fb3.
- Next: validator, then publish.
