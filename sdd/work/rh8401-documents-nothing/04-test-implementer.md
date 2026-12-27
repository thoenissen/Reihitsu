Role: test implementer
Commit: a65b5c6f01e6537955fc303df02ae942d08f24d7
Verdict: tests written

Issue: thoenissen/Reihitsu#1341. On the unchanged code, the 57 tests of the two RH8401 classes give 21 red and 36 green.

## Tests

Class `RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzerTests`. Every test runs under LF and CRLF, except the three changed ones. "Every mode" helpers run `Parse` or `Diagnose`, and `None`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyCommentsWithXmlAndOtherCommentFormsDoNotProduceDiagnostics` (changed) | RH8401-002 | `Verify` | green |
| `VerifySpecificationExampleWhenDocumentationModeIsNone` (changed) | RH8401-006 | `Verify` | red |
| `VerifyCommentsWithXmlAreNotReportedWhenDocumentationModeIsNone` (changed) | RH8401-006 | `Verify` | green |
| `VerifyFixCoversCommentsBehindCodeWithXmlAndBehindAnotherComment` | RH8401-004, RH8401-006, RH8401-007 | `VerifyCodeFixOfLongCommentsInEveryDocumentationMode` | red |
| `VerifyCommentsBehindAnotherCommentOnTheirLineAreConverted` | RH8401-004, RH8401-006, RH8401-007 | `VerifyCodeFixInEveryDocumentationMode` | red |
| `VerifyCommentsWithXmlInAMethodBodyAreReportedAndFixed` | RH8401-006, RH8401-007 | `VerifyCodeFixInEveryDocumentationMode` | red |
| `VerifyMisplacedDocumentationIsReportedAndFixed` | RH8401-002, RH8401-006, RH8401-007 | `VerifyCodeFixInEveryDocumentationMode` | red |
| `VerifyCommentDetachedByADirectiveIsReportedAndFixed` | RH8401-006, RH8401-007 | `VerifyCodeFixInEveryDocumentationMode` | red |
| `VerifyCommentsInsideTheHeadOfADeclarationAreReportedAndFixed` | RH8401-002, RH8401-006, RH8401-007 | `VerifyCodeFixInEveryDocumentationMode` | red |
| `VerifyDelimitedCommentsInsideTheHeadOfADeclarationAreNotReported` | RH8401-002, RH8401-006 | `VerifyNoDiagnosticInEveryDocumentationMode` | green |
| `VerifyCommentsWithXmlAtTheStartOfTheFileAreReportedAndFixed` | RH8401-006, RH8401-007 | `VerifyCodeFixInEveryDocumentationMode` | red |
| `VerifyCommentsWithXmlInTypeParametersAndSwitchSectionsAreReportedAndFixed` | RH8401-006, RH8401-007 | `VerifyCodeFixInEveryDocumentationMode` | red |
| `VerifyCommentsWithXmlInFrontOfAClosingBraceAreReportedAndFixed` | RH8401-006, RH8401-007 | `VerifyCodeFixInEveryDocumentationMode` | red |
| `VerifyCommentsWithXmlThatDocumentEveryKindOfMemberAreNotReported` | RH8401-002, RH8401-006 | `VerifyNoDiagnosticInEveryDocumentationMode` | green |
| `VerifyCommentsWithXmlThatDocumentAnExtensionBlockAreNotReported` | RH8401-002, RH8401-006 | `VerifyNoDiagnosticInEveryDocumentationMode` | green |
| `VerifyEveryLineOfACommentWithXmlOverSeveralLinesIsReportedAndFixed` | RH8401-003, RH8401-004, RH8401-006, RH8401-007 | `VerifyCodeFixOfLongCommentsInEveryDocumentationMode` | red |
| `VerifySlashesBehindADirectiveAreNotReported` | none; characterization | `VerifyNoDiagnosticInEveryDocumentationMode` | green |
| `VerifyCommentsWithXmlInFrontOfTopLevelStatementsAreReportedAndFixed` | RH8401-002, RH8401-006, RH8401-007 | `Verify` | red |
| `VerifyNoCodeFixForARemarkBehindTheDocumentationOfItsDeclaration` | RH8401-006, RH8401-008 | `VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode` | red |
| `VerifyNoCodeFixWhereADetachedCommentWouldDocumentTheDeclarationAgain` | RH8401-006, RH8401-008 | `VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode` | red |
| `VerifyNoCodeFixForARemarkBehindDocumentationOnTheLineOfTheCodeInFront` | RH8401-006, RH8401-008 | `VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode` | red |
| `VerifyNoCodeFixForAnyLineOfARemarkOverSeveralLines` | RH8401-006, RH8401-008 | `VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode` | red |
| `VerifyNoCodeFixForARemarkBehindDetachedAndCurrentDocumentation` | RH8401-006, RH8401-008 | `VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode` | red |
| `VerifyNoCodeFixForARemarkBehindADelimitedCommentAtTheStartOfTheFile` | RH8401-006, RH8401-008 | `VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode` | red |
| `VerifyFixIsOfferedWhereItLeavesTheDocumentationAsItIs` | RH8401-006, RH8401-008 | `VerifyCodeFixInEveryDocumentationMode` | green |
| `VerifyFixIsOfferedBehindCommentsThatHoldNoDocumentation` | RH8401-006, RH8401-008 | `VerifyCodeFixInEveryDocumentationMode` | green |
| `VerifyFixIsOfferedWhereDocumentationStandsInFrontOfEarlierCode` | RH8401-006, RH8401-008 | `VerifyCodeFixInEveryDocumentationMode` | green |
| `VerifyFixIsOfferedForARemarkThatDocumentsNothingBetweenDocumentationComments` | RH8401-006, RH8401-008, RH8401-007 | `VerifyCodeFixInEveryDocumentationMode` | red |
| `VerifyFixOfADetachedCommentWithXmlIsOfferedBeforeTheOneBehindIt` | RH8401-007, RH8401-008 | `VerifyEachFixAllApplicationWithEndOfLine` | red |
| `VerifyFixAllLeavesAWithheldRemarkAsItIs` | RH8401-008 | `VerifyEachFixAllApplicationWithEndOfLine` | red |
| `ManyDocumentationCommentsOfOneDeclarationAreAnalyzedInLinearTime` (new class `…AnalysisCostTests`) | none; FC-046 | `AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync` | green |

`CostTestCategoryTests` lists the new cost class.

The red tests fail for these reasons:

- RH8401-007 and the changed RH8401-006 example: `Mismatch between number of diagnostics returned`; exactly the comments with XML that document nothing are missing.
- RH8401-008, withheld fixes (`VerifyNoCodeFix…`): the diagnostics match, and one action is offered where none may be.
- `VerifyFixAllLeavesAWithheldRemarkAsItIs`: the withheld remark is converted.

Harness check: in a disposable worktree, now deleted, all 56 tests of the analyzer test class turned green with a trial change, so no red test is blocked by its fixture or helper. Expected values come from the specs, not from that trial. The cost test there separates a linear analysis (ratio about 8) from a quadratic one (about 60, size 1000); its bound is 20.

## Not covered, and why

- Pinned already: RH8401-001 and RH8401-003 (`VerifyCommentsWithoutXmlAreReportedWhereverTheyStand`), the first example of RH8401-004 (`VerifyFixTurnsTheWholeCommentIntoAnOrdinaryComment`, `VerifyFixAppliedToTheSecondLineConvertsEveryLine`), RH8401-005 (`VerifyNoCodeFixForByteOrderMark…`, `…SubstituteCharacter…`), the line terminators, and SHARED-FIX-017 (`ACommentBehindCodeIsNotWithheldForItself`). The skeptic found no new value for XML content there.
- RH8301 to RH8305 and RH8307 to RH8309: pinned, see `00-lead.md`.
- Existing outputs: `rg RH8401 tests` finds only the RH8401 class. Its other tests assert outputs the change does not alter and stay as they are.
- A documentation comment inside disabled text in front of a remark: no requirement decides it, and the shape is rare.
- Cost of the code fix: not measured. The guard looks at the comments in front of one declaration, and the fix already parses the document once per registration in mode `None`.
- FC-006, FC-018, FC-022 to FC-026, FC-036, FC-045: the change edits no token, name, or literal and reads no type. FC-010 to FC-014, FC-028, FC-029, FC-038 to FC-043: no formatter phase changes.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8401"` (excludes the cost test)
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH8401"`
- `scripts/test.sh --project architecture`: 368 passed

## Follow-up candidates

_None._
