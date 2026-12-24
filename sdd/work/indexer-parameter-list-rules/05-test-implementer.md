Role: test implementer
Commit: 4ba620a
Verdict: tests written

All paths below are under `tests/Reihitsu.Analyzer.Test/Formatting/`. Every test runs under LF and CRLF.

Two abstract bases hold the tests that are the same for every rule; the five `RH510x…IndexerTests` classes derive from them, so each shared test runs once per rule. A shared fixture marks the diagnostics of all five rules (`{|RH5105,RH5109:[|}` marks a token two rules report); each class keeps only its own marks, so it also verifies that its rule is silent at the marks of the others.

- `IndexerParameterListTestsBase` (on `BatchCodeFixTestsBase`): RH5105 to RH5109.
- `IndexerParameterListGapTestsBase` (on the former): RH5105 to RH5108, which judge one gap.

## Tests

"Fails" means: the expected diagnostics are missing. 294 cases: 281 fail, 13 pass.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| Base: `ListIsReportedUnlessTheIndexerHasAnExpressionBody` | SHARED-JOIN-004 (all three examples but the accessor one); FC-003 | `Verify` | Fails |
| Base: `ListIsReportedForEveryFormOfAccessor` | SHARED-JOIN-004; FC-003 | `Verify` | Fails |
| Base: `ListWithFewerThanTwoParametersIsReportedForItsBrackets` | SHARED-JOIN-004; FC-003 | `Verify`, compiler diagnostics off (CS1551) | Fails; passes for RH5107 and RH5109, which must stay silent |
| Base: `ListWithEveryMistakeIsLaidOutInEveryKindOfContainer` | SHARED-JOIN-004, SHARED-JOIN-005; FC-007, FC-008, FC-016, FC-024, FC-027 | `VerifyFixAllInOneIterationWithEndOfLine` | Fails |
| Base: `LineBreakInsideAParameterThatTheLayoutJoinsGivesOneLine` (5 rows) | SHARED-JOIN-005; FC-010, FC-013 | `VerifyCodeFixWithEndOfLine`, `AssertFormattingChangesNothing` | Fails |
| Base: `ParameterThatStillSpansLinesGivesOneParameterPerLine` (3 rows) | SHARED-JOIN-005; FC-022 | `VerifyCodeFixWithEndOfLine` | Fails |
| Base: `VerbatimStringThatSpansLinesKeepsItsContent` | SHARED-JOIN-005; FC-022 | `VerifyCodeFixWithEndOfLine` | Fails |
| Base: `SpecExampleListWithACommentOrAParameterThatSpansLinesIsReportedWithoutAFix` | SHARED-JOIN-004, SHARED-JOIN-005; FC-021 | `VerifyNoCodeFixIsOffered` | Fails |
| Base: `FormattedListsWithoutAFixAreNotReported` | SHARED-DIAG-010, SHARED-JOIN-004; FC-013 | `Verify`, `Format` | Fails |
| Base: `CommentOrDirectiveInTheListWithholdsTheFix` (13 rows, with and without `DEBUG`) | SHARED-JOIN-001, SHARED-JOIN-004; FC-004, FC-005, FC-019, FC-020, FC-021 | `VerifyNoCodeFixIsOffered`, or `Verify` for the rule that judges the gap | Fails; the 4 rows in which the rule under test judges the gap pass |
| Base: `CommentsAroundTheListKeepTheFix` | SHARED-JOIN-004, SHARED-JOIN-005; FC-021 | `VerifyCodeFixWithEndOfLine` | Fails |
| Base: `GetFixAllScenario`, three indexers | SHARED-FIX-001, SHARED-FIX-002 (inherited tests); FC-008 | `BatchCodeFixTestsBase` | Fails; the inherited `CodeFixProvidesFixAllProvider` passes |
| Gap base: `GapWithACommentOrADirectiveIsNotReported` (12 rows, each next to the reported gap without trivia) | SHARED-JOIN-001, SHARED-JOIN-004; FC-003, FC-005, FC-019 to FC-021 | `Verify` | Fails |
| RH5105: `OpeningBracketBelowThisIsReportedAndJoined` | RH5105-001, RH5105-002, RH5105-003, SHARED-JOIN-004, SHARED-JOIN-005 | `VerifyCodeFixWithEndOfLine` | Fails |
| RH5105: `ParameterThatSpansLinesFromTheLineOfTheOpeningBracketWithholdsTheFix` | RH5105-005, SHARED-JOIN-004 | `VerifyNoCodeFixIsOffered` | Fails |
| RH5105: `ParametersThatEndOnTheLineOfTheOpeningBracketKeepTheFix` | RH5105-005, SHARED-JOIN-004, SHARED-JOIN-005; FC-003 | `VerifyCodeFixWithEndOfLine` | Fails |
| RH5105, RH5106: `SyntaxErrorKeepsTheListFromBeingReported` | RH5105-001 or RH5106-001, SHARED-JOIN-002, SHARED-JOIN-004 | `Verify` | Fails |
| RH5106: `ClosingBracketBelowTheLastParameterIsReportedAndJoined` | RH5106-001, RH5106-002, RH5106-003, SHARED-JOIN-004, SHARED-JOIN-005 | `VerifyCodeFixWithEndOfLine` | Fails |
| RH5106: `ListWithOneParameterPerLineIsPutOnOneLine` | RH5106-003, SHARED-JOIN-005 | `VerifyCodeFixWithEndOfLine` | Fails |
| RH5106: `ClosingBracketOfAListWithoutParametersIsReportedAndJoined` | RH5106-001, RH5106-003, SHARED-JOIN-004 | `Verify` with fixed source, compiler diagnostics off | Fails |
| RH5106 to RH5109: `CommentOnTheLineOfThisKeepsTheFix` | RH5106-004, RH5107-004, RH5108-004, or RH5109-004, SHARED-JOIN-004 | `VerifyCodeFixWithEndOfLine` | Fails |
| RH5107: `CommaBelowItsParameterIsReportedAndJoined` | RH5107-001, RH5107-003, SHARED-JOIN-004, SHARED-JOIN-005 | `VerifyCodeFixWithEndOfLine` | Fails |
| RH5107: `SpecExampleFixPutsTheListOnOneLineWhereNoParameterSpansLines` | RH5107-003, SHARED-JOIN-005 | `VerifyFixAllInOneIterationWithEndOfLine` | Fails |
| RH5107: `OneFixCorrectsEveryCommaOfTheList` | RH5107-001, RH5107-003, SHARED-JOIN-004, SHARED-JOIN-005; FC-008 | `Verify`, one iteration each | Fails |
| RH5107, RH5109: `SyntaxErrorWithholdsTheFix` | SHARED-FIX-011, SHARED-JOIN-004 | `VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded` | Fails |
| RH5108: `SyntaxErrorWithholdsTheFix` | RH5108-005, SHARED-JOIN-004 | same | Fails |
| RH5108: `FirstParameterBelowTheOpeningBracketIsReportedAndJoined` | RH5108-001, RH5108-003, SHARED-JOIN-004, SHARED-JOIN-005 | `VerifyCodeFixWithEndOfLine` | Fails |
| RH5108: `EmptyFirstParameterIsNotReported` | RH5108-002, SHARED-JOIN-004 | `Verify`, compiler diagnostics off | Fails |
| RH5109: `ParametersThatShareALineOfAWrappedListAreReportedAndJoined` | RH5109-001, RH5109-003, SHARED-JOIN-004, SHARED-JOIN-005 | `VerifyCodeFixWithEndOfLine` | Fails |
| RH5109: `FixJoinsAParameterThatSpansLinesFromTheLineOfTheOpeningBracket` | RH5109-001, RH5109-003, SHARED-JOIN-004, SHARED-JOIN-005 | `VerifyCodeFixWithEndOfLine` | Fails |
| RH5109: `DirectiveBetweenParametersIsReportedWithoutAFix` | RH5109-004, SHARED-JOIN-004; FC-020 | `VerifyNoCodeFixIsOffered` | Fails |

Existing tests: `ListsWithoutAParameterInParenthesesAreNotReported` (RH5108) keeps its assertion; only its documentation comment now says "of an indexer with an expression body" (FC-031). No other existing test asserts an output the spec diff changes.

What was established while the change is not built:

- No failure is a compiler error of a marked source: each counts zero diagnostics of any kind. A test stops at its first missing diagnostic, so its later assertions about a fix have not run yet.
- The container fixture and both its fixed forms (the `[` joined, the `[` on its line) compile (`scripts/compile-fixture.sh`), as do the lists without a fix and their formatted form.
- `scripts/format.sh --force` turns the lists without a fix into exactly the `formattedData` of `FormattedListsWithoutAFixAreNotReported`.
- The layouts of a parameter that spans lines are written from SHARED-JOIN-005 and RH5108-003; the skeptic's table gives the same layouts for the rows it lists.

## Not covered, and why

- **RH5419 stays (candidate 1, 2, 3).** Its reports on wrapped lists of indexers with an expression body are pinned in `RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedAnalyzerTests`.
- **Formatter output (all phases).** Unchanged; pinned by `IndexerParameterListLayoutTests`.
- **Texts of answer 4A.** Pinned by `AnalyzerPackageMetadataTests`, `AnalyzerResourcesTests`, and `CodeFixResourcesTests`.
- **FC-046.** Not covered for an indexer: the skeptic finds no new walk, and `ParameterListLayoutCodeFixCostTests` and the cost tests of RH5107 and RH5109 pin the fixes for a method's list. If the implementation adds a walk of its own, this no longer holds.
- **Documentation mode `None` and `Diagnose`** for a comment in an indexer's list: covered in mode `Parse` only; the existing `DocumentationCommentInTheListWithholdsTheFixInEveryDocumentationMode` tests pin the other modes for a method's list. No static proof exists before the code does.
- **`[A]⏎[B]⏎int b`, `2` in column 0, and the remaining joined rows of the skeptic's table:** one row per group was asked for; what happens inside a parameter is the formatter's and unchanged.
- **Comments on one line in a judged gap** (`this /* c */ [`): the token is on the line of the one in front, so no rule judges it.
- **FC-038 to FC-043:** no shape is declared unsupported. **FC-018, FC-036, FC-045:** no rename, no type decision.
- **Decision 7 (`ParameterListParentPolicy`):** no diagnostic changes; the existing `VerifyRemainingDirectParameterListParentsAreDetected` tests of RH5105 and RH5106 cover the owners.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~IndexerTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5108ParameterListMustFollowDeclarationAnalyzerTests"
scripts/test.sh --project architecture
```

Results: 281 failed and 13 passed of 294; 117 passed; 367 passed (SHARED-JOIN-004 and SHARED-JOIN-005 are now covered).

## Follow-up candidates

_None._
