Role: test implementer
Commit: d35ab45c
Verdict: tests written

`Reihitsu.Analyzer.Test` does not compile on this commit, because the four types of RH5120 and RH5121 (the `Code owners` of their specs) do not exist. `Reihitsu.ArchitectureTests` references that project, so it does not build either. `Reihitsu.Formatter.Test` builds.

How each test was seen to fail: in a throwaway clone under `/tmp`, with types of these names that report nothing and everything else as on this branch. There, 136 of 433 test cases of the analyzer filter below, 2 of 5 cost tests, and 3 of 19 formatter tests failed, each on a missing diagnostic or on the expected text, and none on a compile error or a missing helper. Every test also passes in a throwaway prototype, the architecture tests included (375 passed). The expected values come from the spec examples, copied by script from the spec files, or were derived from the requirement the test names before anything ran; none was taken from the prototype's output, and none had to be corrected to it.

## Tests

Class names stand in bold above their tests. "Expected now" is the result with the two rules present and reporting nothing. Each `BatchCodeFixTestsBase` class also runs its Fix All scenario, which fails now.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| **`RH5120EmbeddedStatementsMustStartOnTheirOwnLineFormatterTests`** | | | |
| `VerifyFormatterFixesViolation` | SHARED-DIAG-010 | `VerifyFormatter` | fails |
| **`RH5121ElseMustStartOnItsOwnLineFormatterTests`** | | | |
| `VerifyFormatterFixesViolation` | SHARED-DIAG-010 | `VerifyFormatter` | fails |
| **`RH5403StatementMustNotBeOnSingleLineFormatterTests`** | | | |
| `VerifyFormatterLaysOutEmptyBlocks` | SHARED-DIAG-010 | `VerifyFormatter` | fails |
| **`EmbeddedStatementRuleCostTests`** | | | |
| `LoopsNestedBelowEachOtherAreAnalyzedInLinearTime` | FC-046 | `AssertAnalysisGrowsLinearlyAsync` | fails |
| `ElseIfChainIsAnalyzedInLinearTime` | FC-046 | `AssertAnalysisGrowsLinearlyAsync` | fails |
| `RegisteringTheFixOfTheInnermostLoopGrowsLinearly` | FC-046 | `AssertRegistrationGrowsLinearlyAsync` | see below the table |
| `RegisteringTheFixOfTheLastElseOfAChainOnOneLineGrowsLinearly` | FC-046 | `AssertRegistrationGrowsLinearlyAsync` | see below the table |
| `RegisteringTheFixOfTheLastElseOfAChainOverSeveralLinesGrowsLinearly` | FC-046 | `AssertRegistrationGrowsLinearlyAsync` | see below the table |
| **`EmbeddedStatementRuleOrderTests`** | | | |
| `ChainBehindALoopHeaderOnOneLineGetsOneLayoutInEveryOrder` | RH5120-004, RH5121-004, RH5403-003 | `VerifyEveryOrderAsync` | fails |
| `LoopWithTheBracesOfItsElseIfOnTheirOwnLinesGetsTheSameLayout` | RH5120-005, RH5121-004, RH5403-003 | `VerifyEveryOrderAsync` | fails |
| `IfWithABlockBehindALoopHeaderGetsOneLayoutInEveryOrder` | RH5120-004, RH5120-005, RH5403-003 | `VerifyEveryOrderAsync` | fails |
| `TwoHeadersAboveOneBlockGetOneLayoutInEveryOrder` | RH5120-005 | `VerifyEveryOrderAsync` | fails |
| `LoopInsideAnUnbracedBodyOnOneLineWaitsForItsBraces` | RH5120-008 | `VerifyEveryOrderAsync` | fails |
| `LoopInsideABlockOnOneLineWaitsForTheLinesOfTheBlock` | RH5120-008 | `VerifyEveryOrderAsync` | fails |
| `ElseInsideCodeOnOneLineWaitsForTheLinesAroundIt` | RH5121-007 | `VerifyEveryOrderAsync` | fails |
| `ElseInsideABlockOnOneLineWaitsForTheLinesOfTheBlock` | RH5121-007 | `VerifyEveryOrderAsync` | fails |
| `WrappedConditionBehindAnElseIsAlignedByItsOwnRule` | RH5121-003 | `VerifyEveryOrderAsync` | fails |
| **`RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzerTests`** | | | |
| `BodiesOfTheSevenOwnersAreReported` | RH5120-001, RH5120-003 | `Verify` | fails |
| `BodiesOfTheAwaitFormsAreReported` | RH5120-001 | `Verify` | fails |
| `KindOfTheBodyAndCodeAroundTheHeaderDoNotMatter` | RH5120-001 | `Verify` | fails |
| `BodyBelowItsHeaderIsNotReported` | RH5120-001 | `Verify` | passes |
| `OwnerIsReportedWhereverItStands` | RH5120-001 | `Verify` | fails |
| `OwnerAmongTopLevelStatementsIsReported` | RH5120-001 | `Verify` | fails |
| `EmptyStatementIsNotReported` | RH5120-002 | `Verify` | passes |
| `EachNestedBodyIsReportedOnItsWholeStatement` | RH5120-003 | `Verify` | fails |
| `NonVerbatimInterpolationIsNotReportedBeforeCSharp11` | RH5120-007 | `Verify` | passes |
| `NonVerbatimInterpolationIsReportedInCSharp11` | RH5120-007 | `Verify` | fails |
| `VerbatimInterpolationIsReportedInEveryLanguageVersion` | RH5120-007 | `Verify` | fails |
| **`RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixTests`** | | | |
| `BodyMovesOneLevelDeeperAndKeepsItsCode` | RH5120-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `BodiesOfTheSevenOwnersMove` | RH5120-004 | `VerifyEachCodeFixWithEndOfLine` | fails |
| `BodiesOfTheAwaitFormsMove` | RH5120-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `BodyThatSpansLinesMovesAsOnePiece` | RH5120-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `BodyMovesUnderAnOwnerThatDoesNotStartItsLine` | RH5120-004 | `VerifyCodeFixWithEndOfLine` | fails |
| `WhileOfADoThatCannotKeepItsLinesIsLaidOut` | RH5120-004 | `VerifyCodeFixWithEndOfLine` | fails |
| `LambdaInTheConditionOfADoGetsNoBraces` | RH5120-004, FMT-PIPE-045 | `VerifyCodeFixWithEndOfLine` | fails |
| `CodeBehindTheOwnerStaysOnItsLine` | RH5120-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `WhileOfADoOnItsOwnLineTakesTheColumnOfTheDo` | RH5120-004, FMT-BREAK-074 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `OwnersInASectionAndInALambdaAreLaidOutFromTheirColumn` | RH5120-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `OwnersAmongTopLevelStatementsAreLaidOut` | RH5120-004 | `VerifyEachCodeFixWithEndOfLine` | fails |
| `CommentDirectiveAndBlankLineInTheBodyStay` | RH5120-004 | `VerifyCodeFixWithEndOfLine` | fails |
| `StringLiteralsInTheBodyKeepTheirValue` | RH5120-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| **`RH5120EmbeddedStatementsMustStartOnTheirOwnLineLaidOutBodyTests`** | | | |
| `BodyWrittenFromTheOwnersLineIsLaidOut` | RH5120-005, FMT-PIPE-045 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `CodeInsideALaidOutBodyGetsNoBraces` | RH5120-005, FMT-PIPE-045, FMT-BREAK-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `LineBreakThatMovesAcrossTwoTokensLaysTheBodyOut` | RH5120-005 | `VerifyCodeFixWithEndOfLine` | fails |
| `BodyWhoseOnlyLaterLineIsJoinedKeepsItsCode` | RH5120-005 | `VerifyCodeFixWithEndOfLine` | fails |
| `LaterLineInTheColumnOfTheOwnerDecidesWhetherTheBodyKeepsItsLines` | RH5120-005 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `ResultDoesNotDependOnWhetherTheOuterOrTheInnerBodyIsFixedFirst` | RH5120-005 | `ApplyCodeFixesAtInOrderAsync` | fails |
| **`RH5120EmbeddedStatementsMustStartOnTheirOwnLineWithheldCodeFixTests`** | | | |
| `FixIsWithheldForACommentOnTheLineOfTheBody` | RH5120-004, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| `FixIsWithheldBehindALabelWithACommentInFrontOfIt` | RH5120-006 | `VerifyNoCodeFixIsOffered` | fails |
| `FixIsOfferedBehindALabelWithoutAComment` | RH5120-006 | `VerifyCodeFixWithEndOfLine` | fails |
| `FixIsWithheldInsideCodeReportedForStandingOnOneLine` | RH5120-008 | `VerifyNoCodeFixIsOffered` | fails |
| `FixIsWithheldInsideEveryFunctionBodyOnOneLine` | RH5120-008 | `VerifyNoCodeFixIsOffered` | fails |
| `FixIsWithheldAtAnyDepthInsideCodeReportedForStandingOnOneLine` | RH5120-008 | `VerifyNoCodeFixIsOffered` | fails |
| `FixIsWithheldBehindAHeaderThatSpansLines` | RH5120-008 | `VerifyNoCodeFixIsOffered` | fails |
| `FixIsWithheldWhereTheOtherRuleIsTurnedOff` | RH5120-008 | `VerifyNoCodeFixIsOffered` | fails |
| `FixIsOfferedBelowTheHeaderOfAnIfAndInsideATryBlockOnOneLine` | RH5120-008 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `FixIsOfferedInsideABlockOnOneLineThatNoRuleReports` | RH5120-008 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `FixIsOfferedInABodyOfAnIfThatSpansLines` | RH5120-008 | `VerifyCodeFixWithEndOfLine` | fails |
| `FixIsWithheldForSyntaxTheFormatterDoesNotSupport` | SHARED-FIX-010 | `VerifyNoCodeFixIsOffered` | fails |
| **`RH5121ElseMustStartOnItsOwnLineAnalyzerTests`** | | | |
| `ElseBehindAClosingBraceIsReported` | RH5121-001, RH5121-002 | `Verify` | fails |
| `OtherElseAndOtherKeywordsAreNotReported` | RH5121-001 | `Verify` | passes |
| `ElseBelowACommentOrADirectiveIsNotReported` | RH5121-001 | `Verify` | passes |
| `NonVerbatimInterpolationIsNotReportedBeforeCSharp11` | RH5121-006 | `Verify` | passes |
| `NonVerbatimInterpolationIsReportedInCSharp11` | RH5121-006 | `Verify` | fails |
| `VerbatimInterpolationIsReportedInEveryLanguageVersion` | RH5121-006 | `Verify` | fails |
| **`RH5121ElseMustStartOnItsOwnLineCodeFixTests`** | | | |
| `OnlyTheElseMoves` | RH5121-003 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `LaterLinesOfTheConditionBehindTheElseStay` | RH5121-003 | `VerifyCodeFixWithEndOfLine` | fails |
| `ElseStandsUnderItsIfBehindABlockOnOneLine` | RH5121-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `ElseStandsUnderTheClosingBraceThatStartsItsLine` | RH5121-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `LastElseFixedFirstStandsUnderItsIf` | RH5121-004 | `ApplyCodeFixesAtInOrderAsync` | fails |
| `LastElseFixedFirstStandsUnderTheClosingBrace` | RH5121-004 | `ApplyCodeFixesAtInOrderAsync` | fails |
| `ElseOfAChainStandsUnderTheElseThatStartsTheLine` | RH5121-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `OnlyALabelOnTheLineOfTheIfGivesTheColumn` | RH5121-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `FixIsWithheldForACommentInFrontOfTheElse` | RH5121-005 | `VerifyNoCodeFixIsOffered` | fails |
| `FixIsOfferedWithoutTheComment` | RH5121-005 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `FixIsWithheldForACommentBehindTheElse` | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| `FixIsWithheldInsideCodeReportedForStandingOnOneLine` | RH5121-007 | `VerifyNoCodeFixIsOffered` | fails |
| `FixOfALaterElseIsWithheldWhereTheStartOfItsChainStandsInReportedCode` | RH5121-007 | `VerifyNoCodeFixIsOffered` | fails |
| `FixIsOfferedBelowTheHeaderOfTheOuterIf` | RH5121-007 | `VerifyCodeFixWithEndOfLine` | fails |
| `FixIsOfferedInsideABlockOnOneLineThatNoRuleReports` | RH5121-007 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| **`RH5403StatementMustNotBeOnSingleLineAnalyzerTests`** | | | |
| `VerifyBlocksOfATryStatementAreNotReported` | SHARED-BLOCK-001, RH5403-001 | `Verify` | passes |
| `VerifyBlockWithStatementsOnOneLineIsReportedOnBrace` | RH5403-001, RH5403-002 | `Verify` | fails |
| **`RH5403StatementMustNotBeOnSingleLineEmptyBlockTests`** | | | |
| `EmptyBlockOnOneLineIsReported` | RH5403-001, RH5403-002 | `Verify` | fails |
| `EmptyBlockOfEveryCoveredStatementIsReported` | RH5403-001, SHARED-BLOCK-001 | `Verify` | fails |
| `EmptyBlocksAreLaidOutAndACommentWithholdsTheFix` | RH5403-003, SHARED-FIX-017 | `Verify` | fails |
| `FixIsWithheldForABlockThatHoldsOnlyAComment` | RH5403-003, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| `EmptyBlocksOfAnElseIfChainBehindALoopHeaderStandUnderTheirIf` | RH5403-003 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `FixOfAnElseIfBehindAWholeIfOnOneLinePutsTheBracesWhereTheLineStarts` | FMT-PIPE-036, RH5403-003 | `VerifyFixOfTheElseIfBlock` | fails |
| `FixOfAnElseIfBehindALoopHeaderOnOneLinePutsTheBracesWhereTheLineStarts` | FMT-PIPE-036, RH5403-003 | `VerifyFixOfTheElseIfBlock` | fails |
| **`ChainedContinuationKeywordTests`** | | | |
| `ElseBehindABodyThatStaysWithoutBracesStartsItsOwnLine` | FMT-BREAK-004 | `AssertRuleResult` | passes |
| **`ReihitsuFormatterLayoutOnlyModeEmbeddedStatementTests`** | | | |
| `BodyThatIsAPartGetsNoBracesWhenItIsLaidOut` | FMT-PIPE-045, FMT-BREAK-073 | `AssertFormats` | fails |
| `SectionAndBodyInsideABodyThatIsAPartGetNoBraces` | FMT-PIPE-045, FMT-SWITCH-001, FMT-STRUCT-001 | `AssertFormats` | fails |
| `BodyThatIsAPartAndKeepsItsCodeGetsNoBraces` | FMT-PIPE-045, FMT-BREAK-073, FMT-BREAK-074 | `AssertFormats` | passes |
| `LocalFunctionInTheConditionOfADoKeepsItsExpressionBody` | FMT-PIPE-045, FMT-STRUCT-004 | `AssertFormats` | fails |
| `BodyThatIsNoPartGetsBraces` | FMT-PIPE-045, FMT-STRUCT-001 | `AssertFormats` | passes |

The three `RegisteringTheFix…` tests need a registered fix, so the clone with rules that report nothing says nothing about them. The one for a chain on one line was seen failing, with a ratio of 67.8 against the bound of 20, on a registration whose time grew with the square of the chain; the other two were only seen passing.

Existing tests changed, all in `RH5403StatementMustNotBeOnSingleLineAnalyzerTests` unless named:

- `VerifyEmptyCoveredBodyAndCatchAreExcluded` is now `VerifyBlocksOfATryStatementAreNotReported`: it asserted that `do { }` is not reported, the opposite of RH5403-001. The `catch` half stays, and the blocks of `try` and `finally` join it.
- `VerifyBlockWithStatementsOnOneLineIsReportedOnBrace`: `while (a) { }` is now reported.
- `FixOfAnElseIfBehindAWholeIfOnOneLinePutsTheBracesWhereTheLineStarts` and `FixOfAnElseIfBehindALoopHeaderOnOneLinePutsTheBracesWhereTheLineStarts` moved to `RH5403StatementMustNotBeOnSingleLineEmptyBlockTests`, because the old class is at the line limit of RH2111. Both now mark the empty first block, pin the fix of the second block as before, and pin the result of the first fix (RH5403-003).
- `CostTestCategoryTests` (architecture) lists the new cost class.

No other existing test asserts an output this change alters: `rg` for `{ }` and `{ /* */ }` on one line in the RH5403 test classes finds only the four above, no other test class uses the RH5403 analyzer, and the output of formatting a document does not change.

## Scenarios (bug fix)

_N/A — behavior change._

## Not covered, and why

- **Every kind of trivia in the gap between the body and the `while` of a `do`:** `//`, `/* */`, and `/** */` there share the line with code, so SHARED-FIX-017 withholds the fix by the same check that `FixIsWithheldForACommentOnTheLineOfTheBody` reaches; a `#pragma` there has a test.
- **Empty block in an interpolation (RH5403-004):** the language-version guard stands in front of the changed condition in the only method of the analyzer (`OnBlock`) and does not read the block's content. `RH5403-004` keeps its tests.
- **`while (a) { } // t` for RH5403:** SHARED-FIX-017, unchanged, as for a block with a statement.
- **RH5121 inside constructors, accessors, local functions, and anonymous methods on one line:** RH5121-007 refers to the list of RH5120-008, which needs one owner in code; the RH5120 tests cover each kind. If the implementer writes two checks, these cells need tests for RH5121 too.
- **Whether a comment stands in front of a label anchor, every position (RH5120-006, RH5121-005):** both specs take the conditions of RH5403-003, whose cells `RH5403StatementMustNotBeOnSingleLineLabelTests` pins. One withheld and one offered case per new rule.
- **Files with tabs (SHARED-FIX-015):** decided in the shared base of the code fixes before a fix registers, for every rule.
- **Which columns a kept part's lines get, in every cell:** FMT-PIPE-035, pinned by `ReihitsuFormatterLayoutOnlyModeTests` and the RH5403 header tests.
- **The list of owners in `Reihitsu.Core` (decision 1):** no output changes; `EmbeddedStatementLineBreakTests` pins both existing readers, `BodiesOfTheSevenOwnersAreReported` and `BodiesOfTheAwaitFormsAreReported` the new one.
- **Title, message, rule page, README row:** `AnalyzerPackageMetadataTests`, `AnalyzerResourcesTests`, `CodeFixResourcesTests`, `RuleDocumentationExampleTests`.
- **Unfinished code (a missing brace or a missing body):** no requirement decides it, and the spec author kept it that way (`04-spec-author.md`).
- **Cost of a whole Fix All:** it applies the fixes one after another and analyzes the document again for each, as for every rule with this Fix All provider. The cost tests measure the calls of the analyzer and the registration of one fix.
- **FC-006, FC-018, FC-023 to FC-025, FC-029, FC-036, FC-038 to FC-045:** the change builds no token, renames nothing, reads no type, and declares no shape unsupported.

The rule-order tests run every order under LF and every fifth order under CRLF; the line endings of each fix are covered by the tests of its rule.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5120|FullyQualifiedName~RH5121|FullyQualifiedName~RH5403|FullyQualifiedName~EmbeddedStatementRuleOrder"
scripts/test.sh --project formatter --filter "FullyQualifiedName~LayoutOnlyMode|FullyQualifiedName~ChainedContinuation"
scripts/test.sh --project cost --filter "FullyQualifiedName~EmbeddedStatementRuleCost"
scripts/test.sh --project architecture
```

On this commit, the formatter command (run with `LayoutOnlyModeEmb`) gives 3 failed, 16 passed; the analyzer and architecture projects do not build.

## Follow-up candidates

_None._

The prompt carried no intended fix, cause, or hoped-for verdict.
