Role: spec author
Commit: bd956ecfaeaeffa9c0f7d69859d348612707d3dc
Verdict: spec written

Repair of the two findings of `09-spec-checker.md`.

## Changed requirements
- FMT-BREAK-074 — The `while` of a `do` whose body is not a block starts its own line — clarified: the condition *Left without braces* names both refusals, FMT-STRUCT-003 and FMT-BREAK-044, as FMT-BREAK-073 does. No output changes.
- Change doc, row *Affected requirements*: FMT-DOC-014 added. The whole row was compared with a per-requirement comparison of `sdd/specs` between the merge base with `origin/main` and the branch: FMT-DOC-014 was the only changed requirement missing, and every requirement the row lists is changed. The remaining spec differences are `Uses` rows and the non-goal the row already names.

## Examples for the tests
_None._ No example changed.

## Examples checked
_None._ No example changed. `scripts/test.sh --project architecture` after the edits: Failed: 0, Passed: 368, Skipped: 0.

## Output questions
_None._

## Internal choices
_None._

## Follow-up candidates
_None._
