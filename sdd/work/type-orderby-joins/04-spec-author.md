Role: spec author
Commit: 1f52f12
Verdict: spec written

Amendment for decisions 5 to 7 of `00-lead.md`. Statements about today's output were observed with `scripts/format.sh --force`; production code equals `main` (6890905).

## Changed requirements

- FMT-BREAK-073 — An `orderby` clause is on one line or one ordering per line — clarified: a documentation comment behind a comma on one line wraps the clause, with its own example; in the documentation mode `None` it is an ordinary comment
- FMT-BREAK-074 — A nullable type's `?`, a pointer type's `*`, and a type argument list's `<` join the token in front of them — clarified: the exclusion inside a documentation comment holds for all three gaps
- `sdd/changes/2026-12/orderby-and-type-part-joins.md` — `Status: Accepted`; the documentation comment has its input, before, and after under the comment section, and a sentence under the decision on comments. It did not state the exclusion of FMT-BREAK-074, so nothing changed there.

## Examples for the tests

- FMT-BREAK-073: the new example (`orderby y, /** c */ -y, y + 2`)
- FMT-BREAK-074: `cref="M(int⏎/// ?)"`, `cref="Q(int⏎/// *)"`, and `cref="System.Collections.Generic.List⏎/// {T}"` stay as written and are not refused. The requirement shows no code block for this.

## Examples checked

- FMT-BREAK-073, new example: `scripts/compile-fixture.sh` compiles the input, the *before*, and the *after*. `scripts/format.sh` turns the input into the *before* today; the *after* is derived from the spec, because the change is not built. Its blank line is today's.
- FMT-BREAK-073, neighbors run today: `/* a */ /** c */ -y` and `/// c` behind the comma go onto a new line alike; in `y /** c */, y + 2` the comment stays in front of the comma. The mode `None` was not run; the sentence follows FMT-BREAK-012.
- FMT-BREAK-074, the three `cref` cases: `scripts/format.sh` leaves them as written and refuses nothing. The fixture needs `/unsafe` for its pointer parameter (CS9401), so it is parsed only.
- `scripts/test.sh --project architecture`: 330 passed, 1 failed, `EveryRequirementOfAnEnforcedSpecIsCovered`, which needs the tests of this run's new requirements.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
