Role: test implementer
Commit: 6928892 (specs of 25aace1); the tests are committed on top of it
Verdict: tests written

54 of 221 test cases of `~RH5103` are red, plus the one cost test. Every one of them fails on a missing diagnostic of the new behavior. All else is green. A marker `x2` means LF and CRLF as separate rows; the other code-fix rows run both inside.

File names below are shortened: A = `RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzerTests`, L = `…PredecessorLastLineTests` (new), T = `…TopLevelStatementTests` (new), K = `…AnalysisCostTests` (new, category `Cost`), F = `…FormatterTests`; all but F in `tests/Reihitsu.Analyzer.Test/Formatting/`, F in `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/`.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| A `SpecExampleMovedStatementsTakeColumnBelowTheLineOnWhichTheirListOpens` (changed: second `M();` behind the unbraced `if (x > 1)` marked and moved) | RH5103-003, SHARED-STMT-007 | `Verify` | red |
| A `VerifyStatementBehindLeadingEmptyStatementIsNotReported` (summary only: "ends" for "starts") | RH5103-001; FC-031 | `Verify` | green |
| L `SpecExampleEveryStatementIsComparedWithThePredecessorInItsOwnList` x2 | RH5103-001 | `Verify` | green |
| L `SpecExampleStatementOnThePredecessorsLastLineIsReported` x2 | RH5103-001; FC-003 | `Verify` | red |
| L `SpecExampleFixMovesTheStatementBehindAPredecessorThatSpansLines` x2 | RH5103-003, SHARED-STMT-007 | `VerifyFixAllInOneIterationWithEndOfLine` | red |
| L `SpecExampleSemicolonThatEndsThePredecessorIsNoEmptyStatementOfTheList` x2 | RH5103-001, RH5103-003 | same | green |
| L `StatementBehindEveryKindOfPredecessorThatSpansLinesIsReportedAndFixed` (9 rows: lambda argument, `do`, `try`, local function, block, `if`/`else`, raw string, `;` of a label, `;` of a loop) | RH5103-001, RH5103-003; FC-016, FC-022, FC-027 | `VerifyCodeFixWithEndOfLine` | red |
| L `SpecExampleEmptyStatementBehindAPredecessorThatSpansLinesWithholdsTheFix` x2 | RH5103-001, RH5103-004 | `VerifyNoCodeFixIsOffered` | red |
| L `SeveralEmptyStatementsBetweenTwoStatementsDoNotHideTheLaterOne` x2 | RH5103-001, RH5103-004 | same | red |
| L `EmptyStatementOnALineOfItsOwnOrInFrontOfTheListIsNoPredecessor` x2 | RH5103-001; FC-003 | `Verify` | green |
| L `FirstStatementOfASectionIsNotReportedBehindThePreviousSectionsLastStatement` x2 | RH5103-001; FC-003 | `Verify` | green |
| L `CommentInTheGapBehindAPredecessorThatSpansLinesWithholdsTheFix` | RH5103-001, RH5103-004; FC-019, FC-021 | `VerifyNoCodeFixIsOfferedInEveryDocumentationMode` | red |
| L `CommentOnAnEarlierLineOfThePredecessorDoesNotWithholdTheFix` x2 | RH5103-003, SHARED-FIX-017 | `VerifyCodeFixWithEndOfLine` | red |
| L `CommentOnTheSharedLineWithholdsTheFixBehindAPredecessorThatSpansLines` x2 | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | red |
| L `DirectiveInsideThePredecessorDoesNotWithholdTheFix` x2 | RH5103-001, RH5103-003; FC-020 | `VerifyCodeFixWithEndOfLine` | red |
| L `SpecExampleNoFixInABlockWhoseBraceIsOnTheLineOnWhichThePredecessorStarts` x2 | RH5103-001, RH5103-005 | `VerifyNoCodeFixIsOffered` | red |
| L `NoFixInAMethodBodyOrAnIfBlockWhoseBraceIsOnTheLineOnWhichThePredecessorStarts` x2 | RH5103-005 | same | red |
| L `FixIsOfferedWhereThePredecessorStartsBelowTheLineOfTheOpeningBrace` x2 | RH5103-003, RH5103-005; FC-003 | `VerifyCodeFixWithEndOfLine` | red |
| L `FixAllMovesAStatementInsideAndBehindAReportedStatementThatSpansLines` x2 | RH5103-003, SHARED-FIX-002; FC-007, FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | red |
| L `StatementBehindAMultiLineStringInsideANonVerbatimInterpolationIsNotReportedBeforeCSharp11` x2 | RH5103-006 | `Verify`, compiler diagnostics off (CS8967) | green |
| L `StatementBehindAMultiLineStringInsideANonVerbatimInterpolationIsReportedFromCSharp11` x2 | RH5103-006 | `Verify` | red |
| L `FixAllCorrectsEveryDiagnostic` (three statements on a line, the middle one spans lines) | SHARED-FIX-001, SHARED-FIX-002 (tags of the base class) | `GetFixAllScenario` | red |
| T `SpecExampleTopLevelStatementOnThePredecessorsLastLineIsReported` x2 | RH5103-001 | `Verify`, console application | red |
| T `SpecExampleTopLevelStatementIsMovedToTheFirstColumn` x2 | RH5103-003 | private `VerifyTopLevelCodeFixes` (Fix All in one iteration, and each single fix on the raw text; FC-009, FC-017) | red |
| T `SpecExampleCommentOrEmptyStatementInFrontOfATopLevelStatementWithholdsTheFix` x2 | RH5103-001, RH5103-004 | `VerifyNoCodeFixIsOffered` | red |
| T `CommentOrSeveralEmptyStatementsBehindATopLevelPredecessorThatSpansLinesWithholdTheFix` x2 | RH5103-001, RH5103-004 | same | red |
| T `BlocksAndLocalFunctionsAreTopLevelStatementsAsPredecessorAndAsReportedStatement` x2 | RH5103-001, RH5103-002, RH5103-003; FC-016 | `VerifyTopLevelCodeFixes` | red |
| T `StatementsInsideTopLevelStatementsAndTypesKeepTheColumnOfTheirOwnList` x2 | RH5103-001, RH5103-003; FC-027 | same | red |
| T `CodeInFrontOfTheFirstTopLevelStatementAndATypeBehindTheLastOneAreNotReported` x2 | RH5103-001; FC-003 | `Verify` | green |
| T `NoFixInALambdaBlockOfATopLevelStatementWhoseBraceIsOnTheLineOnWhichThePredecessorStarts` x2 (change doc entry 3) | RH5103-005 | `VerifyNoCodeFixIsOffered` | red |
| T `FixAllCorrectsEveryDiagnostic` | SHARED-FIX-001, SHARED-FIX-002 (tags of the base class) | `GetFixAllScenario` | red |
| K `ManyTopLevelStatementsAreAnalyzedInLinearTime` | FC-046, no requirement | `AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync` | red (0 of 1000 diagnostics) |
| F `FormatterSplitsAStatementOffThePredecessorsLastLine` | RH5103-001, FMT-BREAK-006; FC-013 | `VerifyFormatter` | red |
| F `FormatterSplitsTopLevelStatements` | RH5103-001, FMT-BREAK-006; FC-013 | `VerifyFormatter` | red |
| F `FormatterKeepsAStatementBehindAnEmptyStatementThatStaysReported` | RH5103-001, SHARED-DIAG-010; FC-013 | `VerifyFormatterKeepsReportedShape` | red |
| `LineBreakRequirementTests.SpecExampleTopLevelStatementsSharingALineAreSplit` (Formatter.Test) | FMT-BREAK-006 | `AssertRuleResult` (LF, CRLF, second pass) | green |
| `OneLineClassBodyMembersFullPipelineTests.SeparatesTopLevelStatements` (tag added) | FMT-BREAK-006, FMT-BREAK-007 | same | green |
| `OneLineClassBodyMembersFullPipelineTests.KeepsEmptyTopLevelStatementOnSharedLine`, `.KeepsStatementAfterEmptyTopLevelStatementOnSharedLine` (tag added) | FMT-BREAK-006 | same | green |
| `CostTestCategoryTests` (ArchitectureTests): K added to its list of cost classes | tooling | none | green |

The cost test measures syntax-node actions; a rule that analyzed the list in a syntax-tree action would need the other method of `AnalysisCostVerifier`.

**Harness check.** The expected values come from the specs and were written before any run. To show that a red test can pass and does not fail in its own harness, all `~RH5103` tests (221), the cost test, and `RH5104CommentsMustBeOnTheirOwnLineAnalyzerTests` ran in a disposable copy under `/tmp` with a throwaway version of the rule: all pass. Nothing of the copy is in the branch, and it is no evidence for the implementation. One fixture was corrected after that run: `FormatterKeepsAStatementBehindAnEmptyStatementThatStaysReported` wrote `; ;`, and FMT-SPACE removes the space in front of a `;`, so its source is now `;;`. No other expected value changed.

## Scenarios (bug fix)

_N/A_ (behavior change).

## Not covered, and why

- Existing tests whose output changes: of the tests that name RH5103 (`rg RH5103 tests`), only the one listed in A. The `~RH5103` tests and the RH5104 test ran in the disposable copy; `ReportedTabCheckCostTests` and `CommentOnChangedLineCheckCostTests` were read, not run: they hand the fix its diagnostic and use one-line statements of a block. The old description of the rule page is quoted by no test.
- Skeptic's 1 to 20: all covered. The C# 10 half of 11 does not compile (CS8967), so it is tested with compiler diagnostics off.
- `L: ; M();` at top level, comments on the shared line and tabs (SHARED-FIX-017 and the tab check) at top level: the parser decides the first; the other two are decided by `ChangesCommentLineAsync` (compared text) and `HoldsReportedTab` (whole tree) in `ReihitsuCodeFixProviderBase`, which take no statement list; pinned for blocks by `…CommentOnLineTests` and `…TabTests`.
- A directive in the gap: cannot stand on one line with both statements; inside the predecessor it is covered.
- Cost of the code fix: its search for the predecessor walks the list once per fix, as for a block today; no test, because one application costs no more than one walk.
- FC-030, FC-044: not reached (skeptic). FC-006, FC-018, FC-023 to FC-026, FC-028, FC-029, FC-036, FC-045: the fix writes whitespace in one gap and reads no type or name. FC-010 to FC-012: no formatter phase changes. FC-038 to FC-043: no shape is declared unsupported.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5103"`: 54 failed, 167 passed
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH5103"`: 1 failed
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~LineBreakRequirementTests|FullyQualifiedName~OneLineClassBodyMembersFullPipelineTests"`: 63 passed
- `scripts/test.sh --project architecture`: 368 passed

## Follow-up candidates

_None._
