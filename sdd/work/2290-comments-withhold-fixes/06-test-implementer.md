Role: test implementer
Commit: 4510a8c
Verdict: tests written

105 new, 458 changed, 58 removed test methods, counted against `c0c1e29`; a renamed method whose body stayed similar counts as changed. "Expected now" is the result on the unchanged production code: 70 new and 92 changed tests fail, each because a fix is offered that must be withheld, or because the RH5104 fix puts the comment elsewhere. Every other test in the tables passes and must go on passing. With the throwaway prototype, every test in the tables passes.

The prompt carried no intended fix. No expected value comes from the prototype: a withheld fix comes from SHARED-FIX-017 or RH5104-006 to -008, a new place from RH5104-010, and the result of a fix that is still offered is the output of the unchanged code, compared with the spec's example where there is one.

## Findings against the spec

None changes what the tests assert; the spec author has to correct the examples.

- **RH5104-008, first example.** `/// behind an attributed member` and `/// behind the last line` are marked, but RH5104 does not report them (RH5104-002): each documents the member behind it. `NoFixIsOfferedWhereTheCommentWouldBecomeDocumentation` puts them behind the last member of a type.
- **RH5110-006, second example.** It marks the `where` of `class C<T>` and `void M<U>()`, which already start their own line at the right depth, so RH5110 does not report them. The test leaves out the two marks.
- **SHARED-FIX-017, first example.** `{|RH5103:if|} (a > 0) { }` marks only the `if`; RH5103 reports the whole statement.
- **SHARED-FIX-017, example of the excepted fixes.** `{|RH8401:/// slashes|}` marks the whole comment; RH8401 reports only the `///`.

## Tests

### New

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| **CommentOnChangedLineCheckCostTests** | | | |
| RegisteringTheFixGrowsLinearlyWithTheCommentsBehindCode | SHARED-FIX-017 | `VerifyRegistrationGrowsLinearlyAsync` | passes |
| WithholdingTheFixGrowsLinearlyWithTheCommentsBehindCode | SHARED-FIX-017 | `VerifyRegistrationGrowsLinearlyAsync` | fails |
| RegisteringARenameGrowsLinearlyWithTheChangedLines | SHARED-FIX-017 | `VerifyRegistrationGrowsLinearlyAsync` | passes |
| **RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzerTests** | | | |
| FixAllLeavesThePropertyWithACommentOnALineTheFixChanges | SHARED-FIX-017 | `Verify` | fails |
| **RH2005FieldsMustBePrivateAnalyzerTests** | | | |
| ACommentOnTheLineOfTheFieldWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzerTests** | | | |
| FixAllLeavesTheParenthesesWithACommentOnTheirLine | SHARED-FIX-017 | `Verify` | fails |
| **RH3004UseLambdaSyntaxAnalyzerTests** | | | |
| ACommentOnALineTheFixOnlyIndentsDoesNotWithholdTheFix | SHARED-FIX-017 | `VerifyCodeFixWithEndOfLine` | passes |
| ACommentBehindTheClosingBraceOfTheBodyDoesNotWithholdTheFix | SHARED-FIX-017 | `Verify` | passes |
| ACommentOnABodyLineTheFormatterWouldRespaceDoesNotWithholdTheFix | SHARED-FIX-017 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH3103UseShorthandForNullableTypesAnalyzerTests** | | | |
| CommentsInsideTheAngleBracketsWithholdTheFix | RH3103-004, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH3201CommentsMustContainTextAnalyzerTests** | | | |
| ACommentOnTheLineOfTheEmptyCommentDoesNotWithholdTheFix | SHARED-FIX-017 | `VerifyEachCodeFixWithEndOfLine` | passes |
| **RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests** | | | |
| VerifyNoFixIsOfferedForAMethodBesideAMethodWithACommentOnTheirLine | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifyCommentTrailingTheSemicolonWithholdsTheFix | SHARED-BODY-003, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| ACommentOnAnotherLineOfTheMethodDoesNotWithholdTheFix | SHARED-FIX-017 | `Verify` | fails |
| ACommentOnALineWithTheSameTextAsAnotherLineWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| ACommentThatDocumentsTheNextMemberDoesNotWithholdTheFix | SHARED-FIX-017 | `VerifyCodeFixWithEndOfLine` | passes |
| ADocumentationCommentBehindTheLastMemberWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| ACommentThatEndsOnTheLineOfTheMethodWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH3202ExpressionStyleMethodsShouldNotBeUsedParenthesisCommentTests** | | | |
| SpecExampleReportedCommentsThatTouchOrStandInTheChangedCodeWithholdTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzerTests** | | | |
| FixIsWithheldForACommentBetweenTwoLabelsOnTheLineOfTheExpressionBody | RH3208-003, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifySpecificationExampleOfAStatementBehindACommentHoldingEveryLineBreakWithholdsTheFix | SHARED-AFTERBRACE-002, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH4001TypeNameShouldMatchFileNameAnalyzerTests** | | | |
| CodeFixRenamesFileWithACommentOnTheLineOfTheType | SHARED-FIX-017 | `Verify` | passes |
| **RH4109PublicFieldCasingAnalyzerTests** | | | |
| ACommentOnTheLineOfAUseInTheDocumentOfTheFieldWithholdsTheRename | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| FixAllLeavesTheFieldWithACommentOnTheLineOfAUse | SHARED-FIX-017 | `Verify` | fails |
| ACommentOnTheLineOfAUseInAnotherDocumentDoesNotWithholdTheRename | SHARED-FIX-017 | `Verify` | passes |
| **RH4115LocalVariableCasingAnalyzerTests** | | | |
| ACommentOnTheLineOfTheLocalWithholdsTheRename | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH5002IfStatementsShouldBePrecededByABlankLineAnalyzerTests** | | | |
| SpecExampleCommentStartingBehindThePreviousStatementWithholdsTheFix | SHARED-STMT-004, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| ACommentOnTheLineAboveTheInsertedBlankLineDoesNotWithholdTheFix | SHARED-FIX-017 | `VerifyCodeFixWithEndOfLine` | passes |
| SpecExampleACommentInFrontOfTheStatementOnALineItSharesWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| SpecExampleACommentInsideAnInterpolatedStringThatSpansLinesDoesNotWithholdTheFix | SHARED-FIX-017 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5023CodeMustNotContainMultipleBlankLinesInARowAnalyzerTests** | | | |
| ACommentThatHoldsAnEmptyLineDoesNotWithholdTheFix | SHARED-FIX-017 | `VerifyCodeFixWithEndOfLine` | passes |
| ACommentOnTheLineBelowTheRemovedBlankLineDoesNotWithholdTheFix | SHARED-FIX-017 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5103CodeMustNotContainMultipleStatementsOnOneLineCommentOnLineTests** | | | |
| SpecExampleFixAllCorrectsOnlyTheMethodWhoseCommentsStandOnOtherLines | SHARED-FIX-017 | `Verify` | fails |
| SpecExampleTheFixIsOfferedOnceTheCommentStandsAboveItsLine | SHARED-FIX-017 | `VerifyCodeFixWithEndOfLine` | passes |
| SpecExampleCommentsRH5104ReportsWithoutAFixWithholdTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| SpecExampleACommentAPragmaCoversWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| ACommentASuppressMessageAttributeCoversWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| ACommentWithholdsTheFixWhereverItStandsOnTheLine | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| ACommentThatSpansLinesWithholdsTheFixOnItsFirstAndOnItsLastLine | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| ADocumentationStyleCommentThatDocumentsNothingWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| CommentsOnOtherLinesDoNotWithholdTheFix | SHARED-FIX-017 | `VerifyCodeFixWithEndOfLine` | passes |
| ACommentOnTheLineOfADirectiveDoesNotWithholdTheFix | SHARED-FIX-017 | `VerifyCodeFixWithEndOfLine` | passes |
| ACommentInsideAnInterpolatedStringThatSpansLinesDoesNotWithholdTheFix | SHARED-FIX-017 | `Verify` | passes |
| ACommentWithholdsTheFixWhereTheConfigurationTurnsRH5104Off | SHARED-FIX-017 | `Verify` | fails |
| FixAllLeavesTheDiagnosticWithACommentInAnotherDocument | SHARED-FIX-017 | `Verify` | fails |
| **RH5104CommentsMustBeOnTheirOwnLineCommentKindTests** | | | |
| NoFixIsOfferedWhereTheCommentWouldDocumentADeclarationAboveItsOwnLine | RH5104-008, RH5104-010 | `VerifyNoCodeFixIsOffered` | fails |
| **RH5104CommentsMustBeOnTheirOwnLinePlacementTests** | | | |
| ACommentBehindAMemberABaseListOrAnArmGoesAboveItsFirstLine | RH5104-010, RH5104-004 | `VerifyEachCodeFixWithEndOfLine` | fails |
| ACommentInsideAStatementOrBehindAClosingBraceGoesAboveItsOwnLine | RH5104-010 | `VerifyEachCodeFixWithEndOfLine` | passes |
| ACommentBehindAUsingDirectiveAnEnumMemberOrInFrontOfOtherCodeGoesAboveTheCodeInFrontOfIt | RH5104-010 | `VerifyEachCodeFixWithEndOfLine` | fails |
| ACommentBehindAnAccessorOrAListElementGoesAboveItsFirstLine | RH5104-010 | `VerifyEachCodeFixWithEndOfLine` | fails |
| ACommentBehindAnEmbeddedStatementGoesAboveTheInnermostStatement | RH5104-010 | `VerifyEachCodeFixWithEndOfLine` | fails |
| ACommentBehindAMemberGoesAboveItsDocumentationAndAttributeLists | RH5104-010 | `VerifyEachCodeFixWithEndOfLine` | fails |
| ACommentBehindTheFirstLineOfAMemberOrBehindAnAttributeListGoesAboveItsDocumentationAndAttributeLists | RH5104-010 | `VerifyEachCodeFixWithEndOfLine` | fails |
| NoFixIsOfferedWhereTheTargetLineBeginsInsideALiteralOrDirectlyBehindIt | RH5104-006 | `VerifyNoCodeFixIsOffered` | fails |
| ACommentBehindCodeThatEndsWithAStringOverSeveralLinesGoesAboveThatCode | RH5104-006, RH5104-010 | `VerifyEachCodeFixWithEndOfLine` | fails |
| NoFixIsOfferedWhereTheMemberStartsBehindAnotherMember | RH5104-007 | `VerifyNoCodeFixIsOffered` | fails |
| NoFixIsOfferedWhereTheCommentWouldBecomeDocumentation | RH5104-008 | `VerifyNoCodeFixIsOffered` | fails |
| ACommentThatDocumentsNothingAboveItsTargetLineIsMoved | RH5104-008 | `VerifyEachCodeFixWithEndOfLine` | passes |
| ACommentBehindAWrappedAttributeListGoesAboveTheFirstLineOfTheList | RH5104-010 | `VerifyCodeFixWithEndOfLine` | fails |
| ACommentBehindTheWrappedBaseListOfADocumentedTypeGoesAboveTheDocumentation | RH5104-010 | `VerifyCodeFixWithEndOfLine` | fails |
| ACommentBehindALocalFunctionWithAttributesGoesAboveTheAttributes | RH5104-010 | `VerifyEachCodeFixWithEndOfLine` | fails |
| ACommentBehindAModifierGoesAboveTheAttributes | RH5104-010 | `VerifyCodeFixWithEndOfLine` | fails |
| ACommentBehindASecondMemberOnTheFirstLineOfADocumentedMemberGoesAboveTheDocumentation | RH5104-010 | `VerifyCodeFixWithEndOfLine` | fails |
| ACommentBehindAParameterGoesAboveTheAttributesOfTheParameter | RH5104-010 | `VerifyCodeFixWithEndOfLine` | fails |
| ACommentBehindTheBodyOfAFinallyCheckedOrUnsafeStaysWithThatBody | RH5104-010 | `VerifyEachCodeFixWithEndOfLine` | passes |
| ACommentBehindTheBodyOfALoopOrAScopeGoesAboveThatBody | RH5104-010 | `VerifyEachCodeFixWithEndOfLine` | fails |
| ACommentBehindABodyOnItsOwnLineGoesAboveTheMember | RH5104-010 | `VerifyCodeFixWithEndOfLine` | fails |
| ACommentBehindACallThatEndsWithALambdaBodyGoesAboveTheClosingBrace | RH5104-010 | `VerifyCodeFixWithEndOfLine` | passes |
| NoFixIsOfferedForADocumentationCommentBehindAModifierOrTheLastDeclarator | RH5104-008 | `VerifyNoCodeFixIsOffered` | fails |
| NoFixIsOfferedForACommentDirectlyBehindAStringThatIsTheLastElement | RH5104-006 | `VerifyNoCodeFixIsOffered` | passes |
| ABlankLineAboveTheTargetLineStays | RH5104-005, RH5104-010 | `VerifyEachCodeFixWithEndOfLine` | fails |
| TheMovedCommentIsIndentedLikeTheTargetLine | RH5104-004, RH5104-010 | `VerifyEachCodeFixWithEndOfLine` | fails |
| ACommentIsMovedOnceTheCommentInFrontOfItStandsAboveTheTargetLine | RH5104-007, RH5104-010 | `ApplyCodeFixAsync`, `Verify` | fails |
| ACommentBehindOneOfThreeWrappedElementsGoesAboveTheFirstLineOfThatElement | RH5104-010 | `VerifyEachCodeFixWithEndOfLine` | fails |
| NoFixIsOfferedPastADocumentationCommentThatStandsBehindAnAttributeList | RH5104-007 | `VerifyNoCodeFixIsOffered` | fails |
| **RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests** | | | |
| VerifyCommentBehindTheFirstTokenDoesNotStopTheReportAndWithholdsTheFix | RH5110-006, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineTextAroundTheSemicolonTests** | | | |
| CommentOnALineBehindTheClosingBraceThatTheFixChangesWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH5111AssignmentsMustHaveProperLineBreaksAnalyzerTests** | | | |
| ACommentOnTheLineTheFixJoinsWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH5111AssignmentsMustHaveProperLineBreaksFixGuardTests** | | | |
| VerifyCommentBehindTheSemicolonWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH5201MethodChainsShouldBeAlignedAnalyzerTests** | | | |
| ACommentOnALineOfTheChainTheFixOnlyIndentsDoesNotWithholdTheFix | SHARED-FIX-017 | `Verify` | passes |
| **RH5201MethodChainsShouldBeAlignedFirstCallTests** | | | |
| SpecExampleLinksBehindOwnLineCommentTailOutsideAnInterpolatedStringAreReportedWithoutAFix | RH5201-002, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH5302LogicalExpressionsShouldBeFormattedCorrectlyLoneOperatorTests** | | | |
| FixJoinsALoneOperatorBehindACommentWithItsRightOperand | RH5302-004, RH5302-006 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5307IndexerBracketedArgumentsShouldBeSingleLinedAnalyzerTests** | | | |
| SpecExampleCommentsOnTheLineOfTheListWithholdTheFix | RH5307-004, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH5308ConditionalExpressionsShouldBeFormattedCorrectlyJoinedConstructTests** | | | |
| FixSpreadsAConditionalWithABranchInParenthesesThatCannotStandOnOneLine | RH5308-003, RH5308-004 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5308ConditionalExpressionsShouldBeFormattedCorrectlyLoneOperatorTests** | | | |
| FixJoinsALoneOperatorBehindACommentWithItsBranch | RH5308-003, RH5308-004, RH5308-008 | `VerifyEachCodeFixWithEndOfLine` | passes |
| **RH5308ConditionalExpressionsShouldBeFormattedCorrectlyParenthesizedBranchTests** | | | |
| FixKeepsTheBlockCommentsInTheGapsOfTheParentheses | RH5308-004, SHARED-FIX-003 | `VerifyEachCodeFixWithEndOfLine` | passes |
| **RH5403StatementMustNotBeOnSingleLineLabelTests** | | | |
| SpecExampleCommentOnTheLineOfTheBlockWithholdsTheFix | RH5403-003, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH5404ElementMustNotBeOnSingleLineAnalyzerTests** | | | |
| VerifySpecificationExampleOfCommentInFrontOfTheSemicolonOfANestedClassWithholdsBothFixes | RH5404-004, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH5410FinalArrayInitializerItemsMustNotHaveTrailingCommasAnalyzerTests** | | | |
| SpecExampleACommentBehindTheCommaThatStartsTheLineOfTheBraceWithholdsTheFix | SHARED-TRAIL-003, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests** | | | |
| VerifySpecificationExampleOfADocumentationCommentBelowTheSemicolonKeepsTheFix | SHARED-EMPTY-012 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzerTests** | | | |
| VerifySpecificationExampleOfACommentBetweenTheBracesWithholdsTheFix | RH5417-003, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH5514MethodAttributeListsMustFollowShapeRulesAnalyzerTests** | | | |
| FixAllLeavesTheListsWithACommentOnTheirLine | SHARED-FIX-017 | `Verify` | fails |
| **RH5523ParameterAttributesMustFollowPlacementRulesAnalyzerTests** | | | |
| SpecificationExampleACommentOnTheLineOfTheClosingBracketWithholdsTheFix | SHARED-ATTR-029, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH5601UseTabsCorrectlyAnalyzerTests** | | | |
| ACommentOnTheLineOfTheTabDoesNotWithholdTheFix | SHARED-FIX-017 | `VerifyEachCodeFixWithEndOfLine` | passes |
| **RH5602CodeMustNotContainTrailingWhitespaceAnalyzerTests** | | | |
| ACommentInFrontOfTheReportedWhitespaceWithholdsTheFixInFixAll | SHARED-FIX-017 | `Verify` | fails |
| **RH5603FileMustNotEndWithANewlineAnalyzerTests** | | | |
| ACommentInFrontOfTheTrailingLineBreakDoesNotWithholdTheFix | SHARED-FIX-017 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5604CodeMustNotContainMixedLineEndingsAnalyzerTests** | | | |
| ACommentOnALineWhoseLineBreakTheFixReplacesDoesNotWithholdTheFix | SHARED-FIX-017 | `Verify` | passes |
| **RH6002CommasMustBeSpacedCorrectlyAnalyzerTests** | | | |
| VerifyACommentOnTheLineOfTheCommaWithholdsTheFix | RH6002-006, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH6023AssignmentOperatorsMustBeSpacedCorrectlyAnalyzerTests** | | | |
| ACommentOnTheLineOfTheEqualsSignWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| FixAllLeavesTheEqualsSignOnALineWithAComment | SHARED-FIX-017 | `Verify` | fails |
| **RH6025CommentsMustNotTouchCodeAnalyzerTests** | | | |
| ACommentThatTouchesCodeIsNotWithheldForItself | SHARED-FIX-017 | `VerifyEachCodeFixWithEndOfLine` | passes |
| **RH7103StaticElementsMustAppearBeforeInstanceElementsAnalyzerTests** | | | |
| ACommentOnALineTheFixOnlyMovesDoesNotWithholdTheFix | SHARED-FIX-017 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH7310EmptyRegionsShouldBeRemovedAnalyzerTests** | | | |
| ACommentOnTheLinesNextToAnEmptyRegionDoesNotWithholdTheFix | SHARED-FIX-017 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzerTests** | | | |
| ACommentBehindCodeIsNotWithheldForItself | SHARED-FIX-017 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzerTests** | | | |
| FixIsWithheldForAnOldDelimitedHeaderFollowedByCodeOnItsLine | SHARED-FIX-017 | `Verify` | fails |

### Changed

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| **IndexerParameterListTestsBase{TAnalyzer,TCodeFix}** | | | |
| CommentsAroundTheListKeepTheFix | SHARED-JOIN-004, SHARED-JOIN-005 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzerTests** | | | |
| VerifyFixReplacesPropertiesWithFieldsAndRenamesReferences | RH2001-004, RH2001-001 | `Verify` | passes |
| VerifyFixReplacesPropertiesWithFieldsAndRenamesReferencesCarriageReturnLineFeed | RH2001-004 | `Verify` | passes |
| VerifyFixKeepsACommentLineInFrontOfTheFirstToken | RH2001-007, RH2001-004 | `Verify` | passes |
| VerifyNoFixIsOfferedForAPropertyWithACommentAndAFieldBehindIt | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH2001PrivateAutoPropertiesShouldNotBeUsedAnonymousMemberTests** | | | |
| VerifyFixKeepsTheCommentsAroundAMemberWhoseNameItWrites | RH2001-012 | `Verify` | passes |
| **RH2001PrivateAutoPropertiesShouldNotBeUsedTriviaTests** | | | |
| VerifyFixIsOfferedForACommentInsideTheInitializerValue | RH2001-007 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyFixIsOfferedForACommentInFrontOfALinkOperatorOfTheInitializerValue | RH2001-007 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyFixWritesReorderedModifiersOnOneLineBehindTheLeadingTrivia | RH2001-004 | `Verify` | passes |
| VerifyNoFixIsOfferedForACommentInFrontOfTheFirstModifierOnItsLine | RH2001-004, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifyNoFixIsOfferedForACommentBehindTheProperty | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH2005FieldsMustBePrivateAnalyzerTests** | | | |
| ACommentBehindAFirstPublicThatEndsItsLineWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH3001NotOperatorShouldNotBeUsedAnalyzerTests** | | | |
| NotOperatorTriviaIsPreserved | characterization, no tag | `Verify` | passes |
| CommentBetweenTheNotOperatorAndItsOperandWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| CommentsAfterTheOperatorMoveInFrontOfTheOperand | RH3001-005 | `Verify` | passes |
| CommentAfterTheOperatorOfAWholeArgumentMovesInFrontOfTheOperand | RH3001-004, RH3001-005 | `Verify` | passes |
| FixOfACommentedWholeArgumentOnTheNextLineKeepsTheLineBreaks | RH3001-004, SHARED-FIX-006 | `VerifyCodeFixWithEndOfLine` | passes |
| NegationsSeparatedFromAWordBySpaceAreFixed | RH3001-009 | `Verify` | passes |
| NegationWhoseOperandIsSeparatedFromSelectByACommentIsFixed | RH3001-009 | `Verify` | passes |
| NegationSeparatedFromReturnByACommentIsFixed | RH3001-009 | `Verify` | passes |
| **RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzerTests** | | | |
| VerifyCommentBeforeTheParenthesesIsOfferedACodeFix | RH3002-008, RH3002-009 | `Verify` | passes |
| VerifyCommentBeforeThrowExpressionParenthesesIsKept | characterization, no tag | `Verify` | passes |
| CommentBetweenKeywordAndParenthesesAddsNoSpace | characterization, no tag | `Verify` | passes |
| VerifyCommentAfterThrowExpressionParenthesesIsKept | characterization, no tag | `Verify` | passes |
| FixSeparatesTheKeywordAndKeepsTheCommentsAroundTheParentheses | RH3002-008 | `Verify` | passes |
| **RH3002StatementMustNotUseUnnecessaryParenthesesDelimitedPositionTests** | | | |
| FixKeepsTheCommentsAroundTheParenthesesInTheRemainingPositions | RH3002-008 | `Verify` | passes |
| **RH3002StatementMustNotUseUnnecessaryParenthesesOperandTests** | | | |
| FixKeepsTheCommentsAroundTheParenthesesOfAnOperand | RH3002-008 | `Verify` | passes |
| **RH3002StatementMustNotUseUnnecessaryParenthesesReceiverTests** | | | |
| NestedParenthesesAroundConditionalAccessWithCommentInsideTheOuterPairAreFixed | characterization, no tag | `Verify` | passes |
| **RH3002StatementMustNotUseUnnecessaryParenthesesSpreadOfRangeTests** | | | |
| FixKeepsTheGapInFrontOfTheParenthesesOfASpreadRange | RH3002-008 | `Verify` | passes |
| **RH3002StatementMustNotUseUnnecessaryParenthesesWholeExpressionPositionTests** | | | |
| FixKeepsTheCommentsAroundTheParenthesesOfAConditionAndAWhenClause | RH3002-008 | `Verify` | passes |
| **RH3003UseStringEmptyForEmptyStringsAnalyzerTests** | | | |
| FixKeepsTheCommentsAroundTheLiteral | RH3003-004 | `Verify` | passes |
| FixOfCommentedLiteralOnTheNextLineKeepsTheLineBreakInFrontOfIt | SHARED-FIX-006, RH3003-004 | `VerifyCodeFixWithEndOfLine` | passes |
| FixOfCommentedInitializerOnTheNextLineKeepsTheLineBreakInFrontOfIt | SHARED-FIX-006, RH3003-004 | `VerifyCodeFixWithEndOfLine` | passes |
| FixOfCommentedArgumentOnTheNextLineKeepsTheLineBreakInFrontOfIt | SHARED-FIX-006, RH3003-004 | `VerifyCodeFixWithEndOfLine` | passes |
| FixOfCommentedLiteralBehindALineEndingInACommentKeepsTheLineBreakInFrontOfIt | SHARED-FIX-006, RH3003-004 | `VerifyCodeFixWithEndOfLine` | passes |
| FixOfCommentedLiteralBehindAnOperatorThatStartsItsLineKeepsTheLineBreakInFrontOfTheOperator | SHARED-FIX-006, RH3003-004 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH3004UseLambdaSyntaxAnalyzerTests** | | | |
| CommentInsideSingleReturnBlockIsPreserved | RH3004-003, RH3004-006 | `Verify` | passes |
| FixWritesAnExpressionBodyOnlyForASingleReturnStatement | RH3004-003, RH3004-006 | `Verify` | passes |
| **RH3004UseLambdaSyntaxBraceCommentTests** | | | |
| SpecExampleCommentBehindTheClosingBraceStandsBehindTheExpressionBody | RH3004-003 | `VerifyCodeFixWithEndOfLine` | passes |
| SpecExampleCommentInFrontOfTheClosingBraceOrBehindABlockThatDoesMoreKeepsTheBlockBody | RH3004-003, SHARED-FIX-017 | `VerifyEachCodeFixWithEndOfLine` | passes |
| SpecExampleCommentBehindTheClosingBraceOnALineOfCodeWithholdsTheFixInEveryPosition | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| CommentBehindTheClosingBraceInAnAssignmentStandsBehindTheExpressionBody | RH3004-003 | `VerifyEachCodeFixWithEndOfLine` | passes |
| CommentBehindTheClosingBraceInABranchOfAConditionalStandsBehindTheExpressionBody | RH3004-003 | `VerifyEachCodeFixWithEndOfLine` | passes |
| EndOfLineCommentBehindTheClosingBraceInAConditionalBranchKeepsTheNextLineWhereItStood | RH3004-003 | `VerifyCodeFixWithEndOfLine` | passes |
| CommentBehindTheClosingBraceInAnArrayAndACollectionInitializerStandsBehindTheExpressionBody | RH3004-003 | `VerifyEachCodeFixWithEndOfLine` | passes |
| CommentBehindTheClosingBraceInATupleElementStandsBehindTheExpressionBody | RH3004-003 | `VerifyCodeFixWithEndOfLine` | passes |
| CommentBehindTheClosingBraceInALambdaExpressionBodyStandsBehindTheExpressionBody | RH3004-003 | `VerifyCodeFixWithEndOfLine` | passes |
| CommentBehindTheClosingBraceInASwitchExpressionArmStandsBehindTheExpressionBody | RH3004-003 | `VerifyCodeFixWithEndOfLine` | passes |
| CommentBehindTheClosingBraceInsideParenthesesThatAreABinaryOperandStandsBehindTheExpressionBody | RH3004-003, RH3004-012 | `VerifyCodeFixWithEndOfLine` | passes |
| WhitespaceInFrontOfACommentBehindTheClosingBraceIsWrittenAsWritten | RH3004-003 | `VerifyEachCodeFixWithEndOfLine` | passes |
| TwoCommentsBehindTheClosingBraceStandBehindTheExpressionBody | RH3004-003 | `VerifyCodeFixWithEndOfLine` | passes |
| ParsedDocumentationStyleCommentBehindTheClosingBraceBelongsToTheNextTokenAndStaysInFrontOfIt | RH3004-003 | `VerifyCodeFixWithEndOfLine` | passes |
| UnparsedDelimitedDocumentationStyleCommentBehindTheClosingBraceStandsBehindTheExpressionBody | RH3004-003 | `Verify` | passes |
| UnparsedSingleLineDocumentationStyleCommentBehindTheClosingBraceStandsBehindTheExpressionBody | RH3004-003 | `Verify` | passes |
| ParsedSingleLineDocumentationStyleCommentBehindTheClosingBraceBelongsToTheNextTokenAndStaysInFrontOfIt | RH3004-003 | `VerifyCodeFixWithEndOfLine` | passes |
| DelimitedCommentOverTwoLinesBehindTheClosingBraceStandsBehindTheExpressionBody | RH3004-003 | `VerifyCodeFixWithEndOfLine` | passes |
| DelimitedCommentWithAHashLineBehindTheClosingBraceDoesNotWithholdTheFix | RH3004-003, RH3004-008 | `VerifyCodeFixWithEndOfLine` | passes |
| ParameterListCommentOverTwoLinesWithACommentBehindTheClosingBraceIsFixed | RH3004-003, RH3004-008 | `VerifyCodeFixWithEndOfLine` | passes |
| NestedAnonymousMethodWithACommentBehindTheClosingBraceIsFixedWhileTheOuterFixStaysWithheld | RH3004-003 | `Verify` | passes |
| AnonymousMethodReturnedFromALambdaBlockWithACommentBehindTheClosingBraceStandsBehindTheExpressionBody | RH3004-003 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH3004UseLambdaSyntaxModifierTests** | | | |
| FixKeepsACommentInFrontOfStatic | characterization, no tag | `Verify` | passes |
| SpecExampleStaticParameterListCommentKeepsItsLaterLineInItsColumn | RH3004-011 | `VerifyCodeFixWithEndOfLine` | passes |
| SpecExampleStaticParameterListCommentKeepsItsLaterLineInItsColumnWithCarriageReturnLineFeed | RH3004-011 | `VerifyCodeFixWithEndOfLine` | passes |
| FixKeepsTheLaterLineOfAParameterListCommentOfAStaticAsyncAnonymousMethod | RH3004-011 | `Verify` | passes |
| FixKeepsTheLaterLineOfAParameterListCommentOfAnAsyncStaticAnonymousMethod | RH3004-011 | `Verify` | passes |
| FixPlacesTheExpressionBodyBehindAClosingParenthesisOnALineAfterTheParameterListCommentOfAStaticAnonymousMethod | RH3004-011 | `VerifyCodeFixWithEndOfLine` | passes |
| FixOfAStaticAnonymousMethodIsWithheldOnlyForAParameterListCommentBetweenAParameterAndALaterComma | RH3004-011 | `Verify` | passes |
| **RH3004UseLambdaSyntaxMultiLineTokenAndDirectiveMoreTests** | | | |
| FixKeepsTheLaterLineOfAParameterListCommentThatSpansLinesInItsColumn | RH3004-011 | `Verify` | passes |
| FixKeepsTheLaterLineOfAParameterListCommentLeftOfTheNewParameterListColumn | RH3004-011 | `Verify` | passes |
| FixKeepsTheLaterLineOfAParameterListCommentLeftOfTheNewParameterListColumnWithCarriageReturnLineFeed | RH3004-011 | `VerifyCodeFixWithEndOfLine` | passes |
| FixKeepsTheLaterLineOfAParameterListCommentOfAnAsyncAnonymousMethod | RH3004-011 | `Verify` | passes |
| FixPlacesTheExpressionBodyBehindAClosingParenthesisOnALineAfterTheParameterListComment | RH3004-011 | `Verify` | passes |
| FixPlacesTheExpressionBodyBehindAClosingParenthesisOnALineAfterTheParameterListCommentWithCarriageReturnLineFeed | RH3004-011 | `VerifyCodeFixWithEndOfLine` | passes |
| FixKeepsAParameterListCommentBehindACommaAndIsWithheldForOneInFrontOfACommaOnALaterLine | RH3004-011, SHARED-FIX-010 | `Verify` | passes |
| SpecExampleACommentOnTheLineOfAParameterWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| FixKeepsTheLaterLineOfADelimitedDocumentationCommentInTheParameterList | RH3004-011 | `Verify` | passes |
| FixMovesTheParameterListOntoTheLineOfDelegateAndKeepsTheLaterCommentLine | RH3004-011 | `Verify` | passes |
| FixKeepsTheLaterLineOfAParameterListCommentInColumnZero | RH3004-011 | `Verify` | passes |
| FixKeepsEveryLaterLineOfAParameterListCommentOverThreeLines | RH3004-011 | `Verify` | passes |
| FixKeepsTheLaterLineOfAParameterListCommentWhenTheBlockStandsOnLinesOfItsOwn | RH3004-011 | `Verify` | passes |
| **RH3004UseLambdaSyntaxOperandTests** | | | |
| SpecExampleBlockBehindACastAndInALeftOperand | RH3004-012 | `Verify` | passes |
| SpecExampleBlockBehindACastAndInALeftOperandWithCarriageReturnLineFeed | RH3004-012 | `VerifyEachCodeFixWithEndOfLine` | passes |
| EndOfLineCommentBehindALeftOperandStaysBehindTheClosingParenthesis | RH3004-012 | `Verify` | passes |
| TriviaBehindALeftOperandStaysBehindTheClosingParenthesis | RH3004-012 | `Verify` | passes |
| DelimitedCommentInFrontOfARightOperandStaysInFrontOfTheOpeningParenthesis | RH3004-012 | `Verify` | passes |
| CommentInFrontOfTheNullForgivingOperatorStaysBehindTheClosingParenthesis | RH3004-012 | `Verify` | passes |
| SpecExampleCommentInFrontOfTheClosingBraceOfAnOperandThatOnlyReturnsAValue | RH3004-012, RH3004-003 | `Verify` | passes |
| SpecExampleCommentInFrontOfTheClosingBraceOfAnOperandThatOnlyReturnsAValueWithCarriageReturnLineFeed | RH3004-012, RH3004-003 | `VerifyEachCodeFixWithEndOfLine` | passes |
| CommentBehindTheClosingBraceOfARightOperandThatOnlyReturnsAValue | RH3004-012, RH3004-003 | `Verify` | passes |
| **RH3005UseReadableConditionsAnalyzerTests** | | | |
| CommentInFrontOfTheComparisonStaysInFront | RH3005-004, RH3005-006 | `Verify` | passes |
| FixOfCommentedComparisonOnTheNextLineKeepsTheLineBreakInFrontOfIt | SHARED-FIX-006, RH3005-004 | `VerifyCodeFixWithEndOfLine` | passes |
| FixOfCommentedComparisonBehindALogicalOperatorKeepsTheLineBreakInFrontOfIt | SHARED-FIX-006, RH3005-004 | `VerifyCodeFixWithEndOfLine` | passes |
| FixOfComparisonFollowedByACommentAndALineBreakKeepsTheLineBreakBehindIt | SHARED-FIX-006, RH3005-004 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH3006ConditionalExpressionsMustDeclarePrecedenceAnalyzerTests** | | | |
| FixKeepsTheCommentInFrontOfTheOperandOutsideTheParentheses | RH3006-003 | `Verify` | passes |
| FixOfCommentedOperandOnTheNextLineKeepsTheLineBreakInFrontOfIt | SHARED-FIX-006, RH3006-003 | `VerifyCodeFixWithEndOfLine` | passes |
| FixOfOperandBehindABlankLineAndACommentWritesTheDocumentsLineEnding | SHARED-FIX-006, SHARED-FIX-008, RH3006-003 | `VerifyCodeFixWithEndOfLine` | passes |
| FixOfCommentedOperandOnTheNextLineKeepsTheLineBreakInFrontOfTheSemicolonLine | SHARED-FIX-006 | `VerifyCodeFixWithEndOfLine` | passes |
| FixOfCommentedLeftOperandOnTheNextLineKeepsTheLineBreakInFrontOfIt | SHARED-FIX-006, RH3006-003 | `VerifyCodeFixWithEndOfLine` | passes |
| FixOfCommentedOperandOfAnArgumentOnTheNextLineKeepsTheLineBreakInFrontOfIt | SHARED-FIX-006, RH3006-003 | `VerifyCodeFixWithEndOfLine` | passes |
| FixOfCommentedPatternOperandOnTheNextLineKeepsTheLineBreakInFrontOfIt | SHARED-FIX-006, RH3006-003 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH3101DoNotPrefixCallsWithBaseUnlessLocalImplementationExistsAnalyzerTests** | | | |
| CommentInAnElementAccessStaysBehindThis | RH3101-006 | `Verify` | passes |
| **RH3103UseShorthandForNullableTypesAnalyzerTests** | | | |
| NullableGenericInTypeofPreservesInnerComments | RH3103-004 | `Verify` | passes |
| FixWritesTheShorthand | RH3103-004 | `Verify` | passes |
| **RH3103UseShorthandForNullableTypesTriviaTests** | | | |
| FixKeepsACommentInFrontOfTheClosingBracketOfATypeThatEndsItsLine | RH3103-004, RH3103-005 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH3104DoNotUseDefaultValueTypeConstructorAnalyzerTests** | | | |
| CommentsAroundTheCreationDoNotWithholdTheFix | RH3104-004, RH3104-006 | `Verify` | passes |
| **RH3105DoNotPrefixLocalMembersWithThisAnalyzerTests** | | | |
| CommentsOutsideTheAccessDoNotWithholdTheFix | RH3105-004, RH3105-006 | `Verify` | passes |
| **RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzerTests** | | | |
| CommentInFrontOfTheParameterListDoesNotWithholdTheFix | SHARED-PARENS-002, SHARED-PARENS-003 | `Verify` | passes |
| **RH3107UnnecessaryAttributeConstructorParenthesesShouldBeRemovedAnalyzerTests** | | | |
| FixRemovesTheEmptyArgumentListAndKeepsACommentInFrontOfIt | SHARED-PARENS-002 | `Verify` | passes |
| FixLeavesOneSpaceBetweenTheCommentsOnBothSidesOfTheArgumentList | SHARED-PARENS-002 | `Verify` | passes |
| FixLeavesNoSpaceInFrontOfTheClosingBracket | SHARED-PARENS-002 | `Verify` | passes |
| CommentOnTheLineOfTheArgumentListWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests** | | | |
| VerifyDocumentationCommentBehindTheSemicolonFollowsTheCreatedClosingBrace | SHARED-BODY-003 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH3202ExpressionStyleMethodsShouldNotBeUsedChainedMemberTests** | | | |
| VerifySpecificationExampleOfACommentTailInFrontOfTheMethodsOwnTokenWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifySpecificationExampleOfACommentTailInFrontOfATokenOfTheMemberInFrontWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH3202ExpressionStyleMethodsShouldNotBeUsedParenthesisCommentTests** | | | |
| VerifyFixWritesOneSpaceBehindACommentThatFollowsAParenthesisInTheBody | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | passes |
| FixDoesNotWrapAnArgumentListWithADocumentationCommentThatDocumentsNothing | SHARED-FIX-007, FMT-DOC-014 | `Verify` | passes |
| SpecExampleCommentThatTouchesTheChangedCodeStaysAsWritten | SHARED-FIX-007, FMT-PIPE-010, FMT-SPACE-046 | `VerifyEachCodeFixWithEndOfLine` | passes |
| **RH3202ExpressionStyleMethodsShouldNotBeUsedSharedLineTests** | | | |
| CommentBetweenTheMethodAndAMemberBehindItWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| CommentBetweenTheMemberInFrontAndTheMethodWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifySpecificationExampleOfASharedLineAcrossACommentWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifySpecificationExampleOfAnOrdinaryAndADocumentationCommentInOneGapWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| FixLeavesTheMemberBehindOnALineThatBeginsWithTheTailOfAMultiLineComment | RH3202-002 | `VerifyUnderBothLineEndings` | passes |
| FixSeparatesTheMemberBehindWhenTheConvertedMethodBeginsItsLineBehindAComment | RH3202-002, SHARED-FIX-007 | `VerifyUnderBothLineEndings` | passes |
| **RH3203ExpressionStyleConstructorsShouldNotBeUsedAnalyzerTests** | | | |
| VerifyCommentTrailingTheSemicolonWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| CommentBetweenTwoConstructorsOnOneLineWithholdsBothFixes | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzerTests** | | | |
| FixWritesTheLiteralWithTheSameValue | RH3204-003 | `Verify` | passes |
| **RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzerTests** | | | |
| VerifyCommentTrailingTheSemicolonWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH3206ExpressionStyleConversionOperatorsShouldNotBeUsedAnalyzerTests** | | | |
| VerifyCommentTrailingTheSemicolonWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH3207ExpressionStyleFinalizersShouldNotBeUsedAnalyzerTests** | | | |
| VerifyCommentTrailingTheSemicolonWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH3208ExpressionStyleLocalFunctionsMovedStatementColumnTests** | | | |
| VerifyStatementBehindCommentOnLabelContinuationLineAtLabelColumnTakesColumnBelowLabelLine | SHARED-AFTERBRACE-002, SHARED-STMT-007 | `Verify` | passes |
| VerifyStatementBehindCommentOnLabelContinuationLineDeeperThanLabelTakesColumnBelowLabelLine | SHARED-AFTERBRACE-002, SHARED-STMT-007 | `Verify` | passes |
| VerifyStatementBehindCommentTakesColumnBelowOpeningBraceWhenLocalFunctionStartsOnLastLineOfMultiLineCommentInsideObjectInitializer | SHARED-AFTERBRACE-002, SHARED-STMT-007 | `Verify` | passes |
| VerifyStatementBehindCommentTakesColumnBelowOpeningBraceWhenLocalFunctionStartsOnWrappedArgumentLineInsideObjectInitializer | SHARED-AFTERBRACE-002, SHARED-STMT-007 | `Verify` | passes |
| VerifyStatementBehindCommentTakesColumnBelowOpeningBraceWhenLocalFunctionStartsOnLineOfNestedUnbracedStatementInsideObjectInitializer | SHARED-AFTERBRACE-002, SHARED-STMT-007 | `Verify` | passes |
| VerifyStatementBehindCommentTakesColumnBelowLabelLineWhenLocalFunctionStartsOnLastLineOfMultiLineCommentInSwitchSectionInsideObjectInitializer | SHARED-AFTERBRACE-002, SHARED-STMT-007 | `Verify` | passes |
| VerifyStatementBehindCommentTakesColumnBelowOpeningBraceWhenLocalFunctionStartsOnLineOfClosingBraceOfEarlierBlockInsideObjectInitializer | SHARED-AFTERBRACE-002, SHARED-STMT-007 | `Verify` | passes |
| VerifySpecExampleStatementBehindCommentTakesColumnBelowOpeningBraceWhenLocalFunctionStartsOnWrappedArgumentLine | SHARED-AFTERBRACE-002, SHARED-STMT-007 | `Verify` | passes |
| VerifyStatementsBehindCommentsOnLabelContinuationLinesTakeColumnBelowTheirLabelLines | SHARED-AFTERBRACE-002, SHARED-STMT-007 | `Verify` | passes |
| VerifyStatementBehindCommentTakesColumnBelowLabelLineWhenLocalFunctionStandsOnThatLine | SHARED-AFTERBRACE-002, SHARED-STMT-007 | `Verify` | passes |
| **RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzerTests** | | | |
| VerifyCommentTrailingTheSemicolonWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| FixLaysOutTheBlockFromTheLabelBehindACommentOnTheLineOfTheColon | RH3208-003, FMT-PIPE-041 | `VerifyCodeFixWithEndOfLine` | passes |
| FixLaysOutTheBlockFromTheFirstLabelBehindACommentBetweenTwoLabels | RH3208-003 | `VerifyCodeFixWithEndOfLine` | passes |
| FixLaysOutTheBlockFromTheLabelBehindACommentAndAStatement | RH3208-003 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyStatementBehindCommentHoldingEveryLineBreakMovesBelowComment | SHARED-AFTERBRACE-002, RH3208-002 | `Verify` | passes |
| VerifyStatementBehindCommentHoldingEveryLineBreakMovesBelowCommentWithCarriageReturnLineFeed | SHARED-AFTERBRACE-002, RH3208-002 | `Verify` | passes |
| VerifyFixAllMovesStatementsBehindCommentsHoldingEveryLineBreakInOneIteration | SHARED-AFTERBRACE-002, RH3208-002 | `Verify` | passes |
| VerifyStatementBehindCommentHoldingEveryLineBreakMovesBelowCommentInSwitchSection | SHARED-AFTERBRACE-002, RH3208-002 | `Verify` | passes |
| VerifyStatementBelowCommentEndingItsLineGetsOneBlankLine | SHARED-AFTERBRACE-001, RH3208-002 | `Verify` | passes |
| VerifyStatementBehindSingleLineCommentStaysOnClosingBraceLine | SHARED-AFTERBRACE-002 | `Verify` | passes |
| VerifyStatementBehindCommentOnLabelContinuationLineTakesColumnBelowLabelLine | SHARED-AFTERBRACE-002, SHARED-STMT-007 | `Verify` | passes |
| VerifyStatementBehindCommentTakesColumnBelowOpeningBraceLineWhenLocalFunctionStartsItsLineInsideObjectInitializer | SHARED-AFTERBRACE-002, SHARED-STMT-007 | `Verify` | passes |
| VerifyStatementBehindCommentTakesColumnBelowOpeningBraceLineWhenLocalFunctionSharesEarlierStatementsLineInsideObjectInitializer | SHARED-AFTERBRACE-002, SHARED-STMT-007 | `Verify` | passes |
| VerifyStatementBehindCommentTakesSectionColumnWhenLocalFunctionSharesCaseLabelLineInsideObjectInitializer | SHARED-AFTERBRACE-002 | `Verify` | passes |
| **RH3209GetOnlyPropertiesShouldUseAnExpressionBodyAnalyzerTests** | | | |
| FixWritesTheFormattersExpressionBody | SHARED-GETONLY-005 | `Verify` | passes |
| FixKeepsDocumentationAttributesAndCommentsInFrontOfTheAccessorList | SHARED-GETONLY-005 | `Verify` | passes |
| CommentBehindTheSemicolonOrTheBraceWithholdsTheFix | SHARED-GETONLY-003, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| CommentBehindTheReturnStatementWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifySpecificationExampleOfAMemberOfATypeWrittenOnOneLineBehindACommentWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| CommentBehindTheMemberWithTheSiblingOnTheNextLineKeepsTheFix | SHARED-GETONLY-005, SHARED-GETONLY-008 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifySpecificationExampleOfACommentInTheGapToASiblingWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| MultiLineCommentBehindTheMemberWithTheSiblingOnTheNextLineWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH3210GetOnlyIndexersShouldUseAnExpressionBodyAnalyzerTests** | | | |
| CommentBehindTheClosingBraceWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| FixKeepsCarriageReturnLineFeedLineEndings | SHARED-GETONLY-005 | `VerifyCodeFixWithEndOfLine` | passes |
| CommentBetweenTheIndexerAndAMemberInFrontOfItWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH4115LocalVariableCasingAnalyzerTests** | | | |
| FixKeepsTheLayoutAndCommentsOfAMultiLineAnonymousObjectMember | SHARED-CASING-015 | `Verify`, `TryApplyCodeFixAtAsync` | passes |
| **RH5002IfStatementsShouldBePrecededByABlankLineAnalyzerTests** | | | |
| VerifyFixInsertsOneBlankLineForSpecExampleOfCommentsEndingOnStatementLine | SHARED-STMT-004 | `Verify` | passes |
| VerifyFixMovesStatementBehindCommentStartingBehindPreviousStatement | SHARED-STMT-004 | `Verify` | passes |
| VerifyFixMovesStatementBehindCommentStartingBehindPreviousStatementWithCarriageReturnLineFeed | SHARED-STMT-004 | `Verify` | passes |
| VerifyFixMovesStatementBehindSingleLineCommentSharingPreviousStatementLine | SHARED-STMT-004 | `Verify` | passes |
| SpecExampleMovedStatementsInsideObjectInitializerTakeColumnBelowOpeningBraceLine | SHARED-STMT-004, SHARED-STMT-007 | `VerifyEachCodeFixWithEndOfLine` | passes |
| SpecExampleMovedStatementCopiesTheTabInFrontOfTheOpeningLineAsASpace | SHARED-STMT-007, SHARED-FIX-016 | `VerifyCodeFixWithEndOfLine` | passes |
| MovedStatementsInsideAnonymousObjectCollectionInitializerAndWithInitializerTakeColumnBelowOpeningBraceLine | SHARED-STMT-007 | `VerifyEachCodeFixWithEndOfLine` | passes |
| **RH5010BreakStatementsShouldBePrecededByABlankLineAnalyzerTests** | | | |
| VerifySameLineBlockCommentIsPreservedInsideBracedSwitchSection | characterization, no tag | `Verify` | passes |
| VerifyMultilineBlockCommentConvergesInsideBracedSwitchSection | characterization, no tag | `Verify` | passes |
| **RH5021LocalDeclarationsShouldBeFollowedByABlankLineDeconstructionTests** | | | |
| VerifyFixMovesExpressionStatementBehindCommentTailOfDeconstructionDeclarationToItsOwnLine | SHARED-STMT-004, SHARED-BLANK-009 | `Verify` | passes |
| **RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzerTests** | | | |
| VerifyDiagnosticKeepsSiblingColumnWhenPrecedingLineStartsWithComment | SHARED-STMT-007 | `Verify` | passes |
| VerifyMovedStatementTakesColumnBelowLabelLineThatStartsWithAComment | SHARED-STMT-007 | `Verify` | passes |
| VerifyMovedStatementTakesColumnBelowOpeningBraceWhenPrecedingStatementStartsOnLastLineOfMultiLineCommentInsideObjectInitializer | SHARED-STMT-004, SHARED-STMT-007 | `Verify` | passes |
| VerifyMovedStatementTakesColumnBelowLabelLineWhenPrecedingStatementStartsOnLastLineOfMultiLineCommentInSwitchSectionInsideObjectInitializer | SHARED-STMT-004, SHARED-STMT-007 | `Verify` | passes |
| VerifyMovedStatementTakesColumnBelowOpeningBraceWhenPrecedingStatementStartsOnLastLineOfMultiLineCommentStartingItsOwnLineInsideObjectInitializer | SHARED-STMT-004, SHARED-STMT-007 | `Verify` | passes |
| VerifyMovedStatementTakesColumnBelowLabelLineWhenOnlySectionStatementBelowLabelContinuationStandsBehindTailOfMultiLineComment | SHARED-STMT-004, SHARED-STMT-007 | `Verify` | passes |
| **RH5029LocalDeclarationsShouldBePrecededByABlankLineDeconstructionTests** | | | |
| VerifyFixMovesDeconstructionDeclarationBehindEmptyStatementAndCommentTailToItsOwnLine | SHARED-STMT-004, SHARED-BLANK-009 | `Verify` | passes |
| **RH5101FirstArgumentShouldBeOnSameLineAnalyzerTests** | | | |
| VerifyCommentBehindTokenBeforeOpeningParenthesisIsOfferedACodeFix | RH5101-004 | `Verify` | passes |
| **RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests** | | | |
| VerifyCommentBehindTokenBeforeOpeningParenthesisIsOfferedACodeFix | RH5102-004 | `Verify` | passes |
| **RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzerTests** | | | |
| VerifySplitStatementKeepsSiblingColumnWhenPrecedingLineStartsWithComment | RH5103-003, SHARED-STMT-007 | `Verify` | passes |
| FixAllKeepsSiblingColumnWhenPrecedingLineStartsWithComment | RH5103-003, SHARED-STMT-007 | `Verify` | passes |
| VerifySplitStatementTakesColumnBelowLabelLineThatStartsWithAComment | RH5103-003, SHARED-STMT-007 | `Verify` | passes |
| VerifyStatementsInSwitchSectionsAreFixedOneLevelBelowTheLineOnWhichTheirLabelStarts | RH5103-001, RH5103-003, SHARED-STMT-007 | `Verify` | passes |
| SpecExampleMovedStatementsTakeColumnBelowTheLineOnWhichTheirListOpens | RH5103-003, SHARED-STMT-007 | `Verify` | passes |
| **RH5103CodeMustNotContainMultipleStatementsOnOneLineTabTests** | | | |
| TheCopyKeepsEveryWhitespaceCharacterAndWritesOneSpaceForEachTab | SHARED-FIX-016, SHARED-STMT-007 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5104CommentsMustBeOnTheirOwnLineCommentKindTests** | | | |
| CommentsAreMovedWhereTheirLineDoesNotStartADeclaration | RH5104-008 | `VerifyMovedComments` | passes |
| CommentsOnALaterLineOfADeclarationAreMoved | RH5104-001, RH5104-008 | `VerifyMovedComments` | passes |
| **RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzerTests** | | | |
| CommentsOutsideTheListKeepTheFix | RH5106-003, RH5106-004 | `VerifyEachCodeFixWithEndOfLine` | passes |
| **RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzerTests** | | | |
| FixIsOfferedForACommentBehindTheClosingParenthesisOrInFrontOfTheOpeningParenthesis | RH5107-004, RH5107-003 | `VerifyEachCodeFixWithEndOfLine` | passes |
| CommentBehindAClosingParenthesisThatJoinsTheLastParameterWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH5108ParameterListMustFollowDeclarationAnalyzerTests** | | | |
| SpecExampleCommentsOutsideTheListKeepTheFix | RH5108-003, RH5108-004 | `VerifyEachCodeFixWithEndOfLine` | passes |
| FixKeepsTheOpeningParenthesisOfALambdaThatStartsALineAndTheCommentsOutsideTheList | RH5108-003, RH5108-004 | `VerifyEachCodeFixWithEndOfLine` | passes |
| **RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzerTests** | | | |
| VerifyCommentBehindTokenBeforeOpeningParenthesisIsOfferedACodeFix | RH5109-004 | `Verify` | passes |
| **RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests** | | | |
| VerifyFixIsOfferedWhereCommentBlocksJoin | RH5110-003 | `Verify` | passes |
| VerifyFixIsOfferedWhereCommentKeepsColonOnItsOwnLine | RH5110-003 | `Verify` | passes |
| VerifyFixKeepsTheTypeParameterBelowWhereWithACommentBelowIt | FMT-BREAK-037 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifySpecificationExampleOfCommentsThatDoNotStopTheReportIsFixed | RH5110-006, RH5110-003 | `Verify` | passes |
| VerifyExtensionBlockBehindAFieldBehindABlockCommentOnItsLineIsReportedAndFixed | RH5110-006, RH5110-003 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeAroundTheClausesTests** | | | |
| VerifyALineCommentBehindTheLastClauseWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifyATabInsideACommentOnTheLineOfTheFirstTokenOfAnExpressionCountsAsOneColumn | RH5110-003, SHARED-FIX-013, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineTextAroundTheSemicolonTests** | | | |
| VerifySpecificationExampleOfTheOtherSideOfTextInFrontOfTheSemicolon | RH5110-003, FMT-STRUCT-031, FMT-STRUCT-018, FMT-PIPE-035 | `VerifyEachCodeFixWithEndOfLine` | passes |
| SemicolonWithOnlyWhitespaceInFrontOfItGoesWhenTheBodyIsLaidOut | FMT-PIPE-010, RH5110-003, FMT-STRUCT-031 | `VerifyTextBehindTheClosingBraceWhenTheBodyIsLaidOut` | passes |
| EmptyTypeBecomesASemicolonDeclarationWithOnlyWhitespaceInFrontOfTheSemicolonWhenItsBodyIsLaidOut | FMT-PIPE-035, FMT-STRUCT-018, RH5110-003, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | passes |
| CommentAndSemicolonStayWhenTheNextMemberIsMovedToItsOwnLine | RH5110-003, SHARED-FIX-007, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5111AssignmentsMustHaveProperLineBreaksAssignedInitializerTests** | | | |
| CommentThatTouchesCodeInsideTheAssignmentGetsItsSpace | SHARED-FIX-007, FMT-PIPE-010, FMT-SPACE-046 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5111AssignmentsMustHaveProperLineBreaksAssignmentExpressionFixGuardTests** | | | |
| SpecExampleCommentInTheDeclarationAroundTheAssignmentDoesNotWithholdTheFix | RH5111-005, SHARED-FIX-010 | `VerifyCodeFixWithEndOfLine` | passes |
| TriviaOutsideTheGapsAroundTheOperatorDoesNotWithholdTheFix | RH5111-005 | `VerifyFixAllInOneIterationWithEndOfLine` | passes |
| OuterFixIsOfferedWhileTheAssignmentWithACommentInFrontOfItsOperatorStaysReported | RH5111-003, RH5111-005 | `VerifyOneFixLeavesOneDiagnostic` | passes |
| **RH5111AssignmentsMustHaveProperLineBreaksConditionalAccessTests** | | | |
| ACommentInsideTheAssignmentOnALineTheFixWouldChangeWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifyFixKeepsTheLayoutBesideACommentThatMovesNoAnchor | RH5111-006, FMT-PIPE-017 | `VerifyStatementUnderBothLineEndings` | passes |
| **RH5111AssignmentsMustHaveProperLineBreaksFixGuardTests** | | | |
| VerifyCommentsAndExcludedCodeOutsideTheGapsAroundTheEqualsSignDoNotWithholdTheFix | RH5111-005 | `VerifyEachCodeFixWithEndOfLine` | passes |
| VerifyCommentInsideAnInitializerThatIsTheValueDoesNotWithholdTheFix | RH5111-005 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyCommentBelowTheSemicolonDoesNotWithholdTheFix | RH5111-005 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyCommentBehindTheAttributeListOfAPropertyDoesNotWithholdTheFix | RH5111-005 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyCommentInTheAttributeListOfAParameterDoesNotWithholdTheFix | RH5111-005 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyCommentInTheAttributeListOfAnEnumMemberDoesNotWithholdTheFix | RH5111-005 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyCommentInsideTheValueOfAnEnumMemberDoesNotWithholdTheFix | RH5111-005 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyOneFixOfAnAssignmentLaysOutANestedAssignmentWithACommentInsideItsValue | RH5111-005 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5112WrappedFluentCallsShouldKeepFirstCallOnOriginalLineAnalyzerTests** | | | |
| VerifyCommentInsideRootArgumentListDoesNotKeepFirstLinkInPlace | RH5112-001, RH5112-003, SHARED-CHAIN-001 | `Verify` | passes |
| VerifyFixOfChainBehindLineLeadingCommentMatchesTheFormatter | RH5112-003 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzerTests** | | | |
| VerifyACommentBetweenTheDeclarationAndAMemberInFrontWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| SpecExampleFixIsOfferedForADeclarationWithACommentInsideItsVariableDeclaration | RH5113-005 | `VerifyCodeFixWithEndOfLine` | passes |
| FixIsOfferedForADeclarationWithADocumentationStyleCommentInsideItsVariableDeclaration | RH5113-005 | `VerifyCodeFixInDocumentationMode` | passes |
| SpecExampleFixIsOfferedForAPropertyWithACommentBehindTheEqualsOfItsInitializer | RH5113-005 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5114UsingDirectivesMustBePlacedOnSeparateLinesAnalyzerTests** | | | |
| BlockCommentBetweenTheDirectivesWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| BlockCommentInFrontOfTheFirstDirectiveWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH5115IndexAccessMustStayOnExpressionLineAnalyzerTests** | | | |
| JoinIsOfferedNextToAnUnsupportedShapeOutsideTheGap | RH5115-004 | `VerifyCodeFixWithEndOfLine` | passes |
| FixIsOfferedOutsideAChainInTheInitializerOfAPropertyWithACommentInFrontOfItsAccessorList | FMT-UNSUP-025 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5116NullForgivingOperatorMustStayOnExpressionLineAnalyzerTests** | | | |
| FixIsOfferedOutsideAChainInTheInitializerOfAPropertyWithACommentInFrontOfItsAccessorList | FMT-UNSUP-025 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5201MethodChainsShouldBeAlignedAnalyzerTests** | | | |
| VerifySameLineFixPreservesBlockCommentInTokenGap | RH5201-005 | `Verify` | passes |
| VerifyLaterLinkOnLineStartingWithBlockCommentIsDetectedAndFixed | RH5201-001, RH5201-005, SHARED-COMMENT-011 | `Verify` | passes |
| VerifyLaterLinkOnLineStartingWithBlockCommentIsDetectedAndFixedWithCrLf | RH5201-001, RH5201-005, SHARED-COMMENT-011 | `Verify` | passes |
| VerifyFixBreaksLinkBehindMultiLineCommentTail | SHARED-COMMENT-012, SHARED-CHAIN-008 | `Verify` | passes |
| VerifyFixBreaksLinkBehindMultiLineCommentTailWithCarriageReturnLineFeed | SHARED-COMMENT-012, SHARED-CHAIN-008 | `Verify` | passes |
| VerifyLinkInAnchorColumnBehindMisalignedCommentTailIsReported | RH5201-002 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5201MethodChainsShouldBeAlignedFirstCallTests** | | | |
| VerifyLinksBehindOwnLineCommentTailInAnchorColumnAreReportedAndFixed | RH5201-002, RH5201-006, RH5201-005, SHARED-COMMENT-012 | `Verify` | passes |
| VerifyLinkBehindSecondCommentBehindOwnLineCommentTailInAnchorColumnIsReportedAndFixed | RH5201-002, RH5201-005 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyLinkBehindTailOfCommentStartingBehindOwnLineCommentInAnchorColumnIsReportedAndFixed | RH5201-002, RH5201-005 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyFirstCallBehindFirstLinkHeldByBlockCommentInFrontOfItIsReportedAndFixed | RH5201-006, RH5201-005 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyFirstLinkBehindOwnLineCommentTailInRootColumnIsNotReported | RH5201-006, RH5201-005, RH5201-002, SHARED-CHAIN-004, SHARED-CHAIN-005 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzerTests** | | | |
| VerifyFixLaysOutObjectCreation | RH5301-004 | `Verify` | passes |
| VerifyFixLaysOutObjectCreationWithCarriageReturnLineFeed | RH5301-004 | `Verify` | passes |
| VerifyFixKeepsADocumentationCommentInFrontOfTheClosingBraceOfAMemberSettingInitializerOnTheMemberLine | RH5301-004, FMT-BREAK-001, FMT-BREAK-021 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5302LogicalExpressionsShouldBeFormattedCorrectlyAnalyzerTests** | | | |
| VerifyCommentBeforeOperatorIsStillFixed | RH5302-004, RH5302-005 | `Verify` | passes |
| VerifyCommentInFrontOfOperatorDoesNotWithholdFix | RH5302-004, RH5302-005 | `Verify` | passes |
| VerifyCommentInFrontOfOperatorDoesNotWithholdFixWithCarriageReturnLineFeed | RH5302-004, RH5302-005 | `Verify` | passes |
| VerifySpecExampleCommentBehindAnOperatorOutsideTheChainDoesNotWithholdFix | RH5302-005 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5302LogicalExpressionsShouldBeFormattedCorrectlyLoneOperatorTests** | | | |
| FixJoinsALoneOperatorWithItsRightOperand | RH5302-004, RH5302-006 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5303CollectionInitializerShouldBeFormattedCorrectlyAnalyzerTests** | | | |
| VerifyLaterElementOnLineStartingWithCommentIsDetectedAndFixed | RH5303-002, RH5303-005, SHARED-COMMENT-011 | `Verify` | passes |
| VerifyLaterElementOnLineStartingWithCommentIsDetectedAndFixedWithCrLf | RH5303-002, RH5303-005, SHARED-COMMENT-011 | `Verify` | passes |
| VerifyFixIsOfferedWhenTheDeclarationAroundTheObjectCreationHoldsACommentTheFormatterRefuses | RH5303-005, SHARED-FIX-010 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyFixIsOfferedWhenTheStatementAroundTheObjectCreationHoldsACommentTheFormatterRefuses | RH5303-005, SHARED-FIX-010 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyFixIsOfferedForACollectionCreationBehindACommentedPropertyInitializerEquals | SHARED-FIX-010, FMT-UNSUP-003 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyFixIsOfferedForACollectionCreationBehindACommentedAssignmentOperator | SHARED-FIX-010, FMT-UNSUP-003 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzerTests** | | | |
| VerifyFixLaysOutCollectionExpression | RH5305-004 | `Verify` | passes |
| VerifyFixLaysOutCollectionExpressionWithCarriageReturnLineFeed | RH5305-004 | `Verify` | passes |
| VerifyFixLeavesTheCodeInFrontOfTheCollectionExpressionAsWritten | RH5305-004, SHARED-FIX-006 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzerTests** | | | |
| VerifyCodeFixForListPatternWithDocumentationCommentPreservesTheComment | characterization, no tag | `Verify` | passes |
| **RH5307IndexerBracketedArgumentsShouldBeSingleLinedAnalyzerTests** | | | |
| VerifyDiagnosticAndCodeFixForMultilineIndexerArgumentsWithTrailingComment | RH5307-001, RH5307-003, RH5307-004 | `Verify` | passes |
| VerifyFixJoinsArgumentList | RH5307-004 | `Verify` | passes |
| VerifyFixJoinsArgumentListWithCarriageReturnLineFeed | RH5307-004 | `Verify` | passes |
| VerifyFixJoinsListBehindAReceiverElementAccessWithAComment | RH5307-004 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyFixJoinsListBehindACommentInAnotherArgumentList | RH5307-004, SHARED-FIX-006 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyFixesJoinEveryReportedListWhateverItsReceiverOrContainer | RH5307-004 | `Verify` | passes |
| VerifyFixJoinsConditionalElementAccessListsAndKeepsTheCodeAround | RH5307-001, RH5307-003, RH5307-004, SHARED-FIX-006 | `Verify` | passes |
| VerifyFixJoinsConditionalElementAccessListWithCommentInFrontOfQuestionMark | RH5307-001, RH5307-004 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyFixJoinsConditionalElementAccessListWithCommentBehindQuestionMark | RH5307-001, RH5307-004 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzerTests** | | | |
| FixIsOfferedWhenTheStatementHoldsACommentTheFormatterRefusesOutsideTheConditional | RH5308-004, RH5308-005, SHARED-FIX-010 | `VerifyCodeFixWithEndOfLine` | passes |
| SpecExampleConditionalWithACommentElsewhereInTheStatementDoesNotWithholdTheFix | RH5308-004, RH5308-005 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5308ConditionalExpressionsShouldBeFormattedCorrectlyJoinedConstructTests** | | | |
| FixSpreadsAConditionalWithABranchInParentheses | RH5308-003, RH5308-004 | `VerifyFirstFix` | passes |
| **RH5308ConditionalExpressionsShouldBeFormattedCorrectlyLoneOperatorTests** | | | |
| FixJoinsALoneOperatorWithItsBranch | RH5308-003, RH5308-004, RH5308-008 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5308ConditionalExpressionsShouldBeFormattedCorrectlyParenthesizedBranchTests** | | | |
| FixKeepsTheTriviaInTheGapsOfTheParentheses | RH5308-004, SHARED-FIX-003 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5401ExpressionStyleGetOnlyPropertiesShouldBeSingleLinedAnalyzerTests** | | | |
| VerifyFixPlacesAnAttributeListWithACommentBetweenItsBracketsOnALineOfItsOwn | RH5401-003, RH5401-004 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyFixKeepsABlockCommentBetweenAnAttributeListAndTheProperty | RH5401-003, RH5401-004 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyFixKeepsTheBlankLinesAndCommentsOfAttributeListsThatTheFormatterKeeps | RH5401-003, RH5401-004 | `Verify` | passes |
| VerifyACommentBehindTheSemicolonWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH5402BracesForMultiLineStatementsMustNotShareLineAnalyzerTests** | | | |
| SpecExampleTheMovedBraceCopiesATabInsideACommentAsASpace | RH5402-003, SHARED-FIX-016 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5403StatementMustNotBeOnSingleLineAnalyzerTests** | | | |
| FixOfAnElseIfWithACommentBetweenElseAndIfPutsTheBracesUnderTheElse | FMT-PIPE-036 | `VerifyCodeFixWithEndOfLine` | passes |
| FixOfAnElseIfWithADocumentationCommentBetweenElseAndIfPutsTheBracesUnderTheElse | FMT-PIPE-036 | `VerifyCodeFixWithEndOfLine` | passes |
| FixOfAnIfBehindAMultiLineCommentThatBeganBehindItsElsePutsTheBracesUnderTheIf | FMT-PIPE-036 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5403StatementMustNotBeOnSingleLineHeaderTests** | | | |
| VerifyACommentBetweenTheHeaderAndTheOpeningBraceStaysBehindTheHeader | RH5403-003 | `VerifyEachCodeFixWithEndOfLine` | passes |
| **RH5403StatementMustNotBeOnSingleLineLabelTests** | | | |
| FixOfAnIfBehindALabelAndACommentPutsTheBracesUnderTheLabel | FMT-PIPE-041 | `VerifyCodeFixWithEndOfLine` | passes |
| FixOfAnIfBehindACommentBetweenTwoLabelsPutsTheBracesUnderTheFirstLabel | FMT-PIPE-041, RH5403-003 | `VerifyCodeFixWithEndOfLine` | passes |
| FixOfAnIfBehindALabelBehindACommentAndAStatementPutsTheBracesUnderTheLabel | RH5403-003 | `VerifyCodeFixWithEndOfLine` | passes |
| FixOfAnIfBehindACommentBelowALabelOnALineOfItsOwnIsOffered | RH5403-003 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5404ElementMustNotBeOnSingleLineAnalyzerTests** | | | |
| VerifyFixOfAnExtensionBlockWithACommentInFrontOfItsOpeningBraceKeepsTheComment | RH5404-003 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyACommentInsideAnEmptyExtensionBlockWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifySpecificationExampleOfCommentBehindTheSemicolonOfAnEnumIsFixed | RH5404-003, RH5404-004, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyFixAllRemovesTheSemicolonBehindOneLineEnums | RH5404-003, FMT-STRUCT-031 | `Verify` | passes |
| VerifyBlockCommentBesideAMemberOnABraceLineIsReportedAndWithholdsTheFix | RH5404-005, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifyDocumentationCommentBehindALastMemberOnTheClosingBraceLineIsReportedAndWithholdsTheFix | RH5404-005, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifyCommentBehindTheSemicolonOfAClassWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifyFixPutsEachEnumMemberOnItsOwnLine | RH5404-003 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyFixRemovesTheBlankLineBelowCommentsMovedOffTheBrace | RH5404-003, FMT-BLANK-007, FMT-DOC-001 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5404ElementMustNotBeOnSingleLineHeaderTests** | | | |
| VerifyACommentInFrontOfTheOpeningBraceOfAnEmptyTypeStaysBehindTheHeader | RH5404-003 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests** | | | |
| FixMovesTheLinesAboveAMemberByTheShiftOfItsFirstTokenBehindACommentOnItsLine | FMT-PIPE-037, RH5404-003 | `VerifyCodeFixWithEndOfLine` | passes |
| FixKeepsTheEndOfLineCommentOfTheMemberInFrontAndMovesTheCommentAboveTheNextMember | FMT-PIPE-037, RH5404-003 | `VerifyCodeFixWithEndOfLine` | passes |
| ATabInsideACommentThatSpansLinesInsideAMemberStays | SHARED-FIX-013, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5404ElementMustNotBeOnSingleLineNestedTypeSemicolonTests** | | | |
| SpecExampleABlockCommentOnTheLineOfTheSemicolonOfANestedTypeWithholdsTheFix | RH5404-004, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| ACommentBehindTheSemicolonOfANestedTypeWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH5405BracesMustNotBeOmittedAnalyzerTests** | | | |
| VerifyFixWritesTrailingCommentOfBodyOnLineOfIfOnce | SHARED-BRACE-002 | `Verify` | passes |
| FixMovesAStatementBehindABodyOnTheLineOfItsIfBelowTheClosingBrace | SHARED-BRACE-002 | `VerifyCodeFixWithEndOfLine` | passes |
| FixKeepsADelimitedCommentBetweenTheHeaderAndTheBodyBehindTheHeader | SHARED-BRACE-002 | `Verify` | passes |
| FixKeepsTrailingWhitespaceOfABodyOnTheLineOfItsIfOnTheBodyLine | SHARED-BRACE-002 | `VerifyCodeFixWithEndOfLine` | passes |
| FixIsOfferedForABodyOnTheLineOfItsIfWithAClosedDelimitedCommentBehindIt | SHARED-BRACE-002, SHARED-BRACE-003 | `Verify` | passes |
| FixKeepsAMultiLineDelimitedCommentBehindTheHeaderAndMovesTheBodyBelowTheOpeningBrace | SHARED-BRACE-002 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzerTests** | | | |
| VerifyAutoPropertyWithTrailingCommentIsDetectedWithoutAFix | RH5408-003, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifyMultipleAutoPropertiesAreDetectedAndFixed | RH5408-003, RH5408-005 | `Verify` | passes |
| VerifyCommentInTheInitializerGapIsDetectedWithoutAFix | RH5408-003, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifyAccessorModifierAutoPropertyIsDetectedAndFixed | RH5408-001, RH5408-003, RH5408-005 | `Verify` | passes |
| VerifyFixPlacesAnAttributeListWithACommentBetweenItsBracketsOnALineOfItsOwn | RH5408-005 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5408SimpleAutoPropertiesShouldBeSingleLinedWrappedHeadTests** | | | |
| VerifySpecificationExampleFixPutsTheDeclarationOnOneLineAroundTheValue | RH5408-002, RH5408-003, RH5408-005 | `VerifyEachFix` | passes |
| **RH5409FinalEnumMemberMustNotHaveTrailingCommaAnalyzerTests** | | | |
| VerifyTrailingCommaIsRemovedSurgically | SHARED-TRAIL-003 | `Verify` | passes |
| VerifyCommaInFrontOfEndIfWithACommentAboveItIsReportedAndFixed | SHARED-TRAIL-004 | `Verify` | passes |
| VerifySpecificationExampleOfCommaRemoval | SHARED-TRAIL-003 | `Verify` | passes |
| CommentOnTheLineOfTheTrailingCommaWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH5410FinalArrayInitializerItemsMustNotHaveTrailingCommasAnalyzerTests** | | | |
| VerifyTrailingCommaWithSameLineCommentIsDetectedWithoutAFix | RH5410-001, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| SpecExampleTheBraceBehindTheCommaStartsInTheColumnOfTheOpeningLine | SHARED-TRAIL-003 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5411FinalCollectionInitializerItemsMustNotHaveTrailingCommasAnalyzerTests** | | | |
| VerifyTrailingCommaWithSameLineCommentIsDetectedWithoutAFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests** | | | |
| VerifySpecificationExampleOfSemicolonDeclarationFix | SHARED-EMPTY-003 | `Verify` | passes |
| VerifyCommentBehindTheClosingBraceWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifyCommentBetweenTheClassAndAFieldBehindItWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifyCommentBetweenTwoEmptyClassesOnOneLineWithholdsBothFixes | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifySpecificationExampleOfSemicolonBehindTheBracesIsFixed | SHARED-EMPTY-001, SHARED-EMPTY-005 | `VerifyEachCodeFixWithEndOfLine` | passes |
| VerifyCommentBehindTheSemicolonOnTheBraceLineWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifySpecificationExampleOfCommentBetweenClosingBraceAndSemicolonIsFixed | SHARED-EMPTY-006 | `VerifyEachCodeFixWithEndOfLine` | passes |
| VerifySpecificationExampleOfCommentsBehindTheBraceAndTheSemicolonWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifySpecificationExampleOfDeclarationBehindTheSemicolonOnItsLineIsSeparated | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifySpecificationExampleOfCodeBehindTheSemicolonStartsInTheDeclarationsColumn | SHARED-EMPTY-006 | `VerifyEachCodeFixWithEndOfLine` | passes |
| VerifyBlockCommentInFrontOfTheSemicolonOnItsLineWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifyCommentInFrontOfTheNextDeclarationStaysInFrontOfIt | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyOneLineEmptyBodyWithCommentBetweenClosingBraceAndSemicolonIsFixed | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyNestedClassWithCommentBetweenClosingBraceAndSemicolonIsFixed | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | passes |
| FixAllOfTwoClassesWithCommentsBetweenClosingBraceAndSemicolonEqualsTheSingleFixesInOneIteration | SHARED-FIX-002, SHARED-EMPTY-006 | `VerifyFixAllInOneIterationWithEndOfLine` | passes |
| VerifySpecificationExampleOfRegionAroundTheDeclarationAndItsSemicolonKeepsTheFix | SHARED-EMPTY-010 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifySpecificationExampleOfCommentsThatAreNotDocumentationCommentsIsFixed | SHARED-EMPTY-008 | `VerifyEachCodeFixWithEndOfLine` | passes |
| VerifySpecificationExampleOfContainingClosingBraceOnALineOfItsOwnKeepsTheFix | SHARED-EMPTY-009 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifySpecificationExampleOfContainingClosingBraceBehindABlockCommentOnItsLineWithholdsTheFix | SHARED-EMPTY-006, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifySpecificationExampleOfABlockCommentBetweenTheSemicolonAndTheContainingClosingBraceWithholdsTheFix | SHARED-EMPTY-012, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifySpecificationExampleOfALineCommentBehindTheSemicolonWithholdsTheFixInEveryDocumentationMode | SHARED-EMPTY-012, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifySpecificationExampleOfALineCommentBehindTheSemicolonAtTheEndOfTheFileWithholdsTheFix | SHARED-EMPTY-012, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifySpecificationExampleOfDeclarationWhoseRemovalPutsNothingAtALineStartOrWhoseLineBeginsWithAnAttributeKeepsTheFix | SHARED-EMPTY-011 | `VerifyEachCodeFixWithEndOfLine` | passes |
| VerifyDeclarationWhoseLineBeginsWithAMemberInFrontOfItKeepsTheFix | SHARED-EMPTY-011 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifySpecificationExampleOfDeclarationsBehindTheClosingBraceOfASiblingKeepTheFix | SHARED-EMPTY-011 | `VerifyEachCodeFixWithEndOfLine` | passes |
| VerifySpecificationExampleOfDeclarationBehindTheContinuationOfASiblingsInitializerTakesTheColumnOfTheSiblingsLine | SHARED-EMPTY-006, SHARED-EMPTY-011 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyWhitespaceBehindTheSemicolonAtTheEndOfTheFileGoesWithItWhereTheLineDoesNotBeginWithAMember | SHARED-EMPTY-006, SHARED-EMPTY-011 | `VerifyCodeFixWithEndOfLine` | passes |
| EveryOrderOfTheSingleFixesOfChainedEmptyClassesGivesTheResultOfFixAll | SHARED-FIX-002, SHARED-FIX-007, SHARED-EMPTY-006 | `ApplyCodeFixesAtInOrderAsync`, `Verify` | passes |
| VerifyFixPlacesAnAttributeListWithACommentBetweenItsBracketsOnALineOfItsOwn | RH5412-001 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5413EmptyStructsShouldUseSemicolonDeclarationsAnalyzerTests** | | | |
| VerifyEmptyStructWithCommentBetweenClosingBraceAndSemicolonIsFixed | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5414EmptyInterfacesShouldUseSemicolonDeclarationsAnalyzerTests** | | | |
| VerifyEmptyInterfaceWithCommentBetweenClosingBraceAndSemicolonIsFixed | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5415EmptyRecordsShouldUseSemicolonDeclarationsAnalyzerTests** | | | |
| VerifyEmptyRecordWithCommentBetweenClosingBraceAndSemicolonIsFixed | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5416EmptyRecordStructsShouldUseSemicolonDeclarationsAnalyzerTests** | | | |
| VerifyEmptyRecordStructWithCommentBetweenClosingBraceAndSemicolonIsFixed | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzerTests** | | | |
| VerifySpecificationExampleOfBraceLayoutFix | RH5417-003 | `Verify` | passes |
| CommentBetweenTheMemberAndAMemberOnItsLineWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| FixLeavesTheMemberBehindOnALineThatBeginsWithTheTailOfAMultiLineComment | RH5417-003 | `VerifyUnderBothLineEndings` | passes |
| FixSeparatesTheMemberBehindWhenTheFixedMemberBeginsItsLineBehindAComment | RH5417-003, SHARED-FIX-007 | `VerifyUnderBothLineEndings` | passes |
| ADocumentationCommentThatDocumentsNothingWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH5417FunctionAndAccessorBodyBracesMustNotShareLineClosingBraceTests** | | | |
| SpecExampleACommentInTheGapBehindTheMemberWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| ADelimitedDocumentationCommentInFrontOfTheClosingBraceWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| SpecExampleAMultiLineCommentInFrontOfTheClosingBraceWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| FixKeepsTheClosingBraceWhereTheChainStartsOnTheTailOfAComment | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5418EmptyUnionsShouldUseSemicolonDeclarationsAnalyzerTests** | | | |
| CommentBehindTheClosingBraceWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| UnionWithCommentInCaseTypeListIsFixedAndKeepsTheComment | SHARED-EMPTY-003 | `Verify` | passes |
| UnionWithCommentBetweenClosingBraceAndSemicolonIsFixed | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedAnalyzerTests** | | | |
| VerifyACommentBehindTheSemicolonWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifySpecificationExampleOfADocumentationCommentThatDoesNotWithholdTheFix | RH5419-003, RH5419-004 | `Verify` | passes |
| VerifySpecificationExampleBlockCommentInsideAWrappedListWithholdsTheFix | RH5419-004, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifySpecificationExampleOfABlockCommentOnTheLineOfTheListWithholdsTheFix | RH5419-004, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifyADocumentationCommentInsideAWrappedListWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifyFixAllLeavesTheIndexersWhoseFixIsWithheld | RH5419-003, RH5419-004, SHARED-FIX-017 | `Verify` | fails |
| VerifyFixAllLeavesTheIndexersWithAParameterThatSpansLines | RH5419-003, RH5419-004 | `Verify` | passes |
| VerifyFixKeepsABlockCommentBehindAnAttributeListThatEndsItsLine | RH5419-003 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5501AssemblyAttributesMustFollowPlacementRulesAnalyzerTests** | | | |
| VerifyCodeFixKeepsACommentBetweenTheListsBrackets | RH5501-003, SHARED-ATTR-029 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5503ModuleAttributesMustFollowPlacementRulesAnalyzerTests** | | | |
| VerifyCodeFixKeepsACommentBetweenTheListsBrackets | RH5503-003, SHARED-ATTR-029 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5505ClassAttributesMustFollowPlacementRulesAnalyzerTests** | | | |
| VerifyCodeFixKeepsACommentBetweenTheListsBrackets | RH5505-003, SHARED-ATTR-029 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5506ClassAttributeListsMustFollowShapeRulesAnalyzerTests** | | | |
| SpecExampleTheFurtherListCopiesATabInsideACommentAsASpace | SHARED-ATTR-017, SHARED-FIX-016 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5507StructAttributesMustFollowPlacementRulesAnalyzerTests** | | | |
| VerifyCodeFixKeepsACommentBetweenTheListsBrackets | RH5507-003, SHARED-ATTR-029 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5509EnumAttributesMustFollowPlacementRulesAnalyzerTests** | | | |
| VerifyCodeFixKeepsACommentBetweenTheListsBrackets | RH5509-003, SHARED-ATTR-029 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzerTests** | | | |
| VerifyCodeFixKeepsACommentBetweenTheListsBrackets | RH5511-003, SHARED-ATTR-029 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifySpecificationExampleOfACommentInTheGapOnEachSideWithholdsTheFix | SHARED-ATTR-026, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifyCodeFixIndentsCorrectlyWhenLineBeginsInsideMultiLineComment | characterization, no tag | `Verify` | passes |
| VerifyAMultiLineCommentBehindAnotherDeclarationWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH5513MethodAttributesMustFollowPlacementRulesAnalyzerTests** | | | |
| VerifyCodeFixKeepsACommentBetweenTheListsBrackets | RH5513-004, SHARED-ATTR-029 | `VerifyCodeFixWithEndOfLine` | passes |
| SpecificationExampleACommentOrDirectiveBetweenTheBracketsDoesNotWithholdTheFix | SHARED-ATTR-029, RH5513-004 | `VerifyFixAllInOneIterationWithEndOfLine` | passes |
| VerifyACommentInsideTheBracketsOnTheLineOfTheMethodWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifyADelimitedDocumentationCommentBetweenTheBracketsWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifyFixAllPlacesTwoListsBehindACommentBetweenTheBracketsOnLinesOfTheirOwn | SHARED-ATTR-029 | `VerifyFixAllInOneIterationWithEndOfLine` | passes |
| VerifyCommentsAroundAParamListAreTreatedAsForAListWithoutASpecifier | SHARED-ATTR-005, SHARED-ATTR-028, SHARED-ATTR-029 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5514MethodAttributeListsMustFollowShapeRulesAnalyzerTests** | | | |
| VerifyCodeFixKeepsDocumentationCommentAroundTheSplitLists | RH5514-004, SHARED-ATTR-017 | `Verify` | passes |
| VerifyCodeFixKeepsDocumentationCommentAroundTheSplitListsWithCarriageReturnLineFeed | RH5514-004, SHARED-ATTR-017 | `Verify` | passes |
| SplitFixStartsEachFurtherListOnANewLine | RH5514-004, SHARED-ATTR-017 | `VerifyEachCodeFixWithEndOfLine` | passes |
| SplitFixKeepsACommentInFrontOfTheReportedListOnItsLine | RH5514-004, SHARED-ATTR-017 | `VerifyCodeFixWithEndOfLine` | passes |
| SplitFixIsOfferedBehindABraceInsideACommentOnTheLineOfTheList | SHARED-ATTR-022, SHARED-ATTR-017 | `VerifyCodeFixWithEndOfLine` | passes |
| ACommentBehindTheReportedListWithholdsTheSplitFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifySplitFixIsOfferedOnALineThatBeginsInsideNoListWithSeveralAttributes | SHARED-ATTR-017, SHARED-ATTR-030, SHARED-FIX-002 | `VerifyFixAllInOneIterationWithEndOfLine`, `VerifyCodeFixWithEndOfLine` | passes |
| **RH5515PropertyAttributesMustFollowPlacementRulesAnalyzerTests** | | | |
| VerifyCodeFixKeepsACommentBetweenTheListsBrackets | RH5515-003, SHARED-ATTR-029 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5517FieldAttributesMustFollowPlacementRulesAnalyzerTests** | | | |
| VerifyCodeFixKeepsACommentBetweenTheListsBrackets | RH5517-003, SHARED-ATTR-029 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5519EventAttributesMustFollowPlacementRulesAnalyzerTests** | | | |
| VerifyCodeFixKeepsACommentBetweenTheListsBrackets | RH5519-003, SHARED-ATTR-029 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5521InterfaceAttributesMustFollowPlacementRulesAnalyzerTests** | | | |
| VerifyCodeFixKeepsACommentBetweenTheListsBrackets | RH5521-003, SHARED-ATTR-029 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5523ParameterAttributesMustFollowPlacementRulesAnalyzerTests** | | | |
| VerifyCodeFixKeepsACommentBetweenTheListsBrackets | RH5523-003, SHARED-ATTR-029 | `VerifyCodeFixWithEndOfLine` | passes |
| SpecificationExampleACommentBetweenTheBracketsDoesNotWithholdTheFix | SHARED-ATTR-029, RH5523-003 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5524ParameterAttributeListsMustFollowShapeRulesAnalyzerTests** | | | |
| VerifyCodeFixIsOfferedWhenCommentsLieOutsideTheGroup | RH5524-003, RH5524-004, SHARED-ATTR-018, SHARED-ATTR-020 | `Verify` | passes |
| VerifyCodeFixIsOfferedWhenCommentsLieOutsideTheGroupWithCarriageReturnLineFeed | RH5524-003, RH5524-004, SHARED-ATTR-018, SHARED-ATTR-020 | `Verify` | passes |
| **RH5525DelegateAttributesMustFollowPlacementRulesAnalyzerTests** | | | |
| VerifyCodeFixKeepsACommentBetweenTheListsBrackets | RH5525-003, SHARED-ATTR-029 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5527ReturnValueAttributesMustFollowPlacementRulesAnalyzerTests** | | | |
| VerifyCodeFixKeepsACommentBetweenTheListsBrackets | RH5527-003, SHARED-ATTR-029 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyDiagnosticForReturnSpecifierOnSingleLinePropertyAccessorWithCommentInsideAccessorList | RH5527-001, SHARED-ATTR-006, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifyCodeFixKeepsACommentBehindTheTargetsColon | SHARED-ATTR-029, RH5527-003 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH5530AccessorAttributesMustFollowPlacementRulesAnalyzerTests** | | | |
| VerifyCodeFixKeepsACommentBetweenTheListsBrackets | RH5530-004, SHARED-ATTR-029 | `VerifyCodeFixWithEndOfLine` | passes |
| VerifyDiagnosticForCommentInsideAccessorAttributeListOfSingleLinePropertyWithoutAFix | RH5530-001, SHARED-ATTR-006, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifyFixAllPlacesListsOfDeclarationsOnOneLineThatAreNoInlineAutoProperties | RH5530-001, RH5530-003, RH5530-004, SHARED-ATTR-006, SHARED-ATTR-028, SHARED-FIX-002, SHARED-FIX-017 | `Verify` | fails |
| **RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzerTests** | | | |
| VerifyFixAllMergesTheListsOfEveryTargetOnInlineAutoProperties | RH5531-002, RH5531-005, SHARED-ATTR-015, SHARED-ATTR-018, SHARED-FIX-002 | `VerifyFixAllInOneIterationWithEndOfLine` | passes |
| **RH5602CodeMustNotContainTrailingWhitespaceAnalyzerTests** | | | |
| VerifyTrailingWhitespaceBehindACommentIsReportedAndTheCommentWithholdsTheFix | RH5602-001, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH6002CommasMustBeSpacedCorrectlyAnalyzerTests** | | | |
| VerifyFixCorrectsOnlyTheSideWithoutAComment | RH6002-006, SHARED-SPACING-002 | `VerifyEachCodeFixWithEndOfLine` | passes |
| VerifyFixOfAnAlignmentCommaCorrectsOnlyTheSideWithoutAComment | RH6002-003, RH6002-006, SHARED-SPACING-002 | `VerifyEachCodeFixWithEndOfLine` | passes |
| VerifyFixKeepsACommentThatEndsOrSpansTheLine | RH6002-006, SHARED-SPACING-002 | `VerifyEachCodeFixWithEndOfLine` | passes |
| **RH6003SemicolonsMustBeSpacedCorrectlyAnalyzerTests** | | | |
| VerifyFixIsOfferedWhenACommentFollowsTheSemicolon | RH6003-004, SHARED-WS-001 | `Verify` | passes |
| **RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzerTests** | | | |
| VerifyFixIsOfferedWhenACommentFollowsTheNextToken | RH6006-003, SHARED-WS-001, SHARED-WS-002 | `Verify` | passes |
| **RH6016MemberAccessSymbolsMustBeSpacedCorrectlyAnalyzerTests** | | | |
| VerifyFixRemovesWhitespaceOnEachReportedSideOnly | RH6016-001, RH6016-003, RH6016-004 | `Verify` | passes |
| VerifyFixRemovesWhitespaceOnEachReportedSideOnlyCarriageReturnLineFeed | RH6016-001, RH6016-003, RH6016-004 | `Verify` | passes |
| VerifyACommentOnTheLineOfTheSymbolWithholdsTheFix | RH6016-005, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifyFixCorrectsOnlyTheSideWithoutAComment | RH6016-005, SHARED-SPACING-002 | `VerifyEachCodeFixWithEndOfLine` | passes |
| VerifyFixKeepsACommentThatSpansTheLineOfTheSymbol | RH6016-005, SHARED-SPACING-002 | `VerifyEachCodeFixWithEndOfLine` | passes |
| VerifyFixAllClosesTheGapBetweenTwoSymbolsNextToComments | RH6016-005, SHARED-SPACING-002 | `Verify`, `ApplyCodeFixAsync` | passes |
| **RH6021ColonsMustBeSpacedCorrectlyAnalyzerTests** | | | |
| VerifyACommentOnTheLineOfTheColonWithholdsTheFix | RH6021-005, SHARED-SPACING-002, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| VerifyFixKeepsACommentOnTheLineNextToTheColon | RH6021-005, SHARED-SPACING-002 | `VerifyEachCodeFixWithEndOfLine` | passes |
| VerifyOnlyLeadingSideIsReportedWhenStrayDocumentationCommentEndsTrailingSide | RH6021-001, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH6024BinaryOperatorsMustBeSpacedCorrectlyAnalyzerTests** | | | |
| FixLeavesAGapWithALineBreakAndACommentAsWritten | SHARED-OPSPACE-004 | `VerifyUnderBothLineEndings` | passes |
| **RH7004UsingDeclarationsShouldNotBeUsedAnalyzerTests** | | | |
| ACommentBehindTheDeclarationWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| ACommentBehindTheUsingKeywordWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| SpecExampleACommentThatEndsInFrontOfTheDeclarationWithholdsTheFix | RH7004-004, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH7101DoNotCombineFieldsAnalyzerTests** | | | |
| FixGivesTheFieldsAndTheMembersOnTheirLineALineOfTheirOwn | RH7101-004 | `Verify` | passes |
| ACommentThatSpansLinesInFrontOfTheDeclarationWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| FixGivesTheFieldsAndTheMembersOnTheirLineALineOfTheirOwnUnderBothLineEndings | RH7101-004 | `AssertSingleFixUnderBothLineEndings` | passes |
| **RH7101DoNotCombineFieldsCommentAndDirectiveTests** | | | |
| CommentsThatSpanLinesInTheGapsWithholdTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| FixStartsTheMemberBehindADocumentationCommentInTheGapBehindOnTheNextLine | RH7101-004 | `Verify` | passes |
| SpecExampleCommentInsideAnInitializerValueDoesNotWithholdTheFix | RH7101-007, RH7101-004 | `Verify` | passes |
| SpecExampleFixKeepsTheCommentsInFrontOfTheDeclarationInsideAValueAndBelowTheSemicolon | RH7101-004 | `Verify` | passes |
| ACommentInFrontOfTheDeclarationOnItsLineWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| FixAllLeavesTheFieldWithACommentOnItsLine | SHARED-FIX-017 | `Verify` | fails |
| **RH7101DoNotCombineFieldsTypeShapeTests** | | | |
| ACommentInAMemberInFrontOfTheMemberInFrontWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH7105DeclarationKeywordsMustFollowOrderAnalyzerTests** | | | |
| FixKeepsTheLeadingTriviaAndWritesSingleSpaces | SHARED-MODORDER-002, RH7105-004 | `Verify` | passes |
| CommentOrAttributeInFrontOfTheFirstModifierOfALocalFunctionOrAccessorStaysInFront | SHARED-MODORDER-002, SHARED-MODORDER-003 | `Verify` | passes |
| **RH7106ProtectedMustComeBeforeInternalAnalyzerTests** | | | |
| CommentInFrontOfTheFirstModifierDoesNotWithholdTheFix | SHARED-MODORDER-002, SHARED-MODORDER-003 | `Verify` | passes |
| CommentOrAttributeInFrontOfTheFirstKeywordOfAnAccessorStaysInFront | SHARED-MODORDER-002, SHARED-MODORDER-003 | `Verify` | passes |
| **RH7107PropertyAccessorsMustFollowOrderAnalyzerTests** | | | |
| ACommentInsideAnAccessorOfAListOnOneLineWithholdsTheSwap | RH7107-004, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| CommentBelowTheClosingBraceOfAListOnOneLineKeepsTheSwap | SHARED-ORDER-009, RH7107-004 | `Verify` | passes |
| **RH7108EventAccessorsMustFollowOrderAnalyzerTests** | | | |
| ACommentInsideAnEventAccessorOfAListOnOneLineWithholdsTheSwap | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| **RH7201SystemUsingDirectivesMustBePlacedBeforeOtherUsingDirectivesAnalyzerTests** | | | |
| ADocumentationCommentTheFixWouldPlaceAboveItsDirectiveWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| CommentsBehindDirectivesTheFixOnlyMovesDoNotWithholdTheFix | SHARED-FIX-017 | `VerifyCodeFixWithEndOfLine` | passes |
| **RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAdjacentCommentTests** | | | |
| ADocumentationCommentBehindTheLastDirectiveOfALineWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| ADocumentationCommentTheFixWouldPlaceAboveItsDirectiveWithholdsTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| FixMovesALeadBehindADelimitedCommentWithItsDirective | FMT-USING-006, FMT-USING-010, RH7207-004 | `Verify` | passes |
| **RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzerTests** | | | |
| CommentsTheFixWouldTakeApartWithholdTheFix | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |

`IndexerParameterListTestsBase.CommentsAroundTheListKeepTheFix` (SHARED-JOIN-004, SHARED-JOIN-005; passes) changed as well; it runs in the indexer classes of RH5105 to RH5109. `CostTestCategoryTests` lists the new cost class.

### Removed

Each had a comment on a line that its fix changes, as the subject of the test. SHARED-FIX-017 withholds that fix, so the asserted output no longer exists, and a let-through form of the input would have repeated a test that is kept, or a withheld form one of the withheld tests.

- **RH2005FieldsMustBePrivateAnalyzerTests**: `VerifyFixKeepsTheCommentBehindAFirstPublicThatEndsItsLineCarriageReturnLineFeed`
- **RH3001NotOperatorShouldNotBeUsedAnalyzerTests**: `EndOfLineCommentBetweenNotOperatorAndOperandIsPreserved`
- **RH3004UseLambdaSyntaxBraceCommentTests**: `CommentBehindTheClosingBraceInAFieldAndAPropertyInitializerStandsBehindTheExpressionBody`, `CommentBehindTheClosingBraceInAnArrowExpressionClauseStandsBehindTheExpressionBody`
- **RH3004UseLambdaSyntaxOperandTests**: `EndOfLineCommentBehindTheClosingBraceOfALeftOperandThatOnlyReturnsAValue`
- **RH3005UseReadableConditionsAnalyzerTests**: `VerifyCommentBeforeTheComparisonIsOfferedACodeFix`
- **RH3107UnnecessaryAttributeConstructorParenthesesShouldBeRemovedAnalyzerTests**: `FixLeavesNoSpaceInFrontOfTheClosingBracketWithCarriageReturnLineFeed`
- **RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests**: `FixRemovesWhitespaceBehindADelimitedCommentBehindTheConvertedMethod`, `VerifyFixIsOfferedForAMethodBesideAMethodWithACommentBehindItsArrow`
- **RH3202ExpressionStyleMethodsShouldNotBeUsedChainedMemberTests**: `FixSeparatesAChainedMethodAcrossACommentThatStaysBehindTheTokenInFront`
- **RH3202ExpressionStyleMethodsShouldNotBeUsedSharedLineTests**: `FixKeepsTheWhitespaceInFrontOfACommentInTheGapAndRemovesTheWhitespaceBehindIt`, `FixKeepsTwoCommentsInTheGapBehindTheClosingBrace`, `FixSeparatesAcrossACommentInTheGapOnALineThatBeginsWithACommentAndAMember`, `VerifySpecificationExampleOfAnOrdinaryAndADocumentationCommentInOneGap`
- **RH3203ExpressionStyleConstructorsShouldNotBeUsedAnalyzerTests**: `VerifyFixSeparatesAConstructorFromAFieldBehindItAcrossAComment`
- **RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzerTests**: `VerifyFixSeparatesAnOperatorFromAFieldBehindItAcrossAComment`
- **RH3209GetOnlyPropertiesShouldUseAnExpressionBodyAnalyzerTests**: `CommentBetweenTheMemberAndAMemberBehindItInATypeWrittenOnOneLineKeepsThemOnTheLine`, `CommentBetweenTheMemberAndAMemberBehindItOnTheSameLineStaysBehindTheConvertedMember`, `CommentBetweenTheMemberAndAMemberInFrontOfItOnTheSameLineStaysBehindTheMemberInFront`, `FixKeepsCarriageReturnLineFeedLineEndingsWithTrailingComment`, `FixPutsAMemberBehindTheClosingBraceOnTheNextLineWhenTheSemicolonCarriesAComment`
- **RH3210GetOnlyIndexersShouldUseAnExpressionBodyAnalyzerTests**: `CommentBetweenAnIndexerOfATypeWrittenOnOneLineAndAMemberInFrontKeepsThemOnTheLine`, `CommentBetweenTheIndexerAndAMemberBehindItOnTheSameLineStaysBehindTheConvertedIndexer`
- **RH5002IfStatementsShouldBePrecededByABlankLineAnalyzerTests**: `MovedStatementBehindTheRestOfABlockCommentTakesColumnBelowOpeningBraceOutsideObjectInitializer`
- **RH5114UsingDirectivesMustBePlacedOnSeparateLinesAnalyzerTests**: `DirectiveBehindCommentContinuationLineIsMovedWithoutIndentation`, `DirectiveBehindCommentedFirstDirectiveIsMovedToTheLineIndentation`
- **RH5404ElementMustNotBeOnSingleLineAnalyzerTests**: `VerifyBlockCommentBehindALastMemberOnTheClosingBraceLineIsReportedAndFixed`, `VerifySpecificationExampleOfCommentInFrontOfTheSemicolonOfANestedClassIsFixed`
- **RH5404ElementMustNotBeOnSingleLineNestedTypeSemicolonTests**: `FixRemovesTheSemicolonInFrontOfAnEndOfLineCommentBehindALaidOutNestedType`
- **RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzerTests**: `VerifyAutoPropertyWithTrailingBlockCommentIsDetectedAndFixed`, `VerifyAutoPropertyWithTrailingCommentIsDetectedAndFixed`
- **RH5409FinalEnumMemberMustNotHaveTrailingCommaAnalyzerTests**: `FixKeepsTheGapsAroundTheRemovedCommaInFrontOfATrailingBlockComment`, `FixKeepsTheGapsAroundTheRemovedCommaInFrontOfATrailingLineComment`, `FixLeavesNoTrailingWhitespaceWhereTheCommaStoodBehindABlockComment`, `VerifyTrailingCommaWithSameLineCommentIsDetectedAndFixed`
- **RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests**: `VerifyBlockCommentOnItsOwnLineInFrontOfTheSemicolonKeepsItsLine`, `VerifyEmptyBlockCommentBetweenTheSemicolonAndAMemberKeepsTheFixInEveryDocumentationMode`, `VerifyFixSeparatesAClassFromAFieldBehindItAcrossAComment`, `VerifyLineCommentBehindTheSemicolonWithTheContainingClosingBraceOnTheNextLineKeepsTheFixInEveryDocumentationMode`, `VerifyMultiLineBlockCommentEndingOnTheSemicolonLineFollowsTheNewSemicolon`, `VerifyWhitespaceBehindABlockCommentOnTheBraceLineGoesWithTheSemicolon`
- **RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzerTests**: `FixSeparatesTheFixedMemberFromTheMemberInFrontAcrossACommentAndKeepsTheCommentBehindIt`, `FixSeparatesTheMemberBehindTheFixedMemberAcrossACommentAndKeepsTheCommentBehindTheBrace`
- **RH5417FunctionAndAccessorBodyBracesMustNotShareLineClosingBraceTests**: `FixKeepsAnEndOfLineCommentBehindTheMovedClosingBrace`
- **RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzerTests**: `FixAllOfTheListsOfTwoConstructorsOnOneLineAcrossACommentEqualsTheSingleFixesInOneIteration`
- **RH5513MethodAttributesMustFollowPlacementRulesAnalyzerTests**: `FixSeparatesTheAttributeListFromAFieldInFrontAcrossACommentThatStaysBehindTheField`
- **RH7004UsingDeclarationsShouldNotBeUsedAnalyzerTests**: `FixKeepsACommentBehindTheDeclarationOnTheHeaderLineUnderBothLineEndings`, `FixKeepsACommentThatDoesNotEndItsLineBehindTheNewBlock`, `FixKeepsACommentThatDoesNotEndItsLineBehindTheNewBlockUnderBothLineEndings`
- **RH7101DoNotCombineFieldsCommentAndDirectiveTests**: `FixLeavesTheFirstFieldBehindACommentThatSpansLinesInTheGapInFront`, `FixLeavesTheMembersBehindACommentThatSpansLinesInTheGapsWhereTheyAre`, `FixStartsTheMemberBehindACommentThatSpansLinesAndADocumentationCommentThatSpansLinesInTheGapBehindOnTheNextLine`, `FixStartsTheMemberBehindAOneLineCommentAndADocumentationCommentThatSpansLinesInTheGapBehindOnTheNextLine`
- **RH7107PropertyAccessorsMustFollowOrderAnalyzerTests**: `CommentInsideTheExpressionBodyOfTheMovedAccessorTravelsWithIt`
- **RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzerTests**: `FixKeepsOneSpaceInFrontOfTheOrdinaryCommentBehindACommentThatMoves`, `FixPlacesBothDelimitedCommentsAroundAnOrdinaryCommentAboveTheirDirective`
- **RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzerTests**: `FixReplacesOldDelimitedHeaderFollowedByCodeOnItsLine`, `FixWithHeaderEndingInLineBreakReplacesOldDelimitedHeaderFollowedByCodeOnItsLine`

## Scenarios (bug fix)

Not a bug fix.

## Not covered, and why

- **Casing Fix All, a withheld rename that would collide with another one.** For `protected int Total; // c` and `protected int total;`, SHARED-CASING-010 skips every member of the colliding group, and SHARED-FIX-017 corrects "the other diagnostics in its scope as usual". The requirements do not say whether `total` is renamed.
- **Cost of a Fix All with many diagnostics.** Not measured. `CommentOnChangedLineCheckCostTests` bounds the registration of one diagnostic in a long document and of a rename with many uses.
- **Fix All of RH7303, RH7310, and RH8205 with a withheld diagnostic.** Their fixes edit lines of directives or of documentation comments, on which RH5104 reports no comment. `ACommentOnTheLinesNextToAnEmptyRegionDoesNotWithholdTheFix` pins the neighboring lines for RH7310.
- **RH5101 with a comment on a line it only moves** (skeptic's candidate 5). RH5101 offers no fix for a list with such a comment on the unchanged code either. RH5201 covers the shape.
- **Code behind an old header on its line, RH8402-006.** Every input of that sentence now holds a comment that shares its line with code, so its fix is always withheld; `FixIsWithheldForAnOldDelimitedHeaderFollowedByCodeOnItsLine` pins that.
- **`H` of RH5404-004 with the comment of the nested type on its own line.** Such an `H` spans lines, so RH5404 does not report it.
- **Older tests that no fix is offered and that hold a comment on a changed line.** They still pass, but SHARED-FIX-017 alone now satisfies them, so they no longer isolate their own condition. They were not changed.
- **Change-doc entries 10 to 17.** The RH5104 spec examples hold the same shapes. Entry 13 is pinned for RH5603 and RH5604.

## Commands

```shell
scripts/test.sh --project analyzer --filter "ClassName~RH5104CommentsMustBeOnTheirOwnLine|ClassName~RH5103CodeMustNotContainMultipleStatementsOnOneLineCommentOnLineTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Withhold|FullyQualifiedName~FixAllLeaves|FullyQualifiedName~WithoutAFix"
scripts/test.sh --project cost --filter "ClassName~CommentOnChangedLineCheckCostTests"
scripts/test.sh --project architecture
```

The architecture tests pass, `EveryRequirementOfAnEnforcedSpecIsCovered` included. The classes in the tables were run in four parts with `--no-build` and one `ClassName~` term per class.

## Follow-up candidates

_None._
