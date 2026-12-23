Role: test implementer
Commit: 3426a49 (tests; production code as on `origin/main`)
Verdict: tests written

87 tests written or rewritten in ten existing test classes: 73 red, 14 green. Two are rewrites, one per class, of the tests that pinned the old union output (answer 3A): RH8102 `VerifyNoDiagnosticForParamElementOnUnion` is now `VerifyDiagnosticForParamElementOnUnion` (its second half, a wrong name on a method, stays pinned by `VerifySpecificationExampleReportsParameterElementsThatDoNotFollowTheParameters`), and RH8103 `VerifyNoDiagnosticForParamElementWithoutNameOnUnion` is now `VerifyDiagnosticForParamElementWithoutNameOnUnion`. No other existing test of the ten classes asserts an output the change alters; the 186 other tests in the run are green.

Every red test fails on the number of RH diagnostics, given as "expected, reported" below; no output lists a compiler error. The fixtures therefore compile. Because the count is checked first, the fixed-source half of the red RH8202 tests has not run yet; its expected text is the input without the lines of the `<value>` element, as RH8202-003 and SHARED-DOC-018 state.

The prompt carried no intended fix. `00-lead.md` (decision 12) and `03-skeptic.md` name a refactoring and causes; no expected value was taken from them.

## Tests

All classes are in `tests/Reihitsu.Analyzer.Test/Documentation/`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH8101 `VerifySpecificationExampleDoesNotReportUndescribedSetterValue` | RH8101-001, SHARED-DOC-021 | `Verify(source)` | green |
| RH8101 `VerifyNoDiagnosticForReceiverOfExtensionBlock` | RH8101-001 | `Verify(source)` | green |
| RH8102 `VerifyDiagnosticForParamElementOnUnion` | RH8102-001, SHARED-DOC-015 | `Verify(source)` | red: 1 expected, 0 reported |
| RH8102 `VerifyDiagnosticForParamElementOnUnionWhenCompilerFailsToWriteDocumentation` | RH8102-001, SHARED-DOC-015 | `Verify(source)` | red: 1 expected, 0 reported |
| RH8102 `VerifySpecificationExampleReportsParameterElementsOnFurtherDeclarations` | RH8102-001, RH8102-002, SHARED-DOC-020 | `Verify(source)` | red: 3 expected, 0 reported |
| RH8102 `VerifySpecificationExampleReportsElementsOnEveryDocumentableDeclaration` | RH8102-001, SHARED-DOC-020 | `Verify(source)` | red: 4 expected, 0 reported |
| RH8102 `VerifySpecificationExampleReportsElementsOnExtensionBlocks` | RH8102-001, SHARED-DOC-015, SHARED-DOC-020 | `Verify(source)` | red: 1 expected, 0 reported |
| RH8102 `VerifySpecificationExampleIgnoresCommentsWithoutDocumentationEntry` | RH8102-001, SHARED-DOC-020 | `Verify(source)` | green |
| RH8102 `VerifyDiagnosticForParameterElementOnEveryKindOfType` | RH8102-001, SHARED-DOC-015, SHARED-DOC-020 | `Verify(source)` | red: 10 expected, 0 reported |
| RH8102 `VerifyDiagnosticForParameterElementOnEveryEnumMember` | RH8102-001, SHARED-DOC-015, SHARED-DOC-020 | `Verify(source)` | red: 4 expected, 0 reported |
| RH8102 `VerifyDiagnosticForParameterElementOnFieldsConstructorsAndEvents` | RH8102-001, SHARED-DOC-015, SHARED-DOC-020 | `Verify(source)` | red: 7 expected, 0 reported |
| RH8102 `VerifyDiagnosticForParameterElementOnPropertiesMethodsAndOperators` | RH8102-001, SHARED-DOC-015, SHARED-DOC-020 | `Verify(source)` | red: 5 expected, 3 reported |
| RH8102 `VerifyDiagnosticForParameterElementOnEveryKindOfExplicitImplementation` | RH8102-001, SHARED-DOC-015, SHARED-DOC-020 | `Verify(source)` | red: 6 expected, 3 reported |
| RH8102 `VerifyDiagnosticForParameterElementOnEachPartAndMergedExtensionBlock` | RH8102-001, SHARED-DOC-015, SHARED-DIAG-004, SHARED-DOC-020 | `Verify(source)` | red: 8 expected, 0 reported |
| RH8102 `VerifyDiagnosticForParameterElementOnEachPartOfPartialUnion` | RH8102-001, SHARED-DOC-015, SHARED-DIAG-004, SHARED-DOC-020 | `Verify(source)` | red: 2 expected, 0 reported |
| RH8102 `VerifySpecificationExampleReportsParameterElementsWithoutParameterList` | RH8102-001, SHARED-DOC-015 | `Verify(source)` | red: 2 expected, 0 reported |
| RH8102 `VerifySpecificationExampleReportsParameterElementOnPartWithoutParameterList` | RH8102-001, SHARED-DIAG-004, SHARED-DOC-015 | `Verify(source)` | red: 1 expected, 0 reported |
| RH8102 `VerifySpecificationExampleReportsParameterElementOfUnnamedReceiver` | RH8102-001, SHARED-DOC-015 | `Verify(source)` | red: 1 expected, 0 reported |
| RH8102 `VerifySpecificationExampleReportsParameterElementNamingArgumentList` | RH8102-001, SHARED-DOC-015 | `Verify(source)` | red: 1 expected, 0 reported |
| RH8102 `VerifySpecificationExampleReportsParameterElementOnMergedExtensionBlocks` | RH8102-001, SHARED-DOC-020 | `Verify(source)` | red: 2 expected, 0 reported |
| RH8102 `VerifySpecificationExampleCountsSetterValueAsLastParameter` | RH8102-001, SHARED-DOC-021 | `Verify(source)` | red: 4 expected, 2 reported |
| RH8102 `VerifySpecificationExampleReportsMisplacedSetterValue` | RH8102-001, SHARED-DOC-021 | `Verify(source)` | red: 8 expected, 4 reported |
| RH8102 `VerifyParameterElementsWithoutParametersAreReportedOneByOne` | RH8102-001, SHARED-DOC-015 | `Verify(source)` | red: 3 expected, 0 reported |
| RH8102 `VerifyParameterElementsOfExtensionBlockArePairedWithItsReceiver` | RH8102-001, SHARED-DOC-015 | `Verify(source)` | red: 3 expected, 0 reported |
| RH8102 `VerifyDiagnosticForReceiverElementOnMemberOfExtensionBlock` | RH8102-001, SHARED-DOC-015, SHARED-DOC-020 | `Verify(source)` | red: 2 expected, 0 reported |
| RH8102 `VerifySetterValueIsParameterWhateverTheAccessorsAndTheKindOfDeclaration` | RH8102-001, SHARED-DOC-021 | `Verify(source)` | red: 0 expected, 1 reported |
| RH8102 `VerifyDiagnosticForValueElementWithoutSetterAndForElementsBehindSetterValue` | RH8102-001, SHARED-DOC-021 | `Verify(source)` | red: 6 expected, 3 reported |
| RH8102 `VerifyParameterElementsOfPartialMethodAreJudgedByEachPartsParameters` | RH8102-001, SHARED-DIAG-004, SHARED-DOC-020 | `Verify(source)` | green |
| RH8103 `VerifyDiagnosticForParamElementWithoutNameOnUnion` | RH8103-001 | `Verify(source)` | red: 1 expected, 0 reported |
| RH8103 `VerifySpecificationExampleReportsUnnamedParameterElementsOnFurtherDeclarations` | RH8103-001, RH8103-002, SHARED-DOC-020 | `Verify(source)` | red: 2 expected, 0 reported |
| RH8103 `VerifySpecificationExampleReportsElementsOnEveryDocumentableDeclaration` | RH8103-001, SHARED-DOC-020 | `Verify(source)` | red: 3 expected, 0 reported |
| RH8103 `VerifySpecificationExampleReportsElementsOnExtensionBlocks` | RH8103-001, SHARED-DOC-020 | `Verify(source)` | red: 1 expected, 0 reported |
| RH8103 `VerifySpecificationExampleIgnoresCommentsWithoutDocumentationEntry` | RH8103-001, SHARED-DOC-020 | `Verify(source)` | green |
| RH8103 `VerifyDiagnosticForUnnamedParameterElementOnEveryKindOfType` | RH8103-001, SHARED-DOC-020 | `Verify(source)` | red: 10 expected, 9 reported |
| RH8103 `VerifyDiagnosticForUnnamedParameterElementOnEveryEnumMember` | RH8103-001, SHARED-DOC-020 | `Verify(source)` | red: 4 expected, 0 reported |
| RH8103 `VerifyDiagnosticForUnnamedParameterElementOnFieldsConstructorsAndEvents` | RH8103-001, SHARED-DOC-020 | `Verify(source)` | red: 7 expected, 2 reported |
| RH8103 `VerifyDiagnosticForUnnamedParameterElementOnPropertiesMethodsAndOperators` | RH8103-001, SHARED-DOC-020 | `Verify(source)` | red: 5 expected, 4 reported |
| RH8103 `VerifyDiagnosticForUnnamedParameterElementOnEveryKindOfExplicitImplementation` | RH8103-001, SHARED-DOC-020 | `Verify(source)` | red: 6 expected, 4 reported |
| RH8103 `VerifyDiagnosticForUnnamedParameterElementOnEachPartAndMergedExtensionBlock` | RH8103-001, SHARED-DIAG-004, SHARED-DOC-020 | `Verify(source)` | red: 8 expected, 4 reported |
| RH8103 `VerifyDiagnosticForUnnamedParameterElementOnEachPartOfPartialUnion` | RH8103-001, SHARED-DIAG-004, SHARED-DOC-020 | `Verify(source)` | red: 2 expected, 0 reported |
| RH8103 `VerifyEveryFormOfUnnamedParameterElementIsReportedOnProperty` | RH8103-001, SHARED-DOC-016 | `Verify(source)` | red: 4 expected, 0 reported |
| RH8104 `VerifyNoDiagnosticForParameterElementWithoutTextOnDeclarationsThatAreNotChecked` | RH8104-001 | `Verify(source)` | green |
| RH8108 `VerifyNoDiagnosticForTypeParameterOfExtensionBlock` | RH8108-001 | `Verify(source)` | green |
| RH8109 `VerifySpecificationExampleReportsTypeParameterElementsOnFurtherDeclarations` | RH8109-001, RH8109-002, SHARED-DOC-020 | `Verify(source)` | red: 4 expected, 0 reported |
| RH8109 `VerifySpecificationExampleReportsElementsOnEveryDocumentableDeclaration` | RH8109-001, SHARED-DOC-020 | `Verify(source)` | red: 2 expected, 0 reported |
| RH8109 `VerifySpecificationExampleReportsElementsOnExtensionBlocks` | RH8109-001, SHARED-DOC-015, SHARED-DOC-020 | `Verify(source)` | red: 1 expected, 0 reported |
| RH8109 `VerifySpecificationExampleIgnoresCommentsWithoutDocumentationEntry` | RH8109-001, SHARED-DOC-020 | `Verify(source)` | green |
| RH8109 `VerifyDiagnosticForTypeParameterElementOnEveryKindOfType` | RH8109-001, SHARED-DOC-015, SHARED-DOC-020 | `Verify(source)` | red: 10 expected, 0 reported |
| RH8109 `VerifyDiagnosticForTypeParameterElementOnEveryEnumMember` | RH8109-001, SHARED-DOC-015, SHARED-DOC-020 | `Verify(source)` | red: 4 expected, 0 reported |
| RH8109 `VerifyDiagnosticForTypeParameterElementOnFieldsConstructorsAndEvents` | RH8109-001, SHARED-DOC-015, SHARED-DOC-020 | `Verify(source)` | red: 7 expected, 0 reported |
| RH8109 `VerifyDiagnosticForTypeParameterElementOnPropertiesMethodsAndOperators` | RH8109-001, SHARED-DOC-015, SHARED-DOC-020 | `Verify(source)` | red: 5 expected, 0 reported |
| RH8109 `VerifyDiagnosticForTypeParameterElementOnEveryKindOfExplicitImplementation` | RH8109-001, SHARED-DOC-015, SHARED-DOC-020 | `Verify(source)` | red: 6 expected, 0 reported |
| RH8109 `VerifyDiagnosticForTypeParameterElementOnEachPartAndMergedExtensionBlock` | RH8109-001, SHARED-DOC-015, SHARED-DIAG-004, SHARED-DOC-020 | `Verify(source)` | red: 8 expected, 0 reported |
| RH8109 `VerifyDiagnosticForTypeParameterElementOnEachPartOfPartialUnion` | RH8109-001, SHARED-DOC-015, SHARED-DIAG-004, SHARED-DOC-020 | `Verify(source)` | red: 2 expected, 0 reported |
| RH8109 `VerifyDiagnosticForBlockTypeParameterElementOnMemberOfExtensionBlock` | RH8109-001, SHARED-DOC-015, SHARED-DOC-020 | `Verify(source)` | red: 2 expected, 0 reported |
| RH8109 `VerifySpecificationExampleReportsTypeParameterElementsWithoutTypeParameterList` | RH8109-001, SHARED-DOC-015 | `Verify(source)` | red: 2 expected, 0 reported |
| RH8109 `VerifyTypeParameterElementsOfExtensionBlockArePairedWithItsTypeParameters` | RH8109-001, SHARED-DOC-015, SHARED-DOC-020 | `Verify(source)` | red: 4 expected, 0 reported |
| RH8109 `VerifyTypeParameterElementsWithoutTypeParametersAreReportedOneByOne` | RH8109-001, SHARED-DOC-015 | `Verify(source)` | red: 3 expected, 0 reported |
| RH8110 `VerifySpecificationExampleReportsUnnamedTypeParameterElementsOnFurtherDeclarations` | RH8110-001, RH8110-002, SHARED-DOC-020 | `Verify(source)` | red: 3 expected, 0 reported |
| RH8110 `VerifySpecificationExampleReportsElementsOnEveryDocumentableDeclaration` | RH8110-001, SHARED-DOC-020 | `Verify(source)` | red: 3 expected, 0 reported |
| RH8110 `VerifySpecificationExampleReportsElementsOnExtensionBlocks` | RH8110-001, SHARED-DOC-020 | `Verify(source)` | red: 1 expected, 0 reported |
| RH8110 `VerifySpecificationExampleIgnoresCommentsWithoutDocumentationEntry` | RH8110-001, SHARED-DOC-020 | `Verify(source)` | green |
| RH8110 `VerifyDiagnosticForUnnamedTypeParameterElementOnEveryKindOfType` | RH8110-001, SHARED-DOC-020 | `Verify(source)` | green |
| RH8110 `VerifyDiagnosticForUnnamedTypeParameterElementOnEveryEnumMember` | RH8110-001, SHARED-DOC-020 | `Verify(source)` | red: 4 expected, 0 reported |
| RH8110 `VerifyDiagnosticForUnnamedTypeParameterElementOnFieldsConstructorsAndEvents` | RH8110-001, SHARED-DOC-020 | `Verify(source)` | red: 7 expected, 0 reported |
| RH8110 `VerifyDiagnosticForUnnamedTypeParameterElementOnPropertiesMethodsAndOperators` | RH8110-001, SHARED-DOC-020 | `Verify(source)` | red: 5 expected, 1 reported |
| RH8110 `VerifyDiagnosticForUnnamedTypeParameterElementOnEveryKindOfExplicitImplementation` | RH8110-001, SHARED-DOC-020 | `Verify(source)` | red: 6 expected, 1 reported |
| RH8110 `VerifyDiagnosticForUnnamedTypeParameterElementOnEachPartAndMergedExtensionBlock` | RH8110-001, SHARED-DIAG-004, SHARED-DOC-020 | `Verify(source)` | red: 8 expected, 4 reported |
| RH8110 `VerifyDiagnosticForUnnamedTypeParameterElementOnEachPartOfPartialUnion` | RH8110-001, SHARED-DIAG-004, SHARED-DOC-020 | `Verify(source)` | green |
| RH8110 `VerifyEveryFormOfUnnamedTypeParameterElementIsReportedOnProperty` | RH8110-001, SHARED-DOC-016 | `Verify(source)` | red: 4 expected, 0 reported |
| RH8111 `VerifyNoDiagnosticForTypeParameterElementWithoutTextOnDeclarationsThatAreNotChecked` | RH8111-001 | `Verify(source)` | green |
| RH8202 `VerifySpecificationExampleReportsValueElementsOnFurtherDeclarations` | RH8202-001, RH8202-003, RH8202-002, SHARED-DOC-020 | `Verify(source, fixedSource)` | red: 4 expected, 0 reported |
| RH8202 `VerifySpecificationExampleReportsElementsOnEveryDocumentableDeclaration` | RH8202-001, SHARED-DOC-020 | `Verify(source)` | red: 3 expected, 0 reported |
| RH8202 `VerifySpecificationExampleReportsElementsOnExtensionBlocks` | RH8202-001, RH8202-003, SHARED-DOC-020 | `Verify(source, fixedSource)` | red: 1 expected, 0 reported |
| RH8202 `VerifySpecificationExampleIgnoresCommentsWithoutDocumentationEntry` | RH8202-001, SHARED-DOC-020 | `Verify(source)` | green |
| RH8202 `VerifyDiagnosticForValueElementOnEveryKindOfType` | RH8202-001, RH8202-003, SHARED-DOC-020 | `Verify(source, fixedSource)` | red: 10 expected, 0 reported |
| RH8202 `VerifyDiagnosticForValueElementOnEveryEnumMember` | RH8202-001, RH8202-003, SHARED-DOC-020 | `Verify(source, fixedSource)` | red: 4 expected, 0 reported |
| RH8202 `VerifyDiagnosticForValueElementOnFieldsConstructorsAndEvents` | RH8202-001, RH8202-003, SHARED-DOC-020 | `Verify(source, fixedSource)` | red: 7 expected, 0 reported |
| RH8202 `VerifyDiagnosticForValueElementOnPropertiesMethodsAndOperators` | RH8202-001, RH8202-003, SHARED-DOC-020 | `Verify(source, fixedSource)` | red: 5 expected, 2 reported |
| RH8202 `VerifyDiagnosticForValueElementOnEveryKindOfExplicitImplementation` | RH8202-001, RH8202-003, SHARED-DOC-020 | `Verify(source, fixedSource)` | red: 6 expected, 0 reported |
| RH8202 `VerifyDiagnosticForValueElementOnEachPartAndMergedExtensionBlock` | RH8202-001, RH8202-003, SHARED-DIAG-004, SHARED-DOC-020 | `Verify(source, fixedSource)` | red: 8 expected, 2 reported |
| RH8202 `VerifyDiagnosticForValueElementOnEachPartOfPartialUnion` | RH8202-001, RH8202-003, SHARED-DIAG-004, SHARED-DOC-020 | `Verify(source, fixedSource)` | red: 2 expected, 0 reported |
| RH8202 `VerifySpecificationExampleRemovesValueElementOnMethodAndEnumMember` | RH8202-001, RH8202-003, SHARED-DOC-018 | `Verify(source, fixedSource)` | red: 2 expected, 0 reported |
| RH8202 `VerifySpecificationExampleRemovesValueElementOnMethodAndEnumMemberInCarriageReturnLineFeedDocument` | RH8202-003, SHARED-DOC-018 | `Verify(source, fixedSource)` | red: 2 expected, 0 reported |
| RH8202 `VerifyDiagnosticForValueElementOnUnion` | RH8202-001, RH8202-003, SHARED-DOC-020 | `Verify(source, fixedSource)` | red: 1 expected, 0 reported |
| RH8202 `VerifyValueElementOnMethodIsJudgedByItsPlace` | RH8202-001 | `Verify(source)` | red: 2 expected, 0 reported |
| RH8203 `VerifyNoDiagnosticForInheritdocOnEnumMemberAndExtensionBlock` | RH8203-001 | `Verify(source)` | green |

The green tests of RH8101, RH8104, RH8108, RH8111, and RH8203 guard the rules that share a kind list or helper with a changed rule (FC-015, FC-016). The green RH8110 tests, on types and on a partial union, and the RH8102 test on the parts of a partial method pin today's output, which the specs keep. `VerifySetterValueIsParameterWhateverTheAccessorsAndTheKindOfDeclaration` is red through the `init` indexer only; its other declarations are silent today and must stay so.

## Scenarios (bug fix)

_N/A._ (behavior change)

## Not covered, and why

- **RH8030 on an extension block, RH8104 on a union** — pinned by `VerifyNoDiagnosticForExtensionDeclarationButForItsMember` and `VerifyNoDiagnosticForParamElementWithoutTextOnUnion`.
- **Documentation mode `None` on the new kinds** (SHARED-DOC-008) — pinned per rule by `VerifyNoDiagnosticsWhenDocumentationModeIsNone`. The mode is a property of the tree, not of the declaration kind, and all five rules register through `RegisterSyntaxNodeActionWithDocumentationModeCheck`.
- **Examples of the change doc** — not repeated verbatim. Sections 2 to 7 are covered by the spec examples and kind tests, section 1 by those plus the two extension-member tests, section 8 by the SHARED-DOC-015 example. Section 9 (rule pages) is text; `AnalyzerPackageMetadataTests` pins headings only.
- **RH8202 fix, further comment forms on new kinds** (`/** */`, shared lines, missing end tag) — pinned on properties by the existing tests. The fix provider reads the comment and not the declaration, as `03-skeptic.md` established. LF and CRLF are both tested on a new kind (RH8202-003), and Fix All in one document runs with every `Verify(source, fixedSource)` test that has several diagnostics.
- **CRLF for the analyzers without a fix** — they report whole XML elements and read no line breaks or columns.
- **FC-004, FC-005, FC-019 to FC-021, FC-030** — the fix's edit does not change. **FC-013, FC-014** — the formatter does not judge the content of comments. **FC-018, FC-036, FC-038 to FC-043, FC-045** — no rename, no unsupported shape, no type read. **FC-046** — one pass over a comment's elements; no walk is specified that grows faster.
- **RH8104 on an empty `value` or receiver description** — already a register candidate in `00-lead.md`; not tested, so no test pins it.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~.RH8101|FullyQualifiedName~.RH8102|FullyQualifiedName~.RH8103|FullyQualifiedName~.RH8104|FullyQualifiedName~.RH8108|FullyQualifiedName~.RH8109|FullyQualifiedName~.RH8110|FullyQualifiedName~.RH8111|FullyQualifiedName~.RH8202|FullyQualifiedName~.RH8203"
scripts/test.sh --project architecture
```

Results: analyzer 273 run, 73 failed as expected, 200 passed; architecture 367 passed, `EveryRequirementOfAnEnforcedSpecIsCovered` included.

## Follow-up candidates

_None._
