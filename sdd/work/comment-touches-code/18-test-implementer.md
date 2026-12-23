Role: test implementer
Commit: 00c9f83 (head the tests ran on; the tests are in the commit of this handover)
Verdict: tests written

Rows 14 and 15 of `00-lead.md`. Expected values come from RH5111-006: the wrapped link stands in the column of the anchor `?` as written, and the code in front of the assignment is not changed.

## Tests
All in `RH5111AssignmentsMustHaveProperLineBreaksConditionalAccessTests`, each row under LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixAlignsAWrappedMemberUnderTheAnchorBehindACommentThatTouchesCode`, 3 new rows: `a/* c */ ?.B`, `a[0,/* c */1]?.B`, `(a/* c */+ a)?.B` | RH5111-006, FMT-PIPE-010, FMT-PIPE-017, FMT-SPACE-046 | `VerifyCodeFixWithEndOfLine` | green |
| `VerifyFixAlignsAWrappedMemberUnderTheAnchorBehindSpacingThatFormattingTheDocumentChanges` (3 rows): `a  .B?.B`, `a[0,  1]?.B`, `(a+a)?.B` | RH5111-006, FMT-PIPE-010, FMT-PIPE-017 | `VerifyCodeFixWithEndOfLine` | green |

No existing assertion or row changed. The class `A` in the shared test document gained a two-argument indexer and a `+` operator, so the new receivers compile.

`ReihitsuFormatterNodeColumnTests`: the summaries of `DeclaratorTargetBehindItsTypeAndSeveralSpacesKeepsThem…` and `LocalFunctionTargetBehindALabelAndSeveralSpacesKeepsThem…` no longer say that the context's layout reduces the spaces, and no longer name the "second way" of FMT-PIPE-017. The other summaries that name a way describe line breaks, joins, or moved lines, which the repair did not change.

## Proof that the tests bite
Run in a scratch worktree, since removed, with `src` as stated:

| `src` | Result | New rows that fail |
|---|---|---|
| before 224d290 | 17 failed, 41 passed | 5 of 6: all but `a/* c */ ?.B` |
| 224d290 with a narrower guard that withholds only the comment space in front of the target | 7 failed, 51 passed | 6 of 6 |

`a/* c */ ?.B` passes without the repair: the space added in front of the comment and the one removed behind it cancel out. The row pins the choice of the wider guard, not the original defect.

## Not covered, and why
- The same shapes at the formatter entry point: the RH5111 fix calls `FormatNodeInDocumentWithContextAsync`, and one position comparison in `HorizontalSpacingRewriter.VisitToken` decides all of them. `ChainTargetBehindACommentThatTouchesCodeAlignsTheWrappedLinkUnderTheWrittenAnchor` pins that entry point.
- Fix All: pinned by `VerifyFixAllLaysOutEveryAssignmentBehindAConditionalAccess`.

## Commands
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5111AssignmentsMustHaveProperLineBreaksConditionalAccessTests"`: 58 passed, 0 failed.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~ReihitsuFormatterNodeColumnTests"`: 61 passed, 0 failed.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed.

## Follow-up candidates
_None._
