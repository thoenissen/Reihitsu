Role: test implementer
Commit: 1d6e7abeee6495f6703792380975966ba4b74981
Verdict: tests written

Every new test passes on the unchanged production code. Expected values come from SHARED-BRACE-002, SHARED-COMMENT-013, and SHARED-FIX-017 and the skeptic's inputs. No test was watched failing: the run changes no production code, and no earlier commit was built.

## Tests
Classes: `RH5405BracesMustNotBeOmittedAnalyzerTests` (inputs 1, 2, 4, 8, 9), `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzerTests` (11), `RH5407UseBracesConsistentlyAnalyzerTests` (13, 14).

"Every mode" is `VerifyCodeFixInEveryDocumentationMode`: single fix, Fix All in one iteration, and re-analysis, under LF and CRLF. "No fix" is `VerifyNoCodeFixIsOfferedInEveryDocumentationMode`: the modes `Parse`, `Diagnose`, and `None`, and ordinary comments, under LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| 1: RH5405 `DocumentationCommentAboveTheNextStatementStaysBelowTheBlockBehindABodyWithADocumentationComment` | SHARED-BRACE-002, SHARED-COMMENT-013 / FC-004, FC-021 | Every mode | pass |
| 2: RH5405 `DocumentationCommentDirectlyBelowADelimitedDocumentationCommentBehindTheBodyStaysBelowTheBlock` | SHARED-BRACE-002, SHARED-COMMENT-013 / FC-004, FC-021 | Every mode | pass |
| 4: RH5405 `BlankLineBehindABodyWithADocumentationCommentStaysBelowTheBlock` | SHARED-BRACE-002, SHARED-COMMENT-013 / FC-003 | Every mode | pass |
| 8: RH5405 `NoFixIsOfferedForABodyOnTheLineOfItsIfWithADocumentationCommentBehindIt` | SHARED-FIX-017 / FC-034 | No fix | pass |
| 9: RH5405 `DocumentationCommentsInAnInterpolatedStringStayOnTheirSidesOfTheBlock` | SHARED-BRACE-002, SHARED-COMMENT-013, SHARED-FIX-017 / FC-003, FC-034 | Every mode | pass |
| 11: RH5406 `DocumentationCommentAboveTheNextStatementStaysBelowTheBlockBehindAMultiLineBody` | SHARED-BRACE-002, SHARED-COMMENT-013 / FC-027 | Every mode | pass |
| 13: RH5407 `DocumentationCommentAboveTheElseStaysBelowTheBlockOfTheIfBody` | SHARED-BRACE-002, SHARED-COMMENT-013 / FC-016 | Every mode | pass |
| 14: RH5407 `DocumentationCommentAboveTheNextStatementStaysBelowTheBlockOfTheElseBody` | SHARED-BRACE-002, SHARED-COMMENT-013 / FC-016 | Every mode | pass |

## Scenarios (bug fix)
The issue's scenarios are tests 1 and 8 (its literal input). Neither gives the issue's reported output on this tree.

## Not covered, and why
- Inputs 3, 5, 6, 7, 10, and 12 of `01-skeptic.md`: left out by decision 3 in `00-lead.md`.
- The end of the method behind the comment: pinned by the three existing `DocumentationCommentsBehindThe...StayOnTheirLines` tests (RH5405's starts with `SpecExample`).
- Fix All over several diagnostics (FC-008): pinned for each rule by its `GetFixAllScenario`, without comments. With comments behind the bodies, RH5405's `SpecExampleDocumentationComments...` test covers two diagnostics.
- A directive behind the body (FC-020): pinned by `FixIsOfferedForAPragmaDirectiveBehindTheBody`, without a comment; with one it is input 6.
- Formatter classes (FC-010 to FC-014, FC-038 to FC-043), renames, and cost: no such code is changed.
- The shape under *Follow-up candidates* of `01-skeptic.md`: not pinned, as the lead's scope says.

## Commands
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5405BracesMustNotBeOmittedAnalyzerTests|FullyQualifiedName~RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzerTests|FullyQualifiedName~RH5407UseBracesConsistentlyAnalyzerTests"`: 212 passed, 0 failed
- `scripts/test.sh --project architecture`: 368 passed, 0 failed
- `scripts/format.sh` on the three test files: 0 of 3 changed

## Follow-up candidates
_None._
