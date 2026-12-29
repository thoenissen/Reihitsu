# Lead

- Issue: thoenissen/Reihitsu#2449 (`agent-filed`; its text says the maintainer decided that 1.12.0 takes a broader look at query layout, and that output questions go to the maintainer in the run).
- Slug: `query-clause-lines`. Branch: `claude/fervent-darwin-u9bfih`. PR: thoenissen/Reihitsu#2535 (draft, claim).
- Lane: `behavior-change` — requested changed formatter output. Runs every role: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. Skips none.
- Intake check (at 7537d23, `scripts/format.sh`): the goal does not hold yet. At `--max-line-length 80` the issue's example gives exactly the output the issue reports. At 150 a query on one line stays on one line, `where x > 0 select x` below a `from` line stays on its line, and at 80 a wrapped `where` condition keeps `select` behind its last operand. A one-line query over the maximum whose clauses hold no break point stays long.

## Maintainer answers

Batch 1 (questions 1 to 6 of `01-spec-author.md`): the recommended option each — 1A, 2A, 3A, 4A, 5A, 6B.

- 1A: every query gets one clause per line, whatever its length and number of clauses, nested queries included.
- 2A: a query over several lines gets one clause per line.
- 3A: on a line that is too long, the clauses have their own lines first; a clause is wrapped inside only when its own line is still too long.
- 4A: the `into` of a query continuation stands on the line on which the `group` or `select` clause ends; the clause behind its name starts a new line.
- 5A: no clause is broken inside an interpolated string; line breaks written between clauses there stay.
- 6B: a query in a tuple or a `for` header gets one clause per line as well, with the tuple or the header one part per line.

Follow-up questions of this run: the maintainer decided in advance that they are answered by their recommendation. The run does not stop for them; each one is recorded here with its input, options, and the recommended option taken, and listed in the PR's `Review notes` as input and output. This covers questions with a recommendation about this run's work; it accepts no safety-rail defect and no failed check.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## Status

- Audited SHA: none.
- Last step finished: batch 1 answered.
- Next: spec author, full draft (`02-spec-author.md`), then skeptic.
