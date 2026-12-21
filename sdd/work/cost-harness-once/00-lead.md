# Lead — cost-harness-once

- Issue: thoenissen/Reihitsu#2206 — `agent-filed` (goals are proposals). Milestone Backlog; labels analyzer, maintenance, tests.
- Slug: `cost-harness-once`
- Branch: `claude/elegant-cerf-dfwlbg` (session-designated). Draft PR: thoenissen/Reihitsu#2394.
- Lane: **tests** — the change touches only test paths under `tests/Reihitsu.Analyzer.Test` (a shared measuring harness for the `*CostTests` classes); no production code, no spec. The issue's own `Lane: tests` line agrees.
- Roles run: skeptic (premise and goals against the code), test implementer (writes the shared harness and moves the classes onto it), cleaner, spec checker, validator.
- Roles skipped: spec author (the run adds no spec and changes no behavior a spec covers), implementer and auditor (not in the tests lane).

## Intake check

No repository script runs this issue's input: its goal is the structure of test code. Read on `main` (9d2887a): the measuring harness is still copied per class. `tests/Reihitsu.Analyzer.Test` now holds ten `*CostTests` classes, not the six the issue names: the six plus `ChainedMemberFixCostTests`, `ParameterListLayoutCodeFixCostTests`, `RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixCostTests`, `RH5404ElementMustNotBeOnSingleLineCodeFixCostTests`. The goal does not hold yet; the run goes on.

## Maintainer clarifications

- Triage comment (agent footer, so agent text, not a clarification): parked in Backlog; to run before #2209 and #2210.

## Maintainer answers

(none)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none)

## Worklist / next step

- Next: skeptic.
