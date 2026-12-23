Role: test implementer
Commit: dc5fa66
Verdict: tests written

No input carried an intended fix, a suspected cause, or a hoped-for verdict. Expected values come from the specs.

**For the implementer.** The tests name two types that do not exist yet, so `Reihitsu.Analyzer.Test`, and every project that references it, does not build until both are there: `Reihitsu.Analyzer.Rules.Spacing.RH6025CommentsMustNotTouchCodeAnalyzer` and `Reihitsu.Analyzer.CodeFixes.Rules.Spacing.RH6025CommentsMustNotTouchCodeCodeFixProvider`. The architecture project is one of them. The provider must offer Fix All (`BatchCodeFixTestsBase`).

**How the tests were checked.** Formatter tests ran in the repository and fail on the missing space. The analyzer tests cannot compile there, so I ran them in a scratch clone outside the repository, against a throwaway implementation I wrote from the specs. With it, every new and changed test in the analyzer and formatter projects passes. With its rule and its formatter step switched off, 207 of 232 analyzer cases fail, on the missing diagnostic, fix, or space; the other 25 are the not-reported cases, the Fix All provider check, and `FixOfOneOfTwoIdenticalCommentsChangesOnlyThatOne`, which hands the provider its own diagnostic. The clone proves that the tests can be met and agree with each other, not that a value is right.

## Finding for the lead

FMT-SPACE-008 and FMT-SPACE-014 contradict each other for one input. FMT-SPACE-008 wants exactly one space between an alignment comma and the comment behind it on its line. FMT-SPACE-014 leaves the whitespace in front of a comment that the right token carries, which a `/** */` comment there is, and lists only a label's colon as an exception. For `$"{a,  /** c */ 5}"`, with two spaces behind the comma, the first gives one space and the second keeps two. I left that input untested. The glued form and an ordinary `/* */` comment are not affected.

## Tests

"Does not compile" is the state on this head; see above for the check in the clone. A class derived from `BatchCodeFixTestsBase` also runs its Fix All scenario of five diagnostics.

### New

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH3202ExpressionStyleMethodsShouldNotBeUsedParenthesisCommentTests.SpecExampleCommentThatTouchesTheChangedCodeStaysAsWritten` | SHARED-FIX-007, FMT-PIPE-010, FMT-SPACE-046 | code-fix verifier | does not compile |
| `RH5111AssignmentsMustHaveProperLineBreaksAssignedInitializerTests.CommentThatTouchesCodeInsideTheAssignmentGetsItsSpace` | SHARED-FIX-007, FMT-PIPE-010, FMT-SPACE-046 | code-fix verifier | does not compile |
| `RH7101DoNotCombineFieldsCommentAndDirectiveTests.CommentThatTouchesCodeInsideTheDeclarationGetsItsSpace` | SHARED-FIX-007, FMT-PIPE-010, FMT-SPACE-046 | code-fix verifier | does not compile |
| `SeparatedListCommaBlockCommentSpacingTests.CommaGluedToBlockCommentGetsOneSpaceWhenParameterListIsSplit` | FMT-SPACE-046 | `AssertRuleResult` | red |
| `InterpolationAlignmentSpacingReproTests.CommentFollowingAlignmentCommaGetsOneSpaceOnEachSide` | FMT-SPACE-008, FMT-SPACE-046 | `AssertRuleResult` | red |
| `BracedSwitchSectionCommentLayoutTests.CommentThatTouchesTheLastStatementGetsOneSpace` | FMT-SWITCH-007, FMT-SPACE-046 | `AssertRuleResult` | red |
| `ReihitsuFormatterNodeTrailingLineEndTests.CommentThatTouchesTheTargetStaysAndOneInsideItGetsItsSpace` | FMT-PIPE-010, FMT-SPACE-046 | `AssertFormatsUnderEveryLineEnding` | red |
| `ReihitsuFormatterNodeTrailingLineEndTests.WithContextCommentThatTouchesTheTargetStaysAndOneInsideItGetsItsSpace` | FMT-PIPE-010, FMT-SPACE-046 | `AssertFormatsUnderEveryLineEnding` | red |
| `RH6025CommentsMustNotTouchCodeFormatterTests.VerifyFormatterFixesViolation` | FMT-SPACE-046, SHARED-DIAG-010 | `VerifyFormatter` | does not compile |
| `RH6025CommentsMustNotTouchCodeFormatterTests.VerifyFormatterKeepsTheCommentThatDocumentsADeclaration` | FMT-SPACE-046, SHARED-DIAG-010 | `VerifyFormatter` | does not compile |
| `RH6025CommentsMustNotTouchCodeAnalyzerTests.SpecExampleCommentThatTouchesCodeIsReported` | RH6025-001, RH6025-004 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeAnalyzerTests.SpecExampleCommentThatIsSetOffIsNotReported` | RH6025-002 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeAnalyzerTests.SpecExampleEveryCommentIsReportedOnce` | RH6025-003 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeAnalyzerTests.SpecExampleFixInsertsOnlyTheMissingSpaces` | RH6025-004, SHARED-FIX-006 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeAnalyzerTests.FixIsOfferedInAFileWithASyntaxErrorElsewhere` | RH6025-004 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeAnalyzerTests.NoFixIsOfferedInADocumentWithAHidingCarrier` | SHARED-FIX-012 | `VerifyNoCodeFixIsOffered` | does not compile |
| `RH6025CommentsMustNotTouchCodeAnalyzerTests.FixOfOneOfTwoIdenticalCommentsChangesOnlyThatOne` | RH6025-004, RH6025-003 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeAnalyzerTests.FixAtTheFirstTokenOfALongOperatorChainChangesOnlyItsGap` | RH6025-004 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeCommentKindTests.CommentThatDocumentsADeclarationIsNotReported` | SHARED-TOUCH-001, RH6025-002 | `Verify`, three documentation modes | does not compile |
| `RH6025CommentsMustNotTouchCodeCommentKindTests.DocumentationStyleCommentThatDocumentsNothingIsReported` | SHARED-TOUCH-001, RH6025-001 | `Verify`, three documentation modes | does not compile |
| `RH6025CommentsMustNotTouchCodeCommentKindTests.OnlyTheFirstLineOfARunOfTripleSlashLinesIsReported` | SHARED-TOUCH-001, RH6025-003 | `Verify`, three documentation modes | does not compile |
| `RH6025CommentsMustNotTouchCodeCommentKindTests.EveryKindOfOrdinaryCommentIsReported` | SHARED-TOUCH-001, RH6025-001 | `Verify`, three documentation modes | does not compile |
| `RH6025CommentsMustNotTouchCodeCommentKindTests.CommentOfADirectiveOrInsideDisabledTextIsNotReported` | SHARED-TOUCH-001, RH6025-002 | `Verify`, three documentation modes | does not compile |
| `RH6025CommentsMustNotTouchCodeCommentKindTests.EveryKindOfWhitespaceSeparatesTheComment` | SHARED-TOUCH-001, RH6025-002 | `Verify`, three documentation modes | does not compile |
| `RH6025CommentsMustNotTouchCodeCommentKindTests.CommentAtTheEdgeOfTheFileTouchesOnlyCode` | SHARED-TOUCH-001, RH6025-001 | `Verify`, three documentation modes | does not compile |
| `RH6025CommentsMustNotTouchCodeCommentKindTests.DocumentationStyleCommentsAreSpaced` | RH6025-004 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeCommentKindTests.CommentsAtTheEdgesOfTheFileAreSpaced` | RH6025-004 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeCommentKindTests.MultiLineCommentInFrontOfTheEmptyStatementOfALabelIsReported` | SHARED-TOUCH-002, RH6025-001, RH6025-004 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeCostTests.CommentsInAListAreAnalyzedInLinearTime` | FC-046, no tag | `AnalysisCostVerifier` | does not compile |
| `RH6025CommentsMustNotTouchCodeCostTests.CommentsInALeftNestedChainAreAnalyzedInLinearTime` | FC-046, no tag | `AnalysisCostVerifier` | does not compile |
| `RH6025CommentsMustNotTouchCodeCostTests.DetachedDocumentationCommentsInFrontOfADeclarationAreAnalyzedInLinearTime` | FC-046, no tag | `AnalysisCostVerifier` | does not compile |
| `RH6025CommentsMustNotTouchCodeSpecExampleTests.SpecExampleCommentThatTouchesCodeIsReportedAndSpaced` | SHARED-TOUCH-001, RH6025-001, RH6025-004 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeSpecExampleTests.SpecExampleCommentThatStartsWithThreeStarsIsReported` | SHARED-TOUCH-001, RH6025-001, RH6025-002 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeSpecExampleTests.SpecExampleTokenThatTakesNoSpaceMayTouchACommentOnThatSide` | SHARED-TOUCH-002, RH6025-001, RH6025-002 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeSpecExampleTests.SpecExampleBracketWithASpaceInFrontOfItNeedsASpaceBehindTheComment` | SHARED-TOUCH-002, RH6025-001 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeSpecExampleTests.SpecExampleTokenThatIsUsuallyTightMayTouchAComment` | SHARED-TOUCH-003, RH6025-001 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeSpecExampleTests.SpecExampleCommentBehindACompactCommaNeedsItsSpace` | SHARED-TOUCH-004, RH6025-001 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeTokenTests.CommentBehindATokenThatTakesNoSpaceBehindItMayTouchIt` | SHARED-TOUCH-002, RH6025-004 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeTokenTests.CommentInFrontOfATokenThatTakesNoSpaceInFrontOfItMayTouchIt` | SHARED-TOUCH-002, RH6025-004 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeTokenTests.CommentInFrontOfABracketInAStatementMayTouchIt` | SHARED-TOUCH-002, RH6025-004 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeTokenTests.CommentInFrontOfATokenOfADeclarationMayTouchIt` | SHARED-TOUCH-002, RH6025-004 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeTokenTests.CommentNextToATokenWithASpaceNextToCodeNeedsItsSpace` | SHARED-TOUCH-002, RH6025-001, RH6025-004 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeTokenTests.CommentNextToATokenThatIsUsuallyTightMayTouchIt` | SHARED-TOUCH-003, RH6025-004 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeTokenTests.CommentMayTouchTheBracesOfAHoleWithTwoDollarSigns` | SHARED-TOUCH-003, RH6025-004 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeTokenTests.CommentBehindACommaNeedsItsSpace` | SHARED-TOUCH-004, RH6025-004 | code-fix verifier | does not compile |
| `RH6025CommentsMustNotTouchCodeTokenTests.CommentBetweenTwoTokensThatTakeNoSpaceIsNotReported` | RH6025-002, SHARED-TOUCH-002 | code-fix verifier | does not compile |
| `CommentTouchesCodeSpacingSpecExampleTests.SpecExampleEachSideOfACommentCountsOnItsOwn` | FMT-SPACE-046, SHARED-TOUCH-001 | `AssertRuleResult` | red |
| `CommentTouchesCodeSpacingSpecExampleTests.SpecExampleCommentThatStartsWithThreeStarsIsNoDocumentation` | FMT-SPACE-046, SHARED-TOUCH-001 | `AssertRuleResult` | red |
| `CommentTouchesCodeSpacingSpecExampleTests.SpecExampleBracketsOnBothSidesOfTheBoundary` | FMT-SPACE-046, SHARED-TOUCH-002, FMT-SPACE-042 | `AssertRuleResult` | red |
| `CommentTouchesCodeSpacingSpecExampleTests.SpecExampleTokenThatIsUsuallyTightMayTouchAComment` | FMT-SPACE-046, SHARED-TOUCH-003 | `AssertRuleResult` | red |
| `CommentTouchesCodeSpacingSpecExampleTests.SpecExampleCommentBehindACompactCommaGetsItsSpace` | FMT-SPACE-046, SHARED-TOUCH-004, FMT-SPACE-008 | `AssertRuleResult` | red |
| `CommentTouchesCodeSpacingSpecExampleTests.SpecExampleCommentMakesACompactCommaAnOrdinaryOne` | FMT-SPACE-008, FMT-SPACE-046 | `AssertRuleResult` | red |
| `CommentTouchesCodeSpacingSpecExampleTests.SpecExampleWhitespaceOfAGapWithALineBreakBehindACompactCommaStays` | FMT-SPACE-008, FMT-SPACE-001, FMT-SPACE-046 | `AssertRuleResult` | red |
| `CommentTouchesCodeSpacingSpecExampleTests.SpecExampleCommentBelowALabelGetsItsSpace` | FMT-SPACE-042, FMT-SPACE-046, SHARED-TOUCH-002 | `AssertRuleResult` | red |
| `CommentTouchesCodeSpacingTests.SpecExampleCommentThatTouchesCodeGetsOneSpace` | FMT-SPACE-046 | `AssertRuleResult` | red |
| `CommentTouchesCodeSpacingTests.SpecExampleWhitespaceThatIsThereIsDecidedByTheOtherRules` | FMT-SPACE-046, FMT-SPACE-013 | `AssertRuleResult` | green |
| `CommentTouchesCodeSpacingTests.CommentOfDocumentationStyleInsideCodeGetsItsSpaces` | FMT-SPACE-046, FMT-SPACE-014 | `AssertRuleResult` | red |
| `CommentTouchesCodeSpacingTests.EveryKindOfOrdinaryCommentGetsItsSpace` | FMT-SPACE-046, SHARED-TOUCH-001 | `AssertRuleResult` | red |
| `CommentTouchesCodeSpacingTests.CommentInAHoleOfEveryKindOfInterpolatedStringGetsItsSpace` | FMT-SPACE-046, SHARED-TOUCH-003 | `AssertRuleResult` | red |
| `CommentTouchesCodeSpacingTests.LineAlignedToATokenBehindTheCommentMovesWithIt` | FMT-SPACE-046, FMT-INDENT-029 | `AssertRuleResult` | red |
| `CommentTouchesCodeSpacingTests.CommentNextToADirectiveOrInDisabledTextStays` | FMT-SPACE-046, SHARED-TOUCH-001 | `AssertRuleResult` | red |
| `CommentTouchesCodeSpacingTests.CommentAtTheEdgeOfTheFileTouchesOnlyCode` | FMT-SPACE-046, SHARED-TOUCH-001 | `AssertRuleResult` | red |
| `CommentTouchesCodeSpacingTests.LineThatTheSpaceMakesAsLongAsTheMaximumStaysOnItsLine` | FMT-SPACE-046, FMT-BREAK-077 | `AssertRuleResult` | red |
| `CommentTouchesCodeSpacingTests.LineThatTheSpaceMakesLongerThanTheMaximumIsWrapped` | FMT-SPACE-046, FMT-BREAK-077 | `AssertRuleResult` | red |
| `CommentTouchesCodeSpacingTests.MultiLineCommentInFrontOfTheEmptyStatementOfALabelGetsItsSpace` | FMT-SPACE-046, SHARED-TOUCH-002 | `AssertRuleResult` | green |

### Changed, because the specified output changed

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH6001KeywordsMustBeSpacedCorrectlyFormatterTests.VerifyFormatterOutputWithStrayDocumentationCommentBehindKeywordIsNotReported` | RH6001-002, FMT-SPACE-046 | `VerifyFormatter` | does not compile |
| `RH6001KeywordsMustBeSpacedCorrectlyFormatterTests.VerifyFormatterOutputWithBlockCommentAndStrayDocumentationCommentBehindKeywordIsNotReported` | RH6001-002, FMT-SPACE-046 | `VerifyFormatter` | does not compile |
| `HoleAnchorInStatementColumnAlignmentTests.AnonymousMethodBehindDocumentationCommentEndLineInStatementColumnInLiteralMovedRightIsAlignedUnderItsAnchor` | FMT-INDENT-031, FMT-INDENT-030, FMT-RAW-007, FMT-SPACE-046 | `AssertRuleResult` | red |
| `HoleAnchorInStatementColumnAlignmentTests.AnonymousMethodBehindDocumentationCommentEndLineInStatementColumnInAlignedLiteralIsAlignedUnderItsAnchor` | FMT-INDENT-031, FMT-INDENT-030, FMT-RAW-007, FMT-SPACE-046 | `AssertRuleResult` | red |
| `HoleAnchorInStatementColumnAlignmentTests.AnonymousMethodBehindDocumentationCommentEndLineInStatementColumnInLiteralMovedLeftIsAlignedUnderItsAnchor` | FMT-INDENT-031, FMT-INDENT-030, FMT-RAW-007, FMT-SPACE-046 | `AssertRuleResult` | red |
| `HoleAnchorInStatementColumnAlignmentTests.AsyncAnonymousMethodBehindDocumentationCommentEndLineInStatementColumnInLiteralMovedRightIsAlignedUnderItsAnchor` | FMT-INDENT-031, FMT-INDENT-030, FMT-RAW-007, FMT-SPACE-046 | `AssertRuleResult` | red |
| `HoleAnchorInStatementColumnAlignmentTests.AsyncAnonymousMethodBehindDocumentationCommentEndLineInStatementColumnInAlignedLiteralIsAlignedUnderItsAnchor` | FMT-INDENT-031, FMT-INDENT-030, FMT-RAW-007, FMT-SPACE-046 | `AssertRuleResult` | red |
| `HoleAnchorInStatementColumnAlignmentTests.AsyncAnonymousMethodBehindDocumentationCommentEndLineInStatementColumnInLiteralMovedLeftIsAlignedUnderItsAnchor` | FMT-INDENT-031, FMT-INDENT-030, FMT-RAW-007, FMT-SPACE-046 | `AssertRuleResult` | red |
| `LambdaHoleAnchorInStatementColumnAlignmentTests.ParenthesizedLambdaBehindDocumentationCommentEndLineInStatementColumnInLiteralMovedRightIsAlignedUnderItsAnchor` | FMT-INDENT-028, FMT-INDENT-030, FMT-RAW-007, FMT-SPACE-046 | `AssertRuleResult` | red |
| `LambdaHoleAnchorInStatementColumnAlignmentTests.ParenthesizedLambdaBehindDocumentationCommentEndLineInStatementColumnInAlignedLiteralIsAlignedUnderItsAnchor` | FMT-INDENT-028, FMT-INDENT-030, FMT-RAW-007, FMT-SPACE-046 | `AssertRuleResult` | red |
| `LambdaHoleAnchorInStatementColumnAlignmentTests.ParenthesizedLambdaBehindDocumentationCommentEndLineInStatementColumnInLiteralMovedLeftIsAlignedUnderItsAnchor` | FMT-INDENT-028, FMT-INDENT-030, FMT-RAW-007, FMT-SPACE-046 | `AssertRuleResult` | red |
| `LambdaHoleAnchorInStatementColumnAlignmentTests.AsyncLambdaBehindDocumentationCommentEndLineInStatementColumnInLiteralMovedRightIsAlignedUnderItsAnchor` | FMT-INDENT-028, FMT-INDENT-030, FMT-RAW-007, FMT-SPACE-046 | `AssertRuleResult` | red |
| `LambdaHoleAnchorInStatementColumnAlignmentTests.AsyncLambdaBehindDocumentationCommentEndLineInStatementColumnInAlignedLiteralIsAlignedUnderItsAnchor` | FMT-INDENT-028, FMT-INDENT-030, FMT-RAW-007, FMT-SPACE-046 | `AssertRuleResult` | red |
| `LambdaHoleAnchorInStatementColumnAlignmentTests.AsyncLambdaBehindDocumentationCommentEndLineInStatementColumnInLiteralMovedLeftIsAlignedUnderItsAnchor` | FMT-INDENT-028, FMT-INDENT-030, FMT-RAW-007, FMT-SPACE-046 | `AssertRuleResult` | red |
| `LambdaHoleAnchorInStatementColumnAlignmentTests.SimpleLambdaBehindDocumentationCommentEndLineInStatementColumnInLiteralMovedRightIsAlignedUnderItsAnchor` | FMT-INDENT-028, FMT-INDENT-030, FMT-RAW-007, FMT-SPACE-046 | `AssertRuleResult` | red |
| `LambdaHoleAnchorInStatementColumnAlignmentTests.SimpleLambdaBehindDocumentationCommentEndLineInStatementColumnInAlignedLiteralIsAlignedUnderItsAnchor` | FMT-INDENT-028, FMT-INDENT-030, FMT-RAW-007, FMT-SPACE-046 | `AssertRuleResult` | red |
| `LambdaHoleAnchorInStatementColumnAlignmentTests.SimpleLambdaBehindDocumentationCommentEndLineInStatementColumnInLiteralMovedLeftIsAlignedUnderItsAnchor` | FMT-INDENT-028, FMT-INDENT-030, FMT-RAW-007, FMT-SPACE-046 | `AssertRuleResult` | red |
| `HeaderElementLineStartTests.CommentDirectlyBehindDirectiveStaysOnTheDirectivesLine` | FMT-BREAK-064, FMT-SPACE-046 | `AssertRuleResult` | red |
| `AttributeTargetColonSpacingTests.CommentTheColonCarriesBehindItKeepsItsPlace` | FMT-SPACE-016, FMT-SPACE-013, FMT-SPACE-046 | `AssertRuleResult` | red |
| `CaseKeywordSpacingTests.SpecExampleCommentInTheGapKeepsItsPlaceAndALineBreakIsKept` | FMT-SPACE-033, FMT-SPACE-046 | `AssertRuleResult` | red |
| `CaseKeywordSpacingTests.LineBreakBehindCaseIsKeptWithTheTriviaInTheGap` | FMT-SPACE-033, FMT-SPACE-046 | `AssertRuleResult` | red in the rows whose value changed |
| `ConditionalOperatorSpacingTests.CommentInFrontOfTheQuestionMarkKeepsItsPlace` | FMT-SPACE-018, FMT-SPACE-013, FMT-SPACE-046 | `AssertRuleResult` | red |
| `ConstraintClauseColonSpacingTests.CommentBehindConstraintColonKeepsItsPlace` | FMT-SPACE-009, FMT-SPACE-013, FMT-SPACE-046 | `AssertRuleResult` | red |
| `DeclaredNameSpacingTests.CommentBehindTheTypeKeepsItsPlace` | FMT-SPACE-021, FMT-SPACE-013, FMT-SPACE-046 | `AssertRuleResult` | red |
| `FunctionPointerCallingConventionSpacingTests.CommentBehindTheAsteriskKeepsItsPlace` | FMT-SPACE-027, FMT-SPACE-013, FMT-SPACE-046 | `AssertRuleResult` | red |
| `HorizontalSpacingRequirementTests.WhitespaceBeforeEndOfLineCommentIsKept` | FMT-SPACE-001 | `AssertRuleResult` | green |
| `HorizontalSpacingRequirementTests.CommentOfTheLeftTokenKeepsItsPlace` | FMT-SPACE-013, FMT-SPACE-046 | `AssertRuleResult` | red |
| `HorizontalSpacingRequirementTests.OneSpaceAfterFixedKeywordBehindBlockComment` | FMT-SPACE-012, FMT-SPACE-013, FMT-SPACE-046 | `AssertRuleResult` | red |
| `InitializerBraceSpacingTests.CommentBehindTheOpeningBraceKeepsItsPlace` | FMT-SPACE-037, FMT-SPACE-013, FMT-SPACE-014, FMT-SPACE-046 | `AssertRuleResult` | red |
| `LabelColonSpacingTests.SpecExampleLabelColonGetsOneSpaceInFrontOfTheStatementOnItsLine` | FMT-SPACE-042, FMT-SPACE-046 | `AssertRuleResult` | red |
| `LabelColonSpacingTests.StatementOnTheNextLineBehindALabelsColonKeepsItsLine` | FMT-SPACE-042, FMT-SPACE-046 | `AssertRuleResult` | red |
| `LabelColonSpacingTests.DocumentationCommentThatAnotherPhaseMovesOffTheLabelsLineKeepsItsGap` | FMT-SPACE-042, FMT-SPACE-046 | `AssertRuleResult` | red |
| `MultiLineCommentGapSpacingTests.SpaceDemandedBehindMultiLineCommentIsInsertedAsBehindSingleLineComment` | FMT-SPACE-001, FMT-SPACE-013, FMT-SPACE-046 | `AssertRuleResult` | red |
| `NameColonSpacingTests.CommentBehindTheColonKeepsItsPlace` | FMT-SPACE-019, FMT-SPACE-013, FMT-SPACE-046 | `AssertRuleResult` | red |
| `OpeningBracketCommentSpacingTests.SpecExampleTokenThatTakesNoSpaceStaysTightBehindTheComment` | FMT-SPACE-045, FMT-SPACE-013, FMT-SPACE-008, FMT-SPACE-046 | `AssertRuleResult` | red |
| `OpeningBracketCommentSpacingTests.SpecExampleGapWithALineBreakIsLeftAsWritten` | FMT-SPACE-045, FMT-SPACE-001, FMT-SPACE-046 | `AssertRuleResult` | red |
| `OpeningBracketSpacingTests.SpaceBehindTheLastCommentOfTheGapIsRemoved` | FMT-SPACE-043, FMT-SPACE-013, FMT-SPACE-046 | `AssertRuleResult` | red in the rows whose value changed |
| `PrefixKeywordSpacingTests.CommentBehindTheKeywordKeepsItsPlace` | FMT-SPACE-024, FMT-SPACE-013, FMT-SPACE-046 | `AssertRuleResult` | red |
| `QueryKeywordSpacingTests.CommentBetweenTwoClausesKeepsItsPlaceAndTheKeywordGetsTheSpace` | FMT-SPACE-030, FMT-SPACE-046 | `AssertRuleResult` | red in the rows whose value changed |
| `SwitchExpressionKeywordSpacingTests.CommentInFrontOfSwitchKeepsItsPlace` | FMT-SPACE-039, FMT-SPACE-013, FMT-SPACE-014, FMT-SPACE-046 | `AssertRuleResult` | red |
| `VerbatimIdentifierKeywordSpacingTests.BlockCommentBehindTheKeywordKeepsItsPlaceAndTheIdentifierGetsTheSpace` | FMT-SPACE-031, FMT-SPACE-013, FMT-SPACE-046 | `AssertRuleResult` | red in the rows whose value changed |
| `WhenSpacingTests.CommentBehindWhenKeepsItsPlace` | FMT-SPACE-041, FMT-SPACE-013, FMT-SPACE-014, FMT-SPACE-046 | `AssertRuleResult` | red |
| `WhenSpacingTests.CommentInFrontOfWhenKeepsItsPlace` | FMT-SPACE-020, FMT-SPACE-013, FMT-SPACE-046 | `AssertRuleResult` | red |
| `StructuralTransformSeparatorFinalOutputTests.GapsInFrontOfCarriedTrailingCommentsStayAsWritten` | FMT-STRUCT-026, FMT-PIPE-013, FMT-SPACE-046 | `AssertRuleResult` | red |
| `BracedSwitchSectionCommentLayoutTests.AlreadyBracedSectionsWithTheseCommentLayoutsStayUnchanged` | FMT-SWITCH-007 | `AssertRuleResult` | green |
| `SameLineGapRulePhaseTests.CommentsBehindTheBraceAndBetweenAccessorsKeepTheirPlace` | FMT-SPACE-022, FMT-SPACE-013, FMT-SPACE-046 | `AssertRuleResult` | red |
| `SameLineGapRulePhaseTests.DocumentationCommentBehindTheArrowKeepsItsPlace` | FMT-SPACE-017, FMT-SPACE-014, FMT-SPACE-046 | `AssertRuleResult` | red |
| `SameLineGapRulePhaseTests.DocumentationCommentsAroundTheQuestionMarkKeepTheirPlace` | FMT-SPACE-018, FMT-SPACE-014, FMT-SPACE-046 | `AssertRuleResult` | red |
| `RuleSeverityTests.EditorConfigReportsRuleAsWarning` | _none_ | — | red: no `.editorconfig` entry |

`SeparatedListCommaBlockCommentSpacingTests`, `InterpolationAlignmentSpacingReproTests`, and `BracedSwitchSectionCommentLayoutTests` each have one renamed test, listed under *New*, because the old name stated the old output. `SpacingNextToCommentsTests` leaves RH6025 out of the rules it runs: it tests that rules about code do not report next to a comment. `RuleSeverityTests` gains a row for RH6025, red until `.editorconfig` has the entry.

## How the stale tests were found

A text scan of all test projects for a comment that touches code, then a run of each matching class in the clone. Core, Cli, Playground, and Tooling have no stale test. 51 formatter cases and 56 analyzer cases failed there, and all are updated. `ReihitsuFormatterUsingDirectivesTests` (`using System/* x */.IO;`) stays as it is. The scan reads text, so a test that builds such a comment from parts can be missed; the validator's default run would show it.

## Not covered, and why

- `$"{a,  /** c */ 5}"`: the finding above.
- The formatter for `stackalloc/* c */[]`, `new/* c */[]`, `int/* c */[3]`, `var/* c */(x, y)`, `is/* c */(1, 2)`, and a comment behind a cast or in a `for` header behind `;`: the formatter refuses these gaps. The rule and fix are tested there, and the formatter version of the spec example leaves those lines out.
- Cost with one diagnostic at every level of a nested chain: the shipped RH3201 exceeds the same bound on that shape (ratio 35.6, limit 20), so it measures the analyzer driver. The chain test has a comment at every operand and one diagnostic.
- Title, message, fix title, rule page, and package README: pinned by `AnalyzerPackageMetadataTests`, `AnalyzerResourcesTests`, and `CodeFixResourcesTests`.
- Stability of the whole repository: `FormatterSelfHostingTests`.
- Naming classes (Renamer) and unsupported-shape classes (FC-038 to FC-043): the change renames nothing and declares no shape.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH6025|FullyQualifiedName~SpacingNextToComments|FullyQualifiedName~RH3202ExpressionStyleMethodsShouldNotBeUsedParenthesisComment|FullyQualifiedName~RH5111AssignmentsMustHaveProperLineBreaksAssignedInitializer|FullyQualifiedName~RH7101DoNotCombineFieldsCommentAndDirective|FullyQualifiedName~RH6001KeywordsMustBeSpacedCorrectlyFormatter"
scripts/test.sh --project formatter --filter "FullyQualifiedName~Regression.Spacing|FullyQualifiedName~HoleAnchorInStatementColumn|FullyQualifiedName~HeaderElementLineStart|FullyQualifiedName~SeparatedListCommaBlockComment|FullyQualifiedName~StructuralTransformSeparatorFinalOutput|FullyQualifiedName~BracedSwitchSectionCommentLayout|FullyQualifiedName~SameLineGapRulePhase|FullyQualifiedName~NodeTrailingLineEnd"
scripts/test.sh --project cost
scripts/test.sh --project selfhosting --filter "FullyQualifiedName~RuleSeverityTests"
scripts/test.sh --project architecture
```

On this head: the changed and new formatter classes give 744 passed, 68 failed; `RuleSeverityTests` 22 passed, 1 failed; architecture does not build, for the missing types.

## Follow-up candidates

_None._
