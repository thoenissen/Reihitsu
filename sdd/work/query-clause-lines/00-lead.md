# Lead

- Issue: thoenissen/Reihitsu#2449 (`agent-filed`; its text says the maintainer decided that 1.12.0 takes a broader look at query layout, and that output questions go to the maintainer in the run).
- Slug: `query-clause-lines`. Branch: `claude/fervent-darwin-u9bfih`. PR: thoenissen/Reihitsu#2535 (draft, claim).
- Lane: `behavior-change` — requested changed formatter output. Runs every role: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. Skips none.
- Intake check (at 7537d23, `scripts/format.sh`): the goal does not hold yet. At `--max-line-length 80` the issue's example gives exactly the output the issue reports. At 150 a query on one line stays on one line, `where x > 0 select x` below a `from` line stays on its line, and at 80 a wrapped `where` condition keeps `select` behind its last operand. A one-line query over the maximum whose clauses hold no break point stays long.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## Status

- Audited SHA: none.
- Last step finished: claim, intake check. Next: spec author, shape questions.
