Role: spec author
Commit: d5ead21
Verdict: spec written

Repair round 1, batch 3 answer (A). The prompt carried no intended fix beyond that answer.

## Changed requirements

- RH5309-001 — A combinator at the end of a line is reported — changed: a right pattern behind the end of a comment that starts on the combinator's line is on that line (SHARED-COMMENT-012); new example
- RH5309-003 — A combinator without its right pattern on its line is reported — changed: the same; new example
- RH5309-004 — A combinator in the middle of a line is reported in a wrapped chain — changed: a line break inside a comment behind a combinator wraps no chain either; `c` and `d` added to the comment example
- Change doc: *Visible output changes* (a comment behind the combinator), *Decisions* (a comment behind the combinator does not silence the report), and *Alternatives considered*.
- No ID and no `Uses` entry added or removed, so the architecture tests were not run.

## Examples for the tests

| Requirement | Side | Input |
|---|---|---|
| RH5309-001 | not reported, **red today** | `a`: `x is 1 or /* one⏎two */ 2` |
| RH5309-001 | reported | `b`: `x is 1 or /* one⏎two */⏎2` |
| RH5309-001 | reported | `c`: `x is 1 or⏎/* one⏎two */ 2` |
| RH5309-003 | not reported, **red today** | `a`: `x is 1⏎or /* one⏎two */ 2`, `or` in its column |
| RH5309-003 | reported | `b`, `c`: as above, with the `or` starting its line |
| RH5309-004 | reported | `c`: `x is 1 or /* one⏎two */ 2⏎or 3` |
| RH5309-004 | not reported, **red today** | `d`: `x is 1 or /* one⏎two */ 2 or 3`, neither `or` |

Each also covers SHARED-COMMENT-012. No fix is offered for any reported one. The examples of `11-spec-author.md` still apply; its RH5309-004 comment example is now the one with `a` to `d`.

Existing rows the answer changes, both named "Block comment that spans lines", in `RH5309PatternCombinatorsShouldBeFormattedCorrectlyWithheldFixTests`:

- `TriviaBehindACombinatorAtTheEndOfItsLineWithholdsTheFix`
- `TriviaBehindALoneCombinatorWithholdsTheFix`

Their input is now not reported. With the `3` moved to a line of its own below the comment, each stays a reported row without a fix.

## Examples checked

Run with `scripts/compile-fixture.sh`, `scripts/apply-fix.sh --diagnostics-only RH5309`, and `scripts/apply-fix.sh RH5309`, LF and CRLF. All compile; no fix is offered for any.

- RH5309-001: `b` and `c` match; `a` is reported today, the change not built yet.
- RH5309-003: `b` and `c` match; `a` is reported today, likewise.
- RH5309-004: `a` and `c` match; `d` is not as specified yet: its first `or` is reported today. `b` is reported today too (decision 10).
- Change doc: `c` matches; `a` and `b` are reported today.

## Output questions

_None._

## Internal choices

- The comment that starts on a line below the combinator (`c` in RH5309-001 and RH5309-003) stays reported: the pattern belongs to the line the comment starts on, which is a later one. SHARED-COMMENT-012 gives only this output, and it is today's. Alternative: leave the case out of the examples.
- The rule page is unchanged: a corner case.

## Follow-up candidates

_None._
