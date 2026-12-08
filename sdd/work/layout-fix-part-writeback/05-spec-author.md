Role: spec author
Commit: 0becb764
Verdict: change doc written

Status-only follow-up on the batch-3 answer (00-lead.md, *Maintainer answers*, batch 3) and decision 12. The prompt carried no intended fix or hoped-for verdict beyond the requested status change.

Change doc `sdd/changes/2026-12/layout-fix-parts-keep-their-code.md`:

- `Status: Accepted`.
- *Open in this run* removed. 04 Q2 (answer A) is now an entry under *Answers of the maintainer*; 04 Q1 (decision 12, the answered pattern of batch-2 Q2 B) is now an entry under *Cases decided by an answered pattern*.
- Beyond the two asked edits, three sentences that still called these outputs open were brought in line: the lead-in of change 4's second block and of change 10's last block, which pointed at "handover 04, output question 1/2" as open, now point at the decisions; and the rejected alternative "keeping a line break formatting would join" now also names the batch-3 answer for RH5304, RH5403, RH5404, RH5417. No example and no output changed.

No spec changed: the specs were written on both recommendations, which are the answers. No spec references the open questions (checked with rg).

## Changed requirements
_None._

## Examples for the tests
Unchanged from 04.

## Examples checked
None run; no example changed.

## Output questions
_None._

## Internal choices
- Placed the two answers in the existing *Answers of the maintainer* and *Cases decided by an answered pattern* lists instead of keeping a separate section, so the doc records each decision with its kind. Alternative: a section titled after the run's last batch.

## Follow-up candidates
_None._
