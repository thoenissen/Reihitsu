Role: spec author
Commit: 6a80d04, merging 59db1c6 (31e55b9 for RH7303, 59db1c6 for partial members); this handover is in the merge commit
Verdict: spec written (textual conflict resolved; no requirement changed)

## Conflict resolved

`sdd/specs/shared/code-fixes.md`, the only conflicting file:

- Code owners: the branch's row, with `ReihitsuCodeFixProviderBase`.
- `Uses`: union. `main` adds FMT-BLANK-007, FMT-CLEAN-005, FMT-CLEAN-006, and FMT-CLEAN-007; the branch has FMT-INDENT-008, FMT-RAW-010, RH5202-008, RH5601-001, and RH5601-002.
- SHARED-FIX-007: *The closing brace of the list* is the branch's text (without "a tab included", the only difference); *Removed directive line* is `main`'s text (start and end of the file), which the branch had not changed.

Checked with a script: apart from the two `Uses` rows, no line either side added since e810b12 is lost; every `Uses` entry is named in the text, and every `FMT-`, `RH`, and `SHARED-` ID outside the spec's own that the text names is in the row.

## What the two commits say about tabs

Nothing that SHARED-FIX-015 or the change doc makes untrue, so neither the specs nor `sdd/changes/2026-12/tabs-withhold-fixes.md` changes.

- No added line in a spec, change doc, rule page, note, test, or source file names a tab, RH5601, or an FMT-TAB requirement, or holds a tab character or a `\t`.
- The statements on when a fix is offered or withheld (RH7303-005, RH7303-006, RH7309-005, RH7310-005) are about directives and comments. SHARED-FIX-015 applies on top of them, as to every fix.
- The new SHARED-FIX-007 text on the start and end of a file only removes whitespace and line breaks; the fix copies no line start, so SHARED-FIX-016 is not reached.
- The change doc names no output of RH7303, RH7309, or RH7310, so none of its *before* states moved with `main`. Its examples were not run again.

## For the other roles

- Code: no change needed, by reading. The Fix All of RH7303 and RH7310 no longer uses the batch fixer: it now applies the fixes to the document without registering them. It is built with `CreateFixAllProvider`, which asks `MayOfferFixesAsync` for each document, so a tab withholds it.
- Tests: no test of the two commits holds a tab, so none has to change. Neither RH7303 nor RH7310 has a test tagged SHARED-FIX-015. Recommended, because their Fix All is a new path without registration: for each, a tab in the code gives no fix and leaves the document unchanged under Fix All.
- `RegionDirectiveUtilities.IsWithinElementBody` is gone from `main`; nothing in the merged `src/` or `tests/` names it. The merge has not been compiled.

## Changed requirements

_None._

## Examples for the tests

SHARED-FIX-015, for the recommended tests above.

## Examples checked

_None: no example was written or changed, and nothing is built or tested in this step, the architecture tests included._

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
