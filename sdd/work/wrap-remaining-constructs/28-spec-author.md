Role: spec author
Commit: 5f0bbed
Verdict: spec written

Repair round 1, decisions 22 and 23, for thoenissen/Reihitsu#2229 and thoenissen/Reihitsu#2230. Wording and one example; no output changes.

## Changed requirements

- FMT-BREAK-099 — The header of a `for` statement is on one line or one part per line — clarified. Decision 22: a line break counts between the start of a construct's first token and the start of its last one, so a plain string over several lines that ends the construct does not stack it and an interpolated one does. Decision 23: the line break next to a comment can come from the wrap or from a phase that lays out what the wrap broke.
- FMT-BREAK-099 also names, at the lead's request (`29-test-implementer.md`), that a conditional expression that ends with a plain string over several lines is spread all the same, because FMT-BREAK-018 requires it; item 29 of the change doc says so too. Checked with the formatter at 80: `a ? d : @"b⏎c"` in an initializer puts `?` and `:` on lines of their own.
- FMT-PIPE-042 — A document wrapped by width is laid out by the phases again — clarified with decision 23.
- FMT-BREAK-077 — clarified with decision 23, at the lead's request after the first hand-over: the header is laid out again when a gap next to a comment gets a line break because of the wrap, not only when the wrap breaks it. `sdd/formatter-architecture.md` said the same of the marks and is corrected too; a search of the formatter specs, the architecture document, and the change doc found no other place.
- Change doc: item 29 and the decision on question 15 state both.
- Finding 1 of `31-spec-checker.md` repaired: `What`, item 29, and the paragraph on code fixes of the change doc name the `or`/`and` pattern chain (decision 20), and item 29 has an example with its output before and after. No requirement changes.

## Examples for the tests

- FMT-BREAK-099, the new example with the two strings that end a `&&` chain.

## Examples checked

- FMT-BREAK-099, new example: formatted at 80 with the Release build of the CLI from 5f0bbed's sources; the output is the example's, a second run changes nothing. Input and output compile (`scripts/compile-fixture.sh`).
- `scripts/test.sh --no-build --project architecture`: 367 passed.
- Change doc, item 29, pattern chain: "before" is the output of `origin/main` (1787428), "after" that of the Release build of HEAD, both at 80; a second run changes nothing; input and output compile.

## Output questions

_None._

## Internal choices

- No example for `new[] /* c */ {`: no requirement decides that layout and the lead asked only for a stable one, so the text names the gap as a cause and shows no output.

## Follow-up candidates

_None._
