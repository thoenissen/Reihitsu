# Lead — rule-pages-private-group

- Issue: thoenissen/Reihitsu#1053, `agent-filed` (goals are proposals)
- Branch: claude/happy-keller-ixjh9o; pull request: #2415
- Lane: docs — the issue changes only what rule pages say. Roles run: spec author, spec checker, validator (rule pages are touched). Skipped: skeptic, test implementer, implementer, cleaner, auditor (not in the lane).
- Intake check (text goal, read on `main`): does not hold yet. None of RH8001–RH8018 nor `general-notes.md` says which declarations count as private.

## Facts from the tracker

- thoenissen/Reihitsu#1037 is closed; the maintainer decided on 2026-10-18 that the group of a partial type comes from its accessibility across all parts (thoenissen/Reihitsu#1092, open, milestone 1.11.0) and that a static constructor is always private (thoenissen/Reihitsu#1448, open, milestone 1.11.0). Neither is implemented on `main`; SHARED-DOC-002 still excludes both cases.
- thoenissen/Reihitsu#1448, agent text, proposes writing these pages after it.

## Maintainer answers

1. Output question, placement and text of the private/non-private statement: 1A — one paragraph on each page, exactly as shown in 01-spec-author.md and written in f8e1c43 (as recommended).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | Wait for #1092 and #1448, or write now? | Write now; the text names neither a partial type in several parts nor an interface's static constructor | The issue's milestone (1.9.0) precedes theirs (1.11.0), and its acceptance criteria foresee leaving the cases out | Only timing; the text itself is asked as an output question | – |

## Follow-up candidates

- RH8020 to RH8029, RH8035, RH8036 use the same split and do not explain it (01-spec-author.md) — `issue`: documentation, no code behavior, so the follow-up filter does not apply.
- thoenissen/Reihitsu#1092: when it is implemented, the paragraphs this run adds to RH8001 to RH8016 need a second look, because the sentence about a type without an access modifier describes each part of a partial type as written (02-spec-checker.md) — `issue`: extend #1092 with that one documentation item; documentation, no code behavior.

## Next step

Spec checker: consistent (aa929cd). Main merged. Validator and issue manager run; then publish.
