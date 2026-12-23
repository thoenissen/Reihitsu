# Run `issues-1349-1710-rh8306`

- Branch: `claude/issues-1349-1710-rh8306-indexers-partial-properties`; pull request: thoenissen/Reihitsu#2459 (draft, the claim).
- Lane: behavior change.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; the issue manager only when a follow-up candidate is marked `issue`. None skipped.

## thoenissen/Reihitsu#1349

- `agent-filed`: yes; its goals are proposals.
- Lane reason: it requests new diagnostics (indexers), a visible output change.
- Intake check, `scripts/apply-fix.sh --diagnostics-only RH8306` on `main` (dedcf31), LF and CRLF: an indexer with `<summary>Value.</summary>` is not reported; the same summary on a property is. The goal does not hold yet.

## thoenissen/Reihitsu#1710

- `agent-filed`: yes; its goals are proposals. The issue names an output question.
- Lane reason: it requests an additional diagnostic, a visible output change that departs from RH8306-001.
- Intake check, same command: for a partial property whose two parts both have a summary that reads as a sentence, only the defining part's summary is reported. The goal does not hold yet.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

- Last step finished: intake check and lane claim.
- Next step: spec author.
