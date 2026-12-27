Role: test implementer
Commit: 573d737
Verdict: tests written

The test project does not compile until these exist: `RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalyzer`, `RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagCodeFixProvider`, and `CodeFixResources.RH8310Title`. Until then `Reihitsu.Analyzer.Test` and `Reihitsu.ArchitectureTests`, which references it, cannot be run in this tree.

How the tests were checked: a clone outside the repository held disposable versions of the analyzer (and a provider that calls the existing fix). Nothing of it is committed, and the expected values come from the specs.

| Version of the analyzer in the clone | Result |
|---|---|
| Reports nothing | 68 of the 84 RH8310 cases fail, each because an expected diagnostic is missing. The other 16 expect no diagnostic, or check the provider alone |
| Reports nested elements of the shape without looking at inline elements, `<code>`, delimited comments, or comments left as written | 11 results fail: the tests that expect no report under RH8310-003 (and `FixLaysOutElementsInsideInlineElements`) |
| One walk per comment | all 84 pass; both cost tests pass; `--project architecture`: 368 passed |

"84 cases" are `RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalyzerTests` and `RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagFormatterTests` without the cost tests.

## Tests

Class `tests/Reihitsu.Analyzer.Test/Documentation/RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalyzerTests.cs` (`BatchCodeFixTestsBase`). Every fix test runs under LF and CRLF unless noted. "Fails" means: does not compile now, and fails on a missing diagnostic with an analyzer that reports nothing. "Guard" means: does not compile now, and passes with an analyzer that reports nothing.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleNestedElementsWhoseContentStartsBesideTheStartTagAreReported` | RH8310-001 | `Verify` | Fails |
| `SpecExampleTopLevelElementsAreNotReported` | RH8310-001, RH8310-004 | `Verify` | Fails |
| `SpecExampleElementInsideAnInlineElementIsReported` | RH8310-001, RH8310-003 | `Verify` | Fails |
| `SpecExampleElementOfAMalformedCommentIsReported` | RH8310-001 | `Verify` | Fails |
| `CompleteElementWithMalformedContentIsReported` (3 rows) | RH8310-001 | `Verify` | Fails |
| `ElementInFrontOfAStrayEndTagIsReported` | RH8310-001 | `Verify` | Fails |
| `ElementBehindAStrayEndTagIsNotReported` | RH8310-001 | `Verify` | Guard |
| `NoElementIsReportedWhenDocumentationModeIsNone` | RH8310-001, SHARED-DOC-008 | `Verify` | Guard |
| `NodesThatAreNoTextCountAsContent` | RH8310-001, RH8310-005 | `VerifyFixAllInOneIterationWithEndOfLine` | Fails |
| `InvisibleCharacterThatIsNoWhiteSpaceCountsAsContent` (2 rows) | RH8310-001, RH8310-002; FC-003 | `Verify` | Zero-width space fails; no-break space is a guard |
| `SpecExampleElementsInOtherLayoutsAreNotReported` | RH8310-002 | `Verify` | Guard |
| `SpecExampleEndTagBehindTheLastContentLineAndContentBehindAWrappedStartTagAreNotReported` | RH8310-002 | `Verify` | Guard |
| `ElementWhoseEndTagStartsOnTheLineOfTheStartTagIsNotReported` | RH8310-002 | `Verify` | Guard |
| `SpecExampleInlineElementsAreNotReported` | RH8310-003 | `Verify` | Fails |
| `NoNestedInlineElementIsReported` | RH8310-003 | `Verify` | Guard |
| `SpecExampleElementsInsideCodeAreNotReported` | RH8310-003 | `Verify` | Fails |
| `ElementsInsideATopLevelCodeElementAreNotReported` | RH8310-003; FC-027 | `Verify` | Guard |
| `ElementsWithAPrefixAreReported` | RH8310-003 | `Verify` | Fails |
| `SpecExampleElementsOfCommentsLeftAsWrittenAreNotReported` | RH8310-003 | `Verify` | Guard |
| `ElementBesideAnElementClosedByAnotherNameIsNotReported` | RH8310-003 | `Verify` | Guard |
| `ElementsOfOtherCommentsThatDocumentNothingAreNotReported` | RH8310-003 | `VerifyInParsingDocumentationModes` | Guard |
| `SpecExampleElementAndTheElementAroundItAreBothReported` | RH8310-004 | `Verify` | Fails |
| `SpecExampleOnlyTheElementOfTheReportedShapeIsReported` | RH8310-004 | `Verify` | Fails |
| `SpecExampleElementOfATypeWithAPrimaryConstructorIsReportedOnce` (3 rows) | RH8310-004 | `Verify` | Fails |
| `ElementsOfEveryDocumentingCommentAreReportedOnce` | RH8310-001, RH8310-004 | `Verify` | Fails |
| `SpecExampleFixLaysOutNestedElements` | RH8310-005 | `VerifyFixAllInOneIterationWithEndOfLine` | Fails |
| `SpecExampleFixLaysOutNestedSummaryAndIndentedElement` | RH8310-005 | the same | Fails |
| `SpecExampleFixOfTheOuterElementLaysOutTheInnerOne` | RH8310-005, SHARED-FIX-002; FC-007, FC-008 | the same, one single fix | Fails |
| `SpecExampleFixOfTheOuterElementKeepsTheInnerOneOnOneLine` | RH8310-005, SHARED-FIX-002; FC-008 | the same, one single fix | Fails |
| `SpecExampleFixOfTheInnerElementKeepsTheOuterOneAsWritten` | RH8310-005 | `TryApplyCodeFixAtAsync`, `Verify` | Fails |
| `SpecExampleFixOfTheInnerElementCanPutTheOuterOneOnOneLine` | RH8310-005 | `TryApplyCodeFixAtAsync`, `Verify` | Fails |
| `SpecExampleFixKeepsTheElementAroundAndTheElementBehindAsWritten` | RH8310-005 | `VerifyFixAllInOneIterationWithEndOfLine` | Fails |
| `FixKeepsTheTextAroundTheElementOnItsLines` | RH8310-005, SHARED-FIX-006 | the same | Fails |
| `FixLaysOutElementsInsideInlineElements` | RH8310-005 | the same | Fails |
| `FixLaysOutElementsInAnInheritedNamespace` | RH8310-003, RH8310-005 | the same, two single fixes | Fails |
| `FixKeepsAnEndTagThatSpansLines` | RH8310-005 | `VerifyCodeFixWithEndOfLine` | Fails |
| `FixRemovesAnEmptyLineBehindTheOnlyContentLine` | RH8310-005 | the same | Fails |
| `FixIndentsTheElementLikeTheLineItStartsOn` | RH8310-005 | the same | Fails |
| `FixExpandsASummaryThatIsNotReportedInsideTheReportedElement` | RH8310-005 | the same | Fails |
| `FixAllSeparatesTheInnerElementsOfAReportedElement` | RH8310-005, SHARED-FIX-002; FC-008 | `VerifyFixAllInOneIterationWithEndOfLine`, one single fix | Fails |
| `FixesFromTheInsideToTheOutsideGiveTheSameNestedSummary` | RH8310-005 | `ApplyCodeFixesAtInOrderAsync` | Guard (the fix gets the locations) |
| `FixOfTheOutermostReportedElementGivesTheOutputOfTheFormatter` (4 rows, LF) | RH8310-005; FC-013 | `VerifyCodeFixMatchesFormatter` | Fails |
| `FixWritesTheSeparatorOfTheAddedLines` (2 rows, LF) | RH8310-005 | `VerifyExactCodeFix` | Fails |
| `FixDoesNotRepeatAByteOrderMark` | RH8310-005, RH8310-006 | `VerifyCodeFixWithEndOfLine` | Fails |
| `ATabInFrontOfTheCommentWithholdsTheFix` | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | Fails |
| `FixHasATitleOfItsOwn` | none (change doc, section 7) | `GetCodeFixActionsAsync` | Guard (the fix gets the location) |
| `SpecExampleNoFixIsOfferedForACommentBehindAToken` | RH8310-006 | `VerifyNoCodeFixIsOffered` | Fails |
| `SpecExampleNoFixIsOfferedForACommentBehindAnOrdinaryComment` | RH8310-006 | the same | Fails |
| `NoFixIsOfferedForACommentBehindADelimitedDocumentationComment` | RH8310-006 | the same | Fails |
| `GetFixAllScenario`: a reported element inside another one, and two more beside it | FC-008; the tags are those of the base test | `BatchCodeFixTestsBase` | Fails |

Other files:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagFormatterTests.FormatterFixesViolation` | SHARED-DIAG-010; FC-013, FC-014 | `VerifyFormatter(source, fixedSource)` | Fails |
| `RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagFormatterTests.FormatterKeepsNestedElementsThatAreNotReported` | SHARED-DIAG-010, RH8310-003; FC-013 | `VerifyFormatter(source)` | Guard |
| `RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalysisCostTests.ElementsNextToEachOtherAreAnalyzedInLinearTime` | FC-046 | `AnalysisCostVerifier` | Fails on the count |
| `RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalysisCostTests.NestedElementsAreAnalyzedInLinearTime` | FC-046 | `AnalysisCostVerifier` | Fails on the count |
| `ReihitsuFormatterDocumentationElementTests.SpecificationExampleNestedElementIsLaidOutAndTheElementAroundItIsNot` | FMT-PIPE-032 | `AssertLaysOut` | Passes (run: 18 of 18 in the class) |
| `CostTestCategoryTests`: the list gains the new cost class | none | – | Passes once the project compiles |

### Size of the cost tests

The bound of `AnalysisCostVerifier` is a time ratio of 20 between an input and one eight times as large. Ratios below are the lower of processor and wall-clock time, one run each, four cores; a failing test stops at LF. Each test takes 2 to 3 s when it passes.

| Input | One walk per comment | Whole comment checked per element | Ancestors read per element |
|---|---|---|---|
| Siblings, base 250 | 3 to 5 | 46 | not affected |
| Siblings, base 125 (not chosen) | at most 5 | 35 | not affected |
| Nested, base 1000 | 3 to 4 | not run at this size; 70 at 500 | 59 (namespace alone), 87 (namespace and `<code>`) |
| Nested, base 500 (not chosen) | 5 to 6 | 70 | 14 under LF and 23 under CRLF (namespace alone): too close to the bound |

The nested input is `<b>` inside `<remarks xmlns="urn:x">`: with `<para>`, the inline check stops at the name and never asks for the namespace. The measurement runs every kind of analyzer action, so it does not prescribe how the rule registers.

## Not covered, and why

- **A character reference to white space as the only content beside the start tag** (cell 4 of `03-skeptic.md`, `<para>&#32;`): no requirement of RH8310 or RH8307 says whether it is white space, so no expected value can be derived. The skeptic's observation (reported, joined) is not pinned.
- **The words of the code fix title**: `ResourceTextLiteralTests` forbids a test to quote a resource text. The test compares with `CodeFixResources.RH8310Title` and requires it to differ from the RH8307 title; the answered wording has to be checked in the resource file.
- **Title, message, README row, and rule page**: pinned by `AnalyzerPackageMetadataTests` and `AnalyzerResourcesTests`.
- **RH8307 stays as it is**: its test class pins that nested elements are not reported by it and that its fix lays out nested elements. No existing test asserts an output this change alters, so none was changed.
- **Cost of the fix and of Fix All**: the fix path of the shared helpers does not change, and decision 3 names the analysis.
- **Many comments in front of one declaration**: decision 3 bounds the cost by the size of one comment.
- **Elements nested deeper than 64 levels in the formatter**: a register entry of `00-lead.md`, outside this change.
- **FC-004, FC-005, FC-019 to FC-021**: no directive can stand inside a `///` comment, and no gap between code tokens is edited. The kept nodes are covered by `NodesThatAreNoTextCountAsContent`, a directive behind the comment by `ElementsOfEveryDocumentingCommentAreReportedOnce`.
- **FC-006, FC-018, FC-022 to FC-025, FC-036, FC-045**: the fix changes documentation text only, and the rule reads no type or name of code. FC-038 to FC-043: no shape is declared unsupported.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8310"
scripts/test.sh --project cost --filter "FullyQualifiedName~RH8310"
scripts/test.sh --project formatter --filter "FullyQualifiedName~ReihitsuFormatterDocumentationElementTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
