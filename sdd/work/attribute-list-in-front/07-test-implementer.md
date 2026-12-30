Role: test implementer
Commit: 7733d63 (production code as on `b670827`, `src/` untouched)
Verdict: tests written

Totals now: analyzer filter 157 failed, 1283 passed; formatter filter 60 failed, 341 passed; cost test and architecture tests (368) pass. "red" fails for the missing behavior: no diagnostic, no fix, or the statement still on the line of the empty one. "green (guard)" is existing behavior that has to stay. "red 2/3" means two of three data rows.

## Tests

**RH5103CodeMustNotContainMultipleStatementsOnOneLineFormatterTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FormatterSplitsAStatementBehindAnEmptyStatementThatIsReported` | RH5103-001, FMT-BREAK-006 | VerifyFormatter | red |

**RH5505ClassAttributesMustFollowPlacementRulesFormatterTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FormatterStartsAListBehindCodeOnItsOwnLineAndClearsTheDiagnostic` | SHARED-DIAG-010, FMT-BREAK-027 | VerifyFormatter | red |
| `FormatterStartsAListBehindAnEmptyTopLevelStatementOnItsOwnLineAndClearsTheDiagnostic` | SHARED-DIAG-010, FMT-BREAK-007 | VerifyFormatter | red |

**RH5513MethodAttributesMustFollowPlacementRulesFormatterTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FormatterStartsAListBehindAStatementOnItsOwnLineAndClearsTheDiagnostic` | SHARED-DIAG-010, FMT-BREAK-006, FMT-BREAK-027 | VerifyFormatter | red |
| `FormatterKeepsAListBehindALabelThatTheRuleDoesNotReport` | SHARED-DIAG-010, SHARED-ATTR-031 | VerifyFormatter | green (guard) |

**RH5517FieldAttributesMustFollowPlacementRulesFormatterTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FormatterStartsAListBehindCodeOnItsOwnLineAndClearsTheDiagnostic` | SHARED-DIAG-010, FMT-BREAK-027 | VerifyFormatter | red |

**RH5530AccessorAttributesMustFollowPlacementRulesFormatterTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FormatterStartsAListBehindCodeOnItsOwnLineAndClearsTheDiagnostic` | SHARED-DIAG-010, FMT-BREAK-027 | VerifyFormatter | red |

**RH6003SemicolonsMustBeSpacedCorrectlyFormatterTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifySpaceBehindALabelsColonInFrontOfAnEmptyStatementStaysAnalyzerClean` (changed) | FMT-SPACE-042, RH6003-005 | VerifyFormatter | red |

**RH5403StatementMustNotBeOnSingleLineAnalyzerTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixStartsTheStatementBehindAnEmptyStatementOnItsOwnLine` | RH5403-003, FMT-BREAK-006 | VerifyCodeFixWithEndOfLine | red |

**RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzerTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixStartsTheStatementBehindAnEmptyStatementOnItsOwnLine` | RH5417-003, FMT-BREAK-006 | VerifyCodeFixWithEndOfLine | red |

**RH5505ClassAttributesMustFollowPlacementRulesAnalyzerTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ListBehindUsingDirectiveIsReportedAndFixed` | SHARED-ATTR-031, SHARED-ATTR-032 | VerifyCodeFixWithEndOfLine | red |
| `SpecExampleListBehindCodeOnItsLineIsReported` | RH5505-001, SHARED-ATTR-031 | Verify | red |
| `SpecExampleFixGivesAListBehindCodeALineOfItsOwn` | RH5505-003, SHARED-ATTR-032 | VerifyCodeFixWithEndOfLine | red |

**RH5505ClassAttributesMustFollowPlacementRulesListBehindCodeTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleListBehindTheBracesOfANamespaceIsReported` | SHARED-ATTR-031 | Verify | red |
| `SpecExampleListBehindTheHeadOfAFileScopedNamespaceIsReported` | SHARED-ATTR-031 | Verify | red |
| `SpecExampleListBehindATopLevelStatementIsReported` | SHARED-ATTR-031 | Verify | red |
| `SpecExampleListBehindAnEmptyTopLevelStatementIsReported` | SHARED-ATTR-031 | Verify | red |
| `ListBehindAnExternAliasDirectiveIsReported` | SHARED-ATTR-031 | Verify | red |
| `ListBehindEveryKindOfTokenInFrontIsReported` | SHARED-ATTR-031 | Verify | red |
| `ListOnALaterLineThanTheTokenInFrontIsNotReported` | SHARED-ATTR-031 | VerifyInEveryDocumentationMode | green (guard) |
| `SpecExampleFixBreaksTheLineBehindTheBracesOfANamespace` | SHARED-ATTR-032 | VerifyFixAllInOneIterationWithEndOfLine | red |
| `SpecExampleFixGivesTheListsOfTypesALineOfTheirOwn` | SHARED-ATTR-026, SHARED-ATTR-032 | VerifyFixAllInOneIterationWithEndOfLine | red |
| `FixBreaksTheLineBehindATopLevelStatement` | SHARED-ATTR-032 | VerifyConfiguredCodeFix | green (guard) |
| `FixBreaksTheLineBehindAnEmptyTopLevelStatement` | SHARED-ATTR-032 | VerifyConfiguredCodeFix | red |
| `FixIsWithheldWhereTheBraceOfTheNamespaceIsOffItsDepthColumn` | SHARED-ATTR-021 | VerifyNoCodeFixIsOffered | red |

**RH5507StructAttributesMustFollowPlacementRulesAnalyzerTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleListBehindCodeOnItsLineIsReported` | RH5507-001, SHARED-ATTR-031 | Verify | red |
| `SpecExampleFixGivesAListBehindCodeALineOfItsOwn` | RH5507-003, SHARED-ATTR-032 | VerifyCodeFixWithEndOfLine | red |

**RH5509EnumAttributesMustFollowPlacementRulesAnalyzerTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleListBehindCodeOnItsLineIsReported` | RH5509-001, SHARED-ATTR-031 | Verify | red |
| `SpecExampleFixGivesAListBehindCodeALineOfItsOwn` | RH5509-003, SHARED-ATTR-032 | VerifyCodeFixWithEndOfLine | red |

**RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzerTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifySpecificationExampleOfMembersOfATypeWrittenOnOneLine` (changed) | SHARED-ATTR-026, SHARED-ATTR-032 | own assert | red |
| `SpecExampleListBehindCodeOnItsLineIsReported` | RH5511-001, SHARED-ATTR-031 | Verify | red |
| `SpecExampleFixGivesAListBehindCodeALineOfItsOwn` | RH5511-003, SHARED-ATTR-032 | VerifyCodeFixWithEndOfLine | red |

**RH5513MethodAttributesMustFollowPlacementRulesAnalyzerTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleListBehindCodeOnItsLineIsReported` | RH5513-001, SHARED-ATTR-031 | Verify | red |
| `SpecExampleFixGivesAListBehindCodeALineOfItsOwn` | RH5513-004, SHARED-ATTR-032 | VerifyFixAllInOneIterationWithEndOfLine | red |

**RH5513MethodAttributesMustFollowPlacementRulesListBehindCodeTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleListBehindAStatementOrASwitchLabelIsReported` | SHARED-ATTR-031 | Verify | red |
| `SpecExampleListBehindADirectiveInFrontOfATopLevelLocalFunctionIsReported` | SHARED-ATTR-031 | Verify | red |
| `SpecExampleListBehindAnEmptyStatementIsReported` | SHARED-ATTR-031 | Verify | red |
| `SpecExampleListBehindAnOpeningBraceIsReported` | SHARED-ATTR-031 | Verify | red |
| `SpecExampleCommentInTheGapDoesNotHideTheDiagnostic` | SHARED-ATTR-031 | Verify | red |
| `ALaterListOfTheRuleIsNotReportedForTheCodeInFrontOfTheFirstList` | SHARED-ATTR-031 | Verify | green (guard) |
| `ListInTheBlockOfALambdaIsReportedWhereverTheLambdaStands` | SHARED-ATTR-031 | Verify | red |
| `ListBehindTheBraceInANonVerbatimInterpolationFromCSharp11IsReported` | SHARED-ATTR-024, SHARED-ATTR-031 | Verify | red |
| `ListBehindTheBraceInAVerbatimInterpolationBeforeCSharp11IsReported` | SHARED-ATTR-024, SHARED-ATTR-031 | Verify | red |
| `ListBehindTheBraceInANonVerbatimInterpolationBeforeCSharp11IsNotReported` | SHARED-ATTR-024 | Verify | green (guard) |
| `SpecExampleFixBreaksTheLineBehindAStatementAndACaseLabel` | SHARED-ATTR-032 | VerifyFixAllInOneIterationWithEndOfLine | red |
| `SpecExampleFixBreaksTheLineBehindAnEmptyStatement` | SHARED-ATTR-032 | VerifyFixAllInOneIterationWithEndOfLine | red |
| `FixBreaksTheLineBehindADirectiveInFrontOfATopLevelLocalFunction` | SHARED-ATTR-032 | VerifyConfiguredCodeFix | red |
| `FixBreaksTheLineBehindTheBraceOfALambdaBlockAndOfAnExtensionBlock` | SHARED-ATTR-032, SHARED-ATTR-008 | VerifyFixAllInOneIterationWithEndOfLine | red |
| `LaterLinesOfAListOverSeveralLinesStayAsWritten` | SHARED-ATTR-032 | VerifyFixAllInOneIterationWithEndOfLine | red |
| `SpecExampleFixOfALaterListBreaksTheLineInFrontOfTheFirstOneOnlyBehindAMember` | SHARED-ATTR-032 | VerifyFixAllInOneIterationWithEndOfLine | green (guard) |
| `FixOfALaterListOnItsOwnLineBreaksTheLineInFrontOfTheFirstOne` | SHARED-ATTR-032 | VerifyCodeFixWithEndOfLine | green (guard) |
| `FixOfALaterListMovesTheDocumentationCommentWithTheFirstOne` | SHARED-ATTR-032, SHARED-FIX-007 | VerifyCodeFixWithEndOfLine | green (guard) |
| `SpecExampleCommentOnTheLineOfTheFirstListWithholdsTheFixOfALaterOne` | SHARED-ATTR-032, SHARED-FIX-017 | VerifyNoCodeFixIsOffered | green (guard) |
| `SpecExampleSkippedTextInFrontOfTheFirstListWithholdsTheFix` | SHARED-ATTR-032 | VerifyNoCodeFixIsOffered | red |
| `SkippedTextInAGapTheFixLeavesAsWrittenDoesNotWithholdIt` | SHARED-ATTR-032 | VerifyConfiguredCodeFix | green (guard) |
| `SpecExampleFixSeparatesTheMemberBehindTheDeclaration` | SHARED-ATTR-026, SHARED-ATTR-032 | VerifyCodeFixWithEndOfLine | red |
| `CommentInFrontOfALocalFunctionWithholdsTheFix` | SHARED-ATTR-031, SHARED-ATTR-032, SHARED-FIX-017 | VerifyNoCodeFixIsOfferedInEveryDocumentationMode | red |
| `SpecExampleNoFixInAnInitializerForAListBehindCode` | SHARED-ATTR-033, RH5513-005 | VerifyNoCodeFixIsOffered | red |
| `SpecExampleNoFixInAnInitializerForAnyListOfADeclarationBehindCode` | SHARED-ATTR-033, RH5513-005 | VerifyNoCodeFixIsOffered | red |
| `NoFixInEveryKindOfInitializerForAListBehindCode` | SHARED-ATTR-033 | VerifyNoCodeFixIsOffered | red |
| `FixIsOfferedInAnInitializerForADeclarationThatStartsItsLine` | SHARED-ATTR-009, SHARED-ATTR-033 | VerifyFixAllInOneIterationWithEndOfLine | green (guard) |

**RH5515PropertyAttributesMustFollowPlacementRulesAnalyzerTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleListBehindCodeOnItsLineIsReported` | RH5515-001, SHARED-ATTR-031 | Verify | red |
| `SpecExampleFixGivesAListBehindCodeALineOfItsOwn` | RH5515-003, SHARED-ATTR-032 | VerifyCodeFixWithEndOfLine | red |

**RH5517FieldAttributesMustFollowPlacementRulesAnalysisCostTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ManyAttributedFieldsAreAnalyzedInLinearTime` | - | AssertNodeAnalysisGrowsLinearlyAsync | green (guard) |

**RH5517FieldAttributesMustFollowPlacementRulesAnalyzerTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifySpecificationExampleOfEnumMembersSeparatedByACommaOnOneLine` (changed) | SHARED-ATTR-026, SHARED-ATTR-032 | VerifyCodeFixWithEndOfLine | red |
| `SpecExampleListBehindCodeOnItsLineIsReported` | RH5517-001, SHARED-ATTR-031 | Verify | red |
| `SpecExampleFixGivesAListBehindCodeALineOfItsOwn` | RH5517-003, SHARED-ATTR-032 | VerifyFixAllInOneIterationWithEndOfLine | red |

**RH5517FieldAttributesMustFollowPlacementRulesListBehindCodeTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleListOfAFieldOrEnumMemberBehindCodeIsReported` | SHARED-ATTR-031 | Verify | red |
| `SpecExampleOnlyTheFirstOfTwoListsIsComparedWithTheCodeInFront` | SHARED-ATTR-031 | Verify | green (guard) |
| `AListOfThreeIsReportedOnlyForItsOwnGaps` | SHARED-ATTR-031, SHARED-ATTR-004 | Verify | red |
| `ListOfAnEnumMemberBehindACommaIsReportedWhereverTheCommaStands` | SHARED-ATTR-031 | Verify | red 2/3 |
| `SpecExampleFixBreaksTheLineBehindAnOpeningBrace` | SHARED-ATTR-032 | VerifyFixAllInOneIterationWithEndOfLine | red |
| `SpecExampleFixBreaksTheLineBehindAFieldAndAnEnumMember` | SHARED-ATTR-032 | VerifyFixAllInOneIterationWithEndOfLine | red |
| `FixAllPlacesTheListsOfTwoFieldsBehindTheBraceOnOneLine` | SHARED-ATTR-032, SHARED-ATTR-026, SHARED-FIX-002 | VerifyFixAllInOneIterationWithEndOfLine | red |
| `FixAllPlacesTheSameListTwiceBehindAField` | SHARED-ATTR-032, SHARED-FIX-002 | VerifyFixAllInOneIterationWithEndOfLine | green (guard) |
| `SpecExampleCommentOnTheLineWithholdsTheFix` | SHARED-ATTR-031, SHARED-ATTR-032, SHARED-FIX-017 | VerifyNoCodeFixIsOffered | red |
| `CommentOnALineTheFixWouldChangeWithholdsIt` | SHARED-ATTR-005, SHARED-ATTR-032, SHARED-FIX-017 | VerifyNoCodeFixIsOfferedInEveryDocumentationMode | red |
| `SpecExampleDocumentationCommentInTheGapMovesWithTheList` | SHARED-ATTR-032, SHARED-FIX-007, SHARED-FIX-017 | VerifyCodeFixWithEndOfLine | red |
| `DocumentationCommentInTheGapStaysBehindTheTokenInFrontWithoutDocumentationParsing` | SHARED-ATTR-032, SHARED-FIX-007 | Verify | red |

**RH5519EventAttributesMustFollowPlacementRulesAnalyzerTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleListBehindCodeOnItsLineIsReported` | RH5519-001, SHARED-ATTR-031 | Verify | red |
| `SpecExampleFixGivesAListBehindCodeALineOfItsOwn` | RH5519-003, SHARED-ATTR-032 | VerifyCodeFixWithEndOfLine | red |

**RH5521InterfaceAttributesMustFollowPlacementRulesAnalyzerTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleListBehindCodeOnItsLineIsReported` | RH5521-001, SHARED-ATTR-031 | Verify | red |
| `SpecExampleFixGivesAListBehindCodeALineOfItsOwn` | RH5521-003, SHARED-ATTR-032 | VerifyCodeFixWithEndOfLine | red |

**RH5525DelegateAttributesMustFollowPlacementRulesAnalyzerTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleListBehindCodeOnItsLineIsReported` | RH5525-001, SHARED-ATTR-031 | Verify | red |
| `SpecExampleFixGivesAListBehindCodeALineOfItsOwn` | RH5525-003, SHARED-ATTR-032 | VerifyCodeFixWithEndOfLine | red |

**RH5527ReturnValueAttributesMustFollowPlacementRulesAnalyzerTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyDiagnosticForReturnSpecifierOnSingleLinePropertyAccessorWithExpressionBody` (changed) | RH5527-001, SHARED-ATTR-006 | Verify | red |
| `SpecExampleListBehindCodeOnItsLineIsReported` | RH5527-001, SHARED-ATTR-031 | Verify | red |
| `SpecExampleFixGivesAListBehindCodeALineOfItsOwn` | RH5527-003, SHARED-ATTR-032 | VerifyCodeFixWithEndOfLine | red |

**RH5530AccessorAttributesMustFollowPlacementRulesAnalyzerTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyDiagnosticAndCodeFixForSingleLineIndexerAccessorAttributeWithPropertyAttribute` (changed) | RH5530-001, RH5530-004, SHARED-ATTR-006 | Verify | red |
| `VerifyDiagnosticAndCodeFixForSingleLineEventAccessorAttributeWithPropertyAttribute` (changed) | RH5530-001, RH5530-004, SHARED-ATTR-006 | Verify | red |
| `VerifyFixAllPlacesListsOfDeclarationsOnOneLineThatAreNoInlineAutoProperties` (changed) | RH5530-001, RH5530-003, RH5530-004, SHARED-ATTR-006, SHARED-ATTR-028, SHARED-FIX-002, SHARED-FIX-017 | Verify | red |
| `VerifyFixAllPlacesListsOfBothAccessorsOfADeclarationOnOneLine` (changed) | RH5530-001, RH5530-004, SHARED-FIX-002 | VerifyFixAllInOneIterationWithEndOfLine | red |
| `VerifyDiagnosticForEveryConditionThatEndsTheExemptionOfAPropertyOnOneLine` (changed) | RH5530-001, SHARED-ATTR-005, SHARED-ATTR-006, SHARED-ATTR-031 | Verify | red |
| `SpecExampleListBehindCodeOnItsLineIsReported` | RH5530-001, SHARED-ATTR-031, SHARED-ATTR-006 | Verify | red |
| `SpecExampleFixGivesAListBehindCodeALineOfItsOwn` | RH5530-004, SHARED-ATTR-032 | VerifyCodeFixWithEndOfLine | red |

**RH5530AccessorAttributesMustFollowPlacementRulesListBehindCodeTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleListOfAnAccessorBehindCodeIsReported` | SHARED-ATTR-031, SHARED-ATTR-006 | Verify | red |
| `ListOfAnAccessorBehindTheClosingBraceOfAnotherIsReported` | SHARED-ATTR-031 | Verify | red |
| `SpecExampleFixGivesTheListsOfAccessorsALineOfTheirOwn` | SHARED-ATTR-032 | VerifyFixAllInOneIterationWithEndOfLine | red |
| `DocumentationCommentInFrontOfAnAccessorWithholdsTheFix` | SHARED-ATTR-031, SHARED-FIX-017 | VerifyNoCodeFixIsOffered | red |

**OneLineClassBodyMembersFullPipelineTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SplitsStatementAfterEmptyTopLevelStatementFromItsLine` | FMT-BREAK-006 | AssertRuleResult | red |

**CodeBehindEmptyStatementTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleCodeBehindAnEmptyStatementStartsItsLine` | FMT-BREAK-006, FMT-BREAK-035 | AssertRuleResult | red |
| `SpecExampleEmptyStatementsInARowStayTogether` | FMT-BREAK-006, FMT-BREAK-035 | AssertRuleResult | red |
| `SpecExampleEmptyTopLevelStatementsInARowStayTogether` | FMT-BREAK-006, FMT-BREAK-007 | AssertRuleResult | red |
| `SpecExampleTypeBehindAnEmptyTopLevelStatementStartsItsLine` | FMT-BREAK-007, FMT-BLANK-021 | AssertRuleResult | red |
| `BlockBehindAnEmptyStatementStartsItsLineWhateverItHolds` | FMT-BREAK-006 | AssertRuleResult | red |
| `CodeBehindAnEmptyStatementStartsItsLineInABracedSwitchSection` | FMT-BREAK-006, FMT-BREAK-035 | AssertRuleResult | red |
| `EmptyStatementThatEndsAnotherStatementKeepsItsNeighborsAsAnyOtherStatement` | FMT-BREAK-006 | AssertRuleResult | red |
| `CommentBehindAnEmptyStatementStaysOnItsLine` | FMT-BREAK-006 | AssertRuleResult | red |
| `OrdinaryCommentInFrontOfATypeStaysBehindTheEmptyTopLevelStatement` | FMT-BREAK-007 | AssertRuleResult | red |
| `DocumentationCommentInFrontOfATypeStartsTheLineOfTheTypeBehindAnEmptyTopLevelStatement` | FMT-BREAK-007 | AssertRuleResult | green (guard) |
| `EveryDeclarationBehindAnEmptyTopLevelStatementStartsItsLine` | FMT-BREAK-007 | own assert | red |
| `TypeBehindAnEmptyTopLevelStatementThatFollowsADirectiveStartsItsLine` | FMT-BREAK-007 | AssertRuleResult | red |
| `StatementBehindAnEmptyStatementStartsItsLineInEveryBlock` | FMT-BREAK-006 | AssertLineBreakIsKept | red |
| `StatementBehindAnEmptyStatementOnALineIndentedWithATabStartsItsLine` | FMT-BREAK-006 | AssertRuleResult | red |
| `StatementBehindAnEmptyStatementStaysInAnInterpolationThatCannotHoldALineBreak` | FMT-BREAK-044 | AssertRuleResult | green (guard) |
| `StatementBehindAnEmptyStatementStartsItsLineInAnInterpolationThatCanHoldALineBreak` | FMT-BREAK-006 | AssertLineBreakIsKept | red |

**EmptyStatementLineBreakTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `TerminalBreakBehindEmptyStatementStartsItsLineAndLeavesTheSwitchUnbraced` | FMT-BREAK-006 | AssertRuleResult | red |
| `StatementBehindEmptyStatementGetsABlankLineOnlyWhereARequirementAsksForOne` | FMT-BREAK-006 | AssertRuleResult | red |

**LineBreakRequirementTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `StatementsSharingALineAreSplitAlsoBehindAnEmptyStatement` | FMT-BREAK-006 | AssertRuleResult | red |
| `SpecExampleTopLevelStatementsSharingALineAreSplit` (changed) | FMT-BREAK-006 | AssertRuleResult | red |

**SwitchSectionLineStartTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `EmptyFirstStatementBehindStackedLabelsStaysOnTheLabelsLine` (changed) | FMT-BREAK-034, FMT-BREAK-035, FMT-BREAK-006 | AssertRuleResult | red |

**LabelColonSpacingTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleLabelColonGetsOneSpaceInFrontOfTheStatementOnItsLine` (changed) | FMT-SPACE-042, FMT-SPACE-046 | AssertRuleResult | red |
| `EmptyStatementBehindEverySwitchLabelKindGetsOneSpace` (changed) | FMT-SPACE-042, FMT-SPACE-004 | AssertRuleResult | red |
| `SpacedEmptyStatementBehindASwitchLabelIsKept` (changed) | FMT-SPACE-042 | AssertRuleResult | green (guard) |
| `StatementOnTheNextLineBehindALabelsColonKeepsItsLine` (changed) | FMT-SPACE-042, FMT-SPACE-046 | AssertRuleResult | red |
| `CommentTheColonCarriesGetsOneSpaceOnEachSide` (changed) | FMT-SPACE-042, FMT-SPACE-013 | AssertRuleResult | red |
| `CommentWithOneSpaceOnEachSideIsKept` (changed) | FMT-SPACE-042 | AssertRuleResult | green (guard) |
| `DocumentationCommentTheEmptyStatementCarriesGetsOneSpaceOnEachSide` (changed) | FMT-SPACE-042, FMT-SPACE-014 | AssertRuleResult | red |
| `TwoCommentsInTheGapGetOneSpaceAroundEach` (changed) | FMT-SPACE-042 | AssertRuleResult | red |

**LineBreakPhaseEmptyStatementTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `StatementThatNoBlankLineRequirementSeparatesStartsItsLine` | FMT-BREAK-006 | own assert | red |
| `EmptyStatementBehindAnotherStatementIsLeftAsWritten` | FMT-BREAK-006 | own assert | green (guard) |
| `TerminalBreakBehindEmptyStatementStartsItsLine` | FMT-BREAK-006 | own assert | red |

**LineBreakPhaseSwitchSectionTests**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `EmptyFirstStatementStaysOnTheLabelsLineAndTheStatementBehindItStartsItsLine` | FMT-BREAK-006, FMT-BREAK-035 | own assert | red |

Also:

- Each `…ListBehindCodeTests` class has a `GetFixAllScenario` override with two diagnostics; its inherited `FixAllCorrectsEveryDiagnostic` is red.
- `CostTestCategoryTests` lists the new cost class.

### Changed tests that asserted the old output

Every row marked "(changed)" asserted the output the change doc replaces. Three groups:

- Formatter: the statement behind an empty statement stayed on its line.
- RH5511, RH5517, RH5527, RH5530: Fix All or the fix left the first list behind the opening brace or accessor.
- RH5505, renamed from `NoDiagnosticForAListBehindUsingDirective`: the list was not reported.

In `VerifyDiagnosticForEveryConditionThatEndsTheExemptionOfAPropertyOnOneLine`, the first lists of `U` and `V`, with a comment behind them, are now reported for the opening brace.

## Scenarios (bug fix)

N/A: behavior change.

## Not covered, and why

- RH5501, RH5503: SHARED-ATTR-031 leaves them at the lists of the file; their existing classes ran in the analyzer filter and stay green.
- Detailed gaps, comments, and refusals only on RH5505, RH5513, RH5517, RH5530: all twelve rules use `TargetAttributePlacementAnalyzerBase.HasViolationInFrontOfList` and `TargetAttributePlacementCodeFixProviderBase` neither of which a rule can override; `rg HasViolationInFrontOfList src` finds only the two base classes, and the rules override `IsAttributeListInScope` (two of them), names, and titles only. Each rule has one report and one fix test. If the implementer splits that path, this proof ends.
- Formatter output under documentation mode None: the two changed conditions read no trivia.
- Time of the code fix: only the analyzer has a cost test. It must stay linear with the lookup of the token in front.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~MustFollowPlacementRules|FullyQualifiedName~RH5103|FullyQualifiedName~RH6003|FullyQualifiedName~RH5417|FullyQualifiedName~RH5403"`
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~EmptyStatement|FullyQualifiedName~LabelColonSpacingTests|FullyQualifiedName~SwitchSection|FullyQualifiedName~LineBreakRequirementTests|FullyQualifiedName~OneLineClassBodyMembers"`
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH5517"`
- `scripts/test.sh --project architecture`

## How the tests were checked

- Satisfiable: in a throwaway clone outside the repository, with a rough prototype of the analyzer, the fix, and the two line-break rewriters, both filters pass (1440 and 401) and the cost test passes. The clone is deleted and is no design proposal.
- Expected values come from the spec, not from the prototype. The prototype did correct my own test sources: an attribute class written in C# 12 syntax in tests for C# 10 and 11, empty class bodies the formatter collapses to `;`, and one expected number of fix steps. In that last test, `SpecExampleFixGivesTheListsOfTypesALineOfTheirOwn`, the fix of the first list also starts the second list on its line (SHARED-ATTR-026), so one step clears both diagnostics.
- The first version of the cost test failed on the unchanged code (ratio 23.8, limit 20). With distinct field names instead of one repeated name it passes, so the input caused it, not the rule.
- One early formatter run in the repository is missing from `timing.log`: it was started without the logging variables. Runs in the clone are not logged either.

## Follow-up candidates

_None._
