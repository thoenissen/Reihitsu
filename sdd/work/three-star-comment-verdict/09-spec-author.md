Role: spec author
Commit: 7298f5cb
Verdict: change doc written

Repair of finding 1 in `08-spec-checker.md`: the `Affected requirements` row of `sdd/changes/2026-12/three-star-comments-are-ordinary.md` now also lists RH3201-005 and RH3201-007. Each requirement section of the changed specs was compared with `origin/main` by script: the 12 whose text differs are the 12 IDs of the row. No spec changed in this repair.

## Changed requirements

_None._ RH3201-005 and RH3201-007 were clarified earlier in the run (`04-spec-author.md`); only the row was missing them.

## Examples for the tests

_None._

## Examples checked

No example changed. `scripts/test.sh --project architecture`: 368 passed, 0 failed, 0 skipped.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
