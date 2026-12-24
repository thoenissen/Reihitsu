Role: spec author
Commit: 5fb3f7c (production code equal to `main` 9d4b0ff)
Verdict: change doc written

An amendment of `02-spec-author.md` for the skeptic's internal choices 1 and 2 (`03-skeptic.md`) and rows 2 to 4 of *Decisions taken*; everything it does not name still stands. The change doc keeps `Status: Draft`; the rule page and change 7 are untouched. The prompt carried no suspected cause or hoped-for verdict.

## Changed requirements

- RH5308-004 — The fix lays out the conditional expression — clarified against the draft: one more example, a diagnostic inside the parentheses whose fix joins `s⏎.Length` and writes the blank line above a comment (FMT-BLANK-011, added to `Uses`). The normative sentence is unchanged.
- RH5308-005 — unchanged. It stays about `?` and `:`; every other refused shape is SHARED-FIX-010.

Change doc `sdd/changes/2026-12/rh5308-parenthesized-nested-conditional.md`:

- *What*: the third bullet says that the outer conditional is laid out whichever operator is reported; the fourth states the withheld fix by its cause.
- Change 5: retitled; the second input shows the join and the blank line.
- Change 6: retitled; states the cause (SHARED-FIX-010), adds the input with a comment behind a binary operator, and names both sides of the boundary.
- *Decisions*: changes 5 and 6 are attributed to the answers; one shared decision of what is nested (row 4).
- *Alternatives considered*: the fallback is stated for every refused shape.

## Examples for the tests

RH5308-004 (the new example), in addition to those of `02-spec-author.md`. The fixture of change 6 with `i + // n` and `i + /* n */ i` tests SHARED-FIX-010.

## Examples checked

Fixtures outside the repository, LF and CRLF. This tree does not hold the change, so each *after* was checked on the same input without parentheses, and against the skeptic's recorded output.

- RH5308-004, the new example, and change 5, second input: `scripts/compile-fixture.sh` compiles the input and the result. `scripts/apply-fix.sh RH5308`: with parentheses, both reported at the inner `?`, and the fix gives the *before*; without, it gives the same join and the same blank line. `scripts/format.sh` on the input gives exactly the *after*, apart from the final newline it removes, and leaves the *after* as it is.
- Change 6, second input: compiles. With parentheses, both reported at the inner `?`, and the fix gives the *before*; without, both reported, `no-fix-offered`.
- Change 6, the other side: with `N(i, /* n */ i)` in the outer branch the fix is offered in both forms; with `(i + /* n */ i) + (a ? … )`, the shape outside the outermost conditional, it is offered too (run without parentheses around the nested conditional).
- `scripts/test.sh --project architecture`: 366 of 367 pass. `EveryRequirementReferenceNamesAnActiveRequirement` fails on the nine tests that tag the retired RH5308-007, as in `02-spec-author.md`; the test implementer retags or updates them.

## Output questions

No new one. The rule page's sentence stays open, as `03-skeptic.md` states it.

## Internal choices

- The blank line and the join are an example of RH5308-004, not only of the change doc, so the test implementer has a requirement to tag. Alternative: the change doc alone.
- The change doc names the shared decision without a type or a component; the specs do not mention it, since it is structure, not behavior.

## Follow-up candidates

_None._
