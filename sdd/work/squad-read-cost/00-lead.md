# Lead — squad-read-cost

- Issues (prompt order): thoenissen/Reihitsu#2005, thoenissen/Reihitsu#2007, thoenissen/Reihitsu#2008 — all three `agent-filed` (goals are proposals).
- thoenissen/Reihitsu#2006 was named in the prompt but split off into its own run in another session by the maintainer (see Maintainer answers); it is not part of this run.
- Slug: `squad-read-cost`
- Branch: `claude/cool-ritchie-qr6913` (session-designated). Draft PR: #2010.
- Lane: **tooling**. Reason: every issue changes `AGENTS.md`, `CLAUDE.md`, `squad/**`, `.claude/**` (tooling paths by the lane-check table), plus text under `sdd/` and, for #2005, the architecture test `PhaseOwnershipDocumentationTests` (test path). #2005: moves sections out of `AGENTS.md` into docs and updates links and required reads — tooling. #2007: splits `squad/README.md` into a core and parts, updates role-file reads — tooling. #2008: adds failure-class matrices and role-file steps under `squad/` — tooling.
- Roles run: test implementer (the moved phase-ownership table has a test that reads it), implementer, cleaner, spec checker, auditor, validator. Skipped: spec author and skeptic (the tooling lane runs neither).
- Order inside the run: #2005 before #2007 (#2007 asks to land after #2005, both change the same required reads); #2008 edits the same role files.

## Maintainer answers

1. Escalation 8 (batch size/mechanism): maintainer chose to split — #2005, #2007, #2008 in one run (this one); #2006 alone in a separate run, which the maintainer started in another session.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Test implementer | New home of the formatter phase-ownership table | `sdd/formatter-architecture.md` (constant `OwnershipMapFile`), not `sdd/specs/formatter/architecture.md` | Every `*.md` under `sdd/specs/` is treated as a spec by `SpecCatalog`; the issue's path was an example | Internal doc location | 31c35d8 |
| 2 | Test implementer | Size test for `AGENTS.md` / squad core | No test and no follow-up; size measured with `wc -c` at audit | The issues' targets are approximate; a test would turn an estimate into a rule | Internal tooling | 31c35d8 |
| 3 | Test implementer | #2008 tests | None | No test reads the files it changes | Internal | 31c35d8 |
| 4 | Implementer | #2005 Key conventions split | Keep the short, always-needed bullets in `AGENTS.md`; move only the rule-page and formatter conventions | Issue allows "stay if short"; target reached (10,958 chars) | Instruction text only | 3fb446f |
| 5 | Implementer | #2005 `.claude/skills/**` | Nothing to change; the path does not exist | Fact | Internal | 3fb446f |
| 6 | Implementer | #2007 readers of `findings.md`/`repairs.md` | Wider reader list than the issue's examples | Those roles act on the parts | Internal | cd75663 |
| 7 | Implementer | #2008 refuse-at-repeat home | Condition in `failure-classes.md`, rule stays in `squad/findings.md` | One home per rule | Internal | dbdaf74 |
| 8 | Implementer | #2008 compiling examples | Spec author uses existing scripts; unbuilt examples marked "parsed only"; a compile script becomes a follow-up | No script compiles a fixture today; building one is out of the issue's scope | Internal | dbdaf74 |
| 9 | Implementer | #2008 skeptic timing | Skeptic marks shape questions `shape` for the next batch; spec author raises them before the full draft | Issue rules out changing role order | Internal | dbdaf74 |
| 10 | Spec checker | Stale anchor in `squad/notes/README.md` missed by `MarkdownLinkTests` (it skips `squad/notes/`) | Repair round 1: test implementer makes the link test also scan `squad/notes/README.md` (the permanent template; dated notes stay skipped), then the implementer fixes the link | Same requirement (every link resolves); the class is any link in the permanent notes README | Internal | (repair) |
| 11 | Auditor (09) | Architecture findings #2, #4, #10 (one rule stated in several places) | Change the structure in this run: #2 one home per assembly description; #4 one shared helper for temporary Markdown folders used by the three architecture tests; #10 the catalog points to `squad/findings.md` instead of restating the trigger | PR-introduced copies inside the components the run changes; small, no new production type | Internal docs and tests | (repair 2) |
| 12 | Auditor (09) | #3 moved agent instructions now classify as text | Classify `sdd/policy.md`, `sdd/asking-the-maintainer.md`, `sdd/formatter-architecture.md` as tooling in `LaneClassifier` and the `scripts/README.md` table, with test rows | Keeps the review level these rules had in `AGENTS.md`; the move must not change what a later edit costs in review | Internal tooling | (repair 2) |
| 13 | Auditor (09) | #9 process change doc | Spec author writes one process change doc (`Affected requirements: none — process change`) for the run, as `squad/notes/README.md` requires | #2008 turns run-note patterns into rules | Internal | (repair 2) |
| 14 | Auditor (09) | #1, #5, #6, #7, #8, #11, #12, #13 | Repair in this round (owners: test implementer #5; implementer the rest) | Same requirement / PR-introduced | Internal | (repair 2) |
| 15 | Spec author (12) | Scope of the process change doc; accept it | Accepted, covering #2008 only; decision 12 not listed | `squad/notes/README.md` requires one only for rules from notes; #2005/#2007 move text without changing meaning | No visible output change listed | 0757cb4 |
| 16 | Auditor (15) | #14 (repeats #7's class): `AGENTS.md:3` still says every agent-independent rule belongs in `AGENTS.md` | Architecture finding decided as a text cleanup: spec author makes the statement of where rules belong name the conditional reads too; proven text-only, no further audit | One sentence; the class has no other member (`git grep`) | Instruction text only | (cleanup) |
| 17 | Auditor (15) hint | Bug-fix run that renames a formatter guard and updates `sdd/formatter-architecture.md` fits no lane | Accept | Same as on `main` while the map was in `AGENTS.md`; decision 12 intends that | Internal | 6ea0b00 |

## Follow-up candidates

- A script or `apply-fix.sh` mode that compiles a fixture and prints its compiler errors, so the spec author can fully check examples of unbuilt changes (02-implementer).
- A test tying the `sdd/` agent-instruction files that `LaneClassifier` lists as tooling to the files `AGENTS.md` names under *Reads tied to conditions*, so a further moved file is not classified as text (15-auditor hint).

## State

- Last step finished: test implementer (01, 31c35d8; 3 tests red by design until the table moves; new `MarkdownLinkTests`). Lane check: confirmed tooling.
- Implementer done (02, 3fb446f/cd75663/dbdaf74/9965a83), lane confirmed tooling.
- Cleaner clean (03, 4c3fedd).
- Spec checker: 1 finding (04, 5b97ff5). Repair round 1 started.
- Repair round 1: 05 test impl (5b9e174), 06 implementer (bdfeedb), 07 cleaner clean (b08f4de).
- Spec checker repair: consistent (08, cb377c2). main 6bb4a8a, build green.
- Auditor (09, 49c2301) on cb377c2: 13 findings (7 medium, 6 low). Repair round 2 started (decisions 11–14).
- Repair 2: 10 test impl (ce2e3e4), 11 implementer (6ea0b00), 12 spec author (0757cb4, status follow-up).
- Repair 2: 13 cleaner clean (d9130b5), 14 spec checker consistent (aa91850).
- Auditor repair 2 (15, f383b12): pass, text cleanup. Audited SHA: 87c1271.
- Cleanup #14 done (16, b0db136); TEXT-ONLY PROOF: PASS base=87c1271. Text-proven head for the final diff check: b0db136 (no compiled change since 87c1271).
- Validator pass (17, aa9beb9).
- Issue manager: #2011, #2012 (18, 1f00f30).
- Next: usage + note, publish.
