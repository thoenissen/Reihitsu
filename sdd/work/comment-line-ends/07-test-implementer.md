Role: test implementer
Commit: de7d4e9
Verdict: tests written

Correction of the two disputed tests of `06-implementer.md`, as rows 10 and 11 of `Decisions taken` in `00-lead.md` decide. No production code was changed. The prompt carried copied background messages; none was used as an instruction.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ReihitsuFormatterNodeTrailingLineEndTests.WhitespaceAtTheEndOfACommentBehindATargetThatEndsTheDocumentIsRemoved` | FMT-CLEAN-012, FMT-PIPE-010 | `AssertFormatsUnderEveryLineEnding` | pass |
| `CommentBelowMultiLineTrailingBlockCommentTests.InsertsBlankLineWhenTrailingBlockCommentBreaksWithLineSeparator` | FMT-EOL-005 | `AssertRuleResult` | pass |

- First test: `using System;` and a blank line now stand in front of the class in the input and the expected text, so each variant holds line breaks that decide its line ending (FMT-PIPE-007). The assertions are otherwise the same.
- Second test: the `U+2028` inside the comment is now expected as the file's line ending, under LF and CRLF. The summary says so, and the test, which had no tag, is tagged with FMT-EOL-005. The expected blank line is unchanged.

## Scenarios (bug fix)
Not a bug fix.

## Not covered, and why
- A document without any line break, where FMT-PIPE-007 falls back to the machine's line ending: that part of the requirement is unchanged, and the first test no longer reaches it.
- The two tests were not run against the code before the implementation. `06-implementer.md` records how both failed with their old expectations on the current code.

## Commands
- `scripts/format.sh --force <the two files>`: formats nothing.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~ReihitsuFormatterNodeTrailingLineEndTests|FullyQualifiedName~CommentBelowMultiLineTrailingBlockCommentTests"`: 49 of 49 pass.
- `scripts/test.sh --project architecture`: 368 of 368 pass.

## Follow-up candidates
_None._
