Role: spec author
Commit: dbdf9ae6f46e26279f64c44f6b42c40f9e63098d
Verdict: spec written

Text cleanup, finding 2 of `15-auditor.md`. Wording only: no output, code, or test changes. The finding's suggested change was read as a suggestion; the wording was derived from FMT-USING-003, FMT-BREAK-064, and `UsingDirectiveOrderingRewriter`.

## thoenissen/Reihitsu#2252

### Changed requirements

- SHARED-USING-010 — A split-off directive takes the scope's indentation — clarified: in the first sentence, the formatter half covers only a directive that follows another using directive in the block the using-directive phase writes. The line start of the block's first directive in the formatter stays FMT-BREAK-064's.

### Examples for the tests

_None._ No example changed.

### Examples checked

_None._ No example changed.

## thoenissen/Reihitsu#2251

Nothing to do.

## Whole run

### Output questions

_None._

### Internal choices

- The condition names the block the phase writes, not the source. Reading the code, a first directive behind `extern alias X;` that sorting moves to a later position is also placed at the scope's indentation by the phase; "behind another using directive" in the source would leave it out. Not run on a fixture.
- No requirement ID is added to the sentence, so the `Uses` row stays as it is.

### Follow-up candidates

_None._
