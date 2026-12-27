Role: test implementer
Commit: 7396494
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the specs. Counted per data row, 196 new or changed tests: 124 fail, 72 pass (Analyzer 106/64, Formatter 17/4, cost 1/4).

## Tests

"fails" means at least one data row fails before the implementation. Rows that pass today in such a test: documentation mode `None` in the RH5404 test, the places in the RH5103 test that existed before, and the gaps in the RH6021 tests whose character next to the colon is already judged. The file names are those of the classes; `…` shortens the rule's name.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH8304…AnalyzerTests.SpecExampleATabInFrontOfALaterDocumentationLineWithholdsTheFix` | RH8304-004, SHARED-FIX-015 | `VerifyNoCodeFixIsOffered`, `VerifyCodeFixWithEndOfLine` | fails |
| `RH8304…AnalyzerTests.SpecExampleTheNewLineBelowADelimitedCommentEndStartsWithASpaceForTheTab` | RH8304-004, SHARED-FIX-016 | `VerifyCodeFixWithEndOfLine` | fails |
| `RH8305…AnalyzerTests.ATabInFrontOfALaterDocumentationLineWithholdsTheFix` | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | fails |
| `RH8307…AnalyzerTests.ATabInFrontOfALaterDocumentationLineWithholdsTheFix` | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | fails |
| `RH5601…FormatterTests.VerifyFormatterFixesTabInFrontOfALaterLineOfACommentBehindCodeThatDocumentsNothing` | RH5601-001, FMT-TAB-001, FMT-DOC-003 | `VerifyFormatter` | fails |
| `RH6005…FormatterTests.VerifyFormatterWritesOneSpaceForEveryReportedGap` | RH6005-001, FMT-SPACE-012 | `VerifyFormatter` | fails |
| `RH6021…FormatterTests.VerifyFormatterWritesOneSpaceForEveryReportedGap` | RH6021-001, FMT-SPACE-009 | `VerifyFormatter` | fails |
| `RH5103…OnOneLineTabTests.ATabWithholdsTheFixWhereTheConfigurationTurnsRH5601Off` | SHARED-FIX-015 | `Verify` | fails |
| `RH5103…OnOneLineTabTests.FixIsOfferedForATabRH5601DoesNotReport` | SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | passes |
| `RH5103…OnOneLineTabTests.NoFixIsOfferedForATabRH5601ReportsWhereverItStands` | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | fails |
| `RH5404…LinesAboveMembersTests.FixLaysOutADocumentationCommentAboveAMemberWhoseFirstMarkerDoesNotLineUp` | SHARED-FIX-013, FMT-PIPE-037 | `VerifyCodeFixWithEndOfLineAndDocumentationMode` | passes |
| `RH5404…LinesAboveMembersTests.NoFixIsOfferedForATabInFrontOfADocumentationCommentAboveAMember` | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | passes |
| `RH5404…LinesAboveMembersTests.NoFixIsOfferedForATabInFrontOfALaterDocumentationCommentLine` | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | fails |
| `RH5404…LinesAboveMembersTests.SpecExampleATabInFrontOfALaterLineOfADelimitedCommentAboveAMemberStays` | SHARED-FIX-013, SHARED-FIX-015, FMT-PIPE-037 | `VerifyCodeFixWithEndOfLine` | passes |
| `RH5601…AnalyzerTests.ATabInFrontOfALaterDocumentationLineIsReportedWhereverTheCommentStands` | RH5601-001, RH5601-003 | `VerifyInEveryDocumentationMode` | fails |
| `RH5601…AnalyzerTests.ATabInFrontOfTextThatLooksLikeALaterDocumentationLineIsNotReported` | RH5601-002 | `VerifyInEveryDocumentationMode` | passes |
| `RH5601…AnalyzerTests.SpecExampleATabInFrontOfEveryLineOfADocumentationCommentIsReported` | RH5601-001, SHARED-DIAG-003 | `VerifyInEveryDocumentationMode` | fails |
| `RH5601…AnalyzerTests.SpecExampleTabsInLiteralsCommentsAndDisabledTextAreNotReported` | RH5601-002 | `VerifyInEveryDocumentationMode` | passes |
| `RH5601…AnalyzerTests.SpecExampleTheFixWritesFourSpacesForEachTabInFrontOfALaterDocumentationLine` | RH5601-001, RH5601-004 | `VerifyCodeFixInEveryDocumentationMode` | fails |
| `RH5601…AnalyzerTests.VerifyTabsInLiteralAndCommentTextAreNotReportedButTabsInHoleCodeAre` | SHARED-DIAG-003 | `Verify` | fails |
| `RH5601…AnalyzerTests.VerifyTabsInLiteralAndCommentTextAreNotReportedButTabsInHoleCodeAreWithCarriageReturnLineFeed` | SHARED-DIAG-003 | `Verify` | fails |
| `RH6004…AnalyzerTests.OtherDirectivesWithWhitespaceBehindTheHashAreReportedAndFixed` | RH6004-001, RH6004-004 | `VerifyEachCodeFixWithEndOfLine` | passes |
| `RH6004…AnalyzerTests.RegionDirectivesWithWhitespaceBehindTheHashAreNotReportedWhereverTheyStand` | RH6004-001, RH6004-002 | `Verify` | fails |
| `RH6004…AnalyzerTests.SpecExampleRegionDirectivesWithWhitespaceBehindTheHashAreNotReported` | RH6004-002 | `Verify` | fails |
| `RH6005…AnalyzerTests.AGapOfOtherWhitespaceIsReportedAndBecomesOneSpace` | RH6005-001, RH6005-004 | `VerifyCodeFixWithEndOfLine` | fails |
| `RH6005…AnalyzerTests.FixAllCorrectsTwoOperatorsOnOneLine` | RH6005-004, SHARED-FIX-002 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `RH6005…AnalyzerTests.SpecExampleATabWithholdsTheFixUntilItIsReplaced` | RH6005-001, RH6005-004, SHARED-FIX-015 | `VerifyNoCodeFixIsOffered`, `VerifyCodeFixWithEndOfLine` | fails |
| `RH6005…AnalyzerTests.SpecExampleEveryGapOtherThanOneSpaceIsReported` | RH6005-001, RH6005-003 | `Verify` | fails |
| `RH6005…AnalyzerTests.SpecExampleOneSpaceALineBreakACommentAndAReferenceAreNotReported` | RH6005-002 | `Verify` | passes |
| `RH6005…AnalyzerTests.SpecExampleTheFixLeavesExactlyOneSpace` | RH6005-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `RH6005…AnalyzerTests.TwoSpacesAreReportedAndFixedInEveryKindOfOperatorDeclaration` | RH6005-001, RH6005-004 | `Verify` | fails |
| `RH6005…AnalyzerTests.WhitespaceInFrontOfALineBreakIsNotReported` | RH6005-002 | `Verify` | passes |
| `RH6021…AnalyzerTests.AGapOtherThanOneSpaceIsReportedAndBecomesOneSpace` | RH6021-001, RH6021-004 | `VerifyCodeFixWithEndOfLine` | fails |
| `RH6021…AnalyzerTests.ATabAnywhereInAGapIsReportedAndWithholdsTheFix` | RH6021-001, RH6021-004, SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | fails |
| `RH6021…AnalyzerTests.OnlyTheSideWithoutTheCommentIsReportedForRepeatedSpaces` | RH6021-001, SHARED-SPACING-002, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| `RH6021…AnalyzerTests.SpecExampleATabWithholdsTheFixUntilItIsReplaced` | RH6021-001, RH6021-004, SHARED-FIX-015 | `VerifyNoCodeFixIsOffered`, `VerifyCodeFixWithEndOfLine` | fails |
| `RH6021…AnalyzerTests.SpecExampleOneSpaceALineBreakOrACommentOnEachSideIsNotReported` | RH6021-002 | `Verify` | passes |
| `RH6021…AnalyzerTests.SpecExampleRepeatedSpacesAndATabAwayFromTheColonAreReported` | RH6021-001, RH6021-003 | `Verify` | fails |
| `RH6021…AnalyzerTests.SpecExampleTheFixPutsOneSpaceOnEachReportedSide` | RH6021-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `RH6021…AnalyzerTests.TwoSpacesAreReportedAndFixedInEveryKindOfDeclaration` | RH6021-001, RH6021-004 | `Verify` | fails |
| `RH6021…AnalyzerTests.WhitespaceInFrontOfALineBreakIsNotReported` | RH6021-002 | `Verify` | passes |
| `RH7301…AnalyzerTests.WhitespaceAndLeadingDoubleSlashAreNotPartOfTheDescription` | SHARED-REGDESC-001 | `Verify` | passes |
| `RH7302…AnalyzerTests.ALowerCaseDescriptionBehindWhitespaceBehindTheHashIsReported` | RH7302-001, RH7302-003, SHARED-REGDESC-001, SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | passes |
| `RH7302…AnalyzerTests.SpecExampleOtherFirstCharactersBehindWhitespaceBehindTheHashAreNotReported` | RH7302-002, SHARED-REGDESC-001 | `Verify` | fails |
| `RH7302…AnalyzerTests.SpecExampleTheFixKeepsTheWhitespaceBehindTheHash` | RH7302-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `RH7302…AnalyzerTests.SpecExampleTheFixKeepsTheWhitespaceBehindTheHashOfTheEndRegion` | RH7302-005 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `RH7109…AnalyzerTests.ATabInFrontOfALaterDocumentationLineOfAMovingMemberWithholdsTheFix` | SHARED-FIX-007, SHARED-FIX-015 | `VerifyNoCodeFixIsOffered`, `VerifyCodeFixWithEndOfLine` | fails |
| `RH7109…AnalyzerTests.NoCodeFixWhenALeftShiftWouldCutALaterDocumentationLineOffAtColumnZero` | SHARED-ORDER-010, SHARED-FIX-007 | `VerifyNoCodeFixIsOffered` | passes |
| `TabReplacementTests.TabInFrontOfALaterLineOfACommentBehindCodeThatDocumentsNothingBecomesFourSpaces` | FMT-TAB-001, FMT-DOC-003, FMT-PIPE-004 | `AssertRuleResult` | fails |
| `TabReplacementTests.TabInFrontOfALaterLineOfADelimitedCommentBehindCodeIsKept` | FMT-TAB-003 | `AssertRuleResult` | passes |
| `TabReplacementTests.TabsInFrontOfALaterLineOfACommentThatDocumentsADeclarationTakeTheColumnOfTheDeclaration` | FMT-TAB-001 | `AssertRuleResult` | passes |
| `PhaseColumnOwnershipTests.TabInFrontOfALaterDocumentationLineIsReplacedByTheFirstPhase` | FMT-PIPE-019 | phase assertion | fails |
| `TabReplacementPhaseTests.TabInFrontOfALaterLineOfACommentBehindCodeBecomesFourSpaces` | FMT-TAB-001, FMT-TAB-003 | `AssertFirstPhaseResult` | fails |
| `TabReplacementPhaseTests.TabInFrontOfALaterLineOfADelimitedCommentIsKept` | FMT-TAB-003 | `AssertFirstPhaseResult` | passes |
| `TabReplacementPhaseTests.TabsInFrontOfALaterDocumentationLineBecomeFourSpacesEach` | FMT-TAB-001, FMT-TAB-003 | `AssertFirstPhaseResult` | fails |
| `TabReplacementPhaseWholeFileTests.KeepsALargeFileWhoseTabsAllStandInTextThatKeepsThem` | FMT-TAB-003 | phase assertion | passes |
| `TabReplacementPhaseWholeFileTests.ReplacesEveryTabInTheWhitespaceOfADetachedRoot` | FMT-TAB-001 | phase assertion | fails |
| `TabReplacementPhaseWholeFileTests.ReplacesEveryTabInTheWhitespaceOfTheCodeOfALargeFile` | FMT-TAB-001, FMT-TAB-003 | phase assertion | fails |
| `TabReplacementPhaseWholeFileTests.ReplacesTheTabsInFrontOfTheFirstTokenAndOnTheLastLineOfALargeFile` | FMT-TAB-001 | phase assertion | fails |
| `TabReplacementPhaseWholeFileTests.ReplacesTheTabsOfEveryOtherMemberAndKeepsTheWhitespaceOfTheMembersBetweenThem` | FMT-TAB-001 | phase assertion | fails |
| `ReportedTabCheckCostTests.RegisteringTheFixGrowsLinearlyWithTheTabsInComments` | FC-046 | `VerifyRegistrationGrowsLinearlyAsync` | passes |
| `ReportedTabCheckCostTests.RegisteringTheFixGrowsLinearlyWithTheTabsInTheLinesOfOneDocumentationComment` | FC-046 | `VerifyRegistrationGrowsLinearlyAsync` | passes |
| `ReportedTabCheckCostTests.ReportingTheTabsInFrontOfTheLinesOfOneDocumentationCommentGrowsLinearly` | FC-046 | `AssertAnalysisGrowsLinearlyAsync` | fails |
| `ReportedTabCheckCostTests.WithholdingTheFixGrowsLinearlyWithTheTabsInComments` | FC-046 | `VerifyRegistrationGrowsLinearlyAsync` | passes |
| `ReportedTabCheckCostTests.WithholdingTheFixGrowsLinearlyWithTheTabsInTheLinesOfOneDocumentationComment` | FC-046 | `VerifyRegistrationGrowsLinearlyAsync` | passes |

Every failure is a missing or extra diagnostic, an offered fix, or a kept or copied tab, as the spec diff describes; none is a compile error or an unrelated layout difference. The second halves of the "withholds the fix until it is replaced" tests do not run before the first half passes; the RH8304 and RH7109 halves were run apart with `scripts/apply-fix.sh` and give the expected text today.

### Existing tests changed

- RH8304, RH8305, RH8307: `VerifyFixKeepsATabInFrontOfALaterDocumentationLine` is replaced by a test that no fix is offered. RH8304's `VerifyFixKeepsATabInFrontOfADelimitedCommentEnd` is replaced by the SHARED-FIX-016 example.
- RH5404 lines-above-members: `FixIsOfferedForATabInFrontOfALaterLine…`, `FixWritesTheTabInFrontOfALaterLine…AsASpace`, and `NoFixIsOfferedForATabInFrontOfALaterDocumentationCommentLineThatIsNotParsed` are merged into `NoFixIsOfferedForATabInFrontOfALaterDocumentationCommentLine`; `SpecExampleATabInFrontOfALaterLine…CountsAsOneColumn` becomes the new SHARED-FIX-013 example. Two summaries that stated the old behavior are corrected.
- RH5103 tab tests: the row "Later documentation comment line" moves from the offered side to the withheld side.
- RH5601: the two tests of tabs in literal and comment text gain the later `///` line of the SHARED-DIAG-003 example.
- RH7109, **named by no handover**: two tests pinned a tab in front of a later `///` line of a moving member. The left-shift test uses a space instead and keeps its point; the right-shift test now pins the withheld fix and the shift with a space.
- `TabReplacementPhaseTests`, `PhaseColumnOwnershipTests`: as the handovers list them. `ObservedPipeline.FindTabsInCodeAndDirectiveWhitespace` now also finds tabs in front of a later `///`, so every test on it guards FMT-PIPE-019 for them.
- `TabReplacementPhaseWholeFileTests`, **named by no handover**: five tests expected a tab in front of continuation lines.

Left as they are: `IndentationTests.DocumentationCommentContinuationLineWithTabIsRealigned` (same final output) and the Core `DocumentationCommentUtilitiesTests` (helper level). No test quotes RH6005's old title.

## Scenarios (bug fix)

Not applicable: a behavior change.

## Not covered, and why

- Withheld fix per rule: `rg GetReportedTabs src` shows that every fix is withheld through one call in `ReihitsuCodeFixProviderBase`. RH5103, RH5404, RH7109, and RH8304, RH8305, RH8307 stand for the rest.
- SHARED-FIX-016 for RH8303: already pinned in `RH8303…AnalyzerTests`.
- RH7301's behavior does not change; one pair with whitespace behind `#` characterizes SHARED-REGDESC-001.
- RH6004 has no formatter parity test: a region directive with a gap behind `#` is now valid, and the formatter's placement of directives does not change.
- RH7302 has no formatter counterpart.
- Unsupported shapes (FC-038 to FC-043), Renamer (naming fixes), positional elements: the change declares, renames, and picks none.

## Commands

- `scripts/format.sh` over the changed files, then `scripts/build.sh`: 0 warnings, 0 errors
- `scripts/test.sh --project analyzer --filter` over the changed classes, RH7301, RH7302, RH7109, and `SpacingNextToComments`: 106 failed, 932 passed; every failure is in the table
- `scripts/test.sh --project formatter --filter` over `TabReplacement`, `PhaseColumnOwnership`, `PipelineInvariant`: 17 failed, 50 passed; every failure is in the table. One fixture (hole of a verbatim interpolated string) was not stable today and was corrected; it now fails on the tab
- `scripts/test.sh --project cost --filter "FullyQualifiedName~ReportedTabCheck"`: 1 failed (one diagnostic instead of 1000), 4 passed
- `scripts/test.sh --project architecture`: 368 passed; it ran before that one fixture string was corrected

## Follow-up candidates

_None._
