Role: test implementer
Commit: ec329b7
Verdict: tests written

Correction of the disputed tests of 06-implementer.md, and direct tests of the new public methods. No asserted output changed, and no assertion is violated by the implementation. On the tree with these tests: Analyzer focused run 593 passed, 0 failed (before: 17 failed); Core class 65 passed, 0 failed, 55 of them new; architecture 367 passed.

The prompt pointed to the implementer's explanations and tried corrections. Each explanation was checked by a run of the unchanged tests and the stack traces; none was taken over unchecked.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpacingNextToCommentsTests.VerifyGapWithACommentBehindTheTokenIsNotReported`, RH6005 conversion-operator row | SHARED-SPACING-001 | own compilation | green |
| RH6002 `VerifyFixCorrectsOnlyTheSideWithoutAComment`, `VerifyFixKeepsACommentThatEndsOrSpansTheLine` (LF, CRLF) | RH6002-006, SHARED-SPACING-002 | `VerifyEachCodeFixWithEndOfLine` | green |
| RH6002 `VerifyFixOfAnAlignmentCommaCorrectsOnlyTheSideWithoutAComment` (LF, CRLF) | RH6002-003, RH6002-006, SHARED-SPACING-002 | same | green |
| RH6016 `VerifyFixCorrectsOnlyTheSideWithoutAComment`, `VerifyFixKeepsACommentThatSpansTheLineOfTheSymbol` (LF, CRLF) | RH6016-005, SHARED-SPACING-002 | same | green |
| RH6016 `VerifyFixAllClosesTheGapBetweenTwoSymbolsNextToComments` (LF, CRLF) | RH6016-005, SHARED-SPACING-002; FC-008 | `Verify` with one Fix All iteration, then `ApplyCodeFixAsync` twice | green |
| RH6021 `VerifyFixCorrectsOnlyTheSideWithoutAComment`, `VerifyFixKeepsACommentThatSpansTheLineOfTheColon` (LF, CRLF) | RH6021-005, SHARED-SPACING-002 | `VerifyEachCodeFixWithEndOfLine` | green |
| `AdjacentTokenSpacingUtilitiesTests.TouchesCommentInFrontReturnsTrueWhenTheWhitespaceEndsAtAComment`, `…ReturnsFalseWhenTheWhitespaceEndsAtATokenOrALineBreak`, `TouchesCommentInFrontDecidesTheFirstToken` | SHARED-SPACING-001; FC-003 | parsed source | green |
| `….TouchesCommentBehindReturnsTrueWhenTheWhitespaceEndsAtAComment`, `…ReturnsFalseWhenTheWhitespaceEndsAtATokenOrALineBreak`, `TouchesCommentBehindDecidesTheLastToken` | SHARED-SPACING-001; FC-003 | parsed source | green |
| `….GetWhitespaceBehindReturnsTheSpacesAndTabsBehindTheToken`, `GetWhitespaceBehindReturnsNullWithoutWhitespaceOrNextToAComment` | SHARED-SPACING-001; FC-003 | parsed source | green |

## Disputed tests

1. RH6005 row: confirmed. The control without a gap reads `operatorlong` and does not compile. The target type is now `(int, int)`, which may stand directly behind the keyword; the comment cells and the expected IDs are the same.
2. Seven tests, 14 cases: confirmed. All 14 pass the markup-based verification and fail only at the comparison after one single fix. `VerifyEachCodeFixWithEndOfLine` applies one fix per marked diagnostic to the raw text, and checks the line endings after each fix and the exact end result.
3. RH6016 Fix All: confirmed. The third single fix finds no diagnostic. The test keeps the raw check the implementer's trial dropped: it asserts the exact raw text after the first and after the second single fix, for LF and CRLF, next to the one Fix All iteration.

## Red checks

In a temporary worktree, since removed:

- Corrected Analyzer tests on the production code of ed33df4: the RH6005 row and 12 of the 16 corrected fix cases are red, each on a diagnostic that must go or a fix side that must differ.
- The other 4 cases are green there: RH6002 `VerifyFixOfAnAlignmentCommaCorrectsOnlyTheSideWithoutAComment` and RH6016 `VerifyFixKeepsACommentThatSpansTheLineOfTheSymbol`. 05-test-implementer.md lists them as red; they were red through the helper only. They pin a fix result that was already right and must stay.
- Core tests on changed copies of `AdjacentTokenSpacingUtilities`: run limited to spaces and tabs, 3 red; comment lookup removed, 4 red; comment check of `GetWhitespaceBehind` removed, 5 red.

## Not covered, and why

- A token without a syntax tree: the methods take the source text of the token's tree, and no caller passes a detached token.
- The comment sides of the two `Determine…Spacing` methods have no Core test: RH6016 and RH6021 `VerifySidesWithACommentAreNotReported` and the shared matrix pin them.

## Commands

```shell
scripts/test.sh --configuration Debug --project core --filter "ClassName~AdjacentTokenSpacing"
scripts/test.sh --configuration Debug --project analyzer --filter "ClassName~RH600|ClassName~RH601|ClassName~RH602|ClassName~RemoveWhitespaceRun|ClassName~SpacingNextToComments"
scripts/test.sh --configuration Debug --project architecture
```

## Follow-up candidates

_None._
