Role: test implementer
Commit: 4201f13a3a3e9e1d069c2e203161eef492237641
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Tests

`Expected now` is the observed result on production code without the change. Counts are failing data rows; rows not counted already pass today and guard behavior that stays. Two classes hold a test of the same name where RH8107 and RH8202 share the case; the count is for both together. Every failure of an analyzer or cost test is a missing, extra, or displaced diagnostic, and the two helper tests fail on their one assertion. None is a compiler error or an analyzer exception.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `XmlDocumentationExpanderTests.HasTagReturnsFalseForDirectFullElementInAnotherLetterCase` | none (unit test of a helper) | `Assert` | fails |
| `DocumentationElementRemovalRulesAnalysisCostTests.ReturnsElementsOfManyCommentsAreAnalyzedInLinearTime` | SHARED-DOC-026 | `AssertNodeAnalysisGrowsLinearlyAsync` | fails |
| `DocumentationTagNameTests.VerifySpecificationExampleElementsWithAnotherTagNameDocumentNothing` | SHARED-DOC-023 | `VerifyRule` | fails (5 rows) |
| `DocumentationTagNameTests.VerifySpecificationExampleNestedElementsInNamespaceDoNotCount` | SHARED-DOC-023 | `VerifyRule` | fails (3 rows) |
| `DocumentationTagNameTests.VerifySpecificationExampleParameterElementsInUpperCaseAreNotReported` | SHARED-DOC-023 | `VerifyRule` | fails (3 rows) |
| `DocumentationTagNameTests.VerifyEveryRuleComparesTagNamesExactly` | SHARED-DOC-023 | `VerifyRule` | fails (21 rows) |
| `DocumentationTagNameTests.VerifyEmptyNamespaceAndNameOfTheStartTagDecide` | SHARED-DOC-023 | `VerifyRule` | fails (2 rows) |
| `DocumentationTagNameTests.VerifyIncludedElementsWithAnotherTagNameDoNotCount` | SHARED-DOC-023, SHARED-DOC-007 | `VerifyRule` | fails (4 rows) |
| `DocumentingCommentRulesTests.VerifySpecificationExampleOnlyTheCommentsBehindTheLastSeparatorCount` | SHARED-DOC-004 | `VerifyRule` | fails (3 rows) |
| `DocumentingCommentRulesTests.VerifySpecificationExampleIncludedElementsCountOnlyWithTheExactTagName` | SHARED-DOC-007, SHARED-DOC-023 | `VerifyRule` | fails |
| `DocumentingCommentRulesTests.VerifyElementsOfIgnoredCommentAreNotReported` | SHARED-DOC-004 | `VerifyRule` | fails (4 rows) |
| `DocumentingCommentRulesTests.VerifyDocumentationOnlyInIgnoredCommentDoesNotCount` | SHARED-DOC-004, SHARED-DOC-005, SHARED-DOC-011, SHARED-DOC-012 | `VerifyRule` | fails (6 rows) |
| `DocumentingCommentRulesTests.VerifyParameterElementInIgnoredCommentLeavesNoUnionUnjudged` | SHARED-DOC-004, SHARED-DOC-019 | `VerifyRule` | fails |
| `DocumentingCommentRulesTests.VerifyWrittenElementsAreReadBehindTheSeparator` | SHARED-DOC-004 | `VerifyRule` | fails (11 rows) |
| `DocumentingCommentRulesTests.VerifyEverySeparatorMakesTheCommentInFrontOfItIgnored` | SHARED-DOC-004 | `VerifyRule` | fails (16 rows) |
| `DocumentingCommentRulesTests.VerifyPositionOfTheSeparatorDecidesWhichCommentsCount` | SHARED-DOC-004 | `VerifyRule` | fails (2 rows) |
| `ExtensionDeclarationDocumentationTests.VerifySpecificationExampleSummariesThatCountAndElementsThatDoNot` | RH8031-001, RH8031-003, SHARED-DOC-013 | `VerifyRule` | fails |
| `ExtensionDeclarationDocumentationTests.VerifyIncludedLaterAndMergedSummariesCount` | RH8031-001, RH8031-002, RH8031-003 | `VerifyRule` | fails |
| `ExtensionDeclarationDocumentationTests.VerifyOnlyTheMalformedMergedDeclarationIsReported` | SHARED-DOC-013, SHARED-DOC-024, RH8031-001 | `VerifyRule` | fails (2 rows) |
| `ExtensionDeclarationDocumentationTests.VerifyMergedDeclarationsAcrossFilesShareTheSummary` | RH8031-001, SHARED-DOC-013 | `VerifyRule` | fails (2 rows) |
| `ExtensionDeclarationDocumentationTests.VerifyOwnSummaryWithoutTextIsReportedOnTheElement` | RH8031-001, RH8031-002, RH8031-003 | `VerifyRule` | fails |
| `LaterDocumentationCommentTests.VerifySpecificationExampleElementsOfLaterCommentsAreChecked` | SHARED-DOC-026, SHARED-DOC-015 | `VerifyRule` | fails (8 rows) |
| `LaterDocumentationCommentTests.VerifyEveryRuleChecksTheElementsOfALaterComment` | SHARED-DOC-026 | `VerifyRule` | fails (11 rows) |
| `LaterDocumentationCommentTests.VerifyElementsAreCountedOnAcrossThreeComments` | SHARED-DOC-026, SHARED-DOC-015 | `VerifyRule` | fails (3 rows) |
| `MalformedDocumentationTests.VerifySpecificationExampleMalformedDocumentationDocumentsNothing` | SHARED-DOC-024 | `VerifyRule` | fails (5 rows) |
| `MalformedDocumentationTests.VerifyMalformedDocumentationForMembersOfEveryPosition` | SHARED-DOC-024, SHARED-DOC-011, SHARED-DOC-012 | `VerifyRule` | fails (6 rows) |
| `MalformedDocumentationTests.VerifyEveryFormOfMalformedXmlDiscardsTheDocumentation` | SHARED-DOC-024 | `VerifyRule` | fails (11 rows) |
| `MalformedDocumentationTests.VerifyWellFormedXmlNextToTheMalformedFormsIsKept` | SHARED-DOC-024 | `VerifyRule` | passes (guard) |
| `MalformedDocumentationTests.VerifyWrittenElementsOfMalformedDocumentationStayReported` | SHARED-DOC-024 | `VerifyRule` | fails (4 rows) |
| `PartialMemberDocumentationTests.VerifyPartsOfPartialTypeShareTheirDocumentation` | SHARED-DOC-025 | `VerifyRule` | passes (guard) |
| `PartialMemberDocumentationTests.VerifySpecificationExampleOrdinaryCommentBetweenDocumentationCommentsIsJudgedAsInOnePart` | SHARED-DOC-022 | `VerifyRule` | fails |
| `PartialMemberDocumentationTests.VerifyElementsInFrontOfSeparatorDoNotCountForEitherPart` | SHARED-DOC-022 | `VerifyRule` | fails |
| `PartialMemberInheritdocTests.VerifyInheritdocOfFirstCommentInFrontOfSeparatorIsNotReportedOnEitherPart` | RH8203-001, RH8203-004, SHARED-DOC-004 | `VerifyRule` | fails (6 rows) |
| `PartialMemberInheritdocTests.VerifyInheritdocBehindSeparatorIsReportedOnItsOwnPart` | RH8203-002, RH8203-004, SHARED-DOC-004 | `VerifyRule` | fails (18 rows) |
| `PartialMemberInheritdocTests.VerifyInheritdocInFrontOfSeparatorDoesNotChangeTheVerdictOnInheritdocBehindIt` | RH8203-004 | `VerifyRule` | fails |
| `PartialMemberInheritdocTests.VerifyImplementingPartOfConstructorIsJudgedAsInOnePart` | RH8203-004 | `VerifyRule` | fails (2 rows) |
| `PartialMemberInheritdocTests.VerifyInheritdocOfLaterCommentIsReportedOnNameOfImplementingPartOfConstructor` | RH8203-004 | `VerifyRule` | passes (guard) |
| `PartialMemberInheritdocTests.VerifyInheritdocWithTagNameInOtherFormIsNotReportedOnEitherPart` | RH8203-004, SHARED-DOC-023 | `VerifyRule` | fails (3 rows) |
| `PartialMemberOpenDocumentationTests.VerifySpecificationExampleMalformedXmlIsJudgedAsInOnePart` | SHARED-DOC-022 | `VerifyRule` | fails |
| `PartialMemberOpenDocumentationTests.VerifyElementsOfFirstCommentNextToMalformedXmlDoNotCountForEitherPart` | SHARED-DOC-022, SHARED-DOC-024 | `VerifyRule` | fails (8 rows) |
| `PartialMemberOpenDocumentationTests.VerifyParameterTagNameInOtherFormCountsForItsOwnPart` | SHARED-DOC-022 | `VerifyRule` | passes (guard) |
| `PartialMemberOpenDocumentationTests.VerifySummaryAndReturnsTagNameInOtherFormDoesNotCountForEitherPart` | SHARED-DOC-022, SHARED-DOC-023 | `VerifyRule` | fails (6 rows) |
| `PartialTypeDocumentationTests.VerifySpecificationExampleClassIsReportedOnceOnThePartToCorrect` | SHARED-DOC-025, RH8001-002 | `VerifyRule` | fails |
| `PartialTypeDocumentationTests.VerifySpecificationExampleDocumentationInGeneratedFileDoesNotCount` | SHARED-DOC-025, SHARED-DOC-002 | `VerifyRule` | fails (2 rows) |
| `PartialTypeDocumentationTests.VerifySpecificationExamplePartWithGeneratedCodeAttributeDoesNotCount` | SHARED-DOC-025 | `VerifyRule` | fails |
| `PartialTypeDocumentationTests.VerifySpecificationExampleTypeParameterIsReportedOnce` | SHARED-DOC-025, RH8108-001, RH8108-002 | `VerifyRule` | fails |
| `PartialTypeDocumentationTests.VerifySpecificationExampleModifiersOfEveryPartDecideTheGroup` | SHARED-DOC-002, SHARED-DOC-025 | `VerifyRule` | fails |
| `PartialTypeDocumentationTests.VerifyTwoPartsAreReportedOnce` | SHARED-DOC-025, SHARED-DOC-002 | `VerifyRule` | fails (5 rows) |
| `PartialTypeDocumentationTests.VerifyDocumentationInGeneratedFileBehindTheHandWrittenOneDoesNotCount` | SHARED-DOC-025, SHARED-DOC-002 | `VerifyRule` | fails (3 rows) |
| `PartialTypeDocumentationTests.VerifyDocumentationInGeneratedFileInFrontOfTheHandWrittenOneDoesNotCount` | SHARED-DOC-025, SHARED-DOC-002 | `VerifyRule` | fails (3 rows) |
| `PartialTypeDocumentationTests.VerifyDocumentationInFileNamedAsGeneratedDoesNotCount` | SHARED-DOC-025, SHARED-DOC-002 | `VerifyRule` | fails (2 rows) |
| `PartialTypeDocumentationTests.VerifyPartWithGeneratedCodeAttributeInEveryPosition` | SHARED-DOC-025, SHARED-DOC-002 | `VerifyRule` | fails (2 rows) |
| `PartialTypeDocumentationTests.VerifyEveryKindOfTypeInThreePartsIsReportedOnce` | SHARED-DOC-025, SHARED-DOC-002 | `VerifyRule` | fails (12 rows) |
| `PartialTypeDocumentationTests.VerifyTypeParametersOfThreePartsAreReportedOnce` | SHARED-DOC-025, RH8108-001, RH8108-002 | `VerifyRule` | fails |
| `PartialTypeDocumentationTests.VerifyPartsInTwoFilesAreJudgedTogether` | SHARED-DOC-025 | `VerifyRule` | fails (2 rows) |
| `PartialTypeDocumentationTests.VerifyIncludedDocumentationOfAnotherPartCounts` | SHARED-DOC-025, SHARED-DOC-007 | `VerifyRule` | passes (guard) |
| `PartialTypeDocumentationTests.VerifyPartsAreJudgedTogetherInParseMode` | SHARED-DOC-025 | `VerifyRule` | fails (2 rows) |
| `RH8001…Tests.VerifyDiagnosticForClassWithMalformedAmpersandInDocumentation` | SHARED-DOC-024 | `Verify` | fails |
| `RH8001…Tests.VerifyDiagnosticForClassWithUnclosedTagInDocumentation` | SHARED-DOC-024 | `Verify` | fails |
| `RH8002…Tests.VerifyUndocumentedPartWithoutAccessibilityOfPublicPartialClassIsNotReported` | SHARED-DOC-002, SHARED-DOC-025 | `Verify` | fails |
| `RH8013…Tests.VerifyDiagnosticForEnumMemberWithMalformedAmpersandInDocumentation` | SHARED-DOC-024 | `Verify` | fails |
| `RH8030…Tests.VerifySpecificationExampleOnlyTheSummaryThatCountsIsReported` | RH8030-001, SHARED-DOC-023, SHARED-DOC-024 | `Verify` | passes (guard) |
| `RH8032…Tests.VerifySpecificationExampleParametersAreCheckedOnlyWithoutInheritdoc` | RH8032-001, SHARED-DOC-011 | `Verify` | fails |
| `RH8105…Tests.VerifySpecificationExampleReportsMissingReturnValueDescriptions` | RH8105-001, RH8105-002, SHARED-DOC-009 | `Task` | fails |
| `RH8107…Tests.VerifyNoCodeFixForReturnsElementClosedByEndTagDifferingOnlyInCase` | SHARED-DOC-017, RH8107-007 | `VerifyNoCodeFixIsOffered` | passes (guard) |
| `RH8107…Tests.VerifySpecificationExampleReturnsElementsOfVoidMembersAreReported` | RH8107-001, SHARED-DOC-023 | `Verify` | fails (2 rows) |
| `RH8107…Tests.VerifyNoCodeFixWhenTheRemovalWouldPublishAnIgnoredComment` | SHARED-DOC-027, RH8107-006 | `VerifyNoCodeFixIsOffered` | fails (4 rows) |
| `RH8107…Tests.VerifyNoCodeFixWhenTheRemovalWouldLeaveAnOrdinaryCommentBetweenTwoComments` | SHARED-DOC-027, RH8107-006 | `VerifyNoCodeFixIsOffered` | fails (4 rows) |
| `RH8107…Tests.VerifyCodeFixWhenADocumentationCommentIsLeft` | SHARED-DOC-027, RH8107-006 | `Verify` | fails (4 rows) |
| `RH8107…Tests.VerifyNoCodeFixBehindDirectiveAndForElementsOfTwoComments` | SHARED-DOC-027 | `VerifyNoCodeFixIsOffered` | fails (2 rows) |
| `RH8107…Tests.VerifyCodeFixWhenTheDocumentingCommentsStayTheSame` | SHARED-DOC-027 | `Verify` | fails (2 rows) |
| `RH8107…Tests.VerifyFixAllKeepsElementsWhoseFixWouldPublishAnIgnoredComment` | SHARED-DOC-027 | `Verify` | fails (4 rows) |
| `RH8107…Tests.VerifyCodeFixRemovesTheElementOfALaterComment` | SHARED-DOC-026, RH8107-006 | `Verify` | fails (4 rows) |
| `RH8201…Tests.VerifySpecificationExampleOnlyTheInheritdocThatCountsIsAccepted` | RH8201-001, SHARED-DOC-004, SHARED-DOC-023, SHARED-DOC-026 | `Verify` | fails (2 rows) |
| `RH8201…Tests.VerifyFixReplacesTheCommentBehindTheOrdinaryComment` | RH8201-004, RH8201-005, SHARED-DOC-004 | `VerifyCodeFixWithEndOfLine` | fails (2 rows) |
| `RH8201…Tests.VerifyFixReplacesOnlyTheFirstOfTwoComments` | RH8201-004, RH8201-005 | `VerifyCodeFixWithEndOfLine` | passes (guard) |
| `RH8201…Tests.VerifyFixReplacesInheritdocInAnotherLetterCase` | RH8201-001, RH8201-005, SHARED-DOC-023 | `VerifyCodeFixWithEndOfLine` | fails (2 rows) |
| `RH8202…Tests.VerifyNoCodeFixForValueElementClosedByEndTagDifferingOnlyInCase` | SHARED-DOC-017, RH8202-004 | `VerifyNoCodeFixIsOffered` | passes (guard) |
| `RH8202…Tests.VerifyNoCodeFixWhenTheRemovalWouldPublishAnIgnoredComment` | SHARED-DOC-027, RH8202-003 | `VerifyNoCodeFixIsOffered` | fails (4 rows) |
| `RH8202…Tests.VerifyNoCodeFixWhenTheRemovalWouldLeaveAnOrdinaryCommentBetweenTwoComments` | SHARED-DOC-027, RH8202-003 | `VerifyNoCodeFixIsOffered` | fails (4 rows) |
| `RH8202…Tests.VerifyCodeFixWhenADocumentationCommentIsLeft` | SHARED-DOC-027, RH8202-003 | `Verify` | fails (4 rows) |
| `RH8202…Tests.VerifyFixAllKeepsElementsWhoseFixWouldPublishAnIgnoredComment` | SHARED-DOC-027 | `Verify` | fails (4 rows) |
| `RH8202…Tests.VerifyCodeFixRemovesTheElementOfALaterComment` | SHARED-DOC-026, RH8202-003 | `Verify` | fails (4 rows) |
| `RH8203…Tests.VerifySpecificationExampleOnlyTheInheritdocThatCountsIsReported` | RH8203-001, RH8203-002, SHARED-DOC-023, SHARED-DOC-024 | `Verify` | fails (2 rows) |
| `RH8204…Tests.VerifySpecificationExampleEveryFormOfTheTagNameIsReported` | RH8204-001 | `Verify` | passes (guard) |
| `RH8204…Tests.VerifySpecificationExampleElementsOfCommentsThatDocumentNothingAreNotReported` | RH8204-001 | `Verify` | fails (2 rows) |
| `RH8204…Tests.VerifyElementsOfMisplacedCommentsAreNotReported` | RH8204-001 | `Verify` | fails (2 rows) |
| `RH8305…Tests.VerifyOtherSummariesDoNotProduceDiagnostics` | RH8305-002, SHARED-DOC-023 | `Verify` | fails |
| `RH8305…Tests.VerifySummaryInMalformedCommentIsReported` | RH8305-001, SHARED-DOC-024 | `Verify` | passes (guard) |
| `RH8306…Tests.VerifySpecificationExampleSummaryInLaterCommentIsChecked` | RH8306-001, SHARED-DOC-023, SHARED-DOC-026 | `Verify` | fails (2 rows) |
| `RH8309…AnalysisCostTests.DocumentationCommentsInFrontOfOneDeclarationAreAnalyzedInLinearTime` | RH8309-003 | `AnalyzeAsync` | fails (2 rows) |
| `RH8309…Tests.VerifySpecificationExampleSortsFirstCommentAndKeepsLaterComment` | RH8309-004, RH8309-007 | `Verify` | fails |
| `RH8309…Tests.VerifySpecificationExampleSortsFirstCommentAndKeepsLaterCommentWithCarriageReturnLineFeed` | RH8309-007 | `Verify` | fails |
| `RH8309…Tests.VerifyTagNamesInAnotherFormAreNotInTheOrderInEitherCommentForm` | RH8309-001, SHARED-DOC-023 | `Verify` | fails (2 rows) |
| `RH8309…Tests.VerifyFixAllSortsTheFirstCommentAndLeavesTheLaterOneReported` | RH8309-003, RH8309-007 | `Verify` | fails (2 rows) |
| `RH8309…Tests.VerifySpecificationExampleReportsCommentsThatAreNotDetached` | RH8309-008 | `Verify` | passes (guard) |
| `RH8309…Tests.VerifySpecificationExampleElementOutOfOrderWithEarlierCommentIsReported` | RH8309-001, SHARED-DOC-023 | `Verify` | fails (2 rows) |
| `RH8309…Tests.VerifySpecificationExampleOneElementOfSeveralCommentsIsReported` | RH8309-003 | `Verify` | fails (2 rows) |
| `RH8309…Tests.VerifyOrderAcrossThreeCommentsIgnoredCommentsAndParts` | RH8309-001, RH8309-003, RH8309-008 | `Verify` | fails (2 rows) |
| `RH8309…Tests.VerifyNoCodeFixForElementOutOfOrderWithEarlierComment` | RH8309-007 | `VerifyNoCodeFixIsOffered` | fails (2 rows) |
| `RH8309…Tests.VerifyFixMovesElementInAnotherLetterCaseLikeACustomElement` | RH8309-009, SHARED-DOC-023 | `VerifyCodeFixWithEndOfLine` | fails (2 rows) |
| `RequiredSummaryOfEveryDeclarationKindTests.VerifyDocumentationThatDocumentsNothingIsReportedForEveryKind` | SHARED-DOC-004, SHARED-DOC-023, SHARED-DOC-024 | `VerifyRule` | fails (132 rows) |
| `RequiredSummaryOfEveryDeclarationKindTests.VerifyDocumentationThatCountsIsNotReportedForAnyKind` | SHARED-DOC-006, SHARED-DOC-024 | `VerifyRule` | fails |
| `XmlDocumentationElementOrderingUtilitiesTests.GetCanonicalElementRankReturnsUnknownRankForAnotherLetterCase` | none (unit test of a helper) | `Assert` | fails |

`DocumentationRulesTestsBase` is new. It holds `VerifyRule`, taken out of `PartialMemberDocumentationTestsBase`, and now finds the analyzer of any rule by its diagnostic ID. `VerifyRule` runs LF and CRLF.

### Existing tests changed

- RH8001 and RH8013, malformed XML (three tests): expected no diagnostic, now expect one; renamed to `VerifyDiagnosticFor…`.
- RH8002 `…PartOfPublicPartialClassIsReported`: now `…IsNotReported`.
- RH8107 and RH8202 `VerifyNoCodeFixFor…ClosedByEndTagDifferingOnlyInCase`: the start tag is now lower case and the end tag differs.
- RH8309: both specification examples and the Fix All test expect the later comment's element in the fixed state; the test of tag names in other forms expects no diagnostic and is renamed; the example of detached comments follows the spec; the cost test expects one diagnostic instead of one per comment.
- `PartialMemberDocumentationTests`, `PartialMemberOpenDocumentationTests`, `PartialMemberInheritdocTests`: marks and rows follow SHARED-DOC-004, -023, and -024; tests whose verdict turned are renamed, and the test of other tag names is split into parameter elements (still count) and summary/returns elements (do not).
- RH8032, RH8105, RH8305 specification examples: extended by the declarations the specs added.
- `XmlDocumentationElementOrderingUtilitiesTests` and `XmlDocumentationExpanderTests`: one test each asserted a comparison without regard to case and now asserts the exact one. Both call internal helpers. If the change removes or reshapes a helper, its test goes with it; that goes through the lead.

### Existing tests left

Checked and unchanged, because their output does not change: the RH8108 tests of partial types, the RH8035/RH8036/RH8108 union tests with `<Param>` in another case, RH8204 `<Placeholder>`, the RH8203 tests of later comments separated by blank lines, the existing RH8031 tests, and the RH8305 test of a detached comment.

## Not covered, and why

- **Cost of a type in many parts, and of many merged extension blocks.** I wrote these tests, measured them on today's analyzers, and removed them. With 250 and 2000 parts or blocks the ratio per analysis was 27 to 39 against a limit of 20, although today's rules handle each part alone, so the growth is most likely the compiler's own. Such a test would fail whatever the implementation does. **Nothing automated guards against a quadratic walk over parts or merged blocks; the auditor should read that code for it.** Cost over many joined comments is covered (RH8107, RH8309).
- RH8101 on the primary constructor of a partial type: SHARED-DOC-025 excludes it.
- RH8203 for `<inheritdoc>` in a later comment when the XML is malformed: unspecified.
- RH8030 with more than one documenting comment: RH8030-001 excludes it.
- RH8102–RH8111 on each kind of parameter list: the change does not reach how parameters are found.
- Formatter output: the change does not touch the formatter.

What stays unproven until the implementation exists: most new tests stop at their first difference, the diagnostics, so later assertions have not run. To reduce that risk I made two temporary checks, not committed. Today's RH8107 fix, applied by hand at each marked element, returns exactly the fixed source of the three "fix is offered" tests, under LF and CRLF. The compiler reports all 11 malformed forms as badly formed and none of the 8 well-formed counterparts. The RH8309 fix with `<Param>` and the RH8201 fixes behind an ordinary comment have no such check; their expected text comes from the requirements.

## Commands

All with `SQUAD_ROLE` and `REIHITSU_TIMING_LOG` set.

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Test.Documentation.|FullyQualifiedName~XmlDocumentationExpander"`: 419 failed, 2113 passed. The failures are the rows above.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~DocumentationElementRemovalRulesAnalysis|FullyQualifiedName~PrescribedOrderAnalysisCost"`: 3 failed, 4 passed.
- `scripts/test.sh --project core --filter "FullyQualifiedName~XmlDocumentationElementOrdering"`: 1 failed, 10 passed.
- `scripts/test.sh --project architecture`: 368 passed, `EveryRequirementOfAnEnforcedSpecIsCovered` included.

## Follow-up candidates

None.
