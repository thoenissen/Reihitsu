Role: spec author
Commit: 2ad336e merged into the run's HEAD, merge not concluded (working tree)
Verdict: spec written

## Changed requirements
- RH5111-006 — clarified by the merge: main's wording ("whichever operator it has", "the operator and the value") with this run's last sentence on the anchor's column behind it. Both sides' examples stay.

No other merged spec, change doc, or `sdd/formatter-architecture.md` text is stale against SHARED-TOUCH, RH6025, FMT-SPACE-046, FMT-PIPE-010, or FMT-PIPE-017. No line that main adds under `sdd/` or `documentation/` shows a comment touching code. `requirement-ids.txt` is sorted, without duplicates; main adds RH8203-003.

## Examples for the tests
RH5111-006, unchanged on both sides.

## Examples checked
Run in a copy of the merged tree outside the repository.
- RH5111-006, all four examples: `apply-fix.sh RH5111`, LF and CRLF, 8 of 8 fixed, each diff gives the example's output; `compile-fixture.sh` compiles all inputs and outputs.
- `scripts/test.sh --project architecture`: 367 passed, with the test implementer's resolution as it stood then.

## Output questions
_None._

## Internal choices
_None._

## Follow-up candidates
_None._
