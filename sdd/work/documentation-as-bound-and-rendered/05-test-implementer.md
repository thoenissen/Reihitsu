Role: test implementer
Commit: 319483c
Verdict: tests written

No production code changed. All tests are in `tests/Reihitsu.Analyzer.Test/Documentation/` unless a path is given. `VerifyRule` (`DocumentationRulesTestsBase`) runs every source under LF and CRLF.

Focused run of the changed and the neighbouring classes: 708 tests, 122 red, 586 green. Cost tests: 6 red, 1 green. Architecture tests: 368 green. Every red test fails on a difference in the reported diagnostics or, in the cost tests, on their number, as the change doc describes; none fails on a compiler error or AD0001.

## Tests

`red` is what the unchanged code gives; a row names the result of every rule it runs with, unless stated.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SummaryWithoutTextTests` (new) | | | |
| `VerifySpecificationExampleEverySummaryWithoutTextIsReported` | RH8030-001, RH8030-002 | `VerifyRule` | red |
| `VerifySpecificationExampleExplicitImplementationsAreChecked` | RH8030-001, SHARED-DOC-009, SHARED-DOC-025 | `VerifyRule` | RH8030 red; RH8020, RH8021 green |
| `VerifySummaryWithoutTextIsReportedAtEveryPosition` | RH8030-001 | `VerifyRule` | red |
| `VerifySummaryWithoutTextOnEveryKindOfExplicitImplementationIsReported` | RH8030-001, SHARED-DOC-009; FC-024 | `VerifyRule` | red |
| `VerifyPartsOfPartialMembersAreJudgedByTheirOwnComments` | RH8030-001; FC-024 | `VerifyRule` | red |
| `VerifySpecificationExampleIncludeThatBringsInSummaryWithoutTextIsReported` | RH8030-003 | `VerifyRule` | red |
| `VerifyIncludeElementIsReportedOnceAsAWhole` | RH8030-003, SHARED-DOC-024 | `VerifyRule` | red |
| `VerifyOnlyTheIncludeThatBringsInTheSummaryWithoutTextIsReported` | RH8030-003, RH8030-001 | `VerifyRule` | red |
| `VerifyIncludeIsReportedUnderTheConditionsOfAWrittenSummary` | RH8030-003 | `VerifyRule` | red |
| `VerifyIncludeOnUnionWhoseDocumentationHoldsParamElement` | RH8030-001, RH8030-003, SHARED-DOC-010 | `VerifyRule` | red |
| `VerifyIncludeIsReportedInParseMode` | RH8030-003, SHARED-DOC-008 | `VerifyRule` | red |
| `DocumentationTextTests` (new) | | | |
| `VerifySpecificationExampleSummariesWithoutText` | SHARED-DOC-010 | `VerifyRule` | red |
| `VerifySpecificationExampleSummariesWithText` | SHARED-DOC-010 | `VerifyRule` | green |
| `VerifySpecificationExampleIncludeCountsByWhatItBringsIn` | SHARED-DOC-010, SHARED-DOC-024 | `VerifyRule` | red |
| `VerifySpecificationExampleDescriptionsWithAndWithoutText` | SHARED-DOC-014 | `VerifyRule` | red |
| `VerifySummaryWithoutTextIsReported` (61 contents) | SHARED-DOC-010; FC-003, FC-023 | `VerifyRule` | 60 red; the blank green |
| `VerifySummaryWithTextIsNotReported` (45 contents) | SHARED-DOC-010; FC-003 | `VerifyRule` | green |
| `VerifyEveryRuleJudgesTextAlike` (RH8030, RH8031, RH8104, RH8106, RH8111) | SHARED-DOC-010, SHARED-DOC-014; FC-015, FC-016 | `VerifyRule` | red |
| `VerifyIncludedSummaryIsJudgedAsWrittenOne` (RH8030, RH8031) | SHARED-DOC-010, RH8030-003, RH8031-002; FC-015 | `VerifyRule` | red |
| `VerifyContentOfBlockDocumentationComments` | SHARED-DOC-010; FC-027 | `VerifyRule` | red |
| `VerifyIncludeInsideAnElementCountsByWhatItBringsIn` (five rules) | SHARED-DOC-010, SHARED-DOC-014, SHARED-DOC-024; FC-044 | `VerifyRule` | red |
| `VerifyIncludeOfMalformedFileBringsNoTextIn` | SHARED-DOC-010 | `VerifyRule` | red |
| `VerifyIncludeInsideAnElementNextToMalformedXmlIsJudged` | SHARED-DOC-010, SHARED-DOC-014, SHARED-DOC-025 | `VerifyRule` | red |
| `ExtensionDeclarationDocumentationTests` | | | |
| `VerifyIncludedLaterAndMergedSummariesCount` (changed: the row `uint`) | RH8031-001, RH8031-002, RH8031-003 | `VerifyRule` | red |
| `VerifyEmptySummaryCountsForEveryMergedDeclaration` (changed: the row `byte`; was `VerifyWrittenEmptySummaryCountsForEveryMergedDeclaration`) | RH8031-001, RH8031-002 | `VerifyRule` | red |
| `VerifySpecificationExampleEverySummaryWithoutTextIsReported` | RH8031-002, RH8031-003 | `VerifyRule` | red |
| `VerifySpecificationExampleIncludedSummariesWithoutTextAreReported` | RH8031-001, RH8031-002, RH8031-003 | `VerifyRule` | red |
| `VerifyIncludeElementIsReportedOnceAsAWhole` | RH8031-001, RH8031-002, RH8031-003 | `VerifyRule` | red |
| `VerifySummaryThatAnotherElementBringsInOnMergedDeclarations` | RH8031-001 | `VerifyRule` | red |
| `DocumentationTagNameTests` | | | |
| `VerifySpecificationExampleParameterElementsWithAnotherTagNameDocumentNothing` | SHARED-DOC-012, SHARED-DOC-024 | `VerifyRule` | red |
| `VerifyParameterElementsWithAnotherTagNameDocumentNothing` (RH8032, RH8033, RH8101, RH8108) | SHARED-DOC-012, SHARED-DOC-024 | `VerifyRule` | red |
| `VerifySpecificationExampleNameAttributeIsComparedExactly` | SHARED-DOC-012 | `VerifyRule` | green |
| `PartialMemberOpenDocumentationTests` | | | |
| `VerifySpecificationExampleOtherFormsOfNameAndTagAreJudgedAsInOnePart` (changed: `Close`, `Stop`) | SHARED-DOC-022 | `VerifyRule` | red |
| `VerifyParameterTagNameInOtherFormDoesNotCountForEitherPart` (changed: reported instead of not; was `...CountsForItsOwnPart`) | SHARED-DOC-012, SHARED-DOC-022 | `VerifyRule` | red |
| `RH8101ElementParametersMustBeDocumentedAnalyzerTests` | | | |
| `VerifySpecificationExampleArgumentListParameterIsNotReported` | RH8101-001 | `Verify`, LF and CRLF | red |
| `VerifyArgumentListParameterIsNotReportedOnConstructors` (`int @__arglist` stays reported) | RH8101-001; FC-003, FC-023 | `Verify`, LF and CRLF | red |
| `RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzerTests` | | | |
| `VerifySpecificationExampleMarkupInsideTheSummary` | RH8306-001 | `Verify`, LF and CRLF | red |
| `VerifyXmlCommentsAndProcessingInstructionsAreLeftOutAtEveryPosition` | RH8306-001 | `Verify`, LF and CRLF | red |
| `DocumentationTextAnalysisCostTests` (new, category `Cost`) | | | |
| `NestedElementsWithoutTextAreAnalyzedInLinearTime` (RH8030, depth 1000 and 8000) | FC-046 | `AnalysisCostVerifier` | red |
| `NestedElementsWithoutTextOnExtensionDeclarationAreAnalyzedInLinearTime` (RH8031, depth 250 and 2000) | FC-046 | `AnalysisCostVerifier` | red |
| `ManySummariesWithoutTextAreAnalyzedInLinearTime` (RH8030) | FC-046 | `AnalysisCostVerifier` | red |
| `ManyIncludeElementsOfOneDeclarationAreAnalyzedInLinearTime` (RH8030) | FC-046 | `AnalysisCostVerifier` | green |
| `ManyIncludeElementsOfOneSummaryAreAnalyzedInLinearTime` (RH8030) | FC-046 | `AnalysisCostVerifier` | red |
| `ManyDescriptionsWithIncludeElementAreAnalyzedInLinearTime` (RH8104) | FC-046 | `AnalysisCostVerifier` | red |
| `ManyDeclarationsWithIncludeElementAreAnalyzedInLinearTime` (RH8030) | FC-046 | `AnalysisCostVerifier` | red |
| `tests/Reihitsu.ArchitectureTests/General/CostTestCategoryTests.cs`, `CostCategoryHoldsExactlyTheSerialCostClasses` (changed: the new cost class is listed) | tool | - | green |

## What the compiler writes

Run on this head with a temporary test, now deleted; it printed `GetDocumentationCommentXml(expandIncludes: true)`:

- For `cref=""`, the compiler writes `cref="!:"`, in a written element and in an included one; for an unresolved `cref="Unknown"`, it writes `!:Unknown`.
- For an `<include>` whose file is missing, whose path has no match or is invalid, or that lacks an attribute, it writes an XML comment and the element, with its content. It does the same when the compilation has no resolver for included files, which is the case in the cost tests.
- White space, CDATA sections, XML comments, and processing instructions of an included file are kept as written. White space between tags decides `<see cref="string"> </see>`.
- `<INCLUDE ...></INCLUDE>` is expanded as `<include>` is.
- The compiler's own time for a deep nesting grows faster than linearly: a RH8031 measurement at depth 1000 and 8000 exceeds the bound of `AnalysisCostVerifier` on the unchanged code (ratio 28 to 37 under CRLF), so its base depth is 250 (ratio 8 to 10 on the unchanged code).

## Not covered, and why

- An included `<see cref=""/>`: SHARED-DOC-010 judges what the compiler writes, which is `cref="!:"`, while a written `<see cref=""/>` holds no character. The written one is tested for all five rules; the included one is left out of `VerifyIncludedSummaryIsJudgedAsWrittenOne`.
- An element whose only attribute is a namespace declaration, such as `<see xmlns:x="urn:x"/>`: no requirement says whether it is an attribute with a value that counts.
- An `<include>` in an element whose own XML is malformed, and a top-level `<include>` of a file that is not well-formed: SHARED-DOC-010, RH8030-003, and RH8031-002 leave them open.
- A deeply nested summary that also holds an `<include>`: no cost test, because the compiler's expansion walks the elements itself. Not run.
- Forms of the `name` attribute per rule: RH8032, RH8033, RH8101, and RH8108 reach one call site, `XmlDocumentationExpander.GetDescribedNames` (`rg -n "GetDescribedNames" src`), so the specification example runs with RH8101 alone. RH8108 is pinned by `VerifyNameAttributeInOtherFormDoesNotCountForEitherPart`.
- Pinned by existing tests: an empty summary in front of an ordinary comment (`VerifyWrittenElementsAreReadBehindTheSeparator`), white space and stars (`VerifyDiagnosticForSummaryOfUnicodeWhiteSpaceOnly`, `VerifyStarsOfBlockDocumentationComments`), malformed parts of a partial type (`PartialTypeDocumentationTests`), a parameter element in any casing on a union (`VerifyNoDiagnosticForUnionsWhoseParameterElementsAreWrittenInAnotherLetterCase`), several fields in one declaration (`VerifyDiagnosticForDeclarationOfSeveralFieldsOrEventsIsReportedOnce`), documentation mode `None` (`VerifyNoDiagnosticsWhenDocumentationModeIsNone` of each rule), and RH8102 to RH8104 on `<PARAM>` (`DocumentationTagNameTests`).
- A top-level `<Include>` that brings in a summary with text (follow-up candidate of `00-lead.md`): unchanged and not part of the run.
- Code-fix and formatter classes (FC-004 to FC-014, FC-018 to FC-022, FC-025, FC-026, FC-028 to FC-030, FC-036, FC-038 to FC-043, FC-045): no changed rule has a code fix, and neither the formatter nor a converted type is involved. FC-002 is covered by the "top level" and "in lower case" cells above. FC-031 and FC-032 concern the implementer and the validator.

Existing tests searched for each changed output (`rg` over `tests/` for the rule IDs, `<PARAM`/`<Param`/`xmlns`, empty markup, CDATA, XML comments, `__arglist`, `<include`, and empty summaries): the four tests marked `changed` above assert an output that changes; no other was found.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~SummaryWithoutTextTests|FullyQualifiedName~DocumentationTextTests|FullyQualifiedName~ExtensionDeclarationDocumentationTests|FullyQualifiedName~DocumentationTagNameTests|FullyQualifiedName~PartialMemberOpenDocumentationTests|FullyQualifiedName~RH8101|FullyQualifiedName~RH8306|FullyQualifiedName~RH8030|FullyQualifiedName~RH8031|FullyQualifiedName~RH8032|FullyQualifiedName~RH8033|FullyQualifiedName~RH8104|FullyQualifiedName~RH8106|FullyQualifiedName~RH8108|FullyQualifiedName~RH8111|FullyQualifiedName~MalformedDocumentationTests|FullyQualifiedName~PartialTypeDocumentationTests|FullyQualifiedName~DocumentingCommentRulesTests|FullyQualifiedName~LaterDocumentationCommentTests"
scripts/test.sh --project cost --filter "FullyQualifiedName~DocumentationTextAnalysisCostTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
