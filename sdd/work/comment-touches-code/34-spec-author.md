Role: spec author
Commit: f03c41b
Verdict: spec written

Repair of finding 1 of `33-spec-checker.md`: the summaries of RH5111-007 no longer cover a tab in front of the chain's first token. RH5111-007 itself is unchanged. The prompt carried no suspected code cause or hoped-for verdict.

## Changed requirements
- FMT-PIPE-017 — clarified: the RH5111 fix is withheld for the tabs RH5111-007 names, no longer "for every such tab".
- RH5111-006 — clarified: leaves the condition to RH5111-007.

In `sdd/changes/2026-12/comment-touches-code.md`, *What* now names both ends of the range. The search found a fourth place in the same file, the decision on the spacing in front of the formatted part ("a tab inside a line there withholds the fix"); it now refers to RH5111-007.

## Examples for the tests
_None._ No behavior and no example changed.

## Examples checked
_None changed._ No build and no architecture test run, as the lead asked; no requirement ID, `Uses` row, or code owner changed.

## Output questions
_None._

## Internal choices
- The heading of RH5111-007 says "in front of the assignment" and stays: its normative sentence states the range, and the lead asked to leave the requirement as it is.

## Follow-up candidates
_None._
