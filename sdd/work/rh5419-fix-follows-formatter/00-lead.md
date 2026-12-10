# Lead — rh5419-fix-follows-formatter

- Issue: thoenissen/Reihitsu#2141 — RH5419: the code fix joins an indexer parameter list only where the formatter does. Labels: enhancement, analyzer, `agent-filed` (goals are proposals).
- Branch: `claude/optimistic-galileo-jiyjew` (designated by the session). Draft PR: thoenissen/Reihitsu#2198.
- Slug: `rh5419-fix-follows-formatter`.
- Lane: **behavior-change**. Reason: the issue asks to change what the RH5419 code fix offers (withhold it for a parameter list the formatter keeps split) — a change of shipped behavior that needs a change doc.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; none skipped. Issue manager before publishing if follow-up candidates exist.

## Intake check

Ran `scripts/apply-fix.sh RH5419` on the issue's input (fixture in `/tmp/intake2141`): the fix is offered and joins the whole list including the parameter that spans lines — `int this[int a, int b = 1 + 2] => a;`. `scripts/format.sh` on the same input keeps the list one parameter per line (`int b = 1` / `+ 2`). The goal does not hold yet; the run goes on.

## Maintainer clarifications

- Issue comment (triage 2026-12-07, carries the agent footer, so agent text recording a triage outcome): milestone 1.8.0, own run, direction "code-fix layout follows the formatter". Treated as a proposal for option A; the visible output change is still asked as an output question before the test implementer.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Change RH5419-003/004 in place or retire and re-ID | Change in place | Same requirements, narrowed fix boundary; no ID churn | Internal: requirement IDs | a4d691c |
| 2 | spec author | Keep a separate comment/directive/disabled-text guard or fold it into "a list the formatter keeps (FMT-BREAK-058)" | Fold it in | One boundary, owned by the formatter; every input it covered keeps its outcome | Internal: spec wording; outputs for those inputs unchanged | a4d691c |
| 3 | spec author | Re-offer the issue's option "move the formatter's boundary" | Not offered | The maintainer already decided the formatter boundary in sdd/changes/2026-12/indexer-parameter-list-join.md | Nothing changes for the formatter | a4d691c |

## Follow-up candidates

(none yet)

## Worklist / next step

- Done: spec author (01), change doc written, one output question (fix withheld for a parameter spanning lines). Lane check confirmed.
- Next: skeptic (02), then the output-question batch before the test implementer.
