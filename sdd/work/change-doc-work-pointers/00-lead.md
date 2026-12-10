# Lead — change-doc-work-pointers

- Issue: thoenissen/Reihitsu#1772 — `agent-filed` (goals are proposals). Milestone 1.8.0. No comments.
- Slug: `change-doc-work-pointers`
- Branch: `claude/squad-1772-eszstx` (session-designated); draft PR #2215
- Base at claim: `29cc7289901d2a032ab268ec7ecadc47e109711d`

## Intake check

Text goal, read on `main` (29cc728): not yet holding. `sdd/changes/2026-11/comma-behind-comment-unsupported.md:102` still points at `sdd/work/comma-comment-layout/04-skeptic.md`, §1. `grep -rn "sdd/work/" sdd/changes sdd/specs` also finds, besides the descriptive sentences of `sdd/changes/2026-10/introduce-sdd.md`, three further pointers to deleted handovers that the issue did not list:

- `sdd/changes/2026-11/ordering-move-refuses-conditional-groups.md:230`
- `sdd/changes/2026-11/raw-string-tab-indentation.md:335`
- `sdd/changes/2026-11/ordering-move-warning-nullable-pairs.md:214`

## Lane

Claimed docs, widened to behavior-change (decision 2). Original reason: the change edits only change-doc text under `sdd/changes/`. Roles: spec author (writes the text), spec checker; validator only if a compiled file changes (none expected). Skipped: skeptic, test implementer, implementer, cleaner, auditor — not run in the docs lane. Output questions: none expected (change-doc text is internal).

## Maintainer answers

(none)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | The issue's "Done when" requires the grep to find only descriptive text, but three more change docs carry pointers to deleted `sdd/work/` handovers, contrary to the issue's premise | Take the three pointers into the run as an adjacent fix: each change doc keeps the facts it points at instead of the path, so the issue's second "Done when" item holds | Same defect, same files kind, a few lines each, docs lane still admits it; the issue's own goal requires it | Change-doc text only; no formatter, diagnostic, code-fix, rule-page, or CLI output changes | 083ff78 |
| 2 | After spec author | `scripts/lane-check.sh docs --head worktree` reports a mismatch: every path under `sdd/changes/**` is a change doc, and a change doc alone needs `behavior-change` | Widen the lane to behavior-change (the narrowest lane the check admits) | Lane-check rule; the text-only proof passes, so no compiled file changed | Change-doc text only | 083ff78 |
| 3 | After spec author | Which roles the widened lane runs | Run the skeptic (fresh, to challenge the restored facts against their sources) and the spec checker. Skip the test implementer and implementer (no behavior changes, nothing to test or build; the text-only proof passes), the cleaner (no C# or build file changed, as in the tooling lane's rule), the auditor and the validator (no compiled file changed; the spec checker verifies the change-doc text against its sources) | The widening is a path-classification consequence, not a change of behavior | Change-doc text only | e1a1c1b |
| 4 | After skeptic | `region-column-nested-rows.md:735` points at "(handover 05, output question 1)" of a deleted work folder (PR #1995's run), and that answer is recorded nowhere else | Take it in as an adjacent fix, like decision 1; adjust the issue's grep goal to "no change doc or spec points at a file of a deleted work folder" (`agent-filed` goal) | Same defect, a few lines, docs text | Change-doc text only | e1a1c1b |
| 5 | After skeptic | Skeptic findings 2–4 (wrong question counts in the two ordering docs; missing "every comma token" scope in the comma paragraph; "measured" wording also covering facts read from code) | Accept all three; route with finding 1 to a fresh spec author as one worklist | They correct the restored record against its sources | Change-doc text only | e1a1c1b |

## Follow-up candidates

- The lane check classifies every edit under `sdd/changes/**` as a change doc, so a text-only correction of an existing change doc (no behavior change) cannot pass the docs lane and must claim behavior-change. Named by `01-spec-author.md` (lane-check output); observed by the lead.
- A check that flags pointers into `sdd/work/<slug>/` and "handover <nn>" references in `sdd/changes` and `sdd/specs` before the work folder is deleted (at the publishing step or as an architecture test). Named by `02-skeptic.md`.

## Worklist / next step

- Done: spec author (01, 083ff78), verdict: lane mismatch, text written.
- Done: skeptic (02, f9dc6d9), verdict: proceed with findings.
- Done: spec author (03, e1a1c1b): findings 1–4 carried out, two further "lead note" pointers in region-column-nested-rows.md removed; lane check confirmed, text-only proof PASS.
- Done: spec checker (04, c819f57): consistent, no findings. Lane check on head c819f57: confirmed behavior-change. origin/main unchanged (29cc728). Final checked SHA: c819f57.
- Next: issue manager (05) for the two follow-up candidates, then note, delete sdd/work, trigger, publish.
