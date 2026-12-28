Role: spec author
Commit: 7b186fe
Verdict: spec written

One amendment of the draft: the answer of the second batch and decisions 3, 5, and 6. Change doc: `sdd/changes/2026-12/excluded-string-directive-lines.md`, now `Status: Accepted`; section 4 is rewritten, sections 9 (moved code) and 10 (withheld fixes) are new, and section 8 excepts the fixes of diagnostics on a kept line. No rule page changes: a withheld fix in a corner case.

## Changed requirements

In this amendment:

- SHARED-FIX-018 — No fix changes a directive line that can be text of a string in another build — added (decision 5)
- SHARED-FIX-007 — *Moved code*: a region line FMT-PIPE-044 keeps is a third kind of line that keeps its column — changed (decisions 3 and 6)
- SHARED-FIX-003 — no whitespace of a kept line is layout, in front of the `#` included, and text a rule reports may not change there — changed
- FMT-PIPE-007 — the answer in `Why:`, "in a file without such an opening, both count", an example of that side — changed
- RH5604-007 — the answer in `Why:`, two examples for the count — changed
- SHARED-FIX-008 — an example of the line ending a fix writes — clarified
- RH7301-006 — an instance of SHARED-FIX-018, no condition of its own — clarified

Unchanged since handover 02: every other requirement it lists.

## Examples for the tests

The full current list:

- Added by the run, each needs a tagged test: FMT-PIPE-044, RH5601-005, RH5602-005, RH5604-007, RH7301-006, SHARED-FIX-018.
- Changed, with new or changed examples: FMT-PIPE-007, FMT-TAB-002, FMT-EOL-002, FMT-CLEAN-011, FMT-REGION-006, SHARED-FIX-007 (RH7004 with and without an opening, RH7107; RH7108 in prose), SHARED-FIX-008, SHARED-FIX-015.

SHARED-FIX-018 covers six rules: RH3201, RH7301, RH7302, RH7303, RH7306, RH7310; its Fix All bullet has the RH7302 example.

## Examples checked

All 32 new or changed blocks of this amendment were written to fixtures; `scripts/compile-fixture.sh`: all compile. No *after* is built yet; "today" is the code that exists.

- SHARED-FIX-007, and change doc section 9: `apply-fix.sh RH7004` and `RH7107` give each *before*; the example with `"C"` gives its output today; the examples with an opening differ from today only in the column of the two region lines. A fixture for RH7108 behaves like RH7107.
- SHARED-FIX-018, and section 10: `apply-fix.sh` for the five rules reports the marked spans and gives each *before*; the `"C"` example gives its output today.
- FMT-PIPE-007, and section 4: `format.sh --force`, twice, idempotent. The `"a"` file gives its output today; the file with the opening gives the *before*.
- RH5604-007, SHARED-FIX-008, and the table of section 4: compiled only, and `apply-fix.sh RH5103` gives the layout of the SHARED-FIX-008 example. `apply-fix.sh` rewrites the line endings of its fixtures, so the diagnostics and the written line ending follow from the requirements and were not run.
- `scripts/test.sh --project architecture`: 367 passed; only `EveryRequirementOfAnEnforcedSpecIsCovered` fails, for the six added requirements, which have no tests yet.

The class of SHARED-FIX-018 was swept again: all 236 rules with a code fix, over three fixtures with more forms of kept directives than handover 03 names (comments with and without text behind `#pragma`, `#nullable`, `#define`, nested `#if`, `#elif`, `#else`, and `#endif`; `# region`; `#endregion//x`; blank lines around them; class level, method body, file and namespace level). The rules that changed a kept line: RH5602 and the six above. RH5601 and RH5604 need a tab or mixed endings, which the fixtures did not hold.

## Output questions

_None._

## Internal choices

- SHARED-FIX-018 is a requirement of its own instead of a bullet of SHARED-FIX-003: it has its own reason and its own tests.
- It is stated by the line a fix would change, not by the position of the diagnostic; that every fix whose diagnostic stands on such a line is withheld follows from it and is stated as a bullet.
- RH7301-006 stays as an instance, because it carries the RH7301 examples. Alternative: drop it before the merge.
- Section 4 lists a consequence of the answer: a fix that moves whole lines ending in `\n` is offered in that file, where SHARED-FIX-008, unchanged in this point, withheld it before.

## Follow-up candidates

_None._
