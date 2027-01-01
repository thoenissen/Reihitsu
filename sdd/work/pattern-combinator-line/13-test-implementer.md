Role: test implementer
Commit: fa1152c (the tests are commit b5893a4)
Verdict: tests written

Repair round 1, worklist item 2. The prompt carried no intended fix beyond the lead's recorded decisions.

**Finding for the lead, outside item 2: the check of a wrapped chain does not grow linearly (FC-046).** `ChainOfAnArmIsCheckedInLinearTime`, an existing test, failed in 3 of 4 runs on this head (bound 20, ratio 20.9 to 24.5, sizes 100 and 800). In a throwaway copy with the base size 300 instead of 100 (300 and 2400 combinators, LF; linear growth is a ratio of 8), one run gave:

| Test | Ratio on the unchanged rule | Result |
|---|---|---|
| `ChainWrappedBehindIsIsCheckedInLinearTime` | 39.0 | fails |
| `ChainOfAnArmIsCheckedInLinearTime` | 38.0 | fails |
| `ChainOfLoneCombinatorsAboveParenthesesIsCheckedInLinearTime` | 20.4 | fails |
| `ChainOnOneLineIsCheckedInLinearTime`, `ChainsNestedInParenthesesInATupleAreCheckedInLinearTime` | within 20 | pass |

All six cost tests passed at both sizes with the scratch rule described below, so linear growth is reachable at size 300. The base size of 100 was too small to show the growth reliably.

**Decision 11 carried out:** `BaseSize` is 300. One run of the cost tests on this head (300 and 2400 combinators, LF, bound 20):

| Test | Result | Ratio per check (processor time) |
|---|---|---|
| `ChainWrappedBehindIsIsCheckedInLinearTime` | fails | 38.9 |
| `ChainOfAnArmIsCheckedInLinearTime` | fails | 38.2 |
| `ChainOfLoneCombinatorsAboveParenthesesIsCheckedInLinearTime` | fails, close to the bound, so it may pass in another run | 20.2 |
| `ChainWithCommentsThatSpanLinesIsCheckedInLinearTime` | fails before the measurement: its input is still reported (batch 3, decision 10) | - |
| `ChainOnOneLineIsCheckedInLinearTime` | passes | within 20 |
| `ChainsNestedInParenthesesInATupleAreCheckedInLinearTime` | passes | within 20 |

## Tests

`…` stands for `RH5309PatternCombinatorsShouldBeFormattedCorrectly`. Every layout test runs under LF and CRLF. "red" was observed on this head: the test fails only because a combinator is reported that must not be.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `…AnalyzerTests.SpecExampleCombinatorInFrontOfACommentThatSpansLinesIsJudgedByThePlaceOfItsRightPattern` | RH5309-001, RH5309-007, SHARED-COMMENT-012 | `VerifyNoCodeFixIsOffered` | red |
| `….SpecExampleCombinatorBehindTheEndOfACommentIsJudgedByThePlaceTheCommentStartsAt` | RH5309-001, RH5309-002, SHARED-COMMENT-012 | same | red |
| `….SpecExampleCombinatorThatStartsItsLineInFrontOfACommentThatSpansLinesIsJudgedByThePlaceOfItsRightPattern` | RH5309-003, RH5309-007, SHARED-COMMENT-012 | same | red |
| `….SpecExampleLineBreakInsideACommentDoesNotWrapTheChain` | RH5309-004, SHARED-COMMENT-012 | same | red |
| `….SpecExampleFurtherCombinatorOfAChainThatIsNotWrappedIsNotReported` (decision 7, one line and tuple) | RH5309-004 | `Verify` | passes |
| `….CombinatorNextToACommentThatSpansLinesIsNotReportedInAChainThatIsNotWrapped` (10 rows) | RH5309-004, SHARED-COMMENT-012; FC-003, FC-021 | `Verify` | red |
| `….CombinatorInItsColumnNextToACommentThatSpansLinesIsNotReported` (6 rows) | RH5309-002, RH5309-003, SHARED-COMMENT-012; FC-003 | `Verify` | 5 rows red; "Combinator on a line of its own below the comment" passes |
| `….CombinatorOutsideItsColumnInFrontOfACommentThatSpansLinesIsReported` (2 rows) | RH5309-002, SHARED-COMMENT-012 | `VerifyNoCodeFixIsOffered` | passes |
| `….CombinatorNextToACommentThatSpansLinesIsReportedInAWrappedChain` (5 rows) | RH5309-004, SHARED-COMMENT-012 | same | passes |
| `….CommentOrDirectiveAboveAPatternThatStartsItsOwnLineKeepsTheReport`, new row "Brace below a comment that spans lines" | RH5309-003, RH5309-007 | same | passes |
| `…CodeFixTests.FixKeepsTheTriviaInFrontOfTheCombinator`, new row "Comment that spans lines above the combinator" | RH5309-006, RH5309-007 | `VerifyFixAllInOneIterationWithEndOfLine` | passes |
| `…WithheldFixTests.TriviaBehindACombinatorAtTheEndOfItsLineWithholdsTheFix` | RH5309-001, RH5309-007 | `VerifyNoCodeFixIsOffered` | passes |
| `…WithheldFixTests.TriviaBehindALoneCombinatorWithholdsTheFix` | RH5309-003, RH5309-007 | same | passes |
| `…AnalysisCostTests.ChainWithCommentsThatSpanLinesIsCheckedInLinearTime` | FC-046 | `LinearCostVerifier` | red: its input is reported today |

Changed for batch 3: in the two withheld-fix tests, the row "Block comment that spans lines" expected a report that is now gone. Its input with the right pattern on a line of its own below the comment replaces it, next to two new rows: the comment below the combinator, and a line comment behind the end of the comment.

Result on this head: 23 of the 243 tests outside the cost category fail, all with more diagnostics than expected. With a scratch rule in a throwaway worktree, now deleted, all 243 and the six cost tests pass, so no two tests contradict each other; the expected values come from the spec. `scripts/test.sh --project architecture`: 375 passed.

## Not covered, and why

- Decision 7, both `or` reported and the fixed output: pinned by the rows "Further combinator behind a pattern that spans lines" in `…AnalyzerTests` and `…CodeFixTests`. Only the unreported side was missing.
- Formatter tests: the formatter refuses code behind the end of such a comment (FMT-UNSUP-026), and its output does not change.
- A comment that spans lines inside a pattern, such as `{ A: /* one⏎two */ 1 } or 2`: the change concerns only the gaps next to a combinator, and no requirement says whether such a pattern spans several lines.
- Directives next to these comments: a directive ends its line in every case; the directive rows of the earlier tests pin both gaps.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5309"
scripts/test.sh --project cost --filter "FullyQualifiedName~RH5309"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
