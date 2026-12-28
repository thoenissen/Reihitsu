# Lead — rh8204-keep-documentation

- Issue: thoenissen/Reihitsu#2520 (`agent-filed`). Branch `claude/fervent-newton-kz50i2`, pull request thoenissen/Reihitsu#2527 (draft).
- Lane: `behavior-change`. Reason: the issue asks to withhold a code fix where RH8204-003 currently requires it, so a requirement and a visible output change.
- Roles run: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator, and the issue manager when a candidate is marked `issue`. Skipped: none.
- Intake check (`scripts/apply-fix.sh RH8204`, base 3f38825): the goal does not hold yet. Both inputs of the issue are fixed with LF and CRLF, to `//// text` and `/***/`.
- Maintainer clarifications: none. The one issue comment carries the agent footer.

## State

- Last step finished: spec author (01, commit b0ef96b). Next: skeptic (02).
- Audited SHA: none. Open worklist: none.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

- RH8204 fix can leave documentation XML that is no longer well-formed, such as a namespace prefix the removed tag declared (01). Undecided.
