Role: spec author (repair round)
Commit: fe89818dd9102f9b61093d34e0e964f3ff9466aa (plus the diff committed with this handover)
Verdict: text written

Worklist: finding 1 of `02-spec-checker.md`. It holds, and the text is corrected.

## Changed requirements

No requirement is added, changed, or retired. `sdd/specs/analyzer/RH3002.md`, *Non-goals*, last bullet, second sentence: "the reported pairs inside it" is now "the reported pairs inside it that the code fix removes (RH3002-009)". No other text changed.

Evidence:

- Read: `ParsesAsWrittenWithoutParentheses` selects a nested pair only when it is reported and `IsFixable`, and always adds the checked pair itself.
- Run: `/tmp/rh3002inner/inner.cs` repeats that selection and calls the analyzer's own `IsFixable` and `CreateReplacement` by reflection. The outer pair of `s = ((/* c */ a));` gives `s = (/* c */ a)`; that of `s = ((a));` gives `s = a`. The program copies the selection; the private method's own root was not observed.
- Run: `scripts/apply-fix.sh --diagnostics-only RH3002 /tmp/rh3002innerfix` reports both pairs of the first input, LF and CRLF.

`scripts/test.sh --project architecture`: 331 passed. `scripts/lane-check.sh docs --head worktree`: `LANE CHECK: confirmed — claimed docs, diff needs docs`. No C# file changed in this round.

## Examples for the tests

_None._

## Examples checked

_None; the bullet's example is unchanged._

## Output questions

_None._

## Internal choices

- The sentence refers to RH3002-009 for which pairs the fix leaves, instead of naming comments and directives again.

## Follow-up candidates

_None._
