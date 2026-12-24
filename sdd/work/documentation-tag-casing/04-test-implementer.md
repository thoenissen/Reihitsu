Role: test implementer
Commit: 415d6272
Verdict: tests written

All paths are below `tests/Reihitsu.Analyzer.Test/Documentation/`: `RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzerTests.cs` (functional tests), `...AnalysisCostTests.cs`, and `...CodeFixCostTests.cs`. `CostTestCategoryTests` in `Reihitsu.ArchitectureTests` lists the two new cost classes.

**The committed tree does not compile yet**: the tests name `RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer` and `RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixProvider` (the spec's code owners), which the implementer creates. `Expected now` was observed in a separate, since deleted worktree with two stubs of these names, an analyzer that reports nothing and a provider that registers nothing.

## Tests

`Expected now` is the result with those stubs. `fails` always means a missing diagnostic or a missing action, never a compile error.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `KnownTagsInAnotherCasingAreReported` | RH8205-001, SHARED-DOC-004 | `Verify` | fails |
| `LowerCaseTagsUnknownTagsAndTextAreNotReported` | RH8205-002 | `Verify` | passes |
| `ElementsWithAPrefixOrInANamespaceAreNotReported` | RH8205-003 | `Verify` | passes |
| `ElementsInNoNamespaceAreReported` | RH8205-003 | `Verify` | fails |
| `ElementsWhoseTagsDifferInCasingAreReported` | RH8205-004, RH8205-001 | `Verify` | fails |
| `ElementsWithoutAnEndTagOfTheirNameAreNotReported` | RH8205-004 | `Verify` | passes |
| `ElementsInAnUnclosedElementOfTheSameNameAreNotReported` | RH8205-004 | `Verify` | passes |
| `ElementsInAClosedElementOfTheSameNameAndEmptyElementsAreReported` | RH8205-004 | `Verify` | fails |
| `ContentOfCodeElementsIsNotReported` | RH8205-005 | `Verify` | fails |
| `EachElementHasOneDiagnosticOnItsName` | RH8205-006 | `Verify` | fails |
| `CommentsThatDocumentNothingAreNotReported` | RH8205-007, SHARED-COMMENT-001 | `Verify` | passes |
| `FixWritesOnlyTheTagNamesInLowerCase` (2 rows) | RH8205-008, SHARED-FIX-002, SHARED-FIX-006 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `EveryKnownTagIsReportedAndFixed` (2 rows) | RH8205-001, RH8205-008 | `Verify` | fails |
| `UnknownTagsAreNotReported` (8 rows) | RH8205-002 | `Verify` | passes |
| `NamesAreComparedAndWrittenIndependentlyOfTheCulture` | RH8205-001, RH8205-008 | `Verify` | fails |
| `NoTagIsReportedWhereAnEndTagStandsForTwoStartTags` (11 rows) | RH8205-004; FC-001, FC-003 | `Verify` | passes |
| `AnUnclosedElementOfAnotherNameDoesNotMatter` (4 rows) | RH8205-004, RH8205-008; FC-003 | `Verify` | fails |
| `AnEndTagOfAnotherNameIsNoEndTagOfTheElement` (2 rows) | RH8205-004 | `Verify` | passes |
| `ElementsInTheNamespaceOfTheInnermostDeclarationAreNotReported` (4 rows) | RH8205-003 | `Verify` | passes |
| `ElementsOutsideOfADefaultNamespaceAreReported` (3 rows) | RH8205-003, RH8205-008 | `Verify` | fails |
| `ElementsOutsideOfCodeElementsAreReported` (5 rows) | RH8205-005, RH8205-008 | `Verify` | fails |
| `ContentOfCodeElementsAtAnyDepthIsNotReported` (3 rows) | RH8205-005 | `Verify` | passes |
| `CommentsOfEveryDocumentableDeclarationAreReported` | RH8205-001, RH8205-008 | `Verify` | fails |
| `CommentsInFrontOfOtherCodeAreNotReported` | RH8205-007, SHARED-COMMENT-001 | `Verify` | passes |
| `OnlyCommentsBehindTheLastSeparatorAreReported` | RH8205-007, SHARED-COMMENT-001, SHARED-DOC-004 | `Verify` | fails |
| `NoTagIsReportedInACommentThatABlankLineSplits` | RH8205-004 | `Verify` | passes |
| `TagsWrittenOverSeveralLinesAreFixedInPlace` (2 rows) | RH8205-006, RH8205-008; FC-027 | `VerifyCodeFixWithEndOfLine` | fails |
| `ACommentThatStartsBehindCodeIsFixedInPlace` (2 rows) | RH8205-001, RH8205-008, SHARED-DOC-004 | `VerifyCodeFixWithEndOfLine` | fails |
| `AnElementInMalformedXmlIsReported` (1 rows) | RH8205-001, RH8205-008 | `Verify` | fails |
| `TagsAreReportedOnlyWhenDocumentationIsParsed` (3 rows) | RH8205-001, SHARED-DOC-008 | `Verify` | fails (mode `None` passes) |
| `FixOfAnElementKeepsTheTagsOfAReportedElementInIt` | RH8205-008 | `ApplyCodeFixAsync` | fails |
| `FixOfOneOfTwoIdenticalElementsChangesOnlyThatOne` | RH8205-008; FC-026 | `TryApplyCodeFixAtAsync` | fails |
| `FixAllCorrectsNestedElementsInOneIteration` (2 rows) | RH8205-008, SHARED-FIX-002; FC-008, FC-026, FC-027 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `FixKeepsAttributesAndTextThatHoldTheName` | RH8205-008 | `VerifyExactCodeFix` | fails |
| `FixFormatsNeitherTheCommentNorTheCodeAroundIt` | RH8205-008, SHARED-FIX-006; FC-030 | `VerifyExactCodeFix` | fails |
| `FixKeepsMixedLineBreaksInTheElement` | RH8205-008; FC-033 | `VerifyExactCodeFix` | fails |
| `FixIsOfferedInADocumentWithASyntaxError` | RH8205-008 | `ApplyCodeFixAsync` | fails |
| `NoFixIsOfferedInADocumentWithAHidingCarrier` (2 rows) | SHARED-FIX-012 | `VerifyNoCodeFixIsOffered` | fails |
| `NoFixIsOfferedInADocumentWithAReportedTab` | SHARED-FIX-015; fix withheld | `VerifyNoCodeFixIsOffered` | fails |
| `FixIsOneActionWithItsTitle` | RH8205-008 | `GetCodeFixActionsAsync` | fails |
| `FixAllCorrectsEveryDiagnostic`, `CodeFixProvidesFixAllProvider` (inherited; the scenario is the class's) | SHARED-FIX-001, SHARED-FIX-002 | `BatchCodeFixTestsBase` | fails; passes |
| `AnalysisCostTests.ElementsNextToEachOtherAreAnalyzedInLinearTime` (4 rows) | FC-046 | `AnalysisCostVerifier` | fails |
| `AnalysisCostTests.NestedElementsAreAnalyzedInLinearTime` (2 rows) | FC-046 | `AnalysisCostVerifier` | fails (lower-case row passes) |
| `CodeFixCostTests.ApplyingTheFixGrowsLinearlyWithTheNumberOfElements` (2 rows) | FC-046 | `LinearCostVerifier` | fails |
| `CodeFixCostTests.ApplyingFixAllGrowsLinearlyWithTheNumberOfElements` (2 rows) | FC-046 | `LinearCostVerifier` | fails |

Results observed in that worktree:

- With the stubs: 82 functional cases, 45 failed, 37 passed (the cases that expect no diagnostic, and the provider check); 10 cost cases, 9 failed on the asserted count, 1 passed. The architecture tests: 368 passed.
- With a throwaway implementation written from the spec, to find defects in the fixtures: all 82 and all 10 passed. Expected values come from the spec and the skeptic's matrix, not from it, so it is no evidence about the real implementation.
- The bounds discriminate. Reading every element's ancestors per element gave a ratio of 43 at depths 500 and 4000 (bound 20); determining where the documentation starts once per comment gave 49 for 1000 and 8000 comments. For Fix All on 100 and 800 elements next to each other, `DocumentOrderFixAllProvider` gave 58, and `WellKnownFixAllProviders.BatchFixer` failed the bound in both rows; a Fix All that writes all names of a document at once passed.
- The culture test fails when the fix lowers the name with the current culture.

## Not covered, and why

- Title and message text, rule page, README row, default severity: pinned by `AnalyzerPackageMetadataTests`, `AnalyzerResourcesTests`, and the architecture test `AnalyzerSpecHeaderMatchesItsRule`. The code-fix title is pinned by no existing test, so `FixIsOneActionWithItsTitle` asserts it.
- FC-013, FC-014, FC-010 to FC-012: no formatter phase judges or writes tag names, and the fix formats nothing.
- FC-018, FC-036, FC-045, FC-006, FC-022 to FC-025: the rule reads no symbol, type, or expression, and the fix edits only documentation comments.
- FC-038 to FC-043: no shape is declared unsupported.
- FC-004, FC-005, FC-019 to FC-021 and the matrices *Both sides of a removed token* and *Trivia in a gap*: the replaced token is an XML name; a comment or directive cannot stand inside a tag. White space and line breaks there are covered.
- Matrices *Documentation-comment ownership*, *Picking the last element*, *Converted type*, *Tokens that touch*, *What stands in front of an anchor*, *A directive in the span an ordering fix moves*: their conditions are not met, as 02-skeptic.md states.
- The change doc's examples: the same inputs as the spec examples and the matrix rows.
- Existing tests whose output changes: none. `rg` finds RH8205 in no other test, and no other rule's output changes.

## Commands

```bash
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8205"
scripts/test.sh --project cost --filter "FullyQualifiedName~RH8205"
scripts/test.sh --project architecture
```

The early runs in the worktree went without the timing log; the last four are in it.

## Follow-up candidates

_None._
