Role: test implementer
Commit: the commit that adds this file (production code equal to `main` 9d4b0ff)
Verdict: tests written

The prompt carried no suspected cause, intended fix, or hoped-for verdict. No test names or depends on the shared owner in `Reihitsu.Core` (row 4 of *Decisions taken*).

On this head: `~RH5308` in the Analyzer project, 77 of 261 fail and 184 pass; the 4 cost tests pass; `--project architecture`, 367 of 367 pass, so the retired RH5308-007 is no longer tagged. The failing tests fail on a missing diagnostic at the inner operator, an extra inner diagnostic, or a missing or different fix.

The tests were also run in a disposable clone outside the repository with a throwaway version of the change, never committed: 261 of 261 and the 4 cost tests pass. That checks that the fixtures can be met; the expected values were written from the spec, the change doc, and, for the trivia rows, the output of the unchanged formatter.

## Tests

`P` is the new class `RH5308…ParenthesizedBranchTests`, `A` `…AnalyzerTests`, `J` `…JoinedConstructTests`, `L` `…LoneOperatorTests`, `F` `…FormatterTests`, `C` `…AnalysisCostTests`. All cover LF and CRLF. `FA1` is `VerifyFixAllInOneIterationWithEndOfLine`: single fixes, and one Fix All application.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| P `SpecExampleOneLineConditionalInParenthesesInABranchIsReportedAndFixed` | RH5308-001, RH5308-004, SHARED-FIX-002 | FA1 | fail |
| P `SpecExampleConditionalThatIsAPieceOfABranchOrLiesInTheConditionIsNotReported` | RH5308-001 | `Verify` | pass |
| P `ConditionalInParenthesesThatIsAPieceOfABranchIsNotReported` (7 rows) | RH5308-001 | `Verify` | pass |
| P `SpecExampleConditionalInParenthesesTakesItsColumnsFromItsOwnCondition` | RH5308-002, RH5308-004 | `VerifyCodeFixWithEndOfLine` | pass |
| P `ConditionalsNestedWithAndWithoutParenthesesInEachOtherAreLaidOutAsOneConstruct` | RH5308-002, RH5308-003, RH5308-004 | `VerifyCodeFixWithEndOfLine` | fail |
| P `SpecExampleConditionalInParenthesesSharesTheDiagnosticOfTheConditionalAroundIt` | RH5308-003, RH5308-004, SHARED-FIX-002 | FA1 | fail |
| P `OuterOperatorsAreSearchedBeforeThoseInParentheses` | RH5308-003, RH5308-004, SHARED-FIX-002 | FA1 | fail |
| P `ConditionalInParenthesesInTheConditionStaysOnItsLine` | RH5308-001, RH5308-004 | `VerifyCodeFixWithEndOfLine` | fail |
| P `ConditionalInAnArgumentInsideTheParenthesesHasItsOwnDiagnostic` | RH5308-003, RH5308-004, SHARED-FIX-002 | FA1 | fail |
| P `SpecExampleFixOfAnOperatorInParenthesesLaysOutTheConditionalAroundIt` | RH5308-004, FMT-BLANK-011, SHARED-FIX-002 | FA1 | fail |
| P `LineBreakJoinedInABranchDoesNotKeepAConditionalWithANestedOneOnOneLine` (change 5, `r`) | RH5308-004 | `VerifyCodeFixWithEndOfLine` | fail |
| P `SpecExampleConditionalThatIsAPieceOfABranchKeepsItsCode` | RH5308-004, SHARED-FIX-013 | `VerifyCodeFixWithEndOfLine` | pass |
| P `FixKeepsTheTriviaInTheGapsOfTheParentheses` (13 rows; FC-004, FC-019 to FC-021) | RH5308-004, SHARED-FIX-003 | `VerifyCodeFixWithEndOfLine` | 10 fail, 3 pass |
| P `ConditionalInParenthesesIsReportedAndFixedInAMember` (11 parents; FC-027) | RH5308-001, RH5308-004 | `VerifyCodeFixWithEndOfLine` | fail |
| P `SpecExampleCommentBehindAnOuterOperatorWithholdsTheFix` | RH5308-005 | `VerifyNoCodeFixIsOffered` | fail |
| P `ShapeTheFormatterRefusesInTheOutermostConditionalWithholdsTheFix` (4 rows, change 6; FC-043) | SHARED-FIX-010 | `VerifyNoCodeFixIsOffered` | fail |
| P `TriviaBehindAnOperatorWithholdsTheFix` (4 rows) | RH5308-005 | `VerifyNoCodeFixIsOffered` | 3 fail, 1 pass |
| P `CommentTheFormatterAcceptsOrRefusesOutsideTheConditionalDoesNotWithholdTheFix` (the other side of change 6) | RH5308-004, SHARED-FIX-010, SHARED-FIX-002 | FA1 | pass |
| P `GetFixAllScenario` (two conditionals with the same tokens on one line, FC-026, and a third) | SHARED-FIX-001, SHARED-FIX-002 (base) | `BatchCodeFixTestsBase` | fail |
| A `VerifyOperatorThatDoesNotStartItsLineIsReported`: line `t` moved to P, as in the spec | RH5308-001, RH5308-003 | `Verify` | pass |
| A `VerifyFixSpreadsAParenthesizedConditionalInTheBranchOfAReportedConditional` (was `…Keeps…`) | RH5308-004 | `VerifyCodeFixWithEndOfLine` | fail |
| A `SpecExampleFixSpreadsAConditionalInParenthesesAndKeepsTheCodeOfItsParts` (was `FixKeepsAConditionalInParenthesesAndTheCodeOfABranch`) | RH5308-004, SHARED-FIX-013 | `VerifyCodeFixWithEndOfLine` | fail |
| A `FixMovesTheLineBreaksBehindTheOperatorsOfAConditionalInParenthesesInABranch` (was `FixKeepsTheLineBreaks…`) | RH5308-003, RH5308-004 | `VerifyCodeFixWithEndOfLine` | fail |
| J `FixSpreadsAConditionalWithABranchInParentheses` (17 rows in each of 5 positions; replaces both `NoFixIsOffered…` tests and two rows of `FixOfTheOutermostConditionalIsOffered`) | RH5308-003, RH5308-004 | `VerifyFirstFix` | fail |
| J `FixOfTheOutermostConditionalLaysOutABranchWithoutParentheses` (was `…IsOffered`, two rows left) | RH5308-004 | `VerifyFirstFix` | pass |
| J `SpecExampleFixSpreadsANestedConditionalInParenthesesAndJoinsAnArgumentOrAnOperand` and `GetFixAllScenario` (the new example; replaces `FixAllLeavesTheBranchesInParenthesesReported`) | RH5308-004, SHARED-FIX-002 | `Verify`, one Fix All application | fail |
| J `FixJoinsAConditionalWithoutAnotherOneAroundIt`, `FixJoinsAConditionalThatIsNoBranchInParentheses`, `FixSpreadsABranchInParenthesesElsewhere`: only the tag RH5308-007 removed, summaries corrected | RH5308-004 | unchanged | pass |
| L `SpecExampleOperatorWithoutItsBranchOnItsLineIsReported`: line `t` of the spec added | RH5308-008 | `Verify` | pass |
| L `FixJoinsALoneOperatorOfABranchInParenthesesInAForHeaderAndInATuple` (was `…GetsNoFix`) | RH5308-004, RH5308-008 | FA1 | fail |
| L `GetFixAllScenario`: one diagnostic fewer | SHARED-FIX-001, SHARED-FIX-002 (base) | `BatchCodeFixTestsBase` | fail |
| F `VerifyFormatterSpreadsConditionalsInParenthesesInABranch` | RH5308-001, RH5308-003, FMT-BREAK-018 | `VerifyFormatter(input, fixed)` | fail (diagnostics only) |
| F `VerifyFormattedConditionalsInParenthesesInABranchAreNotReported` (FC-013) | RH5308-001, RH5308-002, SHARED-DIAG-010 | `VerifyFormatter(source)` | pass |
| C `ConditionalInManyPairsOfParenthesesIsCheckedInLinearTime`, 100 and 800 pairs (FC-046) | none | `LinearCostVerifier` | pass |
| C `ConditionalsNestedInParenthesesAreCheckedInLinearTime`: summary only (FC-031) | none | unchanged | pass |

## Scenarios (bug fix)

_N/A_ (behavior change).

## Not covered, and why

- The formatter's output (row 4 may touch `TernaryLineBreakRewriter`): `ParenthesizedNestedConditionalLayoutTests` and `ConditionalExpressionFullPipelineTests` pin it, pieces, comments, directives, and interpolation holes before and after C# 11 included. Run both classes after a change there.
- First example of RH5308-001, the examples of RH5308-003 (first), RH5308-004 without parentheses, and RH5308-005 (first, third, fourth): already pinned in A, L, and J.
- `ref (b ? ref x : ref y)` as a piece: the skeptic asks for one of the three pieces; `checked` and `!` are covered.
- The rule page: `AnalyzerPackageMetadataTests` pins what is checked of it; the sentence itself needs no test.
- FC-006, FC-018, FC-022 to FC-025, FC-029, FC-036, FC-044, FC-045: the fix rewrites no token and reads no type or name. FC-038 to FC-042: no shape is declared unsupported.
- Cost of the fix: it has no cost test today either, and formatting the outermost conditional dominates it. The auditor should still read its walk up through the parentheses.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5308"
scripts/test.sh --project cost --filter "FullyQualifiedName~RH5308"
scripts/test.sh --project formatter --filter "FullyQualifiedName~ParenthesizedNestedConditionalLayoutTests|FullyQualifiedName~ConditionalExpressionFullPipelineTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
