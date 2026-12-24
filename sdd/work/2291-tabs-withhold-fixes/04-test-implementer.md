Role: test implementer
Commit: 6a80d04
Verdict: tests written

All of them pass on the current code: the shared check of SHARED-FIX-015 is already there. What is left in production code is the retired provider check of RH5111-007 (`HasTabInsideLineInFrontOfAssignment`), which no test needs.

Two sides: "tab and space" below means that the test asserts that no fix is offered with the tab, and the exact fix result with a space in its place. One space per tab keeps `main`'s columns, so `main`'s expected values stand unchanged on the space side.

## Tests

`RH5111` = `RH5111AssignmentsMustHaveProperLineBreaksTabFixGuardTests`, `RH5308` = `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyLoneOperatorTests`, `RH6025` = `RH6025CommentsMustNotTouchCodeAnalyzerTests`. Every test runs under LF and CRLF, except the Fix All scenario.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH5111 `IndentingTabsAndATabInTheAssignmentWithholdTheFix` | RH5111-004, RH5111-006, SHARED-FIX-015 | `VerifyNoCodeFixIsOffered`, `VerifyFixAllInOneIterationWithEndOfLine` | green; tabs, and four spaces per tab |
| RH5111 `WrappedReceiverIndentedWithTabsWithholdsTheFix` | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | green |
| RH5111 `TabInsideALineOfTheChainInFrontOfTheAssignmentWithholdsTheFix` (34 rows) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | green |
| RH5111 `TabElsewhereInTheCodeWithholdsTheFix` (9 rows) | RH5111-006, SHARED-FIX-015 | `VerifyATabWithholdsTheFixAndASpaceKeepsIt` (new, in the class) | green; tab and space |
| RH5111 `TabInATextInFrontOfTheAssignmentKeepsTheFix` (3 rows) | RH5111-006, SHARED-FIX-015 | `VerifyStatementUnderBothLineEndings` | green |
| RH5111 `TabInsideAnAssignmentThatIsNotBehindAConditionalAccessWithholdsTheFix` | RH5111-004, SHARED-FIX-015 | as the 9 rows | green; tab and space |
| RH5111 `SpacesInFrontOfTheAssignmentKeepTheFix` (3 rows) | RH5111-006 | `VerifyStatementUnderBothLineEndings` | green |
| RH5111 `SpacesInFrontOfAnAssignmentWithoutAWrappedLinkKeepTheFix` (2 rows) | RH5111-004 | the same | green |
| RH5111 `TabInFrontOfSomeAssignmentsWithholdsEveryFixOfTheDocument` | RH5111-004, RH5111-006, SHARED-FIX-002, SHARED-FIX-015 | as the first | green; tab and space |
| RH5111 `TabInFrontOfTheOuterAssignmentWithholdsTheInnerFix` | RH5111-004, SHARED-FIX-006, SHARED-FIX-015 | `VerifyNoCodeFixIsOffered`, `TryApplyCodeFixAtAsync` | green; tab and space |
| RH5111 `FixAllCorrectsEveryDiagnostic` (`GetFixAllScenario`) | none | `BatchCodeFixTestsBase` | green; indented with spaces |
| RH5308 `TabInFrontOfABranchThatSpansLinesWithholdsTheFix` | RH5308-008, SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | green |
| RH5308 `TabInFrontOfABranchOnOneLineWithholdsTheFix` | RH5308-008, SHARED-FIX-015 | and `VerifyCodeFixWithEndOfLine` | green; tab and space |
| RH6025 `ATabInTheCodeWithholdsTheFix` (new) | RH6025-004, SHARED-FIX-015 | the same | green; tab and space |
| RH6025 `ATabInTheCommentKeepsTheFix` (new) | RH6025-004, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | green |

The tests can fail: in a separate worktree with `IsWithheldForReportedTabs` set to `false` and the RH5111 provider's check taken out, exactly the 58 cases that expect no fix for a tab failed, and the other 88 of the three classes passed. The worktree is removed.

## `main`'s tests, one by one

| Test of `main` | Now | What it pinned beside the tab |
|---|---|---|
| `SpecExampleTabInsideALineInFrontOfTheAssignmentWithholdsTheFix` | removed: the spec example is gone, and each of its five statements is a row of `TabInsideALineOfTheChain...` | Five diagnostics of one document, all without a fix: `TabInFrontOfSomeAssignmentsWithholdsEveryFixOfTheDocument` |
| `TabInsideALineOfTheChainInFrontOfTheAssignmentWithholdsTheFix` | tag only | - |
| `SpecExampleIndentingTabsAndATabInTheAssignmentKeepTheFix` | turned around, renamed | Layout, Fix All in one iteration: the space side |
| `WrappedReceiverIndentedWithTabsKeepsTheFix` | turned around, renamed | Layout: row *On an earlier line than the anchor* of `SpacesInFrontOfTheAssignmentKeepTheFix`, the same statement with spaces |
| `TabElsewhereKeepsTheFix` | split: 9 rows turned around, 3 rows kept | Layout of the 9 rows: the space side, same expected values |
| `TabInsideAnAssignmentThatIsNotBehindAConditionalAccessKeepsTheFix` | turned around, renamed | Layout: the space side |
| `SpacesInFrontOfTheAssignmentKeepTheFix` | split by requirement; rows unchanged | - |
| `FixAllLeavesAnAssignmentBehindATabAsWritten` | turned around, renamed | Layout of the corrected assignments, single fixes equal to Fix All: the space side. That Fix All leaves a withheld diagnostic and corrects others now holds only between documents: `RH5103...TabTests.FixAllLeavesADocumentWithATabUnchanged`, the same `DocumentOrderFixAllProvider` |
| `InnerFixIsOfferedWhileATabWithholdsTheOuterFix` | turned around, renamed | The inner fix leaves the outer assignment as written and reported: the space side |
| `GetFixAllScenario` | tabs replaced by four spaces | - |
| RH5308 `TabInFrontOfABranchThatSpansLinesWithholdsTheFix` | tag only | - |
| RH5308 `TabInFrontOfABranchOnOneLineDoesNotWithholdTheFix` | turned around, renamed | The join: the space side, same expected value |

The helper `VerifyFixesLeaveWithheldDiagnostics` has no caller left and is removed.

## Not covered, and why

- The places of a tab, RH5601 turned off, a tab in another document, and Fix All across documents: `RH5103CodeMustNotContainMultipleStatementsOnOneLineTabTests` and the RH4109 tests pin them for the shared check, `ReihitsuCodeFixProviderBase`, from which the RH5111, RH5308, and RH6025 providers derive.
- Idempotency, comments, and directives in a gap: this step moves no layout.

## Commands

```shell
scripts/test.sh --project analyzer --configuration Debug --filter "FullyQualifiedName~.RH5111AssignmentsMustHaveProperLineBreaksTabFixGuardTests.|FullyQualifiedName~.RH5308ConditionalExpressionsShouldBeFormattedCorrectlyLoneOperatorTests.|FullyQualifiedName~.RH6025CommentsMustNotTouchCodeAnalyzerTests."
scripts/test.sh --project architecture --configuration Debug
```

Results: 146 passed; 367 passed.

## Follow-up candidates

_None._
