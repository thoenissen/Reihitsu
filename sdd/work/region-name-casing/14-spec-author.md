Role: spec author
Commit: babc4c2
Verdict: change doc written

Only `sdd/changes/2026-12/region-name-casing.md` changed; no requirement and no visible output beyond rows 15 and 16 of `00-lead.md`.

- Row 15: a second input with before and after under visible change 10, and one sentence in *A region that opens in the header of a type belongs to that type*.
- Row 16: one sentence at visible change 8; the cases were not named there.

## Examples checked

- Visible change 10, new input: compiles with the SDK's C# compiler, called on the file alone in a scratch directory. `scripts/compile-fixture.sh` builds repository projects, so it was not run. The diagnostics were not run: `Before` and `After` follow from RH7302-001, SHARED-REGGROUP-007, and SHARED-TYPEREGION-006, and the test implementer's test has to confirm them.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
