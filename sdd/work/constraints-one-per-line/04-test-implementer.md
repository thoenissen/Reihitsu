Role: test implementer
Commit: 4331ed9
Verdict: tests written

The prompt carried no intended fix and no suspected cause. Every expected value comes from the spec examples, the requirements, and the maintainer's answers; no output was open.

New files, below `tests/Reihitsu.Analyzer.Test/`:

- `Formatting/RH5128…AnalyzerTests.cs`, `RH5129…AnalyzerTests.cs`, `RH5130…AnalyzerTests.cs`, and the shared `Formatting/ConstraintClauseSources.cs`
- `Formatter/Formatting/RH5128…FormatterTests.cs`, `RH5129…FormatterTests.cs`, `RH5130…FormatterTests.cs`
- `Formatting/ConstraintClauseLayoutCodeFixCostTests.cs`

Changed: `Formatting/WrappedListAnalysisCostTests.cs` (five tests added) and the list of cost classes in `tests/Reihitsu.ArchitectureTests/General/CostTestCategoryTests.cs`.

## State of the tests

- **On the branch** the test project does not compile: 18 × CS0246, all for the three analyzers and the three code fix providers that do not exist yet. `scripts/test.sh --project architecture` builds the test project too, so it stops on the same errors (recorded in the timing log as a failure without counts).
- **Watched failing for the right reason** in a clone outside the repository, where the six types exist but the analyzers report nothing: 545 cases, 454 fail, every one of them with `Mismatch between number of diagnostics returned` and 0 actual. The 91 that pass are the "not reported" cases and the check of the Fix All provider.
- **Shown to be satisfiable** in the same clone with the throwaway rules the spec author and the skeptic had used for their checks: 545 of 545 pass, the cost tests pass, and the architecture project passes (375 of 375), so every requirement of the three specs is covered and the cost list is right. No expected value was taken from that run. Six fixtures were corrected after the first run because they were wrong themselves: three did not fit the harness (the `class?` annotation, the syntax error, the order of the withheld clauses), and three did not fit the spec (empty types that formatting rewrites, a comma with a line break in front of it in a clause that then has no shared line, and a comment on the line of a reported comma, which the fix changes).

In the column *Expected now*, "missing diagnostic" is a case that fails while the analyzer reports nothing, and "quiet" one that passes then.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5128…FormatterTests.VerifyFormatterLaysOutTheClauseOfEveryDeclaration` | RH5128-001, FMT-BREAK-037, SHARED-DIAG-010 | `VerifyFormatter` | not built; missing diagnostic |
| `RH5128…FormatterTests.VerifyFormatterKeepsClausesTheRuleDoesNotReport` | RH5128-001, RH5128-002, SHARED-DIAG-010 | `VerifyFormatter` | not built; quiet |
| `RH5129…FormatterTests.VerifyFormatterLaysOutTheClauseOfEveryDeclaration` | RH5129-001, FMT-BREAK-037, SHARED-DIAG-010 | `VerifyFormatter` | not built; missing diagnostic |
| `RH5129…FormatterTests.VerifyFormatterKeepsClausesTheRuleDoesNotReport` | RH5129-001, RH5129-002, SHARED-DIAG-010 | `VerifyFormatter` | not built; quiet |
| `RH5130…FormatterTests.VerifyFormatterLaysOutTheClauseOfEveryDeclaration` | RH5130-001, FMT-BREAK-037, SHARED-DIAG-010 | `VerifyFormatter` | not built; missing diagnostic |
| `RH5130…FormatterTests.VerifyFormatterKeepsClausesTheRuleDoesNotReport` | RH5130-001, RH5130-002, SHARED-DIAG-010 | `VerifyFormatter` | not built; quiet |
| `RH5128…AnalyzerTests.FirstConstraintBelowTheColonIsReported` | RH5128-001, RH5128-003 | `Verify` | not built; missing diagnostic |
| `RH5128…AnalyzerTests.FirstConstraintOnTheLineOfTheColonIsNotReported` | RH5128-001 | `Verify` | not built; quiet |
| `RH5128…AnalyzerTests.CommentOrDirectiveBehindTheColonPreventsTheReport` | RH5128-002, SHARED-DIAG-010, SHARED-JOIN-001 | `Verify` | not built; quiet |
| `RH5128…AnalyzerTests.EveryKindOfTriviaBehindTheColonPreventsTheReport` | RH5128-002, SHARED-JOIN-001 | `Verify` | not built; quiet |
| `RH5128…AnalyzerTests.CommentBehindTheColonPreventsTheReportInEveryDocumentationMode` | RH5128-002, SHARED-JOIN-001 | `VerifyInEveryDocumentationMode` | not built; quiet |
| `RH5128…AnalyzerTests.CommentOutsideTheGapDoesNotPreventTheReport` | RH5128-001, RH5128-002 | `VerifyInEveryDocumentationMode` | not built; missing diagnostic |
| `RH5128…AnalyzerTests.FixLaysOutTheClause` | RH5128-004, RH5129-004 | `VerifyFixAllInOneIterationWithEndOfLine` | not built; missing diagnostic |
| `RH5128…AnalyzerTests.FixMovesAConstraintThatSpansLinesAsOnePiece` | RH5128-004, RH5129-004 | `VerifyCodeFixWithEndOfLine` | not built; missing diagnostic |
| `RH5128…AnalyzerTests.CommentBehindACommaOnALineTheFixChangesWithholdsTheFix` | RH5128-004, RH5129-005, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | not built; missing diagnostic |
| `RH5128…AnalyzerTests.EveryKindOfConstraintIsReportedAndMoved` | RH5128-001, RH5128-003, RH5128-004 | `VerifyCodeFixWithEndOfLine` | not built; missing diagnostic |
| `RH5128…AnalyzerTests.FixJoinsOrKeepsTheGapsInFrontOfTheColon` | RH5128-004, RH5129-004, RH5129-005, FMT-INDENT-032 | `VerifyCodeFixWithEndOfLine` | not built; missing diagnostic |
| `RH5128…AnalyzerTests.TwoClausesOnOneLineAreLaidOutOnTheirOwn` | RH5128-003, RH5128-004, RH5129-004, SHARED-FIX-002 | `VerifyFixAllInOneIterationWithEndOfLine` | not built; missing diagnostic |
| `RH5128…AnalyzerTests.FixKeepsTheLineOfEveryKindOfTriviaInEveryGap` | RH5128-004, RH5129-005 | `VerifyCodeFixWithEndOfLine` | not built; missing diagnostic |
| `RH5128…AnalyzerTests.FixMovesEveryKindOfTriviaInsideAConstraintWithTheConstraint` | RH5128-004, RH5129-005, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine` | not built; missing diagnostic |
| `RH5128…AnalyzerTests.FixIsWithheldWhereTheLineOfACommentWouldChange` | RH5128-004, RH5129-005, SHARED-FIX-010, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | not built; missing diagnostic |
| `RH5128…AnalyzerTests.CodeBehindTheClauseKeepsItsPlace` | RH5128-004, RH5129-004, SHARED-FIX-006 | `VerifyFixAllInOneIterationWithEndOfLine` | not built; missing diagnostic |
| `RH5128…AnalyzerTests.CommentOnAChangedLineAroundTheClauseWithholdsTheFix` | RH5128-004, RH5129-005, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | not built; missing diagnostic |
| `RH5128…AnalyzerTests.ReportedTabInTheFileWithholdsTheFix` | RH5128-004, RH5129-005, SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | not built; missing diagnostic |
| `RH5128…AnalyzerTests.FixLaysOutTheClauseOfEveryDeclaration` | RH5128-001, RH5128-004 | `VerifyFixAllInOneIterationWithEndOfLine` | not built; missing diagnostic |
| `RH5128…AnalyzerTests.FixLeavesNothingForTheOtherConstraintRules` | RH5128-004, SHARED-FIX-004 | `VerifyCodeFixWithEndOfLine`, `VerifyIsCleanAsync` | not built; missing diagnostic |
| `RH5128…AnalyzerTests.FixAllLeavesTheClausesWhoseFixIsWithheld` | RH5128-004, RH5129-005, SHARED-FIX-002 | `Verify` | not built; missing diagnostic |
| `RH5128…AnalyzerTests.FileWithASyntaxErrorIsNotReported` | RH5128-005, SHARED-JOIN-002 | `Verify` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.ConstraintsThatShareALineInAMultiLineListAreReported` | RH5129-001, RH5129-003 | `Verify` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.ConstraintsOnOneLineOrOnALineEachAreNotReported` | RH5129-001 | `Verify` | not built; quiet |
| `RH5129…AnalyzerTests.SharedLineAtEveryPositionIsReportedAndFixed` | RH5129-001, RH5129-004 | `VerifyCodeFixWithEndOfLine` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.TwoConstraintsShareALineOnlyBesideALineBreakInsideOne` | RH5129-001 | `Verify` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.CommentOrDirectiveDoesNotKeepTheConstraintsFromBeingReported` | RH5129-002 | `Verify` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.CommentInFrontOfOrBetweenConstraintsOnOneLineIsNotReported` | RH5129-002, SHARED-COMMENT-012 | `Verify` | not built; quiet |
| `RH5129…AnalyzerTests.EveryKindOfTriviaInFrontOfConstraintsOnOneLineIsNotReported` | RH5129-002 | `Verify` | not built; quiet |
| `RH5129…AnalyzerTests.LineBreakInACommentDoesNotCountInEveryDocumentationMode` | RH5129-001, RH5129-002, SHARED-COMMENT-012 | `VerifyInEveryDocumentationMode` | not built; quiet |
| `RH5129…AnalyzerTests.LineBreakBehindACommentCountsInEveryDocumentationMode` | RH5129-001, RH5129-002, SHARED-BLANK-008, SHARED-COMMENT-012 | `VerifyInEveryDocumentationMode` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.EndOfADocumentationCommentSeparatesTwoConstraintsInEveryDocumentationMode` | RH5129-001, RH5129-002, SHARED-BLANK-008 | `VerifyInEveryDocumentationMode` | not built; quiet |
| `RH5129…AnalyzerTests.ConditionalDirectiveIsJudgedInTheBuildBeingAnalyzed` | RH5129-002, SHARED-DIAG-008 | `VerifyWithPreprocessorSymbols` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.FixKeepsTheBranchAnotherBuildCompiles` | RH5129-005, SHARED-DIAG-008, SHARED-FIX-009 | `VerifyCodeFixWithEndOfLine` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.FixLaysOutTheClause` | RH5129-004 | `VerifyFixAllInOneIterationWithEndOfLine` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.FixMovesAConstraintThatSpansLinesAsOnePiece` | RH5129-004, FMT-PIPE-035 | `VerifyFixAllInOneIterationWithEndOfLine` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.FixFormatsAConstraintThatWouldLandLeftOfTheClause` | RH5129-004, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.FixKeepsTheClauseBehindTheReportedOne` | RH5129-004, SHARED-FIX-006 | `VerifyCodeFixWithEndOfLine` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.TwoClausesOnOneLineAreLaidOutOnTheirOwn` | RH5129-003, RH5129-004, SHARED-FIX-002 | `VerifyFixAllInOneIterationWithEndOfLine` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.EveryKindOfConstraintIsLaidOut` | RH5129-001, RH5129-004 | `VerifyCodeFixWithEndOfLine` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.LineBreaksThatFormattingJoinsInsideAConstraintLeaveTheClauseOnOneLine` | RH5129-004, RH5129-005, FMT-BREAK-037 | `VerifyCodeFixWithEndOfLine` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.KeywordKeepsItsColumn` | RH5129-004 | `VerifyCodeFixWithEndOfLine` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.CommentOrDirectiveWhoseLineStaysKeepsTheFix` | RH5129-005, FMT-BLANK-011 | `VerifyFixAllInOneIterationWithEndOfLine` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.CommentLineIsAlignedWithTheConstraintBelowIt` | RH5129-005, FMT-INDENT-006, FMT-BLANK-011 | `VerifyFixAllInOneIterationWithEndOfLine` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.DirectiveGoesToColumnZero` | RH5129-005, FMT-INDENT-006, FMT-INDENT-009, FMT-BLANK-011 | `VerifyFixAllInOneIterationWithEndOfLine` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.CommentWhoseLineTheFixChangesWithholdsTheFix` | RH5129-005, SHARED-FIX-003, SHARED-FIX-010, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.FirstLineOfACommentThatSpansLinesIsAlignedWithTheConstraint` | RH5129-005, FMT-INDENT-006, FMT-INDENT-007 | `VerifyCodeFixWithEndOfLine` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.CommentThatSpansLinesBehindACommaWithholdsTheFix` | RH5129-005, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.FixKeepsTheLineOfEveryKindOfTriviaInEveryGap` | RH5129-002, RH5129-005 | `VerifyCodeFixWithEndOfLine` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.FixMovesEveryKindOfTriviaInsideAConstraintWithTheConstraint` | RH5129-002, RH5129-005, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.FixIsWithheldWhereTheLineOfACommentWouldChange` | RH5129-002, RH5129-005, SHARED-FIX-010, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.CodeBehindTheClauseKeepsItsPlace` | RH5129-004, SHARED-FIX-006 | `VerifyFixAllInOneIterationWithEndOfLine` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.CommentInFrontOfTheKeywordWithholdsTheFix` | RH5129-005, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.ReportedTabInTheFileWithholdsTheFix` | RH5129-005, SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.FixLaysOutTheClauseOfEveryDeclaration` | RH5129-001, RH5129-004 | `VerifyFixAllInOneIterationWithEndOfLine` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.FixLeavesNothingForTheOtherConstraintRules` | RH5129-004, SHARED-FIX-004 | `VerifyCodeFixWithEndOfLine`, `VerifyIsCleanAsync` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.FixAllLeavesTheClausesWhoseFixIsWithheld` | RH5129-005, SHARED-FIX-002 | `Verify` | not built; missing diagnostic |
| `RH5129…AnalyzerTests.FileWithASyntaxErrorIsNotReported` | RH5129-006, SHARED-JOIN-002 | `Verify` | not built; missing diagnostic |
| `RH5130…AnalyzerTests.CommaBelowItsConstraintIsReported` | RH5130-001, RH5130-003 | `Verify` | not built; missing diagnostic |
| `RH5130…AnalyzerTests.CommaOnTheLineOfItsConstraintIsNotReported` | RH5130-001 | `Verify` | not built; quiet |
| `RH5130…AnalyzerTests.CommaAtEveryPositionIsReportedAndFixed` | RH5130-001, RH5130-003, RH5130-004 | `VerifyCodeFixWithEndOfLine` | not built; missing diagnostic |
| `RH5130…AnalyzerTests.CommaBehindEveryKindOfConstraintIsReportedAndMoved` | RH5130-001, RH5130-004 | `VerifyCodeFixWithEndOfLine` | not built; missing diagnostic |
| `RH5130…AnalyzerTests.CommentOrDirectiveInFrontOfTheCommaIsReportedWithoutFix` | RH5130-002, RH5130-004, RH5129-005, SHARED-FIX-010 | `VerifyNoCodeFixIsOffered` | not built; missing diagnostic |
| `RH5130…AnalyzerTests.CommaInDisabledTextIsNotReported` | RH5130-002, SHARED-DIAG-008 | `VerifyWithPreprocessorSymbols` | not built; missing diagnostic |
| `RH5130…AnalyzerTests.CommaOnTheLineOnWhichACommentStartsIsNotReported` | RH5130-002, SHARED-COMMENT-012, SHARED-DIAG-008 | `VerifyWithPreprocessorSymbols` | not built; quiet |
| `RH5130…AnalyzerTests.CommentInFrontOfTheCommaIsReportedWithoutFixInEveryDocumentationMode` | RH5130-002, RH5130-004, SHARED-BLANK-008, SHARED-COMMENT-012 | `VerifyNoCodeFixIsOfferedInEveryDocumentationMode` | not built; missing diagnostic |
| `RH5130…AnalyzerTests.CommaBehindACommentThatSpansLinesIsNotReportedInEveryDocumentationMode` | RH5130-002, SHARED-COMMENT-012 | `VerifyInEveryDocumentationMode` | not built; quiet |
| `RH5130…AnalyzerTests.FixLaysOutTheClause` | RH5130-004, RH5129-004, RH5129-005, SHARED-FIX-002 | `VerifyFixAllInOneIterationWithEndOfLine` | not built; missing diagnostic |
| `RH5130…AnalyzerTests.CommentBehindTheReportedCommaWithholdsTheFix` | RH5130-004, RH5129-005, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | not built; missing diagnostic |
| `RH5130…AnalyzerTests.FixJoinsOrKeepsTheGapsInFrontOfTheFirstConstraint` | RH5130-004, RH5129-004, RH5129-005, FMT-INDENT-032 | `VerifyCodeFixWithEndOfLine` | not built; missing diagnostic |
| `RH5130…AnalyzerTests.FixMovesAConstraintThatSpansLinesAsOnePiece` | RH5130-004, RH5129-004, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine` | not built; missing diagnostic |
| `RH5130…AnalyzerTests.TwoClausesOnOneLineAreLaidOutOnTheirOwn` | RH5130-003, RH5130-004, RH5129-004, SHARED-FIX-002 | `VerifyFixAllInOneIterationWithEndOfLine` | not built; missing diagnostic |
| `RH5130…AnalyzerTests.FixKeepsTheLineOfEveryKindOfTriviaInEveryGap` | RH5130-004, RH5129-005 | `VerifyCodeFixWithEndOfLine` | not built; missing diagnostic |
| `RH5130…AnalyzerTests.FixMovesEveryKindOfTriviaInsideAConstraintWithTheConstraint` | RH5130-004, RH5129-005, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine` | not built; missing diagnostic |
| `RH5130…AnalyzerTests.FixIsWithheldWhereTheLineOfACommentWouldChange` | RH5130-004, RH5129-005, SHARED-FIX-010, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | not built; missing diagnostic |
| `RH5130…AnalyzerTests.CodeBehindTheClauseKeepsItsPlace` | RH5130-004, RH5129-004, SHARED-FIX-006 | `VerifyFixAllInOneIterationWithEndOfLine` | not built; missing diagnostic |
| `RH5130…AnalyzerTests.CommentOnAChangedLineAroundTheClauseWithholdsTheFix` | RH5130-004, RH5129-005, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | not built; missing diagnostic |
| `RH5130…AnalyzerTests.ReportedTabInTheFileWithholdsTheFix` | RH5130-004, RH5129-005, SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | not built; missing diagnostic |
| `RH5130…AnalyzerTests.FixLaysOutTheClauseOfEveryDeclaration` | RH5130-001, RH5130-004 | `VerifyFixAllInOneIterationWithEndOfLine` | not built; missing diagnostic |
| `RH5130…AnalyzerTests.FixLeavesNothingForTheOtherConstraintRules` | RH5130-004, SHARED-FIX-004 | `VerifyCodeFixWithEndOfLine`, `VerifyIsCleanAsync` | not built; missing diagnostic |
| `RH5130…AnalyzerTests.FixAllLeavesTheClausesWhoseFixIsWithheld` | RH5130-004, RH5129-005, SHARED-FIX-002 | `Verify` | not built; missing diagnostic |
| `RH5130…AnalyzerTests.FileWithASyntaxErrorIsNotReported` | RH5130-005, SHARED-JOIN-002 | `Verify` | not built; missing diagnostic |
| `RH5128…AnalyzerTests.FixAllCorrectsEveryDiagnostic` (scenario) | SHARED-FIX-001, SHARED-FIX-002 | `BatchCodeFixTestsBase` | not built; missing diagnostic |
| `ConstraintClauseLayoutCodeFixCostTests.ApplyingTheRH5128FixGrowsLinearlyWithTheNumberOfConstraints` | FC-046 | `LinearCostVerifier` | not built |
| `RH5129…AnalyzerTests.FixAllCorrectsEveryDiagnostic` (scenario) | SHARED-FIX-001, SHARED-FIX-002 | `BatchCodeFixTestsBase` | not built; missing diagnostic |
| `ConstraintClauseLayoutCodeFixCostTests.ApplyingTheRH5129FixGrowsLinearlyWithTheNumberOfConstraints` | FC-046 | `LinearCostVerifier` | not built |
| `RH5130…AnalyzerTests.FixAllCorrectsEveryDiagnostic` (scenario) | SHARED-FIX-001, SHARED-FIX-002 | `BatchCodeFixTestsBase` | not built; missing diagnostic |
| `ConstraintClauseLayoutCodeFixCostTests.ApplyingTheRH5130FixGrowsLinearlyWithTheNumberOfConstraints` | FC-046 | `LinearCostVerifier` | not built |
| `WrappedListAnalysisCostTests.ManyConstraintClausesWithTheirFirstConstraintBelowTheColonAreAnalyzedInLinearTime` | FC-046 | `AnalysisCostVerifier` | not built |
| `WrappedListAnalysisCostTests.AConstraintClauseWithManyConstraintsOnOneLineIsAnalyzedInLinearTime` | FC-046 | `AnalysisCostVerifier` | not built |
| `WrappedListAnalysisCostTests.AConstraintClauseWithManyConstraintsOnTheirOwnLinesIsAnalyzedInLinearTime` | FC-046 | `AnalysisCostVerifier` | not built |
| `WrappedListAnalysisCostTests.AConstraintWithADeepNestingIsAnalyzedInLinearTime` | FC-046 | `AnalysisCostVerifier` | not built |
| `WrappedListAnalysisCostTests.ManyCommasBelowTheirConstraintsAreAnalyzedInLinearTime` | FC-046 | `AnalysisCostVerifier` | not built |

The three matrices `FixKeepsTheLineOfEveryKindOfTriviaInEveryGap`, `FixMovesEveryKindOfTriviaInsideAConstraintWithTheConstraint`, and `FixIsWithheldWhereTheLineOfACommentWouldChange` of each class put `//`, `///`, `/* */`, `/** */`, `#pragma`, `#if` with and without disabled text, and `#region` into every gap of the clause, on one line with the tokens, behind the front token, in front of the next one, and on lines of their own, under LF and CRLF. They cover FC-003, FC-004, FC-005, FC-019, FC-020, and FC-021. The first one also asserts that formatting the result changes nothing (FC-007, FC-010, FC-013).

The fix is not one call site for the three rules as far as this stage can show, because the code does not exist, so each rule has its own matrix.

## Not covered, and why

- **Titles, messages, severity, fix titles, rule pages, README rows**: pinned by `AnalyzerPackageMetadataTests`, `AnalyzerResourcesTests`, `CodeFixResourcesTests`, and the architecture tests.
- **Existing outputs**: no existing test asserts an output this change alters. The formatter's output stays, and the formatter's side of FMT-BREAK-037 is pinned by `ConstraintClauseLineBreakTests` and `LineBreakRequirementTests`; the blank line between two constraints is pinned there as well.
- **The change doc's examples that mix the marks of the three rules**: a test class runs one analyzer. Each of their clauses is covered per rule, and `FixLeavesNothingForTheOtherConstraintRules` covers a clause with all mistakes.
- **A `default` constraint**: compiles only on an override or an explicit implementation and stands alone there.
- **Code fix in the documentation mode `None`**: no caller passes it to a fix (`sdd/policy.md`, *Supported inputs*). The analyzers are tested in every mode.
- **Interpolations**: the rules report only where a line break already stands in the clause; the skeptic named no counterpart of RH5110-004.
- **FC-006, FC-018, FC-022 to FC-026, FC-036, FC-045**: the fix writes only whitespace and line breaks and reads no types and no literals. FC-014, FC-038 to FC-043: no phase and no unsupported shape changes.
- **The RH5130 fix on a very long clause whose commas all start a line**: see the finding below. The cost test uses a long clause with one such comma.

## Findings

- **The unchanged formatter takes quadratic time on a clause whose commas all start a line**, and the RH5130 fix reaches it (FC-046). `reihitsu-format --check`, one file with one clause of plain names:

  | Constraints | every comma starts a line | argument list, same shape | parameter list, same shape |
  |---|---|---|---|
  | 400 | 0.6 s | 0.6 s | 0.6 s |
  | 3200 | 2.5 s | 1.1 s | 1.1 s |
  | 6400 | 8.4 s | 1.5 s | 1.7 s |
  | 12800 | 32.5 s | 3.0 s | 3.5 s |

  With pairs of constraints and every comma at the start of a line, the cost test's ratio for the RH5130 fix was 12 to 16 at 100 and 800 pairs (limit 20) and 28 at 400 and 3200 pairs. With the commas in place, all three fixes stay at 8 to 13. The lead decides whether this belongs to the run; if it does, the RH5130 cost input gets every comma at the start of a line and a larger base.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5128|FullyQualifiedName~RH5129|FullyQualifiedName~RH5130"
scripts/test.sh --project cost --filter "FullyQualifiedName~ConstraintClauseLayoutCodeFixCost|(FullyQualifiedName~WrappedListAnalysisCost&Name~Constraint)"
scripts/test.sh --project architecture
```

## Follow-up candidates

- **Quadratic time of the formatter on a constraint clause whose commas all start a line** (the finding above), if the lead keeps it out of the run. It damages no user code; no corpus hit: `src/` holds no clause with two constraints (`02-skeptic.md`). By the follow-up filter: deferred register.
