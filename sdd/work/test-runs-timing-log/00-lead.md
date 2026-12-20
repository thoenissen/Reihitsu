# Lead — test-runs-timing-log

- Issues (prompt order): thoenissen/Reihitsu#2341 (`agent-filed`; goals are proposals), thoenissen/Reihitsu#2345 (`agent-filed`; goals are proposals).
- Branch: `claude/keen-goodall-2ydbqz` (designated by the session). Draft PR: thoenissen/Reihitsu#2350.
- Slug: `test-runs-timing-log`.
- Lane: **tooling**, for both issues. Reason: every path either issue names is tooling by the lane-check table — `squad/**` (lead.md, README.md, lanes.md, roles/*.md), `scripts/**` (test.sh, README.md), and their tests in `Reihitsu.Tooling.Test` / `Reihitsu.ArchitectureTests`. Both issues share one mechanism: how the squad's roles run `scripts/test.sh`/`build.sh` and how those runs reach the timing log.
- Roles: test implementer (test.sh has tests: `Reihitsu.Tooling.Test` `TestScriptTimingLogTests`, `ArchitectureTests` `TestScriptProjectSelectionTests`) → implementer → cleaner (runs only if a C# or build file changes) → spec checker → auditor → validator. No spec author, no skeptic (tooling lane).
- Timing log for every role: `SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/test-runs-timing-log/timing.log`.

## Intake check

- #2341 item 3 (`test.sh` fails at the end): checked by reading `scripts/test.sh` on `main` (1b07ee5): the project loop exits at the first failing project (line ~179). Goal does not hold yet.
- #2341 items 1, 2, 4 (role files, validator, timing-log/run-note logging): text goals; `squad/roles/implementer.md`, `test-implementer.md`, `validator.md`, `lanes.md` on `main` still prescribe full project runs and the default run for every diff. Goals do not hold yet.
- #2345: text goal; `squad/lead.md` on `main` names neither `SQUAD_ROLE` nor `REIHITSU_TIMING_LOG` (only `squad/README.md` does), and the scripts derive nothing. Goal does not hold yet.

## Maintainer clarifications

None in the issue comments. #2341 item 4 says the maintainer asked for the logging explicitly (stated by the agent-filed issue text, not by a maintainer comment).

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | Batch #2341 and #2345 into one run? | Yes, one tooling run | Same lane, shared mechanism (test/build runs and the timing log), few files | Tooling and process only | claim |
| 2 | Test implementer | #2345: lead prompts carry the variables, or scripts derive them? | The lead's spawn prompts in `squad/lead.md` carry `SQUAD_ROLE` and `REIHITSU_TIMING_LOG` | A script cannot know the calling role, and a log path guessed from `sdd/work/*/` is ambiguous with several work folders | Process text only | (implementer) |
| 3 | Test implementer | #2341 item 3: exit code and report of a run with failing projects | Exit with the first failing project's code in run order; report each failing project by name on standard error, passing ones not named; single-project runs report the same | Issue asks only for non-zero; keeps today's single-project code | `test.sh` is repository tooling, not a visible surface | 3ec985b |
| 4 | Auditor (05) | Finding 1: text-only diffs that touch Markdown other tests read (rule pages, package README) | Repair: keep those documents covered locally rather than accept the CI risk; the owner derives how | The issue's risk named only doc–test couplings outside the architecture tests as acceptable at CI; these couplings are known and cheap to run | Process text only | (repair 1) |
| 5 | Auditor (05) | Hints: Ctrl-C behavior, third copy of the default-run list | Not acted on, no follow-up | Not findings; agents are unaffected, the list copy fails loudly | Process/tooling only | - |
| 6 | Auditor (08) | Finding 4 repeats finding 1's class (the text-only shortcut lets a local check escape; here a proven text-only `.cs` edit in a project the architecture run does not build breaks the Release build) | Architecture finding: refuse the class by its cause. The validator's shortcut applies only when the diff changes no C# file and no file the build reads (project, solution, `.props`, `.targets`, `.editorconfig`, `.ruleset`); a diff with any such file — text-only proof or not — gets the full build and default run. The `verify-text-only.sh` disjunct of #2341 item 2 is dropped. The rule-page/package-README self-hosting run from repair 1 stays. Routed to the implementer; not a repair round | One more enumerated exception per audit only finds the next; the cause is trusting the proof for compiled files. The issue's measured case (Markdown-only diffs) keeps its full saving | Process text only; #2341 is agent-filed and the dropped part changes nothing a user sees | 6df6e9b |
| 7 | Auditor (11) | Finding 5 repeats the class of findings 1 and 4 (a packed package README under `src/` passes the proof, and its deletion breaks the build) | Architecture finding, refused by its cause: the validator's build-free run is decided by the changed paths alone, without the text-only proof — it applies only when every changed path is a Markdown file outside `src/` and `tests/`; everything else gets the full build and default run. The rule-page self-hosting run stays for `documentation/rules/**`. One statement of the condition, in `validator.md`; other files link to it instead of listing files the build reads. Not a repair round | Two enumerations of "what the build reads" each missed a member; an allow-list of paths no build or test project reads cannot miss one. Still covers the issue's measured cases (Markdown-only process and docs changes) | Process text only; #2341 is agent-filed | f567869 |
| 8 | Implementer (12) | The tooling-lane cleaner-skip list of "files the build reads" in `lanes.md` | Leave as is | A separate decision from the validator's; it predates the run, and the validator's full run now catches what a skipped cleaner misses | Process text only | - |
| 9 | Spec checker (13) | Finding 1: `validator.md` *When you run* and the `lanes.md` docs-lane cell still decide by "compiled file" | Repair round 2 → implementer: both places take their condition from *Run*. The validator is skipped only in a docs-lane run whose diff is build-free by *Run* and touches no `documentation/rules/` file; otherwise it runs as *Run* says. This also takes in the docs-lane follow-up candidate as an adjacent fix (same files, a few lines, no visible output) | One statement of the condition; the gap the follow-up named sits in the exact sentence being repaired | Process text only | 11f34c4 (also `lead.md` §8 step 1 now points to *When you run*; accepted) |
| 10 | Auditor (16) | Findings 6 and 7; hint on the validator's commands lacking the timing-log prefix | Repair round 3 (the last) → implementer: finding 6 (count of proof uses in `scripts/README.md`), finding 7 (the build-free check must be portable to macOS and fail closed: any error means not build-free), and, under #2345, the validator's role file must make its own build and test commands carry the timing-log prefix (af8657e9's run note saw a validator miss the log despite the prompt). Finding 7 is not taken as a repeat of the class of 1/4/5: the path set is right; only the command's execution fails | Same requirements of the run; small Markdown changes | Process text only | 644c37a0 |
| 11 | Auditor (19) | Hint: the build-free check depends on the working directory | Not acted on | No caller runs it outside the repository root; every validator command is root-relative | Process text only | - |

## Follow-up candidates

- Docs lane skips the validator, so a rule-page or package-README edit there gets no local run of the analyzer self-hosting tests that read those files (pre-existing; named in 05-auditor.md and 06-implementer.md). Also: deleting a packed package README in that lane fails only in CI (`NU5019`, per 11-auditor.md). Process follow-up, not filtered → `issue`. **Superseded:** taken into the run as an adjacent fix by decision 9; no issue.

## State

- Audited SHA: 4bfe200 (base 1b07ee5). Auditor 05 (cf3f82d): findings 1–3, all Markdown.
- Repair round 1: worklist = auditor findings 1, 2, 3 → implementer (tooling lane owns the Markdown); then spec checker, auditor on the repair, validator. Cleaner skipped if no C#/build file changes.
- Repair round 1 implementer done: 06 (0bc7f1e), Markdown only; cleaner skipped (no C#/build file changed in the repair).
- Spec checker 07 (06fba00): consistent.
- Auditor 08 (8c99d07): findings 1–3 closed; new finding 4 repeats finding 1's class → architecture finding, decision 6.
- Implementer 09 (6df6e9b): decision 6 carried out.
- Spec checker 10 (4d678a0): consistent.
- Merged origin/main ec9afaa (1122a77).
- Auditor 11 (9d8b28c): finding 4 closed; finding 5 repeats the class → decision 7.
- Implementer 12 (f567869): decision 7 carried out.
- Spec checker 13 (bf94cb44): finding 1 → repair round 2 (decision 9).
- Implementer 14 (11f34c4): repair 2 done; cleaner skipped (Markdown only).
- Spec checker 15: consistent.
- Merged origin/main af8657e9 (f469f32).
- Auditor 16 (567cde98): finding 5 closed; findings 6, 7 (low) → repair round 3 (decision 10).
- Implementer 17 (644c37a0, handover f6c29f05): repair 3 done.
- Spec checker 18 (8470674e): consistent.
- Merged origin/main 093c57ea (0a02c0a5).
- Auditor 19 (47680029): pass. **Audited SHA: 0a02c0a5a8b1a226e038bf61905984c9dff5a786.**
- Next: validator (20); then publish (section 8).
