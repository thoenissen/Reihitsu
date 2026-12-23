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

## Follow-up candidates

_None yet._

## State

Resumed in a second session, with the role subagents available; `main` is still at dedcf313, so the intake check stands. The session designates another branch, but the maintainer's prompt names this one, so the run stays on it.

Last step: spec author (`01-spec-author.md`, commit 89ea186d; change doc `Draft`, five output questions open: 1, 2, 4, 5, 6). Next: skeptic (`02-skeptic.md`), then any amendment, then the first batch of output questions before the test implementer.
