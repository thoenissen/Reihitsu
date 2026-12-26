Role: spec author
Commit: 3604a7e
Verdict: spec written

Merge of `origin/main` (de3226e) into the branch. The change it brings is `using-comment-own-line` (FMT-USING-013). No code or test was touched, and no file that the merge staged without a conflict was changed.

## Changed requirements

- FMT-PIPE-030 — The using entry point organizes one scope's using block — both sides kept: the text of a comment in the block stays, with the whitespace at the end of its lines (ours); the one exception to "changes nothing else" is the whitespace behind the token in front of the block, which the line break of FMT-USING-013 replaces, and FMT-USING-011 states the exception for the indentation (main's).
- `Uses` rows of `cleanup.md`, `pipeline.md`, and `using-directives.md` — the union of both sides.

The other requirements main changed or added were merged without a conflict and read against ours. They agree:

- FMT-USING-013 removes whitespace trivia at the end of the text in front of the block, not whitespace in a comment's text: a comment that does not end its line ends in `*/`. So it does not touch FMT-CLEAN-012, nor what FMT-PIPE-030 leaves in a using block.
- FMT-CLEAN-010, changed by both sides in different sentences: main's covers the line break of FMT-USING-013, ours the reference to FMT-CLEAN-012.
- FMT-USING-013 says that SHARED-FIX-017 does not withhold the fixes. That holds with our text of SHARED-FIX-017 too, because the comment's line stays whole.
- The line break of FMT-USING-013 is the document's line ending by FMT-PIPE-007, with our count.

`requirement-ids.txt`: compared by script with the headings of all specs; none missing, none too many, sorted, no duplicate. `Affected requirements` of our change doc, compared with the requirements that differ from `origin/main`, and that of main's, compared with those that differ from our head before the merge: none missing, none too many in either. FMT-CLEAN-010 and FMT-PIPE-030 stand in both. No change doc was edited.

## Examples for the tests

_None._ No requirement gained new behavior.

## Examples checked

Seven fixtures that combine both changes: `// v`, a `/* */` comment on two lines that ends on the directive's line below a blank line, and `///` lines, each with spaces at its line ends, behind a `;`; `// v` with spaces behind a `{` and behind a `/* */` header on two lines; `U+FEFF` at the end of `// v`; and a `/* */` comment with eleven `\r\n` in an `\n` file.

- `scripts/compile-fixture.sh`: all seven compile.
- `scripts/format.sh`: every comment starts its line, no whitespace at a line end is left, `U+FEFF` stays, and the last fixture gets `\r\n` everywhere. A second run changes nothing.
- `scripts/apply-fix.sh RH7207`, under LF and CRLF: the comment starts its line and keeps its whitespace, and the whitespace behind the `;` or `{` goes. No fix is offered behind the header, as FMT-USING-013 states.
- `scripts/build.sh`: 0 warnings, 0 errors.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed. The other test projects were not run on the merged tree.

## Output questions

_None._

## Internal choices

- FMT-PIPE-030 names our list of what stays first and main's exception behind it, so the exception reads as one to the whole list.

## Follow-up candidates

_None._
