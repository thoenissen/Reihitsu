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

- Question 1 (K2, name outside the type, `#if` only in another file): asked, open. A = fix stays offered, known gap in the spec; B = withheld whenever the solution holds an `#if`. The maintainer picked neither and stated a rule: fixes are always judged by the defines as they currently stand, as a general rule. It needs confirmation (`sdd/asking-the-maintainer.md`, *A new rule is confirmed*): it contradicts SHARED-FIX-003 and the goals of both issues. Asked back and confirmed as recommended (1A and 2A):
  - 1A, the general rule for every code fix: whether a fix is safe is judged only in the build the code is analyzed in, with the defines as they currently stand. A compile error, a run-time difference, or a stale name that only another build would show does not withhold a fix. A fix that would have to move, drop, or change a directive or excluded code stays withheld. Confirmed outputs, `NEVER` not defined: (a) `#if` only in another file, name used outside the type: RH2005 fix offered, as today; (b) the seven forms of #2585 and #2586: fix offered, as today; (c) excluded code outside the type uses the field (`#if NEVER` / `public int Read(C c) => c.Value;`): RH2005 fix offered, today withheld; (d) excluded code uses a name the fix renames (RH4106, excluded `return Value;`): fix offered, excluded text stays as written, today withheld; (e) `static` / `#if NEVER` / `readonly` / `#endif` / `public int Total;`: withheld, as today. The maintainer was told that the rows are examples and the rule holds for every code fix, and that under (c) and (d) a fix can break a build that is not active, without warning.
  - 2A: this run ends without a code change. The draft PR is closed; the maintainer closes #2585 and #2586 as not planned. The general rule becomes an issue of its own; until it is implemented, (c) and (d) stay as they are.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | Order of skeptic and spec author | Skeptic first | In the bug-fix lane the spec author only clarifies; which class the clarification names depends on the premise check | Order of work only | – |
| 2 | Skeptic | Which classes withhold the fix | K1, K3, K4, K5, K6 of `01-skeptic.md`, stated by cause; K2 waits for the maintainer | SHARED-FIX-003 and SHARED-FIX-009 demand it; each check is cheap and its harmless inputs are rare | Withholding for a rare class (`sdd/policy.md`, *Code-fix coverage*) | – |
| 3 | Skeptic | Width of K1 and K3, and whether K5 needs a use of the field | K1: the whole file of the name, every identifier token; K3: every document of the solution; K5: no use needed | Same width RH2005-006 to RH2005-008 use | As row 2 | – |
| 4 | Skeptic | Where K5 and K6 are stated, and the RH2005-007 sentence on files without a directive | One new requirement RH2005-009; the sentence is corrected | It contradicts SHARED-FIX-003 for forms 3 and 4 | SHARED-FIX-003 is unchanged and decides the output | – |

## Follow-up candidates

1. `issue` (the maintainer asked for it) — Judge every code fix only by the analyzed build. Behavior change; needs a change doc. Carries the confirmed rule and outputs (a) to (e) under *Maintainer answers*. Facts: SHARED-FIX-003 (*Build configurations*, and its condition on excluded code that refers to a changed name) and SHARED-FIX-009 in `sdd/specs/shared/code-fixes.md` demand the opposite today. 11 spec files name SHARED-FIX-009: `trailing-commas.md`, `ordering-move-safety.md`, `diagnostics.md`, `code-fixes.md`, `statement-braces.md`, `empty-type-declarations.md`, `pipeline.md`, `RH8201.md`, `RH8401.md`, `RH2005.md`, `RH2001.md`; others describe other builds without naming it. SHARED-FIX-012 and RH2005-004, -006, -007, -008 rest on the same principle; which of their parts go, and which stay under (e), is for that work to decide from the rule or to ask. `scripts/apply-fix.sh` on `b919c8a` reports `no-fix-offered` for (c), (d), and (e).

## State

Skeptic done (`01-skeptic.md`). Answers confirmed. Decisions 2 to 4 are void: nothing is built. Next: issue manager, then close the draft PR and end the run.
