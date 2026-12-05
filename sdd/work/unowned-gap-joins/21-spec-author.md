Role: spec author
Commit: 113d57c
Verdict: text written

Repair round 2, spec text only: code owner for FMT-SPACE-030's new rule type (`20-implementer.md`). My prompt carried no intended fix, suspected cause, or hoped-for verdict. No tests, code, change doc, or rule page touched.

- `QueryKeywordSpacingRule` (exists, `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/QueryKeywordSpacingRule.cs`) added to the `Code owners` row of `sdd/specs/formatter/horizontal-spacing.md` and to the FMT-SPACE row of `sdd/specs/README.md`, after `ForEachInSpacingRule`, matching its position last in `SpacingPolicy._rules` and the order FMT-SPACE-002 states (which already names FMT-SPACE-030 last).
- `JoinedGapUtilities` is not added: it is already a code owner of `formatter/line-breaks.md` (FMT-BREAK), and a type owns code in at most one spec (`sdd/README.md`). The spacing spec relies on FMT-BREAK-048, which its `Uses` row already lists.

## Changed requirements
None. Spec metadata (code owners) only.

## Examples for the tests
None; no example added or changed.

## Examples checked
No example added or changed. `scripts/test.sh --project architecture`: Passed 282, Failed 0.

## Output questions
_None._

## Internal choices
- `JoinedGapUtilities` left out of the FMT-SPACE code owners (it belongs to FMT-BREAK); the alternative, moving it, would misstate who specifies the gaps (FMT-BREAK-048).

## Follow-up candidates
_None._
