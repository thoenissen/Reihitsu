Role: spec author
Commit: 39b1cfb0
Verdict: spec written

The change doc `sdd/changes/2026-12/query-clause-lines.md` is amended and `Status: Accepted`. This handover adds to `02-spec-author.md`; what it does not name is unchanged. No prompt or handover carried a hoped-for verdict.

## Changed requirements

- FMT-PIPE-024 — Node-level input facts are plain values — changed (finding 1): new row *Interpolated string* (target and context, none for `FormatNode`), its reading in the line-break bullet, a new example with the `&&` chain the RH5302 fix passes. It holds through a lambda's block between the root and the string, unlike the joined-construct fact.
- FMT-BREAK-104 — changed (findings 2 and 3, kept parts): blank lines go only in a gap whose authored line breaks FMT-BREAK-099 or FMT-BREAK-100 joins; the constructs around the query are stated by their cause, with the index list among the examples; the code behind the query's last token, such as a later declarator, stays on the last clause's line; clauses that share a line in a kept part still share it. Two new examples.
- FMT-BREAK-106 — changed (finding 2, answer 10A): a gap that a tuple or a `for` header joins is joined inside a string too, whichever stands in the other; the gaps they do not join stay as written; reference to FMT-PIPE-024. New example.
- FMT-BREAK-105 — clarified: the interpolated-string condition names the join of a tuple and a header; `Why:` follows answer 11A.
- FMT-BREAK-014 — clarified: the line breaks between a query's clauses are among those the phase writes into an element.
- `Uses` of `pipeline.md`: FMT-BREAK-104 and FMT-BREAK-106 added.

Change doc: sections 5 (tuple and header in a string), 7 (index list, later declarator), 8 (blank lines that stay in a tuple), and 9 (fixes inside a string, RH5307 among the fixes that keep parts); 10A and 11A under the follow-up decisions; the former statement that declaring the `into` shape is no option is gone; three rejected alternatives. No shape is declared unsupported, so there is no `Special cases` section.

FMT-BREAK-088, FMT-BREAK-099, FMT-BREAK-100, and FMT-UNSUP-017 need no amendment. No rule page changes.

## Examples for the tests

Besides those of `02-spec-author.md`: the two new examples of FMT-BREAK-104, the new one of FMT-BREAK-106, the new one of FMT-PIPE-024, and section 9 of the change doc for RH5302, RH3004, and RH5201 inside a string and for RH5307.

## Examples checked

*Before* and unchanged outputs: `scripts/format.sh` and `scripts/apply-fix.sh` at 39b1cfb0. *After*: a throwaway copy of the source, outside the repository and not kept, in which a tuple and a header do not join a gap between two clauses outside a string. That copy writes no line break itself, so its inputs had a line break in front of every clause; that a query on one line gives the same output in one pass is for the tests.

- FMT-BREAK-104 (tuple with a comment and with braces; index list and later declarator), FMT-BREAK-106 (tuple and header in a string): outputs as shown, second run without a change; every input and output compiles (`scripts/compile-fixture.sh`). A `for` header with a blank line above a comment between two clauses keeps it as well.
- FMT-BREAK-106, new example: `a`, `b`, and `c` are today's output already.
- FMT-PIPE-024, new example: `scripts/apply-fix.sh RH5302`, LF and CRLF: `a` gives the shown result today; `c` gives it when its clauses are written on their own lines. Compiles.
- `scripts/apply-fix.sh` for RH3004 and RH5201 with a query in a string, LF and CRLF: the query stays on its line. RH5307 on `c[from x in xs select x,⏎1]`: `c[from x in xs select x, 1]`.
- `scripts/test.sh --project architecture`: 367 passed; only `EveryRequirementOfAnEnforcedSpecIsCovered` fails, for FMT-BREAK-104, FMT-BREAK-105, and FMT-BREAK-106, which have no test yet.

## Output questions

_None._ 10A and 11A are written in; no new one came up.

## Internal choices

- The new fact is a construct fact in FMT-PIPE-024. Alternative: withhold fixes inside a string; that takes away fixes that work today.
- The later declarator is named in FMT-BREAK-104 as a case of "no line break behind the query", not as a requirement of its own.
- FMT-BREAK-014 names the query's line breaks, since its text lists the line breaks the phase writes. Alternative: leave it, as its general sentence covers them.

## Follow-up candidates

_None._
