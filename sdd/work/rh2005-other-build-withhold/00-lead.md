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

- Question 1 (K2, name outside the type, `#if` only in another file): asked, open. A = fix stays offered, known gap in the spec; B = withheld whenever the solution holds an `#if`. The maintainer picked neither and stated a rule: fixes are always judged by the defines as they currently stand, as a general rule. It needs confirmation (`sdd/asking-the-maintainer.md`, *A new rule is confirmed*): it contradicts SHARED-FIX-003 and the goals of both issues. Asked back; open.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | Order of skeptic and spec author | Skeptic first | In the bug-fix lane the spec author only clarifies; which class the clarification names depends on the premise check | Order of work only | – |
| 2 | Skeptic | Which classes withhold the fix | K1, K3, K4, K5, K6 of `01-skeptic.md`, stated by cause; K2 waits for the maintainer | SHARED-FIX-003 and SHARED-FIX-009 demand it; each check is cheap and its harmless inputs are rare | Withholding for a rare class (`sdd/policy.md`, *Code-fix coverage*) | – |
| 3 | Skeptic | Width of K1 and K3, and whether K5 needs a use of the field | K1: the whole file of the name, every identifier token; K3: every document of the solution; K5: no use needed | Same width RH2005-006 to RH2005-008 use | As row 2 | – |
| 4 | Skeptic | Where K5 and K6 are stated, and the RH2005-007 sentence on files without a directive | One new requirement RH2005-009; the sentence is corrected | It contradicts SHARED-FIX-003 for forms 3 and 4 | SHARED-FIX-003 is unchanged and decides the output | – |

## Follow-up candidates

None.

## State

Skeptic done (`01-skeptic.md`). Waiting for the maintainer to confirm the stated rule and its reach. Decisions 2 to 4 are on hold until then. No role runs meanwhile.
