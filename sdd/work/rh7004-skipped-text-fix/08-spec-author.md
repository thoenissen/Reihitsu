Role: spec author
Commit: 26b3785
Verdict: spec written

## Changed requirements

- RH7004-009 — The fix is withheld when the using declaration holds text the parser skips — clarified (repair of finding 1 of `07-spec-checker.md`). ID, title, normative sentence, examples, and `Uses` are unchanged. Every place that promised the fix without limit now states only what this requirement decides:
  - First bullet, last sentence: skipped text in the trivia of any other token "does not meet this condition". That the text stays, or moves with its line, is stated for where the fix is offered.
  - Second bullet: text in a documentation comment and the words on the line of a directive "do not meet this condition", instead of "do not withhold the fix". The old wording was false as well: a directive in front of the `;` withholds the fix for another reason (`DIRSEMI` below).
  - New coverage sentence behind the bullets: for an input that does not meet the condition, the requirement specifies an offered fix only in its examples and leaves every other such input unspecified.
  - Fix All sentence: the condition is decided for each using declaration on its own, and the text is no reason to leave a declaration that does not hold it uncorrected; before, the others "are corrected as usual".
  - `Why:`, last sentence: removing the stray token removes this reason to withhold the fix; before, "the fix is back".

The input of the finding is not in the spec. The rule page and the code are unchanged; no change doc, since no intended behavior changes.

## Examples for the tests

_None new._ The examples of RH7004-009 and the tests derived from them are unchanged.

## Examples checked

All blocks of RH7004-009, inputs and outputs, were taken from the spec without the markup and run with the three inputs below: `scripts/compile-fixture.sh`: 14 of 14 compile. `scripts/apply-fix.sh RH7004`, LF and CRLF alike:

- RH7004-009, the three refused blocks: `no-fix-offered`. In the block with `M` and `N`, the run stops at the first.
- RH7004-009, the three "other side" pairs: `fixed`, and each diff gives the example's output.
- RH7004-009, Fix All pair: the second declaration is fixed and the first stays, as the example shows.
- The input of finding 1: `no-fix-offered`, as the finding says; the changed text makes no claim about it.
- `DIRSEMI`, `using var o = a` / `#pragma foo )` / `;`: `no-fix-offered`, although the input holds no text the parser skips.
- Skipped `)` inside a moved block and behind the last moved statement: `fixed`; both move with their lines.

`scripts/test.sh --project architecture`: 375 passed, 0 failed.

## Output questions

_None._

## Internal choices

- The coverage sentence follows `sdd/README.md`, *Claim only what is verified*. The alternative, naming the other conditions that can withhold the fix, would describe the input the lead decided not to specify.

## Follow-up candidates

_None new._
