Role: test implementer
Commit: 5d85092dd24f8b677fc8220d405adc75d733e72f
Verdict: tests written

The expected values come from the specs and the change doc, for thoenissen/Reihitsu#1083. In the fixtures, `→` marks a tab; in the two row tables of `RH5601UseTabsCorrectlyFormatterTests`, `»` marks a tab that is layout and `→` one in a text.

## Tests

*Red* fails today on the difference the change makes; *green* pins behavior that must stay. Paths are under `tests/`; `A` is `Reihitsu.Analyzer.Test`, `F` is `Reihitsu.Formatter.Test`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| **A/Formatting/RH5601UseTabsCorrectlyDirectiveTests (new)** | | | |
| SpecExampleTabsInRegionNamesAndLabelsAreDetectedAndFixed (LF, CRLF) | RH5601-001, RH5601-004 | VerifyFixAllInOneIterationWithEndOfLine | green |
| SpecExampleOnlyTabsNextToATokenOfEveryOtherDirectiveAreReported | RH5601-001, RH5601-002 | VerifyInEveryDocumentationMode | red, 12 reported instead of 7 |
| SpecExampleTabsInTheTextOfDirectivesAreNotReported | RH5601-002 | VerifyInEveryDocumentationMode | red, 13 instead of 0 |
| TabsOfTheCodeAroundADirectiveWithATabInItsTextAreReported | RH5601-001, RH5601-002; FC-003 | VerifyInEveryDocumentationMode | red, 8 instead of 5 |
| TheFixKeepsTheTabsInTheTextOfADirective (LF, CRLF) | RH5601-001, RH5601-002, RH5601-004 | VerifyFixAllInOneIterationWithEndOfLine | red, 7 instead of 2 |
| TheFixReplacesOnlyATabDirectlyBehindTheMarkerOfAFileBasedProgramDirective (LF, CRLF) | RH5601-001, RH5601-002, RH5601-004 | VerifyFixAllInOneIterationWithEndOfLine | red, 6 instead of 2 |
| OnlyATabDirectlyBehindTheMarkerIsReportedAtTheTopOfAFileBasedProgram (LF, CRLF) | RH5601-001, RH5601-002 | Verify with the parser feature FileBasedProgram | red, 5 instead of 2 |
| FixAllCorrectsEveryDiagnostic (the RH5601-004 example) | RH5601-004, SHARED-FIX-001, SHARED-FIX-002 (the last two inherited) | FixAllScenario | red, 4 instead of 3 |
| **A/Formatter/Formatting/RH5601UseTabsCorrectlyFormatterTests** | | | |
| VerifyFormatterFixesTabsInRegionDescriptionsAndLabels | RH5601-001, FMT-TAB-002, FMT-REGION-002, FMT-REGION-004, FMT-REGION-008; FC-013 | VerifyFormatter | red, tabs kept |
| VerifyFormatterFixesTabsInRegionLinesThatArePartOfAStringInAnotherBuild | RH5601-001, FMT-TAB-002 | VerifyFormatter | red, tabs kept |
| VerifyFormatterKeepsTheTabsInTheTextOfOtherDirectivesAndTheyAreNotReported | RH5601-001, RH5601-002, FMT-TAB-002; FC-013 | VerifyFormatter | red, 10 instead of 5 |
| VerifyFormatterKeepsTheTabsInTheTextOfFileBasedProgramDirectivesAndTheyAreNotReported | RH5601-001, RH5601-002, FMT-TAB-002 | VerifyFormatter | red, 5 instead of 2 |
| VerifyThePreparationPhaseReplacesExactlyTheReportedTabsOfAnActiveDirective (19 rows) | RH5601-001, RH5601-002, FMT-TAB-002; FC-013, FC-015, FC-016, FC-020 | Verify and ObservedPipeline.RunTabReplacementPhase, LF and CRLF | red, but green for the row "End of a line behind a token" |
| VerifyThePreparationPhaseReplacesExactlyTheReportedTabsOfAnInactiveDirective (16 rows) | the same | the same | red, but green for the row "Several tabs behind the marker of a file-based program directive" |
| **A/Formatting/RH5103CodeMustNotContainMultipleStatementsOnOneLineTabTests** | | | |
| FixIsOfferedForATabRH5601DoesNotReport (10 new rows; the comment, #warning, and #line rows moved here from "withheld") | SHARED-FIX-015 | VerifyCodeFixWithEndOfLine | the 10 rows red, no fix offered |
| NoFixIsOfferedForATabRH5601ReportsWhereverItStands (9 new rows, 3 removed) | SHARED-FIX-015 | VerifyNoCodeFixIsOffered | green |
| SpecExampleTabsInCommentsAndInTheTextOfOtherDirectivesWithholdNothing (was SpecExampleATabInACommentOnNoDirectiveLineWithholdsNothing; the example grew) | SHARED-FIX-015 | VerifyCodeFixWithEndOfLine | red, no fix offered |
| SpecExampleATabInTheTextBehindARegionEndWithholdsTheFix (renamed only) | SHARED-FIX-015 | VerifyNoCodeFixIsOffered | green |
| **A/Formatting/RH5602CodeMustNotContainTrailingWhitespaceAnalyzerTests** | | | |
| VerifyTabAtTheEndOfTheTextOfADirectiveIsDetectedAndFixed (LF, CRLF) | RH5601-002, RH5602-001, SHARED-FIX-015 | VerifyFixAllInOneIterationWithEndOfLine | red, no fix offered |
| VerifyTabAtTheEndOfADirectiveLineRH5601ReportsWithholdsTheFix (3 rows) | RH5602-001, SHARED-FIX-015 | VerifyNoCodeFixIsOffered | green |
| **A/Base/ReportedTabCheckCostTests** (category Cost) | | | |
| RegisteringTheFixGrowsLinearlyWithTheTabsInTheTextOfDirectives | FC-046 | LinearCostVerifier | red, no fix offered |
| WithholdingTheFixGrowsLinearlyWithTheTabsInTheTextOfDirectives | FC-046 | LinearCostVerifier | green |
| ReportingTheTabsOfManyDirectivesGrowsLinearly | FC-046 | AnalysisCostVerifier | red, 2000 instead of 1000 |
| ReportingTheTabsOfOneLongDirectiveGrowsLinearly | FC-046 | AnalysisCostVerifier | red, 1001 instead of 1000 |
| **F/Unit/TabReplacement/TabReplacementPhaseTests** | | | |
| TabsInRegionTextAreReplacedAndTabInsideWarningMessageIsKept (was TabBetweenRegionKeywordAndDescriptionIsReplacedAndTabsInsideFreeTextAreKept) | FMT-TAB-002 | AssertFirstPhaseResult | red, tabs kept |
| TabAtTheEndOfRegionTextBecomesFourSpaces | FMT-TAB-002, FMT-PIPE-019 | AssertFirstPhaseResult | red, tabs kept |
| **F/Regression/TabReplacement/TabReplacementTests** | | | |
| TabInsideRegionDescriptionBecomesFourSpacesInBothDirectives (was TabInsideRegionDescriptionIsKeptInBothDirectives) | FMT-TAB-002, FMT-REGION-002, FMT-REGION-007, FMT-REGION-008 | AssertRuleResult | red, tabs kept |
| TabsInsideRegionDescriptionAreReplacedAndTabInsideWarningMessageIsKept (was TabsInsideRegionDescriptionAndWarningMessageAreKept) | FMT-TAB-002 | AssertRuleResult | red, tabs kept |
| TabAtTheEndOfRegionTextIsRemoved | FMT-TAB-002, FMT-REGION-004, FMT-REGION-007 | AssertRuleResult | green |
| TabsInEveryFormOfRegionTextBecomeFourSpacesEach | FMT-TAB-002, FMT-REGION-002, FMT-REGION-004, FMT-REGION-008 | AssertRuleResult | red, tabs kept |
| **F/Unit/Pipeline/PhaseColumnOwnershipTests** | | | |
| NoPhaseAfterTheFirstSeesATabInTheTextOfARegion | FMT-PIPE-019, FMT-TAB-002 | ObservedPipeline | red, four region lines with a tab reach the second phase |
| **F/Unit/ReihitsuFormatterNodeRegionTests** | | | |
| FormatNodeInDocumentAsyncReplacesTabsInsideRegionDescriptionAndEndRegionText (was FormatNodeInDocumentAsyncKeepsTabsInsideRegionDescriptionAndEndRegionText) | FMT-PIPE-028, FMT-TAB-002 | AssertNodeInDocument | red, tabs kept |

Test helper changed: `ObservedPipeline.FindTabsInCodeAndDirectiveWhitespace` now also finds a tab in the text of a `#region` or `#endregion`, as FMT-PIPE-019 states. The other tests that call it still pass.

How the fixtures were checked, on unchanged production code:

- With the reported-tab check of the two row tables taken out for one run, the preparation phase gave the expected text for all 33 rows without a region; only the two region rows failed. So the rows mark the tabs the formatter replaces today.
- With a space for each tab, every row of `FixIsOfferedForATabRH5601DoesNotReport`, the spec example, and the RH5602 test passed, so the red results come from the tab alone. These edits were reverted.
- With four spaces for each layout tab, the inputs of `TabsInEveryFormOfRegionTextBecomeFourSpacesEach` and `NoPhaseAfterTheFirstSeesATabInTheTextOfARegion` give exactly the expected output.

Counts today: Analyzer selection 61 failed and 206 passed; Formatter selection 7 failed and 101 passed; cost class 3 failed and 6 passed; architecture 368 passed.

## Scenarios (bug fix)

_N/A._ The lane is a behavior change.

## Not covered, and why

- **Existing tests left as they are, because their output does not change.** The tab rows of RH7303, RH7309, and RH7310; the `#pragma→warning` row of the RH5111 tab guard; `DirectiveLineEndWhitespaceTests` and `RegionLineFormTests`. All of them were run and pass.
- **The formatter's removal of a tab at the end of a comment, a message, skipped text, `#:`, and `#!` (FMT-CLEAN-011):** pinned by `DirectiveLineEndWhitespaceTests`. That the preparation phase keeps these tabs is pinned by the row tables above.
- **The formatter on an active `#:` or `#!`:** no caller found that reaches it; the CLI skips such a file as a whole. The analyzer case is tested.
- **`#line hidden`:** RH5601 reported no tab on that line in a fixture (0 diagnostics), so the row uses `#line default`. This is today's behavior and not part of the change.
- **The text behind a bare `#endregion` in a string of another build:** not pinned, because it is the open defect of the follow-up candidate in `03-skeptic.md`.
- **`reihitsu-format --check` and the Playground:** they show the formatter's output and have no code of their own for this.
- **The new sentence of `general-notes.md`:** no test reads the text; the spec checker compares it.
- **Fix All of the other fixes with a tab in a directive's text:** the fixes ask one shared check (`HoldsReportedTab` in `ReihitsuCodeFixProviderBase`), whose Fix All side `FixAllLeavesADocumentWithATabUnchanged` covers.
- **Cost of the preparation phase for many region directives:** the *Cost on the analyzer path* matrix does not cover the formatter, and no test measures it.
- **Failure classes that do not reach the change:** those about joined lines, moved tokens, renames, expression kinds, and unsupported shapes; the change moves no token and declares no shape.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5601UseTabsCorrectly|FullyQualifiedName~RH5103CodeMustNotContainMultipleStatementsOnOneLineTabTests|FullyQualifiedName~RH5602CodeMust"
scripts/test.sh --project formatter --filter "FullyQualifiedName~TabReplacement|FullyQualifiedName~ReihitsuFormatterNodeRegionTests|FullyQualifiedName~PhaseColumnOwnershipTests|FullyQualifiedName~ObservedPipelineTests|FullyQualifiedName~FormattingPipelineTests"
scripts/test.sh --project cost --filter "FullyQualifiedName~ReportedTabCheckCostTests"
scripts/test.sh --project architecture
```

The default run leaves the cost class out, so it has to be run on its own.

## Follow-up candidates

_None._

## Prompt

The prompt carried no intended fix, suspected cause, or hoped-for verdict.
