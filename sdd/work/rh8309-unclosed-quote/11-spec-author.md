Role: spec author
Commit: 42dfeb2
Verdict: spec written

Repair round 2, the spec's part of finding 1 of 10-auditor.md. A clarification, no change doc. The prompt carried no intended fix or suspected cause.

## Changed requirements

- RH8309-010 — The fix is withheld when it would move an attribute value that runs to the end of the comment — clarified:
  - The normative sentence names the cause alone: the parser reads the value to the end of the comment because it finds no quote that closes it. Which quote opens the value does not matter, and a typographic quote never closes one.
  - A `cref` value with a prefix is text only behind a `"` or `'`; behind a typographic quote it ends on its own line, so the fix stays offered.
  - "A value without an opening quote" is now "a value with no quote in front of it".
  - One new example, *typographic quotes*.

No requirement ID, `Uses` row, or code owner changes, so the architecture tests were not run. The rule page stays as it is: a withheld fix is not described there.

## Examples for the tests

RH8309-010, the new example (`///`, withheld). From the normative text, each with a typographic opening quote:

- withheld: a `/** */` comment, and a custom element that moves with the reported one;
- offered: an element that keeps its position (`<remarks x=“1”>K</remarks>` as the last block), a value closed by `"` (`x=“1"`), and a prefixed `cref` value (`cref=“T:System.Exception the text`).

## Examples checked

Fixtures outside the repository, LF and CRLF, on the code that exists: `scripts/compile-fixture.sh`, and `scripts/apply-fix.sh RH8309` with and without `--diagnostics-only`. All compile. The typographic quotes in the spec are the bytes E2 80 9C and E2 80 9D.

- RH8309-010, new example: reported at (4,9)-(5,1), the marked span. Not built yet: today the fix is offered, with `invalid-result`.
- `/** */` form: today the fix is offered and writes `/** <summary x=“1”>S</summary>  <returns>R</returns>*/`, which makes `<returns>` part of the value; to be withheld.
- `x=‘1’`: `invalid-result` today; to be withheld.
- The three offered inputs above: sorted today, each element on its own line.
- `cref='T:System.Exception the text`: `no-fix-offered`, as the requirement states.

The examples that were there before are unchanged. The custom element was not run here; 10-auditor.md shows it failing.

## Output questions

_None._

## Internal choices

- The new example holds one comment; the other forms follow from the normative text. Alternative: one comment per form, which lists inputs the cause already covers.
- RH8309-004 stays as it is: its pointer already names the cause and no quote character.

## Follow-up candidates

_None._
