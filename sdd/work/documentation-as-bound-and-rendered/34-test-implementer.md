Role: test implementer
Commit: 21aa762
Verdict: tests written

Repair round 1, row 20 of *Decisions taken*. The prompt asked that the cost test fail when the answer is computed again for each member; it carried no hoped-for verdict. No production code changed.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `MarkedPartDocumentationTests` (new class): 39 test methods, moved from `PartialTypeDocumentationTests`, listed below | unchanged | unchanged | pass |
| `MarkedPartDocumentationAnalysisCostTests.MembersOfMarkedPartWithManyAttributesAreAnalyzedInLinearTime` (new) | FC-046 | `AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync`, LF and CRLF | pass |
| `CostTestCategoryTests` (architecture): the new cost class added to the expected list | - | - | pass |

### The move
A test moved exactly when its input or documentation names the `GeneratedCode` attribute. The 23 methods that stay do not. All constants, properties, and helper methods of the class served only the moved tests and moved with them.

| | Before | After |
|---|---|---|
| Test rows | 226 | 226: `PartialTypeDocumentationTests` 55, `MarkedPartDocumentationTests` 171 |
| Test methods | 62 | 23 + 39 |
| Lines of code (RH2111, limit 3000) | 3292 | 1119 + 2173 |

- The sorted test names of the TRX files of both runs, with their row arguments, are identical (`cmp`).
- The sorted lines of the old file and of both new files together differ only in blank lines and the second file's frame (usings, namespace, class declaration and summary, region, braces), so every input, assertion, and requirement tag is unchanged.
- No other place names a moved test (`rg` over `*.cs` and `*.md`, `sdd/work/` excepted).

### The cost test
One `partial` class C: a part with N attributes in front of `[GeneratedCode]` and N documented methods with an undescribed parameter, and a hand-written part with one such method. RH8101 must report exactly 1, so the marked part is recognized. N is 3000 and 24000; the bound of the verifier is 20.

| Code | Release result (ratio per analysis: processor time, wall-clock time) |
|---|---|
| Branch, three runs | passes; 6.1 to 10.9, 8.4 to 10.8 |
| Temporary clone, `GetMarkedParts` without its table, so computed for each member, two runs | fails; 36.5 and 36.8, 43.2 and 41.6 |

With 1000 and 8000 the clone failed only narrowly (21.4), which is why the size is 3000. The test takes 17 s to 29 s.

## The two growing shapes, `main` against the branch
Scratch test in a clone of each (deleted), Release, one at a time on an idle machine, order main, branch, main, branch. The input is parsed before the measurement; every run gets a new tree and compilation. Milliseconds, minimum of 9 runs, first / second pass:

| Shape | Size | `main` (efa8bef) | Branch |
|---|---|---|---|
| RH8306, parts of one type with a property each, no attribute | 1200 | 359 / 350 | 345 / 322 |
| | 2400 | 1478 / 1257 | 1224 / 1230 |
| | 4800 | 5315 / 4986 | 4753 / 4728 |
| the same, one attribute on each part | 300 | 38 / 37 | 41 / 39 |
| | 600 | 113 / 109 | 120 / 118 |
| | 1200 | 388 / 356 | 368 / 393 |
| | 2400 | 1670 / 1501 | 1425 / 1407 |
| | 4800 | 6468 / 5631 | 5773 / 5580 |
| RH8031, extension declarations in one class, no attribute | 400 | 31 / 22 | 24 / 24 |
| | 800 | 77 / 76 | 74 / 72 |
| | 1600 | 267 / 252 | 250 / 240 |
| | 3200 | 1026 / 998 | 1000 / 962 |
| the same, an attribute on the class | 400 | 22 / 21 | 22 / 22 |
| | 800 | 78 / 75 | 78 / 73 |
| | 1600 | 258 / 252 | 246 / 243 |
| | 3200 | 1019 / 999 | 987 / 985 |

The left-out sizes (300 and 600 of the first shape, 200 of both of RH8031) are dominated by the start of the test host or below 25 ms.

**The branch does not grow faster than `main`.** From 1200 parts or 800 extension declarations on, both take about four times as long for twice the size, and every difference between them lies within the spread of the passes. Attributes on the parts cost extra on `main` as well: at 2400 parts 13 % and 19 % there, 16 % and 14 % on the branch, so the extra third of `33-implementer.md` (Debug) is not from the new check. By the decision of row 20 this growth stays, and no test is written for it.

## Not covered, and why
- The growth of the two shapes above: `main` has it too.
- The same question asked by RH8031, RH8032, RH8033, RH8108, RH8306, and `DocumentationText`: they all call `PartialTypeDocumentation.IsInMarkedPart`, the one user of the computed parts besides `GetGeneratedPartPredicate`, which is asked once per type (`33-implementer.md`, *Policy owners*). One test covers the shared call.

## Commands
- `scripts/build.sh`: 0 warnings, 0 errors; RH2111 is gone.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~PartialTypeDocumentationTests|FullyQualifiedName~MarkedPartDocumentationTests"`: 226 passed, 0 failed.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Documentation"`, next to no other load: 34 passed, 0 failed.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

All in Release. `scripts/format.sh` on the four files: 0 formatted.

## Follow-up candidates
_None._

## Moved test methods
- `VerifySpecificationExamplePartWithGeneratedCodeAttributeDoesNotCount`
- `VerifyPartWithGeneratedCodeAttributeInEveryPosition`
- `VerifyEmptySummaryIsReportedWithoutMalformedHandWrittenPart`
- `VerifyMalformedPartWithGeneratedCodeAttributeChangesNothingForPrimaryConstructor`
- `VerifyMalformedHandWrittenPartNextToMalformedGeneratedPartIsStillReported`
- `VerifyWellFormedGeneratedPartKeepsCountingForPrimaryConstructor`
- `VerifyElementsInMalformedGeneratedPartDoNotCountForPrimaryConstructor`
- `VerifyUnionWithParameterElementInGeneratedPartIsNotJudged`
- `VerifyElementWithoutTextOnPartWithGeneratedCodeAttributeIsNotReported`
- `VerifyElementWithoutTextOnHandWrittenPartIsReported`
- `VerifySummaryWithoutTextOnPartWithGeneratedCodeAttributeOfEveryKindIsNotReported`
- `VerifyElementWithoutTextInsidePartWithGeneratedCodeAttributeIsNotReported`
- `VerifyElementWithoutTextOnPartOfNestedTypeIsReportedOnlyInHandWrittenPart`
- `VerifyElementWithoutTextOnExtensionInsidePartWithGeneratedCodeAttributeIsNotReported`
- `VerifyDeclarationsWithoutTextInPartsWithGeneratedCodeAttributeAreNotReported`
- `VerifyMembersInsidePartWithGeneratedCodeAttributeAreNotReported`
- `VerifyParametersOnPartWithGeneratedCodeAttributeAreNotReported`
- `VerifyPartOfNestedTypeIsReportedOnlyInHandWrittenPart`
- `VerifyPartOfPartialMemberIsReportedOnlyInHandWrittenPart`
- `VerifyExtensionInsidePartWithGeneratedCodeAttributeIsNotReported`
- `VerifyExtensionWithoutSummaryInsidePartWithGeneratedCodeAttributeIsNotReported`
- `VerifyParametersAndExtensionsInPartsWithGeneratedCodeAttributeAreNotReported`
- `VerifyPartOfNestedTypeInMarkedOuterPartDoesNotCount`
- `VerifyPartOfNestedUnionInMarkedOuterPartDoesNotCount`
- `VerifyNestedUnionWithParameterElementInMarkedOuterPartIsNotJudged`
- `VerifyEmptySummaryNextToMalformedPartInMarkedOuterPartIsReported`
- `VerifyIncludedEmptySummaryNextToMalformedPartInMarkedOuterPartIsReported`
- `VerifySpecificationExampleUnionPartInsideMarkedTypeDeclarationDoesNotCount`
- `VerifySpecificationExampleEmptySummaryNextToMalformedGeneratedPartIsReported`
- `VerifyPartOfEveryKindInMarkedOuterPartDoesNotCount`
- `VerifyTypeParameterOfNestedTypeInMarkedOuterPartDoesNotCount`
- `VerifyMalformedPartInMarkedOuterPartChangesNothingForPrimaryConstructor`
- `VerifyPartOfDeeplyNestedTypeInMarkedPartDoesNotCount`
- `VerifyPartOfNestedTypeInMarkedOuterPartOfOtherFileDoesNotCount`
- `VerifyNestedTypeWithoutHandWrittenPartIsNotReported`
- `VerifyPartOfNestedTypeInUnmarkedOuterPartCounts`
- `VerifySpecificationExamplePartInsideMarkedTypeDeclarationDoesNotCount`
- `VerifySpecificationExampleMalformedPartInsideMarkedTypeDeclarationChangesNothing`
- `VerifyPartsOfNestedTypesInMarkedOuterPartForAllRules`
