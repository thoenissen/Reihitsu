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
| 1 | Skeptic | Which classes move onto the shared harness? | All ten `*CostTests` classes in `tests/Reihitsu.Analyzer.Test`, not only the six the issue names | All ten carry the same copy on `main`; the issue's purpose is one statement of the measuring policy | Test code only | — |
| 2 | Skeptic | Unify the drifted limits (16/9 vs 20/7)? | No: bound and round limit stay per class; only growth factor 8, minimum 3 rounds, LF/CRLF, sampling, round loop and assertion are shared | Issue asks to keep each class's limits; loosening 16 is FC-017 | Test code only | — |
| 3 | Skeptic | Base class or helper? | Helper (static or instance) in `Reihitsu.Analyzer.Test`; `[TestClass]`, `[TestCategory]` and serial attributes stay on each class, names unchanged | `CostTestCategoryTests` names the ten classes and checks attributes; a helper keeps that untouched | Test code only | — |
| 4 | Skeptic | Keep per-class differences in what is timed (RH3002 no warm-up, TargetAttribute assert inside loop, RH3002 cancellation token, label)? | Keep them as they are; the helper parameterizes them | "Unchanged in behavior" | Test code only | — |
| 5 | Skeptic | Issue goal adjustments | "Six" becomes ten; "three places/classes" dropped; "base or helper" read as a proposal; "unchanged in behavior" means all 33 cost tests pass and each per-class value is unchanged in the diff | `agent-filed` goals are proposals | Test code only | — |

## Follow-up candidates

- `LongExpressionCostTests` (Formatter.Test) holds two round loops of the same shape — cleanup, from 01-skeptic; `register` (a rule stated in more than one place, across test projects; `findings.md`, cleanups go to the deferred register).

## Worklist / next step

- Skeptic, test implementer (7633199), cleaner done. Next: spec checker, then validator.
