Role: test implementer
Commit: 96dd3eb
Verdict: tests written

No fix, cause, or verdict was suggested to me. `→` stands for one tab. Expected values come from the specs. I also ran the tests against a throwaway copy of the code outside the repository that held a crude version of the change; I used it only to find the affected tests and to check that the fixtures parse and are reported. It is deleted.

## Tests

"Red" tests fail now because the new behavior is missing: the fix is still offered, still withheld, copies the tab, or changes the raw string's value. "Green" tests pin the other side of a condition, or a layout that used to be shown with a tab and is now shown with spaces. Tests marked *new* include renamed ones.

### ReportedTabCheckCostTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RegisteringTheFixGrowsLinearlyWithTheTabsInComments` (new) | FC-046 | `VerifyRegistrationGrowsLinearlyAsync` | green |
| `WithholdingTheFixGrowsLinearlyWithTheTabsInComments` (new) | FC-046 | `VerifyRegistrationGrowsLinearlyAsync` | red |

### RH3004UseLambdaSyntaxBraceCommentTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `WhitespaceInFrontOfACommentBehindTheClosingBraceIsWrittenAsWritten` (changed) | RH3004-003 | `VerifyEachCodeFixWithEndOfLine` | green |

### RH3004UseLambdaSyntaxMovedStringsAndCommentsTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleARawStringLiteralIndentedWithTabsMovesWithTheBlock` (new) | RH3004-006, SHARED-FIX-007, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |

### RH3004UseLambdaSyntaxStatementShiftTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixWithheldForATabInFrontOfAMovingStatementLine` (changed) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | green |
| `FixWithheldForATabInFrontOfAMovingStatementLineWithCarriageReturnLineFeed` (changed) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | green |
| `FixIsWithheldForATabInFrontOfASingleReturnStatementOnTheExpressionBodyPath` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |

### RH3005UseReadableConditionsLinesAboveComparisonTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleTheLinesAboveTheComparisonStayAsWritten` (new) | RH3005-009, SHARED-FIX-013 | `VerifyCodeFixWithEndOfLine` | green |
| `FixKeepsADocumentationCommentInAnotherColumnAboveTheComparison` (new) | RH3005-009, SHARED-FIX-013 | `VerifyCodeFixWithEndOfLine` | green |
| `FixKeepsACommentThatSpansLinesInAnotherColumnAboveTheComparison` (new) | RH3005-009, SHARED-FIX-013 | `VerifyCodeFixWithEndOfLine` | green |
| `FixKeepsACommentInAnotherColumnAboveAComparisonThatIsAnArgument` (new) | RH3005-009, SHARED-FIX-013 | `VerifyCodeFixWithEndOfLine` | green |
| `FixAllCorrectsComparisonsWithACommentInAnotherColumnAboveEach` (new) | RH3005-009, SHARED-FIX-013 | `VerifyFixAllInOneIterationWithEndOfLine` | green |

### RH3005UseReadableConditionsOperandLayoutTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixIsWithheldForATabInFrontOfALaterLineOfAnOperand` (changed) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | green |

### RH3201CommentsMustContainTextAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixOfCommentAtTheStartOfALineIndentedWithTabsIsWithheld` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |

### RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixAllLeavesADocumentWithATabUnchanged` (new) | SHARED-FIX-015 | `Verify` | red |

### RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixKeepsTheIndentationInFrontOfCode` (new) | RH8304-004 | `ApplyCodeFixAsync` | green |

### RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyCodeFixPreservesContentAfterTheExterior` (changed) | RH8401-004 | `ApplyCodeFixAsync` | green |

### RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyNoFixIsOfferedForAMethodIndentedWithTabs` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |

### RH5002IfStatementsShouldBePrecededByABlankLineAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleMovedStatementCopiesTheTabInFrontOfTheOpeningLineAsASpace` (new) | SHARED-STMT-007, SHARED-FIX-016 | `VerifyCodeFixWithEndOfLine` | red |
| `NoFixIsOfferedWhereTheOpeningLineIsIndentedWithATabAndSpaces` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |

### RH5011BreakStatementsShouldBeFollowedByABlankLineAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NoSameLineFixIsOfferedInCodeIndentedWithTabs` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |
| `SameLineFixCopiesATabInsideACommentAsASpace` (new) | RH5011-005, SHARED-STMT-007, SHARED-FIX-016 | `VerifyCodeFixWithEndOfLine` | red |

### RH5022OpeningBraceMustNotBeFollowedByBlankLineCommentBehindBraceTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyWhitespaceOnlyLineBelowCommentBehindBraceIsReportedAndDeleted` (changed) | RH5022-001, RH5022-004 | `VerifyCodeFixWithEndOfLine` | green |

### RH5028CodeMustNotContainBlankLinesAtStartOfFileAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyWhitespaceOnlyFileIsReportedOverWholeFileAndEmptied` (changed) | RH5028-001, RH5028-003 | `Verify` | green |

### RH5101FirstArgumentShouldBeOnSameLineAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixIsWithheldForATabInFrontOfTheFirstLineOfAnArgumentThatSpansLines` (changed) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | green |
| `ARawStringThatWouldStartLeftOfColumnZeroKeepsItsValue` (new) | FMT-PIPE-035, SHARED-FIX-013, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |

### RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixIsWithheldForATabInFrontOfALaterLineOfAnArgument` (changed) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | green |
| `SpecExampleATabInFrontOfALaterLineOfAVerbatimStringArgumentStaysAsWritten` (new) | SHARED-FIX-013, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |
| `SpecExampleARawStringArgumentIndentedWithTabsIsWrittenWithSpaces` (new) | SHARED-FIX-013, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |
| `ARawStringThatWouldStartLeftOfColumnZeroKeepsItsValue` (new) | FMT-PIPE-035, SHARED-FIX-013, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |

### RH5103CodeMustNotContainMultipleStatementsOnOneLineTabTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleATabOnALineTheFixWouldNotChangeWithholdsTheFix` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered`, `VerifyCodeFixWithEndOfLine` | red |
| `SpecExampleATabAPragmaCoversWithholdsTheFix` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |
| `ATabASuppressMessageAttributeCoversWithholdsTheFix` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |
| `ATabWithholdsTheFixWhereTheConfigurationTurnsRH5601Off` (new) | SHARED-FIX-015 | `Verify` | red |
| `NoFixIsOfferedForATabRH5601ReportsWhereverItStands` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |
| `SpecExampleATabInACommentBehindARegionEndWithholdsTheFix` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |
| `ATabBetweenTheTokensOfADefineDirectiveWithholdsTheFix` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |
| `ATabBehindTheLastTokenOfTheDocumentWithholdsTheFix` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |
| `SpecExampleTabsInLiteralsAndCommentsOnlyWithholdNothing` (new) | SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | green |
| `SpecExampleATabInACommentOnNoDirectiveLineWithholdsNothing` (new) | SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | green |
| `FixIsOfferedForATabRH5601DoesNotReport` (new) | SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | green |
| `SpecExampleTheCopyOfTheWhitespaceOfALineInsideAStringHoldsASpaceForTheTab` (new) | SHARED-FIX-016, SHARED-FIX-002 | `VerifyEachCodeFixWithEndOfLine` | red |
| `TheCopyKeepsEveryWhitespaceCharacterAndWritesOneSpaceForEachTab` (new) | SHARED-FIX-016, SHARED-STMT-007 | `VerifyCodeFixWithEndOfLine` | red |
| `FixAllLeavesADocumentWithATabUnchanged` (new) | SHARED-FIX-015 | `Verify` | red |

### RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixIsWithheldForATabInFrontOfALaterLineOfAParameter` (changed) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | green |

### RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixIsWithheldForATabInFrontOfALaterLineOfAParameter` (changed) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | green |

### RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifySpacesAfterCommaAreCollapsedWithCarriageReturnLineFeedPreserved` (new) | RH5107-003 | `ApplyCodeFixAsync` | green |
| `FixIsWithheldForATabInFrontOfAMovingLineOfAParameterThatSpansLines` (changed) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | green |
| `ARawStringThatWouldStartLeftOfColumnZeroKeepsItsValue` (new) | FMT-PIPE-035, SHARED-FIX-013, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |

### RH5108ParameterListMustFollowDeclarationAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixIsWithheldForATabInFrontOfALaterLineOfAParameter` (changed) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | green |
| `ARawStringThatWouldStartLeftOfColumnZeroKeepsItsValue` (new) | FMT-PIPE-035, SHARED-FIX-013, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |

### RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixIsWithheldForATabInFrontOfALaterLineOfAParameter` (changed) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | green |
| `ARawStringThatWouldStartLeftOfColumnZeroKeepsItsValue` (new) | FMT-PIPE-035, SHARED-FIX-013, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |

### RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeAroundTheClausesTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyNoFixIsOfferedForCodeInFrontOfTheClauseWithATabInFrontOfALine` (changed) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | green |
| `VerifyNoFixIsOfferedForABodyWithATabInFrontOfAMember` (changed) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | green |
| `VerifyATabInsideACommentOnTheLineOfTheFirstTokenOfAnExpressionCountsAsOneColumn` (new) | RH5110-003, SHARED-FIX-013, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |
| `VerifyATabInsideALiteralOnTheLineOfTheFirstTokenOfAnExpressionCountsAsOneColumn` (new) | RH5110-003, SHARED-FIX-013, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |
| `VerifySpecificationExampleOfTabsInsideCommentsAndAVerbatimString` (new) | RH5110-003, SHARED-FIX-015 | `VerifyEachCodeFixWithEndOfLine` | red |
| `VerifyATabInsideACommentInFrontOfTheOpeningBraceOfATypeBodyIsKept` (new) | RH5110-003, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |
| `VerifySpecificationExampleOfARawStringIndentedWithTabsIsWrittenWithSpaces` (new) | RH5110-003, SHARED-FIX-013, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |
| `VerifyATabInDisabledTextOfABodyIsKept` (new) | RH5110-003, SHARED-FIX-013, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |
| `VerifyARawStringThatWouldStartLeftOfColumnZeroKeepsItsValue` (new) | FMT-PIPE-035, RH5110-003, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |

### RH5111AssignmentsMustHaveProperLineBreaksLaterLineTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyNoFixIsOfferedForADeclaratorOnALaterLineOfATabIndentedDeclaration` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |

### RH5112WrappedFluentCallsShouldKeepFirstCallOnOriginalLineAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyNoFixIsOfferedForAChainBehindTabs` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |

### RH5114UsingDirectivesMustBePlacedOnSeparateLinesAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `TabSeparatedPairIsDetectedAndNotFixed` (new) | RH5114-001, SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |

### RH5202RawStringLiteralsShouldBeFormattedCorrectlyTabIndentationTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyLiteralIndentedWithATabAndSpacesIsReportedAndItsWhitespaceIsWrittenAsSpaces` (new) | RH5202-007, RH5202-009 | `VerifyCodeFixWithEndOfLine` | green |

### RH5303CollectionInitializerShouldBeFormattedCorrectlyAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyNoFixIsOfferedForACreationBehindTabs` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |
| `ARawStringThatWouldStartLeftOfColumnZeroKeepsItsValue` (new) | FMT-PIPE-035, SHARED-FIX-013, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |

### RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ARawStringThatWouldStartLeftOfColumnZeroKeepsItsValue` (new) | FMT-PIPE-035, SHARED-FIX-013, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |

### RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ARawStringThatWouldStartLeftOfColumnZeroKeepsItsValue` (new) | FMT-PIPE-035, SHARED-FIX-013, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |

### RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleACommentAboveTheConditionStaysAsWritten` (new) | SHARED-FIX-013 | `VerifyCodeFixWithEndOfLine` | green |
| `FixKeepsACommentAboveTheOutermostConditionOfANestedConditional` (new) | SHARED-FIX-013 | `VerifyCodeFixWithEndOfLine` | green |
| `FixAllCorrectsConditionalsWithACommentAboveEachCondition` (new) | SHARED-FIX-013 | `VerifyFixAllInOneIterationWithEndOfLine` | green |
| `ARawStringThatWouldStartLeftOfColumnZeroKeepsItsValue` (new) | FMT-PIPE-035, SHARED-FIX-013, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |

### RH5402BracesForMultiLineStatementsMustNotShareLineAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleTheMovedBraceCopiesATabInsideACommentAsASpace` (new) | RH5402-003, SHARED-FIX-016 | `VerifyCodeFixWithEndOfLine` | red |

### RH5403StatementMustNotBeOnSingleLineAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyNoFixIsOfferedForAStatementIndentedWithTabs` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |

### RH5404ElementMustNotBeOnSingleLineAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ARawStringThatWouldStartLeftOfColumnZeroKeepsItsValue` (new) | FMT-PIPE-035, SHARED-FIX-013, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |
| `AnInterpolatedRawStringThatWouldStartLeftOfColumnZeroKeepsItsValue` (new) | FMT-PIPE-035, SHARED-FIX-013, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |
| `AUtf8RawStringThatWouldStartLeftOfColumnZeroKeepsItsValue` (new) | FMT-PIPE-035, SHARED-FIX-013, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |
| `ARawStringWithAnEmptyLineAndATabInItsTextKeepsItsValueWhereItWouldStartLeftOfColumnZero` (new) | FMT-PIPE-035, SHARED-FIX-013, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |
| `ARawStringThatWouldStartExactlyInColumnZeroKeepsItsCode` (new) | FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine` | green |
| `ARawStringThatWouldStartLeftOfAnIndentedTargetKeepsItsValue` (new) | FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine` | green |

### RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixKeepsTheColumnAndTheSpacesBetweenTheTokensOfAPragmaLineAboveAMember` (new) | FMT-PIPE-037, RH5404-003, SHARED-FIX-013 | `VerifyCodeFixWithEndOfLine` | green |
| `NoFixIsOfferedForATabInFrontOfACommentAboveAMember` (changed) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | green |
| `NoFixIsOfferedForATabInFrontOfADocumentationCommentAboveAMember` (changed) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | green |
| `FixLaysOutADocumentationCommentAboveAMemberWhoseFirstMarkerDoesNotLineUp` (new) | SHARED-FIX-013, FMT-PIPE-037 | `VerifyCodeFixWithEndOfLineAndDocumentationMode` | green |
| `FixIsOfferedForATabInFrontOfALaterLineOfADocumentationCommentAboveAMemberWhoseMarkersDoNotLineUp` (changed) | SHARED-FIX-013, SHARED-FIX-015, FMT-PIPE-037 | `VerifyCodeFixWithEndOfLineAndDocumentationMode` | green |
| `SpecExampleATabInFrontOfALaterLineOfADocumentationCommentAboveAMemberCountsAsOneColumn` (new) | SHARED-FIX-013, SHARED-FIX-015, FMT-PIPE-037 | `VerifyCodeFixWithEndOfLine` | red |
| `FixWritesTheTabInFrontOfALaterLineOfADocumentationCommentThatMovesAsASpace` (new) | SHARED-FIX-013, SHARED-FIX-015, FMT-PIPE-037 | `VerifyCodeFixWithEndOfLine` | red |
| `FixRemovesTheWhitespaceAtTheEndOfPragmaLinesAboveMembersAndKeepsItOnARegionLine` (changed) | FMT-CLEAN-011, FMT-PIPE-028, FMT-PIPE-037, SHARED-FIX-003 | `VerifyCodeFixWithEndOfLine` | green |
| `FixRemovesTheWhitespaceAtTheEndOfDirectiveLinesInsideAMember` (changed) | FMT-CLEAN-011, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine` | green |
| `NoFixIsOfferedForATabInFrontOfALaterDocumentationCommentLineThatIsNotParsed` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | green |
| `ATabInsideACommentThatSpansLinesInsideAMemberStays` (new) | SHARED-FIX-013, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |

### RH5405BracesMustNotBeOmittedAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NoFixIsOfferedForATabInFrontOfTheIf` (changed) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | green |
| `FixIsOfferedForATabInsideAStringLiteralOfTheBody` (changed) | SHARED-BRACE-002, SHARED-FIX-015 | `Verify` | green |

### RH5409FinalEnumMemberMustNotHaveTrailingCommaAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `TheBraceCopiesATabInsideACommentAsASpace` (new) | SHARED-TRAIL-003, SHARED-FIX-016 | `VerifyCodeFixWithEndOfLine` | red |

### RH5410FinalArrayInitializerItemsMustNotHaveTrailingCommasAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleTheBraceCopiesATabInsideACommentAsASpace` (new) | SHARED-TRAIL-003, SHARED-FIX-016 | `VerifyCodeFixWithEndOfLine` | red |
| `SpecExampleTheBraceBehindTheCommaStartsInTheColumnOfTheOpeningLine` (new) | SHARED-TRAIL-003 | `VerifyEachCodeFixWithEndOfLine` | green |

### RH5411FinalCollectionInitializerItemsMustNotHaveTrailingCommasAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `TheBraceCopiesATabInsideACommentAsASpace` (new) | SHARED-TRAIL-003, SHARED-FIX-016 | `VerifyCodeFixWithEndOfLine` | red |

### RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyNoFixIsOfferedForAClassIndentedWithATab` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |

### RH5417FunctionAndAccessorBodyBracesMustNotShareLineClosingBraceTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NoFixIsOfferedForAMethodIndentedWithTabs` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |

### RH5506ClassAttributeListsMustFollowShapeRulesAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleTheFurtherListCopiesATabInsideACommentAsASpace` (new) | SHARED-ATTR-017, SHARED-FIX-016 | `VerifyCodeFixWithEndOfLine` | red |

### RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyNoCodeFixIsOfferedOnATabIndentedLine` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |

### RH5513MethodAttributesMustFollowPlacementRulesAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleATabInACommentInFrontOfTheEnclosingBraceCountsAsOneColumn` (new) | SHARED-ATTR-008, SHARED-ATTR-021, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |
| `SpecExampleASingleTabInACommentInFrontOfTheEnclosingBraceIsOffTheDepth` (new) | SHARED-ATTR-021 | `VerifyNoCodeFixIsOffered` | red |
| `NoFixIsOfferedInCodeIndentedWithTabs` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |
| `FixIndentsTheMemberBehindTheMethodAtTheDepthOnALineIndentedOffTheDepth` (changed) | SHARED-ATTR-026 | `VerifyCodeFixWithEndOfLine` | green |
| `FixIndentsTheListBehindAFieldAtTheDepthOnALineIndentedOffTheDepth` (changed) | SHARED-ATTR-026 | `VerifyCodeFixWithEndOfLine` | green |

### RH5514MethodAttributeListsMustFollowShapeRulesAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NoSplitFixIsOfferedForATabIndentedList` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |

### RH5517FieldAttributesMustFollowPlacementRulesAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixIndentsTheFieldBehindTheDeclarationAtTheDepthOnALineIndentedOffTheDepth` (changed) | SHARED-ATTR-026 | `VerifyCodeFixWithEndOfLine` | green |
| `VerifyFixIndentsTheListBehindAFieldAtTheDepthOnALineIndentedOffTheDepth` (changed) | SHARED-ATTR-026 | `VerifyCodeFixWithEndOfLine` | green |

### RH5601UseTabsCorrectlyAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyTabsBetweenTokensAndBeforeTrailingCommentAreDetectedAndFixed` (changed) | RH5601-001, RH5601-004, SHARED-FIX-015 | `Verify` | green |

### RH5602CodeMustNotContainTrailingWhitespaceAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyTrailingWhitespaceAfterBraceStatementAndCharacterLiteralIsDetectedAndFixed` (changed) | RH5602-001, RH5602-003, RH5602-004 | `Verify` | green |
| `VerifyWhitespaceAtTheEndOfEveryDirectiveLineIsDetectedAndFixed` (changed) | RH5602-001, SHARED-DIAG-003 | `Verify` | green |

### RH5603FileMustNotEndWithANewlineAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifySeveralWhitespaceOnlyLinesInTheTrailingLineBreaksArePartOfTheDiagnosticAndAreDeleted` (changed) | RH5603-001, RH5603-003, RH5603-004 | `Verify` | green |

### RH6003SemicolonsMustBeSpacedCorrectlyAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyTabBeforeSemicolonIsDetectedAndNotFixed` (new) | RH6003-001, SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |

### RH6004PreprocessorKeywordsMustNotBePrecededBySpaceAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyIndentedConditionalDirectivesAndPragmaDirectiveAreDetectedAndFixed` (new) | RH6004-001, RH6004-003, RH6004-004, SHARED-WS-001 | `Verify` | green |

### RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyWhitespaceBeforeClosingParenthesisAndAtTheEndOfTheLineIsDetectedAndFixed` (changed) | RH6006-001, RH6006-002, RH6006-003 | `Verify` | green |

### RH6007OpeningSquareBracketsMustBeSpacedCorrectlyAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyWhitespaceAfterOtherOpeningSquareBracketsIsDetectedAndFixed` (changed) | RH6007-001, RH6007-002, RH6007-003 | `Verify` | green |

### RH6008ClosingSquareBracketsMustBeSpacedCorrectlyAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyWhitespaceBeforeOtherClosingSquareBracketsIsDetectedAndFixed` (changed) | RH6008-001, RH6008-002, RH6008-003 | `Verify` | green |

### RH6011OpeningGenericBracketsMustBeSpacedCorrectlyAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyTabBeforeOpeningGenericBracketIsDetectedAndNotFixed` (new) | RH6011-001, SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |

### RH6012ClosingGenericBracketsMustBeSpacedCorrectlyAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyTabBeforeClosingGenericBracketIsDetectedAndNotFixed` (new) | RH6012-001, SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |

### RH6013OpeningAttributeBracketsMustBeSpacedCorrectlyAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixDeletesWhitespaceAfterOpeningAttributeBracket` (changed) | RH6013-003, SHARED-WS-001 | `Verify` | green |
| `VerifyFixDeletesWhitespaceAfterOpeningAttributeBracketCarriageReturnLineFeed` (changed) | RH6013-003, SHARED-WS-001 | `Verify` | green |

### RH6014ClosingAttributeBracketsMustBeSpacedCorrectlyAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyTabBeforeClosingAttributeBracketIsDetectedAndNotFixed` (new) | RH6014-001, SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |
| `VerifyFixDeletesWhitespaceBeforeClosingAttributeBracket` (changed) | RH6014-003, SHARED-WS-001 | `Verify` | green |

### RH6015NullableTypeSymbolsMustNotBePrecededBySpaceAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyTabBeforeNullableTypeSymbolIsDetectedAndNotFixed` (new) | RH6015-001, SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |
| `VerifyFixDeletesWhitespaceBeforeNullableQuestionMark` (changed) | RH6015-004, SHARED-WS-001 | `Verify` | green |

### RH6017IncrementAndDecrementSymbolsMustBeSpacedCorrectlyAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixDeletesWhitespaceBeforePostfixOperator` (changed) | RH6017-004, SHARED-WS-001 | `Verify` | green |

### RH6018NegativeSignsMustBeSpacedCorrectlyAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixDeletesWhitespaceAfterUnaryMinus` (changed) | RH6018-004, SHARED-WS-001 | `Verify` | green |
| `VerifyFixDeletesWhitespaceAfterUnaryMinusCarriageReturnLineFeed` (changed) | RH6018-004, SHARED-WS-001 | `Verify` | green |

### RH6019PositiveSignsMustBeSpacedCorrectlyAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixDeletesWhitespaceAfterUnaryPlus` (changed) | RH6019-004, SHARED-WS-001 | `Verify` | green |
| `VerifyFixDeletesWhitespaceAfterUnaryPlusCarriageReturnLineFeed` (changed) | RH6019-004, SHARED-WS-001 | `Verify` | green |

### RH6020DereferenceAndAccessOfSymbolsMustBeSpacedCorrectlyAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixDeletesWhitespaceAfterAddressOfOrIndirection` (changed) | RH6020-004, SHARED-WS-001 | `Verify` | green |

### RH6021ColonsMustBeSpacedCorrectlyAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixPutsOneSpaceOnEachReportedSide` (changed) | RH6021-001, RH6021-004, RH6021-005, SHARED-GAP-001 | `Verify` | green |
| `VerifyFixPutsOneSpaceOnEachReportedSideCarriageReturnLineFeed` (changed) | RH6021-001, RH6021-004, RH6021-005, SHARED-GAP-001 | `Verify` | green |

### RH6022NoSpaceAfterNewForImplicitlyTypedArraysAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixDeletesWhitespaceAfterNewOfImplicitlyTypedArray` (changed) | RH6022-003, SHARED-WS-001 | `Verify` | green |
| `VerifyFixDeletesWhitespaceAfterNewOfImplicitlyTypedArrayCarriageReturnLineFeed` (changed) | RH6022-003, SHARED-WS-001 | `Verify` | green |

### RH6024BinaryOperatorsMustBeSpacedCorrectlyAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixLeavesOneSpaceInEachGap` (changed) | SHARED-OPSPACE-004 | `Verify` | green |
| `FixAllLeavesADocumentWithATabUnchanged` (new) | SHARED-FIX-015 | `Verify` | red |

### RH7004UsingDeclarationsShouldNotBeUsedAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NoCodeFixForATabInFrontOfAMovedLine` (changed) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | green |
| `TabInsideAStringOnAMovedLineKeepsTheFix` (changed) | SHARED-FIX-015 | `Verify` | green |
| `SpecExampleTheNewBracesCopyATabInsideACommentAsASpace` (new) | RH7004-004, SHARED-FIX-016 | `VerifyCodeFixWithEndOfLine` | red |

### RH7004UsingDeclarationsShouldNotBeUsedMovedStringsAndCommentsTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleTabsInFrontOfTheLinesOfAStringKeepTheFix` (new) | RH7004-007, SHARED-FIX-007, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | red |
| `TabInFrontOfTheLinesOfARawStringThatKeepsItsLinesKeepsTheFix` (changed) | SHARED-FIX-007, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | green |
| `TabInFrontOfTheLaterLineOfAVerbatimStringKeepsTheFix` (changed) | SHARED-FIX-007, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | green |
| `TabInFrontOfTheLaterLineOfACommentKeepsTheFix` (changed) | SHARED-FIX-007, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | green |
| `WhitespaceOnlyContentLineOfAMovingRawStringWithATabMovesWithIt` (changed) | RH7004-008, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | green |

### RH7101DoNotCombineFieldsAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NoFixIsOfferedForATabInFrontOfTheDeclaration` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |

### RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksBlankLineTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyCodeFixRemovesBlankLineThatHoldsSpaces` (new) | RH7501-004 | `VerifyCodeFixWithEndOfLine` | green |
| `VerifyCodeFixKeepsTheWhitespaceOfABlankLineThatStaysInTheBlock` (changed) | RH7501-004 | `VerifyCodeFixWithEndOfLine` | green |

### RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixRemovesWhiteSpaceBetweenCodeAndMovedComment` (changed) | RH8303-006 | `Verify` | green |
| `SpecExampleTheMovedCommentCopiesATabInsideACommentAsASpace` (new) | RH8303-006, SHARED-FIX-016 | `VerifyCodeFixWithEndOfLine` | red |

### RH4103MethodNameCasingAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixAllLeavesTheDiagnosticsOfADocumentWithATabAndRenamesUsesThere` (new) | SHARED-FIX-015 | `Verify` | red |

### RH4109PublicFieldCasingAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleATabInAnotherDocumentTheRenameChangesWithholdsNothing` (new) | SHARED-FIX-015 | `Verify` | green |
| `SpecExampleATabInTheDocumentOfTheFieldWithholdsTheRename` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |

### RH4115LocalVariableCasingAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleATabWithholdsTheRename` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |

### RH7105DeclarationKeywordsMustFollowOrderAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixOfTypeWithRegionPairKeepsTheSpacesBehindRegionKeywords` (new) | SHARED-FIX-006 | `Verify` | green |

### RH7109ReadonlyElementsMustAppearBeforeNonReadonlyElementsAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NoCodeFixWhenALeftShiftRemovesMoreColumnsThanATabAtTheStartOfAMovingLine` (changed) | SHARED-ORDER-010, SHARED-FIX-007 | `VerifyNoCodeFixIsOffered` | green |
| `RightShiftWritesSpacesInFrontOfATabAtTheStartOfAMovingLine` (changed) | SHARED-FIX-007, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | green |

### RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceAnalyzerTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CodeFixKeepsAnIndentationOfTwoSpacesBelowAHeader` (new) | RH7203-004, FMT-USING-011 | `VerifyCodeFixWithEndOfLine` | green |
| `NoCodeFixIsOfferedForALineOfATabBelowAHeader` (new) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | red |
| `FixAllLeavesADocumentWithATabUnchanged` (new) | SHARED-FIX-015 | `Verify` | red |

### ReihitsuFormatterLayoutOnlyModeTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RawStringThatWouldStartLeftOfColumnZeroIsLaidOutAndKeepsItsValue` (new) | FMT-PIPE-035 | `AssertFormatsArgumentListOfOuterAroundItsArguments` | red |

`NoFixIsOfferedForATabRH5601ReportsWhereverItStands` and `FixIsOfferedForATabRH5601DoesNotReport` hold one row per position of the tab (19 reported, 15 not reported).

### For the implementer

- **The casing rules have their own Fix All.** `CasingCodeFixProviderBase<T>` collects and renames the diagnostics itself and does not pass through `MayOfferFixesAsync`. A check placed only there leaves `RH4103MethodNameCasingAnalyzerTests.FixAllLeavesTheDiagnosticsOfADocumentWithATabAndRenamesUsesThere` red.
- **The cost test rejects a lookup per tab.** With one token lookup per tab, `ReportedTabCheckCostTests` measured a ratio of 62 against the bound of 16.
- **RH5110, a raw string that would start left of column 0:** the expression body becomes a block body, as RH5110-003 (*Code that cannot keep its lines*) states.

### Why one gate test per path is enough

`rg -n 'override.*RegisterCodeFixesAsync' src` finds one line, the sealed override in `ReihitsuCodeFixProviderBase`, and `rg -n ': CodeFixProvider\b' src` finds one class, that base. So every provider registers through one call site, and a tab withholds a single fix for all rules or for none. Fix All has five paths; each has one test with a clean document and one that holds a tab: document order (RH5103), batch (RH6024), without registration (RH7203), casing (RH4103), and solution-wide (RH2001).

### Removed tests

The change removes 118 test names. 48 are rewritten under a new name. The other 50 + 20 are deleted, for one of two reasons:

- **Reason 1 (50).** The test expected a fix in a document that holds a tab RH5601 reports. SHARED-FIX-015 now withholds it, so the asserted output is no longer specified. I checked each: the test failed in the copy because the fix no longer ran on the text with the tab.
- **Reason 2 (20).** The test expected no fix for a reported tab in one position. That result is still specified. The named test of the same provider pins it, the position rows of `NoFixIsOfferedForATabRH5601ReportsWhereverItStands` pin the positions, and the proof above shows that both reach one call site.

No deleted test had its tab only in a string, a comment, or disabled text; the eight withheld tests of that kind are rewritten to the offered result.

#### RH3004UseLambdaSyntaxBraceCommentTests

- Reason 1: `TabInFrontOfALineOfABlockThatOnlyReturnsAValueWithACommentBehindTheClosingBraceIsFixed`. Covered by `RH3004UseLambdaSyntaxStatementShiftTests.FixIsWithheldForATabInFrontOfASingleReturnStatementOnTheExpressionBodyPath`.

#### RH3004UseLambdaSyntaxMovedStringsAndCommentsTests

- `FixWithheldForATabInFrontOfTheLinesOfARawStringLiteralThatMoves` — rewritten as `SpecExampleARawStringLiteralIndentedWithTabsMovesWithTheBlock`.

#### RH3004UseLambdaSyntaxStatementShiftTests

- `FixIsOfferedForATabInFrontOfASingleReturnStatementOnTheExpressionBodyPath` — rewritten as `FixIsWithheldForATabInFrontOfASingleReturnStatementOnTheExpressionBodyPath`.
- Reason 1: `FixWritesABlankLineHoldingATabAmongTheMovedStatementsEmpty`, `FixIsOfferedForATabBetweenTwoTokensOfAMovingStatementLine`, `FixIsOfferedForATabInFrontOfTheFirstLineOfTheAnonymousMethod`, `FixAllLeavesAnAnonymousMethodWithATabInFrontOfAMovingLineReported`. Covered by `FixWithheldForATabInFrontOfAMovingStatementLine`.
- Reason 2: `FixWithheldForATabInFrontOfALaterMovingStatementLine`, `FixWithheldForATabInFrontOfAMovingCommentLine`, `FixWithheldForATabInFrontOfAMovingStatementLineWhoseShiftIsZero`. Covered by `FixWithheldForATabInFrontOfAMovingStatementLine`.

#### RH3005UseReadableConditionsLinesAboveComparisonTests

- `SpecExampleTheLinesAboveTheComparisonStayAsWrittenAndATabInFrontOfOneWithholdsNothing` — rewritten as `SpecExampleTheLinesAboveTheComparisonStayAsWritten`.
- `FixIsOfferedForATabInFrontOfADocumentationCommentAboveTheComparisonAndKeepsTheTab` — rewritten as `FixKeepsADocumentationCommentInAnotherColumnAboveTheComparison`.
- `FixIsOfferedForATabInFrontOfACommentThatSpansLinesAboveTheComparisonAndKeepsIt` — rewritten as `FixKeepsACommentThatSpansLinesInAnotherColumnAboveTheComparison`.
- `FixIsOfferedForATabInFrontOfACommentAboveAComparisonThatIsAnArgument` — rewritten as `FixKeepsACommentInAnotherColumnAboveAComparisonThatIsAnArgument`.
- `FixAllCorrectsComparisonsWithATabInFrontOfACommentAboveEach` — rewritten as `FixAllCorrectsComparisonsWithACommentInAnotherColumnAboveEach`.

#### RH3005UseReadableConditionsOperandLayoutTests

- Reason 1: `FixLaysOutTheRightOperandFromItsFirstTokenBehindATabInFrontOfTheStatement`, `FixKeepsATabBetweenTwoTokensOfAnOperandThatSpansLines`. Covered by `FixIsWithheldForATabInFrontOfALaterLineOfAnOperand`.

#### RH3201CommentsMustContainTextAnalyzerTests

- `FixOfCommentAtTheStartOfALineIndentedWithTabsKeepsTheTabs` — rewritten as `FixOfCommentAtTheStartOfALineIndentedWithTabsIsWithheld`.
- Reason 1: `FixOfCommentDirectlyInFrontOfAnIdentifierKeepsTheTabInFrontOfIt`, `FixOfCommentFollowedByATabAtTheStartOfALineKeepsTheIndentation`, `FixOfCommentAtTheStartOfALineIndentedWithSpacesAndATabKeepsTheIndentation`. Covered by `FixOfCommentAtTheStartOfALineIndentedWithTabsIsWithheld`.

#### RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzerTests

- `VerifyFixKeepsTabIndentationInFrontOfCode` — rewritten as `VerifyFixKeepsTheIndentationInFrontOfCode`.

#### RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests

- `VerifyFixKeepsTheTabsInFrontOfTheSignatureOfAMethodIndentedWithTabs` — rewritten as `VerifyNoFixIsOfferedForAMethodIndentedWithTabs`.
- Reason 1: `VerifyFixMovesRawStringOfMethodIndentedWithTabsUnderTheOpeningQuotes`. Covered by `VerifyNoFixIsOfferedForAMethodIndentedWithTabs`.

#### RH3202ExpressionStyleMethodsShouldNotBeUsedChainedMemberTests

- Reason 1: `FixSeparatesAMethodWithTheTabThatIndentsTheLineWhereTheChainStarts`. Covered by `RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.VerifyNoFixIsOfferedForAMethodIndentedWithTabs`.

#### RH3202ExpressionStyleMethodsShouldNotBeUsedSharedLineTests

- Reason 1: `FixSeparatesAcrossACommentInTheGapOnATabIndentedLineWithTheTab`. Covered by `RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.VerifyNoFixIsOfferedForAMethodIndentedWithTabs`.

#### RH5002IfStatementsShouldBePrecededByABlankLineAnalyzerTests

- `SpecExampleMovedStatementKeepsTabOfOpeningLineAndAddsFourSpaces` — rewritten as `SpecExampleMovedStatementCopiesTheTabInFrontOfTheOpeningLineAsASpace`.
- `MovedStatementKeepsTabAndSpacesOfOpeningLineAndAddsFourSpaces` — rewritten as `NoFixIsOfferedWhereTheOpeningLineIsIndentedWithATabAndSpaces`.

#### RH5011BreakStatementsShouldBeFollowedByABlankLineAnalyzerTests

- `SameLineFixKeepsTabsOfOpeningBraceLineAndAddsFourSpacesAndConverges` — rewritten as `NoSameLineFixIsOfferedInCodeIndentedWithTabs`.

#### RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzerTests

- Reason 1: `VerifyMovedStatementKeepsTabsOfLabelLineAndAddsFourSpaces`. Covered by `RH5002IfStatementsShouldBePrecededByABlankLineAnalyzerTests.NoFixIsOfferedWhereTheOpeningLineIsIndentedWithATabAndSpaces` (same provider base class).

#### RH5101FirstArgumentShouldBeOnSameLineAnalyzerTests

- Reason 1: `FixKeepsATabBetweenTwoTokensOfAnArgumentThatSpansLines`. Covered by `FixIsWithheldForATabInFrontOfTheFirstLineOfAnArgumentThatSpansLines`.

#### RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests

- `FixIsWithheldForATabInFrontOfALaterLineOfAVerbatimStringArgument` — rewritten as `SpecExampleATabInFrontOfALaterLineOfAVerbatimStringArgumentStaysAsWritten`.
- Reason 1: `FixKeepsATabBetweenTwoTokensOfAnArgumentOnOneLine`. Covered by `FixIsWithheldForATabInFrontOfALaterLineOfAnArgument`.

#### RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzerTests

- Reason 1: `TabIndentedBlockChainFixAllKeepsTabOfOpeningBraceLineAndAddsFourSpaces`. Covered by `RH5103CodeMustNotContainMultipleStatementsOnOneLineTabTests.SpecExampleATabOnALineTheFixWouldNotChangeWithholdsTheFix`.

#### RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzerTests

- Reason 1: `FixAlignsAParameterOnOneLineWithATabInFrontOfIt`. Covered by `FixIsWithheldForATabInFrontOfALaterLineOfAParameter`.

#### RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzerTests

- Reason 1: `FixAlignsAParameterOnOneLineWithATabInFrontOfIt`. Covered by `FixIsWithheldForATabInFrontOfALaterLineOfAParameter`.

#### RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzerTests

- `VerifyTabAfterCommaIsCollapsedWithCarriageReturnLineFeedPreserved` — rewritten as `VerifySpacesAfterCommaAreCollapsedWithCarriageReturnLineFeedPreserved`.
- Reason 1: `FixAlignsAParameterOnOneLineWithATabInFrontOfIt`, `FixCountsATabInFrontOfTheLineOfTheOpeningParenthesisAsOneColumn`. Covered by `FixIsWithheldForATabInFrontOfAMovingLineOfAParameterThatSpansLines`.

#### RH5108ParameterListMustFollowDeclarationAnalyzerTests

- Reason 1: `FixAlignsAParameterOnOneLineWithATabInFrontOfIt`. Covered by `FixIsWithheldForATabInFrontOfALaterLineOfAParameter`.

#### RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzerTests

- Reason 1: `FixAlignsAParameterOnOneLineWithATabInFrontOfIt`, `FixKeepsATabBetweenTwoTokensOfAParameter`. Covered by `FixIsWithheldForATabInFrontOfALaterLineOfAParameter`.

#### RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeAroundTheClausesTests

- `VerifyNoFixIsOfferedForATabInsideACommentOnTheLineOfTheFirstTokenOfAnExpressionThatSpansLines` — rewritten as `VerifyATabInsideACommentOnTheLineOfTheFirstTokenOfAnExpressionCountsAsOneColumn`.
- `VerifyNoFixIsOfferedForATabInsideALiteralOnTheLineOfTheFirstTokenOfAnExpressionThatSpansLines` — rewritten as `VerifyATabInsideALiteralOnTheLineOfTheFirstTokenOfAnExpressionCountsAsOneColumn`.
- `VerifyNoFixIsOfferedForATabInsideACommentInFrontOfTheOpeningBraceOfAMethodBody` — rewritten as `VerifySpecificationExampleOfTabsInsideCommentsAndAVerbatimString`.
- `VerifyNoFixIsOfferedForATabInsideACommentInFrontOfTheOpeningBraceOfATypeBody` — rewritten as `VerifyATabInsideACommentInFrontOfTheOpeningBraceOfATypeBodyIsKept`.
- Reason 1: `VerifySpecificationExampleOfATabInFrontOfAPragmaLineIsKept`, `VerifyATabBetweenTwoTokensWithholdsNothingAndIsKept`, `VerifyATabInFrontOfACommentLineAboveTheDeclarationWithholdsNothingAndIsKept`, `VerifySpecificationExampleOfATabAroundTheArrowOfAnExpressionOnOneLineIsLaidOut`, `VerifyATabBehindTheFirstTokenOfAnExpressionThatSpansLinesWithholdsNothingAndIsKept`, `VerifyATabBetweenTwoTokensOfALaterLineOfAnExpressionWithholdsNothingAndIsKept`, `VerifyATabInFrontOfAClauseAboveAnExpressionThatSpansLinesWithholdsNothing`. Covered by `VerifyNoFixIsOfferedForCodeInFrontOfTheClauseWithATabInFrontOfALine` and `VerifyNoFixIsOfferedForABodyWithATabInFrontOfAMember`.
- Reason 2: `VerifyNoFixIsOfferedForAMethodBodyWithATabInFrontOfAStatement`, `VerifySpecificationExampleOfATabOnTheFirstLineOfAnExpressionThatSpansLinesWithholdsTheFix`, `VerifyNoFixIsOfferedForATabInFrontOfTheClauseOnTheLineOfTheFirstTokenOfAnExpressionThatSpansLines`, `VerifyNoFixIsOfferedForATabInFrontOfAnExpressionThatSpansLinesBehindALoneArrow`, `VerifyNoFixIsOfferedForATabInFrontOfTheFirstTokenOfAHeaderThatSpansLines`, `VerifySpecificationExampleOfATabOnTheFirstLineOfAHeaderOrABodyThatSpansLinesWithholdsTheFix`, `VerifyNoFixIsOfferedForATabInFrontOfAHeaderThatSpansLinesBehindAMemberOnItsLine`. Covered by `VerifyNoFixIsOfferedForCodeInFrontOfTheClauseWithATabInFrontOfALine` and `VerifyNoFixIsOfferedForABodyWithATabInFrontOfAMember`.

#### RH5111AssignmentsMustHaveProperLineBreaksLaterLineTests

- `VerifyDeclaratorOnALaterLineOfATabIndentedDeclarationKeepsTheWhitespaceInFrontOfIt` — rewritten as `VerifyNoFixIsOfferedForADeclaratorOnALaterLineOfATabIndentedDeclaration`.
- Reason 1: `VerifyDeclaratorOnALaterLineOfATabIndentedDeclarationKeepsTheWrappedArgumentUnderTheFirstArgument`. Covered by `VerifyNoFixIsOfferedForADeclaratorOnALaterLineOfATabIndentedDeclaration`.

#### RH5112WrappedFluentCallsShouldKeepFirstCallOnOriginalLineAnalyzerTests

- `VerifyFixOfChainBehindTabsCountsEachTabAsOneColumn` — rewritten as `VerifyNoFixIsOfferedForAChainBehindTabs`.

#### RH5114UsingDirectivesMustBePlacedOnSeparateLinesAnalyzerTests

- `TabSeparatedPairIsDetectedAndFixed` — rewritten as `TabSeparatedPairIsDetectedAndNotFixed`.

#### RH5202RawStringLiteralsShouldBeFormattedCorrectlyTabIndentationTests

- `VerifyLiteralIndentedWithTabsAndAlignedWithSpacesIsReportedAndItsTabsAreWrittenAsSpaces` — rewritten as `VerifyLiteralIndentedWithATabAndSpacesIsReportedAndItsWhitespaceIsWrittenAsSpaces`.

#### RH5303CollectionInitializerShouldBeFormattedCorrectlyAnalyzerTests

- `VerifyCreationBehindTabsIsFixedFromNewInItsCharacterColumn` — rewritten as `VerifyNoFixIsOfferedForACreationBehindTabs`.
- Reason 1: `FixIsOfferedForATabInFrontOfACommentAboveAnElement`. Covered by `VerifyNoFixIsOfferedForACreationBehindTabs`.

#### RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzerTests

- `SpecExampleATabInFrontOfACommentAboveTheConditionWithholdsNothing` — rewritten as `SpecExampleACommentAboveTheConditionStaysAsWritten`.
- `FixIsOfferedForATabInFrontOfACommentAboveTheOutermostConditionOfANestedConditional` — rewritten as `FixKeepsACommentAboveTheOutermostConditionOfANestedConditional`.
- `FixAllCorrectsConditionalsWithATabInFrontOfACommentAboveEachCondition` — rewritten as `FixAllCorrectsConditionalsWithACommentAboveEachCondition`.

#### RH5403StatementMustNotBeOnSingleLineAnalyzerTests

- `VerifyFixOfAStatementIndentedWithTabsKeepsTheTabsAndCountsEachAsOneColumn` — rewritten as `VerifyNoFixIsOfferedForAStatementIndentedWithTabs`.
- Reason 1: `FixIsOfferedForATabInFrontOfADirectiveLineInsideAStatementThatMovesAndKeepsTheTab`, `FixOfAnElseIfIndentedWithTabsCountsEachTabInFrontOfTheElseAsOneColumn`. Covered by `VerifyNoFixIsOfferedForAStatementIndentedWithTabs`.

#### RH5403StatementMustNotBeOnSingleLineHeaderTests

- Reason 2: `VerifyNoFixIsOfferedForAHeaderThatSpansLinesWithATabInFrontOfALine`. Covered by `RH5403StatementMustNotBeOnSingleLineAnalyzerTests.VerifyNoFixIsOfferedForAStatementIndentedWithTabs`.

#### RH5403StatementMustNotBeOnSingleLineLabelTests

- Reason 1: `FixOfAnIfBehindALabelIndentedWithTabsCountsEachTabInFrontOfTheLabelAsOneColumn`. Covered by `RH5403StatementMustNotBeOnSingleLineAnalyzerTests.VerifyNoFixIsOfferedForAStatementIndentedWithTabs`.

#### RH5404ElementMustNotBeOnSingleLineHeaderTests

- Reason 2: `VerifyNoFixIsOfferedForAHeaderThatSpansLinesWithATabInFrontOfALine`. Covered by `RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests.NoFixIsOfferedForATabInFrontOfACommentAboveAMember`.

#### RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests

- `FixKeepsTheColumnAndTheTabBetweenTheTokensOfAPragmaLineAboveAMember` — rewritten as `FixKeepsTheColumnAndTheSpacesBetweenTheTokensOfAPragmaLineAboveAMember`.
- `FixIsOfferedForATabInFrontOfTheFirstLineOfADocumentationCommentAboveAMemberWhoseMarkersDoNotLineUp` — rewritten as `FixLaysOutADocumentationCommentAboveAMemberWhoseFirstMarkerDoesNotLineUp`.
- `NoFixIsOfferedForATabInFrontOfALaterLineOfADocumentationCommentAboveAMemberWhoseMarkersLineUp` — rewritten as `FixWritesTheTabInFrontOfALaterLineOfADocumentationCommentThatMovesAsASpace`.
- Reason 1: `FixIsOfferedForATabInFrontOfAPragmaLineAboveAMemberAndKeepsTheTab`, `FixIsOfferedForATabOnABlankLineAboveAMember`, `FixIsOfferedForATabInFrontOfAMemberBehindADocumentationCommentWrittenBehindCode`, `FixIsOfferedForATabInFrontOfACommentAboveTheReportedDeclaration`. Covered by `NoFixIsOfferedForATabInFrontOfACommentAboveAMember` and `NoFixIsOfferedForATabInFrontOfADocumentationCommentAboveAMember`.
- Reason 2: `NoFixIsOfferedForATabInFrontOfTheFirstLineOfADocumentationCommentAboveAMemberWhoseMarkersLineUp`, `NoFixIsOfferedForATabInFrontOfTheFirstLineOfACommentThatSpansLinesAboveAMember`, `NoFixIsOfferedForATabInFrontOfARegionDirectiveAboveAMember`, `NoFixIsOfferedForATabInFrontOfACommentAboveAMemberThatSpansLines`. Covered by `NoFixIsOfferedForATabInFrontOfACommentAboveAMember` and `NoFixIsOfferedForATabInFrontOfADocumentationCommentAboveAMember`.

#### RH5405BracesMustNotBeOmittedAnalyzerTests

- Reason 1: `FixIsOfferedForATabInFrontOfABodyBelowItsIf`. Covered by `NoFixIsOfferedForATabInFrontOfTheIf`.

#### RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests

- `VerifyTabInFrontOfACommentOfTheGapStays` — rewritten as `VerifyNoFixIsOfferedForAClassIndentedWithATab`.

#### RH5417FunctionAndAccessorBodyBracesMustNotShareLineClosingBraceTests

- `FixRepeatsATabInFrontOfTheOwnersLineForTheMovedBrace` — rewritten as `NoFixIsOfferedForAMethodIndentedWithTabs`.

#### RH5417FunctionAndAccessorBodyBracesMustNotShareLineSignatureTests

- Reason 1: `VerifyATabInFrontOfAOneLinePropertyInitializerOnItsOwnLineWithholdsNothing`. Covered by `RH5417FunctionAndAccessorBodyBracesMustNotShareLineClosingBraceTests.NoFixIsOfferedForAMethodIndentedWithTabs`.
- Reason 2: `VerifyNoFixIsOfferedForAMultiLinePropertyInitializerWithATabInFrontOfALine`, `VerifyNoFixIsOfferedForATabInFrontOfACommentLineAbovePropertyInitializer`, `VerifyNoFixIsOfferedForASignatureThatSpansLinesWithATabInFrontOfALine`. Covered by `RH5417FunctionAndAccessorBodyBracesMustNotShareLineClosingBraceTests.NoFixIsOfferedForAMethodIndentedWithTabs`.

#### RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzerTests

- `VerifyCodeFixUsesSpacesRegardlessOfSurroundingTabIndentation` — rewritten as `VerifyNoCodeFixIsOfferedOnATabIndentedLine`.
- Reason 1: `VerifySpecificationExampleOfMembersOnATabIndentedLine`, `VerifyCodeFixIndentsTheMemberBehindTheDeclarationWithSpacesOnATabIndentedLine`. Covered by `VerifyNoCodeFixIsOfferedOnATabIndentedLine`.

#### RH5513MethodAttributesMustFollowPlacementRulesAnalyzerTests

- `FixInTabIndentedCodeIndentsTheDeclarationWithSpacesToTheAttributeListsColumn` — rewritten as `NoFixIsOfferedInCodeIndentedWithTabs`.

#### RH5514MethodAttributeListsMustFollowShapeRulesAnalyzerTests

- `SplitFixCopiesTheTabInFrontOfTheReportedList` — rewritten as `NoSplitFixIsOfferedForATabIndentedList`.
- Reason 1: `SplitFixCopiesATabAndFourSpacesInFrontOfTheReportedList`. Covered by `NoSplitFixIsOfferedForATabIndentedList`.

#### RH6003SemicolonsMustBeSpacedCorrectlyAnalyzerTests

- `VerifyTabBeforeSemicolonIsDetectedAndFixed` — rewritten as `VerifyTabBeforeSemicolonIsDetectedAndNotFixed`.

#### RH6004PreprocessorKeywordsMustNotBePrecededBySpaceAnalyzerTests

- `VerifyIndentedConditionalDirectivesAndTabIndentationAreDetectedAndFixed` — rewritten as `VerifyIndentedConditionalDirectivesAndPragmaDirectiveAreDetectedAndFixed`.

#### RH6011OpeningGenericBracketsMustBeSpacedCorrectlyAnalyzerTests

- `VerifyTabBeforeOpeningGenericBracketIsDetectedAndFixed` — rewritten as `VerifyTabBeforeOpeningGenericBracketIsDetectedAndNotFixed`.

#### RH6012ClosingGenericBracketsMustBeSpacedCorrectlyAnalyzerTests

- `VerifyTabBeforeClosingGenericBracketIsDetectedAndFixed` — rewritten as `VerifyTabBeforeClosingGenericBracketIsDetectedAndNotFixed`.

#### RH6014ClosingAttributeBracketsMustBeSpacedCorrectlyAnalyzerTests

- `VerifyTabBeforeClosingAttributeBracketIsDetectedAndFixed` — rewritten as `VerifyTabBeforeClosingAttributeBracketIsDetectedAndNotFixed`.

#### RH6015NullableTypeSymbolsMustNotBePrecededBySpaceAnalyzerTests

- `VerifyTabBeforeNullableTypeSymbolIsDetectedAndFixed` — rewritten as `VerifyTabBeforeNullableTypeSymbolIsDetectedAndNotFixed`.

#### RH7004UsingDeclarationsShouldNotBeUsedAnalyzerTests

- Reason 1: `TabBetweenTwoTokensOfAMovedLineKeepsTheFix`, `TabOnABlankLineAmongTheMovedStatementsKeepsTheFix`, `TabInFrontOfADirectiveLineAmongTheMovedStatementsKeepsTheFix`. Covered by `NoCodeFixForATabInFrontOfAMovedLine`.
- Reason 2: `NoCodeFixForATabInFrontOfTheLineOfTheUsingDeclaration`. Covered by `NoCodeFixForATabInFrontOfAMovedLine`.

#### RH7004UsingDeclarationsShouldNotBeUsedMovedStringsAndCommentsTests

- `NoCodeFixForAMovingRawStringIndentedWithTabs` — rewritten as `SpecExampleTabsInFrontOfTheLinesOfAStringKeepTheFix`.

#### RH7101DoNotCombineFieldsAnalyzerTests

- `FixKeepsTheTabInFrontOfTheFirstFieldAndIndentsTheLaterFieldWithSpaces` — rewritten as `NoFixIsOfferedForATabInFrontOfTheDeclaration`.
- Reason 1: `FixCountsTheTabOfATabIndentedTypeAsOneColumn`, `FixCountsEachTabInFrontOfAFirstFieldBehindACommentThatSpansLinesAsOneColumn`. Covered by `NoFixIsOfferedForATabInFrontOfTheDeclaration`.

#### RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksBlankLineTests

- `VerifyCodeFixRemovesBlankLineThatHoldsSpacesAndATab` — rewritten as `VerifyCodeFixRemovesBlankLineThatHoldsSpaces`.

#### RH7105DeclarationKeywordsMustFollowOrderAnalyzerTests

- `FixOfTypeWithRegionPairKeepsTabsBehindRegionKeywords` — rewritten as `FixOfTypeWithRegionPairKeepsTheSpacesBehindRegionKeywords`.

#### RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceAnalyzerTests

- `CodeFixKeepsTabIndentationBelowAHeader` — rewritten as `CodeFixKeepsAnIndentationOfTwoSpacesBelowAHeader`.
- `CodeFixTakesLineOfTabAsEndOfHeader` — rewritten as `NoCodeFixIsOfferedForALineOfATabBelowAHeader`.

## Scenarios (bug fix)

Not applicable; the lane is `behavior-change`.

## Not covered, and why

- **The open output question of `04-spec-author.md`** (RH8304, RH8305, RH8307: a copied tab in front of a new later `///` line) — no test, as decided.
- **RH5306** — it reports only list patterns whose elements each stand on one line (`CanSafelyFormat`), so no raw string that spans lines reaches its fix.
- **RH5206** — its spec uses neither SHARED-FIX-013 nor FMT-PIPE-035; the fix formats the whole switch expression, and the measured result on the current code keeps the value.
- **RH3005** — on the current code the fix is not offered for a comparison with a call that holds a raw string over several lines, so FMT-PIPE-035's fallback was not reachable with the shape I measured (`null == F("""…""")`).
- **RH5403 and RH5417** — my raw-string fixtures were not reported, so I wrote none; the change is in the shared layout-only mode, which RH5101 to RH5110, RH5303, RH5304, RH5305, RH5308, RH5404, and the formatter test cover.
- **Whitespace-only content lines of a raw string at column 0** — only an empty content line is covered.
- **Measured raw-string classes (decision 5)** — on the current code the value changes for RH5101, RH5102, RH5107, RH5108, RH5109, RH5110, RH5303, RH5304, RH5305, RH5308, and RH5404, with spaces as well as with tabs. All eleven have a test.

## Commands

- `scripts/test.sh --project analyzer --filter <the 85 changed and new analyzer classes>` — 178 failed, 5,023 passed; every failure belongs to a test marked red.
- The same classes against the throwaway copy — all passed after the fixtures were corrected.
- `scripts/test.sh --project cost --filter FullyQualifiedName~ReportedTabCheckCostTests`, run alone — the withheld case fails because the fix is still offered; the offered case passes.
- `scripts/test.sh --project formatter --filter FullyQualifiedName~.ReihitsuFormatterLayoutOnlyModeTests.` — 2 failed (the new test), 6 passed.
- `scripts/test.sh --project architecture` — green, `EveryRequirementOfAnEnforcedSpecIsCovered` included; one failure, the list of cost classes, is fixed by adding the new class to it (`CostTestCategoryTests`, 7 passed afterwards).
- `scripts/format.sh --force` on every changed file.

## Follow-up candidates

None.

## Finding for the spec author

The two RH5102 examples of SHARED-FIX-013 mark the argument (`N(1, {|RH5102:@"x…`), but RH5102's own spec and the analyzer place the diagnostic on the whole argument list. The tests use `N{|RH5102:(1, …)|}`. The fixed code is unaffected.
