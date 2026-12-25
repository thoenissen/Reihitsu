# 00 — Lead

- **Run:** `rh8302-directive-below-comment`, branch `claude/cool-wozniak-5zxmvc`, PR thoenissen/Reihitsu#2489
- **Issue:** thoenissen/Reihitsu#2447, `agent-filed` (its goals are proposals). Its named predecessor, thoenissen/Reihitsu#2452, is merged and is in the base.
- **Lane:** `bug-fix` — a code fix produces code that does not compile, against the unchanged SHARED-FIX-003.
- **Roles run:** spec author (clarification: `sdd/policy.md` asks that a deliberate gap of a fix is recorded in the rule's spec), skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. Skipped: none; the issue manager runs only if a candidate is marked `issue`.
- **Base:** `c0c1e29`

## Intake check

`scripts/apply-fix.sh RH8302` on the issue's input, on `main` at `c0c1e29`: `invalid-result` under LF and CRLF. The same input without the `#pragma` line: `fixed` under both. The goal does not hold yet; the run goes on.

## Maintainer clarifications

None. Both comments on the issue carry the agent footer and concern the order of runs only.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

Next step: spec author.
