Role: spec author
Commit: f1c2932
Verdict: change doc written

Repair round 1, finding 1 of `36-spec-checker.md`. The prompt carried no intended fix beyond the decision in row 21 of `00-lead.md`, no suspected cause, and no hoped-for verdict. The change doc stays `Accepted`; only its entries 3 and 7 changed.

## Changed requirements
_None._ RH8031-001, RH8031-002, and SHARED-DIAG-001 already give the output.

Change doc: entry 7 lists the RH8031 report that disappears from a hand-written extension block, with its cause, an input, and a table; entry 3 points to it below the table of merged blocks.

## Examples for the tests
The new example of entry 7, for RH8031-001.

## Examples checked
- Entry 7, new example: not run or compiled by this role, because the task allows no build or test. `string` and `int` carry the two forms the spec checker ran on `main` and on the branch, `long` the written empty summary it describes (`36-spec-checker.md`); the names differ. That the marked `long` block is reported on `main` on the empty summary is read from the table of entry 7 for a block that is not merged, not from a run of this input.

## Output questions
_None._

## Internal choices
- The example also shows a written empty summary in the marked block, which leaves the hand-written block unreported on `main` already, so the reader sees the pattern that decides the case. Alternative: the two `<include>` cases alone.
- RH8032 on `value` is not in the table, because the entry is about RH8031. Alternative: a row for a diagnostic that this input does not change on the hand-written part.

## Follow-up candidates
_None._
