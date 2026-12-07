# Lead — squad-intake-failure-classes

| | |
|---|---|
| Issues | thoenissen/Reihitsu#2157 (`agent-filed`), thoenissen/Reihitsu#2158 (`agent-filed`) |
| Slug | `squad-intake-failure-classes` |
| Branch | `claude/squad-2157-2158-hwg40p` (designated by the session) |
| Draft PR | thoenissen/Reihitsu#2162 |
| Lane | tooling |

## Lane and reason

- #2157 changes `squad/lead.md`, `squad/maintainer.md`, `sdd/asking-the-maintainer.md`, and three role files — all tooling paths. Lane: tooling.
- #2158 changes `squad/failure-classes.md` (and possibly `squad/roles/skeptic.md`, `squad/roles/test-implementer.md`) — tooling paths. Lane: tooling.
- Both share one mechanism (the squad's process files, from the run notes evaluated with #1982), so one run; no split proposed.

## Roles

- Spec author: runs once, **only for the process change doc** (`squad/notes/README.md` requires a process change doc under `sdd/changes/` for every rule drawn from run notes; the tooling lane's table names no writer for it). See decision 1.
- Skeptic: skipped (tooling lane).
- Test implementer: skipped — no tool with tests changes; the diff is Markdown under `squad/` and `sdd/`.
- Implementer: writes the process-file edits.
- Cleaner: skipped — no C# or build file changes.
- Spec checker, auditor, validator: run.
- Issue manager: only if follow-up candidates appear.

## Maintainer's clarifications

- Both issues carry one comment under the maintainer's account with the agent footer (agent text, not a binding clarification): milestone 1.8.0; the squad tooling issues run one at a time because they all edit `squad/lead.md` and the role files, in the order #2156, then #2157 with #2158, then #2159. #2156 is closed (merged as #2161).

## Constraints every role must know

- `squad/notes/README.md`, *Never referenced*: no file outside `squad/notes/` may name a run note. The issues cite run slugs (for example `rh3004-static-lambda`) as evidence; those slugs must not appear in any process file or the change doc. The change doc states the reasons itself. `SquadNoteReferenceTests` enforces this.
- Both issues are `agent-filed`: their goals are proposals. A goal that turns out not to make sense is reported in the handover; the lead decides.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | Who writes the process change doc the notes rule requires? | Spawn the spec author first, for the change doc only, outside the tooling lane's table | `squad/notes/README.md` requires it; the previous tooling run (#2161) only found this at its audit | Process files only | (spec author's commit) |
| 2 | Lane | Run test implementer and cleaner? | Skip both | No tool with tests and no C# or build file changes | Process files only | – |
| 3 | Start | Split the batch? | No | Both are squad process text drawn from the same run-note evaluation; the coordinator ordered them as one run | – | – |
| 4 | Spec author | #2157 intake: goal already holds | Take the spec author's version: tests-only run that closes the issue only for requested behavior that already holds; a bug that does not reproduce keeps the *Not reproduced* handling (Refs, escalation 4), moved to intake; "already answered by a change doc" asks the maintainer whether to close, naming the doc | The issue's version conflicts with `sdd/policy.md` *Issue intake* and lead.md *Not reproduced*; agent-filed goal adjusted | Process files only | 34b3215 |
| 5 | Spec author | #2157 follow-up cases of an answered pattern | Take the spec author's version: a case follows the pattern only when the reason in the maintainer's answer gives exactly one output; recorded where the answer is recorded, plus a *Decisions taken* row, and listed in the PR as input/output code blocks (no table); auditor check 10 counts it as covered; adjust lead.md s5/Never, maintainer.md, asking-the-maintainer.md, auditor.md, sdd/README.md as needed | Keeps `sdd/README.md` *Open questions* and auditor check 10 consistent; the PR names this as a decision the maintainer could overrule, since the issue's "maintainer accepted" is agent text | It narrows what reaches the maintainer but changes no product output; named in Review notes | 34b3215 |
| 6 | Spec author | #2157 adjacent fix | Fix the last sentence of `sdd/asking-the-maintainer.md` (decisions recorded in 00-lead and the note, not the PR) | Small, in a file the run changes, already wrong | Process text | (implementer) |
| 7 | Spec author | #2157 role-file lines | Take the proposed wordings: validator line without the 10-minute figure; test-implementer line drops no required catalog cell; implementer line points to `sdd/README.md` *Code owners* | Avoid tool-specific numbers and restated rules | Process text | (implementer) |
| 8 | Spec author | #2158 placement | Two new classes FC-045 (converted vs declared type) and FC-046 (cost on the analyzer path, incl. time-bounded test sizing); anchor-token matrix under FC-013/FC-015; directive-in-moved-span matrix under FC-004/FC-020; no new trigger in skeptic/test-implementer role files | Fits the catalog's existing classes | Process text | (implementer) |
| 9 | Spec author | Accept the change doc | Accepted; spec author sets `Status: Accepted` | No visible output change, no skeptic in lane | – | bfd0230 |
| 10 | Implementer | Who writes the characterization test when a bug does not show at intake | Keep the implementer's version: the test implementer runs first for the reproduction; `not reproduced` then triggers *Not reproduced* | No test exists at intake otherwise | Process text | 03343b5; 03d76da |
| 11 | Implementer | Escalation number for the intake close-the-issue questions | Extend escalation 4, no eleventh | Same kind of question (premise does not hold) | Process text | 03343b5; 03d76da |
| 12 | Implementer | Section 1 step 4 picks lanes before the claim, intake runs after it | Add one line to section 1 step 4: the lane picked there is provisional; an intake result that changes it is handled by section 3 (widening, or a split asked as escalation 8) | Removes the ordering contradiction cheaply | Process text | c7dea58 |
| 13 | Implementer | `sdd/README.md` has no *Code owners* section | Keep the link to `#spec-format`; the change doc and decision 7 are corrected to name *Spec format* | Section name was wrong | Process text | 03d76da |
| 14 | Implementer | Where the answered-pattern rule's one statement lives | `maintainer.md` (defines "in question", read by auditor check 10); `lead.md` section 5 points there. Overrides the file named in decision 5 | One statement where the definition lives | Process text | 03343b5; 03d76da |
| 16 | Spec author | Reasons of decisions 10, 11 also under the change doc's *Decisions* | Keep | Each departure from the issue text keeps its reason | Process text | 03d76da |
| 17 | Spec checker | Repair round 1 routing (2 low findings) | Both to the spec author in one worklist (continued once, small): change doc names the adjacent fix in `sdd/asking-the-maintainer.md`; `sdd/README.md` line 115 names the section outright | `sdd/README.md` is text, within the spec author's paths; one agent for the whole worklist | Process text | 10722f7 |
| 15 | Implementer | Continue or fresh | Implementer continued once (warm, 98k); spec author fresh for the amendment (cold, 72k) | Usage table in lead.md section 4 | – | – |
| 18 | Auditor | Repair round 2 worklist (07-auditor.md, 10 findings + 5 lead notes) | All 10 findings stay (PR-introduced). Implementer (fresh): #1–#5, #7–#10, and lead notes 1, 2, 4, 5. Spec author (fresh, after the implementer): #6 and any change-doc amendment the repair needs. Lead note 3 (what FC-045/FC-046 prevent) goes into the PR body | All in the run's own text | Process text | 44ddb8e |
| 19 | Auditor | #1 intake gaps | The intake check runs only where a repository script runs the issue's input; otherwise (a rule without a code fix, for instance) the premise check stays with the skeptic as before. A spec, docs, or tooling issue whose goal already holds on `main` is asked as a close question (escalation 4) | No new script; keep intake cheap | Process text | 44ddb8e |
| 20 | Auditor | #2 test implementer at intake | The intake pass writes only the reproduction and needs no skeptic handover; after it reproduces, the lane runs in its normal order (skeptic, then the test implementer for the matrix); `test-implementer.md` *Inputs* says so | Keeps the existing matrix step behind the skeptic | Process text | 44ddb8e |
| 21 | Auditor | #3 architecture finding: when an output question is resolved is stated in four places | Change the structure in this run: `squad/maintainer.md` holds the one statement; spec-checker check 6 and auditor check 10 point to it instead of restating | The narrow fix would add a fourth copy; stays within files the run changes plus their counterpart (`spec-checker.md`) | Process text | 44ddb8e |
| 22 | Auditor | Lead note 5: catalog's Origin *audits* names former gates | Adjacent fix, one line | Pre-existing, small, in a file the run changes | Process text | 44ddb8e |
| 23 | Implementer (repair 2) | Lead note 1 needs closing a draft PR: extend the `squad/github.md` PR row with `-f state=closed` | Keep | REST PATCH on the pull request closes it; no branch deletion; one row in the file that lists the calls | Process text | 44ddb8e |
| 24 | Implementer (repair 2) | Open points: other typeless expressions in FC-045; general cell rule vs cost cells | Keep as written: the cost matrix states its own cell rule (round 1); the two examples suffice for an open "none" axis | Further cells are not needed for the matrix's purpose | Process text | – |
| 25 | Auditor (11) | #11 repeats #10 (directive matrix vs RH7309) — architecture finding | Refuse by the cause: the matrix covers only the fixes the shared ordering spec governs; a fix whose own spec states its directive refusals (RH7309: RH7309-005..007) takes its cells from that spec, named in one line, not as matrix cells | Repeated class; an enumeration missed a member again | Process text | d3c3c2c |
| 26 | Auditor (11) | #12 repeats #1 (intake gate wording) — architecture finding | One wording for the gate everywhere: a script runs the input, or the goal is spec, documentation, or tooling text read on `main`; the no-check case is only an input no script runs, whose lane runs a skeptic | Removes the premise-without-owner gap | Process text | d3c3c2c |
| 27 | Auditor (11) | #13 repeats #7 (FC-045 row vs boundary cell) — architecture finding | Row says the types differ at an implicit conversion other than identity; the identity cell stays the boundary | Row and matrix agree | Process text | d3c3c2c |
| 28 | Auditor (11) | Hints: close paragraph vs *Not reproduced*; implementer step 5 "checks both" | Fix both: the close-and-drop paragraph excludes *Not reproduced*, which keeps its characterization test and `Refs`; step 5 states only what the architecture run checks | Cheap, in the run's own text | Process text | d3c3c2c |
| 29 | Auditor (11) | Round accounting | Decisions 25–27 are architecture-finding repairs, not a repair round (`findings.md`); rounds used: 2 of 3 | – | – | – |
| 30 | Implementer (12) | Gate also names "the wording of a diagnostic or code fix" as a text goal | Keep | The wording lane runs no skeptic; without it the premise has no owner, the gap of #12 | Process text | d3c3c2c |
| 31 | Auditor (15) | #14 repeats #13/#7: the FC-045 "types differ/agree" line is stated in three places and drifted three times — architecture finding | One statement: the matrix in `squad/failure-classes.md` holds the boundary (type equality, identity conversions included); the FC-045 row only names the failure and points to the matrix; the change doc does likewise | Refuse by the cause: remove the copies instead of rewording them | Process text | e318e7b |
| 32 | Auditor (15) | Hint: RH7309 pointer wider than needed | Narrow to RH7309-005 in the catalog and the change doc | Cheap, exact | Process text | e318e7b |

## Follow-up candidates

None yet.

## Worklist

- [x] Claim (draft PR #2162), prepare.
- [x] Spec author: process change doc → `01-spec-author.md` (34b3215, fd2a68d).
- [x] Spec author: status-only follow-up → Accepted (bfd0230).
- [x] Implementer → `02-implementer.md` (03343b5, 49488a5).
- [x] Implementer follow-up: decision 12 (c7dea58, 9d04e2f).
- [x] Spec author (fresh): change doc amendment (03d76da, 61d4788).
- [ ] Spec checker, auditor (audited SHA), validator.
- [ ] Note, delete `sdd/work/`, trigger commit, PR body, ready for review, watch CI.

- [x] Spec checker → `04-spec-checker.md` (073e877): 2 low findings.
- [x] Repair round 1: spec author → `05-spec-author.md` (10722f7, b960549).
- [x] Fresh spec checker on the repair → `06-spec-checker.md`: consistent.
- [x] Before the auditor: main not ahead, build green.

- [x] Auditor → `07-auditor.md` (4c221b4) on 41221ca: findings (6 medium, 4 low).
- [ ] Repair round 2: implementer → `08-implementer.md`; spec author → `09-spec-author.md`; spec checker; auditor on the repair.

Spec author repair 2: c025518, 181090d.

Spec checker repair 2: 926604b, one low finding (change doc), fixed by the spec author in bbdefc4, ee2d2ed (continued once). The auditor of the repair covers that fix; no further spec check.

Auditor on repair 2: `11-auditor.md` (85dad97): #1–#10 closed; three new findings repeating earlier classes → architecture findings, decisions 25–29.

Implementer: d3c3c2c, 0414b75.

Spec author: eaa7f60, b973de2.

Spec checker: `14-spec-checker.md` (a7c16f2): consistent.

Auditor: `15-auditor.md` (3052161): #11–#13 closed; #14 repeats #13 → architecture finding, decisions 31–32.

Implementer: e318e7b, 3c94c04.

Spec author: 202c5a0, 532a20b.

Spec checker `18-spec-checker.md` (21c77a3): consistent. Auditor `19-auditor.md` (6a70173): pass. **Audited SHA: f4024c8661c30c8bd8e950bfddee9665afb0fd72.** PR body must point to the FC-045 matrix, not restate the boundary.

Next step: validator → `20-validator.md`; then publish (section 8).
