Role: Lead
Commit: e302bda6a00868b204f61b491864bd99534e30a8
Verdict: in progress

- Slug: directive-below-empty-comment; branch claude/eloquent-tesla-gziukw
- Issue: thoenissen/Reihitsu#2492 — labels bug, analyzer, agent-filed (goals are proposals). The only comment is agent triage text, not a clarification.
- Intake check: goal does not hold yet. `scripts/apply-fix.sh RH3201` on the issue's input with `//` and with `/* */` gives `invalid-result` under LF and CRLF (4 of 4) at 0aabc44.
- Lane: bug-fix — a reported code-fix result does not compile, against the unchanged SHARED-FIX-003.
- Roles run: spec author (clarification only: the RH3201 spec records the withheld fix), skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. Skipped: none so far.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Is a change doc required? | No | The code returns to an unchanged requirement | SHARED-FIX-003 demands the withheld fix | – |
| 2 | Spec author | Withhold by the compiler's result, or by the wider condition of SHARED-BLANK-011 the issue points to? | By the compiler's result (RH3201-010) | The issue wants the fix kept where the result compiles; the wider condition would take away fixes that work today | Outputs change only where SHARED-FIX-003 demands it | cbbae43 |
| 3 | Spec author | Several empty comments in a row: withhold all, or each only when its own removal breaks the directive? | Each only when its own removal breaks it; Fix All leaves the last one | SHARED-FIX-002 states this result for a guard a preceding fix triggers | SHARED-FIX-002 and SHARED-FIX-003 decide it | cbbae43 |

## Follow-up candidates

None.
