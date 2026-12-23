Role: test implementer
Commit: 7028bd9 (the tree the tests ran on; production code unchanged)
Verdict: tests written

All tests are in `tests/Reihitsu.Analyzer.Test/Documentation/RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzerTests.cs`. Helper everywhere: `Verify(source, …)` on `AnalyzerTestsBase<TAnalyzer>`. "red" gives the number of diagnostics expected / reported now; no failure output holds a compiler error. The prompt carried no intended fix or cause.

## thoenissen/Reihitsu#1349

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyIndexerSummaryIsCheckedLikeAPropertySummary` (spec example, message checked) | RH8306-001, RH8306-004 | `Verify` | red, 3 / 0 |
| `VerifyIndexerSummaryThatIsNarratingSentenceIsReported` | RH8306-001, RH8306-004 | `Verify` | red, 1 / 0 |
| `VerifyIndexerSummariesEndingLikeSentencesAreReported` (spec example, and `!` on `bool`) | RH8306-002 | `Verify` | red, 2 / 0 |
| `VerifyQuestionOnRefBooleanIndexerIsNotReported` | RH8306-002 | `Verify` | green |
| `VerifyQuestionOnDynamicIndexerIsReported` | RH8306-002 | `Verify` | red, 1 / 0 |
| `VerifyIndexerSummariesStartingWithNarratingVerbsAreReported` (spec example) | RH8306-003 | `Verify` | red, 1 / 0 |
| `VerifyIndexerSummaryIsReportedInEveryTypeWithBody` (class, struct, record, record struct, union) | RH8306-001; FC-027 | `Verify` | red, 1 / 0 each |
| `VerifyIndexerSummaryInNestedTypeIsReported` | RH8306-001; FC-027 | `Verify` | red, 2 / 0 |
| `VerifyIndexerSummaryInInterfaceIsReported` | RH8306-001; FC-027 | `Verify` | red, 1 / 0 |
| `VerifyReadOnlyIndexerSummaryInRefStructIsReported` | RH8306-001; FC-027 | `Verify` | red, 1 / 0 |
| `VerifyIndexerSummaryInExtensionBlockIsReported` | RH8306-001; FC-027 | `Verify` | red, 1 / 0 |
| `VerifyAbstractAndVirtualIndexerSummariesAreChecked` | RH8306-001, RH8306-002 | `Verify` | red, 1 / 0 |
| `VerifyIndexerSummaryInDelimitedCommentIsReported` | RH8306-001, RH8306-004 | `Verify` | red, 1 / 0 |
| `VerifyIndexerSummaryOverSeveralLinesIsReportedAsAWhole` | RH8306-004; FC-027 | `Verify` | red, 1 / 0 |
| `VerifyEverySentenceSummaryOfAnIndexerIsReported` (three summaries) | RH8306-001, RH8306-004 | `Verify` | red, 2 / 0 |
| `VerifyIndexerWithoutTopLevelSummaryTextIsNotReported` | RH8306-001; FC-003 | `Verify` | green |
| `VerifyInlineReferenceInIndexerSummaryCountsAsAWord` (explicit implementation) | RH8306-001; FC-024 | `Verify` | red, 1 / 0 |
| `VerifyNoDiagnosticForIndexerWhenDocumentationModeIsNone` | RH8306-001, SHARED-DOC-008 | `Verify` | green |

The three green tests hold trivially while indexers are not reported; they guard the change.

### Not covered, and why

- Each of the nine verbs on an indexer: `VerifyEveryNarratingVerbIsReported` pins the list on a property, and RH8306-003 has one list for both.
- Title, message against title, rule-page heading, README row: `AnalyzerPackageMetadataTests` and `AnalyzerResourcesTests` pin them.
- LF and CRLF apart: no layout is involved; the intake check and the skeptic saw no difference between them.
- Formatter, code fix, Fix All, idempotency, trivia in a gap: the rule has no code fix and nothing is rewritten.
- FC-031 (documentation comments of the analyzer that speak of a property only): not testable, for the auditor.

## thoenissen/Reihitsu#1710

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyPartialPropertyWithTwoSentenceSummariesIsReportedOnBothParts` (changed value, renamed from `…IsReportedOnceOnTheDefiningPart`) | RH8306-001, SHARED-DIAG-004 | `Verify` | red, 2 / 1 |
| `VerifyPartialPropertyWithImplementingPartFirstIsReportedOnBothParts` (changed value, renamed likewise) | RH8306-001, SHARED-DIAG-004 | `Verify` | red, 2 / 1 |
| `VerifyPartialPropertyWithSentenceSummaryOnTheImplementingPartIsReportedThere` (tag and comment changed) | RH8306-001, SHARED-DIAG-004 | `Verify` | green |
| `VerifyPartialPropertyWithSentenceSummaryOnTheDefiningPartIsReportedThere` (tag and comment changed) | RH8306-001, SHARED-DIAG-004 | `Verify` | green |
| `VerifyPartialPropertyWithGeneratedDefiningPartIsReportedOnTheImplementingPart` (tags and comment changed) | RH8306-001, SHARED-DIAG-001 | `Verify` | green |
| `VerifyPartialPropertyWithGeneratedImplementingPartIsReportedOnTheDefiningPart` (tags and comment changed) | RH8306-001, SHARED-DIAG-001 | `Verify` | green |
| `VerifyEverySentenceSummaryOfOnePropertyPartIsReported` (spec example) | RH8306-004, SHARED-DIAG-004 | `Verify` | red, 2 / 1 |
| `VerifyPartialPropertyInTwoFilesIsReportedOnBothParts` | RH8306-001, SHARED-DIAG-004; FC-024 | `Verify` | red, 2 / 1 |
| `VerifyPartialMembersAreReportedOnBothPartsInEveryPartialType` (struct, record, record struct, interface; a property and an indexer) | RH8306-001, SHARED-DIAG-004; FC-024 | `Verify` | red, 4 / 1 each |
| `VerifyQuestionOnBothPartsOfPartialBooleanMembersIsNotReported` | RH8306-001, RH8306-002 | `Verify` | green |
| `VerifyPartialIndexerWithTwoSentenceSummariesIsReportedOnBothParts` (spec example) | RH8306-001, SHARED-DIAG-004 | `Verify` | red, 2 / 0 |
| `VerifyPartialIndexerWithImplementingPartFirstIsReportedOnBothParts` | RH8306-001, SHARED-DIAG-004 | `Verify` | red, 2 / 0 |
| `VerifyPartialIndexerWithDifferentParameterNamesIsReportedOnBothParts` | RH8306-001, SHARED-DIAG-004 | `Verify` | red, 2 / 0 |
| `VerifyPartialIndexerWithSentenceSummaryOnTheImplementingPartIsReportedThere` | RH8306-001, SHARED-DIAG-004 | `Verify` | red, 1 / 0 |
| `VerifyPartialIndexerWithSentenceSummaryOnTheDefiningPartIsReportedThere` | RH8306-001, SHARED-DIAG-004 | `Verify` | red, 1 / 0 |
| `VerifyPartialIndexerWithNounPhraseSummariesIsNotReported` | RH8306-001 | `Verify` | green |
| `VerifyPartialIndexerWithOneUndocumentedPartIsReportedOnTheOther` | RH8306-001, SHARED-DIAG-004 | `Verify` | red, 1 / 0 |
| `VerifyEverySentenceSummaryOfOneIndexerPartIsReported` | RH8306-004, SHARED-DIAG-004 | `Verify` | red, 2 / 0 |
| `VerifyPartialIndexerWithGeneratedDefiningPartIsReportedOnTheImplementingPart` | RH8306-001, SHARED-DIAG-001 | `Verify` | red, 1 / 0 |
| `VerifyPartialIndexerWithGeneratedImplementingPartIsReportedOnTheDefiningPart` | RH8306-001, SHARED-DIAG-001 | `Verify` | red, 1 / 0 |

### Not covered, and why

- A partial property with two noun phrases: `VerifyPartialPropertyWithNounPhraseSummariesIsNotReported` pins it, unchanged.
- The SHARED-DIAG-004 example: `P` is the first test of the table, `Q` the third.
- A partial indexer in two files: the property test covers the file axis, and the two generated-part tests hold an indexer in two files.
- A partial property in an extension block: it does not compile (CS0751).
- No RH8306 test is tagged SHARED-DIAG-012 any more; the tests of other rules still cover it.

## Whole run

### Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8306Property"`: 36 failed, 45 passed, 81 in total. Every failure is a missing diagnostic, as the tables show.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed.
- `scripts/format.sh` on the test file: nothing to change.

### Output questions

_None._

### Follow-up candidates

_None._
