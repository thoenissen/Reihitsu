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

Taken by the recommendation under that advance answer (inputs and outputs in `02-spec-author.md`, *Output questions*; list each in the PR):

- 7A: inside an interpolated string, the continuation's `into` stays as written.
- 8A: a blank line between two clauses in a tuple or a `for` header is removed.
- 9A: in an argument a code fix keeps as written (RH5101), only the `into` joins; the clause behind its name stays on that line.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Three requirements (FMT-BREAK-104 to 106) or one | Three | One reason each | Wording only | d82ba107 |
| 2 | Spec author | Keep the FMT-BREAK-088 bullet on joining a clause again, for which no input was found | Keep, until the skeptic or the implementer settles its reachability | Unchanged text | No output differs | d82ba107 |
| 3 | Spec author | RH5401 and RH5419 withhold their fix for a query | Accept; name in the PR | Unchanged RH5401-004 and RH5419-004 demand it | An unchanged requirement decides it | d82ba107 |

## Follow-up candidates

_None yet._

## Status

- Audited SHA: none.
- Last step finished: spec author, change doc and full spec diff (`02-spec-author.md`, d82ba107). Change doc is `Draft`; set `Accepted` with the spec author's next follow-up.
- Next: skeptic (`03-skeptic.md`), then amendments, then test implementer.
