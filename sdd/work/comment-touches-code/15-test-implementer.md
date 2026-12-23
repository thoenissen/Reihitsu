Role: test implementer
Commit: 566a64b (head the tests ran on; the tests are in the commit of this handover)
Verdict: reproduced

Finding 1 of `14-auditor.md`, decided as row 14 of `00-lead.md`. Expected values come from RH5111-006 (a wrapped link stands in the anchor's column), FMT-PIPE-010 (the text in front of the target stays, a missing space included), FMT-PIPE-017, and FMT-SPACE-046.

## Tests
RH5111 tests are in `RH5111AssignmentsMustHaveProperLineBreaksConditionalAccessTests`, formatter tests in `ReihitsuFormatterNodeColumnTests`. Every test loops over LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixAlignsAWrappedMemberUnderTheAnchorBehindACommentThatTouchesCode` (10 rows) | RH5111-006, FMT-PIPE-010, FMT-PIPE-017, FMT-SPACE-046 | `VerifyCodeFixWithEndOfLine` | red, all rows |
| `VerifyFixInsertsTheMissingSpaceOfACommentInsideTheAssignmentOnly` (3 rows) | RH5111-006, FMT-PIPE-010, FMT-PIPE-017, FMT-SPACE-046 | `VerifyCodeFixWithEndOfLine` | red: "Comments in front of and inside the assignment", "Wrapped member and wrapped argument"; green: "Comment inside the assignment alone" |
| `VerifyFixKeepsTheLayoutBesideACommentThatMovesNoAnchor` (3 rows) | RH5111-006, FMT-PIPE-017 | `VerifyCodeFixWithEndOfLine` | green |
| `ChainTargetBehindACommentThatTouchesCodeAlignsTheWrappedLinkUnderTheWrittenAnchor` | FMT-PIPE-010, FMT-PIPE-017, FMT-SPACE-046 | `AssertFormatsTargetWithContext` | red |
| `ParameterTargetBehindCommentsThatTouchCodeAlignsTheWrappedOperatorUnderTheValue` | FMT-PIPE-010, FMT-PIPE-017, FMT-SPACE-046 | `AssertFormatsTargetWithContext` | green |
| `EnumMemberTargetBehindCommentsThatTouchCodeAlignsTheWrappedOperatorUnderTheValue` | FMT-PIPE-010, FMT-PIPE-017, FMT-SPACE-046 | `AssertFormatsTargetWithContext` | green |

## Scenarios (bug fix)
Each red test differs from its expected text only in the column of the wrapped lines. The tests stop at LF, their first line ending; CRLF was observed with `scripts/apply-fix.sh RH5111` for all 12 red RH5111 inputs, with the same columns. The formatter test is observed red under LF only.

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| `a/* c */?.B`, `a/** d */?.B`, `v[0/* c */]?.B`, `a.B/* c */?.B`, `a?.B/* c */?.B`, `a/* c */.B?.B`, `a/* c */?.B[0]⏎.B.C` | LF, CRLF | RH5111 fix | reproduced | link one column right of the `?` |
| `v[/* c */0]?.B`, `a/* c *//* d */?.B` (not in the finding's list) | LF, CRLF | RH5111 fix | reproduced | one column right |
| `v[0/* c */]/* d */?.B` (the finding had it by reading only) | LF, CRLF | RH5111 fix | reproduced | two columns right: the missing spaces add up |
| `a/* c */?.B[0/* i */]⏎.C` | LF, CRLF | RH5111 fix | reproduced | the inner space is written as expected; the link is one column right |
| `a/* c */?.B⏎.C =⏎ 1/* i */ + N(1,⏎ 2)` | LF, CRLF | RH5111 fix | reproduced | link and wrapped argument one column right |
| `a/* c */?.B[0/* i */]⏎.C = 5`, target behind the `?`, context the whole chain | LF | `FormatNodeInDocumentWithContextAsync` | reproduced | link one column right |

## Not covered, and why
- `a.E(1/* c */)?.B`, `a.E(/* c */1)?.B`, `N(a/* c */, a?.B⏎.C = 1)`: their anchor or their context stands clear of the comment, the same side as the green rows "Comment in front of the chain" and "Space written".
- `a?/* c */.B`, `a/* c */?[0]⏎.C`: no fix is offered (`14-auditor.md`), so no column is written.
- `a  .B?.B` and other extra whitespace in front of the anchor: a follow-up candidate in `00-lead.md`, outside this run.
- RH3208 with a comment that touches the target from outside: pinned by `WithContextCommentThatTouchesTheTargetStaysAndOneInsideItGetsItsSpace` at the same entry point.
- Fix All: each assignment has its own context, and the class changes a column only; `VerifyFixAllLaysOutEveryAssignmentBehindAConditionalAccess` pins the batch.

## Commands
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5111AssignmentsMustHaveProperLineBreaksConditionalAccessTests"`: 12 failed, 40 passed.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~ReihitsuFormatterNodeColumnTests"`: 1 failed, 60 passed.
- `scripts/test.sh --project architecture`: 367 passed.

## Follow-up candidates
_None._
