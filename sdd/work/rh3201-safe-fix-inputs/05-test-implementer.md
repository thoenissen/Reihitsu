Role: test implementer
Commit: 115f810
Verdict: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md`, `02-spec-author.md`, `03-skeptic.md`, `04-spec-author.md`, the change doc `sdd/changes/2026-12/rh3201-comment-at-line-start-keeps-indentation.md`, and the specs RH3201, RH3001, RH3005, RH3101, RH3105. Expected values come from the spec examples, answer 1A and its answered pattern (decisions 3 and 4), and SHARED-FIX-002; none from a patched copy of the code. No production code is touched.

Focused run on this tree (tests only, production unchanged): 280 tests in the five classes, 261 passed, 19 failed. All 19 are RH3201-008 tests, and each fails on the change doc's *Before* versus *After* (code in column 0 or 1 instead of the line's indentation), except `FixAllOfACommentFollowedByAnEmptySingleLineCommentRemovesTheLine` (see below). `scripts/test.sh --project architecture`: 282 passed; `EveryRequirementOfAnEnforcedSpecIsCovered` now passes for RH3201-008.

## Tests

All in `tests/Reihitsu.Analyzer.Test/Clarity/`. "Both" = LF and CRLF. `VerifyCodeFixUnderBothLineEndings` runs `VerifyCodeFixWithEndOfLine` (markup verify with re-analysis, plus the raw text of one `ApplyCodeFixAsync`); `VerifyFixAllInOneIterationUnderBothLineEndings` runs `VerifyFixAllInOneIterationWithEndOfLine` (single fixes one after another in document order, and one Fix All iteration in document, project, solution, both equal to the expected text); `AssertFixOfSecondCommentUnderBothLineEndings` applies the fix of the second `/* */` comment alone through `TryApplyCodeFixAtAsync`. The three are new private helpers of the RH3201 class.

### RH3201 (`RH3201CommentsMustContainTextAnalyzerTests.cs`)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixOfCommentInFrontOfAMemberKeepsTheIndentation` (was `FixOfCommentInFrontOfCodeRemovesTheIndentation`, untagged characterization asserting ` int _a;`; rewritten to `    int _a;`, skeptic cell 6) | RH3201-008 | VerifyCodeFixUnderBothLineEndings | fail (` int _a;` in column 1) |
| `FixOfCommentDirectlyInFrontOfCodeAtTheStartOfALineKeepsTheIndentation` (`        /**/x++;`) | RH3201-008 | VerifyCodeFixUnderBothLineEndings | fail (column 0) |
| `FixOfCommentFollowedByASpaceAtTheStartOfALineKeepsTheIndentation` (`/* */ x++;`) | RH3201-008 | VerifyCodeFixUnderBothLineEndings | fail (column 1) |
| `FixOfCommentFollowedByATabAtTheStartOfALineKeepsTheIndentation` (`/**/\tx++;`, cell 8) | RH3201-008 | VerifyCodeFixUnderBothLineEndings | fail (`\tx++;` at line start) |
| `FixOfCommentAtTheStartOfALineIndentedWithTabsKeepsTheTabs` (`\t\t/**/x++;`, cell 7) | RH3201-008 | VerifyCodeFixUnderBothLineEndings | fail (column 0) |
| `FixOfCommentAtTheStartOfALineIndentedWithSpacesAndATabKeepsTheIndentation` (`    \t/**/ x++;`) | RH3201-008 | VerifyCodeFixUnderBothLineEndings | fail (column 1) |
| `FixOfCommentSpanningTwoLinesDirectlyInFrontOfCodeKeepsTheIndentation` (`/*` / `*/x++;`, cell 3) | RH3201-008, FC-027 | VerifyCodeFixUnderBothLineEndings | fail (column 0) |
| `FixOfCommentSpanningTwoLinesFollowedByASpaceAndCodeKeepsTheIndentation` (`/*` / `*/ x++;`, cell 9) | RH3201-008, FC-027 | VerifyCodeFixUnderBothLineEndings | fail (column 1) |
| `FixOfCommentInFrontOfASingleLineCommentKeepsTheIndentation` (`/**/ // note`, cell 4) | RH3201-008, FC-019 | VerifyCodeFixUnderBothLineEndings | fail (column 1) |
| `FixOfCommentInFrontOfABlockCommentKeepsTheIndentation` (`/**/ /* note */ x++;`) | RH3201-008, FC-019 | VerifyCodeFixUnderBothLineEndings | fail (column 1) |
| `FixOfCommentInFrontOfATripleSlashDocumentationCommentKeepsTheIndentation` (class body, `/**/ /// <summary>A</summary>`) | RH3201-008, FC-019 | VerifyCodeFixUnderBothLineEndings | fail (column 1) |
| `FixOfCommentInFrontOfADelimitedDocumentationCommentKeepsTheIndentation` (class body, `/**/ /** <summary>A</summary> */`) | RH3201-008, FC-019 | VerifyCodeFixUnderBothLineEndings | fail (column 1) |
| `FixOfCommentAtTheStartOfAContinuationLineKeepsTheIndentation` (`return 1` / `/**/+ a;`, cell 10) | RH3201-008 | VerifyCodeFixUnderBothLineEndings | fail (column 0) |
| `FixOfCommentInColumnZeroLeavesTheCodeInColumnZero` (spec column-0 example, cell 5) | RH3201-008, FC-003 | VerifyCodeFixUnderBothLineEndings | pass (unchanged output) |
| `FixAllKeepsTheIndentationOfEveryLineThatStartsWithAComment` (the spec's four-method example, four diagnostics) | RH3201-008, SHARED-FIX-002 | VerifyFixAllInOneIterationUnderBothLineEndings | fail (iterative path, change doc *Before*) |
| `FixAllOfTwoCommentsSeparatedByASpaceInFrontOfCodeKeepsTheIndentation` (`/**/ /**/x++;`, cell 12) | RH3201-008, SHARED-FIX-002, FC-008 | VerifyFixAllInOneIterationUnderBothLineEndings | fail (iterative path, column 0) |
| `FixAllOfTwoAdjacentCommentsInFrontOfCodeKeepsTheIndentation` (`/**//**/x++;`, cell 12) | RH3201-008, SHARED-FIX-002, FC-008 | VerifyFixAllInOneIterationUnderBothLineEndings | fail (iterative path, column 0) |
| `FixAllOfTwoCommentsWithSpacesBetweenThemAndTheCodeKeepsTheIndentation` (`/**/ /**/ x++;`, cell 13) | RH3201-008, SHARED-FIX-002, FC-008 | VerifyFixAllInOneIterationUnderBothLineEndings | fail (iterative path, column 1) |
| `FixAllOfACommentSpanningTwoLinesAndASecondCommentKeepsTheIndentation` (`/*` / ` */ /**/ x++;`, cell 15) | RH3201-008, SHARED-FIX-002, FC-008 | VerifyFixAllInOneIterationUnderBothLineEndings | fail (iterative path, column 1) |
| `FixAllOfACommentFollowedByAnEmptySingleLineCommentRemovesTheLine` (`/**/ //`, cell 14) | RH3201-008, SHARED-FIX-002, FC-008 | VerifyFixAllInOneIterationUnderBothLineEndings | fail — see note below |
| `FixOfCommentTouchingANumberAndAnOperatorRemovesTheCommentAlone` (`return 1/**/+a;`) | RH3201-005 | VerifyCodeFixUnderBothLineEndings | pass |
| `FixOfSecondCommentWithWhitespaceBehindItCountsTheFirstCommentAsCode` (second comment of `        /**/ /**/ x++;` → `        /**/ x++;`) | RH3201-005 | AssertFixOfSecondCommentUnderBothLineEndings | pass |
| `FixOfSecondCommentDirectlyInFrontOfCodeCountsTheFirstCommentAsCode` (second comment of `        /**/ /**/x++;` → `        /**/ x++;`) | RH3201-007 | AssertFixOfSecondCommentUnderBothLineEndings | pass |
| `AdjacentCommentsDirectlyInFrontOfAnIdentifierKeepTheWhitespaceInFrontOfThem` (`return /**//**/a;` → `return a;`, single fixes and Fix All) | RH3201-007, SHARED-FIX-002 | VerifyFixAllInOneIterationUnderBothLineEndings | pass |

**Cell 14 note (FC-008, exists on the unchanged production code).** On this tree the iterative single-fix path of `FixAllOfACommentFollowedByAnEmptySingleLineCommentRemovesTheLine` passes (the line is removed), and the test fails in `Context: Fix all in document`: one Fix All application leaves an empty line where `        /**/ //` stood. So Fix All already differs from the single fixes here before any production change — the case the skeptic flagged as unverified. The expected value (line removed) is the single fixes one after another, as SHARED-FIX-002 requires. Cells 13 and 15 fail on the iterative path first, so their Fix All result is not observed yet; the same test decides it once the iterative path holds.

### Generic-name safe sides (existing behavior; all pass)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH3001NotOperatorShouldNotBeUsedAnalyzerTests.NegationAfterGreaterThanBehindALessThanOrEqualArgumentIsFixed` (`M(G <= A, B > !x switch …)`) | RH3001-007 | Verify | pass |
| `RH3001NotOperatorShouldNotBeUsedAnalyzerTests.NegationAfterGreaterThanBehindALessThanWithAnAdditionIsFixed` (`M(G < A + 1, B > !x switch …)`) | RH3001-007 | Verify | pass |
| `RH3005UseReadableConditionsAnalyzerTests.ConstantLeftArgumentBeforeAGreaterThanOrEqualArgumentIsFixed` (`M(Max > G, B >= (7))`) | RH3005-008 | Verify | pass |
| `RH3005UseReadableConditionsAnalyzerTests.ConstantLeftArgumentWithAnAdditionBeforeAGreaterThanArgumentIsFixed` (`M(Max > G + 1, B > (7))`) | RH3005-008 | Verify | pass |
| `RH3101…AnalyzerTests.BaseOperandAfterLessThanBeforeAGreaterThanLiteralArgumentIsFixed` (`M(A < base.B, D > 7)`) | RH3101-005 | Verify | pass |
| `RH3101…AnalyzerTests.BaseOperandAfterLessThanBeforeALessThanArgumentIsFixed` (`M(A < base.B, D < (7))`) | RH3101-005 | Verify | pass |
| `RH3101…AnalyzerTests.BaseOperandOfAnAdditionAfterLessThanBeforeAGreaterThanArgumentIsFixed` (`M(A < base.B + 1, D > (7))`) | RH3101-005 | Verify | pass |
| `RH3105DoNotPrefixLocalMembersWithThisAnalyzerTests.QualifiedOperandAfterLessThanBeforeAGreaterThanLiteralArgumentIsFixed` (`M(A < this.B, D > 7)`) | RH3105-005 | Verify | pass |
| `RH3105DoNotPrefixLocalMembersWithThisAnalyzerTests.QualifiedOperandAfterLessThanBeforeALessThanArgumentIsFixed` (`M(A < this.B, D < (7))`) | RH3105-005 | Verify | pass |
| `RH3105DoNotPrefixLocalMembersWithThisAnalyzerTests.QualifiedOperandOfAnAdditionAfterLessThanBeforeAGreaterThanArgumentIsFixed` (`M(A < this.B + 1, D > (7))`) | RH3105-005 | Verify | pass |

## Not covered, and why

- **Already pinned (coverage first):** RH3001-007 `M(G > A, …)` — `NegationAfterGreaterThanWithoutALessThanInFrontIsFixed`; RH3005-008 `M(Max > G, B > 7)` — `ConstantLeftArgumentWhoseSwapStillReadsAsAComparisonIsFixed`. The other side of each RH3201-008 boundary (FC-003): a comment alone on its line — `EmptyMultiLineCommentIsReportedAndFixed`, `EmptySingleLineCommentIsReportedAndFixed`; a multi-line comment alone on its lines — `FixOfBlockCommentSpanningSeveralLinesLeavesNoEmptyLine`, `FixLeavesNoEmptyLineBehindTheOpeningBraceWhereAMultiLineCommentStood`; code in front of the comment — `FixOfCommentDirectlyInFrontOfAnIdentifierKeepsTheWhitespaceInFrontOfIt`, `FixOfCommentWithWhitespaceOnBothSidesRemovesTheWhitespaceInFrontOfIt`, `FixOfCommentDirectlyInFrontOfAnIdentifierKeepsTheTabInFrontOfIt`. `return 1 /**/+a;` → `return 1 +a;` takes the same RH3201-007 path as `FixOfCommentDirectlyInFrontOfAnOperatorKeepsTheWhitespaceInFrontOfIt` (`a + /**/+b`). Each spec example of RH3201-008 appears both as its own single-fix test and inside the Fix All test of the whole example block.
- **Existing tests asserting a changed output:** `rg` for RH3201 across `tests/` finds only `RH3201CommentsMustContainTextAnalyzerTests.cs`; in it, only `FixOfCommentInFrontOfCodeRemovesTheIndentation` asserted the old line-start output, and it was rewritten (above). No other test asserts a column-0/column-1 result of the fix. No test asserted the generic-name outputs differently.
- **Skeptic's optional neighbours** `return 1/**/ +a;`, `return /**/ /**/a;`, `return\t/**//**/a;`: not added. They are code-in-front shapes of RH3201-005/RH3201-007 whose paths (the `removalStart > line.Start` branch) the pinned tests above and `AdjacentCommentsDirectlyInFrontOfAnIdentifierKeepTheWhitespaceInFrontOfThem` already reach; the change does not touch the code-in-front side.
- **Follower `{ x++; }`** (skeptic's probe row): code like `x++;`; the follower axis matters only as "spaces and tabs or not" in the fix's text decision, so no separate test.
- **Form feed in the indentation:** left undecided and untested by decision 6.
- **Matrices / failure classes:** *Trivia in a gap* — `/* */`, `/** */`, `///`, `//` followers covered; the directive member cannot follow a comment on its line and stay a directive (skeptic), so unreachable. *Both sides of a removed token*, *Parents of the handled node*, *Picking the last element*, *Converted type*, *Tokens that touch*, *Cost*, ordering and tab-width matrices: do not apply (the fix removes trivia by text, has no node dispatch, no type read, no new walk; the generic-name tests only pin existing behavior). FC-013/FC-014: RH3201 is a content rule and the formatter is not involved (skeptic), so no formatter parity or idempotency test. FC-018/FC-036 (naming), FC-022–FC-025, FC-038–FC-043 (no unsupported shape declared): do not apply. FC-007 (one-pass convergence) is covered by every `Verify`-based test, which re-analyzes the fixed code; FC-017 by exact-text assertions under LF and CRLF.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3201"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3001|FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3005|FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3101|FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3105"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._ The cell-14 Fix All difference exists on the unchanged production code but is inside this run's class (RH3201-008 with SHARED-FIX-002) and is covered by `FixAllOfACommentFollowedByAnEmptySingleLineCommentRemovesTheLine`; the lead decides it as the skeptic's handover anticipates.
