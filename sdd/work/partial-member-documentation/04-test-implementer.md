Role: test implementer
Commit: bef0109eadc9fd5dde885e1067a4929179bdfa77 (production code; the tests are in the commit that adds this file)
Verdict: tests written

One new class, `tests/Reihitsu.Analyzer.Test/Documentation/PartialMemberDocumentationTests.cs`: 26 methods, 62 rows, one row per rule. The `VerifyRule` helper of the class keeps only the marks of the row's rule and runs the verifier under LF and then CRLF, with `docs.xml` and a second source file where a test needs them. On the unchanged code 42 rows fail and 20 pass. No existing test was changed.

## Tests
Names without the leading `Verify`. Each row runs for the rules in brackets.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecificationExampleMethodPartsAreJudgedByTheirOwnElements` (RH8101, RH8105, RH8108) | SHARED-DOC-020, SHARED-DIAG-004, SHARED-DOC-011, SHARED-DOC-012, RH8101-001, RH8105-001, RH8108-001 | `VerifyRule` | fails |
| `SpecificationExampleIncludedElementsCountForTheirOwnPart` (RH8101, RH8105, RH8108) | SHARED-DOC-020, SHARED-DOC-012, RH8101-001, RH8105-001, RH8108-001 | `VerifyRule` | fails |
| `SpecificationExampleGeneratedFileWithImplementingPartDoesNotChangeTheDefiningPart` (RH8101) | SHARED-DOC-020, RH8101-001 | `VerifyRule` | fails |
| `SpecificationExamplePartialMemberWithGeneratedCodeAttributeIsNotReported` (RH8101) | SHARED-DOC-020, RH8101-001 | `VerifyRule` | passes |
| `SpecificationExampleNonPrivatePartsNeedTheirOwnSummary` (RH8017, RH8020, RH8022, RH8024, RH8028) | SHARED-DOC-020, SHARED-DIAG-004, SHARED-DOC-001, SHARED-DOC-005, RH8017-001, RH8020-001, RH8022-001, RH8024-001, RH8028-001 | `VerifyRule` | RH8017 passes, the others fail |
| `SpecificationExamplePrivatePartsNeedTheirOwnSummary` (RH8018, RH8021, RH8023, RH8025, RH8029) | SHARED-DOC-020, SHARED-DOC-001, SHARED-DOC-005, RH8018-001, RH8021-001, RH8023-001, RH8025-001, RH8029-001 | `VerifyRule` | RH8018 passes, the others fail |
| `SpecificationExampleIncludedSummaryCountsForItsOwnPart` (RH8020, RH8022) | SHARED-DOC-020, SHARED-DOC-007, RH8020-001, RH8022-001 | `VerifyRule` | fails |
| `SpecificationExampleParametersOfConstructorIndexerAndRenamedParametersAreJudgedPartByPart` (RH8101) | SHARED-DOC-020, RH8101-001 | `VerifyRule` | fails |
| `CompleteCommentOnBothPartsSatisfiesEveryRule` (RH8101, RH8105, RH8108, RH8020, RH8203) | SHARED-DOC-020, RH8101-001, RH8105-001, RH8108-001, RH8020-001 | `VerifyRule` | passes |
| `RemainingCombinationsOfElementsOnMethodParts` (RH8101, RH8105, RH8108) | SHARED-DOC-020, SHARED-DOC-011, RH8101-001, RH8105-001, RH8108-001 | `VerifyRule` | passes |
| `RemainingCombinationsOfSummaryOnMethodParts` (RH8020) | SHARED-DOC-020, SHARED-DOC-005, RH8020-001 | `VerifyRule` | passes |
| `IndexerPartsAreJudgedByTheirOwnParameterDocumentation` (RH8101) | SHARED-DOC-020, RH8101-001 | `VerifyRule` | fails |
| `IncludedInheritdocCountsForItsOwnPart` (RH8101, RH8105, RH8108) | SHARED-DOC-020, SHARED-DOC-011, RH8101-001, RH8105-001, RH8108-001 | `VerifyRule` | fails |
| `IncludedSummaryOrInheritdocCountsForItsOwnPartOfEachMemberKind` (RH8020, RH8024, RH8028) | SHARED-DOC-020, SHARED-DOC-007, RH8020-001, RH8024-001, RH8028-001 | `VerifyRule` | fails |
| `ElementsInLaterCommentCountForTheirOwnPart` (RH8101, RH8105, RH8108) | SHARED-DOC-020, SHARED-DOC-011, SHARED-DOC-012, RH8101-001, RH8105-001, RH8108-001 | `VerifyRule` | fails |
| `SummaryInLaterCommentCountsForItsOwnPart` (RH8020) | SHARED-DOC-020, SHARED-DOC-006, RH8020-001 | `VerifyRule` | fails |
| `DelimitedCommentAndAttributedPartsAreJudgedByTheirOwnElements` (RH8101, RH8105, RH8108) | SHARED-DOC-020, RH8101-001, RH8105-001, RH8108-001 | `VerifyRule` | fails |
| `DirectiveBehindDocumentationDoesNotChangeWhichPartIsReported` (RH8101, RH8105, RH8108) | SHARED-DOC-020, RH8101-001, RH8105-001, RH8108-001 | `VerifyRule` | fails |
| `ImplementingPartInFrontOfDefiningPartIsJudgedTheSameWay` (RH8101, RH8105, RH8108) | SHARED-DOC-020, RH8101-001, RH8105-001, RH8108-001 | `VerifyRule` | fails |
| `NamesOfElementsAreMatchedAgainstTheNamesOfTheirOwnPart` (RH8101, RH8108) | SHARED-DOC-020, SHARED-DOC-012, RH8101-001, RH8108-001 | `VerifyRule` | fails |
| `DefiningPartWithoutImplementingPartIsJudgedByItsDocumentation` (RH8021, RH8101, RH8108) | RH8021-001, RH8101-001, RH8108-001 | `VerifyRule` | passes |
| `PartsInTwoHandWrittenFilesAreBothJudged` (RH8101) | SHARED-DOC-020, RH8101-001 | `VerifyRule` | fails |
| `FileNamedAsGeneratedWithImplementingPartDoesNotChangeTheDefiningPart` (RH8101) | SHARED-DOC-020, RH8101-001 | `VerifyRule` | fails |
| `GeneratedFileWithDefiningPartDoesNotChangeTheImplementingPart` (RH8101) | SHARED-DOC-020, RH8101-001 | `VerifyRule` | passes |
| `PartWithoutSummaryOfMemberWithGeneratedCodeAttributeIsNotReported` (RH8020, RH8022) | SHARED-DOC-020, RH8020-001, RH8022-001 | `VerifyRule` | passes |
| `PartsOfPartialTypeShareTheirDocumentation` (RH8001, RH8108) | none: characterization of partial types, which no requirement covers | `VerifyRule` | passes |

Every failure is a difference in the reported RH diagnostics: a mark on a defining part that is missing today, or a report on a defining part that carries the element or `<inheritdoc/>`. The run's output holds no compiler error and no `AD0001`. A failing row stops at LF, so its CRLF half has not run yet; the passing rows ran under both.

The expected values come from the spec examples, copied from the spec files by a script, and otherwise from SHARED-DOC-020: a part is reported exactly when a declaration in one part with the same documentation would be.

## Not covered, and why
- **Existing tests with a changed output**: none. `rg partial` over the test classes of RH8017, RH8018, RH8020 to RH8025, RH8028, RH8029, RH8101, RH8105, and RH8108 and over `DocumentationAnalysisUtilitiesTests` and `XmlDocumentationExpanderTests` finds only partial types and unions. No rule here has a code fix.
- **RH8203 part by part** (method, property, indexer, event; direct, later, and included `<inheritdoc>`; two files): pinned by its tests from `VerifySpecificationExamplePartialMethodIsJudgedPartByPart` to `VerifyIncludedInheritdocWithCrefOfPartialMethodPartIsNotReported`.
- **RH8032 and RH8033**: `VerifyMergedExtensionDeclarationsAcrossFilesOfPartialClassShareDocumentation` (RH8032) pins the shared documentation; an extension declaration has no defining and implementing part.
- **Unions**, whose declarations are judged together: pinned by the `...PartialUnion...` tests of RH8108, RH8035, RH8036, and RH8203.
- **Included and later content for the other summary rules** (RH8021, RH8023, RH8025, RH8029; later comments for all but RH8020): all of them call `DocumentationAnalysisUtilities.HasRequiredDocumentation(MemberDeclarationSyntax, ...)`, and the specification examples run every one of these rules, the event field included.
- **Parents of the handled node**: the verdict does not read the containing type (the skeptic's statement), so class only.
- **Documentation mode**: SHARED-DOC-008 is pinned per rule by the existing tests with mode `None`; the new tests use the verifier's default mode only.
- **Cost (FC-046)**: no cost test. The skeptic measured the existing per-part expansion as linear in the number of parts (about 0.2 ms each). A change that walks the members of the type for each part is not covered by this statement.
- **The change doc's before and after blocks**: `Convert`, `Read`, `Parse`, the generated file, the renamed parameters, the missing summaries, and the included summary are the same shapes as the specification examples; the example under its first decision has a test of its own.
- **Rewrite, trivia-edit, formatter, code-fix, and unsupported-shape classes** (FC-004 to FC-014, FC-018 to FC-022, FC-025 to FC-030, FC-036 to FC-045): nothing is rewritten, formatted, or fixed. One comment, one attribute list, and one directive behind the documentation are covered, because the rules read the documentation across that gap.
- **Malformed XML, tag names in another letter case or with a prefix**: outside SHARED-DOC-020.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~PartialMemberDocumentationTests"
scripts/test.sh --project analyzer --filter "TestCategory=SHARED-DOC-020"
scripts/test.sh --project architecture
```

The existing test classes of RH8017, RH8018, RH8020 to RH8025, RH8028, RH8029, RH8032, RH8033, RH8101, RH8105, RH8108, and RH8203: 240 passed. Architecture: 367 passed; the failure the spec author reported, `EveryRequirementOfAnEnforcedSpecIsCovered` for SHARED-DOC-020, is gone.

## Follow-up candidates
_None._
