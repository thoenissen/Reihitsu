# Second merge of main into thoenissen/Reihitsu#2441

- Issue thoenissen/Reihitsu#1433; lane behavior-change; the change was published before. Maintainer's request: merge `main` and resolve conflicts.
- `git merge origin/main` (0e7e719) is in progress in the working tree, not committed. One conflict: `src/Reihitsu.Analyzer/Core/CommentPositionUtilities.cs`.
- Both sides restructured `IsDocumentingComment`: this branch extracted `GetDocumentationStartIndex`, used by the RH5104 analyzer; `main` (thoenissen/Reihitsu#2443) extracted `GetDocumentingCommentsStart`. The behavior of both sides stays: the specs of both sides hold after the merge, RH5104-009 among them.
- Next: implementer resolves and commits the merge; cleaner; then CI.

## Decisions taken

- The implementer's resolution (`01-implementer.md`) is accepted; `main` was merged once more (4d58ae3, no conflict).
- `RH6009OpeningBracesMustBeSpacedCorrectlyFormatterTests.VerifyFormatterSeparatesThePropertyPatternBraceFromACommentBehindABracket` fails on `main` too: thoenissen/Reihitsu#2445 added it, and thoenissen/Reihitsu#2440 decided that RH6009 does not report a gap that touches a comment (RH6009-001, SHARED-SPACING-001). The requirement decides the output, so the test is corrected in this pull request, which could not pass its CI otherwise.
- Next: test implementer for that test, cleaner, CI.
