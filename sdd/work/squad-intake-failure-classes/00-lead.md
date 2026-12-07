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

Next step: auditor → `07-auditor.md`.
