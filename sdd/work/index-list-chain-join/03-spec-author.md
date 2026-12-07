Role: spec author
Commit: 71883e8
Verdict: spec written

## Changed requirements

FMT-BREAK-014 — Indexer arguments and angle-bracket lists are joined — clarified (amends 51fa350, from decision 1 and `02-skeptic.md`).

- The general rule for joins stays: a line break that a requirement of this phase joins does not count.
- A line break the phase keeps counts (the binary operator wrap, FMT-BREAK-017).
- **I did not apply decision 1's "an element written on one line counts as one line".** At 71883e8 that rule is false, and writing it would change demanded output. A line break the phase *writes* into an element written on one line counts in these cases, and the list stays wrapped:
  - a nested conditional (FMT-BREAK-018), `this[c ? 1 : d ? 2 : 3,⏎2]`;
  - an object initializer (FMT-BREAK-021), `this[new P { X = 1 }.X,⏎2]`;
  - a collection initializer, `this[new List<int> { 1 }.Count,⏎2]`;
  - a switch expression, `this[i switch { 1 => 2, _ => 3 },⏎2]`.

  All are stable on a second pass (fixtures in /tmp/sa2142/w).
- The one line break the phase writes that does not count is the one behind a lambda's attribute list, and that holds whatever else of the element was wrapped. `this[[A] (int z) =>⏎z,⏎2]`, an element written over several lines, is joined to `this[[A]⏎(int z) => z, 2]` as well (/tmp/sa2142/la). A break the author wrote there and the phase keeps counts (the skeptic's r1).
- So the text states:
  - joined line breaks do not count;
  - kept ones count;
  - written ones count, also in a one-line element, with the one exception of the line break written behind a lambda's attribute list.

  This is the only wording I found that agrees with the code, the two `ListElementAttributeLayoutSinglePassTests` tests, and the written-break cases above.
- The idempotency slip is reworded. The first pass gives the final layout, and formatting that output again leaves it unchanged (FMT-PIPE-004). A list only a second pass joined breaks that requirement because formatting the first pass's output would still change it.
- Rewriter names and run order are removed.
- The example now shows six cases:
  - `x`: chain joined;
  - `z`: cast joined;
  - `w`: binary wrap kept;
  - `u`: later chain link written onto its own line by the chain layout (SHARED-CHAIN-005), list stays wrapped;
  - `t`: nested conditional written into a one-line element, list stays wrapped;
  - `v`: break written behind a lambda's attribute list, list joined.
- No change doc (clarification).

## Examples for the tests

FMT-BREAK-014: the new example block. `x` is the issue's input for the one-pass test. `v` duplicates `IndexerLambdaAttributeOpeningLineKeepsCollapsedList` in shape, with `(int x)` because a lambda with an attribute needs a parenthesized parameter list to compile (CS8916).

## Examples checked

- FMT-BREAK-014 example: I extracted the input and output from the spec to /tmp/sa2142/chk and ran `scripts/compile-fixture.sh`, which showed both compile. `scripts/format.sh` on the input gives exactly the output, and a second run is stable.
- `scripts/test.sh --project formatter --filter ListElementAttributeLayoutSinglePassTests`: 21 passed, the two named tests among them.
- `scripts/test.sh --project architecture`: 282 passed.

## Output questions

_None._ The wording keeps today's output for every case.

## Internal choices

- **I worded the rule differently from decision 1.** I wrote a general "written breaks count" with the one exception for the break behind a lambda's attribute list, not "a one-line element counts as one line". Decision 1's wording would demand that `this[c ? 1 : d ? 2 : 3,⏎2]` (and the initializer and switch-expression cases) be joined, which changes today's output. Alternative: the lead may prefer to leave an element that holds a lambda's attribute list undecided by FMT-BREAK-014 and defer it to thoenissen/Reihitsu#2149, instead of writing the exception into the spec. The exception does write down a pinned asymmetry, which decision 2 dropped as rare: the same element gives a different list layout depending on whether the author wrote the break.
- The text names no requirement for the line break written behind a lambda's attribute list, because I found none in the specs that states it. FMT-BREAK-027 covers declarations.

## Follow-up candidates

_None_ new. The lambda-attribute asymmetry is decision 2's dropped candidate. thoenissen/Reihitsu#2149 is where the one judgment of written breaks would remove the exception.
