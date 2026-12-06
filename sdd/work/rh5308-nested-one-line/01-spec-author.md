Role: spec author
Commit: c474c65363e24416463d36b1814728e006c1d7e6
Verdict: spec written

Clarification of existing behavior (sdd/README.md, *When a change doc is required*): no change doc. Rule page `documentation/rules/RH5308.md` left alone — it already says "A conditional that fits on a single line is never reported".

## Changed requirements

- RH5308-001 — An operator that does not start its line is reported — clarified. The last sentence now reads: an outermost conditional expression (the term RH5308-003 defines) on one line MUST NOT be reported, whether or not a branch of it is a nested conditional; a one-line conditional nested in a branch of a conditional that spans several lines is not outermost and is checked with it (second sentence). The `Why:` gains one sentence pointing at P11 / FMT-BREAK-018 for the formatter spreading such a conditional. The example gains `w` (`a ? 1 : b ? 2 : 3`, nested in the false branch), `v` (`a ? b ? 1 : 2 : 3`, nested in the true branch), both not reported, and `u` (wrapped outer conditional in its columns, false branch `b ? 2 : 3` on one line), reported on the nested `?`; the method gains a `bool b` parameter.

Why "outermost": the issue's sentence alone ("a conditional on one line is not reported") would be false — a one-line nested conditional inside a wrapped one is reported today (fixture `u` below), and that agrees with FMT-BREAK-018 and the existing example of RH5308-004. The qualifier has an example on each side (`w`/`v` vs. `u`).

## Examples for the tests

RH5308-001: `w` and `v` as no-diagnostic tests (the issue's covering test is `w`); `u` as a reported case. The `u` location (the nested `?`) follows RH5308-003's order — the outer operators are in place, so the nested conditional's `?` is the first misplaced one; `apply-fix.sh` does not print locations, so the test confirms it.

## Examples checked

- RH5308-001 full example (markup removed): `scripts/apply-fix.sh RH5308 /tmp/rh5308ex` — fixed under LF and CRLF; the diff changes only `x`, `y`, and `u`; `z`, `w`, `v` unchanged. `scripts/compile-fixture.sh` — compiles.
- `z`, `w`, `v` each alone in a method: `no-diagnostic` under LF and CRLF; compile.
- `u` alone: `fixed (1 action, 1 iteration)` under LF and CRLF, the nested conditional spread to `b` / `? 2` / `: 3` one level deeper; compiles.
- `scripts/test.sh --project architecture`: 282 passed.

## Output questions

_None._ Every case stated is today's output and agrees with FMT-BREAK-018 and P11.

## Internal choices

- Scope the sentence to outermost conditionals by referencing RH5308-003's term, rather than the issue's wording "a conditional on one line" (which would wrongly cover `u`).
- No change doc (clarification) and no rule-page edit; alternative would be a sentence on nested conditionals in the page, which the page's existing "never reported" already covers.
- Observed, not specified: a parenthesized one-line conditional in a branch of a wrapped conditional (`: (b ? 2 : 3)`) is not reported, and the formatter keeps it on one line too — consistent, outside the issue, left unspecified; not a follow-up.

## Follow-up candidates

_None._
