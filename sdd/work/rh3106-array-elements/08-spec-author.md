Role: spec author
Commit: a09ae64
Verdict: change doc written

Repair round 1, finding 1 of `07-spec-checker.md` only. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

`sdd/changes/2026-11/rh3106-array-elements.md`, *Visible output changes*, intro: the sentence `Each "after" is the behavior this change specifies; it is not built yet.` now reads `Each "after" is the output with this change.` Nothing else changed: no requirement, no example, no rule page.

## Changed requirements
_None._ (change-doc wording only)

## Examples for the tests
_None new._

## Examples checked
None re-run in this round. The new sentence rests on the implementer's handover (`05-implementer.md`: the RH3106-003 tests derived from these entries pass on the branch) and the spec checker's check 8, not on a fresh `scripts/apply-fix.sh` run of each entry.

## Output questions
_None._

## Internal choices
- Reworded the sentence to describe the after-output as it is, rather than deleting it; alternative: drop the sentence and leave "after" unexplained.

## Follow-up candidates
_None._

Verdict: change doc written
