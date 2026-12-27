Role: spec author
Commit: cbe3b44
Verdict: spec written

Repair round 2: the two worklist items on the change doc. Everything in `03-spec-author.md` and `08-spec-author.md` not named here still holds. The prompt carried no intended fix or hoped-for verdict beyond the lead's recorded decisions 5 and 7.

## Changed requirements

- RH8402-005 — The fix writes the header at the start of the file — clarified: a line break is any line terminator RH8402-003 names
- RH8402-006 — The fix replaces an old header and keeps the lines behind it — clarified: the same for the line break that ends the run's last line

Neither changes what is demanded; before, only RH8402-003 named the terminators.

Change doc:

- `The code fix is unchanged` is replaced by two decisions: the newly reported files get the existing fix, and the fix recognizes the analyzer's line breaks.
- New change 5: the superfluous blank line in front of U+0085, U+2028, and U+2029 is gone, also for old headers, which `main` already reports.
- The paragraph for answer 2A names the kept documentation comment, and says that the maintainer was not shown that case.
- Change 4 names a configured header that is itself a documentation comment (decision 9). Not on the worklist; it is a visible output change the doc did not list.

## Examples for the tests

- RH8402-006, RH8402-005: change 5 of the change doc. The members are an old header and a newly reported one in front of each of the three characters; a file that starts with one of them in front of a comment without the word `copyright`; a configured header that ends with one of them.

## Examples checked

`scripts/apply-fix.sh RH8402 <dir> --config <file>`, LF and CRLF, on the code fix before the repair; `scripts/compile-fixture.sh` on the change 5 outputs.

- Change 5, before: matches for U+2028 (`// Copyright (c) Example.`, a line break, U+2028, `namespace N;`). A file that starts with U+2028 in front of `// File note` gets the same superfluous line break.
- Change 5, after: not built yet, so only compiled: both outputs compile. U+0085, U+2029, and a configured header that ends with U+2028 rest on `10-auditor.md` for the behavior before.
- Change 4, `/// <copyright>Example</copyright> extra`: matches, `fixed` in one iteration.
- `scripts/test.sh --project architecture`: 368 passed.

## Output questions

_None._ Change 5 is demanded by RH8402-006 as it stood (decision 7), and the documentation-comment header by RH8402-005 (decision 9).

## Internal choices

- Change 5 is listed in the change doc although it is a bug fix, because it is visible and rides along; the alternative, only a sentence in `Decisions`, hides it.
- The terminators are named by reference to RH8402-003 instead of repeating the list.
- The rule page is unchanged: a corner case.

## Follow-up candidates

_None._ A configured header that ends with U+2028 keeps that character in the written header, although RH8402-005 has it written in the detected line ending; that is decision 8, already in the deferred register.
