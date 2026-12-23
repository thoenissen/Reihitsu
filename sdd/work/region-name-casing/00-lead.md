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
| 1 | Spec author | Retire FMT-REGION-001 or turn it into its opposite | Retire it and add FMT-REGION-008 | An ID keeps its meaning | Requirement IDs are internal | 35237cb |
| 2 | Spec author | Where the prescribed name is defined | Once, in SHARED-REGGROUP-007 | One statement of the rule | Spec ownership is internal | 35237cb |

## Follow-up candidates

- `register` - RH7308 reports a member in a region named after its base type when that type is named like a member kind (`Fields`); from 01-spec-author.md. No damage to user code, no corpus hit.

## Open output questions (asked before the test implementer)

- 01-spec-author.md, question 1 (region and only override in an excluded branch) and question 2 (sentence on the RH7302 rule page).
- Visible changes 1 to 4 of the change doc: 1, 2 and 4 rest on the recorded answers; 3 (the name decides, not the region's content or place) is shown next to question 1.

## State

- Finished: claim, intake check, `scripts/prepare.sh`, spec author (01, commit 35237cb; change doc still `Draft`).
- Next: skeptic (02), then the first batch of output questions.
