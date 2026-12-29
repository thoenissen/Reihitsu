# Lead — RH5110 record struct constraint clauses

- Slug: `issues-1154-1844-rh5110-record-struct`
- Branch: `claude/focused-mccarthy-ye36jt` (designated by the session); draft PR thoenissen/Reihitsu#2537; base `c2cfb76`
- Lane: **behavior-change** for both issues: RH5110 gains diagnostics on a construct its spec does not list, so a change doc is required.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager only when a candidate is marked `issue`. None skipped.

## thoenissen/Reihitsu#1154

- `agent-filed`: yes. Goals are proposals.
- Intake check (`scripts/apply-fix.sh RH5110`, `scripts/format.sh` on `main`): goal does not hold. `record struct R<T> where T : class;` (also with a brace body) gives no diagnostic; the same clause on `record R<T>` is reported and fixed. The formatter moves the clause to its own line. The form with the clause already on its own line is not reported.

## thoenissen/Reihitsu#1844

- `agent-filed`: yes. Goals are proposals.
- Asks for the same change as thoenissen/Reihitsu#1154 and states it as an output question; same intake result.

## Clarifications

- `sdd/README.md`, section P11, names this exact input as RH5110's own gap and a behavior change of RH5110.
- The issue text and comments that attribute a decision to the maintainer carry the agent footer or the `agent-filed` label.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## State

Spec author done (`3ebe427`); one output question open. Next step: skeptic, then ask the output question.
