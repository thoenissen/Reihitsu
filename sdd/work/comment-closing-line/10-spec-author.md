Role: spec author
Commit: af7eb4e (HEAD the statements were derived from; `main` side: f1eb98c)
Verdict: spec written

No intended behavior changes, and I found no contradiction. My session carried two background messages of the user to the coordinator; I took nothing from them.

## Changed requirements

- FMT-UNSUP-005 — Formatted output is never unsupported — clarified: the line break behind a documentation comment between the comment and the token counts as line-break trivia; a documentation comment that belongs to the token behind it goes to the next line with that token; `Why:` names it as a cause.
- FMT-STRUCT-012 — Comments decide whether an accessor block can go — clarified: a documentation comment behind the removed brace, with an example of both sides.
- FMT-USING-005 — A line break inside a comment separates two neighbors of the source — clarified: example of the documentation comment of the type; the other side in front of a namespace.
- FMT-USING-007 — The block keeps its ending — clarified: the line break is needed only when the code stands on the line of the original last directive, also behind a documentation comment of the type. Before, the text demanded it for any code behind the block, which contradicted FMT-UNSUP-005 and the code.
- FMT-STRUCT-015, FMT-STRUCT-026 — unchanged: both refer to FMT-UNSUP-005 and FMT-STRUCT-012, and nothing in them limits the cause.

Change doc:

- *What*: the third known case is stated by its cause.
- Section 7: a documentation comment in front of code behind the removed brace, with input, before, and after. "Nothing stands behind the brace" is now "no code stands behind the brace".
- Section 8: `/** d */` in front of the code on the last directive's line. Formatter output unchanged; the RH7203 fix goes from withheld to offered.
- Section 9: two cases of one cause, the second with input, before, and after. Cause: no line break moves up with the directive, because the comment ends the file, or because a documentation comment that documents the type stands behind it and keeps the line break (FMT-USING-006). In front of a namespace, a file-level attribute list, or a statement, the comment moves with its directive, and the output does not change.
- Section 10: another comment behind the `*/` that ends the file; no difference when a line break follows it.
- *Decisions*: the added cases follow batch 2, answer 2.

## Examples for the tests

- FMT-USING-005: the new example (decision 10), and its other side in front of `namespace N;`.
- FMT-STRUCT-012: the new example. `First` is the accessor input of 09, `Second` its other side.
- FMT-USING-007: `using System.Linq; /* a⏎b */⏎using System; /** d */ class C`; the formatter's output is that of `main`, and RH7203 is now offered.

## Examples checked

- The two new spec examples and the two new change-doc examples: `scripts/format.sh` at HEAD gives every output shown, a second run changes nothing; `main` gives both *Before* blocks. `scripts/compile-fixture.sh`: inputs and outputs compile (4 of 4 each).
- 69 further whole-document inputs with `scripts/format.sh` on both sides (using blocks, accessors, `if`/`else` bodies, with `/** d */`, `/// d`, `/* d */`, and a documentation comment over several lines). Every difference is of a kind sections 7 to 10 describe, or a refused shape.
- `scripts/apply-fix.sh` on both sides: RH7203 on 22 inputs, and RH7201 to RH7207 on 14 inputs built for both cases of section 9. In the first case, fixes are offered at HEAD. In the second, all seven rules offer none on either side. RH5405 on 3 inputs: same result.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions

_None._ The outputs of the new case follow answer 2; the pull request should show the second case of section 9 (decision 10), and may show the section 7 and 8 additions.

## Internal choices

- The section 7 addition and the RH7203 change in section 8 are listed although the task named only section 9: both are visible and were not named. Alternative: leave them to the general sentences of the sections.
- FMT-UNSUP-005 does not name FMT-USING-006, so its `Uses` row stays as it is.

## Follow-up candidates

_None._
