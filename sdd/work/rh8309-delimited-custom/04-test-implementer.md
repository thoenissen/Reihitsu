Role: test implementer
Commit: a5ec75b
Verdict: tests written

Expected values come from the spec and the change doc. After they were written, all tests ran once against a throwaway implementation in a deleted worktree, only to prove that the fixtures can pass and the cost tests can fail; no expected value was changed because of it.

## Tests

Test class `RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzerTests` unless another is named. "Fails" means it fails now, on the diagnostic or fix result the requirement states.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyCustomElementBetweenCanonicalElementsMovesWithTheElementBeforeIt` (changed) | RH8309-001, RH8309-003, RH8309-004, RH8309-009 | `Verify` | fails |
| `VerifySpecificationExampleSortsElementsAndMovesCustomElement` (changed) | RH8309-004, RH8309-009 | `Verify` | fails |
| `VerifySpecificationExampleWithholdsFixForTextAndNodesBesideTheElements` (changed) | RH8309-005 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifySpecificationExampleReportsDelimitedComments` | RH8309-001 | `Verify` | fails |
| `VerifyDelimitedCommentsInOrderProduceNoDiagnostics` | RH8309-002 | `Verify` | passes |
| `VerifyOnlyTheFirstElementOutOfOrderOfADelimitedCommentIsReported` | RH8309-003 | `Verify` | fails |
| `VerifyElementOutOfOrderInTheDelimitedCommentOfEachKindOfDeclarationIsReportedOnce` | RH8309-001, RH8309-003 | `Verify` | fails |
| `VerifyNoDiagnosticsForDelimitedCommentWhenDocumentationModeIsNone` | SHARED-DOC-008 | `Verify` | passes |
| `VerifyTagNamesAreComparedAlikeInBothCommentForms` (LF, CRLF) | RH8309-001 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `VerifySpecificationExampleSortsDelimitedComments` (LF, CRLF) | RH8309-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `VerifyFixSortsManyElementsOfADelimitedComment` (LF, CRLF) | RH8309-004 | `VerifyCodeFixWithEndOfLine` | fails |
| `VerifyNoCodeFixForNodesBesideTheElementsOfADelimitedComment` (LF, CRLF) | RH8309-005 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyFixSortsADelimitedCommentWithOnlyWhiteSpaceBetweenTheElements` (LF, CRLF) | RH8309-005, RH8309-004 | `VerifyCodeFixWithEndOfLine` | fails |
| `VerifyNoCodeFixForDelimitedCommentWithAnElementWithoutAnEndTagOfItsOwn` (LF, CRLF) | SHARED-DOC-017 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyNoCodeFixForTextBesideACustomElement` (LF, CRLF) | RH8309-005 | `VerifyNoCodeFixIsOffered` | passes |
| `VerifySpecificationExampleWithholdsFixForCommentsThatDoNotStartTheirOwnLine` (LF, CRLF) | RH8309-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyNoCodeFixForTripleSlashCommentBehindAnOrdinaryComment` (LF, CRLF) | RH8309-006 | `VerifyNoCodeFixIsOffered` | passes |
| `VerifySpecificationExampleSortsDelimitedCommentInFrontOfCodeOnItsLine` (LF, CRLF) | RH8309-006, RH8309-004 | `VerifyCodeFixWithEndOfLine` | fails |
| `VerifySpecificationExampleWithholdsFixForLaterDelimitedCommentAndBehindCommentThatDocumentsNothing` (LF, CRLF) | RH8309-007 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyFixAllSortsTheFirstOfTwoReportedCommentsAndLeavesTheLaterOne` (LF, CRLF) | RH8309-001, RH8309-007 | `Verify` | fails |
| `VerifySpecificationExampleDoesNotReportCommentsThatDocumentNothing` | RH8309-008 | `Verify` | fails |
| `VerifySpecificationExampleReportsCommentsThatAreNotDetached` | RH8309-008 | `Verify` | fails |
| `VerifyCommentsAtPlacesThatTakeNoDocumentationAreNotReported` (`///`, `/** */`) | RH8309-008 | `Verify` | fails for `///`; passes for `/** */` |
| `VerifyCommentOnATopLevelStatementIsNotReported` (`///`, `/** */`) | RH8309-008 | `Verify` | fails for `///`; passes for `/** */` |
| `VerifyDirectiveDetachesACommentOnlyInFrontOfALaterDocumentationComment` (`///`, `/** */`) | RH8309-008 | `Verify` | fails |
| `VerifySpecificationExampleMovesCustomElementsWithTheElementBeforeThem` (LF, CRLF) | RH8309-009 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `VerifySpecificationExampleKeepsLeadingCustomElementAndBlankLinesBetweenBlocks` (LF, CRLF) | RH8309-009 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `VerifySpecificationExampleMovesCustomElementsOfDelimitedComments` (LF, CRLF) | RH8309-009 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `VerifyFixMovesTheLastCustomElementWithTheElementBeforeIt` (LF, CRLF) | RH8309-009 | `VerifyCodeFixWithEndOfLine` | fails |
| `VerifyFixMovesIdenticalCustomElementsWithTheirOwnElement` (LF, CRLF) | RH8309-009 | `VerifyCodeFixWithEndOfLine` | fails |
| `VerifyFixMovesACustomElementOverSeveralLinesAsWritten` (LF, CRLF) | RH8309-009 | `VerifyCodeFixWithEndOfLine` | fails |
| `VerifyFixKeepsOnlyTheLeadingCustomElementsInPlace` (LF, CRLF) | RH8309-009 | `VerifyCodeFixWithEndOfLine` | fails |
| `VerifyFixMovesOnlyTheWhiteSpaceInsideABlock` (LF, CRLF) | RH8309-009 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `FixAllCorrectsEveryDiagnostic` (scenario extended by a `/** */` comment with a custom element) | SHARED-FIX-001, SHARED-FIX-002 (tags of the base class); FC-007, FC-008 | `BatchCodeFixTestsBase` | fails |
| `...AnalysisCostTests.DocumentationCommentsInFrontOfOneDeclarationAreAnalyzedInLinearTime` (`///`, `/** */`) | FC-046 | `LinearCostVerifier` | `///` passes (ratio 4 to 10); `/** */` fails (not reported) |
| `...CodeFixCostTests.ApplyingTheFixGrowsLinearlyWithTheNumberOfElements` | FC-046 | `LinearCostVerifier` | fails (custom elements stay pinned) |
| `CostTestCategoryTests` (its list gains the two cost classes) | tool | - | passes |

Now: 49 of the 114 cases of the test class fail, and 65 pass. The class's other existing tests are unchanged.

**For the implementer.** `CommentPositionUtilities.IsDocumentingComment`, called once per comment, scans the whole leading trivia each time. In the throwaway build it made both rows of the analysis cost test fail (ratio 55 to 63, bound 20). The position from `GetDocumentingCommentsStart` has to be found once per token, as the summary of `IsDocumentingComment` says.

## Existing tests that assert a changed output

- `VerifyCustomElementBetweenCanonicalElementsStaysPinnedWhileCanonicalElementsAreReordered`: rewritten and renamed (`...MovesWithTheElementBeforeIt`).
- `VerifyFixSortsTheElementsAroundACustomElement`: rewritten to the first example of RH8309-004 and renamed (`VerifySpecificationExampleSortsElementsAndMovesCustomElement`).
- `VerifySpecificationExampleWithholdsFixForTextAndNodesBesideTheElements`: member `I` added.
- No other test of the test projects names RH8309, and no existing test expects a report on a comment that documents nothing.

## Not covered, and why

- `///` halves of RH8309-001 to RH8309-007 that did not change: pinned by the existing tests of the class, among them the later comment behind a blank line, an ordinary comment, a directive, and a `/** */` comment, and the comment behind code.
- Type with a primary constructor and positional record in `///`: pinned by `VerifyElementOutOfOrderOfClassWithPrimaryConstructorIsReportedOnce` and `VerifyElementOutOfOrderOfPositionalRecordIsReportedOnce`.
- Blank line or `&#32;` between two blocks in `///`: pinned by `VerifyCodeFixIsOfferedWhenOnlyWhiteSpaceStandsBetweenTheElements` and `VerifyCodeFixIsOfferedWhenACharacterReferenceForASpaceStandsBetweenTheElements`.
- Report-only tests run on LF only: no layout is involved. Every fix and withheld-fix test added here runs on LF and CRLF.
- Second application of the fix: `Verify` analyzes the fixed source again and expects no diagnostic, so nothing is left to apply.
- Several elements on one `///` line, and other spellings of tag names beyond equal treatment: the spec leaves them open. The one-line `///` comments of the RH8309-008 and cost tests only check whether the comment is reported.
- *Picking the last element*: the "nearest element before it" is covered with one, two, and three or more sorted elements in front, and with identical custom elements.
- *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch*, *Converted type*, and the formatter and unsupported-shape classes: no code token, declaration, built node, or formatter phase changes.
- FC-031 (stale summaries in `CreateReorderChanges` and `CanReorderElements`): not testable; for the implementer.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8309XmlDocumentationElementsMustFollowPrescribedOrder"
scripts/test.sh --project cost --filter "FullyQualifiedName~RH8309XmlDocumentationElementsMustFollowPrescribedOrder"
scripts/test.sh --project architecture
```

The architecture run has no failure now, RH8309-008 and RH8309-009 being covered.

## Follow-up candidates

_None._
