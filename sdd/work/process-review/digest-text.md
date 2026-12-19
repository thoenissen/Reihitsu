# Digest of the notes' text sections (2026-12-07 to 2026-12-19)

Source: the 67 notes under `squad/notes/` (every file but `README.md`), their *Questions*, *Cost*, *Time*, *Decisions taken*, and *Suggestions* sections. Usage tables were skipped. Note names below drop the date and `.md`; PR numbers are in brackets. Counts are of notes unless stated. "Done (file)" means the current process files already implement a suggestion; "open" means they do not.

## 1. Runtime

Only the notes from 2026-12-17 on have a *Time* section. The earlier ones state durations in *Cost* text only. No note records how long a stop for the maintainer lasted: `usage.sh` leaves waits out of a spawn's duration.

### 1.1 Full test runs dominate wall-clock time (19 notes)

- **The validator's full default run takes 15–21 min**, for any diff: core-dead-code-removal [#2212] ~16, host-reference-set-owner [#2214] ~12, rh5114-shared-doc-comment-test [#2200] ~19, change-doc-edit-lane [#2259] ~16 ×2, linear-cost-timing [#2261] ~17, output-question-non-code [#2298] ~16, playground-visible-surface [#2260] ~15, special-cases-scope [#2299] ~20, deferred-register [#2312] ~17, wall-clock-time [#2321] 17:01, attribute-list-line-breaks [#2325] 17:17, attributed-accessor-list [#2323] 18:03, rh7101-fix-type-shapes [#2324] 21:13, test-unused-usings-everywhere [#2328] 17:22, test-unused-usings [#2326] 16:43, attribute-list-interior-comment [#2337] 21:39.
- **The implementer runs the same full projects again.** Its spawn takes 21–37 min, and its test time is about the same as the validator's:

  | Note [PR] | Implementer spawn | Implementer tests | Validator tests |
  |---|---|---|---|
  | attribute-list-line-breaks [#2325] | 22:08 | 948 s | 889 s |
  | attributed-accessor-list [#2323] | 21:00 | 815 s | 991 s |
  | test-unused-usings-everywhere [#2328] | 37:36 | 877 s | 968 s |
  | test-unused-usings [#2326] | 27:12 | 684 s | 987 s |
  | attribute-list-interior-comment [#2337] | 22:18 | 1184 s | 1215 s |
  | param-typevar-list-placement [#2329] | ~35 min | ~950 s | ~1280 s |

  - In param-typevar-list-placement, the test implementer also took ~35 min and ran ~1300 s of tests, with a third full analyzer run.
  - In host-reference-set-owner [#2214], the implementer's full run took 15 min.
  - In declaration-head-joins [#2319], the implementer took 44 min, "mostly full test runs hitting the background time limit".
  - Notes that say "implementer and validator dominate wall-clock time": test-unused-usings, test-unused-usings-everywhere, host-reference-set-owner, attribute-list-interior-comment, param-typevar-list-placement (5).
- **The full analyzer project alone takes 10.5–14 min:**
  - test-unused-usings (12-18): ~10.5 min;
  - wall-clock-time (12-17): 11 m 39 s for 16,492 tests, measured;
  - attribute-list-interior-comment (12-19): 12–13 min;
  - param-typevar-list-placement (12-19): 697–820 s, "12–14 min".
- **Tests and builds are 30–65 % of the summed spawn time.** These are the five notes whose *Time* lists every spawn (spawn durations added up, against test and build seconds from the timing log):

  | Note | Summed spawn time | Tests and builds |
  |---|---|---|
  | attribute-list-line-breaks | ~2 h 34 min | ~50 min |
  | attribute-list-interior-comment | ~2 h 27 min | ~56 min |
  | attributed-accessor-list | ~2 h 18 min | ≥40 min (spec-checker runs not logged) |
  | test-unused-usings-everywhere | ~1 h 56 min | ~41 min |
  | test-unused-usings | ~52 min | ~34 min |

  The roles run one after another, so these sums are close to each run's wall-clock time, excluding the stops.

### 1.2 What grows over time

- **The test suites.** Counted in the repository (not stated by any note), from `c7db012` (2026-12-11, the shallow clone's oldest commit) to HEAD:
  - `[TestMethod]`/`[DataRow]` attributes in `Reihitsu.Analyzer.Test` grew from 15,921 to 18,655 (+17 % in 8 days);
  - in `Reihitsu.Formatter.Test`, from 8,959 to 9,878 (+10 %);
  - the notes show the same trend: the analyzer project took ~10.5 min on 12-18 and 12–14 min on 12-19, and validator test time rose from 889–991 s (12-18) to 1215–1280 s (12-19).
- **Every behavior run adds a wide test matrix.** Notes name the test implementer as a top spawn in 25+ runs:
  - 86 cells in chained-members-fix-order;
  - 52 cases in rh3004-brace-comment;
  - 27 test files in attribute-list-interior-comment;
  - ~120 existing tests touched in unsup-type-name-trivia;
  - 1,162 lines in rh5404-nested-semicolon.

  The suite therefore grows with every run.
- **Cost tests are the slowest test classes.** In the wall-clock-time measurement, the three `*CodeFixCostTests` classes take 63, 33, and 22 s of summed time with 1–3 tests each. They are ranks 1, 4, and 14 of 619 classes.
- **Process reading load.** Counted in the repository:
  - the process text (squad/ without notes and deferred, sdd/*.md, AGENTS.md, CLAUDE.md) grew from 247.7 kB to 265.7 kB (+7 %) between 12-11 and 12-19;
  - `squad/lead.md` grew from 36.7 kB to 38.9 kB;
  - `failure-classes.md` is 30 kB.

  rh7110-operator-rationale [#2257] says that in a two-role docs run "the lead's own reads of the playbook and its parts were the largest cost". No other note measures the lead's reading load.
- **Spawns per run.** These counts are from *Cost* text; the usage tables are another agent's.
  - Multi-spawn runs are common throughout. The spec author was spawned 5–8 times in 13 notes:
    - attribute-join-list-unwrap 7, layout-fix-part-writeback 8, empty-type-trivia-semicolon 8, rh7004-multiline-literal-fix 6;
    - chained-members-fix-order 5, kept-part-leading-comments 6, fmt-struct-031-conditional 5, unsup-type-name-trivia 7;
    - fix-scope-p9 5, shared-line-scope 6, attributed-accessor-list 5, attribute-list-interior-comment 4, attribute-list-line-breaks 4.
  - No note claims that spawn counts rose over time. The heaviest runs are spread over 12-08 to 12-18.
- **Lead session and context.** Lead spawn durations are 3–39 min:
  - declaration-head-joins 0:39:09, test-unused-usings-everywhere 0:14:38, attributed-accessor-list 0:12:28, attribute-list-line-breaks 0:11:43, attribute-list-interior-comment 0:10:28, wall-clock-time 0:18:00;
  - these figures exclude waits for roles.

  No note reports a compaction or a lead context problem. kept-part-leading-comments reports that the lead's scripted edits to `00-lead.md` failed silently twice.
- **Not growing: flaky validator re-runs.** They stopped after 12-12 (see 1.3).

### 1.3 Re-runs of the full test set (8 notes, 10 extra validator runs of ~16 min each)

`LongExpressionCostTests` failed its wall-clock bound under load, and `scripts/test.sh` then stopped at the first failing project, so later projects had no result:

- rh7103-instance-operators [#2188];
- rh3201-safe-fix-inputs [#2199];
- unused-codefix-resources [#2211];
- node-in-document-writeback [#2224];
- rh5113-fix-guards [#2222]: 3 validator runs, a VBCSCompiler at 170 % CPU;
- change-doc-edit-lane [#2259];
- rh3002-remaining-positions [#2249];
- work-folder-pointer-check [#2263]: 3 runs.

The causes given were the issue manager or other agents running in parallel, and a lingering compiler server. The timing bound was reworked by linear-cost-timing [#2261] (12-12), and no later note reports a flaky re-run.

The stop-at-first-failure behavior is still present: `scripts/test.sh` exits on the first failing project.

### 1.4 Other runtime sinks

- **Cost-test sizing.**
  - rh3002-analysis-time [#2190]: sizing passes on head and main of 20–40 min each, two re-sized after an audit.
  - rh5107-fix-through-formatter [#2255]: the validator, not the implementer, found a quadratic path, because the bound had narrow headroom.
  - unsup-type-name-trivia [#2278]: a CI-only failure under the coverage job, then a CI repair round.
- **Merges of `main` (11 notes).**
  - Before the audit or during the run: rh5419-fix-follows-formatter, default-accessibility-one-owner (2 merges), kept-part-leading-comments (4-file conflict, "the most expensive part after the first audit"), playground-visible-surface, fmt-struct-031-conditional, unsup-type-name-trivia, declaration-head-joins (2 merges, 6 conflicts), attribute-list-interior-comment.
  - After publishing: rh5107-fix-through-formatter, accessor-list-gap-unsupported, rh5404-nested-semicolon. These relied on CI instead of a second validator run.
- **Waiting on external events (4 notes).**
  - NU1903 advisory: rh3002-analysis-time waited for the Dependabot merge; rh3004-operand-parentheses was also blocked by it.
  - Account or weekly usage limits: rh3004-operand-parentheses, shared-line-scope.
  - Background time limit: declaration-head-joins.
- **Foreground shell limit.** param-typevar-list-placement asks the validator to run in the background from the start. Already done: `squad/roles/validator.md` says "When the default run can outlast one foreground shell call, run it in the background". That text has been in the file since at least 12-11.
- **Markdown-only diffs still run the full default set (15–20 min):** output-question-non-code, playground-visible-surface, special-cases-scope, deferred-register (17 min for a one-line compiled change), change-doc-edit-lane.

## 2. Cost — what the notes blame (roles named "most expensive" or "largest")

| Spawn named | Notes |
|---|---|
| Auditor (mostly the first audit) | ~45: almost every behavior run, plus gh-api-route, squad-intake-failure-classes, trivia-free-measurement, work-folder-pointer-check, wall-clock-time (4 spawns, about a third of requests). Small-diff cases: rh5114-shared-doc-comment-test (one-line diff, "costs more than the rest together"); playground-visible-surface (9-line Markdown, ~1.3M cache read at high effort) |
| Skeptic | ~35: largest in core-dead-code-removal, change-doc-work-pointers, playground-large-input-latency, linear-cost-timing, unused-codefix-resources, elastic-trivia-code-fixes. Often called worth it: attribute-placement-scope, rh5419-fix-follows-formatter, rh5113-fix-guards |
| Test implementer (first matrix) | ~25: largest in attribute-list-interior-comment, rh7004-multiline-literal-fix, declaration-head-joins, chained-members-fix-order, fix-column-from-formatter, rh7101-fix-type-shapes, unsup-type-name-trivia, fix-scope-p9, rh3004-brace-comment, enum-members-per-line, rh5108-parameter-list-layout. Sizes: ~250–320k context growth; 44M and 26M cache read in two runs |
| Repeated audits of one class | layout-fix-part-writeback (4 audits at 170–290k), rh3004-operand-parentheses, rh7501-blank-before-break, rh3002-remaining-positions (5 auditor passes, "roughly half the run's tokens"), empty-type-trivia-semicolon, shared-line-scope |
| Validator (as a cost, not only time) | unused-codefix-resources (the second run was the largest cost after the skeptic and the auditor) |
| Lead reads | rh7110-operator-rationale |
| Spec author | split-line-breaks-spec (84k); attribute-list-interior-comment (~220k, 23 min); attribute-list-line-breaks (draft rewritten after a wrong rare-shape decision) |

## 3. Roles and models (tiers per `.claude/agents/README.md`)

- **Validator (small tier, low effort).** No note blames the model. Its 16–21 min are test-run time.
  - It broke its role rule once: it started the line-count rows during the default run (rh2004-operator-public).
  - Its timing-log lines were missing in wall-clock-time and rh7101-fix-type-shapes.
- **Cleaner (medium tier, low effort), 4 notes:**
  - issue-2180-using-line-breaks [#2246]: given an extra item, it did only that item and skipped formatting and the Release build.
  - rh7101-fix-type-shapes [#2324]: a partial-class split copied usings and summary wholesale, causing two audit findings in two rounds.
  - test-unused-usings [#2326]: it did not set `SQUAD_ROLE`.
  - trivia-free-measurement [#2185]: it satisfied S4036 by PATH lookup, against the rule's intent.
- **Spec checker (medium tier):** two notes report that it ran concurrently with the cleaner and missed the cleaner's handover (fmt-struct-031-conditional, test-unused-usings-everywhere). No note questions the tier.
- **Auditor (large tier, high effort):** two notes ask for a lighter audit on tiny or Markdown diffs (rh5114-shared-doc-comment-test, playground-visible-surface).
- **Implementer (large tier, medium effort):**
  - it used `git stash` against the rule in 3 notes: rh2004-operator-public, rh3002-analysis-time, rh7004-multiline-literal-fix;
  - attribute-list-line-breaks: it builds only Debug, so a Release-only RH7103 error reached the next role.
- **Issue manager:** linear-cost-timing: it filed a candidate the lead had dropped. Running it in parallel with the validator caused timing flakes (rh3201-safe-fix-inputs, node-in-document-writeback).

## 4. Stops and questions

- **Totals.** 39 of 67 notes asked questions, ~138 rows: 102 output questions, 26 escalation 10, 5 other (escalations 4 and 9, a failure on `main`). Roughly 76 stops in total, with up to 6 in one run (layout-fix-part-writeback) and 4 in node-in-document-writeback, rh7004-multiline-literal-fix, rh3002-remaining-positions, and declaration-head-joins.
- **Answered as recommended: ~123 (89 %).** 13 not as recommended, and 2 deferred or implied (node-in-document-writeback #7, fix-column-from-formatter 7b).
  - 10 of the 13 are escalation 10. The maintainer declared a shape unsupported that the lead had recommended not to declare:
    - unsup-type-name-trivia [#2278] 5×;
    - declaration-head-joins [#2319] 3×.

    Other escalation-10 answers against the recommendation: shared-line-break-owner [#2182] (did not declare), attr-split-one-impl [#2168] (a counter-question).
  - The other three: rh5108-parameter-list-layout (a new rule C), node-in-document-writeback (a rule instead of an option), rh3002-remaining-positions (escalation 9; the maintainer kept what the lead would cut).
  - So the lead's escalation-10 recommendation is the weakest predictor.
- **Ask-backs and re-asks (6 notes):** attr-split-one-impl, rh5419-fix-follows-formatter, removed-break-judgment, rh5108-parameter-list-layout (a wrong "common code" premise), node-in-document-writeback (2 answers given as rules), unsup-type-name-trivia (answers widened in 3 steps, each re-running the spec author and the skeptic).
- **Questions the lead could have avoided or decided:**
  - an earlier answer was recorded only in an agent-footer comment, so it was asked again (2): rh2004-operator-public, enum-members-per-line;
  - neighbours missing from an earlier batch, costing an extra stop (3): layout-fix-part-writeback (questions 6–8), node-in-document-writeback, rh5108-parameter-list-layout;
  - an escalation 4 that the structural goal did not need (1): attr-split-one-impl.
- **Questions that should have been asked earlier:**
  - lead decisions later withdrawn and asked (5): sibling-braces-unicode-eol, fix-column-from-formatter (question 3), unsup-type-name-trivia (decision 9), rh5109-fix-follows-formatter (rule page, caught by the audit), removed-break-judgment (question 3, from the audit);
  - a rare-shape decision overturned by the skeptic before asking (1): attribute-list-line-breaks.
- **Rejected after publishing: 1.**
  - param-typevar-list-placement [#2329]: the lead decided a question of principle as a "rare shape" because no corpus file held it.
  - The maintainer rejected the PR and asked why it was not asked; four output questions followed.
  - The whole first pass was thrown away in substance.
- **"Rare shapes are the lead's" in use.** The lead decided without a stop in fix-scope-p9, shared-line-scope, rh5404-nested-semicolon, and attribute-list-interior-comment. Two of those notes are the misses above.
- **Maintainer said "no further questions"** in enum-members-per-line and rh3004-brace-comment.

## 5. Repairs and re-spawns

There were ~66 repair rounds in 44 of 67 notes, and 23 notes had none. Three runs used the maximum of 3: rh7004-multiline-literal-fix, declaration-head-joins, test-unused-usings-everywhere. There were also 18 architecture-finding passes in 10 notes: squad-intake-failure-classes, layout-fix-part-writeback, rh3004-operand-parentheses, rh7501-blank-before-break, empty-type-trivia-semicolon, rh3002-remaining-positions, rh5108-parameter-list-layout, shared-line-scope, wall-clock-time, attributed-accessor-list. A note counts in more than one group below.

| Cause | Notes |
|---|---|
| A class enumerated by shape or category instead of by cause, so each audit finds the next member | 16: layout-fix-part-writeback, rh3004-operand-parentheses, rh7501-blank-before-break, empty-type-trivia-semicolon, rh3002-remaining-positions, rh3005-swapped-operand-layout, shared-line-scope, attributed-accessor-list, attribute-join-list-unwrap, test-unused-usings-everywhere, squad-intake-failure-classes, wall-clock-time, rh3002-analysis-time, rh7004-multiline-literal-fix, kept-part-leading-comments, removed-break-judgment |
| Documentation-mode or trivia ownership (`///`, `/** */` moving to the next token) | 5: elastic-trivia-code-fixes, rh3004-brace-comment, empty-type-trivia-semicolon, rh7501-blank-before-break, kept-part-leading-comments |
| Spec or change-doc gaps found by the spec checker (missing `Decisions` entry or change doc, tag, wording) | ~13: attribute-join-list-unwrap, rh7501-blank-before-break, removed-break-judgment, rh7004-multiline-literal-fix, fix-column-from-formatter, rh3002-remaining-positions, declaration-head-joins, shared-line-scope, attribute-list-line-breaks, test-unused-usings-everywhere, output-question-non-code, playground-visible-surface, rh7101-fix-type-shapes |
| Missed copies or restatements (pointer files, private helper copies, one rule in several places) | 9: playground-visible-surface, special-cases-scope, deferred-register, default-accessibility-one-owner, rh3201-safe-fix-inputs, rh7501-blank-before-break, rh7101-fix-type-shapes, wall-clock-time, squad-intake-failure-classes |
| Weak or missing tests, stale test summaries | ~10: trivia-free-measurement, apply-fix-diagnostics-mode, issue-2180-using-line-breaks, rh3004-brace-comment, attribute-list-interior-comment, rh5113-fix-guards, removed-break-judgment, rh3005-swapped-operand-layout, fix-column-from-formatter, wall-clock-time |
| A regression the PR introduced, caught by the audit | 8: attr-split-one-impl, attribute-placement-scope, chained-members-fix-order, shared-line-break-owner (Fix All), rh7004-multiline-literal-fix, kept-part-leading-comments (merge), fix-scope-p9, declaration-head-joins (a guard removed on a wrong reachability claim) |
| Cost or timing tests | 3: rh3002-analysis-time, rh5107-fix-through-formatter, unsup-type-name-trivia (CI) |

Re-spawns outside repair rounds:

- **Fresh spec author because of context size or a cold cache:** 10 notes. attribute-join-list-unwrap, blank-line-after-directives, rh2004-operator-public, shared-line-break-owner, rh5419-fix-follows-formatter, node-in-document-writeback, chained-members-fix-order, kept-part-leading-comments, attributed-accessor-list, attribute-list-interior-comment.
- **Disputed tests needing another test-implementer pass:** 10 notes. rh7103-instance-operators, attribute-join-list-unwrap, shared-line-break-owner, rh7004-multiline-literal-fix, enum-members-per-line, accessor-list-gap-unsupported, attribute-list-line-breaks, rh3002-remaining-positions, fmt-struct-031-conditional, param-typevar-list-placement.
- **Lane widened mid-run, re-running the spec author:** 7 notes. rh3201-safe-fix-inputs, issue-2180-using-line-breaks, rh5107-fix-through-formatter, fix-scope-p9, change-doc-work-pointers, test-unused-usings-everywhere, param-typevar-list-placement.
- **Validator re-runs:** 8 notes; see 1.3.

## 6. Recurring suggestions (2+ notes) and their status

| # | Suggestion | Notes | Status |
|---|---|---|---|
| R1 | Let `scripts/test.sh` run every project and fail at the end | rh7103-instance-operators, unused-codefix-resources, change-doc-edit-lane, rh5113-fix-guards, work-folder-pointer-check (5) | **open**: `scripts/test.sh` still `exit`s on the first failing project |
| R2 | Avoid load flakes in cost tests: run the validator alone, not beside the issue manager; shut down build servers; retry | rh3201-safe-fix-inputs, node-in-document-writeback, rh5113-fix-guards, rh7103-instance-operators (4) | flake addressed by #2261 (linear-cost-timing), and no later re-run. No ordering or build-server rule is in `squad/` |
| R3 | A Markdown-only tooling diff runs only the architecture tests, not the full default set | output-question-non-code, playground-visible-surface, special-cases-scope (3) | **open**: `squad/lanes.md` has the tooling lane always run the validator; only the cleaner is skipped |
| R4 | Lead prompts carry `SQUAD_ROLE` and `REIHITSU_TIMING_LOG` (or the scripts derive them) | wall-clock-time, rh7101-fix-type-shapes, test-unused-usings, attribute-list-interior-comment (4) | **partly done** (`squad/README.md`, *Rules for every role*, tells the roles); `squad/lead.md` does not name them, and later notes still show gaps |
| R5 | Implementer or process editor sweeps (`rg`) for restatements of every rule it changes | playground-visible-surface, special-cases-scope, deferred-register (3); related: squad-intake-failure-classes, rh7101-fix-type-shapes | **open** for process text. `roles/implementer.md` sweeps only for private copies of a policy (FC-015) |
| R6 | State a requirement or refusal by its cause, or by the compiler result, or after the formatter's joins, from the first draft | attribute-join-list-unwrap, rh3004-operand-parentheses, removed-break-judgment, rh7501-blank-before-break, rh3005-swapped-operand-layout, rh3002-remaining-positions, attributed-accessor-list, shared-line-scope (8) | not checked line by line; `squad/findings.md` has an architecture-finding rule. The first-draft wording rule for the spec author is the open part |
| R7 | New failure-class matrix axes: missing-token position, move/join, gap trivia in both tokens and both documentation modes, moved code inside a string, conditional boundary inside the declaration, input without a line break | attribute-placement-scope, layout-fix-part-writeback, elastic-trivia-code-fixes, empty-type-trivia-semicolon, rh7004-multiline-literal-fix, fmt-struct-031-conditional, rh3004-brace-comment, enum-members-per-line (8) | documentation mode is done (`failure-classes.md` FC-040); others not checked |
| R8 | Check an output question's premise, neighbours, and completeness before sending: measure every rule, build neighbour lists from runs, check the predicted output, run `--diagnostics-only` before saying "common" | layout-fix-part-writeback, rh5419-fix-follows-formatter, node-in-document-writeback, rh5109-fix-follows-formatter, rh5108-parameter-list-layout, unsup-type-name-trivia (6) | open (not found as a rule) |
| R9 | Rare-shape judgment: search `sdd/changes/` first; exclude cases that contradict a requirement's main statement or that the issue marks as a question; measure before deciding | attribute-list-line-breaks, param-typevar-list-placement, unsup-type-name-trivia, rh5404-nested-semicolon, accessor-list-gap-unsupported (5) | **open**: `squad/maintainer.md` *Rare shapes* relies on the follow-up filter only |
| R10 | Never use `git stash`; name the worktree route at the "before" run | rh2004-operator-public, rh3002-analysis-time, rh7004-multiline-literal-fix (3) | rule exists (`squad/README.md`, `squad/lead.md`); not repeated in `roles/implementer.md` at the before-run |
| R11 | Run the cleaner and the spec checker in separate turns | fmt-struct-031-conditional, test-unused-usings-everywhere (2) | `squad/lead.md` says "in order", but nothing forbids one turn |
| R12 | A maintainer answer recorded with an agent footer forces a re-ask; give coordinator rounds a valid record form | rh2004-operator-public, enum-members-per-line (2) | open; `sdd/policy.md` still treats footer comments as agent text |
| R13 | Lead prompts (repair or implementer) must not name the fix | empty-type-trivia-semicolon, declaration-head-joins (2); related: attribute-list-interior-comment (spec author) | done in general (`squad/lead.md`: a prompt "never carries your own idea of the fix"); no repair-prompt template |
| R14 | Claim the wider lane at intake: an issue that names an output question, a wrong `Lane:` line, removals labelled tooling | rh3201-safe-fix-inputs, core-dead-code-removal, work-folder-pointer-check, fix-scope-p9 (4) | open |
| R15 | `apply-fix.sh` needs a Fix All mode or diagnostic-by-position | shared-line-break-owner, chained-members-fix-order (2) | **open**: `scripts/README.md` lists only single fixes and `--diagnostics-only` |
| R16 | Stop hooks that ask to commit or push mid-stage | gh-api-route, squad-intake-failure-classes (2) | not in process files |
| R17 | Search existing tests by construct or input shape, not only by tag or name | attribute-join-list-unwrap, accessor-list-gap-unsupported, sibling-braces-unicode-eol (3) | `squad/coverage-first.md` is 3 lines; not checked further |
| R18 | Spec author or skeptic runs `format.sh` and quotes the CLI's result before claiming agreement | blank-line-after-directives, rh3004-brace-comment (2) | open |
| R19 | Cost tests report headroom and match CI's coverage job | rh5107-fix-through-formatter, unsup-type-name-trivia, rh3002-analysis-time (3) | partly: FC-046 text in `failure-classes.md` asks for a wide margin "also on a loaded or instrumented machine" |
| R20 | The tooling lane may run the spec author for a process change doc | gh-api-route (squad-intake-failure-classes did it) | **open**: `squad/lanes.md` tooling row has no spec author |

### Notable single suggestions about runtime

- param-typevar-list-placement: run the validator's default set in the background from the start. Already done (`squad/roles/validator.md`).
- rh5114-shared-doc-comment-test: a lighter audit for proven-equivalent one-line refactors. The full failure-class sweep cost more than the rest of the run.
- attribute-list-line-breaks: the implementer should end with a Release build, to catch Release-only analyzer errors one stage earlier.
- declaration-head-joins: a post-audit doc fix should run `scripts/test.sh --project architecture`, because `verify-text-only.sh` cannot see doc–test coupling. Otherwise a repair round follows.
- rh5113-fix-guards: run `dotnet build-server shutdown` before the validator's run.
- kept-part-leading-comments: a helper or check for appending decision rows to `00-lead.md`.
- rh3002-analysis-time: the skeptic should check whether each mechanism of a cost issue can be made linear before tests are written. Five cost cells were written and then removed.
- wall-clock-time: for numeric tooling output, the test implementer should pin edge cases up front, to save audit rounds.
- No note proposes dropping the implementer's own full-suite run, even though it duplicates the validator's (see 1.1).
