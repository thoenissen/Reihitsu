Role: test implementer
Commit: 3915c82eaca60aadb7d861039482d2e796b5bd48
Verdict: tests written

The work is from the issue's files (`00-lead.md`, `02` to `04`), the change doc, and the specs. The prompt carried copied background messages ("go with the recommended option for all five questions" and two answers about the line-break count). They were ignored as instructions; the answers I used are the ones `00-lead.md` records. No production code was changed, and no patched copy was built.

## Tests

71 new test methods, 40 changed ones (15 of them renamed, because the name stated the old behavior), 87 methods failing now (173 cases: 139 formatter, 34 analyzer). `Expected now` is what the test does before the implementation. A `pass` pins the other side of a boundary or a behavior that already holds.

Every failure was checked, most of them by comparing the expected and the actual text without line ends, the rest by reading. Each one differs from its expected text only in the whitespace at a line's end, in the characters of a line break, in the reported lines or the offered fix that follow from the new count, or in RH8402's comparison.

### New

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH8305SummaryElementMustSpanAtLeastThreeLinesAnalyzerTests.FixKeepsTheWhitespaceBehindTheEndTag` | FMT-PIPE-032, RH8305-003 | analyzer verifier | pass |
| `RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzerTests.WhitespaceAtTheEndOfAHeaderLineIsNotReported` | RH8402-002, RH8402-003 | `VerifySpecificationFile`, `VerifySpecificationFileFix` | fail |
| `RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzerTests.OtherTextOnAHeaderLineIsReportedAndReplacedByALineWithoutWhitespace` | RH8402-003, RH8402-005 | `VerifySpecificationFile`, `VerifySpecificationFileFix` | fail |
| `RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzerTests.FixWritesAConfiguredHeaderWithoutWhitespaceAtTheEndOfItsLines` | RH8402-002, RH8402-005 | `VerifySpecificationFile`, `VerifySpecificationFileFix` | fail |
| `RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzerTests.WhitespaceOfAPlaceholderValueAtTheEndOfAHeaderLineIsNotCompared` | RH8402-002 | `VerifySpecificationFile`, `VerifySpecificationFileFix` | fail |
| `RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzerTests.WhitespaceInsideAHeaderLineIsReported` | RH8402-003 | `VerifySpecificationFile`, `VerifySpecificationFileFix` | pass |
| `RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzerTests.FixRemovesTheWhitespaceAtTheEndOfTheCommentsInsideTheLambda` | FMT-CLEAN-012, SHARED-FIX-017 | analyzer verifier | fail |
| `RH5403StatementMustNotBeOnSingleLineLineEndingTests.LineBreaksInsideDisabledTextWithAVerbatimStringDoNotCountForTheLineEndingOfTheDocument` | FMT-PIPE-007, FMT-PIPE-043, SHARED-FIX-008 | analyzer verifier | pass |
| `RH5405BracesMustNotBeOmittedAnalyzerTests.NoFixIsOfferedWhereTheLineFeedsInsideACommentOutnumberTheCarriageReturnLineFeeds` | FMT-PIPE-007, SHARED-FIX-008 | `VerifyNoCodeFixIsOffered` | fail |
| `RH5604CodeMustNotContainMixedLineEndingsAnalyzerTests.LineBreaksInsideABlockCommentDecideThePredominantLineEnding` | RH5604-002, RH5604-005, RH5604-006 | analyzer verifier | fail |
| `RH5604CodeMustNotContainMixedLineEndingsAnalyzerTests.SingleForeignLineBreakInsideABlockCommentIsNotReported` | RH5604-006 | analyzer verifier | pass |
| `RH5604CodeMustNotContainMixedLineEndingsAnalyzerTests.LineBreaksInsideDisabledTextDecideThePredominantLineEnding` | RH5604-002, RH5604-005, RH5604-006 | analyzer verifier | fail |
| `RH5604CodeMustNotContainMixedLineEndingsAnalyzerTests.LineBreaksInsideDisabledTextWithAVerbatimStringDoNotCount` | FMT-PIPE-043, RH5604-006 | analyzer verifier | pass |
| `RH5604CodeMustNotContainMixedLineEndingsAnalyzerTests.FixKeepsTheLineBreaksInsideABlockCommentAndDisabledText` | RH5604-006 | analyzer verifier | pass |
| `FinalLineBreakTests.WhitespaceAtTheEndOfADocumentationCommentThatEndsTheFileIsRemoved` | FMT-CLEAN-006, FMT-CLEAN-012 | `AssertRuleResult` | fail |
| `ReihitsuFormatterLineEndingIndependenceTests.LineBreaksInsideCommentsAndDisabledTextGiveTheLayoutOfTheLineFeedCopy` | FMT-EOL-005, FMT-EOL-006, FMT-PIPE-020 | `AssertSameOutputAsCopy` | fail |
| `ReihitsuFormatterNodeTrailingLineEndTests.WhitespaceAtTheEndOfTheLinesOfADelimitedCommentBehindTheTargetIsRemoved` | FMT-CLEAN-012, FMT-PIPE-010 | `AssertFormatsExactly`, `AssertFormatsUnderEveryLineEnding` | fail |
| `ReihitsuFormatterNodeTrailingLineEndTests.WhitespaceAtTheEndOfACommentBehindATargetThatEndsTheDocumentIsRemoved` | FMT-CLEAN-012, FMT-PIPE-010 | `AssertFormatsExactly`, `AssertFormatsUnderEveryLineEnding` | fail |
| `ReihitsuFormatterNodeTrailingLineEndTests.DelimitedCommentBehindTheTargetWithCodeBehindItIsKeptAsItStands` | FMT-PIPE-010 | `AssertFormatsExactly`, `AssertFormatsUnderEveryLineEnding` | pass |
| `ReihitsuFormatterNodeTrailingLineEndTests.CommentBehindTheTargetInFrontOfADirectiveLineIsCleanedAndTheDirectiveIsKept` | FMT-CLEAN-012, FMT-PIPE-010 | `AssertFormatsExactly`, `AssertFormatsUnderEveryLineEnding` | fail |
| `ReihitsuFormatterNodeTrailingLineEndTests.CommentBehindASplitFieldLosesTheWhitespaceAtTheEndOfItsLines` | FMT-CLEAN-012, FMT-PIPE-010, FMT-PIPE-029 | `AssertFormatsExactly`, `AssertFormatsUnderEveryLineEnding` | fail |
| `RH5404ElementMustNotBeOnSingleLineCommentLineEndTests.FixCleansTheCommentsOfTheClassAndKeepsTheOneAboveItAndTheDisabledText` | FMT-CLEAN-012, FMT-PIPE-010, FMT-PIPE-018, FMT-PIPE-043, SHARED-FIX-017 | analyzer verifier | fail |
| `RH5404ElementMustNotBeOnSingleLineCommentLineEndTests.FixCleansTheCommentsInsideAndAboveAMemberItKeeps` | FMT-CLEAN-012, FMT-PIPE-035, FMT-PIPE-037 | analyzer verifier | fail |
| `RH5404ElementMustNotBeOnSingleLineCommentLineEndTests.FixIsOfferedWhereItRemovesTheWhitespaceAtTheEndOfACommentBehindCode` | SHARED-FIX-017 | analyzer verifier | fail |
| `RH5404ElementMustNotBeOnSingleLineCommentLineEndTests.FixIsOfferedWhereItRemovesTheWhitespaceAtTheEndOfALineInsideABlockCommentBehindCode` | SHARED-FIX-017 | analyzer verifier | fail |
| `RH5404ElementMustNotBeOnSingleLineCommentLineEndTests.FixIsOfferedWhereTwoCommentsDifferOnlyInTheWhitespaceAtTheirEnd` | SHARED-FIX-017 | analyzer verifier | fail |
| `RH5404ElementMustNotBeOnSingleLineCommentLineEndTests.NoFixIsOfferedForWhitespaceBehindABlockCommentBehindCode` | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | pass |
| `RH5404ElementMustNotBeOnSingleLineCommentLineEndTests.LineBreaksInsideACommentCountForTheLineEndingTheFixWrites` | FMT-EOL-005, FMT-PIPE-007, SHARED-FIX-008 | analyzer verifier | fail |
| `RH5404ElementMustNotBeOnSingleLineCommentLineEndTests.ForeignLineBreakInsideACommentOfTheClassGetsTheLineEndingOfTheDocument` | FMT-EOL-005, SHARED-FIX-008 | analyzer verifier | fail |
| `CommentLineEndWhitespaceTests.WhitespaceAtTheEndOfEveryLineOfEveryKindOfCommentIsRemoved` | FMT-CLEAN-012, FMT-DOC-006 | `AssertRuleResult` | fail |
| `CommentLineEndWhitespaceTests.WhitespaceIsRemovedWhereDocumentationCommentsAreReadAsOrdinaryOnes` | FMT-CLEAN-012 | `AssertRuleResult` | fail |
| `CommentLineEndWhitespaceTests.WhitespaceInsideALineOfACommentStaysAndWhitespaceAtItsEndIsRemoved` | FMT-CLEAN-004, FMT-CLEAN-012 | `AssertRuleResult` | fail |
| `CommentLineEndWhitespaceTests.WhitespaceIsRemovedWhereverInTheXmlADocumentationLineEnds` | FMT-CLEAN-012 | `AssertRuleResult` | fail |
| `CommentLineEndWhitespaceTests.WhitespaceAtTheEndOfEveryLineOfADelimitedDocumentationCommentIsRemoved` | FMT-CLEAN-012 | `AssertRuleResult` | fail |
| `CommentLineEndWhitespaceTests.WhitespaceAtTheEndOfABlockCommentsLinesIsRemovedWhereverTheCommentStands` | FMT-CLEAN-004, FMT-CLEAN-012 | `AssertRuleResult` | fail |
| `CommentLineEndWhitespaceTests.WhitespaceBehindTheSlashesOfACommentWithoutTextIsRemoved` | FMT-CLEAN-012 | `AssertRuleResult` | fail |
| `CommentLineEndWhitespaceTests.EveryWhitespaceCharacterAtTheEndOfACommentLineIsRemoved` | FMT-CLEAN-012 | `AssertRuleResult` | fail |
| `CommentLineEndWhitespaceTests.WhitespaceAtTheEndOfACommentThatEndsTheFileIsRemoved` | FMT-CLEAN-005, FMT-CLEAN-012 | `AssertRuleResult` | fail |
| `CommentLineEndWhitespaceTests.WhitespaceInABlockCommentThatEndsTheFileIsRemoved` | FMT-CLEAN-005, FMT-CLEAN-012 | `AssertRuleResult` | fail |
| `CommentLineEndWhitespaceTests.WhitespaceInADocumentationCommentThatDocumentsNothingIsRemoved` | FMT-CLEAN-012, FMT-DOC-003 | `AssertRuleResult` | fail |
| `CommentLineEndWhitespaceTests.LinesOfARebuiltDocumentationElementEndWithoutWhitespace` | FMT-CLEAN-012, FMT-DOC-011 | `AssertRuleResult` | fail |
| `CommentLineEndWhitespaceTests.SummaryWithoutContentGetsABareExteriorLine` | FMT-DOC-008 | `AssertRuleResult` | fail |
| `CommentLineEndWhitespaceTests.EveryPhaseInFrontOfTheCleanupPhaseKeepsTheWhitespace` | FMT-CLEAN-012, FMT-CLEAN-013 | `ObservedPipeline` | fail |
| `DisabledTextLineEndTests.WhitespaceAtTheEndOfEveryLineOfDisabledTextIsRemoved` | FMT-CLEAN-004, FMT-CLEAN-013 | `AssertRuleResult` | fail |
| `DisabledTextLineEndTests.DisabledTextOfNestedBranchesKeepsEverythingButTheWhitespaceAtTheEndOfItsLines` | FMT-CLEAN-013 | `AssertRuleResult` | fail |
| `DisabledTextLineEndTests.EveryWhitespaceCharacterAtTheEndOfALineOfDisabledTextIsRemoved` | FMT-CLEAN-013 | `AssertRuleResult` | fail |
| `DisabledTextLineEndTests.VerbatimStringInOneGroupKeepsTheDisabledTextOfEveryGroup` | FMT-CLEAN-012, FMT-PIPE-043 | `AssertRuleResult` | fail |
| `DisabledTextLineEndTests.VerbatimStringOnOneLineKeepsTheDisabledText` | FMT-PIPE-043 | `AssertRuleResult` | pass |
| `DisabledTextLineEndTests.VerbatimStringInActiveCodeDoesNotKeepTheDisabledText` | FMT-CLEAN-004, FMT-CLEAN-013, FMT-PIPE-043 | `AssertRuleResult` | fail |
| `DisabledTextLineEndTests.EveryOpeningOfAStringThatCanSpanLinesKeepsTheDisabledText` | FMT-PIPE-043 | `AssertRuleResult` | pass |
| `DisabledTextLineEndTests.OpeningOutsideDisabledTextDoesNotKeepIt` | FMT-CLEAN-013, FMT-PIPE-043 | `AssertRuleResult` | fail |
| `CommentLineEndCostTests.WhitespaceAtTheEndOfTheLinesIsRemovedAtLinearCost` | FMT-CLEAN-012, FMT-CLEAN-013 | `AssertLinearCost` | fail |
| `CommentLineEndCostTests.ForeignLineBreaksAreRewrittenAtLinearCost` | FMT-EOL-005, FMT-EOL-006 | `AssertLinearCost` | fail |
| `ReihitsuFormatterCommentLineEndingTests.ForeignLineBreaksInsideBlockCommentsBecomeTheFilesLineEnding` | FMT-EOL-005 | `AssertFormatted` (tree and document entry point) | fail |
| `ReihitsuFormatterCommentLineEndingTests.ForeignLineBreaksInsideDisabledTextBecomeTheFilesLineEnding` | FMT-EOL-006 | `AssertFormatted` (tree and document entry point) | fail |
| `ReihitsuFormatterCommentLineEndingTests.EveryTerminatorInsideACommentOrDisabledTextBecomesCarriageReturnLineFeedInACarriageReturnLineFeedFile` | FMT-EOL-005, FMT-EOL-006 | `AssertFormatted` (tree and document entry point) | fail |
| `ReihitsuFormatterCommentLineEndingTests.LineBreaksInsideDisabledTextWithAVerbatimStringStay` | FMT-EOL-005, FMT-PIPE-043 | `AssertFormatted` (tree and document entry point) | fail |
| `ReihitsuFormatterCommentLineEndingTests.LineBreaksInsideABlockCommentDecideTheFilesLineEnding` | FMT-EOL-005, FMT-PIPE-007 | `AssertFormatted` (tree and document entry point) | fail |
| `ReihitsuFormatterCommentLineEndingTests.SingleForeignLineBreakInsideABlockCommentDoesNotDecideTheFilesLineEnding` | FMT-EOL-005, FMT-PIPE-007 | `AssertFormatted` (tree and document entry point) | fail |
| `ReihitsuFormatterCommentLineEndingTests.LineBreaksInsideDisabledTextDecideTheFilesLineEnding` | FMT-EOL-006, FMT-PIPE-007 | `AssertFormatted` (tree and document entry point) | fail |
| `ReihitsuFormatterCommentLineEndingTests.LineBreaksInsideDisabledTextWithAVerbatimStringDoNotDecideTheFilesLineEnding` | FMT-PIPE-007, FMT-PIPE-043 | `AssertFormatted` (tree and document entry point) | pass |
| `ReihitsuFormatterCommentLineEndingTests.LineBreaksInsideAVerbatimStringDoNotDecideTheFilesLineEnding` | FMT-EOL-004, FMT-PIPE-007 | `AssertFormatted` (tree and document entry point) | pass |
| `ReihitsuFormatterCommentLineEndingTests.OnlyLineBreakOfAFileInsideABlockCommentIsItsLineEnding` | FMT-PIPE-004, FMT-PIPE-007 | `AssertFormatted` (tree and document entry point) | fail |
| `ReihitsuFormatterCommentLineEndingTests.LineBreakInsideTheOnlyCommentOfAOneLineFileStays` | FMT-PIPE-004, FMT-PIPE-007 | `AssertFormatted` (tree and document entry point) | pass |
| `ReihitsuFormatterNodeCommentLineEndTests.FormatNodeInDocumentAsyncCleansTheCommentsInsideTheTargetOnly` | FMT-CLEAN-012, FMT-PIPE-018, FMT-PIPE-043 | `AssertDocument`, `AssertExactDocument` | fail |
| `ReihitsuFormatterNodeCommentLineEndTests.FormatNodeInDocumentWithContextAsyncCleansTheCommentsInsideTheTargetOnly` | FMT-CLEAN-012, FMT-PIPE-018, FMT-PIPE-043 | `AssertDocument`, `AssertExactDocument` | fail |
| `ReihitsuFormatterNodeCommentLineEndTests.FormatDocumentAsyncCleansEveryCommentAndTheDisabledText` | FMT-CLEAN-012, FMT-CLEAN-013 | `AssertDocument`, `AssertExactDocument` | fail |
| `ReihitsuFormatterNodeCommentLineEndTests.FormatNodeCleansTheCommentsInsideTheTarget` | FMT-CLEAN-012, FMT-PIPE-043 | `AssertDocument`, `AssertExactDocument` | fail |
| `ReihitsuFormatterNodeCommentLineEndTests.LineBreaksInsideACommentOfTheTargetAreWrittenInTheDetectedLineEnding` | FMT-EOL-005, FMT-PIPE-043 | `AssertDocument`, `AssertExactDocument` | fail |
| `ReihitsuFormatterNodeCommentLineEndTests.LineBreaksInsideDisabledTextOutsideTheTargetDecideTheLineEndingOfTheTarget` | FMT-PIPE-007, FMT-PIPE-043 | `AssertDocument`, `AssertExactDocument` | fail |
| `RH5404ElementMustNotBeOnSingleLineCommentLineEndTests.FixAllCorrectsEveryDiagnostic` (inherited, new scenario) | none | `BatchCodeFixTestsBase` | fail |

### Changed

These pinned the old output. The old side of each moved to the new spec text; where disabled text has to stay, the fixture now holds an opening (`@"`), so the side "it is kept" is still covered.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH8305SummaryElementMustSpanAtLeastThreeLinesAnalyzerTests.VerifyEmptySingleLineSummaryIsDetectedAndFixed` | FMT-PIPE-032, RH8305-001, RH8305-003, RH8305-004 | analyzer verifier | fail |
| `RH5602CodeMustNotContainTrailingWhitespaceFormatterTests.VerifyFormatterRemovesWhitespaceAtTheEndOfDirectiveLines` | FMT-CLEAN-011, FMT-CLEAN-012, RH5602-001 | `VerifyFormatter` | fail |
| `RH5604CodeMustNotContainMixedLineEndingsFormatterTests.VerifyOnlyTheLiteralInteriorSurvivesNormalizationInAGenuinelyMixedFile` (was `VerifyExemptInteriorsSurviveNormalizationInAGenuinelyMixedFile`) | FMT-EOL-004, FMT-EOL-005, FMT-EOL-006 | both entry points, two passes | fail |
| `RH5403StatementMustNotBeOnSingleLineLineEndingTests.LineBreaksInsideDisabledTextCountForTheLineEndingOfTheDocument` (was `LineBreaksInsideDisabledTextDoNotCountForTheLineEndingOfTheDocument`) | FMT-PIPE-007, SHARED-FIX-008 | analyzer verifier | fail |
| `RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests.FixRemovesTheWhitespaceBehindABlockCommentAndAtTheEndOfACommentLineAboveAMember` (was `FixRemovesTheWhitespaceBehindABlockCommentAboveAMemberAndKeepsTheWhitespaceAtTheEndOfACommentLine`) | FMT-CLEAN-012, FMT-PIPE-037, RH5404-003 | analyzer verifier | fail |
| `RH5405BracesMustNotBeOmittedAnalyzerTests.FixKeepsTheLineFeedsInsideACommentAndWritesTheDocumentsCarriageReturnLineFeed` | SHARED-FIX-008 | analyzer verifier | pass |
| `RH5604CodeMustNotContainMixedLineEndingsAnalyzerTests.VerifyLineEndingsInsideMultiLineCommentsDoNotProduceDiagnostics` | RH5604-006 | analyzer verifier | pass |
| `RH5604CodeMustNotContainMixedLineEndingsAnalyzerTests.VerifyLineEndingsInsideDisabledTextDoNotProduceDiagnostics` | RH5604-006 | analyzer verifier | pass |
| `RH5604CodeMustNotContainMixedLineEndingsAnalyzerTests.VerifyLineEndingInsideMultiLineCommentStaysExemptWhenTheSameEndingIsReportedElsewhere` | RH5604-006 | analyzer verifier | pass |
| `RH5604CodeMustNotContainMixedLineEndingsAnalyzerTests.VerifyLineEndingInsideDisabledTextStaysExemptWhenTheSameEndingIsReportedElsewhere` | RH5604-006 | analyzer verifier | pass |
| `DirectiveLineEndWhitespaceTests.WhitespaceAtTheEndOfACommentIsRemovedOnADirectiveLineAndBehindCode` (was `WhitespaceAtTheEndOfACommentIsRemovedOnADirectiveLineOnly`) | FMT-CLEAN-011, FMT-CLEAN-012 | `AssertRuleResult` | fail |
| `DirectiveLineEndWhitespaceTests.WhitespaceBehindSkippedTextInactiveDirectivesAndDisabledTextIsRemoved` (was `WhitespaceBehindSkippedTextAndInactiveDirectivesIsRemovedAndDisabledTextKeepsIt`) | FMT-CLEAN-011, FMT-CLEAN-013 | `AssertRuleResult` | fail |
| `DirectiveLineEndWhitespaceTests.WhitespaceAtTheEndOfEveryInactiveDirectiveIsRemoved` | FMT-CLEAN-011, FMT-CLEAN-013 | `AssertRuleResult` | fail |
| `DirectiveLineEndWhitespaceTests.WhitespaceBehindEveryDirectiveOfNestedConditionalGroupsIsRemoved` | FMT-CLEAN-011, FMT-CLEAN-013 | `AssertRuleResult` | fail |
| `DirectiveLineEndWhitespaceTests.ByteOrderMarkDirectlyBehindAnIdentifierStaysInConditionsAndInactiveDirectives` | FMT-CLEAN-011 | `AssertRuleResult` | pass |
| `DirectiveLineEndWhitespaceTests.LinesThatOnlyLookLikeDirectivesFollowTheLiteralOrCommentThatHoldsThem` (was `LinesThatOnlyLookLikeDirectivesKeepTheirWhitespace`) | FMT-CLEAN-004, FMT-CLEAN-011, FMT-CLEAN-012 | `AssertRuleResult` | fail |
| `EndOfFileWhitespaceTests.SpacesAtTheEndOfASingleLineCommentThatEndsTheFileAreRemoved` (was `SpacesInsideASingleLineCommentThatEndsTheFileAreKept`) | FMT-CLEAN-004, FMT-CLEAN-005, FMT-CLEAN-012 | `AssertRuleResult` | fail |
| `EndOfFileWhitespaceTests.WhitespaceBehindAnEndIfThatEndsTheFileIsRemoved` | FMT-CLEAN-011, FMT-CLEAN-013 | `AssertRuleResult` | fail |
| `FinalLineBreakTests.FileThatEndsInADocumentationCommentEndsWithTheComment` | FMT-CLEAN-005, FMT-CLEAN-006, FMT-PIPE-004 | `AssertRuleResult` | pass |
| `FinalLineBreakTests.WhitespaceOnALastDocumentationLineWithoutContentIsRemoved` (was `WhitespaceOnALastDocumentationLineWithoutContentStays`) | FMT-CLEAN-006, FMT-CLEAN-012, FMT-PIPE-004 | `AssertRuleResult` | fail |
| `WhitespaceCleanupTests.TabsInsideCommentsLiteralsAndDisabledTextAreKept` (was `TabsAndSpacesInsideCommentsLiteralsAndDisabledTextAreKept`) | FMT-CLEAN-004, FMT-CLEAN-013, FMT-TAB-003 | `AssertRuleResult` | fail |
| `DocumentationCommentWithoutOwnEndTagTests.OneLineRemarksWithoutEndTagLosesOnlyTheWhiteSpaceAtItsEnd` (was `OneLineRemarksWithoutEndTagEndingInWhiteSpaceIsLeftAsWritten`) | FMT-CLEAN-012, FMT-DOC-013 | `AssertRuleResult` | fail |
| `CommentLineTerminatorIndentationTests.BlockCommentHoldingLineTerminatorTakesColumnOfFollowingCode` | FMT-EOL-005, FMT-INDENT-006 | `AssertFormats` | fail |
| `CommentLineTerminatorIndentationTests.OwnLineCommentAndBlockCommentHoldingLineTerminatorTakeColumnOfFollowingCode` | FMT-EOL-005, FMT-INDENT-006 | `AssertFormats` | fail |
| `CommentLineTerminatorIndentationTests.OwnLineCommentBeforeDisabledTextHoldingLineTerminatorTakesColumnOfFollowingCode` | FMT-EOL-006, FMT-INDENT-006 | `AssertFormats` | fail |
| `CommentLineTerminatorIndentationTests.OwnLineCommentBehindDisabledTextHoldingLineTerminatorTakesColumnOfFollowingCode` | FMT-EOL-006, FMT-INDENT-006 | `AssertFormats` | fail |
| `CommentLineTerminatorIndentationTests.CommentsBeforeClosingBraceWithBlockCommentHoldingLineTerminatorTakeStatementColumn` | FMT-EOL-005, FMT-INDENT-006 | `AssertFormats` | fail |
| `CommentLineTerminatorIndentationTests.BlockCommentInLoneCarriageReturnFileTakesColumnOfFollowingCode` | FMT-EOL-005, FMT-INDENT-006 | `AssertFormats` | fail |
| `CleanupPhaseWholeFileTests.KeepsDisabledTextAndLiteralsWhileCleaningTheCodeAroundThem` | FMT-CLEAN-001, FMT-CLEAN-004, FMT-PIPE-043 | `CleanupPhase` direct | pass |
| `DocumentationCommentRequirementTests.WhitespaceOnExteriorOnlyLineIsRemoved` (was `WhitespaceOnExteriorOnlyLineIsRemovedExceptASingleSpace`) | FMT-DOC-006 | `AssertRuleResult` | fail |
| `DocumentationElementTagLayoutTests.EmptySummaryBehindAStartTagThatSpansLinesGetsItsThreeLines` | FMT-DOC-008 | `AssertRuleResult` | fail |
| `DocumentationMovedLineIndentationTests.EmptyIndentedSummaryGetsAnEmptyLineWithoutIndentation` | FMT-DOC-008, FMT-DOC-019 | `AssertRuleResult` | fail |
| `LineEndingNormalizationPhaseTests.ExecuteReturnsItsInputWhenNoLineBreakDiffersFromTheDetectedLineEnding` | FMT-PIPE-043 | phase direct | pass |
| `PhaseLineEndingOwnershipTests.ForeignLineBreaksOfTheInputAreRewrittenBeforeEveryLaterPhase` | FMT-EOL-005, FMT-EOL-006, FMT-PIPE-019 | `ObservedPipeline` | fail |
| `PhaseLineEndingOwnershipTests.LineBreaksInsideLiteralsAndKeptDisabledTextKeepTheirCharacters` (was `LineBreaksInsideLiteralsCommentsAndDisabledTextKeepTheirCharacters`) | FMT-EOL-004, FMT-PIPE-019, FMT-PIPE-043 | `ObservedPipeline` | pass |
| `ReihitsuFormatterDocumentationElementTests.EmptyIndentedSummaryGetsAnEmptyLineWithoutIndentation` | FMT-PIPE-032 | `AssertLaysOut` | fail |
| `ReihitsuFormatterLineEndingIndependenceTests.KeptLineBreaksInsideLiteralsAndKeptDisabledTextAreTheSameInTheCopy` (was `KeptLineBreaksInsideLiteralsCommentsAndDisabledTextAreTheSameInTheCopy`) | FMT-PIPE-020, FMT-PIPE-043 | `AssertSameOutputAsCopy` | pass |
| `ReihitsuFormatterNodeDirectiveLineEndTests.FormatDocumentAsyncCleansEveryDirectiveLine` | FMT-CLEAN-011, FMT-CLEAN-013 | `AssertDocument` | fail |
| `ReihitsuFormatterNodeTrailingLineEndTests.LineBreakInsideACommentBehindTheTargetIsWrittenInTheDetectedLineEnding` (was `LineBreakInsideACommentBehindTheTargetKeepsItsCharacters`) | FMT-EOL-005, FMT-PIPE-010 | `AssertFormatsExactly`, `AssertFormatsUnderEveryLineEnding` | fail |
| `ReihitsuFormatterNodeTrailingLineEndTests.WhitespaceAtTheEndOfASingleLineCommentBehindTheTargetIsRemoved` (was `WhitespaceInsideASingleLineCommentBehindTheTargetStays`) | FMT-CLEAN-012, FMT-PIPE-010 | `AssertFormatsExactly`, `AssertFormatsUnderEveryLineEnding` | fail |

`Helpers/ObservedPipeline.FindForeignLineBreaks` now also reports a foreign line break inside a block comment, and one inside disabled text unless that text holds an opening. `PhaseLineEndingOwnershipTests` uses it.

### For the implementer

- `CleanupPhaseWholeFileTests`, `CommentLineEndCostTests`, and `CleanupPhaseDirectiveLineEndCostTests` call `CleanupPhase.Execute(node, token)`. If the phase gets another parameter, for example for the state FMT-PIPE-043 decides, adapt those calls to a whole-document run and change nothing they expect.
- `ObservedPipeline`, `SecondPassInput`, and `FormatterPass` build their `FormattingContext` with default values and mean a whole document.
- `RH5405…NoFixIsOfferedWhereTheLineFeedsInsideACommentOutnumberTheCarriageReturnLineFeeds` follows from FMT-PIPE-007 with SHARED-FIX-008: 13 `\n` in a comment against 7 `\r\n` outside make `\n` the document's line ending, so the fix that moves code as written is withheld.

## Scenarios (bug fix)

Not a bug fix.

## Not covered, and why

- **RH3004, RH3208, RH5111, RH5206, RH5301, RH5302, RH7101, RH5101, and RH5303 with whitespace in a comment.** The change doc names them as reaching the same node-level entry points. The entry points are tested directly, RH5404 covers the layout-only mode, and RH5205 the context path; one test per rule would repeat the same path.
- **A `/** */` comment behind a node-level target.** The compiler gives it to the next token, so it is outside the target's trailing trivia.
- **The using-directive fixes and the brace fixes.** They keep comments as written; the existing tests with whitespace in and behind a comment pin that and stay unchanged.
- **RH5602 and RH8301.** Unchanged by the specs; their existing tests pin that they report no whitespace inside a comment and accept a single space behind `///`.
- **CLI and Playground.** They format through the same whole-document entry points; no test there holds a line end this change touches.
- **The full Analyzer and Formatter projects.** Not run; only the classes with changed or new tests.

## Commands

- `scripts/build.sh`: succeeds without a warning.
- `scripts/format.sh --force <32 changed test files>`: the last run formats nothing.
- `scripts/test.sh --no-build --project formatter --filter <the changed and new classes>`: 477 cases, 139 fail as expected, 338 pass.
- `scripts/test.sh --no-build --project analyzer --filter <the changed and new classes>`: 564 cases, 34 fail as expected, 530 pass.
- `scripts/test.sh --no-build --project architecture`: 368 of 368 pass. The six requirement IDs that had no test before are covered.

## Follow-up candidates

- **Formatting a very long documentation comment, or very many comment lines in front of one token, costs the square of their number.** Found while measuring the whole pipeline, before this change: one file with a 20000-line `///` comment takes 4.45 s against 0.25 s for 50 files with 400 lines each, and 20000 `//` lines in front of one token take 9.7 s against 0.40 s. The cleanup phase is not the cause: alone, it takes milliseconds. It damages no user code. Corpus: no corpus hit; the longest run of comment lines in `src/` has 49 lines.
