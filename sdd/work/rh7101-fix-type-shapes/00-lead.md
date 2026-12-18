# Lead — rh7101-fix-type-shapes

- Issue: thoenissen/Reihitsu#1835 — RH7101 code fix withheld by an unsupported shape elsewhere in the type. Label `agent-filed`: goals are proposals.
- Branch: `claude/busy-cori-un42v1` (session-designated). Draft PR: #2324.
- Slug: `rh7101-fix-type-shapes`.
- Base at claim: `42be21379268ba5f995a65504f63407942e1c3a2`.

## Intake check

`scripts/apply-fix.sh RH7101` on the issue's example (fields `_a, _b` plus `return x + /* c */ 1;` in a method of the same type), on `main` at the claim base: `no-fix-offered` under LF and CRLF. The goal does not hold yet; the run goes on.

## Lane

Behavior change. The issue requests changed behavior of an existing code fix (whether the fix is offered is a visible output), and it changes the specs of RH7101 and SHARED-FIX-010, so a change doc is required.

Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator. No role skipped.

## Maintainer clarifications

- The issue body states the maintainer wants the fix to stop depending on the rest of the type; the refusals concerning the declaration itself (RH7101-007, RH7101-008) stay.
- The issue's only comment is agent text (triage, carries the agent footer): it places the issue after a partial write-back design (thoenissen/Reihitsu#1774, closed). Not a maintainer clarification.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Mechanism stated at the formatter contract (FMT-PIPE-039, reduced input for a split field target) instead of left open | Accept | Left open, FMT-UNSUP-002/-007 and SHARED-FIX-010 contradict the RH7101 change | Internal: which component carries the decision | 0b646f2a |
| 2 | spec author | Rare shape: refused shape in a member on the declaration's own line (`private int _p = 1 + /* c */ 2; private int _x, _y;`) | Fix withheld (recommended option) | Rare shape, no corpus hit, no damage; listed in PR Review notes | Rare shape: the lead's (maintainer.md) | 0b646f2a |
| 3 | spec author | Rare shape: refused comment in the type header (`class /* c */ C`) | Fix withheld (recommended option) | Rare shape, no corpus hit, no damage; listed in PR Review notes | Rare shape: the lead's (maintainer.md) | 0b646f2a |

## Follow-up candidates

(none yet)

## State

- Last step: spec author handover 01 (change doc written, 0b646f2a), lane check confirmed, pushed.
- Next: skeptic (running); then the output-question batch with change doc items 1-6 before the test implementer.
