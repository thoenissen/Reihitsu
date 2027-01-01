Role: test implementer
Commit: d75a50c
Verdict: tests written

No intended fix, suspected cause, or hoped-for verdict was in the prompt. Expected values come from the specs and the accepted change doc; every example a requirement holds was copied from the spec file by a script. Where no example gives the fix result, it was derived from the requirement and compared with the formatter of this branch, whose code the change does not touch: formatting the input and formatting the expected result give the same text for every fix pair, except the one pair the formatter refuses on purpose (`TheFixOfAMisplacedBraceLaysOutTheAssignmentInsideAReportedObjectCreation`). All fixtures of the fixed-source tests compile (`scripts/compile-fixture.sh`).

## thoenissen/Reihitsu#1271

### Tests

"Expected now" is the result on the unchanged production code. Every row of a failing test fails on the difference in the diagnostics, apart from `OneFixAllCorrectsAMisplacedMemberBehindAReportedObjectCreation`, which fails with `Fix all in document, Expected '1' iterations but found '2' iterations`, and `TheFixLaysOutDeeplyNestedAssignedInitializers`, which fails because no fixable diagnostic is reported. All tests run under LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| **`RH5301ObjectInitializerShouldBeFormattedCorrectlyAssignedInitializerTests`** | | | |
| `AssignedInitializersWithAMisplacedClosingBraceAreReportedOnTheAssignmentAndFixed` | RH5301-001, RH5301-003, RH5301-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `LaidOutAssignedInitializersAreNotReported` | RH5301-001, RH5301-002 | `Verify` | passes |
| `InitializersAssignedToAnIndexAreReportedAndFixed` | RH5301-001, RH5301-002, RH5301-003, RH5301-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `AssignedInitializerBelowTheEqualsSignIsMeasuredFromItsOpeningBrace` | RH5301-001, RH5301-004, FMT-BREAK-016 | `VerifyCodeFixWithEndOfLine` | fails |
| `AnInitializerInsideAReportedOneIsJudgedOnItsOwn` | RH5301-001, RH5301-004, SHARED-FIX-002 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `MisplacedMembersOfAssignedInitializersAreReportedAndFixed` | RH5301-002, RH5301-003, RH5301-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `AMisplacedAssignmentWithAMisplacedBraceGetsOneDiagnosticWhoseFixLaysOutTheObjectCreation` | RH5301-002, RH5301-003, RH5301-004 | `VerifyCodeFixWithEndOfLine` | passes |
| `AMisplacedAssignmentWithAMisplacedBraceInsideAnAssignedInitializerIsFixedWithTheOuterAssignment` | RH5301-003, RH5301-004, SHARED-FIX-006 | `VerifyCodeFixWithEndOfLine` | fails |
| `AMisplacedAssignmentWithItsInitializerOnOneLineIsReportedAsAMember` | RH5301-002, RH5301-004 | `VerifyCodeFixWithEndOfLine` | passes |
| `AMisplacedAssignmentWithItsBlockInPlaceIsReportedAsAMember` | RH5301-002, RH5301-004 | `VerifyCodeFixWithEndOfLine` | passes |
| `TheFixOfAMisplacedBraceLaysOutTheAssignmentInsideAReportedObjectCreation` | RH5301-001, RH5301-004, SHARED-FIX-010 | `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine` | fails |
| `TheFixFormatsTheCodeOfTheAssignmentAndLeavesTheCodeAroundItAsWritten` | RH5301-004, SHARED-FIX-006 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `AssignedInitializersOnOneLineAreNotReported` | RH5301-005 | `Verify` | passes |
| `AssignedInitializersOnOneLineAreNotReportedWhereverTheyStand` | RH5301-005 | `Verify` | passes |
| `AnAssignedInitializerWithItsBracesOnTwoLinesIsReportedAndFixed` | RH5301-005, RH5301-001, RH5301-004 | `VerifyCodeFixWithEndOfLine` | fails |
| `MembersOnTheLineOfTheOpeningBraceAreReportedWhenTheClosingBraceIsInPlace` | RH5301-002, RH5301-005, RH5301-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `AnEmptyAssignedInitializerWithACommentIsReportedAndFixed` | RH5301-001, RH5301-004, SHARED-INIT-001 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `ALaidOutEmptyAssignedInitializerWithACommentIsNotReported` | RH5301-001, SHARED-INIT-001 | `Verify` | passes |
| `OnlyTheInnermostOfSeveralAssignedInitializersIsReported` | RH5301-001, RH5301-004 | `VerifyCodeFixWithEndOfLine` | fails |
| `OnlyTheMiddleOfSeveralAssignedInitializersIsReported` | RH5301-001, RH5301-004 | `VerifyCodeFixWithEndOfLine` | fails |
| `AssignedInitializersAreReportedWhereverTheObjectCreationStands` | RH5301-001, RH5301-002 | `Verify` | fails |
| `TheFixKeepsTheCommentsOfAnAssignedInitializer` | RH5301-004, SHARED-FIX-003, SHARED-FIX-017 | `VerifyCodeFixWithEndOfLine` | fails |
| `TheFixKeepsTheDocumentationCommentsOfAnAssignedInitializer` | RH5301-004, SHARED-FIX-003 | `VerifyCodeFixInEveryDocumentationMode` | fails |
| `TheFixKeepsTheDirectivesOfAnAssignedInitializer` | RH5301-004, SHARED-FIX-003 | `VerifyCodeFixWithEndOfLine` | fails |
| `NoFixIsOfferedWhenALineWithACommentHasToBeSplit` | RH5301-004, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| `NoFixIsOfferedForAnAssignedInitializerWithARegion` | RH5301-001, SHARED-FIX-010 | `VerifyNoCodeFixIsOffered` | fails |
| `AnAssignedInitializerBelowTriviaBehindTheEqualsSignIsMeasuredFromItsOpeningBrace` | RH5301-001, SHARED-FIX-010 | `VerifyNoCodeFixIsOffered` | fails |
| `AnAssignedInitializerBehindACommentOnTheLineOfTheEqualsSignIsMeasuredFromItsOpeningBrace` | RH5301-001, SHARED-FIX-010 | `VerifyNoCodeFixIsOffered` | fails |
| `TheFixLaysOutMembersWhoseValuesSpanLines` | RH5301-004 | `VerifyCodeFixWithEndOfLine` | fails |
| `TheFixMovesARawStringOfAnAssignedInitializer` | RH5301-004 | `VerifyCodeFixWithEndOfLine` | fails |
| `TheFixLaysOutDeeplyNestedAssignedInitializers` | RH5301-004 | `ApplyCodeFixAsync` | fails |
| `OneFixAllCorrectsAMisplacedMemberBehindAReportedObjectCreation` | SHARED-FIX-002, RH5301-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `OneFixAllCorrectsAMisplacedMemberBehindAReportedAssignedInitializer` | SHARED-FIX-002, RH5301-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `OneFixAllCorrectsAMemberOnTheLineOfAReportedClosingBrace` | SHARED-FIX-002, RH5301-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `OneFixAllCorrectsTwoWrappedAssignmentsThatShareALine` | SHARED-FIX-002, RH5301-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `OneFixAllCorrectsAReportedAssignmentInsideAReportedAssignment` | SHARED-FIX-002, RH5301-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `OneFixAllCorrectsAMisplacedMemberInsideAMisplacedAssignment` | SHARED-FIX-002, RH5301-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| **`RH5301ObjectInitializerShouldBeFormattedCorrectlyCodeInFrontTests`** | | | |
| `AClosingBraceBehindTheLastLineOfAMemberIsReportedAndFixed` | RH5301-001, RH5301-003, RH5301-004, SHARED-INIT-001 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `AMemberInItsColumnBehindTheOpeningBraceIsReportedAndFixed` | RH5301-002, RH5301-004, SHARED-INIT-001 | `VerifyCodeFixWithEndOfLine` | fails |
| `MembersBehindACommaAtTheStartOfTheirLineAreReportedAndFixed` | RH5301-002, RH5301-004, SHARED-INIT-001 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `AMemberBehindACommaBelowALineCommentIsReportedWithoutFix` | RH5301-002, SHARED-FIX-010 | `VerifyNoCodeFixIsOffered` | fails |
| `AMemberAndABraceInTheirColumnsBehindOtherCodeAreReportedAndFixed` | SHARED-INIT-001, RH5301-001, RH5301-002, RH5301-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `AMemberBehindOnlyTheEndOfACommentIsJudgedByItsColumn` | SHARED-INIT-001, RH5301-002 | `Verify` | passes |
| `AMemberAndAClosingBraceBehindTheLastLineOfAVerbatimStringAreReportedAndFixed` | SHARED-INIT-001, RH5301-001, RH5301-002, RH5301-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `AClosingBraceBehindAMisplacedMemberIsReportedOnTheObjectCreation` | RH5301-001, RH5301-002, RH5301-003, RH5301-004 | `VerifyCodeFixWithEndOfLine` | fails |
| **`RH5303CollectionInitializerShouldBeFormattedCorrectlyCodeInFrontTests`** | | | |
| `AnElementAndAClosingBraceBehindTheLastLineOfAnElementAreReportedAndFixed` | RH5303-001, RH5303-002, RH5303-004, RH5303-005, SHARED-INIT-001 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `ElementsBehindACommaAtTheStartOfTheirLineAreReportedAndFixed` | RH5303-002, RH5303-005, SHARED-INIT-001 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `AClosingBraceBehindAMisplacedElementIsReportedOnTheCodeAroundIt` | RH5303-002, RH5303-004, RH5303-005 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `ExpressionsOfAComplexElementBehindOtherCodeAreReportedAndFixed` | SHARED-INIT-002, RH5303-003, RH5303-004, RH5303-005 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `BracesAndTheFirstExpressionOfAComplexElementBehindOtherCodeAreReportedAndFixed` | SHARED-INIT-002, RH5303-003, RH5303-004, RH5303-005 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| **`RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzerTests`** | | | |
| `ASplitAssignmentInsideANestedObjectInitializerIsReportedAndFixed` | RH5304-001, RH5304-004, SHARED-FIX-006 | `VerifyCodeFixWithEndOfLine` | fails |
| `ElementsAndBracesBehindAnElementAndInsideANestedObjectInitializerAreReportedAndFixed` | RH5304-002, RH5304-003, RH5304-004, SHARED-INIT-001 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `ElementsBehindACommaAtTheStartOfTheirLineAreReportedAndFixed` | RH5304-002, RH5304-004, SHARED-INIT-001 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `AssignmentsInsideAnIndexedInitializerAndToAnIndexAreReportedAndFixed` | RH5304-001, RH5304-002, RH5304-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `LaidOutAndOneLineCollectionInitializersInsideNestedObjectInitializersAreNotReported` | RH5304-001, RH5304-002 | `Verify` | passes |
| **`RH5301ObjectInitializerShouldBeFormattedCorrectlyFormatterTests`** | | | |
| `VerifyFormatterKeepsLaidOutAssignedInitializersStable` | RH5301-001, RH5301-002, SHARED-DIAG-010 | `VerifyFormatter` | passes |
| `VerifyFormatterFixesAssignedInitializers` | RH5301-001, RH5301-002, SHARED-DIAG-010 | `VerifyFormatter` | fails |
| **`RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyFormatterTests`** | | | |
| `VerifyFormatterFixesACollectionInitializerInsideANestedObjectInitializer` | RH5304-002, SHARED-DIAG-010 | `VerifyFormatter` | fails |
| `RH5301…AssignedInitializerTests.FixAllCorrectsEveryDiagnostic` (scenario: change doc entry 9, second input) | SHARED-FIX-001, SHARED-FIX-002 | `GetFixAllScenario` | fails |
| `RH5301…CodeInFrontTests.FixAllCorrectsEveryDiagnostic`, `RH5303…CodeInFrontTests.FixAllCorrectsEveryDiagnostic` | SHARED-FIX-001, SHARED-FIX-002 | `GetFixAllScenario` | fails |
| `RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalysisCostTests.ManyMembersOnOneLineAreAnalyzedInLinearTime`, `.DeeplyNestedAssignedInitializersAreAnalyzedInLinearTime` | FC-046, no tag | `AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync` | fails (0 of 1000, 1 of 50 diagnostics) |

- New test classes exist because RH2111 limits a type to 3000 lines: the two RH5301 classes and the one RH5303 class above. RH5304 had room.
- `CostTestCategoryTests` (architecture) lists the new cost class.
- The comment in `GetFixAllScenario` of the existing RH5301 test class described the batch fixer; it now states only the result. No assertion of an existing test changed. The 278 existing tests of the three rules pass here, and no test outside the RH5301, RH5303, and RH5304 files names one of the changed outputs (`rg "RH530[134]" tests`; the one other hit, `UnsupportedAssignmentCommentTests`, tests the formatter's refusal, which stays).
- `TheFixOfAMisplacedBraceLaysOutTheAssignmentInsideAReportedObjectCreation` is the test that tells the two fix targets of RH5301-004 apart where the same span could have either reason; `AMisplacedAssignmentWithAMisplacedBrace…` are its counterparts.
- The helpers that build a diagnostic from a location (`TryApplyCodeFixAtAsync`, `GetCodeFixActionsAsync`, `ApplyCodeFixesAtInOrderAsync`) are not used, because they do not run the analyzer.

### Not covered, and why

- **RH5301-002, first example, RH5301-004, first example, RH5303-001, RH5303-002, first example, RH5304-001 and RH5304-002, first examples:** pinned by `VerifyMembersOutsideTheirColumnAreReportedOnTheMember`, `VerifyFixLaysOutObjectCreation`, and the `Verify…` tests of the same examples in the RH5303 and RH5304 classes.
- **Row 13 (C# 10, one line in an interpolation):** pinned by `NestedAndIndexerInitializersInsideANonVerbatimInterpolationAreNotReportedBeforeCSharp11`.
- **A tab in the indentation, skipped and broken code:** the withheld fix is pinned by `VerifyNoFixIsOfferedForACreationBehindTabs` (RH5303) and `NoFixIsOfferedInAFileWithASyntaxError` (each rule); both guards are in the shared code-fix base and do not depend on the target.
- **Verbatim string and end-of-comment cells for RH5303 and RH5304:** all three rules decide the column through `InitializerLayoutAnalysisUtilities.IsAlignedAt`, and decision 9 keeps the check there; RH5301 tests pin the cells. The cells behind a wrapped call and behind a comma are tested in all three rules.
- **Comment between a member and its comma on one line, `/* */` in front of the closing brace of a misaligned block:** not a gap the change decides; the comment cases of the object creation pin them.
- **Parents of the object creation:** field initializer, expression body, argument, and collection element are tested; the others named in `03-skeptic.md` were checked there and are not decided by the change.
- **`with` expressions and anonymous objects:** non-goals of RH5301.
- **FC-006, FC-018, FC-023 to FC-025, FC-036, FC-045:** the change writes no syntax, renames nothing, and reads no type. **FC-010 to FC-012, FC-038, FC-039, FC-041, FC-042:** no formatter phase and no precheck shape changes. **FC-014:** the formatter owns the layout (FMT-INDENT-023).
- **Cost of the fix:** the deep fix (250 levels, both endings) is tested for its result without a time bound. The Fix All cost for thousands of diagnostics in one construct is in the deferred register. A quadratic character scan per member would exceed the bound of the member-list test only narrowly; a token walk per member exceeds it widely.

### Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5301|FullyQualifiedName~RH5303|FullyQualifiedName~RH5304"
scripts/test.sh --project cost --filter "FullyQualifiedName~RH5301"
scripts/test.sh --project architecture
```

Results on this tree: analyzer 300 passed, 100 failed (the tests marked "fails" above, counted per data row); cost 2 failed; architecture 375 passed, so RH5301-005 is covered.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2052

### Tests

The three shapes of the issue are in the tests of `RH5301…AssignedInitializerTests` above: `AssignedInitializersWithAMisplacedClosingBraceAreReportedOnTheAssignmentAndFixed` and `LaidOutAssignedInitializersAreNotReported` (empty, members, index entries), `InitializersAssignedToAnIndexAreReportedAndFixed` (the same kinds with an index as the target), and for the empty initializer `AnEmptyAssignedInitializerWithACommentIsReportedAndFixed` and `ALaidOutEmptyAssignedInitializerWithACommentIsNotReported`.

### Not covered, and why

The issue's preferred layout: dropped by decision 4.

### Commands

See #1271.

### Follow-up candidates

_None._
