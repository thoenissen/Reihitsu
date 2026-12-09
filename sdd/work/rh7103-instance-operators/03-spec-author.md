Role: spec author
Commit: 1f6b815
Verdict: change doc written

Follow-up to 02-skeptic.md (internal choices) and 00-lead.md decision 2. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

`sdd/changes/2026-12/rh7103-instance-operators.md`:
- `Affected requirements` now lists RH7103-002, RH7103-006, RH7103-008, RH7103-010. The spec diff's hunk `@@ -414` in `sdd/specs/analyzer/RH7103.md` lies under `### RH7103-008 — Fix All keeps the written order of the moved members` (the `checked` Fix All example), so -008 belongs in the header.
- `Status` set from `Draft` to `Accepted`: the maintainer's answers 1B and 2B1 are recorded in 00-lead.md, and the skeptic raised no output question.

No spec, requirement ID, rule page, or example changed, so no example was re-run and the architecture tests were not needed.

## Changed requirements
_None in this round_ (change-doc header and status only).

## Examples for the tests
Unchanged from 01-spec-author.md: RH7103-002, RH7103-006, RH7103-008, RH7103-010.

## Examples checked
_None in this round_; no example changed.

## Output questions
_None._

## Internal choices
_None._

## Follow-up candidates
_None_ beyond the RH7110-005 `Why:` candidate already recorded in 00-lead.md.
