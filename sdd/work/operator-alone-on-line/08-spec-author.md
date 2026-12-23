Role: spec author
Commit: b60ab1c
Verdict: spec written

Repair round 1. Both findings of handover 07 hold and are repaired. No prompt or handover text named an intended fix.

- Finding 1: `sdd/specs/analyzer/RH5308.md`, RH5308-004 — a sentence states the result in a `for` header and in a tuple, on one line or spread; an example shows both sides.
- Finding 2: `sdd/changes/2026-12/operator-alone-on-line.md`, *An operator alone on its line is reported* — the entry says the answer does not name the tuple, and that RH5302-004, RH5308-004, and the unchanged FMT-BREAK-100 decide it.

## Changed requirements

- RH5308-004 — The fix lays out the conditional expression — clarified; it states what the fix writes already. `Uses` listed FMT-BREAK-099 and FMT-BREAK-100 before.

## Examples for the tests

- RH5308-004, the `for` header and tuple example. `FixWritesTheConditionalOnOneLineInAForHeaderAndInATuple` covers `i` and `x`. No RH5308 test covers `y`, a tuple element with a lone `?` and a conditional as its `false` branch, which the fix spreads.

## Examples checked

- RH5308-004, the new example, taken from the spec file: `apply-fix.sh RH5308` — 2 of 2 fixed (LF and CRLF), and the LF result equals the second block; `--diagnostics-only` — the three marked operators and no other; `compile-fixture.sh` — input and output compile.
- The same nested conditional in a `for` header: `apply-fix.sh RH5308` — spread over several lines as well, LF and CRLF.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed.

## Output questions

_None._ Unchanged requirements decide both results: FMT-BREAK-099 and FMT-BREAK-100 the line, FMT-BREAK-018 the spread nested conditional.

## Internal choices

- RH5308-004 also names the conditional that cannot stand on one line, with an example. Alternative: only the sentence of RH5302-004, which gives no example of the other side.

## Follow-up candidates

_None._

## Architecture findings

_None._
