Role: spec author
Commit: 13a6ec1
Verdict: text written

## Changed requirements

- SHARED-ATTR-005 — A comment or directive after the list blocks the report — clarified: only its `Why:`. No normative sentence, example, or `Uses` row changed; every ID the text names was already listed.

Verified with `scripts/format.sh` on fixtures under `/tmp/fx/in` (outside the repository; every fixture compiles; the second run on `Decl` and `Below` changed nothing):

| Owner | Trivia behind `]` | Formatter |
|---|---|---|
| class, struct, interface, record, delegate, enum member, constructor, method, `return:` list, property, indexer, event with accessors, local function, accessor, file attribute list, a list in front of another list | `/* c */` on the line of `]`, next token on that line | breaks the line behind the comment (`Decl`, `More`) |
| field, event field | the same | input refused, FMT-UNSUP-004 (`Field`, `Event`) |
| class, method, enum member, accessor, local function, delegate, file attribute list; not every pair of kinds | `//`, comment or multi-line comment that puts the next token on a later line, directive, disabled text | gap left as written (`Below`, `More`, `Multi`); a field was run with `#pragma` only |
| parameter, type parameter | `/* c */` on one line | stays on the line |
| parameter, type parameter | the next token on a later line behind a comment or a directive; disabled text for a parameter | not joined |

- "The fix replaces that whole gap": SHARED-ATTR-008, SHARED-ATTR-010, and `TargetAttributePlacementCodeFixProviderBase`, which clears the trivia on both sides of the gap.
- "Only a comment can share the line with both": a directive, and so disabled text, ends its line, so the next token stands on a later line.
- Not run: enum, union, operator, conversion operator, and destructor.

## Examples for the tests

_None._

## Examples checked

- SHARED-ATTR-005 — examples unchanged. The input `[A] /* c */ class C` quoted in the `Why:` — `scripts/format.sh`, `scripts/compile-fixture.sh`, and `scripts/apply-fix.sh --diagnostics-only RH5505` on `Decl`: output as quoted, compiles, no diagnostic.

Checks: `LANE CHECK: confirmed — claimed docs, diff needs docs`; `scripts/test.sh --project architecture` passed (331).

## Output questions

_None._

## Internal choices

- The file attribute list case (FMT-BREAK-064) is covered by the general wording and not cited, which avoids a new `Uses` row; the alternative is to cite it.

## Follow-up candidates

_None._ The rules' silence on `[A] /* c */ class C` is what SHARED-ATTR-005 requires.
