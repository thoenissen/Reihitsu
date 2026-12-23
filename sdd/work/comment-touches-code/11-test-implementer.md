Role: test implementer
Commit: 9e50c77
Verdict: tests written

Follow-up after the merge of `origin/main` (3e10c61), for item 2 of `09-spec-author.md`. No new test.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ExpressionBodySemicolonCommentTests.SpacesInFrontOfTheCommentsBehindTheSemicolonStayAndAMissingSpaceIsInserted` (was `GapsInFrontOfTheCommentsBehindTheSemicolonStayAsWritten`) | FMT-STRUCT-006, FMT-STRUCT-026, FMT-SPACE-046 (tag added) | `AssertRuleResult` | passes; expects `} // y` for `=> 2;// y`, and still `}    // x` for `=> 1;    // x`. With the old assertion it failed (`09-spec-author.md`). Name and summary state the new behavior |

## Scenarios (bug fix)
_N/A._

## Not covered, and why
The 15 other test files of the merge need no change. A search of all 16 files for a comment that touches the character in front of it or behind it, also at the start of a `DataRow` string, found only two kinds of hit in the other files: text of documentation comments, and `*/` in front of `;`, `,`, `)`, or `>`, with a space in front of the comment, where no space is missing. In the class changed here, the input and output above were the only code that touches a comment.

## Commands
Run in a scratch worktree, since removed, at 9e50c77 with this test change and the implementer's uncommitted build repair of `RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.cs`, without which the tree does not compile:

- `scripts/test.sh --project formatter --filter "FullyQualifiedName~ExpressionBodySemicolonCommentTests"`: 22 passed, 0 failed.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed.

The analyzer test files of the merge were searched, not run in this pass; `09-spec-author.md` reports their run.

## Follow-up candidates
_None._
