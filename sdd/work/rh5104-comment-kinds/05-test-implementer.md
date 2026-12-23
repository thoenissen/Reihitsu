Role: test implementer
Commit: 2f97b53 (production code as on 1787428)
Verdict: tests written

All new tests are in two new classes under `tests/Reihitsu.Analyzer.Test/Formatting/`: `RH5104CommentsMustBeOnTheirOwnLineCommentKindTests` and, in the `Cost` category, `RH5104CommentsMustBeOnTheirOwnLineAnalysisCostTests`. The cost class is entered in the list of `CostTestCategoryTests` in `Reihitsu.ArchitectureTests`, which requires it.

## Tests

Each test of the first class has one row per documentation mode (`None`, `Parse`, `Diagnose`) and runs under LF and CRLF:

- `VerifyDiagnostics`: exactly the marked comments are reported.
- `VerifyNoCodeFixIsOffered`: exactly the marked comments are reported, and none has a fix, in every mode, because RH5104-008 says its verdict does not depend on the mode.
- `VerifyMovedComments`: in `Parse` and `Diagnose`, the fix and Fix All give the fixed source exactly, and only the marked comments stay reported. In `None`, which no host passes to a code fix, only the diagnostics of the source and of the fixed source are checked (decision 8).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CommentsThatDocumentNothingAreReported` | RH5104-001 | `VerifyDiagnostics` | fails in Parse, Diagnose; passes in None |
| `CommentsNextToAMultiLineInterpolatedStringAreReported` | RH5104-001, RH5104-002 | `VerifyDiagnostics` | fails in all modes |
| `CommentsOnTheLinesOfAMultiLineInterpolatedStringAreReportedWhereverTheyStand` | RH5104-001, RH5104-002 | `VerifyDiagnostics` | fails in all modes |
| `CommentsInsideAMultiLineInterpolatedStringAreNotReported` | RH5104-002 | `VerifyDiagnostics` | passes |
| `DocumentationCommentsOnTheLineOfCodeAreNotReported` | RH5104-002 | `VerifyDiagnostics` | fails in None; passes in Parse, Diagnose |
| `DocumentationCommentsBehindAnOpeningOrClosingBraceAreNotReported` | RH5104-002 | `VerifyDiagnostics` | fails in None; passes in Parse, Diagnose |
| `DocumentationCommentsBehindAUsingDirectiveAreNotReported` | RH5104-002 | `VerifyDiagnostics` | fails in None; passes in Parse, Diagnose |
| `DocumentationCommentsBehindAFileScopedNamespaceAreNotReported` | RH5104-002 | `VerifyDiagnostics` | fails in None; passes in Parse, Diagnose |
| `DocumentationCommentsBehindAFileAttributeListAreNotReported` | RH5104-002 | `VerifyDiagnostics` | fails in None; passes in Parse, Diagnose |
| `DocumentationCommentsInFrontOfADirectiveAreNotReported` | RH5104-002 | `VerifyDiagnostics` | fails in None; passes in Parse, Diagnose |
| `DocumentationStyleCommentsOfDirectivesAreNotReported` | RH5104-002 | `VerifyDiagnostics` | passes |
| `ACommentBehindTheDocumentationOnTheDeclarationLineIsReportedWithoutFix` | RH5104-002, RH5104-007 | `VerifyNoCodeFixIsOffered` | fails in None; passes in Parse, Diagnose |
| `OnlyTheFirstLineOfADocumentationCommentRunIsReportedAndMoved` | RH5104-003, RH5104-004 | `VerifyMovedComments` | fails in Parse, Diagnose; passes in None |
| `CommentsThatDocumentNothingAreMovedAboveTheirLine` | RH5104-004 | `VerifyMovedComments` | fails in Parse, Diagnose; passes in None |
| `CommentsInsideAStatementAreMovedAboveIt` | RH5104-001, RH5104-004, RH5104-008 | `VerifyMovedComments` | fails in Parse, Diagnose; passes in None |
| `CommentsNextToAMultiLineInterpolatedStringAreMovedOnlyInFrontOfIt` | RH5104-004, RH5104-006 | `VerifyMovedComments` | fails in all modes |
| `CommentsInFrontOfAMultiLineLiteralAreMoved` | RH5104-006 | `VerifyMovedComments` | fails in all modes |
| `NoFixIsOfferedForACommentBehindAMultiLineInterpolatedString` | RH5104-006 | `VerifyNoCodeFixIsOffered` | fails in all modes |
| `NoFixIsOfferedWhereTheMovedCommentWouldDocumentADeclaration` | RH5104-008 | `VerifyNoCodeFixIsOffered` | fails in all modes |
| `NoFixIsOfferedForACommentInsideTheFirstLineOfADeclaration` | RH5104-001, RH5104-008 | `VerifyNoCodeFixIsOffered` | fails in all modes |
| `NoFixIsOfferedWhenADirectiveSeparatesTheCommentFromLaterDocumentation` | RH5104-001, RH5104-008 | `VerifyNoCodeFixIsOffered` | fails in all modes |
| `NoFixIsOfferedForSeveralCommentsInFrontOfADocumentedMemberBehindAnotherMember` | RH5104-001, RH5104-002, RH5104-007, RH5104-008 | `VerifyNoCodeFixIsOffered` | fails in all modes |
| `CommentsAreMovedWhereTheirLineDoesNotStartADeclaration` | RH5104-008 | `VerifyMovedComments` | fails in Parse, Diagnose; passes in None |
| `CommentsOnALaterLineOfADeclarationAreMoved` | RH5104-001, RH5104-008 | `VerifyMovedComments` | fails in Parse, Diagnose; passes in None |
| `ACommentBehindTheFirstTopLevelStatementIsMoved` | RH5104-008 | `VerifyMovedComments` | fails in Parse, Diagnose; passes in None |
| `ACommentBehindTheLastTypeOfANamespaceIsMoved` | RH5104-001, RH5104-008 | `VerifyMovedComments` | fails in Parse, Diagnose; passes in None |
| `ACommentBehindAUsingDirectiveInFrontOfADirectiveIsMoved` | RH5104-001, RH5104-008 | `VerifyMovedComments` | fails in Parse, Diagnose; passes in None |
| `ACommentBehindAFileAttributeListAtTheEndOfTheFileIsMoved` | RH5104-001, RH5104-008 | `VerifyMovedComments` | fails in Parse, Diagnose; passes in None |
| `CommentsInFrontOfADocumentedDeclarationAreMovedAndTheDocumentationStays` | RH5104-002, RH5104-007, RH5104-008 | `VerifyMovedComments` | fails in all modes |
| `ACommentThatWouldDocumentItsMemberStaysOnceTheCommentInFrontOfItHasMoved` | RH5104-007, RH5104-008 | `VerifyMovedComments` | fails in Parse, Diagnose; passes in None |
| `CommentsThatStartWithThreeStarsAreReportedAndMoved` | RH5104-009 | `VerifyMovedComments` | passes |
| `ThreeStarCommentsInsideDeclarationLinesAreReportedAndMoved` | RH5104-009 | `VerifyMovedComments` | passes |
| `ACommentThatStartsWithTwoStarsInFrontOfItsMemberIsNotReported` | RH5104-009 | `VerifyDiagnostics` | fails in None; passes in Parse, Diagnose |
| `CommentsThatOnlyResembleDocumentationAreMovedInFrontOfADeclaration` | RH5104-001, RH5104-008 | `VerifyMovedComments` | passes |
| `FixAllCorrectsEveryDiagnostic` (scenario of the new class) | FC-008 | `BatchCodeFixTestsBase` | fails |
| `ALongRunOfDocumentationCommentLinesBehindCodeIsAnalyzedInLinearTime` | FC-046, *Cost on the analyzer path* | `LinearCostVerifier` | fails in Parse; passes in None |
| `ManyDocumentationCommentsBehindStatementsAreAnalyzedInLinearTime` | FC-046, *Cost on the analyzer path* | `LinearCostVerifier` | fails in Parse; passes in None |
| `ManyDelimitedDocumentationCommentsInFrontOfOneDeclarationAreAnalyzedInLinearTime` | FC-046, *Cost on the analyzer path* | `LinearCostVerifier` | fails in None, Parse |
| `ACommentInFrontOfADeepExpressionIsAnalyzedInLinearTime` | FC-046, *Cost on the analyzer path* | `LinearCostVerifier` | fails in Parse; passes in None |

Results: 60 of the 102 mode rows and the Fix All scenario fail, plus 5 of the 8 cost rows. The 52 RH5104 tests that existed before all pass, and so do all 367 architecture tests, the requirement coverage of RH5104-008 and RH5104-009 included.

How the failures were checked:

- Every failure is a number of diagnostics that differs from the markup, or, in `None`, a fix offered where none may be. No fixture has a compile error.
- The expected results of the `VerifyMovedComments` tests were compared with what today's fix does in `None`, where today's analyzer reports the same comments. They match under LF and CRLF, except for the tests whose diagnostics or offered fixes the change alters. The change of the helper used for this is not committed.
- The cost inputs exceed the bound of 20 when the work is quadratic: over the size step of the tests, the existing `CommentPositionUtilities.IsOrdinaryComment` alone takes 6 ms and 405 ms for the many `/** */` comments (ratio 66), and 6 ms and 471 ms for the deep call chain (ratio 73). An analysis that takes that time for each such input fails these two tests.

## Not covered, and why

- First example of RH5104-001 and of RH5104-002, RH5104-005, RH5104-007: unchanged, and pinned piece by piece in `RH5104CommentsMustBeOnTheirOwnLineAnalyzerTests` (field, expression, leading, line-break-carrying, and one-line hole comments; `#endregion` and `#if` comments; own-line comments; multi-line holes; `VerifyRelocated…`, `VerifyCodeFixIsOfferedOnlyForTheFirstCommentOfALine`).
- The literals and the comment behind a following `+` in the first example of RH5104-006: pinned by the `VerifyNoCodeFixIsOfferedWhenTheLineStarts…` tests. The new case, directly behind the string, is covered.
- Change-doc examples: the same comments are covered by the tests of the spec examples; the mixed string case is `CommentsNextToAMultiLineInterpolatedStringAreMovedOnlyInFrontOfIt`.
- Existing tests that assert a changed output: none. `rg RH5104` over the test projects finds only the analyzer and the formatter test class. The two tests with a `/** */` comment (`VerifyNoDiagnosticsFor…BehindDelimitedDocumentationComment`) keep their result, because no code is on that line. No test was changed.
- Formatter parity: the formatter is not involved (`03-skeptic.md`, *Surfaces*).
- Directive in the gap: a directive cannot share the comment's line. A directive between the comment and the next declaration is covered on both sides, documented and not.
- *Documentation-comment ownership*: the fix moves no declaration. The positions of the comment in front of, behind, and below an attribute list, among the modifiers, and in front of a declaration without either are covered.
- Cost of the code fix: it runs once per offered comment, and the many-comments cell is on the analyzer. Expression depth is covered by a call chain; nesting of parentheses or braces adds no other walk from the comment to the root.
- FC-006, FC-018, FC-023 to FC-025, FC-028, FC-029, FC-036, FC-045: the change builds no syntax, renames nothing, reads no type, and does not format.
- FC-010 to FC-012, FC-014, FC-038 to FC-043: no formatter phase changes.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5104"
scripts/test.sh --project cost --filter "FullyQualifiedName~RH5104"
scripts/test.sh --project architecture
```

The first command leaves the cost class out; only the second one runs it.

No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## Follow-up candidates

_None._
