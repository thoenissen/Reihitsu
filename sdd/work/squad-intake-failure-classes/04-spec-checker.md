Role: spec checker
Commit: 8d9b135
Verdict: findings

No intended fix, suspected cause, or hoped-for verdict was in my prompt. Architecture check run: `SquadNoteReference` filter, Passed 8/8 (the diff touches no `sdd/specs/`, so the full architecture run is not required).

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/changes/2026-12/squad-intake-and-failure-class-matrices.md` (What) vs `sdd/asking-the-maintainer.md` last sentence | The diff rewrites the last sentence of `asking-the-maintainer.md` (decisions go under *Decisions taken* in `00-lead.md`, not the PR; decision 6 of `00-lead.md`). The change doc names that file only for *A new rule is confirmed*; it lists no change there. The lead must name this adjacent fix in the PR Summary, or the change doc should state it. Low. | spec author |
| 2 | 2 | `sdd/README.md` line 115 | "as that section defines it" follows the `squad/maintainer.md#what-reaches-the-maintainer` link, but the sentence before it ends with a different link and reads as if "that section" were *Output questions*. Name the section (`squad/maintainer.md`, *What reaches the maintainer*). Low. | implementer |

## Checked
1. Change doc exactly when required: ok. A process change doc is needed (`squad/notes/README.md`). It has `Visible output changes` (None), no task list, and Status `Accepted`. No output answers are needed.
2. Specs match the diff: findings 1 and 2. Every other change in the diff (intake check, answered pattern, three role lines, FC-045, FC-046, four matrices) is stated in the change doc and matches `squad/lead.md`, `squad/maintainer.md`, `squad/roles/auditor.md`, `squad/roles/implementer.md`, `squad/roles/test-implementer.md`, `squad/roles/validator.md`, and `squad/failure-classes.md`. Section and anchor references resolve: lead.md sections 3, 4, 5, and 8 step 6; *Not reproduced* is in section 4; escalation 4; sdd/README *Spec format*. The answered-pattern rule is stated once, in `maintainer.md`, and the other files point to it.
3. IDs: ok. FC-045 and FC-046 are next free (FC-044 was the highest) and each appears once. No requirement ledger change is needed.
4. Code owners: ok (not applicable; no spec touched).
5. User documentation: ok (not applicable; none touched).
6. Open questions: ok. `00-lead.md` records no output questions and no answers. The decisions that depart from the issue text are recorded, and the change doc's *Decisions* carries their reasons.
7. Requirements covered: ok (not applicable; no spec or requirement change).
8. Tests tagged: ok (no tests in the diff).
9. Nothing left behind: ok for now. `sdd/work/` holds only this run's folder, which the lead deletes before publishing. No run note or run-note slug appears outside `squad/notes/`: grep over `squad/`, `sdd/README.md`, `sdd/asking-the-maintainer.md`, and the change doc found none.

## Whole run
### thoenissen/Reihitsu#2157
Intake check, answered-pattern rule, and three role-file lines: all present and consistent with the change doc, apart from findings 1 and 2. The departures from the issue text are recorded: a bug that does not show keeps *Not reproduced*; close-the-issue questions go under escalation 4; the answered-pattern statement lives in `maintainer.md`. The lead's notes in `00-lead.md` do not name the PR's `Review notes` entry for the answered-pattern decision (decision 5). It must be named there.

### thoenissen/Reihitsu#2158
Four matrices, FC-045, FC-046, and the new *Cost* section: all present, each matrix with trigger, axes, and the cell rule. The change doc matches. The issue asks for a time-bounded-test sizing rule, and it is in the cost matrix. No role file changes, as decided (decision 8).

### Whole run
Verdict: findings, both low. No finding blocks the audit. Both can be fixed in one small pass: finding 1 by the spec author, finding 2 by the implementer; or the lead may accept finding 1 by naming the adjacent fix in the PR.
