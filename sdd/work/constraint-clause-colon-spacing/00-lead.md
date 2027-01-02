# Lead — constraint-clause-colon-spacing

- Issue: thoenissen/Reihitsu#1638 — `agent-filed` (its goals are proposals). Blocker #1631 is closed.
- Branch: `claude/issue-1638-constraint-clause-colon-spacing`; draft PR: #2590.
- Intake check: none. The goal is a diagnostic of a rule that does not exist yet, so no script runs its input; the skeptic keeps the premise check.
- Lane: **behavior-change** — a new rule. Roles: all of the lane (spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator); none skipped.
- Maintainer clarifications: none. The one issue comment carries the agent footer, so it is a proposal: it says the issue runs on its own, not together with #1637.
- The new rule ID comes from the coordinator (session `@parent`), asked for after the output questions and before the test implementer.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Does the fix delegate to the formatter, as the issue proposes, or write only the gaps? | It writes only the two gaps | RH6021 does the same; formatting the clause would also move it and join wraps, which RH5110 and the formatter own | The fix result is shown to the maintainer as an output question; this row settles the mechanism only | a504310 |

## Follow-up candidates

_None yet._

## State

- Done: claim, lane, spec author (01; draft ID RH6028, change doc Draft, three output questions open: which gaps, comment/directive on one side, texts and page). Next: skeptic (02), then the output questions in one batch, then the rule ID from `@parent`, then the test implementer.
