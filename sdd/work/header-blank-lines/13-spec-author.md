Role: spec author
Commit: d88faaf2 (production code as audited at 83c41619)
Verdict: spec written

Repair round 1: decision 13 of `00-lead.md`; what decisions 11 and 12 had written is taken back.

## Changed requirements

- FMT-BLANK-026 — changed. It states the refusal once: where the gap holds text the parser skips, none of the blank lines of FMT-BLANK-021, FMT-BLANK-023 to FMT-BLANK-025, FMT-BLANK-027, and FMT-BLANK-028 is inserted, nor a line break in its place.
- FMT-BLANK-021, FMT-BLANK-023, FMT-BLANK-024, FMT-BLANK-025, FMT-BLANK-027, FMT-BLANK-028 — changed: each refers to FMT-BLANK-026 for such a gap as well.
- SHARED-HEADER-006 — An element at a syntax error or at text the parser skips is not reported — changed. Skipped text in the gap silences the rule with or without a compiler error, wherever the compiler locates the error. Answer 15 stays.
- SHARED-HEADER-008 — dropped, with its line in `requirement-ids.txt`. It was the last number of its prefix, and no test carries it.
- RH5050-002, RH5051-002, RH5052-002, RH5053-002 — changed: the reference to SHARED-HEADER-008 is gone, also from `Uses`.

The change doc has a new visible output change 15, a changed section 12, and the decision *A gap with text the parser skips is left as written*. The rule pages stay.

## Examples for the tests

- FMT-BLANK-026: the five unchanged gaps, and the two on the other side (`#pragma foo` without skipped text; a documentation comment with a malformed `cref`, whose own skipped text must not count).
- SHARED-HEADER-006: `)`, `#pragma foo` / `)`, and `#pragma foo` / `) class C;` are not reported; `#pragma foo` / `class C;` is.
- RH3202 on a method that returns a lambda with a switch statement and skipped text between two sections: no blank line in the result (visible output change 15).

`HeaderElementBlankLineTestsBase.SkippedTextWithoutASyntaxErrorChangesNothing` pins decisions 11 and 12's reading; its three rows with a `)` are to be not reported.

## Examples checked

"Not built" means that the expected output needs decision 13; what was run is today's code.

- FMT-BLANK-026, the five unchanged gaps: all compile. The two behind the file attribute list stay unchanged on the base `27e63c0`, which inserts nothing in that gap, so nothing else changes them. For the other three, the base output differs from the example by the blank line only. Not built.
- FMT-BLANK-026, the two on the other side: compile; the output matches, and a second pass changes nothing.
- SHARED-HEADER-006: `)` alone has CS1022 by design (`parse-error` in `apply-fix.sh`); the other three compile. `#pragma foo` / `class C;` is reported as shown. The two with `)` are still reported today. Not built.
- Change doc 15, the "before" blocks: matched on the base, the switch section and the two passes included. The RH3202 fix writes the blank line in front of `case 2:` today.
- `scripts/test.sh --project architecture`: passes (375).

## Other blank lines written into such a gap

Run on the base and left as they are:

- **FMT-BLANK-013** writes the blank lines above and below a region directive below the skipped text: `#pragma foo` / `)` / `#region R` / `class C;`. One pass is enough. RH5051 stays silent there under SHARED-HEADER-006.
- **The using phase** (SHARED-USING-011) writes the blank line between two using groups: `using System;` / `#pragma foo` / `)` / `using Scruffy;`. With `) using Scruffy;` on one line it needs two passes, as the gaps of decision 13 did. The base does the same, so this run did not cause it.

Checked without a find: the statement requirements in front of `if` and `break`, behind `}` and a declaration, and FMT-BLANK-004 behind a `break`.

## Output questions

_None._ Note for the lead: change 15 takes a blank line away in gaps `main` already fills, also in fix results such as RH3202's, and answer 19 says the formatter's output stays the same apart from the new blank lines. Decision 13 rests on the policy for rare input classes, not on that answer, so the PR should name it.

## Internal choices

- The refusal stands in FMT-BLANK-026, which already decides the place for all these gaps. The alternative, a sentence in each of the six requirements, would state it six times.
- Text on a directive's line and inside a comment does not count as skipped text of the gap; otherwise a malformed `cref` in a documentation comment would switch off the blank line.
- A new section 15 of the change doc instead of one next to section 3, so the section numbers the doc refers to stay.

## Follow-up candidates

Neither damages code. No `src/` file holds a `#pragma` other than `warning` or `checksum`; `thoenissen/Scruffy` was not searched.

- The two passes of the using phase named above. The CLI reaches it.
- FMT-BLANK-011 asks for a blank line above a comment on its own line, but the formatter writes none directly below skipped text: `using System;` / `#pragma foo` / `)` / `// c` / `class C;` gets it today only from FMT-BLANK-023; behind a file attribute list, the base writes none. Readings: write it (`)`, blank line, `// c`), or leave the gap as written, as decision 13 does. Recommendation: leave it as written. The CLI reaches it.
