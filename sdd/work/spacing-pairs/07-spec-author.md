Role: spec author
Commit: 846a86ec79d8437c3d913ef65839161372a9e177
Verdict: spec written

Repair round on decision 7 of `00-lead.md`. The prompt named the change the lead decided (the gap between a spread's `..` and a range's `..` stays as written). I checked it against the maintainer's #2179 answer as recorded in the change doc and FMT-SPACE-040's own Why, and wrote it by its cause. No requirement ID was added or removed, so the ledger is unchanged. No rule page changes.

## thoenissen/Reihitsu#1440

No change.

## thoenissen/Reihitsu#2179

- **FMT-SPACE-040, clarified boundary.** The gap in front of a range's `..` belongs to this rule only when the token in front of it is not the `..` of a spread element. When it is, the gap is the spread's: it keeps the author's spacing, collapsed (FMT-SPACE-002), whatever stands behind the spread's `..`. So `[.. ..5]` stays as it is, `[..  .. n]` becomes `[.. ..n]`, and the range's own gap behind its `..` is still removed. Stated by cause: the token in front of the range's `..` is the `..` token of a `SpreadElementSyntax`.
- **The slice pattern has no such neighbour, by cause.** Roslyn 5.13 parses a `..` that starts a pattern as a nested `SlicePattern`, never as a range. `arr is [.. ..5]` gives SlicePattern in SlicePattern, so a range's `..` never stands behind a slice pattern's `..`. A range inside a slice needs a left operand (`[.. 1..5]`: RangeExpression in ConstantPattern, behind `1`). The spec says this in one sentence.
- **Why** gains a reason: written tight, `[....5]` is rejected by the lexer (CS8635, "Unexpected character sequence '...'"). So the formatter currently turns a compiling document into one that does not parse. I verified this by parsing today's output (see below).
- **New second example** under FMT-SPACE-040: `[.. ..5]`, `[..  .. n]`, and `[.. 1 .. n]`, with a `GetEnumerator(this Range)` extension so the spreads compile.
- **Change doc** (`sdd/changes/2026-12/token-pair-spacing.md`, still `Status: Accepted`, as a record of the decision): the FMT-SPACE-040 *What* bullet names `[.. ..5]`, the visible-output section gains the spread example with Before and After, and *Decisions* gains *A spread element keeps its gap in front of a range*.
- I ran `rg` over `sdd/specs`, `documentation`, and the change doc for a `..` followed by a `..`. It found no other example that this change makes stale.

## thoenissen/Reihitsu#2153

No change.

## Whole run

### Changed requirements
- FMT-SPACE-040 — No space on either side of a range operator — clarified (the gap behind a spread's `..` in front of a range's `..` is not 040's; the slice-pattern boundary is stated by its cause; second example)

### Examples for the tests
FMT-SPACE-040's second example: `[.. ..5]` stays, `[..  .. n]` becomes `[.. ..n]`, and `[.. 1 .. n]` becomes `[.. 1..n]`. A test may also call the formatter on `[.. ..5]` alone, without the extension, because the formatter only parses.

### Examples checked
Fixtures are `/tmp/sa7/in/Spread.cs` (input) and `/tmp/sa7/out/Spread.cs` (stated output). The spec and change-doc blocks were inserted from these files byte for byte.
- `scripts/compile-fixture.sh`: both the input and the output compile.
- `scripts/format.sh --force` on a copy of the input, with the branch build at 846a86ec79d8437c3d913ef65839161372a9e177: the output differs from the stated output only at `[....5]` and `[....n]`, the defect this round fixes. Parsing that output gives CS8635 at both lines. Every other line, `[.. 1..n]` included, matches.
- The change doc's Before line (main: `[..  .. n]` becomes `[.. .. n]`, and the other lines stay) is derived from FMT-SPACE-002. No rule decided `..` on main. I did not run it against a main build.
- I did not check a fixed point of the new behavior, because the change is not built yet.
- `scripts/test.sh --project architecture` was not run, because no requirement-ID reference, `Uses` row, or code owner was added or removed.

### Output questions
_None._ The maintainer's #2179 answer decides the case (decision 7).

### Internal choices
- **The boundary is stated by the token in front of the range's `..` being a spread element's `..`**, not by "two adjacent `..` tokens". The only other adjacent pair is a range inside a range (`arr[.. ..]`, which parses as RangeExpression in RangeExpression). It does not compile, because a range is no `Index`, so no caller reaches it (*Supported inputs*). The alternative, "any `..` in front", gives the same output for every compiling input, but it names no node the code decides by.
- **The new example is a second example pair**, which leaves the checked first example unchanged.

### Follow-up candidates
_None._
