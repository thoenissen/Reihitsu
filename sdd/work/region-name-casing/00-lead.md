# Lead — region-name-casing

- **Issue:** thoenissen/Reihitsu#1354 (`agent-filed`: its goals are proposals)
- **Branch:** `claude/issue-1354-region-name-casing`; **PR:** thoenissen/Reihitsu#2464 (draft)
- **Lane:** behavior-change. The issue asks for changed diagnostics and changed formatter output, so a change doc is required.
- **Roles run:** all of the lane. **Skipped:** none.

## Intake check

Run on `main` (dedcf313): `scripts/format.sh` writes `#region MyBase`, `#region IFoo`, `#region Fields`, and `#region Äpfel und birnen` for the issue's four inputs. The formatter goal does not hold yet, so the run goes on.

## Maintainer answers

Recorded before the run in thoenissen/Reihitsu#1304 (question 5) and thoenissen/Reihitsu#912 (round 8, item 10), as the issue reports them:

- Region names that a rule prescribes are ignored by the region-naming rules.
- The formatter no longer changes the casing of region names.
- RH7302 keeps reporting, and its fix keeps capitalizing, every other description that starts with a lower-case letter.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None._

## State

- Finished: claim, intake check. No role has completed: a spec author was started and stopped before it wrote or committed anything, so there is no `01-spec-author.md`.
- The run moves to a new session because the first one started without the repository. That session continues this branch and PR and does not claim the issue again.
- Next: run `scripts/prepare.sh`, then spawn the spec author.
