Role: test implementer
Commit: dfde12c (parent of the commit that carries this handover)
Verdict: tests written

No undecided output. No intended fix, cause, or hoped-for verdict was in the prompt.

"red" in the tables: the test, or at least one of its rows, fails on the unchanged production code; "green": it pins an output that must stay. A test that serves two issues stands under the one it mainly pins.

## thoenissen/Reihitsu#962

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `DocumentationCommentOrdinaryTwinTests.StatementsWithDelimitedDocumentationCommentAreLaidOutAsWithAnOrdinaryComment` (new) | FMT-DOC-003, FMT-DOC-014 | twin comparison over `AssertRuleResult` | red |
| `DocumentationCommentOrdinaryTwinTests.StatementsWithSingleLineDocumentationCommentAreLaidOutAsWithAnOrdinaryComment` (new) | FMT-DOC-003, FMT-DOC-014 | twin comparison over `AssertRuleResult` | red |
| `DocumentationCommentOrdinaryTwinTests.MembersWithDelimitedDocumentationCommentAreLaidOutAsWithAnOrdinaryComment` (new) | FMT-DOC-003, FMT-DOC-014 | twin comparison over `AssertRuleResult` | red |
| `DocumentationCommentOrdinaryTwinTests.MembersWithSingleLineDocumentationCommentAreLaidOutAsWithAnOrdinaryComment` (new) | FMT-DOC-003, FMT-DOC-014 | twin comparison over `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingLineBreakTests.CommentBehindABlocksOpeningBraceStaysOnTheBracesLine` (new) | FMT-BREAK-003 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingLineBreakTests.StatementBehindACommentStartsItsOwnLineUnlessTheCommentSpansLines` (new) | FMT-BREAK-006 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingLineBreakTests.SwitchSectionBehindACommentStartsTheNextLine` (new) | FMT-BREAK-033 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingLineBreakTests.SwitchSectionBehindACommentThatStartsItsLineStaysThere` (new) | FMT-BREAK-033 | `AssertRuleResult` | green |
| `DocumentationCommentThatDocumentsNothingLineBreakTests.SeveralCommentsBehindALabelStayInFrontOfTheNextLabel` (new) | FMT-BREAK-034 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingLineBreakTests.SeveralCommentsBehindALabelStayInFrontOfTheFirstStatement` (new) | FMT-BREAK-035 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingLineBreakTests.EmbeddedStatementBehindACommentStartsItsOwnLine` (new) | FMT-BREAK-073, FMT-BREAK-074 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingLineBreakTests.CommentBehindAnArgumentsCommaStaysBehindTheComma` (new) | FMT-BREAK-012 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingLineBreakTests.CommentBehindAnInitializersCommaStaysBehindTheComma` (new) | FMT-BREAK-038 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingTests.CommentsBehindStatementsStayAsWritten` (new) | FMT-DOC-003 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingTests.LaterLinesKeepTheirColumnsWhenTheCodeIsIndented` (new) | FMT-DOC-003 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingTests.CommentsStayOnTheirLineUnlessTheyDocumentADeclaration` (new) | FMT-DOC-014 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingTests.CodeBehindTheCommentStartsANewLine` (new) | FMT-DOC-014 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingTests.BlankLinesBehindTheCommentAreDecidedAsBehindAnOrdinaryComment` (new) | FMT-DOC-014 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingTests.AccessorBlockWithTheCommentInFrontOfItsClosingBraceIsKept` (new) | FMT-DOC-014, FMT-STRUCT-012 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingTests.WhitespaceInFrontOfTheCommentBecomesOneSpaceInAGapOnOneLine` (new) | FMT-DOC-014 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingTests.GetOnlyPropertyWithTheCommentInFrontOfItsClosingBraceIsKept` (new) | FMT-DOC-015, FMT-STRUCT-015 | `AssertRuleResult` | green |
| `DocumentationCommentThatDocumentsNothingTests.BlankLineBelowCommentsBehindABraceIsRemoved` (new) | FMT-BLANK-007 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingTests.BlankLineBelowACommentIsRemovedBehindABraceAndKeptBehindAStatementAndInAChain` (new) | FMT-BLANK-010, FMT-BLANK-014 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingTests.CommentGetsNoBlankLineAboveIt` (new) | FMT-BLANK-012, FMT-BLANK-001 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingTests.SpacesBetweenTwoCommentsAreCollapsed` (new) | FMT-SPACE-014 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingTests.CodeBehindACommentBehindAnOpeningParenthesisOrALabelGetsOneSpace` (new) | FMT-SPACE-045, FMT-SPACE-042 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingTests.BracesAreInsertedAroundTheStatementTheCommentTrails` (new) | FMT-STRUCT-026 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingTests.SwitchSectionBracesKeepTheCommentBehindTheStatementItTrails` (new) | FMT-SWITCH-007 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingTests.FinalLineBreakBehindASingleLineCommentIsRemoved` (new) | FMT-DOC-014, FMT-CLEAN-005 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingTests.MultiLineCommentBehindAStatementAndABraceKeepsItsLaterLines` (new) | FMT-DOC-003, FMT-DOC-014 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsNothingTests.CommentInTheGapOfAWrappedArgumentStaysInFrontOfTheLineBreak` (new) | FMT-DOC-014 | `AssertRuleResult` | red |
| `RH3202ExpressionStyleMethodsShouldNotBeUsedParenthesisCommentTests.FixDoesNotWrapAnArgumentListWithADocumentationCommentThatDocumentsNothing` (new) | SHARED-FIX-007, FMT-DOC-014 | `Verify` | red |
| `RH5403StatementMustNotBeOnSingleLineLinesAboveStatementsTests.FixKeepsADocumentationCommentThatDocumentsNothingBehindTheStatementInFrontOfIt` (new) | SHARED-FIX-007, FMT-PIPE-037, FMT-DOC-014 | `Verify` | red |
| `RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzerTests.FixKeepsADocumentationCommentThatDocumentsNothingBehindTheStatementInFrontOfIt` (new) | RH5417-003, FMT-DOC-014 | `Verify` | red |
| `RH7201SystemUsingDirectivesMustBePlacedBeforeOtherUsingDirectivesAnalyzerTests.FixMovesTrailingDocumentationCommentsWithTheirDirectives` (new) | FMT-USING-006, FMT-PIPE-030 | `Verify` | red |
| `RH7201SystemUsingDirectivesMustBePlacedBeforeOtherUsingDirectivesAnalyzerTests.FixPlacesADocumentationCommentAboveTheDirectiveThatBecomesTheLastOneInFrontOfAType` (new) | FMT-USING-006, FMT-DOC-015 | `Verify` | red |
| `RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzerTests.BlankLineInsideAGroupBehindATrailingDocumentationCommentIsReportedAndFixed` (new) | RH7207-001, SHARED-USING-008, FMT-USING-005 | `Verify` | red |
| `RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzerTests.NoDiagnosticForGroupsBehindTrailingDocumentationComments` (new) | RH7207-002, SHARED-USING-008 | `Verify` | red |
| `RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzerTests.MissingBlankLineBetweenGroupsBehindATrailingDocumentationCommentIsReportedAndFixed` (new) | RH7207-001, SHARED-USING-008, FMT-USING-005 | `Verify` | red |
| `RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzerTests.BlankLineInsideAGroupIsReportedNextToAGroupBehindATrailingDocumentationComment` (new) | RH7207-001, SHARED-USING-008 | `Verify` | red |
| `RH8301DocumentationLinesMustBeginWithSingleSpaceAnalyzerTests.SpecExampleCommentBehindAStatementInFrontOfAnotherStatementIsNotReported` (new) | RH8301-002 | `Verify` | red |
| `RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineAnalyzerTests.SpecExampleBlankLineBelowACommentThatDocumentsNothingIsNotReported` (new) | RH8302-002 | `Verify` | red |
| `RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzerTests.SpecExampleCommentsBehindCodeThatDocumentNothingAreNotReported` (new) | RH8303-001 | `Verify` | red |
| `RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzerTests.SpecExampleCommentBehindAStatementInFrontOfAnotherStatementIsNotReported` (new) | RH8304-002 | `Verify` | red |
| `RH8305SummaryElementMustSpanAtLeastThreeLinesAnalyzerTests.SpecExampleCommentBehindAStatementInFrontOfAnotherStatementIsNotReported` (new) | RH8305-002 | `Verify` | red |
| `RH8307TextAfterOpeningXmlTagMustBeOnSameLineAsClosingTagAnalyzerTests.SpecExampleCommentBehindAStatementInFrontOfAnotherStatementIsNotReported` (new) | RH8307-002 | `Verify` | red |
| `ReihitsuFormatterNodeBlankLineTests.KeepsDocumentationCommentsThatDocumentNothingBehindTheCodeInsideTheTarget` (new) | FMT-DOC-014 | `AssertFormatsTarget` | red |
| `ReihitsuFormatterNodeBlankLineTests.KeepsDocumentationCommentBehindTheStatementInFrontOfTheTarget` (new) | FMT-PIPE-018 | `AssertFormatsTarget` | green |
| `UsingDirectiveDocumentationCommentTests.DirectiveBehindAMultiLineCommentStaysBehindIt` (new) | FMT-USING-005 | `AssertRuleResult` | red |
| `UsingDirectiveDocumentationCommentTests.CommentsMoveWithTheDirectivesTheyTrail` (new) | FMT-USING-006 | `AssertRuleResult` | red |
| `UsingDirectiveDocumentationCommentTests.CommentOfTheDirectiveThatBecomesTheLastOneIsPlacedAboveItInFrontOfAType` (new) | FMT-USING-006, FMT-DOC-015 | `AssertRuleResult` | red |
| `UsingDirectiveDocumentationCommentTests.DetachedCommentOfTheDirectiveThatBecomesTheLastOneStaysBehindIt` (new) | FMT-USING-006 | `AssertRuleResult` | red |
| `UsingDirectiveDocumentationCommentTests.CommentPlacedAboveItsDirectiveUsesTheBlankLineOfTheNewGroup` (new) | FMT-USING-006 | `AssertRuleResult` | red |
| `UsingDirectiveDocumentationCommentTests.CommentPlacedAboveItsDirectiveGoesBelowTheCommentThatLeadsTheDirective` (new) | FMT-USING-006 | `AssertRuleResult` | red |
| `UsingDirectiveDocumentationCommentTests.CommentBehindTheLastDirectiveInFrontOfANamespaceMovesWithItsDirective` (new) | FMT-USING-006, FMT-PIPE-030 | `AssertRuleResult` | red |
| `UsingDirectiveDocumentationCommentTests.TextOfTheCommentPlacedAboveItsDirectiveIsNormalized` (new) | FMT-DOC-004 | `AssertRuleResult` | red |
| `UsingDirectiveDocumentationCommentTests.OrganizedBlockWithTrailingCommentsIsUnchanged` (new) | SHARED-USING-008 | `AssertRuleResult` | red |
| `UsingDirectiveDocumentationCommentTests.BlankLineBehindACommentInsideAGroupIsRemoved` (new) | SHARED-USING-008, FMT-USING-005 | `AssertRuleResult` | red |
| `UsingDirectiveDocumentationCommentTests.BlankLineBehindACommentIsInsertedBetweenTwoGroups` (new) | SHARED-USING-008, FMT-USING-005 | `AssertRuleResult` | red |
| `UsingDirectiveDocumentationCommentTests.BlankLinesBetweenDirectivesWithCommentsAreDecidedByTheGroups` (new) | FMT-USING-005, FMT-DOC-014 | `AssertRuleResult` | red |
| `UsingDirectiveDocumentationCommentTests.CommentInFrontOfAGlobalAttributeListMovesWithItsDirective` (new) | FMT-USING-006 | `AssertRuleResult` | red |
| `UsingDirectiveDocumentationCommentTests.CommentsInsideABlockScopedNamespaceMoveWithTheirDirectives` (new) | FMT-USING-006, FMT-DOC-001, FMT-DOC-015 | `AssertRuleResult` | red |
| `UsingDirectiveDocumentationCommentTests.CommentThatLeadsADirectiveOnALineOfItsOwnStaysAboveIt` (new) | FMT-USING-006 | `AssertRuleResult` | red |
| `UsingDirectiveDocumentationCommentTests.CommentIsPlacedAboveItsDirectiveWhenAPragmaStandsInFrontOfTheType` (new) | FMT-USING-006, FMT-DOC-015 | `AssertRuleResult` | red |
| `UsingDirectiveDocumentationCommentTests.EachOfSeveralCommentsIsPlacedOnALineOfItsOwnAboveItsDirective` (new) | FMT-USING-006 | `AssertRuleResult` | red |
| `UsingDirectiveDocumentationCommentTests.CommentsMoveWithTheirDirectivesAtTheEndOfTheFile` (new) | FMT-USING-006 | `AssertRuleResult` | red |
| `AttributedAccessorListInitializerTests.AttributedAccessorListStaysOnThePropertyLineWithADelimitedDocumentationCommentInFrontOfTheEqualsSign` (updated) | FMT-BREAK-024 | `AssertRuleResult` | red |
| `DelimitedDocumentationBeforeBlockStatementTests.KeepsDelimitedDocumentationBehindStatementBeforeBlockStatement` (updated) | FMT-DOC-014 | `AssertRuleResult` | red |
| `DelimitedDocumentationBeforeBlockStatementTests.KeepsSingleLineDocumentationBehindStatementBeforeBlockStatement` (updated) | FMT-DOC-014 | `AssertRuleResult` | red |
| `DelimitedDocumentationBeforeBlockStatementTests.KeepsDelimitedDocumentationBehindStatementBeforeBlockStatementInSwitchSection` (updated) | FMT-DOC-014 | `AssertRuleResult` | red |
| `DelimitedDocumentationBeforeBlockStatementTests.KeepsDelimitedDocumentationBehindStatementBeforeIfStatement` (updated) | FMT-DOC-014 | `AssertRuleResult` | red |
| `DelimitedDocumentationBeforeBlockStatementTests.KeepsDelimitedDocumentationBehindIfHeaderBeforeContainedBlock` (updated) | FMT-DOC-014 | `AssertRuleResult` | red |
| `DelimitedDocumentationBeforeBlockStatementTests.KeepsDelimitedDocumentationBehindMethodSignatureBeforeBody` (updated) | FMT-DOC-014 | `AssertRuleResult` | red |
| `DelimitedDocumentationBeforeBlockStatementTests.KeepsMultiLineDelimitedDocumentationBehindStatementBeforeBlockStatement` (updated) | FMT-DOC-014 | `AssertRuleResult` | red |
| `DelimitedDocumentationBeforeBlockStatementTests.KeepsDelimitedDocumentationBehindStatementAndMovesTheBraceBehindIt` (updated) | FMT-DOC-014 | `AssertRuleResult` | red |
| `DelimitedDocumentationBeforeBlockStatementTests.KeepsDelimitedDocumentationBehindPropertyNameBeforeAccessorList` (updated) | FMT-DOC-014 | `AssertRuleResult` | red |
| `DelimitedDocumentationBeforeBlockStatementTests.KeepsDelimitedDocumentationBehindObjectCreationBeforeInitializer` (updated) | FMT-DOC-014 | `AssertRuleResult` | red |
| `DelimitedDocumentationBeforeBlockStatementTests.KeepsDelimitedDocumentationAndBlockCommentBehindStatementAndMovesTheBraceBehindThem` (updated) | FMT-DOC-014 | `AssertRuleResult` | red |
| `DelimitedDocumentationBeforeBlockStatementTests.KeepsDelimitedDocumentationAndLineCommentBehindStatementBeforeBlockStatement` (updated) | FMT-DOC-014 | `AssertRuleResult` | red |
| `DelimitedDocumentationBlankLineConvergenceTests.KeepsDelimitedDocumentationBehindPrecedingStatement` (updated) | FMT-DOC-014, FMT-BLANK-012 | `AssertRuleResult` | red |
| `DelimitedDocumentationBlankLineConvergenceTests.KeepsDelimitedDocumentationBehindPrecedingUsingDirective` (updated) | FMT-DOC-014, FMT-BLANK-012 | `AssertRuleResult` | red |
| `DelimitedDocumentationBlankLineConvergenceTests.KeepsDelimitedDocumentationBehindPrecedingParameter` (updated) | FMT-DOC-014, FMT-BLANK-012 | `AssertRuleResult` | red |
| `DelimitedDocumentationBlankLineConvergenceTests.KeepsDelimitedDocumentationBehindPrecedingArgument` (updated) | FMT-DOC-014, FMT-BLANK-012 | `AssertRuleResult` | red |
| `DelimitedDocumentationBlankLineConvergenceTests.KeepsDelimitedDocumentationBehindPrecedingCollectionElement` (updated) | FMT-DOC-014, FMT-BLANK-012 | `AssertRuleResult` | red |
| `DelimitedDocumentationBlankLineConvergenceTests.KeepsDelimitedDocumentationBehindPrecedingSwitchSectionStatement` (updated) | FMT-DOC-014, FMT-BLANK-012 | `AssertRuleResult` | red |
| `DelimitedDocumentationInExpressionTests.KeepsDelimitedDocumentationBehindNamedArgumentColon` (updated) | FMT-DOC-014, FMT-DOC-003 | `AssertRuleResult` | red |
| `DelimitedDocumentationRelocationPhaseTests.KeepsDelimitedDocumentationBehindStatement` (updated) | FMT-DOC-003 | phase helper `AssertMoves`/`AssertUnchanged` | red |
| `DelimitedDocumentationRelocationPhaseTests.KeepsDelimitedDocumentationBehindUsingDirective` (updated) | FMT-DOC-003 | phase helper `AssertMoves`/`AssertUnchanged` | red |
| `DelimitedDocumentationRelocationPhaseTests.KeepsDelimitedDocumentationBehindCaseLabel` (updated) | FMT-DOC-003 | phase helper `AssertMoves`/`AssertUnchanged` | green |
| `DelimitedDocumentationRelocationTests.KeepsDelimitedDocumentationBehindOpeningBraceOfBlockAndMovesTheCode` (updated) | FMT-DOC-014, FMT-BREAK-003 | `AssertRuleResult` | red |
| `DelimitedDocumentationRelocationTests.KeepsDelimitedDocumentationBehindCaseLabelBeforeStatement` (updated) | FMT-BREAK-035 | `AssertRuleResult` | red |
| `DelimitedDocumentationRelocationTests.KeepsDelimitedDocumentationBehindStatementBeforeNextStatement` (updated) | FMT-DOC-014, FMT-DOC-003 | `AssertRuleResult` | red |
| `DelimitedDocumentationRelocationTests.KeepsDelimitedDocumentationInsideArgumentList` (updated) | FMT-DOC-014, FMT-DOC-003 | `AssertRuleResult` | red |
| `DelimitedDocumentationRelocationTests.KeepsDelimitedDocumentationBehindIfBodyBeforeElseClause` (updated) | FMT-DOC-014, FMT-DOC-003 | `AssertRuleResult` | red |
| `EmbeddedStatementLineBreakTests.DocumentationCommentInTheGapStaysBehindTheHeaderWhenParsed` (updated) | FMT-BREAK-073 | `AssertRuleResult` | red |
| `ExtensionBlockLayoutTests.ConstraintClauseBehindADelimitedDocumentationCommentStartsItsOwnLine` (updated) | FMT-DOC-014, FMT-BREAK-023 | `AssertRuleResult` | red |
| `FirstCommentBehindOpeningTokenTests.DelimitedDocumentationCommentWrittenBehindOpeningParenthesisStaysThere` (updated) | FMT-DOC-003 | `AssertRuleResult` | red |
| `HeaderElementLineStartTests.AttributeListBehindDelimitedDocumentationCommentLeavesTheDirectivesLine` (updated) | FMT-DOC-014, FMT-DOC-003, FMT-BREAK-064, FMT-PIPE-002 | `AssertRuleResult` | red |
| `HorizontalSpacingRequirementTests.CommentOfTheRightTokenKeepsItsPlace` (updated) | FMT-SPACE-014 | `AssertRuleResult` | red |
| `IndexerParameterListJoinTests.DocumentationCommentBehindTheOpeningBracketKeepsTheListSplit` (updated) | FMT-DOC-014, FMT-BREAK-058 | `AssertRuleResult` | red |
| `IndexerParameterListJoinTests.DocumentationCommentBehindACommaKeepsTheListSplit` (updated) | FMT-DOC-014, FMT-BREAK-058 | `AssertRuleResult` | red |
| `LabelColonSpacingTests.DocumentationCommentBehindTheColonGetsOneSpaceOnEachSide` (updated) | FMT-SPACE-042 | `AssertRuleResult` | red |
| `LeadingCommaDocumentationCommentTests.DelimitedDocumentationCommentBehindALeadingArgumentCommaMovesWithTheComma` (updated) | FMT-DOC-014, FMT-BREAK-012 | `AssertRuleResult` | red |
| `LeadingCommaDocumentationCommentTests.SingleLineDocumentationCommentBehindALeadingArgumentCommaMovesWithTheComma` (updated) | FMT-DOC-014, FMT-BREAK-012 | `AssertRuleResult` | red |
| `LeadingCommaDocumentationCommentTests.DelimitedDocumentationCommentBehindAnArgumentCommaIsPlacedAsForCommaLastCode` (updated) | FMT-BREAK-012 | `AssertRuleResult` | red |
| `LeadingCommaDocumentationCommentTests.DelimitedDocumentationCommentBehindALeadingInitializerCommaMovesWithTheComma` (updated) | FMT-DOC-014, FMT-BREAK-038 | `AssertRuleResult` | red |
| `LeadingCommaDocumentationCommentTests.SingleLineDocumentationCommentBehindALeadingInitializerCommaMovesWithTheComma` (updated) | FMT-DOC-014, FMT-BREAK-038 | `AssertRuleResult` | red |
| `LeadingCommaDocumentationCommentTests.DelimitedDocumentationCommentBehindAnInitializerCommaIsPlacedAsForCommaLastCode` (updated) | FMT-BREAK-038 | `AssertRuleResult` | red |
| `NonVerbatimInterpolationLineBreakTests.StatementBehindDocumentationCommentInInterpolationIsBrokenInCSharp11` (updated) | FMT-DOC-014, FMT-BREAK-044 | `AssertRuleResult` | red |
| `NonVerbatimInterpolationLineBreakTests.IfBodyBehindDocumentationCommentInInterpolationIsBracedInCSharp11` (updated) | FMT-DOC-014, FMT-BREAK-044 | `AssertRuleResult` | red |
| `NonVerbatimInterpolationLineBreakTests.NestedIfBodyFollowedByDocumentationCommentInInterpolationIsBracedInCSharp11` (updated) | FMT-DOC-014, FMT-BREAK-044 | `AssertRuleResult` | red |
| `OpeningBracketCommentSpacingTests.DocumentationCommentBehindTheCommentStaysBehindItWithOneSpace` (updated) | FMT-DOC-014, FMT-SPACE-045 | `AssertRuleResult` | red |
| `ParamAndTypevarListOnOtherOwnerPlacementTests.BlockDocumentationCommentBehindAParamListOnItsLineStaysBehindTheList` (updated) | FMT-BREAK-027 | `AssertRuleResult` | red |
| `ParameterAttributeJoinInsideListTests.DelimitedDocumentationCommentInTheGapKeepsOneParameterPerLine` (updated) | FMT-DOC-014, FMT-BREAK-062 | `AssertRuleResult` | red |
| `PatternAndComplexElementLayoutTests.WrappedComplexElementBehindAnInlineCommentGetsOneElementPerLine` (updated) | FMT-DOC-014, FMT-BREAK-022 | `AssertRuleResult` | red |
| `PrefixChainAnchorTests.PrefixAnchorBehindTabAndDelimitedDocumentationCommentAlignsInOnePass` (updated) | SHARED-CHAIN-007 | `AssertRuleResult` | red |
| `PrefixChainAnchorTests.FormatNodeAlignsPrefixAnchorBehindTabAndDelimitedDocumentationCommentInOnePass` (updated) | SHARED-CHAIN-007 | node-level entry point | red |
| `PrefixChainAnchorTests.FormatNodeInDocumentAlignsPrefixAnchorBehindTabAndDelimitedDocumentationCommentInOnePass` (updated) | SHARED-CHAIN-007 | node-level entry point | red |
| `RH5601UseTabsCorrectlyFormatterTests.VerifyFormatterAlignsChainLinkBehindTabAndDelimitedDocumentationCommentInOnePass` (updated) | FMT-TAB-001 | `VerifyFormatter` | red |
| `RightCarriedDocumentationCommentSpacingTests.DoubleSpaceInFrontOfTheCommentIsCollapsed` (updated) | FMT-SPACE-014, FMT-SPACE-010 | `AssertRuleResult` | red |
| `RightCarriedDocumentationCommentSpacingTests.WhitespaceBetweenTheCommentsOfBothTokensIsCollapsed` (updated) | FMT-SPACE-014, FMT-SPACE-013 | `AssertRuleResult` | red |
| `StrandedDocumentationLineStartTests.StrayDocumentationCommentBeforeElseStaysBehindTheCode` (updated) | FMT-DOC-014, FMT-DOC-003 | `AssertRuleResult` | red |
| `StrandedDocumentationLineStartTests.StrayDocumentationCommentBeforeCatchStaysBehindTheCode` (updated) | FMT-DOC-014, FMT-DOC-003 | `AssertRuleResult` | red |
| `StrandedDocumentationLineStartTests.StrayDocumentationCommentBeforeArgumentStaysBehindTheCode` (updated) | FMT-DOC-014, FMT-DOC-003 | `AssertRuleResult` | red |
| `StrandedDocumentationLineStartTests.StrayDocumentationCommentBeforeSwitchLabelStaysBehindTheCode` (updated) | FMT-DOC-014, FMT-DOC-003 | `AssertRuleResult` | red |
| `StrandedDocumentationLineStartTests.StrayDocumentationCommentBeforeStatementStaysBehindTheCode` (updated) | FMT-DOC-014, FMT-DOC-003 | `AssertRuleResult` | red |
| `SwitchSectionBehindMultiLineCommentTests.LabelBehindTailOfDocumentationCommentBehindLabelStartsTheNextLine` (updated) | FMT-BREAK-034, SHARED-COMMENT-012 | `AssertRuleResult` | red |
| `SwitchSectionLineStartTests.DelimitedDocumentationCommentBehindTheLastStatementOfASectionStaysThere` (updated) | FMT-BREAK-033 | `AssertRuleResult` | red |
| `SwitchSectionLineStartTests.LabelsSharingALineAreStacked` (updated) | FMT-BREAK-034 | `AssertRuleResult` | red |
| `SwitchSectionLineStartTests.FirstStatementsStartTheirOwnLines` (updated) | FMT-BREAK-035 | `AssertRuleResult` | red |
| `SwitchSectionLineStartTests.DelimitedDocumentationCommentStaysBehindTheLabelInFrontOfAFirstStatementAndALabel` (updated) | FMT-BREAK-034, FMT-BREAK-035 | `AssertRuleResult` | red |
| `SwitchSectionLineStartTests.CommentsBehindALabelStayOnItsLineInFrontOfAnotherLabel` (updated) | FMT-BREAK-033, FMT-BREAK-034 | `AssertRuleResult` | red |
| `SwitchSectionLineStartTests.CommentsBehindALabelStayOnItsLineInFrontOfAFirstStatement` (updated) | FMT-BREAK-033, FMT-BREAK-035 | `AssertRuleResult` | red |
| `SwitchSectionLineStartTests.OrdinaryAndDocumentationCommentsStayOnTheLabelLine` (updated) | FMT-BREAK-033, FMT-BREAK-034, FMT-BREAK-035 | `AssertRuleResult` | red |
| `TabReplacementTests.ChainLinkBehindTabAndDelimitedDocumentationCommentAlignsInOnePass` (updated) | FMT-TAB-001, FMT-PIPE-004 | `AssertRuleResult` | red |
| `TabReplacementTests.ChainLinkBehindRawStringBehindTabAndDelimitedDocumentationCommentAlignsInOnePass` (updated) | FMT-TAB-001, FMT-PIPE-004 | `AssertRuleResult` | red |
| `TabReplacementTests.ArgumentBehindTabAndDelimitedDocumentationCommentFormatsLikeFourSpaces` (updated) | FMT-TAB-001 | `AssertRuleResult` | red |
| `TabReplacementTests.InitializerElementBehindTabAndDelimitedDocumentationCommentFormatsLikeFourSpaces` (updated) | FMT-TAB-001 | `AssertRuleResult` | red |
| `TabReplacementTests.FormatNodeAlignsChainLinkBehindTabAndDelimitedDocumentationCommentInOnePass` (updated) | FMT-TAB-001 | node-level entry point | red |
| `TabReplacementTests.FormatNodeInDocumentAlignsChainLinkBehindTabAndDelimitedDocumentationCommentInOnePass` (updated) | FMT-TAB-001 | node-level entry point | red |
| `TrailingCommaDocumentationCommentTests.DocumentationCommentInFrontOfTheEnumTrailingCommaStaysBehindTheLastMemberInFrontOfACommentLine` (updated) | FMT-BLANK-011, FMT-DOC-014, FMT-STRUCT-019, FMT-PIPE-004 | `AssertRuleResult` | red |
| `TrailingCommaDocumentationCommentTests.DocumentationCommentInFrontOfTheArrayInitializerTrailingCommaStaysBehindTheLastElementInFrontOfACommentLine` (updated) | FMT-BLANK-011, FMT-DOC-014, FMT-STRUCT-020, FMT-PIPE-004 | `AssertRuleResult` | red |
| `TrailingCommaDocumentationCommentTests.DocumentationCommentInFrontOfTheCollectionInitializerTrailingCommaStaysBehindTheLastElementInFrontOfACommentLine` (updated) | FMT-BLANK-011, FMT-DOC-014, FMT-STRUCT-020, FMT-PIPE-004 | `AssertRuleResult` | red |
| `TrailingDocumentationCommentPreservationTests.MovesOnlyTheDocumentationCommentThatDocumentsTheSharedOwnerInOnePass` (updated) | FMT-DOC-003, FMT-DOC-002 | `AssertRuleResult` | red |
| `UsingDirectiveOrderingRewriterTests.SameGroupDirectiveBehindSingleLineDelimitedDocumentationCommentIsSplitBehindTheComment` (updated) | FMT-USING-006, FMT-USING-005 | `ApplyPhase` | red |
| `UsingDirectiveOrderingRewriterTests.CrossGroupDirectiveBehindMultiLineDelimitedDocumentationCommentIsSplitWithBlankLineBehindTheComment` (updated) | FMT-USING-006 | `ApplyPhase` | red |
| `UsingDirectiveOrderingTests.SameGroupDirectiveBehindMultiLineDelimitedDocumentationCommentIsNotSplit` (updated) | FMT-DOC-014, FMT-USING-005 | `AssertRuleResult` | red |
| `UsingDirectiveOrderingTests.SameGroupDirectiveBehindMultiLineDelimitedDocumentationCommentInDirectiveBearingBlockIsNotSplit` (updated) | FMT-DOC-014, FMT-USING-005 | `AssertRuleResult` | red |

### Scenarios

_N/A_ (behavior change).

### Not covered, and why

See *Whole run*.

### Commands

See *Whole run*, *Commands*; the classes are those of the table.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1533

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CommentBehindOpeningBraceTests.OneBlankLineStandsBetweenDocumentationCommentMovedOffTheBraceAndRegionDirective` (new) | FMT-BLANK-010, FMT-DOC-001, SHARED-BLANK-005 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsADeclarationTests.DelimitedCommentBehindATypesOpeningBraceStartsItsOwnLine` (new) | FMT-DOC-001 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsADeclarationTests.CommentInFrontOfARemovedSemicolonMovesToTheTypeBehindIt` (new) | FMT-DOC-001, FMT-DOC-015 | `AssertRuleResult` | green |
| `DocumentationCommentThatDocumentsADeclarationTests.CommentDetachedByAnOrdinaryCommentAndCommentInFrontOfANamespaceStay` (new) | FMT-DOC-001, FMT-DOC-003 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsADeclarationTests.EachDelimitedCommentBehindAnEarlierCommentStartsItsOwnLine` (new) | FMT-DOC-002 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsADeclarationTests.CommentBehindAnEarlierCommentStaysInFrontOfAUsingDirectiveAndAStatement` (new) | FMT-DOC-002, FMT-DOC-003 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsADeclarationTests.OpeningBraceEndsItsLineInFrontOfADocumentedMember` (new) | FMT-BREAK-003, FMT-DOC-001 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsADeclarationTests.CommentsBehindLeadingCommasOfAnEnumStartTheirOwnLines` (new) | FMT-BREAK-038, FMT-DOC-001 | `AssertRuleResult` | green |
| `DocumentationCommentThatDocumentsADeclarationTests.MovedCommentTakesTheColumnOfTheMemberWhileACommentOfABlockStays` (new) | FMT-INDENT-006 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsADeclarationTests.CommentBehindAnOrdinaryCommentBehindTheBraceStartsItsOwnLine` (new) | FMT-DOC-002, FMT-BREAK-003 | `AssertRuleResult` | green |
| `DocumentationCommentThatDocumentsADeclarationTests.EachOfThreeCommentsStartsItsOwnLine` (new) | FMT-DOC-002 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsADeclarationTests.CommentsInFrontOfADetachingCommentStayWhileTheOneBehindItMoves` (new) | FMT-DOC-002, FMT-DOC-003 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsADeclarationTests.OrdinaryCommentBehindTheCommentMovesWithIt` (new) | FMT-DOC-001 | `AssertRuleResult` | green |
| `DocumentationCommentThatDocumentsADeclarationTests.CommentBehindTheOpeningBraceOfEveryKindOfTypeStartsItsOwnLine` (new) | FMT-DOC-001, FMT-BREAK-003 | `AssertRuleResult` | red |
| `DocumentationCommentThatDocumentsADeclarationTests.CommentBehindAFieldStartsItsOwnLineInFrontOfEveryKindOfMember` (new) | FMT-DOC-001, FMT-BLANK-012 | `AssertRuleResult` | green |
| `CommentBehindOpeningBraceTests.NoBlankLineStandsBetweenCommentBehindBraceAndRegionDirective` (updated) | FMT-BLANK-007, SHARED-BLANK-005, SHARED-BLANK-010 | `AssertRuleResult` | green |
| `CommentBehindOpeningBraceTests.DelimitedDocumentationCommentMovedOffTheBraceKeepsTheBlankLineAboveTheRegionDirective` (updated) | FMT-DOC-001, FMT-BLANK-010, SHARED-BLANK-005 | `AssertRuleResult` | red |
| `CommentBehindOpeningBraceTests.BlankLineBelowSeveralCommentsBehindBraceIsRemoved` (updated) | FMT-DOC-014, FMT-BLANK-007, SHARED-BLANK-010 | `AssertRuleResult` | green |
| `CommentBehindOpeningBraceTests.NoBlankLineStandsBetweenCommentsBehindBraceAndOwnLineComment` (updated) | FMT-BLANK-007, SHARED-BLANK-010 | `AssertRuleResult` | green |
| `DelimitedDocumentationRelocationPhaseTests.StartsNewLineInFrontOfEachOfTwoDelimitedDocumentationComments` (updated) | FMT-DOC-002, FMT-DOC-001 | phase helper `AssertMoves`/`AssertUnchanged` | red |
| `DelimitedDocumentationRelocationPhaseTests.StartsNewLineInFrontOfDelimitedDocumentationEndingOpeningBraceLine` (updated) | FMT-DOC-001 | phase helper `AssertMoves`/`AssertUnchanged` | red |
| `DelimitedDocumentationRelocationPhaseTests.StartsNewLineInFrontOfDelimitedDocumentationBehindOpeningBraceWithCodeBehindIt` (updated) | FMT-DOC-001 | phase helper `AssertMoves`/`AssertUnchanged` | red |
| `DelimitedDocumentationRelocationPhaseTests.StartsNewLineInFrontOfDelimitedDocumentationBehindBlockCommentOnItsOwnLine` (updated) | FMT-DOC-002 | phase helper `AssertMoves`/`AssertUnchanged` | red |
| `DelimitedDocumentationRelocationPhaseTests.StartsNewLineInFrontOfDelimitedDocumentationBehindBannerCommentAtFileStart` (updated) | FMT-DOC-002 | phase helper `AssertMoves`/`AssertUnchanged` | red |
| `DelimitedDocumentationRelocationTests.MovesEachOfTwoDelimitedDocumentationCommentsAndKeepsTheFieldBehindTheSecond` (updated) | FMT-DOC-002 | `AssertRuleResult` | red |
| `DelimitedDocumentationRelocationTests.MovesEachOfTwoDelimitedDocumentationCommentsEndingFieldLine` (updated) | FMT-DOC-002 | `AssertRuleResult` | red |
| `DelimitedDocumentationRelocationTests.MovesDelimitedDocumentationEndingOpeningBraceLine` (updated) | FMT-BREAK-003, FMT-DOC-001 | `AssertRuleResult` | red |
| `DelimitedDocumentationRelocationTests.MovesDelimitedDocumentationBehindBlockCommentOnItsOwnLine` (updated) | FMT-DOC-002 | `AssertRuleResult` | red |
| `DelimitedDocumentationRelocationTests.MovesDelimitedDocumentationBehindBannerCommentAtFileStart` (updated) | FMT-DOC-002 | `AssertRuleResult` | red |
| `InlineDocumentationCommentIndentationTests.KeepsOpeningBraceColumnWhenDelimitedDocumentationBehindItStartsItsOwnLine` (updated) | FMT-INDENT-006 | `AssertRuleResult` | red |
| `LineStartIndentationTests.DelimitedDocumentationBehindOpeningBraceTakesTheColumnOfTheMember` (updated) | FMT-INDENT-006 | `AssertRuleResult` | red |
| `RH5031RegionDirectivesShouldBePrecededByABlankLineFormatterTests.VerifyFormatterKeepsRegionDirectlyBelowCommentBehindBrace` (updated) | FMT-BLANK-013, SHARED-BLANK-005, SHARED-BLANK-010 | `VerifyFormatter` | green |
| `RH5204IndentationMustUseFourSpacesPerScopeLevelFormatterTests.VerifyDelimitedDocumentationBehindOpeningBraceMovesOntoALineOfItsOwn` (updated) | FMT-DOC-001 | `VerifyFormatter` | red |
| `TrailingDocumentationCommentPreservationTests.SplitsOwnLineBannerAndDelimitedDocumentationPair` (updated) | FMT-DOC-002 | `AssertRuleResult` | red |

### Scenarios

_N/A_ (behavior change).

### Not covered, and why

- `union` as a kind of type with a brace: no test parses the preview syntax here; the brace of a type is one decision for every kind (FMT-DOC-001), covered for `class`, `struct`, `interface`, `record`, `record struct`, and, with a region directive, `enum` and `namespace`.
- An extension block's brace with a documentation comment behind it: not added; SHARED-COMMENT-001 decides it as a type member and no spec example shows it.

### Commands

See *Whole run*, *Commands*; the classes are those of the table.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2111

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `DocumentationCommentThatDocumentsNothingLineBreakTests.CommentBehindAnOrderByCommaWrapsNothing` (new) | FMT-BREAK-075 | `AssertRuleResult` | red |
| `OrderByClauseLayoutTests.ADocumentationCommentBehindACommaDoesNotWrapTheClause` (updated) | FMT-BREAK-075 | `AssertRuleResult` | red |

The clause pairs themselves are rows of `DocumentationCommentOrdinaryTwinTests` (*query clause, one comment*, *query clauses*, *query clauses of every other kind*, *query clauses on several lines*, each for both forms, all red), and the issue's shape is method `Q` of `DocumentationCommentThatDocumentsNothingTests.CommentsStayOnTheirLineUnlessTheyDocumentADeclaration`; both stand under #962.

### Scenarios

_N/A_ (behavior change).

### Not covered, and why

_None._

### Commands

See *Whole run*, *Commands*; the classes are those of the table.

### Follow-up candidates

_None._

## Whole run

### How the expected values were derived

- New tests take input and output byte for byte from the examples of the specs; the others apply the requirement they are tagged with.
- FMT-DOC-014 defines the output by the ordinary comment in the same place. For the updated tests, each value was read from the requirement and compared with the unchanged formatter's output for the same code with `/*=` or `//=` in place of `/**` or `///` (same width). No value comes from a changed copy of the production code.
- `DocumentationCommentOrdinaryTwinTests` makes that comparison itself, over 72 positions for both forms. It first asserts that the input is supported, so a refused input cannot pass by staying unchanged. Eleven of its rows pass today.
- Where the specs state a difference from the ordinary comment (using directive that becomes the last one, comment in front of the closing brace of an accessor or accessor list, later `///` lines, `if`/`else` in an interpolation before C# 11), the tests are literal ones.

### Existing tests changed, and what decides the new value

Every one of these tests still exists; **no test was removed**. The diff of the first commit removes more lines than it adds because an output that is now the input needs no `expected` constant: `AssertRuleResult(input)` asserts equality with the input, which is the same strength as before. The number of assertion calls per class is unchanged. 102 tests:

| Class | Test before | Test now | Decided by |
|---|---|---|---|
| `RH5031RegionDirectivesShouldBePrecededByABlankLineFormatterTests` | `VerifyFormatterKeepsRegionDirectlyBelowCommentBehindBrace` | same name | FMT-BLANK-013, SHARED-BLANK-005, SHARED-BLANK-010 |
| `RH5204IndentationMustUseFourSpacesPerScopeLevelFormatterTests` | `VerifyOpeningBraceWithDelimitedDocumentationBehindItIsStable` | `VerifyDelimitedDocumentationBehindOpeningBraceMovesOntoALineOfItsOwn` | FMT-DOC-001 |
| `RH5601UseTabsCorrectlyFormatterTests` | `VerifyFormatterAlignsChainLinkBehindTabAndDelimitedDocumentationCommentInOnePass` | same name | FMT-TAB-001 |
| `CommentBehindOpeningBraceTests` | `NoBlankLineStandsBetweenCommentBehindBraceAndRegionDirective` | same name | FMT-BLANK-007, SHARED-BLANK-005, SHARED-BLANK-010 |
| `CommentBehindOpeningBraceTests` | `BlankLineBetweenDelimitedDocumentationCommentBehindBraceAndRegionDirectiveIsRemoved` | `DelimitedDocumentationCommentMovedOffTheBraceKeepsTheBlankLineAboveTheRegionDirective` | FMT-DOC-001, FMT-BLANK-010, SHARED-BLANK-005 |
| `CommentBehindOpeningBraceTests` | `BlankLineBelowOrdinaryCommentBehindDocumentationCommentIsRemoved` | `BlankLineBelowSeveralCommentsBehindBraceIsRemoved` | FMT-DOC-014, FMT-BLANK-007, SHARED-BLANK-010 |
| `CommentBehindOpeningBraceTests` | `NoBlankLineStandsBetweenCommentsBehindBraceAndOwnLineComment` | same name | FMT-BLANK-007, SHARED-BLANK-010 |
| `DelimitedDocumentationBeforeBlockStatementTests` | `SeparatesDelimitedDocumentationBeforeBlockStatementInOnePass` | `KeepsDelimitedDocumentationBehindStatementBeforeBlockStatement` | FMT-DOC-014 |
| `DelimitedDocumentationBeforeBlockStatementTests` | `SeparatesSingleLineDocumentationBeforeBlockStatementInOnePass` | `KeepsSingleLineDocumentationBehindStatementBeforeBlockStatement` | FMT-DOC-014 |
| `DelimitedDocumentationBeforeBlockStatementTests` | `SeparatesDelimitedDocumentationBeforeBlockStatementInSwitchSectionInOnePass` | `KeepsDelimitedDocumentationBehindStatementBeforeBlockStatementInSwitchSection` | FMT-DOC-014 |
| `DelimitedDocumentationBeforeBlockStatementTests` | `SeparatesDelimitedDocumentationBeforeIfStatementInOnePass` | `KeepsDelimitedDocumentationBehindStatementBeforeIfStatement` | FMT-DOC-014 |
| `DelimitedDocumentationBeforeBlockStatementTests` | `SeparatesDelimitedDocumentationBeforeContainedBlockInOnePass` | `KeepsDelimitedDocumentationBehindIfHeaderBeforeContainedBlock` | FMT-DOC-014 |
| `DelimitedDocumentationBeforeBlockStatementTests` | `SeparatesDelimitedDocumentationBeforeMethodBodyInOnePass` | `KeepsDelimitedDocumentationBehindMethodSignatureBeforeBody` | FMT-DOC-014 |
| `DelimitedDocumentationBeforeBlockStatementTests` | `SeparatesMultiLineDelimitedDocumentationBeforeBlockStatementInOnePass` | `KeepsMultiLineDelimitedDocumentationBehindStatementBeforeBlockStatement` | FMT-DOC-014 |
| `DelimitedDocumentationBeforeBlockStatementTests` | `SeparatesDelimitedDocumentationGluedToBlockStatementInOnePass` | `KeepsDelimitedDocumentationBehindStatementAndMovesTheBraceBehindIt` | FMT-DOC-014 |
| `DelimitedDocumentationBeforeBlockStatementTests` | `SeparatesDelimitedDocumentationBeforeAccessorListInOnePass` | `KeepsDelimitedDocumentationBehindPropertyNameBeforeAccessorList` | FMT-DOC-014 |
| `DelimitedDocumentationBeforeBlockStatementTests` | `SeparatesDelimitedDocumentationBeforeObjectInitializerInOnePass` | `KeepsDelimitedDocumentationBehindObjectCreationBeforeInitializer` | FMT-DOC-014 |
| `DelimitedDocumentationBeforeBlockStatementTests` | `SeparatesDelimitedDocumentationAndGluedCommentBeforeBlockStatementInOnePass` | `KeepsDelimitedDocumentationAndBlockCommentBehindStatementAndMovesTheBraceBehindThem` | FMT-DOC-014 |
| `DelimitedDocumentationBeforeBlockStatementTests` | `SeparatesDelimitedDocumentationAndLineCommentBeforeBlockStatementInOnePass` | `KeepsDelimitedDocumentationAndLineCommentBehindStatementBeforeBlockStatement` | FMT-DOC-014 |
| `DelimitedDocumentationBlankLineConvergenceTests` | `SeparatesDelimitedDocumentationFromPrecedingStatementInOnePass` | `KeepsDelimitedDocumentationBehindPrecedingStatement` | FMT-DOC-014, FMT-BLANK-012 |
| `DelimitedDocumentationBlankLineConvergenceTests` | `SeparatesDelimitedDocumentationFromPrecedingUsingDirectiveInOnePass` | `KeepsDelimitedDocumentationBehindPrecedingUsingDirective` | FMT-DOC-014, FMT-BLANK-012 |
| `DelimitedDocumentationBlankLineConvergenceTests` | `SeparatesDelimitedDocumentationFromPrecedingParameterInOnePass` | `KeepsDelimitedDocumentationBehindPrecedingParameter` | FMT-DOC-014, FMT-BLANK-012 |
| `DelimitedDocumentationBlankLineConvergenceTests` | `SeparatesDelimitedDocumentationFromPrecedingArgumentInOnePass` | `KeepsDelimitedDocumentationBehindPrecedingArgument` | FMT-DOC-014, FMT-BLANK-012 |
| `DelimitedDocumentationBlankLineConvergenceTests` | `SeparatesDelimitedDocumentationFromPrecedingCollectionElementInOnePass` | `KeepsDelimitedDocumentationBehindPrecedingCollectionElement` | FMT-DOC-014, FMT-BLANK-012 |
| `DelimitedDocumentationBlankLineConvergenceTests` | `SeparatesDelimitedDocumentationFromPrecedingSwitchSectionStatementInOnePass` | `KeepsDelimitedDocumentationBehindPrecedingSwitchSectionStatement` | FMT-DOC-014, FMT-BLANK-012 |
| `FirstCommentBehindOpeningTokenTests` | `DelimitedDocumentationCommentWrittenBehindOpeningParenthesisIsMovedWithoutBlankLine` | `DelimitedDocumentationCommentWrittenBehindOpeningParenthesisStaysThere` | FMT-DOC-003 |
| `DelimitedDocumentationInExpressionTests` | `MovesDelimitedDocumentationBehindNamedArgumentColon` | `KeepsDelimitedDocumentationBehindNamedArgumentColon` | FMT-DOC-014, FMT-DOC-003 |
| `DelimitedDocumentationRelocationTests` | `MovesFirstOfTwoDelimitedDocumentationCommentsAndKeepsSecondBehindIt` | `MovesEachOfTwoDelimitedDocumentationCommentsAndKeepsTheFieldBehindTheSecond` | FMT-DOC-002 |
| `DelimitedDocumentationRelocationTests` | `MovesFirstOfTwoDelimitedDocumentationCommentsEndingFieldLine` | `MovesEachOfTwoDelimitedDocumentationCommentsEndingFieldLine` | FMT-DOC-002 |
| `DelimitedDocumentationRelocationTests` | `KeepsDelimitedDocumentationEndingOpeningBraceLine` | `MovesDelimitedDocumentationEndingOpeningBraceLine` | FMT-BREAK-003, FMT-DOC-001 |
| `DelimitedDocumentationRelocationTests` | `CarriesDelimitedDocumentationWithCodeBehindOpeningBraceOfBlock` | `KeepsDelimitedDocumentationBehindOpeningBraceOfBlockAndMovesTheCode` | FMT-DOC-014, FMT-BREAK-003 |
| `DelimitedDocumentationRelocationTests` | `KeepsDelimitedDocumentationBehindBlockCommentOnItsOwnLine` | `MovesDelimitedDocumentationBehindBlockCommentOnItsOwnLine` | FMT-DOC-002 |
| `DelimitedDocumentationRelocationTests` | `KeepsDelimitedDocumentationBehindBannerCommentAtFileStart` | `MovesDelimitedDocumentationBehindBannerCommentAtFileStart` | FMT-DOC-002 |
| `DelimitedDocumentationRelocationTests` | `MovesDelimitedDocumentationWithStatementBehindCaseLabel` | `KeepsDelimitedDocumentationBehindCaseLabelBeforeStatement` | FMT-BREAK-035 |
| `DelimitedDocumentationRelocationTests` | `MovesDelimitedDocumentationBehindStatementBeforeNextStatement` | `KeepsDelimitedDocumentationBehindStatementBeforeNextStatement` | FMT-DOC-014, FMT-DOC-003 |
| `DelimitedDocumentationRelocationTests` | `MovesDelimitedDocumentationInsideArgumentList` | `KeepsDelimitedDocumentationInsideArgumentList` | FMT-DOC-014, FMT-DOC-003 |
| `DelimitedDocumentationRelocationTests` | `MovesDelimitedDocumentationBeforeElseClause` | `KeepsDelimitedDocumentationBehindIfBodyBeforeElseClause` | FMT-DOC-014, FMT-DOC-003 |
| `TrailingDocumentationCommentPreservationTests` | `PreservesOwnLineBannerAndDelimitedDocumentationPair` | `SplitsOwnLineBannerAndDelimitedDocumentationPair` | FMT-DOC-002 |
| `TrailingDocumentationCommentPreservationTests` | `MovesDocumentationCommentsSharingOneOwnerInOnePass` | `MovesOnlyTheDocumentationCommentThatDocumentsTheSharedOwnerInOnePass` | FMT-DOC-003, FMT-DOC-002 |
| `InlineDocumentationCommentIndentationTests` | `KeepsOpeningBraceColumnWithDelimitedDocumentationBehindIt` | `KeepsOpeningBraceColumnWhenDelimitedDocumentationBehindItStartsItsOwnLine` | FMT-INDENT-006 |
| `LineStartIndentationTests` | `DelimitedDocumentationBehindOpeningBraceStaysInPlace` | `DelimitedDocumentationBehindOpeningBraceTakesTheColumnOfTheMember` | FMT-INDENT-006 |
| `PrefixChainAnchorTests` | `PrefixAnchorBehindTabAndDelimitedDocumentationCommentAlignsInOnePass` | same name | SHARED-CHAIN-007 |
| `PrefixChainAnchorTests` | `FormatNodeAlignsPrefixAnchorBehindTabAndDelimitedDocumentationCommentInOnePass` | same name | SHARED-CHAIN-007 |
| `PrefixChainAnchorTests` | `FormatNodeInDocumentAlignsPrefixAnchorBehindTabAndDelimitedDocumentationCommentInOnePass` | same name | SHARED-CHAIN-007 |
| `StrandedDocumentationLineStartTests` | `StrayDocumentationCommentBeforeElseIsStillRelocated` | `StrayDocumentationCommentBeforeElseStaysBehindTheCode` | FMT-DOC-014, FMT-DOC-003 |
| `StrandedDocumentationLineStartTests` | `StrayDocumentationCommentBeforeCatchIsStillRelocated` | `StrayDocumentationCommentBeforeCatchStaysBehindTheCode` | FMT-DOC-014, FMT-DOC-003 |
| `StrandedDocumentationLineStartTests` | `StrayDocumentationCommentBeforeArgumentIsStillRelocated` | `StrayDocumentationCommentBeforeArgumentStaysBehindTheCode` | FMT-DOC-014, FMT-DOC-003 |
| `StrandedDocumentationLineStartTests` | `StrayDocumentationCommentBeforeSwitchLabelIsStillRelocated` | `StrayDocumentationCommentBeforeSwitchLabelStaysBehindTheCode` | FMT-DOC-014, FMT-DOC-003 |
| `StrandedDocumentationLineStartTests` | `StrayDocumentationCommentBeforeStatementIsStillRelocated` | `StrayDocumentationCommentBeforeStatementStaysBehindTheCode` | FMT-DOC-014, FMT-DOC-003 |
| `AttributedAccessorListInitializerTests` | `AttributedAccessorListStaysOnThePropertyLineWithADelimitedDocumentationCommentInFrontOfTheEqualsSign` | same name | FMT-BREAK-024 |
| `EmbeddedStatementLineBreakTests` | `DocumentationCommentInTheGapIsMovedByTheDocumentationPhaseWhenParsed` | `DocumentationCommentInTheGapStaysBehindTheHeaderWhenParsed` | FMT-BREAK-073 |
| `ExtensionBlockLayoutTests` | `ConstraintClauseBehindADelimitedDocumentationCommentStartsItsOwnLine` | same name | FMT-DOC-014, FMT-BREAK-023 |
| `HeaderElementLineStartTests` | `DelimitedDocumentationCommentInFrontOfAttributeListLeavesTheDirectivesLine` | `AttributeListBehindDelimitedDocumentationCommentLeavesTheDirectivesLine` | FMT-DOC-014, FMT-DOC-003, FMT-BREAK-064, FMT-PIPE-002 |
| `IndexerParameterListJoinTests` | `DocumentationCommentBehindTheOpeningBracketKeepsTheListSplit` | same name | FMT-DOC-014, FMT-BREAK-058 |
| `IndexerParameterListJoinTests` | `DocumentationCommentBehindACommaKeepsTheListSplit` | same name | FMT-DOC-014, FMT-BREAK-058 |
| `LeadingCommaDocumentationCommentTests` | `DelimitedDocumentationCommentBehindALeadingArgumentCommaLeadsTheArgument` | `DelimitedDocumentationCommentBehindALeadingArgumentCommaMovesWithTheComma` | FMT-DOC-014, FMT-BREAK-012 |
| `LeadingCommaDocumentationCommentTests` | `SingleLineDocumentationCommentBehindALeadingArgumentCommaLeadsTheArgument` | `SingleLineDocumentationCommentBehindALeadingArgumentCommaMovesWithTheComma` | FMT-DOC-014, FMT-BREAK-012 |
| `LeadingCommaDocumentationCommentTests` | `DelimitedDocumentationCommentBehindAnArgumentCommaIsPlacedAsForCommaLastCode` | same name | FMT-BREAK-012 |
| `LeadingCommaDocumentationCommentTests` | `DelimitedDocumentationCommentBehindALeadingInitializerCommaLeadsTheMember` | `DelimitedDocumentationCommentBehindALeadingInitializerCommaMovesWithTheComma` | FMT-DOC-014, FMT-BREAK-038 |
| `LeadingCommaDocumentationCommentTests` | `SingleLineDocumentationCommentBehindALeadingInitializerCommaLeadsTheMember` | `SingleLineDocumentationCommentBehindALeadingInitializerCommaMovesWithTheComma` | FMT-DOC-014, FMT-BREAK-038 |
| `LeadingCommaDocumentationCommentTests` | `DelimitedDocumentationCommentBehindAnInitializerCommaIsPlacedAsForCommaLastCode` | same name | FMT-BREAK-038 |
| `NonVerbatimInterpolationLineBreakTests` | `DocumentationCommentInFrontOfStatementInInterpolationIsBrokenInCSharp11` | `StatementBehindDocumentationCommentInInterpolationIsBrokenInCSharp11` | FMT-DOC-014, FMT-BREAK-044 |
| `NonVerbatimInterpolationLineBreakTests` | `IfBodyLedByDocumentationCommentInInterpolationIsBracedInCSharp11` | `IfBodyBehindDocumentationCommentInInterpolationIsBracedInCSharp11` | FMT-DOC-014, FMT-BREAK-044 |
| `NonVerbatimInterpolationLineBreakTests` | `NestedIfBodyFollowedByDocumentationCommentInInterpolationIsBracedInCSharp11` | same name | FMT-DOC-014, FMT-BREAK-044 |
| `OrderByClauseLayoutTests` | `SpecExampleADocumentationCommentBehindACommaWrapsTheClause` | `ADocumentationCommentBehindACommaDoesNotWrapTheClause` | FMT-BREAK-075 |
| `ParamAndTypevarListOnOtherOwnerPlacementTests` | `BlockDocumentationCommentBehindAParamListOnItsLineMovesInFrontOfTheMethod` | `BlockDocumentationCommentBehindAParamListOnItsLineStaysBehindTheList` | FMT-BREAK-027 |
| `ParameterAttributeJoinInsideListTests` | `DelimitedDocumentationCommentInTheGapKeepsOneParameterPerLine` | same name | FMT-DOC-014, FMT-BREAK-062 |
| `PatternAndComplexElementLayoutTests` | `WrappedComplexElementBehindAnInlineCommentGetsOneElementPerLine` | same name | FMT-DOC-014, FMT-BREAK-022 |
| `SwitchSectionBehindMultiLineCommentTests` | `LabelBehindTailOfDocumentationCommentBehindLabelStaysBehindTheComment` | `LabelBehindTailOfDocumentationCommentBehindLabelStartsTheNextLine` | FMT-BREAK-034, SHARED-COMMENT-012 |
| `SwitchSectionLineStartTests` | `DelimitedDocumentationCommentInFrontOfSectionStaysInFrontOfTheLabel` | `DelimitedDocumentationCommentBehindTheLastStatementOfASectionStaysThere` | FMT-BREAK-033 |
| `SwitchSectionLineStartTests` | `LabelsSharingALineAreStacked` | same name | FMT-BREAK-034 |
| `SwitchSectionLineStartTests` | `FirstStatementsStartTheirOwnLines` | same name | FMT-BREAK-035 |
| `SwitchSectionLineStartTests` | `DelimitedDocumentationCommentMovesWithFirstStatementAndLabel` | `DelimitedDocumentationCommentStaysBehindTheLabelInFrontOfAFirstStatementAndALabel` | FMT-BREAK-034, FMT-BREAK-035 |
| `SwitchSectionLineStartTests` | `CommentRunFromFirstDelimitedDocumentationCommentMovesWithLabel` | `CommentsBehindALabelStayOnItsLineInFrontOfAnotherLabel` | FMT-BREAK-033, FMT-BREAK-034 |
| `SwitchSectionLineStartTests` | `CommentRunFromFirstDelimitedDocumentationCommentMovesWithFirstStatement` | `CommentsBehindALabelStayOnItsLineInFrontOfAFirstStatement` | FMT-BREAK-033, FMT-BREAK-035 |
| `SwitchSectionLineStartTests` | `OrdinaryCommentStaysOnLabelLineWhileCommentsFromDocumentationCommentMove` | `OrdinaryAndDocumentationCommentsStayOnTheLabelLine` | FMT-BREAK-033, FMT-BREAK-034, FMT-BREAK-035 |
| `HorizontalSpacingRequirementTests` | `CommentOfTheRightTokenKeepsItsPlace` | same name | FMT-SPACE-014 |
| `LabelColonSpacingTests` | `DocumentationCommentThatAnotherPhaseMovesOffTheLabelsLineKeepsItsGap` | `DocumentationCommentBehindTheColonGetsOneSpaceOnEachSide` | FMT-SPACE-042 |
| `OpeningBracketCommentSpacingTests` | `DocumentationCommentBehindTheCommentStartsItsOwnLine` | `DocumentationCommentBehindTheCommentStaysBehindItWithOneSpace` | FMT-DOC-014, FMT-SPACE-045 |
| `RightCarriedDocumentationCommentSpacingTests` | `DoubleSpaceInFrontOfTheCommentIsKept` | `DoubleSpaceInFrontOfTheCommentIsCollapsed` | FMT-SPACE-014, FMT-SPACE-010 |
| `RightCarriedDocumentationCommentSpacingTests` | `WhitespaceBetweenTheCommentsOfBothTokensIsKept` | `WhitespaceBetweenTheCommentsOfBothTokensIsCollapsed` | FMT-SPACE-014, FMT-SPACE-013 |
| `TrailingCommaDocumentationCommentTests` | `DocumentationCommentInFrontOfTheEnumTrailingCommaStaysBehindTheLastMemberInFrontOfACommentLine` | same name | FMT-BLANK-011, FMT-DOC-014, FMT-STRUCT-019, FMT-PIPE-004 |
| `TrailingCommaDocumentationCommentTests` | `DocumentationCommentInFrontOfTheArrayInitializerTrailingCommaStaysBehindTheLastElementInFrontOfACommentLine` | same name | FMT-BLANK-011, FMT-DOC-014, FMT-STRUCT-020, FMT-PIPE-004 |
| `TrailingCommaDocumentationCommentTests` | `DocumentationCommentInFrontOfTheCollectionInitializerTrailingCommaStaysBehindTheLastElementInFrontOfACommentLine` | same name | FMT-BLANK-011, FMT-DOC-014, FMT-STRUCT-020, FMT-PIPE-004 |
| `TabReplacementTests` | `ChainLinkBehindTabAndDelimitedDocumentationCommentAlignsInOnePass` | same name | FMT-TAB-001, FMT-PIPE-004 |
| `TabReplacementTests` | `ChainLinkBehindRawStringBehindTabAndDelimitedDocumentationCommentAlignsInOnePass` | same name | FMT-TAB-001, FMT-PIPE-004 |
| `TabReplacementTests` | `ArgumentBehindTabAndDelimitedDocumentationCommentFormatsLikeFourSpaces` | same name | FMT-TAB-001 |
| `TabReplacementTests` | `InitializerElementBehindTabAndDelimitedDocumentationCommentFormatsLikeFourSpaces` | same name | FMT-TAB-001 |
| `TabReplacementTests` | `FormatNodeAlignsChainLinkBehindTabAndDelimitedDocumentationCommentInOnePass` | same name | FMT-TAB-001 |
| `TabReplacementTests` | `FormatNodeInDocumentAlignsChainLinkBehindTabAndDelimitedDocumentationCommentInOnePass` | same name | FMT-TAB-001 |
| `UsingDirectiveOrderingTests` | `SameGroupDirectiveBehindMultiLineDelimitedDocumentationCommentKeepsTheCommentWithIt` | `SameGroupDirectiveBehindMultiLineDelimitedDocumentationCommentIsNotSplit` | FMT-DOC-014, FMT-USING-005 |
| `UsingDirectiveOrderingTests` | `SameGroupDirectiveBehindMultiLineDelimitedDocumentationCommentInDirectiveBearingBlockKeepsTheCommentWithIt` | `SameGroupDirectiveBehindMultiLineDelimitedDocumentationCommentInDirectiveBearingBlockIsNotSplit` | FMT-DOC-014, FMT-USING-005 |
| `DelimitedDocumentationRelocationPhaseTests` | `StartsNewLineOnlyInFrontOfFirstOfTwoDelimitedDocumentationComments` | `StartsNewLineInFrontOfEachOfTwoDelimitedDocumentationComments` | FMT-DOC-002, FMT-DOC-001 |
| `DelimitedDocumentationRelocationPhaseTests` | `StartsNewLineInFrontOfDelimitedDocumentationBehindStatement` | `KeepsDelimitedDocumentationBehindStatement` | FMT-DOC-003 |
| `DelimitedDocumentationRelocationPhaseTests` | `StartsNewLineInFrontOfDelimitedDocumentationBehindUsingDirective` | `KeepsDelimitedDocumentationBehindUsingDirective` | FMT-DOC-003 |
| `DelimitedDocumentationRelocationPhaseTests` | `KeepsDelimitedDocumentationEndingOpeningBraceLine` | `StartsNewLineInFrontOfDelimitedDocumentationEndingOpeningBraceLine` | FMT-DOC-001 |
| `DelimitedDocumentationRelocationPhaseTests` | `KeepsDelimitedDocumentationBehindOpeningBraceWithCodeBehindIt` | `StartsNewLineInFrontOfDelimitedDocumentationBehindOpeningBraceWithCodeBehindIt` | FMT-DOC-001 |
| `DelimitedDocumentationRelocationPhaseTests` | `KeepsDelimitedDocumentationBehindCaseLabel` | same name | FMT-DOC-003 |
| `DelimitedDocumentationRelocationPhaseTests` | `KeepsDelimitedDocumentationBehindBlockCommentOnItsOwnLine` | `StartsNewLineInFrontOfDelimitedDocumentationBehindBlockCommentOnItsOwnLine` | FMT-DOC-002 |
| `DelimitedDocumentationRelocationPhaseTests` | `KeepsDelimitedDocumentationBehindBannerCommentAtFileStart` | `StartsNewLineInFrontOfDelimitedDocumentationBehindBannerCommentAtFileStart` | FMT-DOC-002 |
| `UsingDirectiveOrderingRewriterTests` | `SameGroupDirectiveBehindSingleLineDelimitedDocumentationCommentIsSplit` | `SameGroupDirectiveBehindSingleLineDelimitedDocumentationCommentIsSplitBehindTheComment` | FMT-USING-006, FMT-USING-005 |
| `UsingDirectiveOrderingRewriterTests` | `CrossGroupDirectiveBehindMultiLineDelimitedDocumentationCommentIsSplitWithBlankLine` | `CrossGroupDirectiveBehindMultiLineDelimitedDocumentationCommentIsSplitWithBlankLineBehindTheComment` | FMT-USING-006 |

Removed or changed beyond the expected value:

| What | Why it is obsolete, or where it went |
|---|---|
| Nine rows (`/** a */`, `/** a⏎ b */`, `/** a */ // b`) of `CommentBehindOpeningBraceTests.NoBlankLineStandsBetweenCommentBehindBraceAndRegionDirective` | Moved with their inputs into the new `OneBlankLineStandsBetweenDocumentationCommentMovedOffTheBraceAndRegionDirective`: the comments document the declaration below the region, so they leave the brace's line (FMT-DOC-001) and get the blank line above the region (FMT-BLANK-010, SHARED-BLANK-005) |
| Input `/** a */ // b` behind a type's brace in `BlankLineBelowSeveralCommentsBehindBraceIsRemoved`, `NoBlankLineStandsBetweenCommentsBehindBraceAndOwnLineComment`, and `VerifyFormatterKeepsRegionDirectlyBelowCommentBehindBrace` (RH5031) is now `/* a */ // b` | The old comment documents the member and no longer stays behind the brace (FMT-DOC-001); the tests are about comments that stay. FMT-BLANK-007's example has the same replacement |
| Comma-last row of `DelimitedDocumentationCommentBehindAnInitializerCommaIsPlacedAsForCommaLastCode`: the collection has a line break behind the comment | On one line, `[1, /** c */ 2]` now wraps nothing (FMT-DOC-014), so it is no counterpart of the comma-first text any more |
| Constant `expectedWithoutDocumentation` in `IndexerParameterListJoinTests` and the per-mode choice of the expected value | The output is the same in every documentation mode (FMT-DOC-014); all three modes are still asserted |
| Assertion that the using directive's line ends behind its `;` in `HeaderElementLineStartTests` | Now asserts that the line is `using System;/** c */` (FMT-DOC-003; no space is inserted, FMT-SPACE-014); every other assertion of the test stays |
| Tags `FMT-INDENT-006` (`DelimitedDocumentationRelocationTests`, `DelimitedDocumentationRelocationPhaseTests`), `FMT-BLANK-011` (`FirstCommentBehindOpeningTokenTests`), `FMT-INDENT-041` (`OrderByClauseLayoutTests`), `SHARED-BLANK-010` (one test of `CommentBehindOpeningBraceTests`) | The changed output no longer shows these requirements; each still has other tests (the architecture tests pass) |

Existing tests that hold such a comment and keep their value, for the implementer: the withhold guards for documentation comments (RH5104, RH5412, RH7501, RH5419), `BlankLineThatDirectiveNeedsTests` (SHARED-BLANK-011), `DeclarationClosingBraceSemicolonRemovalTests` (FMT-STRUCT-031), the C# 10 tests of `NonVerbatimInterpolationLineBreakTests` (FMT-BREAK-044), and the member targets of `ReihitsuFormatterNodeBlankLineTests` (FMT-PIPE-018). Not changed and not rerun here, except the last class, which is green apart from its new red test.

### Not covered, and why

- `/* c */ /** a */ /* d */` behind the using directive that becomes the last one: FMT-USING-006 decides where each comment goes; the test covers `/* c */ /** a */` and several documentation comments. The space left between `/* c */` and `/* d */` follows from FMT-SPACE rules for ordinary comments, so no separate test.
- The code fixes of the change doc's entry 12 other than RH3202, RH5403, RH5417, and RH7201: they lay out through the same formatter entry points; one fix per kind (expression body, block with kept parts, body brace, using sort) is covered.
- FMT-PIPE-026, FMT-PIPE-029: only their wording changed ("documents a declaration"), no output changes with them, so their existing tests stay as they are.
- RH5603 on a kept final line break: the output test `FinalLineBreakBehindASingleLineCommentIsRemoved` pins the text the rule asks for.
- A direct test of the shared predicates in `Reihitsu.Core`: which component decides is the implementer's choice; the outputs and diagnostics decide it here.
- The whole Analyzer and Formatter test projects were not run (role limit); CI covers them.

### Commands

Classes: `git diff --name-only aa03877 dfde12c -- tests`, one `FullyQualifiedName~.<Class>.` per file joined with `|`.

```shell
scripts/build.sh
scripts/test.sh --project formatter --no-build --filter "<formatter classes>"   # 1347 cases, 307 failed as expected
scripts/test.sh --project analyzer --no-build --filter "<analyzer classes>"     # 551 cases, 17 failed as expected
scripts/test.sh --project architecture --no-build                               # 367 passed
```

Every failure is in a test the tables mark red. All 17 analyzer failures were read one by one; the formatter failures are output mismatches, none an exception.

### Follow-up candidates

_None._
