Role: spec author
Commit: d553165
Verdict: spec written

Carries out batch 4 of `Maintainer answers` and row 18 of `Decisions taken`. No code or test was touched.

## Changed requirements

- FMT-CLEAN-012 — No whitespace at the end of a comment's line — changed: whitespace in a comment is what Unicode defines as white space; every other character is text and stays, `U+FEFF` and `U+001A` as explanation. Whitespace behind a closing `*/` is outside the comment and stays FMT-CLEAN-001's.
- FMT-CLEAN-013 — No whitespace at the end of a line of disabled text — changed: the same definition, with a sentence on the two characters.
- FMT-DOC-008, FMT-DOC-009, FMT-DOC-010, FMT-DOC-016, FMT-DOC-019, FMT-DOC-020, FMT-PIPE-032, RH8307-001, RH8307-004 — back to their text at 0793fd7. The three spec files are identical to 0793fd7.
- Change doc — back to 0793fd7, plus one paragraph in `What`, decision 9, and one rejected alternative. No visible change is listed, because the output for the two characters is that of `main`. `Affected requirements` was compared by script with the requirements that differ from `origin/main`: none missing, none too many.

Unchanged: FMT-CLEAN-001, FMT-CLEAN-005, FMT-CLEAN-009, FMT-CLEAN-011 (code and directive lines).

RH8402-002, RH8402-003, and SHARED-FIX-017 follow without a text change, because they take their whitespace from FMT-CLEAN-012: at the end of a header's line, the two characters count in the comparison, as on `main`.

## Examples for the tests

- FMT-CLEAN-012, the example "the other side", for both characters
- FMT-CLEAN-013, by its text: `int _b;` with the character in disabled text
- FMT-DOC-009, by its text, the maintainer's shown outputs: the character behind `<remarks>`, and alone in front of `</remarks>`, gets a `///` line of its own
- FMT-CLEAN-011, as on `main`: a comment on a directive's line still loses the character

For the implementer: `LineEndingUtilities.TrimLineEnds` also trims directive lines in `CleanupPhase`, where the compiler's definition of whitespace must stay. `LineEndingUtilities.RemoveWhitespaceAtEnd`, and `RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzer`, use `SyntaxFacts.IsWhitespace` for the text of comments.

## Examples checked

One fixture per character, holding the cases above, a line with nothing but the character in a `/* */` comment and in disabled text, and `// end` at the end of the file.

- `scripts/compile-fixture.sh`: all four files compile.
- `scripts/format.sh` on `origin/main`: every character in a comment and in disabled text stays, and the documentation elements get the outputs the maintainer was shown. The character behind `/* c */`, behind code, and at the end of `#if DEBUG // why` is removed. A second run changes nothing, and both characters give the same result.
- `scripts/format.sh` on the branch: not built yet; it still removes the characters in comments and disabled text.
- FMT-CLEAN-012, three spaces behind the character: not built yet. `main` keeps the spaces, as it keeps all whitespace at the end of a comment.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions

_None._

## Internal choices

- The definition names Unicode's white space and not "whitespace between two tokens, except two characters": an exception list would be the special handling the maintainer rejected.
- FMT-CLEAN-009 says that a `U+FEFF` on a blank line "anywhere else in the text" is removed. FMT-CLEAN-012 now states that this is about lines of code. The alternative, narrowing FMT-CLEAN-009 itself, would touch a requirement about code lines.
- The maintainer's messages copied into my prompt as background agree with `00-lead.md`, which I worked from.

## Follow-up candidates

_None._
