# Lead — rule-pages-private-group

- Issue: thoenissen/Reihitsu#1053, `agent-filed` (goals are proposals)
- Branch: claude/happy-keller-ixjh9o; pull request: #2415
- Lane: docs — the issue changes only what rule pages say. Roles run: spec author, spec checker, validator (rule pages are touched). Skipped: skeptic, test implementer, implementer, cleaner, auditor (not in the lane).
- Intake check (text goal, read on `main`): does not hold yet. None of RH8001–RH8018 nor `general-notes.md` says which declarations count as private.

## Facts from the tracker

- thoenissen/Reihitsu#1037 is closed; the maintainer decided on 2026-10-18 that the group of a partial type comes from its accessibility across all parts (thoenissen/Reihitsu#1092, open, milestone 1.11.0) and that a static constructor is always private (thoenissen/Reihitsu#1448, open, milestone 1.11.0). Neither is implemented on `main`; SHARED-DOC-002 still excludes both cases.
- thoenissen/Reihitsu#1448, agent text, proposes writing these pages after it.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | Wait for #1092 and #1448, or write now? | Write now; the text names neither a partial type in several parts nor an interface's static constructor | The issue's milestone (1.9.0) precedes theirs (1.11.0), and its acceptance criteria foresee leaving the cases out | Only timing; the text itself is asked as an output question | – |

## Follow-up candidates

_None yet._

## Next step

Spec author writes the text; then the output question on the new text; then spec checker, validator, publish.
