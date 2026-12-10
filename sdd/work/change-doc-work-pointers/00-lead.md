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

Docs (text only): the change edits only change-doc text under `sdd/changes/`. Roles: spec author (writes the text), spec checker; validator only if a compiled file changes (none expected). Skipped: skeptic, test implementer, implementer, cleaner, auditor — not run in the docs lane. Output questions: none expected (change-doc text is internal).

## Maintainer answers

(none)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | The issue's "Done when" requires the grep to find only descriptive text, but three more change docs carry pointers to deleted `sdd/work/` handovers, contrary to the issue's premise | Take the three pointers into the run as an adjacent fix: each change doc keeps the facts it points at instead of the path, so the issue's second "Done when" item holds | Same defect, same files kind, a few lines each, docs lane still admits it; the issue's own goal requires it | Change-doc text only; no formatter, diagnostic, code-fix, rule-page, or CLI output changes | — |

## Follow-up candidates

(none)

## Worklist / next step

- Next: spec author (01).
