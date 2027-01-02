# Lead — rh2005-other-build-withhold

- Issues: thoenissen/Reihitsu#2585, thoenissen/Reihitsu#2586 (both `agent-filed`: goals are proposals)
- Branch: `claude/issues-2585-2586-rh2005-other-build-withhold`; draft PR #2588
- Started by: another session (`@parent`); `/squad #2585 #2586`

## Lane

`bug-fix`. Each issue reports an observed-versus-expected difference against the unchanged SHARED-FIX-003. They share one mechanism: the RH2005 code fix's decision to withhold itself for another build configuration.

Roles, in this order: skeptic, spec author (clarification of `sdd/specs/analyzer/RH2005.md`), test implementer, implementer, cleaner, spec checker, auditor, validator. Issue manager only with candidates. None skipped.

## Intake check

`scripts/apply-fix.sh RH2005` on `b919c8a`, fixtures outside the repository:

- #2585 forms 1 and 2: `fixed`, so the fix is offered; the goal does not hold yet. Forms 3 and 4 need two files and the runner gives each fixture its own project: not checked.
- #2586 forms 1, 2, 3: `fixed`, so the fix is offered; the goal does not hold yet.

## Maintainer clarifications

None. The one comment on each issue carries the agent footer and places the issue in 1.12.0, to run together with the other one and before #2254.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | Order of skeptic and spec author | Skeptic first | In the bug-fix lane the spec author only clarifies; which class the clarification names depends on the premise check | Order of work only | – |

## Follow-up candidates

None.

## State

Next: skeptic.
