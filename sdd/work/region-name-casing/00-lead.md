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
| 1 | Spec author | The role agents of `.claude/agents/` are not registered in this session, because the repository was attached after it started. How are roles spawned? | As `general-purpose` agents that read the role's wrapper and role file, with the model and effort the wrapper names | Keeps one separate agent per role at its assigned tier; only the tool allow-list is not enforced, so the prompt states it | Internal: how the run is executed | - |

## Follow-up candidates

_None._

## State

- Last step finished: claim and intake check. Next: spec author.
