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

Taken the same way from `03-skeptic.md`, *Output questions*:

- 10A: a query in a tuple or a `for` header that stands inside an interpolated string is joined by the tuple or the header, as on `main`.
- 11A (escalation 10): a comment or a directive in front of a continuation's `into` is not declared unsupported; it keeps the `into` on its own line.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Three requirements (FMT-BREAK-104 to 106) or one | Three | One reason each | Wording only | d82ba107 |
| 2 | Spec author | Keep the FMT-BREAK-088 bullet on joining a clause again, for which no input was found | Keep, until the skeptic or the implementer settles its reachability | Unchanged text | No output differs | d82ba107 |
| 3 | Spec author | RH5401 and RH5419 withhold their fix for a query | Accept; name in the PR | Unchanged RH5401-004 and RH5419-004 demand it | An unchanged requirement decides it | d82ba107 |
| 4 | Skeptic | Findings 1 to 3 of `03-skeptic.md`: a fact in FMT-PIPE-024 for a root inside an interpolated string, the tuple/header exception and the kept parts stated by their cause, the index list and later declarators named | Amend the spec and the change doc | The draft contradicts unchanged requirements without them | 5A and unchanged requirements give every output | |
| 5 | Skeptic | The FMT-BREAK-088 bullet (row 2) | Keep unchanged; no test shows it alone | The step still runs in the wrap | No output differs | |
| 6 | Skeptic | "Tests per clause kind" | Rows of data-driven tests per gap | The gap decides, not the clause kind | Tests only | |
| 7 | Skeptic | The issue's goal of a rule for how a width wrap affects later clauses | No such rule; the PR states that every clause has its own line before a width is measured | 3A | 3A decides it | |
| 8 | Implementer | The RH5101 test `VerifyFixWritesNoLineBreakBetweenTheClausesOfAQueryInAnArgument` calls the helper for one fix on a source with two diagnostics | The test implementer changes the helper call only; source and expected text stay | The helpers' documentation; `apply-fix.sh` gives the expected text | The asserted output is unchanged | |
| 9 | Implementer | One new internal type, `QueryClauseLineBreakRewriter` | Accept; not escalation 9 | It implements the issue's own change | Structure only | 806e76ed |
| 10 | Spec checker | No added or newly tagged test for FMT-BREAK-088, FMT-SPACE-010, -021, -024, -030, FMT-DOC-014 | No repair | Existing tagged tests with updated expected text assert every changed example (`squad/coverage-first.md`) | Tests only | |
| 11 | Auditor | Architecture finding 1: `LiesInInterpolatedString` copies `StringInterpolationUtilities.IsInsideInterpolation` | Change the structure in this run: the formatter reads the shared helper; no repair round is used up | The copy is new in this run and lies in files it changes | No input shows the two disagreeing | |
| 12 | Auditor | Finding 2: two test summaries claim a case their fixtures do not hold | Test implementer: repaired with row 11's follow-up audit | FC-031, FC-017 | Tests only | |

## Follow-up candidates

_None yet._

## Status

- Audited SHA: 1f29c7f650d9e28e9505cebfefc93cec30f8bb66 (`16-auditor.md`, pass; the full audit was 1a6cd7a1, `10-auditor.md`).
- Finding 1 repaired (`11-implementer.md`, 8dbce0e). Finding 2 repaired (`12-test-implementer.md`, 63cc508). Worklist empty. Cleaner on the repairs: clean (`13-cleaner.md`, 52498db). Spec checker on the repairs: consistent (`14-spec-checker.md`, 1b63565). `origin/main` merged again. First auditor on the repair: state mismatch, `main` had moved (`15-auditor.md`; uses up no round). `origin/main` merged again, without a conflict, so no cleaner. Auditor on the repair: pass. Next: validator (`17-validator.md`), then publish (lead.md section 8). No follow-up candidates, so no issue manager.
- Then: cleaner (`13`), spec checker (`14`), auditor on the repair only (`15`), validator (`16`), publish.
