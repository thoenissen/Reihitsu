Role: test implementer
Commit: 45c1fda6
Verdict: tests written

Counted as test cases (data rows): 97 are new or changed, 64 fail and 33 pass on the unchanged code. No existing case outside them fails in the classes run. Every mode/line-ending pair below is `Parse` and `None` under LF and CRLF unless stated.

## Tests

`E` is `RH3201EmptyLineBetweenCommentsTests`, `D` is `RH3201DetachedDocumentationCommentTests` (new class), `F` is the RH5034 test class, `B` is the RH7501 blank-line test class, `T` is the RH5412 analyzer test class, `C` is `DocumentingCommentUtilitiesTests` (new class, core).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `C.IsDocumentationCommentFollowsTheCompilerInEveryDocumentationMode` (13 rows, also asserts the parser's own verdict) | SHARED-COMMENT-001; FC-003 | direct call, `Parse`, `Diagnose`, `None` | 5 rows that start with `/***` fail, 8 pass |
| `E.EmptyLineNextToAnOrdinaryCommentLineIsNotReported` (3 new rows) | RH3201-002 | class helper | fail |
| `E.EmptyLineBetweenTwoOrdinaryCommentLinesOfOneKindIsNotReported` (3 new rows) | RH3201-002 | class helper | fail |
| `E.EmptyLineNextToADocumentationCommentThatAThreeStarCommentDetachesIsNotReported` (4 rows) | RH3201-002, SHARED-COMMENT-001 | class helper | fail |
| `E.EmptyLineNextToACommentThatDocumentsADeclarationIsReported` (5 new rows) | RH3201-001; FC-003 | class helper | the 2 rows "three-star comment further down" fail, 3 pass |
| `E.FixRemovesTheEmptyLineBehindADocumentationCommentAboveAThreeStarComment` | RH3201-001, RH3201-002, RH3201-005; FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `D.EmptyCommentThatDetachesADocumentationCommentIsReportedWithoutACodeFix` (4) | RH3201-009, SHARED-FIX-003 | `VerifyNoCodeFixIsOffered` | fail |
| `D.FixIsWithheldForEveryFormOfADetachingEmptyComment` (8 rows) | RH3201-009, SHARED-FIX-003; FC-016, FC-027 | `VerifyNoCodeFixIsOffered` | fail |
| `D.FixIsWithheldWhenTheDetachedCommentStandsBehindCode` (`Parse`, LF) | RH3201-009, SHARED-FIX-003; FC-021 | `VerifyNoCodeFixIsOffered` | fails |
| `D.FixAllLeavesTheEmptyCommentsThatDetachADocumentationComment` | RH3201-009, SHARED-FIX-003; FC-008 | `Verify` | fails |
| `D.FixIsOfferedWhereItLeavesTheDocumentationOfTheDeclarationUnchanged` (4) | RH3201-009; FC-003, FC-005, FC-019 | `Verify`, one Fix All iteration | pass, must stay |
| `D.FixIsOfferedNextToAnOrdinaryCommentThatLooksLikeDocumentation` (4) | RH3201-009, SHARED-COMMENT-001; FC-003 | `Verify`, one Fix All iteration | pass, must stay |
| `D`: the two tests of `BatchCodeFixTestsBase` | SHARED-FIX-001, SHARED-FIX-002 | base class | pass, must stay |
| `F.VerifyCommentThatStartsWithThreeStarsIsNoDocumentation` (2) | RH5034-001, SHARED-COMMENT-001 | `Verify` | fail |
| `F.VerifyDelimitedCommentThatIsNoDocumentationCommentIsReported` (4 rows, LF) | RH5034-001, SHARED-COMMENT-001; FC-003 | `Verify` | `/**/` passes, 3 rows fail |
| `F.VerifyNoDiagnosticForThreeStarCommentBetweenDetachedAndLaterDocumentationComment` (LF) | RH5034-001, SHARED-COMMENT-001 | `Verify` | passes, must stay |
| `B.VerifyCodeFixMovesADelimitedCommentThatStartsWithThreeStarsWithTheBreak` (4) | RH7501-004, SHARED-COMMENT-001 | `Verify` | fail |
| `B.VerifySpecificationExampleOfThreeStarCommentsNextToADelimitedDocumentationComment` (4) | RH7501-004, SHARED-COMMENT-001; FC-003 | `Verify` | fail |
| `B.VerifyCodeFixMovesBreakAtAThreeStarCommentAtEveryPlace` (4) | RH7501-004; FC-021 | `Verify` | fail |
| `B.VerifyCodeFixKeepsAThreeStarCommentThatSpansSeveralLinesAndDoesNotMove` (4) | RH7501-004; FC-004 | `Verify` | fail |
| `B.NoCodeFixWhenAThreeStarCommentThatSpansSeveralLinesWouldMoveWithTheBreak` (4) | RH7501-004; FC-003 | `VerifyNoCodeFixIsOffered` | pass, must stay |
| `B.NoCodeFixWhenADocumentationCommentStandsNextToAThreeStarCommentAtTheBreak` (4) | RH7501-004; FC-003 | `VerifyNoCodeFixIsOffered` | pass, must stay |
| `T.VerifySpecificationExampleOfCommentsThatAreNotDocumentationCommentsIsFixed` (2) | SHARED-EMPTY-008 | `VerifyEachCodeFixWithEndOfLine` | fail |
| `T.VerifyThreeStarCommentBetweenClosingBraceAndSemicolonKeepsTheFixInEveryDocumentationMode` (6 rows) | SHARED-EMPTY-008, SHARED-COMMENT-001; FC-004, FC-021 | class helper | fail |
| `T.VerifyThreeStarCommentBehindTheSemicolonKeepsTheFixInEveryDocumentationMode` (3 rows) | SHARED-EMPTY-012, SHARED-COMMENT-001 | class helper | fail |
| `T.VerifyDocumentationCommentNextToAThreeStarCommentWithholdsTheFixInEveryDocumentationMode` (2, LF) | SHARED-EMPTY-008, SHARED-EMPTY-012; FC-003 | `VerifyNoCodeFixIsOffered` | pass, must stay |

Existing tests whose expected result changed:

- `B.NoCodeFixWhenADelimitedCommentThatStartsWithThreeStarsStandsAtTheBreak` pinned the old output. Same input, now with the fixed result; renamed to `VerifyCodeFixMovesADelimitedCommentThatStartsWithThreeStarsWithTheBreak`.
- `T.VerifySpecificationExampleOfCommentsThatAreNotDocumentationCommentsIsFixed` gained class `N` of the changed example.

No other existing test asserts a changed output: `rg '/\*\*\*' tests` finds only tests of RH5104, RH6025, RH8301, and the formatter besides, whose outputs do not change.

The failures are the expected ones: a missing or additional RH3201 or RH5034 report, a fix that is not applied, or `No code fix may be offered`.

Satisfiability, checked in a throwaway clone outside the repository (deleted) with the changed text test and a prototype of the RH3201-009 guard: all 13 core cases and all 748 analyzer cases of the filter below pass. Every expected value was written from the specs before that run and none was changed after it.

## Not covered, and why

- Skeptic's input 6 (RH5104, then RH5034): no new test, as the skeptic states; the parts are pinned by `CommentsThatStartWithThreeStarsAreReportedAndMoved` and the RH5034 example.
- RH5413 to RH5416 and RH5418: they share `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase`, whose two calls of `DocumentingCommentUtilities.IsDocumentationComment` (`rg IsDocumentationComment src/Reihitsu.Analyzer.CodeFixes`) have no override per rule.
- RH5104-009 and SHARED-TOUCH-001: no output changes. `RH5104CommentsMustBeOnTheirOwnLineCommentKindTests` and `RH6025CommentsMustNotTouchCodeCommentKindTests.EveryKindOfOrdinaryCommentIsReported` pin them, in every documentation mode, also for the removal of `CommentTouchUtilities.IsReadAsDocumentation`.
- Mode `Diagnose` for the rules: covered at the one shared call site in `C`.
- RH3201-009 behind code on a line in the mode `None`: the comments are then trailing trivia of the token in front, and no known host passes `None` to a code fix (`sdd/policy.md`, *Supported inputs*).
- Kinds of declaration for RH3201-009: `DocumentingCommentUtilities.GetDeclarationStartingWith` decides them for every reader; one field and one field with an attribute list are covered.
- Formatter classes (FC-010 to FC-014) and unsupported shapes (FC-038 to FC-043): the formatter reads trivia kinds and does not change. FC-018, FC-022 to FC-025, FC-036, FC-045: no rename, literal, member kind, or type is involved.
- FC-046: no cost test. The withheld-fix check runs once per diagnostic when a fix is registered, next to the existing check that parses the whole file again.

## Commands

```shell
scripts/test.sh --project core --filter "FullyQualifiedName~DocumentingCommentUtilitiesTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~.RH3201|FullyQualifiedName~.RH5034|FullyQualifiedName~.RH7501|FullyQualifiedName~.RH5412"
scripts/test.sh --project architecture
```

Today: core 5 failed, 8 passed; analyzer 59 failed, 689 passed; architecture 368 passed, the coverage check of RH3201-009 included.

## Follow-up candidates

_None._
