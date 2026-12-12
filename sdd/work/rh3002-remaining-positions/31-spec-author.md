Role: spec author
Commit: e3b8c909
Verdict: change doc written

Repair round 2, spec checker 30 finding 1. My prompt carried the maintainer's verbatim batch-3 answer ("as recommended", option A of question 1 in `24-spec-author.md`), which `00-lead.md` *Maintainer answers* also records; no suspected cause or hoped-for verdict was given beyond that.

## Changed requirements

None. Only the change doc `sdd/changes/2026-12/rh3002-remaining-positions.md` changed:

- *Decisions* gains the subsection "A pair around a receiver or an operand at the start of an element (maintainer, batch 3; RH3002-013)", placed after the batch-2 subsection. It records the answer: the outer pairs of t1 to t3 are kept at every depth, although `main` reports them; the reason (RH3002-013 reads past every leading pair, so it rests on the content's tokens alone); and the counterpart that stays reported, `[((a).ToString()).Length]` (RH3002-002).
- *Visible output changes*, section "RH3002 — a pair around a receiver or an operand at the start of an element (RH3002-013)": the After text now ends by citing that subsection (batch 3).
- Status stays `Accepted`; the visible output itself is unchanged, so nothing new needs asking.

## Examples for the tests

None new. t1 to t3 are already covered (handover 25).

## Examples checked

- `[((a).ToString()).Length]` (the counterpart named in the new subsection), `/tmp/sa31/in/A.cs`: `scripts/apply-fix.sh --diagnostics-only RH3002` on head, LF and CRLF: the outer pair (7,25)-(7,41) and the inner `(a)` are reported, 0 parse-error. `scripts/compile-fixture.sh`: compiles.
- t1 to t3 were checked by spec author 24 and tested by handover 25; not re-run.

## Output questions

_None._

## Internal choices

- The subsection is titled after the matching *Visible output changes* section, so the After text can cite it by name. Alternative: fold the answer into the existing RH3002-013 `with (` decision paragraph, which already mentions this shape; rejected, because the checker asked for a maintainer-batch subsection like those of batches 1 and 2.

## Follow-up candidates

_None._
