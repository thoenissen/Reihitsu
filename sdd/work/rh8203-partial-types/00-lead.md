# Run rh8203-partial-types — lead

- Issue: thoenissen/Reihitsu#2606
- Branch: `claude/issue-2606-rh8203-partial-types`; PR: thoenissen/Reihitsu#2630 (draft)
- Base: `fdd8624`

## Intake check

`scripts/apply-fix.sh --diagnostics-only RH8203` over the issue's three inputs (parts in one file, LF and CRLF) on `fdd8624`:

| Case | Input | Reported on `main` |
|---|---|---|
| 1 | `<inheritdoc/>` on the part without the base list, base list on the other part | the element |
| 1, generated | the same, the part with the base list marked `[GeneratedCode]` | the element |
| 2 | `<summary>` on the hand-written part, `<inheritdoc/>` on a `[GeneratedCode]` part | the name of the hand-written part, and the element in the generated part |
| 3 | `<summary>` on the first part, `<inheritdoc/>` on the second | the name of the first part and the element |

The issue names only the report on the hand-written part for case 2; the runner also lists the one on the element in the `[GeneratedCode]` part. The goal does not hold yet; the run goes on. Parts in separate files were not run.

## Lane

`behavior-change`. RH8203-001 states that a part of a partial type is not covered, RH8203-004 the same, and SHARED-DOC-026 names RH8001 to RH8010, RH8035, RH8036, and RH8108 but not RH8203, so no requirement decides the outputs; the issue names an output question.

Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when there are candidates marked `issue`. Skipped: none.

## Maintainer clarifications

None in this session's chat. The issue's text about a maintainer's choice is a proposal (`sdd/policy.md`, *Issue intake*).

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

- Last step finished: claim, intake check, lane.
- Next: spec author.
- Audited SHA: none.
- Open worklist: none.
