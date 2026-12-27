Role: test implementer
Commit: 0d7c7e3c7c7ca2013fdcbf8853e60ad61057dde3
Verdict: tests written

Issue: thoenissen/Reihitsu#1341, repair round 1. The analyzer test class of RH8401 holds 71 tests: 10 red, 61 green. All 10 red tests are new. No existing test was changed: none of them held a conditional directive next to a reported comment or in a document whose fix is asserted, so none asserts an output RH8401-009 changes.

## Tests

Class `RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzerTests`. Every test runs under LF and CRLF, and in the modes `Parse` and `None`; all but the Fix All test also run in `Diagnose` where they expect no fix.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyNoCodeFixForCommentsWithXmlThatCouldDocumentADeclarationInAnotherBuild` (first spec example; members a to d) | RH8401-006, RH8401-007, RH8401-009 | `VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode` | red |
| `VerifyNoCodeFixForACommentWithXmlBetweenBracesThatBranchesHold` (second spec example; member 3 of handover 10) | RH8401-006, RH8401-007, RH8401-009 | the same | red |
| `VerifyNoCodeFixForACommentWithXmlInFrontOfAnActiveBranchWithMoreDocumentation` (the auditor's input, `X` defined) | RH8401-006, RH8401-007, RH8401-009 | `VerifyNoCodeFixIsOffered` with the symbol | red |
| `VerifyNoCodeFixForACommentWithXmlInFrontOfTheOnlyConditionalDirective` | RH8401-006, RH8401-007, RH8401-009 | `VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode` | red |
| `VerifyNoCodeFixForACommentWithXmlBehindTheOnlyConditionalDirective` | RH8401-006, RH8401-007, RH8401-009 | the same | red |
| `VerifyNoCodeFixForRemarksNextToAConditionalDirective` (third spec example; member e, members 1 and 2 of handover 10, method body) | RH8401-006, RH8401-009 | the same | red |
| `VerifyNoCodeFixForRemarksNextToEveryKindOfConditionalDirective` | RH8401-006, RH8401-009 | the same | red |
| `VerifyNoCodeFixForRemarksThatDocumentNothingBehindADelimitedComment` (fourth spec example) | RH8401-006, RH8401-009 | the same | red |
| `VerifyNoCodeFixForRemarksThatDocumentNothingBehindACommentWithXml` | RH8401-006, RH8401-007, RH8401-009 | the same | red |
| `VerifyFixIsOfferedForRemarksThatCodeSeparatesFromConditionalDirectives` (fifth spec example) | RH8401-006, RH8401-009 | `VerifyCodeFixInEveryDocumentationMode` | green |
| `VerifyFixIsOfferedWhereASingleStatementSeparatesTheRemarkFromTheDirective` | RH8401-006, RH8401-009 | the same | green |
| `VerifyFixIsOfferedBehindCommentsWithoutDocumentationInADocumentWithAConditionalDirective` | RH8401-006, RH8401-009 | the same | green |
| `VerifyFixIsOfferedForACommentWithXmlInADocumentWithOtherDirectives` (sixth spec example) | RH8401-006, RH8401-007, RH8401-009 | the same | green |
| `VerifyFixIsOfferedWhereTextOnlyLooksLikeAConditionalDirective` | RH8401-006, RH8401-007, RH8401-009 | the same | green |
| `VerifyFixAllLeavesCommentsWithheldForAConditionalDirectiveAsTheyAre` | RH8401-006, RH8401-007, RH8401-009 | `Verify` with marked fixed state | red |

The nine red `VerifyNoCodeFix...` tests match every diagnostic and fail because one action is offered. The red Fix All test matches every diagnostic and fails because the withheld comments are converted.

Harness check: in a disposable worktree, now deleted, all 71 tests were green with a trial change, so no fixture or helper blocks a red test. The expected values come from RH8401-009, not from that trial.

## Not covered, and why

- The same shapes without a conditional directive are pinned by `VerifyFixIsOfferedWhereItLeavesTheDocumentationAsItIs` and `VerifyFixIsOfferedForARemarkThatDocumentsNothingBetweenDocumentationComments` (the fix is offered). A comment detached by `#pragma` is also pinned by `VerifyCommentDetachedByADirectiveIsReportedAndFixed`.
- An `#elif` or `#else` without another conditional directive next to the comment: every `#elif` or `#else` test cell also has the `#if` or `#endif` of its group in the same trivia, because the group's excluded branch is not code. No input can separate them in these positions.
- Cost of the code fix: not measured, as in `04-test-implementer.md`. The cost test covers the analyzer, which this round does not change, so it was not run again.
- The other failure classes: as dismissed in `04-test-implementer.md`; the round adds no edit and no formatter call.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8401"`
- `scripts/test.sh --project architecture`: 368 passed. Afterwards only two comment lines in the Fix All fixture were added.

## Follow-up candidates

_None._
