Role: spec author
Commit: 983d2ba
Verdict: change doc written

Amendment of the draft c256047 for the skeptic's findings 1 to 3 (rows 4 to 6 of `00-lead.md`) and its two amendments of the output questions. What `01-spec-author.md` states still holds unless named here. The change doc stays `Status: Draft`.

## Changed requirements

- FMT-CLEAN-007 — finding 1 — changed: a file with a syntax error stays untouched, stated once; an active `#error` and a missing `#endif` are its members. New example with `#error`.
- FMT-CLEAN-006 — finding 2 — changed: only line breaks are removed; whitespace behind the content of the last `///` line stays, whichever part of the comment holds it. One exception, which exists today: on a last line that holds only `///` and whitespace, FMT-DOC-006 decides the whitespace.
- FMT-CLEAN-005 — finding 2 — clarified: whitespace inside a `///` comment that the compiler reads as trivia is not covered.
- RH5603-001 — finding 3 — clarified: a file of only line breaks and whitespace is reported, from its first line break on.
- RH5603-003, RH5603-004 — finding 3 — clarified: span and fix result for such a file, which their old wording ("the last non-whitespace character") left open.

`Uses` of `cleanup.md` gained FMT-DOC-006. No ID is added or retired. In the change doc, `Affected requirements`, one sentence of `What`, and two bullets of `Not part of this change` follow the findings; `Visible output changes` gained the `#error` exception (section 1) and the file inside `#if … #endif` (section 3).

## Examples for the tests

In addition to `01-spec-author.md`:

- FMT-CLEAN-007: the `#error` file, unchanged
- FMT-CLEAN-006: a last line `/// x`, `/// <summary`, and `///`, each followed by three spaces and a line break
- RH5603-001, RH5603-003, RH5603-004: files holding only `⏎⏎`, `···⏎`, `⏎···⏎`; not reported: an empty file, `···`, `⏎···`

## Examples checked

- FMT-CLEAN-007, `#error Text⏎⏎` behind a class: `scripts/format.sh --force` leaves it byte-identical and counts it as skipped; `scripts/compile-fixture.sh` gives CS1029, which is the point of the example. A missing `#endif` (CS1027) is skipped the same way. `#error` inside `#if NEVER … #endif` compiles and is not skipped.
- FMT-CLEAN-006, `scripts/format.sh --force`: three spaces stay today behind `/// x`, `/// <summary`, `<see cref="C`, `</a`, `<a b`, `<a b=`, `<!-- x`, `<?pi x`, `<![CDATA[ x`, `<summary>`, `</summary>`, `<inheritdoc/>`; `///···` becomes `///`, with and without a line break behind it. Only the final line break differs from the target output. `/// <summary···` without a line break is stable. The `/// x`, `/// <summary`, `///`, and `<see cref="C` files compile.
- Change doc, `#if NEVER⏎int ignored;⏎#endif⏎`: unchanged by today's formatter, and so is the "after"; both compile.
- RH5603, `scripts/apply-fix.sh RH5603` and `--diagnostics-only`, LF and CRLF: `⏎` (1,1)-(2,1), `⏎⏎` (1,1)-(3,1), `···⏎` (1,4)-(2,1), `···⏎⏎` (1,4)-(3,1), `⏎···⏎` (1,1)-(3,1), each fixed in one iteration; `···` in front of the first line break stays. Empty file, `···`, and `⏎···`: no diagnostic.
- `scripts/test.sh --project architecture`: 367 passed.

## Output questions

_None new._ Questions 1 to 3 of `01-spec-author.md` stand, with the two amendments worded in `02-skeptic.md`, *Output questions*; the change doc now shows both.

## Internal choices

- Row 5 says the whitespace stays wherever it stands in the comment. The spec narrows that to whitespace behind content, because FMT-DOC-006 already removes it on a line that holds only `///`. Alternative: the row's wording as it is, which would contradict FMT-DOC-006 and today's output.
- RH5603-003 and RH5603-004 are clarified together with RH5603-001. Alternative: RH5603-001 alone, which would leave span and fix result of the new case undecided.

## Architecture findings

_None._

## Follow-up candidates

_None._
