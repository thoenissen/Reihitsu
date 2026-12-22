# Run private-group-rule-pages

- Issue: thoenissen/Reihitsu#2422, `agent-filed`. Pull request: #2426 (draft claim). Branch: `claude/optimistic-thompson-39o0ki`.
- Intake check: text goal, read on `main` at 1eda53f. None of the twelve pages states which declarations count as private; the goal does not hold yet.
- Lane: docs. The diff is text alone, rule pages under `documentation/rules/`.
- Roles run: spec author, spec checker, validator (the diff touches rule pages). Skipped, as the lane states: skeptic, test implementer, implementer, cleaner, auditor.
- Audited SHA: none (no auditor in this lane).

## Maintainer clarifications

- On thoenissen/Reihitsu#1053: one paragraph below the description of each page, not a shared section in `general-notes.md`. The merged pages RH8001 to RH8018 are the accepted form.
- On thoenissen/Reihitsu#1092: the group of a partial type declared in several parts comes from its accessibility across all parts; not implemented yet, so the texts do not name that case.
- Triage comment on the issue (agent text): own run; the sweep of every rule page, #2370, comes after it.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Do the pages for methods, properties, and indexers name the extension block, and the pages for fields, events, and unions not? | Yes | The compiler rejects the latter three there (CS9282) | SHARED-DOC-002 decides the group; form and placement follow the maintainer's answer on thoenissen/Reihitsu#1053 | afd9864 |
| 2 | Spec author | Container lists in RH8020-001 to RH8029-001 narrower than SHARED-DOC-001 | Deferred register, as a cleanup | One rule stated in more than one place; the analyzers already follow SHARED-DOC-001 | Spec wording only | - |

## Follow-up candidates

- Container lists in RH8020-001 to RH8029-001 repeat SHARED-DOC-001 in a narrower form (`01-spec-author.md`): `register`, cleanup.

## Next step

Spec checker (`02-spec-checker.md`), then validator (`03-validator.md`), then publish.
