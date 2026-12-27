Role: spec author
Commit: b6cb358
Verdict: change doc written

Amendment of the draft 83b4b99 after the maintainer's answers. Everything in `01-spec-author.md` not named here still holds.

## Changed requirements

- RH8402-005 — The fix writes the header at the start of the file — clarified: two examples added for answer 3A, normative text unchanged
- RH8402-006 — The fix replaces an old header and keeps the lines behind it — clarified: it now refers to the exception SHARED-FIX-003 names
- SHARED-FIX-003 — A fix that could break the code is withheld — clarified: the run RH8402-006 replaces is named as an exception (decision 1); `Uses` of `shared/code-fixes.md` gains RH8402-006

Change doc: `Status: Accepted`; answers 1A, 2A, and 3A are the first three `Decisions` and replace the references to round 8; change 1 has the sentence on U+FEFF and U+001A (decision 2); change 2 shows the wider input the maintainer answered; change 4 shows the duplicated header as code.

## Examples for the tests

- RH8402-003 and RH8402-006: as in `01-spec-author.md`; for RH8402-006 also change 2 of the change doc.
- RH8402-005: the two new examples (regressions: `main` does not report either input).
- RH8402-003: U+FEFF and U+001A behind the header on its last line are reported; `InvisibleCharacterAtTheEndOfAHeaderLineIsReported` covers only the first header line.

## Examples checked

- RH8402-005, both new examples, and change 2: input and output each compile (`scripts/compile-fixture.sh`, 6 of 6). The new diagnostic is not built; the results for these inputs are the skeptic's prototype runs (`02-skeptic.md`).
- The unchanged fix on neighbours reported today, `scripts/apply-fix.sh RH8402`, LF and CRLF, all `fixed` in one iteration: `// Copyright (c) Old Corp.` with the comments of change 2 gives the output of change 2; `// Licensed under Apache.` and `/* Licensed under Apache. */ namespace N;` stay below the new header.
- `scripts/test.sh --project architecture`: 368 passed.

## Output questions

_None._

## Internal choices

- Answer 3A is shown as examples in RH8402-005, so the tests have a requirement to tag; the alternative, only the change doc, leaves the duplicated header out of the spec.

## Follow-up candidates

_None new; the `#!` case is in `02-skeptic.md`._
