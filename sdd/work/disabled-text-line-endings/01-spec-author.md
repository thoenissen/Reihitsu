Role: spec author
Commit: 6042ee271ecb04f4d46322948f1224bc2e7ab115
Verdict: spec written

## Changed requirements

- SHARED-FIX-008 — A fix keeps the document's line ending — clarified (no new ID, no change doc: every statement is today's behavior, and thoenissen/Reihitsu#912 round 9 item 12 confirmed it):
  - first paragraph: a line break inside disabled text stays as it is, also in the code the fix changes, and does not count in the detection. The break that ends the last line of disabled text is inside it; the break that ends a directive's line is not, also between two pieces of disabled text;
  - second paragraph: a fix that moves code without the formatter is withheld for a foreign line break inside disabled text too. "Any line break" already said so; the list behind it now names it;
  - `Why:` gives the reason for both.

No rule page changes: what the rules report and how a user fixes it stay the same.

## Examples for the tests

- SHARED-FIX-008, *disabled text inside the code the fix changes* (RH5403), in both directions: LF lines in a CRLF document and CRLF lines in an LF document.
- SHARED-FIX-008, the RH4106 sentence behind that example, in both directions. This is the issue's own example.
- SHARED-FIX-008, *disabled text inside code a fix moves without laying it out* (RH5406): withheld with the one foreign line break, offered without it.
- From the normative text, without a block of its own: disabled text whose line breaks outnumber those of the code does not change the detected line ending; and nested directives inside an excluded branch, whose own line breaks are normalized while the disabled lines around them are not.

## Examples checked

`scripts/apply-fix.sh` rewrites every fixture to one line ending, so it cannot show a mixed document. The runs below used it in a throwaway worktree of the commit above, outside the repository and since removed, with that rewrite replaced: each fixture ran once as written and once with CRLF and LF exchanged. The compared texts were extracted from the spec.

- SHARED-FIX-008, RH5403: diagnostic at (5,16)-(5,17) as marked; result equals the second block byte for byte in both directions; input and output compile (`scripts/compile-fixture.sh`).
- SHARED-FIX-008, RH5406: diagnostic at (6,13)-(10,18) as marked; no fix offered for the mixed document; with one line ending, the result equals the second block; both compile.
- SHARED-FIX-008, RH4106: result equals the second block of the SHARED-FIX-003 example with the break behind `return 0;` unchanged, in both directions; compiles.
- Detection: RH5403 with 13 foreign line breaks in disabled text and 3 in code, against 11 of the document's own: the result uses the document's own line ending in code and keeps the 13, in both directions.
- Nested directives: RH5403 with `#region`, `#endregion`, `#if`, `#endif`, a comment, and an empty line inside the `#if NEVER` branch, all with the foreign line ending: every directive line is normalized; the comment line, the statements, and the empty line keep theirs.
- `scripts/test.sh --project architecture`: 331 passed, 0 failed.

## Output questions

_None._

## Internal choices

- The main example uses RH5403, not the issue's RH4106: the rename changes only the identifiers, so the disabled text lies outside the code it changes and the requirement's scope sentence already excludes it. RH5403 formats the statement that holds the disabled text, which is the case the requirement has to decide. RH4106 is kept as a sentence. Alternative: RH4106 only.
- The clarification extends to the second paragraph (withheld moves), which the issue does not name, because otherwise the two paragraphs would list different kinds of content. Alternative: change the first paragraph only.
- SHARED-BRACE-003, RH7004, and RH7309 repeat "also one inside a literal or inside the text of a comment" for the same check and refer to SHARED-FIX-008; they are left as they are, since "a line break other than" already covers disabled text. Alternative: name disabled text in each.

## Follow-up candidates

_None._
