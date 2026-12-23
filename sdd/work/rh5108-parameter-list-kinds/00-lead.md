# Lead — rh5108-parameter-list-kinds

- Issues: thoenissen/Reihitsu#1158 (`agent-filed`), thoenissen/Reihitsu#1843 (`agent-filed`)
- Branch: `claude/issues-1158-1843-rh5108-parameter-list-kinds`; PR: thoenissen/Reihitsu#2466 (draft claim)
- Lane: behavior change. Both issues ask RH5108 to report parameter lists it does not report today (new diagnostics, RH5108-001 changes), so each needs a change doc and production code. Both share one mechanism, the RH5108 analyzer.
- Roles run: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. Skipped: none.

## Intake check

Run on `main` at dedcf313 with `scripts/apply-fix.sh --diagnostics-only RH5108` (LF and CRLF) and `scripts/format.sh`, first parameter on the line below `(`:

| List | RH5108 | Formatter |
|---|---|---|
| class and struct primary constructor | not reported | joined |
| `record struct` (reference) | reported | joined |
| anonymous method | not reported | joined |
| parenthesized lambda, one and two parameters | not reported | joined |
| `extension(...)` | not reported | joined |

- #1158: the goal does not hold yet; the run goes on.
- #1843: the goal does not hold yet; the run goes on. Its class and struct primary constructors are a part of #1158's scope.

## Clarifications

- #1158 cites a decision recorded on #1118 (question round 5c, Q1): the four list kinds are parameter lists, RH5108 reports them and its fix joins the first parameter. That comment carries the agent footer, so by `sdd/policy.md`, *Issue intake*, it is a proposal; the outputs are asked in the run's batch.
- The triage comments on #1843 and #1844 propose one run for both. The prompt does not name #1844 (RH5110), so it is not part of this run.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Must change doc entry 2 say that RH5201 or RH5203 can report code behind a list once the fix joined the list? | Yes, one sentence, written by the spec author together with the maintainer's answers | It completes the record | RH5108-003 decides the output unchanged | open |
| 2 | Skeptic | Is the column of the code behind a lambda's list (item 3 of `01-spec-author.md`) an output question? | No, left out of the batch | RH5108-003, unchanged, gives exactly one output | Same | - |

How the analyzer picks the lists (no owner list, or one) is decided after the answers.

## Follow-up candidates

- `02-skeptic.md`: `ParameterListParentPolicy.IsClosingParenthesisCovered` names every owner and never returns `false` - `register` (cleanup).

## State

Resumed in a second session, with the role subagents available; `main` is still at dedcf313, so the intake check stands. The session designates another branch, but the maintainer's prompt names this one, so the run stays on it.

Last step: skeptic (`02-skeptic.md`; both issues: proceed). Waiting for the maintainer's answers to the first batch. Its numbers, with the number in `01-spec-author.md`: 1 = 1 (class, struct), 2 = 2 (lambda, anonymous method), 3 = 4 (extension block), 4 = 5 (interface), 5 = 6 (rule page). Option letters are the same.

Next: record the answers, spec author with the answers and decision 1 (large and cold: fresh agent), `Status: Accepted`, then the test implementer.
