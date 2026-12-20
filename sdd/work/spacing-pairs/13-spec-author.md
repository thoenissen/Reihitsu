Role: spec author
Commit: 7d270b09
Verdict: spec written

Repair round 1, decisions 9 and 11 of `00-lead.md` (audit findings 1 and 3 of `12-auditor.md`). The prompt named the change the lead decided. I checked it against FMT-SPACE-040's decided outputs and the lexer (fixtures below) rather than taking it as given. No requirement ID was added or removed, so the ledger is unchanged. No rule page changes, because only formatter behavior changed.

## thoenissen/Reihitsu#1440

- **Finding 3, stale statements reworded** in `sdd/specs/formatter/horizontal-spacing.md`. Each one now names the rule that decides the gap, as the FMT-SPACE-024 line about `typeof(C)` already did:
  - FMT-SPACE-024's `this`/`base` bullet: in `: this(a)` and `: base(a)`, FMT-SPACE-034 decides the gap in front of the `(`. `int this[int i]` still keeps its gap, which I checked with the CLI: `int this [int i]` stays as written.
  - FMT-SPACE-031's *identifier directly behind the keyword* bullet: FMT-SPACE-035 decides the gap, and `typeof(@T)` and the others stay tight.
  - FMT-SPACE-031's example caption: the gap is not this rule's, and FMT-SPACE-035 keeps it tight.
  - FMT-SPACE-032's operator-head bullet: FMT-SPACE-035 decides the gap of `checked(a + 1)`.
- I checked the other "keeps its gap" sentences that remain (lines 1370, 1450, 1849, 2617). They are about gaps that no rule of this run decides, so they are still correct.

## thoenissen/Reihitsu#2179

- **FMT-SPACE-040, boundary stated by its cause (finding 1).** The gap on one side of a range's `..` is not 040's when the token on that side touches the `..` with a dot, meaning the token in front ends with `.` or the token behind starts with `.`. Removing that gap would put three dots in a row, which the lexer reads as one token (CS8635). Such a gap keeps the author's spacing, collapsed by FMT-SPACE-002, and the range's gap on the other side is still removed.
  - The neighbours that cause this (the spread's `..`, another range's `..`, a literal such as `.5`) appear only as explanation, not as the condition.
  - This replaces the spread-only sentence.
  - The slice-pattern sentence is dropped, because the cause now covers it without that sentence.
- **Why** now gives the parse-safety reason for every member: FMT-PIPE-021. It also says the non-spread members do not compile, but the formatter refuses only syntax errors, so it receives them.
- FMT-PIPE-021 was added to the spec's `Uses` row.
- **New third example** under FMT-SPACE-040. The input is `a[.. ..]`, `a[1 .. ..2]`, `a[.. .. 2]`, and `a[1 .. .5]`. The output is `a[.. ..]`, `a[1.. ..2]`, `a[.. ..2]`, and `a[1.. .5]`.
- **Change doc** `sdd/changes/2026-12/token-pair-spacing.md` (still `Status: Accepted`, as a record):
  - The *What* bullet for FMT-SPACE-040 is restated by the cause.
  - *Visible output changes* gains the block above. Its Before is "unchanged", because main had no 040 and the inputs are written single-spaced.
  - The decision *A spread element keeps its gap in front of a range* is replaced by *A gap next to a dot keeps its spacing*. It keeps the maintainer's #2179 reason for the spread case.
- **Every decided output still holds** under the new wording:
  - `[.. ..5]` stays as written, because the token in front of the range's `..` ends with `.`.
  - `[..  .. n]` becomes `[.. ..n]`: the front gap is collapsed and the gap behind is removed.
  - `[.. 1 .. n]` becomes `[.. 1..n]`: the gap between the spread and `1` is not a range gap.
  - `s[..1]` and `text[from..to]` are unchanged.
  - `r.End.. switch` is still decided by FMT-SPACE-039, which comes first in the order.

## thoenissen/Reihitsu#2153

No change.

## Whole run

### Changed requirements
- FMT-SPACE-040 — No space on either side of a range operator — clarified (boundary by cause; Why; third example)
- FMT-SPACE-024, FMT-SPACE-031, FMT-SPACE-032 — clarified (stale "keeps its gap" text names FMT-SPACE-034 / FMT-SPACE-035; no output change)

### Examples for the tests
- FMT-SPACE-040's third example: the inner-range cell and the `.5` cell, which the auditor asked to have tested. Tests can use the input without the method body's compile errors, because the formatter only parses.
- FMT-SPACE-040's second example is unchanged.

### Examples checked
The fixtures are in `/tmp/sa13/in` and `/tmp/sa13/out`: `Dots.cs` is the new third example, and `Spread.cs` is the unchanged second example. The spec blocks were checked byte for byte against them.
- `scripts/compile-fixture.sh` on the input and on the output: both **parse only**. Each has 4 errors: CS0029 (`System.Range` to `System.Index` ×3, and `double` to `System.Index`). Neither has a CS8635, so the stated output parses.
- `scripts/format.sh --force` on the input, using the branch build at 7d270b09: the result differs from the stated output only on the four lines the repair fixes (`a[....]`, `a[1....2]`, `a[....2]`, `a[1...5]`). The difference is the defect, and the fix is not built yet, so I could not check a fixed point for `Dots.cs`.
- The second example's input and output give its stated output, and that output is a fixed point. A trailing newline at the end of the file differs only because of how I extracted the fixture.
- `scripts/test.sh --project architecture`: 311/311 passed, run after the `Uses` row edit.

### Output questions
_None._ The new members were left unchanged on main and are written single-spaced. The repair keeps the gap next to the dot as written, so no decided output changes. The auditor rated it a refusal of a rare class, not an output question.

### Internal choices
- **The cell list is kept as explanation in prose and in an example that does not compile.** The alternative was a prose-only statement with no example. I chose the example because the auditor asked for tests of the inner-range and `.5` cells, and an example gives the test implementer the exact input and output.
- **The slice-pattern sentence was dropped from FMT-SPACE-040.** The alternative was to keep it as a second explanation. The cause covers the slice pattern, and the sentence was a cell-based argument.
- **FMT-PIPE-021 is cited in the Why and added to `Uses`.** The alternative was to repeat its content without the ID.

### Follow-up candidates
_None._
