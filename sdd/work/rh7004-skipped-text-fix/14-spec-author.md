Role: spec author
Commit: d80a483
Verdict: spec written

## Changed requirements

- RH7004-009 — The fix is withheld when the using declaration holds text the parser skips — clarified (finding 1 of `12-auditor.md`, decision 8). Only the `Why:` paragraph changed; the normative text, the conditions, and the examples stay:
  - First sentence: the text "usually ends up" in one of the two places; it said "stands" there, for every text.
  - The sentence on texts that do no harm now also names the cell of the finding: a `)` behind a declaration that is the last statement of its block, when the block's closing brace stands on the line of the `)`, would end up behind the new, empty block.

No change doc: no intended behavior changes. The rule page is unchanged. `src/` was not touched; the code comment's half of the finding is the cleaner's.

## Examples for the tests

_None new._

## Examples checked

The examples are unchanged and were not run again. For the cell the new text names, in LF and CRLF where `apply-fix.sh` runs both:

- Input, `using var s = new MemoryStream();` / `#pragma foo` / `) }`: `scripts/compile-fixture.sh` compiles; `scripts/apply-fix.sh RH7004` gives `no-fix-offered`.
- The text the fix would write, `using (var s = new MemoryStream())` / `{` / `}` / `#pragma foo` / `) }`, written by hand from the empty-block path of `TryCreateChanges`: compiles, so the text does no harm there.

`scripts/test.sh --project architecture` was not run: the edit adds or removes no requirement ID, `Uses` row, or code owner.

## Output questions

_None._

## Internal choices

- The exception is named instead of only softening the first sentence, so a reader sees which place it is. Alternative: "usually" alone.

## Follow-up candidates

_None new._
