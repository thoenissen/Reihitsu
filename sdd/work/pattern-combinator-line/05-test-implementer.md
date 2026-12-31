Role: test implementer
Commit: 46fabb1
Verdict: tests written

The tests compile only once `RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzer` and `RH5309PatternCombinatorsShouldBeFormattedCorrectlyCodeFixProvider` exist; until then `Reihitsu.Analyzer.Test`, and `Reihitsu.ArchitectureTests` with it, does not build.

**Finding for the lead: two examples of the spec contradict the unchanged SHARED-FIX-017.** That requirement withholds every fix that would change a line on which a comment shares the line with code, and says it applies in addition to a requirement that states a comment does not withhold a fix. It gives exactly one output, "reported, no fix offered", for:

| Place | Input | The example says |
|---|---|---|
| RH5309-006, second pair, `b` | `x is 1⏎/* note */ or⏎2` | joined to `/* note */ or 2` |
| RH5309-007, last pair, `b` | `x is 1 /* one */ or⏎2` | `x is 1 /* one */⏎or 2` |
| RH5309-007, last pair, `N(…)` | `N(x is 1 or⏎2, x + /* one */ y)` | fixed |

The tests follow SHARED-FIX-017: these inputs are tested as withheld, and the rest of the two pairs as written, with the comment of `N(…)` on a line the fix does not change. The spec author has to amend the three examples and, in RH5309-006, the words "also behind a comment that starts the line" (the shape is fixed only where RH5104 does not report the comment, such as in an interpolated string over several lines, which is tested). The spec author's check called the formatter directly, so it did not meet this requirement. The change doc and the rule page show none of the three inputs.

## Tests

`…` stands for `RH5309PatternCombinatorsShouldBeFormattedCorrectly`. Every layout test runs under LF and CRLF.

"red" was observed against an empty rule that reports nothing: the test fails because the expected RH5309 diagnostics are missing. "guard" tests assert that nothing is reported and pass against an empty rule.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `…AnalyzerTests.SpecExampleCombinatorAtTheEndOfALineIsReported` | RH5309-001, RH5309-005 | `Verify` | red |
| `….SpecExampleCombinatorOutsideItsColumnIsReported` | RH5309-002, RH5309-005 | `Verify` | red |
| `….SpecExampleCombinatorBehindACommentInItsColumnIsNotReported` | RH5309-002, SHARED-COMMENT-011 | `Verify` | guard |
| `….SpecExampleCombinatorOutsideItsColumnIsReportedInAForHeaderAndInATuple` | RH5309-002 | `Verify` | red |
| `….SpecExampleCombinatorWithoutItsRightPatternIsReported` | RH5309-003, RH5309-005 | `Verify` | red |
| `….SpecExampleCombinatorAboveAPatternThatStartsItsOwnLineIsNotReported` | RH5309-003 | `Verify` | guard |
| `….SpecExampleCombinatorAboveAPatternThatJoinsItIsReported` | RH5309-003 | `Verify` | red |
| `….SpecExampleCombinatorInTheMiddleOfALineIsReportedInAChainWrappedAtAnotherOne` | RH5309-004, RH5309-005 | `Verify` | red |
| `….SpecExampleCombinatorNextToAPatternThatSpansSeveralLinesIsReported` | RH5309-004, RH5309-005 | `Verify` | red |
| `….SpecExampleCombinatorOfAChainThatIsNotWrappedIsNotReported` | RH5309-004 | `Verify` | guard |
| `….CombinatorInTheRightPlaceIsNotReported` (6 rows) | RH5309-002 | `Verify` | guard |
| `….CombinatorOutsideItsColumnIsReported` (9 rows) | RH5309-002; FC-003 | `Verify` | red |
| `….CommentThatStartsTheLineIsJudgedInThePlaceOfTheCombinator` (4 rows) | RH5309-002, SHARED-COMMENT-011 | `Verify` | red / guard |
| `….CombinatorBehindTheClosingLineOfACommentIsReported` (2 rows) | RH5309-002, SHARED-COMMENT-012; FC-021 | `VerifyNoCodeFixIsOffered` | red |
| `….DirectiveInFrontOfTheCombinatorDoesNotMatter` (3 rows) | RH5309-002; FC-020 | `Verify` | red / guard |
| `….CombinatorAboveAPatternThatStartsItsOwnLineIsNotReported` (6 rows) | RH5309-003 | `Verify` | guard |
| `….CombinatorAboveAPatternThatJoinsItIsReported` (8 rows) | RH5309-003 | `Verify` | red |
| `….CommentOrDirectiveAboveAPatternThatStartsItsOwnLineKeepsTheReport` (4 rows) | RH5309-003, RH5309-007; FC-019 | `VerifyNoCodeFixIsOffered` | red |
| `….CombinatorInTheMiddleOfALineIsReportedInAWrappedChain` (9 rows, decision 7 among them) | RH5309-004 | `Verify` | red |
| `….CombinatorInTheMiddleOfALineIsNotReportedNextToAnotherPatternThatSpansLines` (4 rows) | RH5309-004 | `Verify` | guard |
| `….CombinatorNextToAPatternThatSpansLinesIsNotReportedInAJoinedChain` (6 rows) | RH5309-004 | `Verify` | guard |
| `….CombinatorOfAJoinedChainWithALineBreakNextToAnotherOneIsReported` (2 rows) | RH5309-004 | `Verify` | red |
| `….CombinatorBehindBracesInAJoinedConstructIsReported` (5 rows, the body of a `for` among them) | RH5309-004; FC-002 | `Verify` | red |
| `….CombinatorWithoutARightPatternOnOneLineIsNotReported` | RH5309-001 | `Verify` | guard |
| `…CodeFixTests.SpecExampleFixLaysOutTheWholeChain` | RH5309-006 | `VerifyFixAllInOneIterationWithEndOfLine` | red |
| `….FixJoinsALoneCombinatorAndMovesOneAboveABrace` (spec pair without `b`) | RH5309-006 | same | red |
| `….SpecExampleFixFormatsTheCodeInsideThePatterns` | RH5309-006, SHARED-FIX-006 | same | red |
| `….SpecExampleFixWritesTheChainOnOneLineInAForHeaderAndInATuple` | RH5309-006 | same | red |
| `….SpecExampleFixLeavesTheParenthesesAroundTheChain` | RH5309-006, SHARED-FIX-006 | `VerifyCodeFixWithEndOfLine` | red |
| `….FixIsOfferedForACommentOutsideTheRefusedPlaces` (spec pair, amended as above) | RH5309-007 | `VerifyFixAllInOneIterationWithEndOfLine` | red |
| `….SpecExampleFixIsOfferedForAnIsOnTheLineItsTestedExpressionStartsOn` | RH5309-008 | same | red |
| `….FixLaysOutTheWholeChain` (7 rows) | RH5309-006; FC-007 | same, one single fix | red |
| `….FixLaysOutAChainInsideAnotherConstruct` (14 rows) | RH5309-001, RH5309-006; FC-027 | same | red |
| `….FixWritesAJoinedChainOnOneLine` (5 rows) | RH5309-006 | same | red |
| `….FixKeepsTheTriviaInFrontOfTheCombinator` (3 rows) | RH5309-006, RH5309-007; FC-004, FC-020 | same | red |
| `….FixLeavesTheCodeAroundTheChain` (4 rows) | RH5309-006, SHARED-FIX-006; FC-030 | same | red |
| `….FixKeepsStrings` (2 rows) | RH5309-006; FC-022 | same | red |
| `….FixJoinsALoneCombinatorBehindACommentWithItsRightPattern` | RH5309-006, RH5309-007 | `VerifyCodeFixWithEndOfLine` | red |
| `….FixAllLaysOutNestedChainsAndTwoChainsOnOneLine` | RH5309-006, SHARED-FIX-002; FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | red |
| `…WithheldFixTests.SpecExampleTriviaBehindACombinatorWithholdsTheFix` | RH5309-007, SHARED-FIX-010 | `VerifyNoCodeFixIsOffered` | red |
| `….SpecExampleIsBelowTheStartOfItsTestedExpressionWithholdsTheFix` | RH5309-008 | same | red |
| `….TriviaBehindACombinatorAtTheEndOfItsLineWithholdsTheFix` (11 rows) | RH5309-001, RH5309-007; FC-005, FC-019 | same | red |
| `….TriviaBehindALoneCombinatorWithholdsTheFix` (11 rows) | RH5309-003, RH5309-007; FC-005, FC-019 | same | red |
| `….TriviaInsideTheFormattedNodeWithholdsTheFix` (9 rows) | RH5309-007, SHARED-FIX-010; FC-043 | same | red |
| `….CommentInsideTheIsExpressionWithholdsTheFixInAnInterpolatedString` | RH5309-007, SHARED-FIX-010; FC-043 | same | red |
| `….CommentOnALineTheFixWouldChangeWithholdsTheFix` (4 rows) | SHARED-FIX-017 | same | red |
| `….TriviaOutsideTheFormattedNodeDoesNotWithholdTheFix` (3 rows) | RH5309-007 | `VerifyFixAllInOneIterationWithEndOfLine` | red |
| `….IsBelowTheStartOfItsTestedExpressionWithholdsTheFix` (3 rows) | RH5309-008 | `VerifyNoCodeFixIsOffered` | red |
| `….NoFixIsOfferedInAFileWithASyntaxError` | SHARED-FIX-011 | `VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded` | red |
| `GetFixAllScenario` of the three classes above | Fix All support | `BatchCodeFixTestsBase` | red |
| `…FormatterTests.VerifyFormatterLaysOutTheChain` | RH5309-001, RH5309-002, RH5309-004, FMT-BREAK-017, FMT-INDENT-019 | `VerifyFormatter` | red |
| `….VerifyFormatterJoinsLoneCombinatorsWithTheirRightPatterns` | RH5309-003, FMT-BREAK-017, FMT-BREAK-022 | `VerifyFormatter` | red |
| `….VerifyFormatterFormatsTheCodeInsideThePatterns` | RH5309-004, FMT-BREAK-017, FMT-BREAK-022 | `VerifyFormatter` | red |
| `….VerifyFormatterWritesTheChainOnOneLineInAForHeaderAndInATuple` | RH5309-001, FMT-BREAK-099, FMT-BREAK-100 | `VerifyFormatter` | red |
| `….CombinatorsAboveADelimiterTheFormatterStartsOnItsOwnLineAreNotReported` | RH5309-003, SHARED-DIAG-010; FC-013 | `VerifyFormatter` | guard |
| `….CombinatorsOfAConstructTheFormatterKeepsOnSeveralLinesAreNotReported` (header over 150 characters, tuple with a comment) | RH5309-002, RH5309-003, SHARED-DIAG-010; FC-013 | `Verify` and `FormatterPass` | guard |
| `….CombinatorsInTheMiddleOfALineThatTheFormatterKeepsAreNotReported` | RH5309-004, SHARED-DIAG-010; FC-013 | `VerifyFormatter` | guard |
| `…AnalysisCostTests` (5 tests: a chain behind `is`, on one line, in an arm, of lone combinators above parentheses, and chains nested in parentheses in a tuple) | FC-046 | `LinearCostVerifier` | not run against the empty rule |
| `CostTestCategoryTests` (existing, list extended by the cost class) | - | - | passes once the rule exists |

How the tests were checked, in a throwaway worktree that is deleted: the expected values come from the spec; every test passes at least once together (209 of 209, cost tests included) against a scratch rule, so no two tests contradict each other; against an empty rule, 163 of the 204 tests outside the cost category fail, all on missing diagnostics; removing the guard of RH5309-007, that of RH5309-008, or the `is` expression as the context makes the tests of that requirement fail. The cost tests went red for a scratch rule with quadratic steps. `scripts/test.sh --project architecture` passed there (375 of 375).

## Not covered, and why

- Message, title, rule page, package README, `.editorconfig` entry: pinned by `AnalyzerPackageMetadataTests`, `AnalyzerResourcesTests`, `CodeFixResourcesTests`, and `RuleSeverityTests.EditorConfigListsEveryShippedRule`.
- The line length a fix formats with (SHARED-FIX-014): `CodeFixMaximumLineLengthTests` checks every call in the source.
- A reported tab (SHARED-FIX-015): decided in the shared base of the code fixes, which existing tests tagged SHARED-FIX-015 cover through other rules.
- Existing formatter tests: the formatter's output does not change, so none is changed.
- A right pattern missing while a line break follows (`x is 1 or⏎)`): no requirement states whether it is reported; the fix is withheld by the syntax error, which is tested.
- A combinator behind a comment that starts behind the left pattern and ends on the combinator's line (`x is 1 /* a⏎b */ or 2`): the spec does not say which line the combinator counts on; rare, and the formatter refuses it.
- FC-018, FC-023, FC-024, FC-025, FC-036, FC-045: no name, type, or member is read or renamed. FC-010 to FC-012, FC-038 to FC-042: no formatter phase and no unsupported shape changes. FC-029: no key/value layout.
- The cost of the fix: it is one call of the formatter per diagnostic, as for the neighboring rules; the cost of the formatter is not part of this change.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5309"
scripts/test.sh --project cost --filter "FullyQualifiedName~RH5309"
scripts/test.sh --project architecture
```

## Follow-up candidates

- The line-break phase, run alone on the formatter's output `var a = (o is P⏎and⏎{⏎// note⏎A: 1,⏎B: 2⏎},⏎1);`, returns a trailing space behind `P` (FMT-PIPE-027). The formatter's whole output is stable. Damages no user code; `no corpus hit`. Reachable through whole-document formatting.
