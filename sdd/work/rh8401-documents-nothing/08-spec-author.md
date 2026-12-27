Role: spec author
Commit: 62958c1c9f1e0cdd57b847e63d2f6a74e78c6060
Verdict: change doc written

## Changed requirements
_None._ Finding 1 of `07-spec-checker.md` is correct: RH8401-008 is a new ID, and it withholds fixes that no earlier requirement withholds (the change doc's entry 5, and the detached `///` comment with XML in entry 4). The `Affected requirements` row of `sdd/changes/2026-12/rh8401-documents-nothing.md` now lists it as added, and only RH8401-004 as clarified.

No other sentence of the change doc needed a correction. Entry 3 and the first part of entry 4 say that SHARED-FIX-003 always demanded the withheld fix, which is true for those inputs; the second part of entry 4 does not claim it, and entry 5 says that a safe result is given up.

## Examples for the tests
_None._

## Examples checked
_None._ No example changed.

## Output questions
_None._

## Internal choices
_None._

## Follow-up candidates
_None._
